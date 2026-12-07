import os, re
A = "/Users/jakelee.057/Downloads/Roblox/StealEggs/ExportedProject/Assets"

def load(path):
    t = open(path, encoding="utf-8", errors="ignore").read()
    parts = re.split(r"^--- !u!(\d+) &(-?\d+)([^\n]*)\n", t, flags=re.M)
    D = {}
    for i in range(1, len(parts), 4):
        D[parts[i+1]] = (parts[i], parts[i+3], "stripped" in parts[i+2])
    return D

def fid(body, key):
    m = re.search(r"^\s*%s: \{fileID: (-?\d+)(?:, guid: (\w+))?" % key, body, re.M)
    return (m.group(1), m.group(2)) if m else (None, None)

def vec(body, key, n=3):
    m = re.search(r"^\s*%s: \{(.*?)\}" % key, body, re.M)
    vals = dict((k, float(v)) for k, v in re.findall(r"(\w): (\S+?)(?:,|$)", m.group(1)))
    return [vals[k] for k in "xyzw"[:n]]

def guid_of(metapath):
    return re.search(r"guid: (\w+)", open(metapath).read()).group(1)
