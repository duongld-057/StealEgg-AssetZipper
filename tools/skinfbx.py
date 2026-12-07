#!/usr/bin/env python3
"""Export skinned + animated FBX (binary 7.4) from Unity scene data."""
import sys, os, re, math, glob, struct, collections, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import unity2fbx as U
from unity2fbx import node, ser, P70, _prop, L64
from uscene import *

TICKS = 46186158000
EXP = os.environ.get('EXP', '')

# ---------------- matrix helpers (row-major, column-vector convention) -------------
def mmul(a, b):
    return [[sum(a[i][k] * b[k][j] for k in range(4)) for j in range(4)] for i in range(4)]

def ident():
    return [[1.0 if i == j else 0.0 for j in range(4)] for i in range(4)]

def minv(m):
    # general 4x4 inverse via Gauss-Jordan
    n = 4
    a = [list(m[i]) + [1.0 if i == j else 0.0 for j in range(n)] for i in range(n)]
    for c in range(n):
        p = max(range(c, n), key=lambda r: abs(a[r][c]))
        a[c], a[p] = a[p], a[c]
        d = a[c][c]
        if abs(d) < 1e-30: d = 1e-30
        a[c] = [x / d for x in a[c]]
        for r in range(n):
            if r != c:
                f = a[r][c]
                a[r] = [x - f * y for x, y in zip(a[r], a[c])]
    return [row[n:] for row in a]

def quat_mat(q):
    x, y, z, w = q
    n = math.sqrt(x*x + y*y + z*z + w*w) or 1.0
    x, y, z, w = x/n, y/n, z/n, w/n
    return [[1-2*(y*y+z*z), 2*(x*y-z*w), 2*(x*z+y*w)],
            [2*(x*y+z*w), 1-2*(x*x+z*z), 2*(y*z-x*w)],
            [2*(x*z-y*w), 2*(y*z+x*w), 1-2*(x*x+y*y)]]

def trs(t, q, s):
    r = quat_mat(q)
    m = ident()
    for i in range(3):
        for j in range(3):
            m[i][j] = r[i][j] * s[j]
        m[i][3] = t[i]
    return m

SM = [-1.0, 1.0, 1.0]
def mirror_m(m):
    out = [row[:] for row in m]
    for i in range(4):
        for j in range(4):
            f = (-1.0 if i == 0 else 1.0) * (-1.0 if j == 0 else 1.0)
            out[i][j] = m[i][j] * f
    return out

def fbxm(m):  # column-major flatten
    return [m[r][c] for c in range(4) for r in range(4)]

def mirror_q(q):
    return (q[0], -q[1], -q[2], q[3])

def mat_to_euler_xyz(r):
    sy = max(-1.0, min(1.0, -r[2][0]))
    y = math.asin(sy)
    if abs(r[2][0]) < 0.999999:
        x = math.atan2(r[2][1], r[2][2]); z = math.atan2(r[1][0], r[0][0])
    else:
        x = math.atan2(-r[1][2], r[1][1]); z = 0.0
    return [math.degrees(x), math.degrees(y), math.degrees(z)]

def quat_euler(q):
    return mat_to_euler_xyz(quat_mat(q))

def qmul(a, b):
    ax, ay, az, aw = a; bx, by, bz, bw = b
    return (aw*bx + ax*bw + ay*bz - az*by, aw*by - ax*bz + ay*bw + az*bx,
            aw*bz + ax*by - ay*bx + az*bw, aw*bw - ax*bx - ay*by - az*bz)

def euler_zxy_to_quat(e):  # unity euler degrees
    h = [math.radians(v) / 2 for v in e]
    qx = (math.sin(h[0]), 0, 0, math.cos(h[0]))
    qy = (0, math.sin(h[1]), 0, math.cos(h[1]))
    qz = (0, 0, math.sin(h[2]), math.cos(h[2]))
    return qmul(qy, qmul(qx, qz))

# ---------------- clips -------------
def parse_clip(path):
    t = open(path, encoding="utf-8").read()
    clip = dict(name=re.search(r"m_Name: (.*)", t).group(1).strip(), curves={})
    def sec(name):
        m = re.search(r"^  %s:\n(.*?)(?=^  m_\w+:)" % name, t, re.S | re.M)
        return m.group(1) if m else ""
    for kind, nm, dim in (("rot", "m_RotationCurves", 4), ("pos", "m_PositionCurves", 3),
                          ("scl", "m_ScaleCurves", 3), ("eul", "m_EulerCurves", 3)):
        body = sec(nm)
        for blk in re.split(r"^  - curve:\n", body, flags=re.M)[1:]:
            pth = re.search(r"^    path:[ ]?(.*)$", blk, re.M).group(1).strip()
            keys = []
            for kb in re.split(r"^      - serializedVersion: \d+\n", blk, flags=re.M)[1:]:
                tm = float(re.search(r"time: (\S+)", kb).group(1))
                keys.append((tm, vec(kb, "value", dim), vec(kb, "inSlope", dim), vec(kb, "outSlope", dim)))
            clip["curves"].setdefault(pth, {})[kind] = keys
    clip["rate"] = float(re.search(r"m_SampleRate: (\S+)", t).group(1))
    clip["start"] = float(re.search(r"m_StartTime: (\S+)", t).group(1))
    clip["stop"] = float(re.search(r"m_StopTime: (\S+)", t).group(1))
    clip["loop"] = int(re.search(r"m_LoopTime: (\d)", t).group(1))
    return clip

def evalcurve(keys, t):
    if t <= keys[0][0]: return list(keys[0][1])
    if t >= keys[-1][0]: return list(keys[-1][1])
    lo, hi = 0, len(keys) - 1
    while hi - lo > 1:
        mid = (lo + hi) // 2
        if keys[mid][0] <= t: lo = mid
        else: hi = mid
    k0, k1 = keys[lo], keys[hi]
    dt = k1[0] - k0[0]
    s = (t - k0[0]) / dt
    out = []
    for c in range(len(k0[1])):
        m0, m1 = k0[3][c], k1[2][c]
        if math.isinf(m0) or math.isinf(m1):
            out.append(k0[1][c]); continue
        s2, s3 = s*s, s*s*s
        out.append((2*s3 - 3*s2 + 1) * k0[1][c] + (s3 - 2*s2 + s) * m0 * dt +
                   (-2*s3 + 3*s2) * k1[1][c] + (s3 - s2) * m1 * dt)
    return out

# ---------------- scene -------------
class Scene:
    def __init__(self, path):
        self.D = load(path)
        D = self.D
        self.go2tr = {}; self.kids = collections.defaultdict(list)
        for f, (c, b, st) in D.items():
            if c == '4':
                self.go2tr[fid(b, 'm_GameObject')[0]] = f
                self.kids[fid(b, 'm_Father')[0]].append(f)
    def goof(self, tr): return fid(self.D[tr][1], 'm_GameObject')[0]
    def father(self, tr): return fid(self.D[tr][1], 'm_Father')[0]
    def name(self, tr): return re.search(r"m_Name: (.*)", self.D[self.goof(tr)][1]).group(1).strip()
    def local(self, tr):
        b = self.D[tr][1]
        return vec(b, 'm_LocalPosition'), vec(b, 'm_LocalRotation', 4), vec(b, 'm_LocalScale')
    def comps(self, go): return [(self.D[c][0], c) for c in re.findall(r"component: \{fileID: (-?\d+)", self.D[go][1])]

def find_instance(mesh_guid_by_name, mesh_name, mesh_g):
    """Return (Scene, smr_fid) preferring an instance that has an Animator root."""
    best = None
    for p in sorted(os.path.join(r, f) for r, _, fs in os.walk(A) for f in fs if f.endswith(('.unity', '.prefab'))):
        if mesh_g not in open(p, encoding="utf-8", errors="ignore").read(): continue
        sc = Scene(p)
        for f, (c, b, st) in sc.D.items():
            if c == '137' and fid(b, 'm_Mesh')[1] == mesh_g:
                root = None; tr = sc.go2tr[fid(b, 'm_GameObject')[0]]
                while tr != '0':
                    if any(c2 == '95' for c2, _ in sc.comps(sc.goof(tr))):
                        root = tr; break
                    tr = sc.father(tr)
                cand = (root is not None, sc, f, root, p)
                if root is not None: return cand
                if best is None: best = cand
    return best

def _tonode(j):
    return node(j[0], [tuple(p) for p in j[1]], [_tonode(c) for c in j[2]])

def make_defs(objs):
    import json
    j = json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "definitions.json")))
    cnt = collections.Counter(o[0] for o in objs)
    t = _tonode(j)
    kids = []
    have = set()
    total = 1
    for c in t[2]:
        if c[0] == "ObjectType":
            nm = c[1][0][1]
            if nm == "GlobalSettings": kids.append(c); continue
            have.add(nm)
            if cnt.get(nm, 0) == 0: continue
            sub = [x for x in c[2] if x[0] != "Count"]
            kids.append(node("ObjectType", c[1], [node("Count", [('I', cnt[nm])])] + sub)); total += cnt[nm]
        else:
            kids.append(c)
    for nm, k in cnt.items():
        if nm not in have:
            kids.append(node("ObjectType", [('S', nm)], [node("Count", [('I', k)])])); total += k
    out = []
    for c in kids:
        if c[0] == "Count": out.append(node("Count", [('I', total)]))
        else: out.append(c)
    return node("Definitions", (), out)

def export_one(mesh_name, mesh_g, ctrl_clips_fn, out_path, clip_dir):
    inst = find_instance(None, mesh_name, mesh_g)
    has_anim, sc, smr, root, scene_path = inst
    D = sc.D
    b = D[smr][1]
    bones = re.findall(r"- \{fileID: (-?\d+)\}", re.search(r"m_Bones:\n((?:\s*- \{fileID: -?\d+\}\n)*)", b).group(1))
    smr_tr = sc.go2tr[fid(b, 'm_GameObject')[0]]
    if root is None:
        # lowest common ancestor of smr and bones, parent of smr if it is the LCA
        def chain(t):
            c = []
            while t != '0': c.append(t); t = sc.father(t)
            return c[::-1]
        chains = [chain(t) for t in bones + [smr_tr]]
        lca = None
        for lvl in zip(*chains):
            if len(set(lvl)) == 1: lca = lvl[0]
            else: break
        root = lca
        if root == smr_tr: root = sc.father(smr_tr)
    # --- decode mesh
    name, vc, pos, nrm, uv, tris = U.parse(f"{A}/Mesh/{mesh_name}.asset")
    ex = U.parse.extra
    skin, bind = ex['skin'], ex['bind']
    if skin is None or len(skin) != vc: raise ValueError("no skin data")
    # --- nodes
    nodes = []  # (tr, parent_index)
    def walk(t, pi):
        i = len(nodes); nodes.append((t, pi))
        for k in sc.kids[t]: walk(k, i)
    walk(root, -1)
    idx = {t: i for i, (t, _) in enumerate(nodes)}
    paths = {}
    for i, (t, pi) in enumerate(nodes):
        paths[i] = "" if pi < 0 else ((paths[pi] + "/" if paths[pi] else "") + sc.name(t))
    path2i = {p: i for i, p in paths.items()}
    world = {}
    locals_ = {}
    for i, (t, pi) in enumerate(nodes):
        if pi < 0: lm = ident(); locals_[i] = ((0, 0, 0), (0, 0, 0, 1), (1, 1, 1))
        else:
            l = sc.local(t); locals_[i] = l; lm = trs(*l)
        world[i] = lm if pi < 0 else mmul(world[pi], lm)
    mesh_i = idx[smr_tr]
    bone_i = [idx[t] for t in bones]
    # --- ids
    nid = [1 << 33]
    def new():
        nid[0] += 1; return nid[0]
    S = lambda v: ('S', v)
    model_id = {i: new() for i in range(len(nodes))}
    attr_id = {i: new() for i in range(len(nodes))}
    geo_id, skin_id = new(), new()
    isbone = set(bone_i)
    # ancestors of bones are limbs too
    for i in list(isbone):
        pi = nodes[i][1]
        while pi >= 0: isbone.add(pi); pi = nodes[pi][1]
    objs = []; conns = []
    def C(child, parent, prop=None):
        if prop: conns.append(node("C", [S("OP"), ('L', child), ('L', parent), S(prop)]))
        else: conns.append(node("C", [S("OO"), ('L', child), ('L', parent)]))
    # geometry
    V = []
    for i in range(vc): V += [-pos[3*i], pos[3*i+1], pos[3*i+2]]
    poly = []; matidx = []
    for si, t in enumerate(tris):
        for k in range(0, len(t) - 2, 3):
            a, b2, c = t[k], t[k+1], t[k+2]
            poly += [a, c, -b2 - 1]; matidx.append(si)
    g = [node("Vertices", [('d', V)]), node("PolygonVertexIndex", [('i', poly)]), node("GeometryVersion", [('I', 124)])]
    layer = [node("Version", [('I', 100)])]
    if nrm:
        N = []
        for i in range(vc): N += [-nrm[3*i], nrm[3*i+1], nrm[3*i+2]]
        g.append(node("LayerElementNormal", [('I', 0)], [node("Version", [('I', 101)]), node("Name", [S("")]),
            node("MappingInformationType", [S("ByVertice")]), node("ReferenceInformationType", [S("Direct")]), node("Normals", [('d', N)])]))
        layer.append(node("LayerElement", (), [node("Type", [S("LayerElementNormal")]), node("TypedIndex", [('I', 0)])]))
    if uv:
        Uv = []
        for i in range(vc): Uv += [uv[2*i], uv[2*i+1]]
        UI = [(-v - 1 if v < 0 else v) for v in poly]
        g.append(node("LayerElementUV", [('I', 0)], [node("Version", [('I', 101)]), node("Name", [S("UVMap")]),
            node("MappingInformationType", [S("ByPolygonVertex")]), node("ReferenceInformationType", [S("IndexToDirect")]),
            node("UV", [('d', Uv)]), node("UVIndex", [('i', UI)])]))
        layer.append(node("LayerElement", (), [node("Type", [S("LayerElementUV")]), node("TypedIndex", [('I', 0)])]))
    g.append(node("LayerElementMaterial", [('I', 0)], [node("Version", [('I', 101)]), node("Name", [S("")]),
        node("MappingInformationType", [S("ByPolygon")]), node("ReferenceInformationType", [S("IndexToDirect")]), node("Materials", [('i', matidx)])]))
    layer.append(node("LayerElement", (), [node("Type", [S("LayerElementMaterial")]), node("TypedIndex", [('I', 0)])]))
    g.append(node("Layer", [('I', 0)], layer))
    objs.append(node("Geometry", [('L', geo_id), S(mesh_name + "\x00\x01Geometry"), S("Mesh")], g))
    # models
    def lcl(i):
        t, q, s = locals_[i]
        e = quat_euler(mirror_q(q))
        f = float
        return P70(("Lcl Translation", "Lcl Translation", "", "A+", -f(t[0]), f(t[1]), f(t[2])),
                   ("Lcl Rotation", "Lcl Rotation", "", "A+", f(e[0]), f(e[1]), f(e[2])),
                   ("Lcl Scaling", "Lcl Scaling", "", "A+", f(s[0]), f(s[1]), f(s[2])))
    for i, (t, pi) in enumerate(nodes):
        nm = sc.name(t)
        if i == mesh_i: kind = "Mesh"
        elif i in isbone and pi >= 0: kind = "LimbNode"
        elif pi < 0: kind = "Null"
        else: kind = "LimbNode" if i in isbone else "Null"
        objs.append(node("Model", [('L', model_id[i]), S(nm + "\x00\x01Model"), S(kind)],
                         [node("Version", [('I', 232)]), lcl(i), node("Shading", [('C', 1)]), node("Culling", [S("CullingOff")])]))
        if i != mesh_i:
            objs.append(node("NodeAttribute", [('L', attr_id[i]), S(nm + "\x00\x01NodeAttribute"), S("LimbNode" if kind == "LimbNode" else "Null")],
                             [node("TypeFlags", [S("Skeleton" if kind == "LimbNode" else "Null")])]))
            C(attr_id[i], model_id[i])
        C(model_id[i], 0 if pi < 0 else model_id[pi])
    C(geo_id, model_id[mesh_i])
    # materials
    nmat = len(tris)
    for i in range(nmat):
        mid = new()
        objs.append(node("Material", [('L', mid), S("%s_mat%d\x00\x01Material" % (mesh_name, i)), S("")],
                         [node("Version", [('I', 102)]), node("ShadingModel", [S("lambert")]), node("MultiLayer", [('I', 0)])]))
        C(mid, model_id[mesh_i])
    # skin deformer
    objs.append(node("Deformer", [('L', skin_id), S(mesh_name + "\x00\x01Deformer"), S("Skin")],
                     [node("Version", [('I', 101)]), node("Link_DeformAcuracy", [('D', 50.0)]), node("SkinningType", [S("Linear")])]))
    C(skin_id, geo_id)
    meshW = world[mesh_i]
    per_bone = collections.defaultdict(lambda: ([], []))
    for v, ws in enumerate(skin):
        for bi, w in ws:
            if w > 0:
                per_bone[bi][0].append(v); per_bone[bi][1].append(w)
    nb = len(bones)
    for bi in range(nb):
        cid = new()
        ids, wt = per_bone.get(bi, ([], []))
        bp = [[bind[bi][r*4 + c] for c in range(4)] for r in range(4)]
        link = mmul(meshW, minv(bp))
        bname = sc.name(nodes[bone_i[bi]][0])
        tr1 = ident(); tr1[0][3], tr1[1][3], tr1[2][3] = 1.0, 2.0, 3.0
        sc2 = ident(); sc2[0][0] = sc2[1][1] = sc2[2][2] = 2.0
        TM, LM = mirror_m(bp), mirror_m(link)  # Unity's importer takes bindpose straight from Transform
        if EXP == "P1": TM, LM = ident(), tr1
        if EXP == "P2": TM, LM = tr1, ident()
        if EXP == "P3": TM, LM = ident(), sc2
        if EXP == "P4": TM, LM = tr1, tr1
        objs.append(node("Deformer", [('L', cid), S(bname + "\x00\x01SubDeformer"), S("Cluster")],
                         [node("Version", [('I', 100)]), node("Mode", [S("Total1")]), node("UserData", [S(""), S("")]),
                          node("Indexes", [('i', ids)]), node("Weights", [('d', wt)]),
                          node("Transform", [('d', fbxm(TM))]),
                          node("TransformLink", [('d', fbxm(LM))])]))
        C(cid, skin_id)
        C(model_id[bone_i[bi]], cid)
    # bind pose
    bw = {mesh_i: meshW}
    for bi in range(nb):
        bp = [[bind[bi][r*4 + c] for c in range(4)] for r in range(4)]
        bw[bone_i[bi]] = mmul(meshW, minv(bp))
    for i in range(len(nodes)):
        bw.setdefault(i, world[i])
    if "p" not in EXP: objs.append(node("Pose", [('L', new()), S(mesh_name + "\x00\x01Pose"), S("BindPose")],
                     [node("Type", [S("BindPose")]), node("Version", [('I', 100)]), node("NbPoseNodes", [('I', len(bw))])] +
                     [node("PoseNode", (), [node("Node", [('L', model_id[i])]), node("Matrix", [('d', fbxm(mirror_m(m)))])]) for i, m in bw.items()]))
    # animation
    if has_anim:
        clips = []
        for n in ctrl_clips_fn:
            cl = parse_clip(f"{clip_dir}/{n}.anim"); cl["file"] = n; clips.append(cl)
    else:
        clips = []
        anim_nodes = [i for i, (t, _) in enumerate(nodes) if any(c2 == '95' for c2, _ in sc.comps(sc.goof(t)))]
        bases = anim_nodes if anim_nodes else list(range(len(nodes)))
        for cf in sorted(glob.glob(clip_dir + "/*.anim")):
            cl = parse_clip(cf)
            ps = list(cl["curves"])
            if len(ps) < 5: continue
            for bi_ in bases:
                pre = paths[bi_] + "/" if paths[bi_] else ""
                ok = [p for p in ps if pre + p in path2i]
                if len(ok) >= 0.8 * len(ps):
                    cl["curves"] = {pre + p: cl["curves"][p] for p in ok}
                    cl["file"] = os.path.basename(cf)[:-5]; clips.append(cl); break
    bk_path = f"/tmp/unity2fbx/baked/{mesh_name}.json"
    baked = json.load(open(bk_path)) if os.path.exists(bk_path) else {}
    anim_info = []
    take_nodes = []
    for clip in (clips[:1] if 'o' in EXP else clips):
        stack, layer_id = new(), new()
        t0, t1 = clip["start"], clip["stop"]
        objs.append(node("AnimationStack", [('L', stack), S(clip.get("file", clip["name"]) + "\x00\x01AnimStack"), S("")],
                         [P70(("LocalStart", "KTime", "Time", "", L64(round(t0 * TICKS))), ("LocalStop", "KTime", "Time", "", L64(round(t1 * TICKS))),
                              ("ReferenceStart", "KTime", "Time", "", L64(round(t0 * TICKS))), ("ReferenceStop", "KTime", "Time", "", L64(round(t1 * TICKS))))]))
        objs.append(node("AnimationLayer", [('L', layer_id), S("BaseLayer\x00\x01AnimLayer"), S("")], [node("__NULL__")]))
        C(layer_id, stack)
        bk = baked.get(clip.get("file", clip["name"]))
        if bk:
            times = bk["times"]
        else:
            n = max(1, int(round((t1 - t0) * clip["rate"])))
            times = [t0 + i / clip["rate"] for i in range(n)] + [t1]
            if len(times) >= 2 and times[-1] - times[-2] < 1e-6: times.pop(-2)
        ticks = [int(round(t * TICKS)) for t in times]
        if bk:
            src = {}
            for pth, nd in bk["nodes"].items():
                d_ = {}
                if 'p' in nd: d_['bpos'] = nd['p']
                if 'r' in nd: d_['brot'] = nd['r']
                if 's' in nd: d_['bscl'] = nd['s']
                src[pth] = d_
        else:
            src = clip["curves"]
        for pth, cv in src.items():
            if pth not in path2i: continue
            ni = path2i[pth]
            def addcurve(label, prop, comps):
                cn = new()
                objs.append(node("AnimationCurveNode", [('L', cn), S(label + "\x00\x01AnimCurveNode"), S("")],
                                 [P70(("d|X", "Number", "", "A", 0.0), ("d|Y", "Number", "", "A", 0.0), ("d|Z", "Number", "", "A", 0.0))]))
                C(cn, layer_id)
                C(cn, model_id[ni], prop)
                for ax, vals in zip("XYZ", comps):
                    cu = new()
                    objs.append(node("AnimationCurve", [('L', cu), S("\x00\x01AnimCurve"), S("")],
                                     [node("Default", [('D', 0.0)]), node("KeyVer", [('I', 4009)]),
                                      node("KeyTime", [('l', ticks)]), node("KeyValueFloat", [('f', vals)]),
                                      node("KeyAttrFlags", [('i', [8452])]), node("KeyAttrDataFloat", [('f', [0.0, 0.0, struct.unpack('<f', struct.pack('<I', 218434821))[0], 0.0])]),
                                      node("KeyAttrRefCount", [('i', [len(ticks)])])]))
                    C(cu, cn, "d|" + ax)
            if 'pos' in cv or 'bpos' in cv:
                vs = cv['bpos'] if 'bpos' in cv else [evalcurve(cv['pos'], t) for t in times]
                addcurve("T", "Lcl Translation", [[-v[0] for v in vs], [v[1] for v in vs], [v[2] for v in vs]])
            if 'rot' in cv or 'eul' in cv or 'brot' in cv:
                if 'brot' in cv: qs = [tuple(q) for q in cv['brot']]
                elif 'rot' in cv: qs = [tuple(evalcurve(cv['rot'], t)) for t in times]
                else: qs = [euler_zxy_to_quat(evalcurve(cv['eul'], t)) for t in times]
                es = []; prev = None
                for q in qs:
                    e = quat_euler(mirror_q(q))
                    if prev is not None:
                        for c in range(3):
                            while e[c] - prev[c] > 180: e[c] -= 360
                            while e[c] - prev[c] < -180: e[c] += 360
                    es.append(e); prev = e
                addcurve("R", "Lcl Rotation", [[e[c] for e in es] for c in range(3)])
            if 'scl' in cv or 'bscl' in cv:
                vs = cv['bscl'] if 'bscl' in cv else [evalcurve(cv['scl'], t) for t in times]
                addcurve("S", "Lcl Scaling", [[v[c] for v in vs] for c in range(3)])
        take_nodes.append(node("Take", [S(clip.get("file", clip["name"]))], [node("FileName", [S(clip.get("file", clip["name"]) + ".tak")]),
                          node("LocalTime", [('L', int(round(t0 * TICKS))), ('L', int(round(t1 * TICKS)))]),
                          node("ReferenceTime", [('L', int(round(t0 * TICKS))), ('L', int(round(t1 * TICKS)))])]))
        anim_info.append((clip.get("file", clip["name"]), clip["loop"], clip["rate"], t0, t1))
    if 'k' in EXP:
        rm = {o[1][0][1] for o in objs if o[0] in ('Deformer', 'Pose')}
        objs = [o for o in objs if o[0] not in ('Deformer', 'Pose')]
        conns = [c for c in conns if c[1][1][1] not in rm and c[1][2][1] not in rm]
    top = [
        make_defs(objs),
        node("Objects", (), objs), node("Connections", (), conns),
        node("Takes", (), [node("Current", [S("")])] + take_nodes)]
    hdr = bytearray(U.HEADER)
    frate = max([c['rate'] for c in clips], default=24.0)
    if clips:
        k = hdr.find(b'CustomFrameRate')
        k = hdr.find(b'D' + struct.pack('<d', 24.0), k)
        hdr[k+1:k+9] = struct.pack('<d', float(frate))
        k = hdr.find(b'TimeMode')
        k = hdr.find(b'I' + struct.pack('<i', 11), k)
        mode = {24.0: 11, 30.0: 6, 60.0: 3}.get(float(frate), 14)
        hdr[k+1:k+5] = struct.pack('<i', mode)
    out = bytes(hdr)
    for n_ in top: out += ser(n_, len(out))
    out += b"\x00" * 13
    out += bytes([0xfa,0xbc,0xab,0x09,0xd0,0xc8,0xd4,0x66,0xb1,0x76,0xfb,0x83,0x1c,0xf7,0x26,0x7e])
    pad = (-len(out)) % 16
    if pad == 0: pad = 16
    out += b"\x00" * pad + struct.pack('<I', 7400) + b"\x00" * 120
    out += bytes([0xf8,0x5a,0x8c,0x6a,0xde,0xf5,0xd9,0x7e,0xec,0xe9,0x0c,0xe3,0x75,0x8f,0x29,0x0b])
    open(out_path, "wb").write(out)
    return dict(mesh=mesh_name, scene=os.path.relpath(scene_path, A), root=sc.name(root), nodes=len(nodes),
                bones=nb, clips=anim_info, frate=frate)

if __name__ == "__main__":
    import json
    names = sys.argv[2].split(",")
    outdir = sys.argv[1]
    mesh_guid = {os.path.basename(f)[:-11]: guid_of(f) for f in glob.glob(A + '/Mesh/*.asset.meta')}
    clips_by_mesh = json.load(open("/tmp/unity2fbx/clips_by_mesh.json"))
    for nme in names:
        r = export_one(nme, mesh_guid[nme], clips_by_mesh.get(nme, []), f"{outdir}/{nme}.fbx", A + "/AnimationClip")
        print(r)
