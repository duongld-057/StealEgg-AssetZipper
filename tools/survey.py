import sys; sys.path.insert(0,'/tmp/unity2fbx')
from uscene import *
import glob, collections
mesh_guid={guid_of(f):os.path.basename(f)[:-11] for f in glob.glob(A+'/Mesh/*.asset.meta')}
clip_guid={guid_of(f):os.path.basename(f)[:-10] for f in glob.glob(A+'/AnimationClip/*.anim.meta')}
ctrl_guid={guid_of(f):f[:-5] for f in glob.glob(A+'/AnimatorController/*.controller.meta')}
clip_paths={}
for g,n in clip_guid.items():
    t=open(f"{A}/AnimationClip/{n}.anim").read()
    clip_paths[n]=set(re.findall(r"^    path: (.*)$",t,re.M))
def ctrl_clips(cf):
    t=open(cf).read()
    gs=re.findall(r"m_Motion: \{fileID: 7400000, guid: (\w+)",t)
    return sorted({clip_guid[g] for g in gs if g in clip_guid})
def analyze(p,D,smr):
    b=D[smr][1]
    mesh=mesh_guid[fid(b,'m_Mesh')[1]]
    go=fid(b,'m_GameObject')[0]
    bones=re.findall(r"- \{fileID: (-?\d+)\}",re.search(r"m_Bones:\n((?:\s*- \{fileID: -?\d+\}\n)*)",b).group(1))
    go2tr={}; 
    for f,(c,bb,st) in D.items():
        if c=='4': go2tr[fid(bb,'m_GameObject')[0]]=f
    def father(tr): return fid(D[tr][1],'m_Father')[0]
    def goof(tr): return fid(D[tr][1],'m_GameObject')[0]
    def name(tr): return re.search(r"m_Name: (.*)",D[goof(tr)][1]).group(1)
    # root: nearest ancestor with animator
    def comps(g): return [D[c][0] for c in re.findall(r"component: \{fileID: (-?\d+)",D[g][1])]
    tr=go2tr[go]; root=None; chain=[]
    while tr!='0':
        g=goof(tr); chain.append(name(tr))
        if '95' in comps(g): root=tr; break
        tr=father(tr)
    return mesh,go,bones,root,D,go2tr,name,father,goof,comps
res=[]
for p in sorted(os.path.join(r,f) for r,_,fs in os.walk(A) for f in fs if f.endswith(('.unity','.prefab'))):
    D=load(p)
    for f,(c,b,st) in D.items():
        if c=='137' and fid(b,'m_Mesh')[1] in mesh_guid:
            mesh,go,bones,root,D,go2tr,name,father,goof,comps=analyze(p,D,f)
            info=[os.path.relpath(p,A),mesh,len(bones),None]
            if root:
                an=[c for c in comps(goof(root)) if True]
                ab=D[[c for c in re.findall(r"component: \{fileID: (-?\d+)",D[goof(root)][1]) if D[c][0]=='95'][0]][1]
                cg=fid(ab,'m_Controller')[1]
                clips=ctrl_clips(ctrl_guid[cg]) if cg in ctrl_guid else []
                # descendant paths of root
                kids=collections.defaultdict(list)
                for t2,(c2,b2,s2) in D.items():
                    if c2=='4': kids[fid(b2,'m_Father')[0]].append(t2)
                paths=set()
                def walk(t,pre):
                    for k in kids[t]:
                        pp=(pre+'/'+name(k)) if pre else name(k); paths.add(pp); walk(k,pp)
                walk(root,'')
                inroot=0
                for bt in bones:
                    t=bt
                    while t!='0' and t!=root: t=father(t)
                    inroot+= (t==root)
                cm={cn:round(len(clip_paths[cn]&paths)/max(1,len(clip_paths[cn])),2) for cn in clips}
                info[3]=(name(root),inroot,len(paths),cm)
            res.append(info)
import json
cb={}
for r in res:
    if r[3] and r[1] not in cb: cb[r[1]]=sorted(r[3][3].keys())
json.dump(cb,open('/tmp/unity2fbx/clips_by_mesh.json','w'),indent=0)
print(len(cb))
