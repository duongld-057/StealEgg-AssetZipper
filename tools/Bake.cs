using UnityEngine; using UnityEditor; using System.Linq; using System.Text; using System.Collections.Generic; using System.IO; using System.Globalization;
public static class Bake {
  static string F(float v){ return v.ToString("R", CultureInfo.InvariantCulture); }
  public static void Run() {
    Directory.CreateDirectory("/tmp/unity2fbx/baked");
    var lines = File.ReadAllLines("t_proj3_clips_placeholder".Length>0 ? Path.Combine(Directory.GetCurrentDirectory(), "clips.txt") : "");
    var groups = lines.Where(l=>l.Length>0).Select(l=>l.Split('|')).GroupBy(a=>a[0]);
    foreach (var g in groups) {
      var go = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/F/" + g.Key + ".fbx");
      var sb = new StringBuilder("{");
      bool firstClip = true;
      foreach (var a in g) {
        string cname = a[1]; float rate = float.Parse(a[2], CultureInfo.InvariantCulture), t0 = float.Parse(a[3], CultureInfo.InvariantCulture), t1 = float.Parse(a[4], CultureInfo.InvariantCulture);
        var oc = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/O/" + cname + ".anim");
        if (oc == null) continue;
        var inst = (GameObject)Object.Instantiate(go);
        var bind = AnimationUtility.GetCurveBindings(oc);
        var p0 = bind.Select(x=>x.path).FirstOrDefault(x=>x!="");
        Transform baseT = inst.transform;
        if (p0 != null && inst.transform.Find(p0) == null) { var arm = inst.transform.Find("Armature"); if (arm != null && arm.Find(p0) != null) baseT = arm; else { foreach (var tt in inst.GetComponentsInChildren<Transform>()) if (tt.Find(p0) != null) { baseT = tt; break; } } }
        string prefix = AnimationUtility.CalculateTransformPath(baseT, inst.transform);
        var props = new Dictionary<string, HashSet<string>>();
        foreach (var b in bind) {
          if (!props.ContainsKey(b.path)) props[b.path] = new HashSet<string>();
          if (b.propertyName.StartsWith("m_LocalRotation") || b.propertyName.StartsWith("localEulerAngles")) props[b.path].Add("r");
          else if (b.propertyName.StartsWith("m_LocalPosition")) props[b.path].Add("p");
          else if (b.propertyName.StartsWith("m_LocalScale")) props[b.path].Add("s");
        }
        var paths = props.Keys.Where(p => p == "" ? true : baseT.Find(p) != null).ToList();
        var tr = paths.Select(p => p == "" ? baseT : baseT.Find(p)).ToList();
        int n = Mathf.Max(1, Mathf.RoundToInt((t1 - t0) * rate));
        var ts = new SortedSet<float>(); for (int i=0;i<n;i++) ts.Add(Mathf.Round((t0 + i / rate)*100000f)/100000f); ts.Add(Mathf.Round(t1*100000f)/100000f);
        foreach (var b in bind) { var cvv = AnimationUtility.GetEditorCurve(oc, b); foreach (var kf in cvv.keys) { float kt = Mathf.Round(kf.time*100000f)/100000f; if (kt < t0 || kt > t1) continue; ts.Add(kt); if (kt - 0.0004f > t0) ts.Add(Mathf.Round((kt - 0.0004f)*100000f)/100000f); } }
        var times = ts.ToList();
        var pos = paths.Select(_ => new StringBuilder()).ToList(); var rot = paths.Select(_ => new StringBuilder()).ToList(); var scl = paths.Select(_ => new StringBuilder()).ToList();
        for (int k=0;k<times.Count;k++) {
          oc.SampleAnimation(baseT.gameObject, times[k]);
          for (int i=0;i<paths.Count;i++) {
            var lp = tr[i].localPosition; var lr = tr[i].localRotation; var ls = tr[i].localScale; string sep = k==0?"":",";
            pos[i].Append(sep+"["+F(lp.x)+","+F(lp.y)+","+F(lp.z)+"]"); rot[i].Append(sep+"["+F(lr.x)+","+F(lr.y)+","+F(lr.z)+","+F(lr.w)+"]"); scl[i].Append(sep+"["+F(ls.x)+","+F(ls.y)+","+F(ls.z)+"]");
          }
        }
        if (!firstClip) sb.Append(","); firstClip = false;
        sb.Append("\"" + cname + "\":{\"prefix\":\"" + prefix + "\",\"times\":[" + string.Join(",", times.Select(F)) + "],\"nodes\":{");
        for (int i=0;i<paths.Count;i++) {
          string full = prefix == "" ? paths[i] : (paths[i] == "" ? prefix : prefix + "/" + paths[i]);
          if (i>0) sb.Append(",");
          sb.Append("\"" + full.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\":{");
          var parts = new List<string>();
          if (props[paths[i]].Contains("p")) parts.Add("\"p\":["+pos[i]+"]");
          if (props[paths[i]].Contains("r")) parts.Add("\"r\":["+rot[i]+"]");
          if (props[paths[i]].Contains("s")) parts.Add("\"s\":["+scl[i]+"]");
          sb.Append(string.Join(",", parts) + "}");
        }
        sb.Append("}}");
        Object.DestroyImmediate(inst);
      }
      sb.Append("}");
      File.WriteAllText("/tmp/unity2fbx/baked/" + g.Key + ".json", sb.ToString());
    }
  }
}
