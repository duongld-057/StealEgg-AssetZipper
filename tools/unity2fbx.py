#!/usr/bin/env python3
"""Convert text-serialized Unity Mesh .asset files to ASCII FBX 7.4."""
import os, re, struct, sys, math

def hexb(s):
    return bytes.fromhex(s) if s else b""

def field(txt, name, pos=0):
    m = re.compile(r"^\s*" + re.escape(name) + r":[ \t]*(.*)$", re.M).search(txt, pos)
    return (m.group(1).strip(), m.end()) if m else (None, pos)

def unpack_bits(data, n, bits):
    out = []
    if bits == 0:
        return [0] * n
    acc = 0; have = 0; mask = (1 << bits) - 1; i = 0; ln = len(data)
    for _ in range(n):
        while have < bits:
            acc |= (data[i] if i < ln else 0) << have
            have += 8; i += 1
        out.append(acc & mask)
        acc >>= bits; have -= bits
    return out

def packed(txt, section_start, name, is_float):
    p = txt.find("    " + name + ":", section_start)
    n = int(field(txt, "m_NumItems", p)[0])
    bits = int(field(txt, "m_BitSize", p)[0])
    data = hexb(field(txt, "m_Data", p)[0])
    if n == 0:
        return []
    ints = unpack_bits(data, n, bits)
    if not is_float:
        return ints
    rng = float(field(txt, "m_Range", p)[0]); start = float(field(txt, "m_Start", p)[0])
    sc = rng / ((1 << bits) - 1)
    return [v * sc + start for v in ints]

FMT = {0: ("f", 4), 1: ("e", 2), 2: ("B", 1), 3: ("b", 1), 4: ("H", 2), 5: ("h", 2),
       6: ("B", 1), 7: ("b", 1), 8: ("H", 2), 9: ("h", 2), 10: ("I", 4), 11: ("i", 4)}

def conv(v, fmt):
    if fmt == 2: return v / 255.0
    if fmt == 3: return max(v / 127.0, -1.0)
    if fmt == 4: return v / 65535.0
    if fmt == 5: return max(v / 32767.0, -1.0)
    return v

def parse(path):
    txt = open(path, encoding="utf-8").read()
    name = field(txt, "m_Name")[0]
    # submeshes
    sm_end = txt.find("m_Shapes:")
    subs = []
    for m in re.finditer(r"firstByte: (\d+)\n\s+indexCount: (\d+)\n\s+topology: (\d+)\n\s+baseVertex: (\d+)\n\s+firstVertex: (\d+)\n\s+vertexCount: (\d+)", txt[:sm_end]):
        subs.append(tuple(int(x) for x in m.groups()))
    idx32 = int(field(txt, "m_IndexFormat")[0]) == 1
    comp = int(field(txt, "m_MeshCompression")[0])
    vd = txt.find("m_VertexData:")
    cm = txt.find("m_CompressedMesh:")
    vcount_raw = int(field(txt, "m_VertexCount", vd)[0])
    pos = nrm = uv = None
    skin = None
    bm = re.search(r"m_BindPose:\n(.*?)\n  m_BoneNameHashes", txt, re.S)
    bind = []
    if bm:
        vals = [float(x) for x in re.findall(r"e\d\d: (\S+)", bm.group(1))]
        bind = [vals[i:i+16] for i in range(0, len(vals), 16)]
    if vcount_raw > 0 and comp == 0:
        # raw
        ch_txt = txt[vd:txt.find("m_DataSize:", vd)]
        chans = [tuple(int(x) for x in m.groups()) for m in re.finditer(
            r"stream: (\d+)\n\s+offset: (\d+)\n\s+format: (\d+)\n\s+dimension: (\d+)", ch_txt)]
        raw = hexb(field(txt, "_typelessdata", vd)[0])
        strides = {}
        for s, off, f, d in chans:
            d &= 0xF
            if d: strides[s] = strides.get(s, 0) + FMT[f][1] * d
        soff = {}; cur = 0
        for s in sorted(strides):
            cur = (cur + 15) & ~15
            soff[s] = cur; cur += strides[s] * vcount_raw
        def read(ch, maxdim):
            s, off, f, d = chans[ch]; d &= 0xF
            if d == 0: return None
            code, size = FMT[f]; out = []
            st = strides[s]
            for i in range(vcount_raw):
                b = soff[s] + i * st + off
                vals = struct.unpack_from("<" + code * d, raw, b)
                vals = [conv(v, f) for v in vals][:maxdim]
                vals += [0.0] * (maxdim - len(vals))
                out.extend(vals)
            return out
        pos = read(0, 3); nrm = read(1, 3); uv = read(4, 2)
        if bind and chans[12][3] & 0xF and chans[13][3] & 0xF:
            sw = read(12, 4); si = read(13, 4)
            skin = []
            for i in range(vcount_raw):
                skin.append([(int(si[4*i+k]), float(sw[4*i+k])) for k in range(4) if sw[4*i+k] > 0])
        ib = hexb(field(txt, "m_IndexBuffer")[0])
        isz = 4 if idx32 else 2
        indices = struct.unpack("<%d%s" % (len(ib) // isz, "I" if idx32 else "H"), ib)
        vcount = vcount_raw
        tris = []
        for fb, ic, topo, bv, fv, vc in subs:
            o = fb // isz
            tris.append([indices[o + k] + bv for k in range(ic)])
    else:
        pv = packed(txt, cm, "m_Vertices", True)
        vcount = len(pv) // 3
        pos = pv
        info = int(field(txt, "m_UVInfo", cm)[0])
        if info:
            allu = packed(txt, cm, "m_UV", True); off = 0
            for c in range(8):
                bitsc = (info >> (c * 4)) & 0xF
                if bitsc & 4:
                    dim = 1 + (bitsc & 3)
                    if c == 0:
                        chunk = allu[off:off + vcount * dim]
                        uv = chunk if dim == 2 else [x for i in range(vcount) for x in (chunk[i*dim], chunk[i*dim+1] if dim > 1 else 0.0)]
                    off += vcount * dim
        nx = packed(txt, cm, "m_Normals", True)
        if nx:
            sg = packed(txt, cm, "m_NormalSigns", False)
            nrm = []
            for i in range(vcount):
                x = nx[2*i]; y = nx[2*i+1]
                z = math.sqrt(max(0.0, 1 - x*x - y*y))
                if sg[i] == 0: z = -z
                nrm += [x, y, z]
        wts = packed(txt, cm, "m_Weights", False)
        if wts:
            bis = packed(txt, cm, "m_BoneIndices", False)
            skin = []; cur = []; sm = 0; bp = 0
            for w in wts:
                cur.append((bis[bp], w / 31.0)); bp += 1; sm += w
                if sm >= 31:
                    skin.append(cur); cur = []; sm = 0
                elif len(cur) == 3:
                    cur.append((bis[bp], (31 - sm) / 31.0)); bp += 1
                    skin.append(cur); cur = []; sm = 0
        ti = packed(txt, cm, "m_Triangles", False)
        tris = []
        isz = 4 if idx32 else 2
        for fb, ic, topo, bv, fv, vc in subs:
            o = fb // isz
            tris.append([ti[o + k] + bv for k in range(ic)])
    parse.extra = dict(skin=skin, bind=bind)
    return name, vcount, pos, nrm, uv, tris

def _load_header():
    p = os.path.join(os.path.dirname(os.path.abspath(__file__)), "header.bin")
    return open(p, "rb").read()

V64 = False

def _prop(t, v):
    if t == 'RAW': return v
    if t == 'I': return b'I' + struct.pack('<i', v)
    if t == 'L': return b'L' + struct.pack('<q', v)
    if t == 'D': return b'D' + struct.pack('<d', v)
    if t == 'C': return b'C' + struct.pack('<B', v)
    if t == 'S':
        d = v.encode('utf-8'); return b'S' + struct.pack('<I', len(d)) + d
    if t in ('i', 'd', 'l', 'f'):
        code = 'q' if t == 'l' else t
        data = struct.pack('<%d%s' % (len(v), code), *v)
        return t.encode() + struct.pack('<III', len(v), 0, len(data)) + data
    raise ValueError(t)

def node(name, props=(), children=()):
    return (name, list(props), list(children))

def ser(n, off):
    name, props, ch = n
    pb = b"".join(_prop(t, v) for t, v in props)
    nb = name.encode()
    hl = (25 if V64 else 13) + len(nb)
    nul = 25 if V64 else 13
    body = b""; cur = off + hl + len(pb)
    for c in ch:
        if c[0] == '__NULL__': continue
        cb = ser(c, cur); body += cb; cur += len(cb)
    if ch:
        body += b"\x00" * nul; cur += nul
    if V64:
        return struct.pack('<QQQ', cur, len(props), len(pb)) + struct.pack('<B', len(nb)) + nb + pb + body
    return struct.pack('<III', cur, len(props), len(pb)) + struct.pack('<B', len(nb)) + nb + pb + body

class L64(int):
    pass

def P70(*items):
    return node("Properties70", (), [node("P", [('S', x) if isinstance(x, str) else (('L', int(x)) if isinstance(x, L64) else ((('I', x) if -2**31 <= x < 2**31 else ('L', x)) if isinstance(x, int) else ('D', x))) for x in it]) for it in items] or [('__NULL__', [], [])])

HEADER = _load_header()

def write_fbx(path, name, vcount, pos, nrm, uv, tris):
    # Unity (left-handed) -> FBX (right-handed): negate X, reverse winding
    V = []
    for i in range(vcount):
        V += [-pos[3*i], pos[3*i+1], pos[3*i+2]]
    poly = []; matidx = []
    for si, t in enumerate(tris):
        for k in range(0, len(t) - 2, 3):
            a, b, c = t[k], t[k+1], t[k+2]
            poly += [a, c, -b - 1]
            matidx.append(si)
    nmat = len(tris)
    gid, mid = 1000001, 1000002
    S = lambda v: ('S', v)
    g = [node("Vertices", [('d', V)]), node("PolygonVertexIndex", [('i', poly)]),
         node("GeometryVersion", [('I', 124)])]
    layer = [node("Version", [('I', 100)])]
    if nrm:
        N = []
        for i in range(vcount):
            N += [-nrm[3*i], nrm[3*i+1], nrm[3*i+2]]
        g.append(node("LayerElementNormal", [('I', 0)], [node("Version", [('I', 101)]), node("Name", [S("")]),
            node("MappingInformationType", [S("ByVertice")]), node("ReferenceInformationType", [S("Direct")]),
            node("Normals", [('d', N)])]))
        layer.append(node("LayerElement", (), [node("Type", [S("LayerElementNormal")]), node("TypedIndex", [('I', 0)])]))
    if uv:
        U = []
        for i in range(vcount):
            U += [uv[2*i], uv[2*i+1]]
        UI = [(-v - 1 if v < 0 else v) for v in poly]
        g.append(node("LayerElementUV", [('I', 0)], [node("Version", [('I', 101)]), node("Name", [S("UVMap")]),
            node("MappingInformationType", [S("ByPolygonVertex")]), node("ReferenceInformationType", [S("IndexToDirect")]),
            node("UV", [('d', U)]), node("UVIndex", [('i', UI)])]))
        layer.append(node("LayerElement", (), [node("Type", [S("LayerElementUV")]), node("TypedIndex", [('I', 0)])]))
    g.append(node("LayerElementMaterial", [('I', 0)], [node("Version", [('I', 101)]), node("Name", [S("")]),
        node("MappingInformationType", [S("ByPolygon")]), node("ReferenceInformationType", [S("IndexToDirect")]),
        node("Materials", [('i', matidx)])]))
    layer.append(node("LayerElement", (), [node("Type", [S("LayerElementMaterial")]), node("TypedIndex", [('I', 0)])]))
    g.append(node("Layer", [('I', 0)], layer))
    objs = [node("Geometry", [('L', gid), S(name + "\x00\x01Geometry"), S("Mesh")], g),
            node("Model", [('L', mid), S(name + "\x00\x01Model"), S("Mesh")],
                 [node("Version", [('I', 232)]), P70(), node("Shading", [('C', 1)]), node("Culling", [S("CullingOff")])])]
    for i in range(nmat):
        objs.append(node("Material", [('L', 2000000 + i), S("%s_mat%d\x00\x01Material" % (name, i)), S("")],
                         [node("Version", [('I', 102)]), node("ShadingModel", [S("lambert")]), node("MultiLayer", [('I', 0)])]))
    conns = [node("C", [S("OO"), ('L', mid), ('L', 0)]), node("C", [S("OO"), ('L', gid), ('L', mid)])]
    for i in range(nmat):
        conns.append(node("C", [S("OO"), ('L', 2000000 + i), ('L', mid)]))
    top = [
        node("Definitions", (), [node("Version", [('I', 100)]), node("Count", [('I', 3 + nmat)]),
             node("ObjectType", [S("Geometry")], [node("Count", [('I', 1)])]),
             node("ObjectType", [S("Model")], [node("Count", [('I', 1)])]),
             node("ObjectType", [S("Material")], [node("Count", [('I', nmat)])])]),
        node("Objects", (), objs),
        node("Connections", (), conns),
        node("Takes", (), [node("Current", [S("")])]),
    ]
    out = HEADER
    for n in top:
        out += ser(n, len(out))
    out += b"\x00" * 13
    out += bytes([0xfa,0xbc,0xab,0x09,0xd0,0xc8,0xd4,0x66,0xb1,0x76,0xfb,0x83,0x1c,0xf7,0x26,0x7e])
    pad = (-len(out)) % 16
    if pad == 0: pad = 16
    out += b"\x00" * pad
    out += struct.pack('<I', 7400) + b"\x00" * 120
    out += bytes([0xf8,0x5a,0x8c,0x6a,0xde,0xf5,0xd9,0x7e,0xec,0xe9,0x0c,0xe3,0x75,0x8f,0x29,0x0b])
    open(path, "wb").write(out)

def main(src, dst):
    os.makedirs(dst, exist_ok=True)
    ok = fail = 0
    for fn in sorted(os.listdir(src)):
        if not fn.endswith(".asset"): continue
        try:
            name, vc, pos, nrm, uv, tris = parse(os.path.join(src, fn))
            if not pos or not any(tris): raise ValueError("empty mesh")
            safe = os.path.splitext(fn)[0]
            write_fbx(os.path.join(dst, safe + ".fbx"), safe.replace('"', ''), vc, pos, nrm, uv, tris)
            ok += 1
        except Exception as e:
            fail += 1; print("FAIL", fn, repr(e))
    print("ok", ok, "fail", fail)

if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
