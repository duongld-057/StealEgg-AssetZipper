import re, sys, json, hashlib, os
BODY = "01000000010000000100000001000000010000000100000001000000010000000100000001000000010000000100000001000000"
def patch_meta(path, entry):
    m = open(path).read()
    clips = entry["clips"]
    if not clips: return False
    fr = entry["frate"]
    items = ""
    for name, loop, rate, t0, t1 in clips:
        iid = int(hashlib.md5((os.path.basename(path) + name).encode()).hexdigest()[:15], 16)
        items += f"""    - serializedVersion: 16
      name: {name}
      takeName: {name}
      internalID: {iid}
      firstFrame: {round(t0 * fr)}
      lastFrame: {round(t1 * fr)}
      wrapMode: 0
      orientationOffsetY: 0
      level: 0
      cycleOffset: 0
      loop: 0
      hasAdditiveReferencePose: 0
      loopTime: {1 if loop else 0}
      loopBlend: 0
      loopBlendOrientation: 0
      loopBlendPositionY: 0
      loopBlendPositionXZ: 0
      keepOriginalOrientation: 0
      keepOriginalPositionY: 1
      keepOriginalPositionXZ: 0
      heightFromFeet: 0
      mirror: 0
      bodyMask: {BODY}
      curves: []
      events: []
      transformMask: []
      maskType: 3
      maskSource: {{instanceID: 0}}
      additiveReferencePoseFrame: 0
"""
    m = re.sub(r"    clipAnimations:.*?\n(?=    isReadable:)", "    clipAnimations:\n" + items, m, count=1, flags=re.S)
    m = re.sub(r"(    resampleCurves:) \d", r"\1 0", m, count=1)
    m = re.sub(r"(    animationCompression:) \d", r"\1 0", m, count=1)
    open(path, "w").write(m)
    return True
if __name__ == "__main__":
    man = json.load(open(sys.argv[1] + "/manifest.json")); dst = sys.argv[2]
    n = 0
    for name, e in man.items():
        p = f"{dst}/{name}.fbx.meta"
        if os.path.exists(p): n += patch_meta(p, e)
    print("patched", n)
