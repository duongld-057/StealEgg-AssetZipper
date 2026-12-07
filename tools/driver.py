import sys, os, re, json, glob, traceback
sys.path.insert(0,'/tmp/unity2fbx')
import skinfbx as S
from uscene import *
out = sys.argv[1]
os.makedirs(out, exist_ok=True)
mesh_guid = {os.path.basename(f)[:-11]: guid_of(f) for f in glob.glob(A + '/Mesh/*.asset.meta')}
skinned = [n for n in sorted(mesh_guid) if not re.search(r"m_BindPose: \[\]", open(f"{A}/Mesh/{n}.asset", encoding="utf-8").read(200000))]
clips_by_mesh = json.load(open("/tmp/unity2fbx/clips_by_mesh.json"))
print(len(skinned), "skinned")
manifest = {}
for n in skinned:
    try:
        r = S.export_one(n, mesh_guid[n], clips_by_mesh.get(n, []), f"{out}/{n}.fbx", A + "/AnimationClip")
        manifest[n] = r
        print("OK", n, r['root'], r['nodes'], r['bones'], [c[0] for c in r['clips']])
    except Exception as e:
        print("FAIL", n, repr(e)); traceback.print_exc(limit=3)
json.dump(manifest, open(out + "/manifest.json", "w"), indent=1)
