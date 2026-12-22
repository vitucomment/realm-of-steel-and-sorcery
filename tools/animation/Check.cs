using UnityEngine;
using UnityEditor;
using System.Linq;
public static class Check {
    public static void Run() {
        const string path = "Assets/Strike.fbx";
        var importer = (ModelImporter)AssetImporter.GetAtPath(path);
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.importAnimation = true;
        importer.SaveAndReimport();
        var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
            .First(c => !c.name.StartsWith("__"));
        var obj = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
        var parts = obj.GetComponentsInChildren<Transform>();
        var blade = parts.First(p => p.name == "Blade");
        var foot = parts.First(p => p.name == "Foot");
        clip.SampleAnimation(obj, 0);
        var start = blade.position;
        var anchor = foot.position;
        float drift = 0, travel = 0;
        for (int i=0; i<=48; i++) {
            clip.SampleAnimation(obj, i/30f);
            drift = Mathf.Max(drift, Vector3.Distance(anchor, foot.position));
            travel = Mathf.Max(travel, Vector3.Distance(start, blade.position));
        }
        Debug.Log($"STRIKE duration={clip.length} drift={drift} travel={travel} return={Vector3.Distance(start,blade.position)}");
        if (Mathf.Abs(clip.length-1.6f)>.01f || travel<.3f || travel>2 || drift>.001f ||
            Vector3.Distance(start,blade.position)>.01f) throw new System.Exception("Invalid clip");
        Debug.Log("STRIKE PASS");
    }
}
