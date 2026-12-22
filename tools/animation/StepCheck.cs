using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

/// <summary>
/// Imports a clip FBX (default Step.fbx; pass -clip Name -tip metres) as Humanoid with XZ root motion from the centre of mass, plays it
/// frame by frame with root motion applied, and writes world-space samples for
/// step_review.py. Metrics (foot drift, travel, tip error) are judged in Python.
/// </summary>
public static class StepCheck {
    const int Frames = 73;

    static string Arg(string name, string fallback) {
        var args = Environment.GetCommandLineArgs();
        var i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : fallback;
    }

    /// <summary>Batch entry point: -executeMethod StepCheck.Run [-clip Name] [-tip metres]</summary>
    public static void Run() {
        var name = Arg("-clip", "Step");
        var tip = float.Parse(Arg("-tip", "0.86"), System.Globalization.CultureInfo.InvariantCulture);
        var Path = "Assets/" + name + ".fbx";
        var imp = (ModelImporter)AssetImporter.GetAtPath(Path);
        imp.animationType = ModelImporterAnimationType.Human;
        imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        imp.animationCompression = ModelImporterAnimationCompression.Off;
        imp.importAnimation = true;
        var clips = imp.defaultClipAnimations;
        foreach (var c in clips) {
            // Travel leaves the pose and drives the GameObject; height and facing stay baked.
            c.lockRootPositionXZ = false;
            c.keepOriginalPositionXZ = false;
            c.lockRootRotation = c.lockRootHeightY = true;
            c.keepOriginalOrientation = c.keepOriginalPositionY = true;
        }
        imp.clipAnimations = clips;
        imp.SaveAndReimport();
        var desc = imp.humanDescription;
        if (!desc.human.Any(h => h.humanName == "Chest")) {
            var chest = new HumanBone { humanName = "Chest", boneName = "Chest", limit = new HumanLimit { useDefaultValues = true } };
            desc.human = desc.human.Concat(new[] { chest }).ToArray();
            imp.humanDescription = desc;
            imp.SaveAndReimport();
        }
        // Surface the importer's warning text (the Editor only shows it in Import Messages).
        foreach (var prop in typeof(ModelImporter).GetProperties(System.Reflection.BindingFlags.Instance
                     | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
                     .Where(x => x.Name.Contains("Warning") || x.Name.Contains("Error"))) {
            object value;
            try { value = prop.GetValue(imp); } catch { continue; }
            var text = value is string[] list ? string.Join(" | ", list) : value as string;
            if (!string.IsNullOrEmpty(text)) Debug.Log($"STEP import {prop.Name}: {text}");
        }
        var clip = AssetDatabase.LoadAllAssetsAtPath(Path).OfType<AnimationClip>()
            .First(c => !c.name.StartsWith("__"));
        var actor = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Path));
        var anim = actor.GetComponent<Animator>();
        if (!anim || !anim.avatar || !anim.avatar.isValid || !anim.isHuman || !clip.humanMotion)
            throw new Exception("STEP invalid Humanoid");
        if (Mathf.Abs(clip.length - (Frames - 1) / 30f) > .01f)
            throw new Exception("STEP unexpected clip length " + clip.length);
        anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        anim.applyRootMotion = true;
        anim.Rebind();
        var sword = actor.GetComponentsInChildren<Transform>().First(t => t.name == "Sword");
        var bones = Enum.GetValues(typeof(HumanBodyBones)).Cast<HumanBodyBones>()
            .Where(x => x != HumanBodyBones.LastBone && anim.GetBoneTransform(x) != null).ToArray();
        var samples = new List<string>();
        var roots = new List<string>();
        var graph = PlayableGraph.Create("Step QA");
        try {
            var player = AnimationClipPlayable.Create(graph, clip);
            AnimationPlayableOutput.Create(graph, "Body", anim).SetSourcePlayable(player);
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            graph.Play();
            player.SetTime(0);
            for (int i = 0; i < Frames; i++) {
                // Advance by real deltas so the Animator accumulates root motion.
                graph.Evaluate(i == 0 ? 0 : 1f / 30f);
                var points = bones.Select(x => JsonUtility.ToJson(anim.GetBoneTransform(x).position)).ToList();
                points.Add(JsonUtility.ToJson(sword.position));
                points.Add(JsonUtility.ToJson(sword.position + sword.up * tip));
                samples.Add("[" + string.Join(",", points) + "]");
                roots.Add(JsonUtility.ToJson(actor.transform.position));
            }
            Debug.Log($"STEP Humanoid clip={name} duration={clip.length} root_end={actor.transform.position}");
            var names = bones.Select(x => x.ToString()).Concat(new[] { "Sword", "Tip" });
            var data = "{\"names\":[\"" + string.Join("\",\"", names) + "\"],\"frames\":[" + string.Join(",", samples)
                + "],\"root\":[" + string.Join(",", roots) + "]}";
            System.IO.File.WriteAllText("Assets/../" + name.ToLowerInvariant() + "-samples.json", data);
            Debug.Log("STEP SAMPLED");
        } finally { graph.Destroy(); }
    }
}
