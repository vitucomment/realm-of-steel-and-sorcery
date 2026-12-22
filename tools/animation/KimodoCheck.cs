using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

/// <summary>
/// Imports Kimodo.fbx (SOMA skeleton) as Humanoid with an explicit bone map, then plays
/// its clip on the Fencer mannequin (Assets/Step.fbx) through Humanoid retargeting with
/// root motion, writing world-space samples to kimodo-samples.json for kimodo_review.py.
/// </summary>
public static class KimodoCheck {
    const string Source = "Assets/Kimodo.fbx";
    const string Rest = "Assets/KimodoRest.fbx";
    const string Target = "Assets/Step.fbx";

    // SOMA joint names -> Unity human bones. SOMA calls the thigh "Leg" and the calf "Shin".
    static readonly (string human, string bone)[] Map = {
        ("Hips","Hips"),("Spine","Spine1"),("Chest","Spine2"),("UpperChest","Chest"),
        ("Neck","Neck1"),("Head","Head"),("Jaw","Jaw"),("LeftEye","LeftEye"),("RightEye","RightEye"),
        ("LeftShoulder","LeftShoulder"),("LeftUpperArm","LeftArm"),("LeftLowerArm","LeftForeArm"),("LeftHand","LeftHand"),
        ("RightShoulder","RightShoulder"),("RightUpperArm","RightArm"),("RightLowerArm","RightForeArm"),("RightHand","RightHand"),
        ("LeftUpperLeg","LeftLeg"),("LeftLowerLeg","LeftShin"),("LeftFoot","LeftFoot"),("LeftToes","LeftToeBase"),
        ("RightUpperLeg","RightLeg"),("RightLowerLeg","RightShin"),("RightFoot","RightFoot"),("RightToes","RightToeBase"),
    };

    /// <summary>Batch entry point: -executeMethod KimodoCheck.Run</summary>
    public static void Run() {
        // 1. Avatar from the T-pose-only FBX, with the explicit SOMA bone map.
        var restImp = (ModelImporter)AssetImporter.GetAtPath(Rest);
        var restModel = AssetDatabase.LoadAssetAtPath<GameObject>(Rest);
        var restArm = restModel.GetComponentsInChildren<Transform>(true).First(t => t.name == "LeftArm");
        var restFore = restModel.GetComponentsInChildren<Transform>(true).First(t => t.name == "LeftForeArm");
        Debug.Log($"KIMODO rest LeftArm->ForeArm dir={(restFore.position-restArm.position).normalized}");
        restImp.animationType = ModelImporterAnimationType.Human;
        restImp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        restImp.importAnimation = false;
        var desc = restImp.humanDescription;
        desc.human = Map.Select(m => new HumanBone { humanName = m.human, boneName = m.bone,
            limit = new HumanLimit { useDefaultValues = true } }).ToArray();
        desc.skeleton = restModel.GetComponentsInChildren<Transform>(true).Select(t => new SkeletonBone {
            name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale }).ToArray();
        restImp.humanDescription = desc;
        restImp.SaveAndReimport();
        var restAvatar = AssetDatabase.LoadAllAssetsAtPath(Rest).OfType<Avatar>().FirstOrDefault();
        if (!restAvatar || !restAvatar.isValid || !restAvatar.isHuman) throw new Exception("KIMODO invalid T-pose Avatar");

        // 2. The animated FBX borrows that Avatar.
        var imp = (ModelImporter)AssetImporter.GetAtPath(Source);
        imp.animationType = ModelImporterAnimationType.Human;
        imp.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
        imp.sourceAvatar = restAvatar;
        imp.animationCompression = ModelImporterAnimationCompression.Off;
        imp.importAnimation = true;
        var model = restModel;
        var clips = imp.defaultClipAnimations;
        foreach (var c in clips) {
            c.lockRootPositionXZ = false;
            c.keepOriginalPositionXZ = false;
            c.lockRootRotation = c.lockRootHeightY = true;
            c.keepOriginalOrientation = c.keepOriginalPositionY = true;
        }
        imp.clipAnimations = clips;
        imp.SaveAndReimport();
        foreach (var prop in typeof(ModelImporter).GetProperties(System.Reflection.BindingFlags.Instance
                     | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
                     .Where(x => x.Name.Contains("Warning") || x.Name.Contains("Error"))) {
            object value;
            try { value = prop.GetValue(imp); } catch { continue; }
            var text = value is string[] list ? string.Join(" | ", list) : value as string;
            if (!string.IsNullOrEmpty(text)) Debug.Log($"KIMODO import {prop.Name}: {text}");
        }
        var avatar = restAvatar;
        var clip = AssetDatabase.LoadAllAssetsAtPath(Source).OfType<AnimationClip>().First(c => !c.name.StartsWith("__"));
        if (!avatar || !avatar.isValid || !avatar.isHuman || !clip.humanMotion)
            throw new Exception("KIMODO invalid Humanoid source");
        int frames = Mathf.RoundToInt(clip.length * 30) + 1;
        var probe = UnityEngine.Object.Instantiate(model);
        var probeAnim = probe.GetComponent<Animator>() ?? probe.AddComponent<Animator>();
        probeAnim.avatar = avatar;
        probeAnim.Rebind();
        Debug.Log($"KIMODO humanScale source={probeAnim.humanScale} rootScale={probe.transform.localScale} ");
        var sourceScale = probeAnim.humanScale;
        UnityEngine.Object.DestroyImmediate(probe);
        var footIK = !Environment.GetCommandLineArgs().Contains("-nofootik");  // Unity default; off slides 15 cm

        var contacts = JsonUtility.FromJson<Contacts>(System.IO.File.ReadAllText("../kimodo/contacts.json"));
        if (contacts.left.Length != frames || contacts.right.Length != frames)
            throw new Exception($"KIMODO contacts cover {contacts.left.Length} frames, clip has {frames}");
        // Pass 1: plain retarget, to learn where each foot lands. Pass 2: pin it there.
        var free = Play(clip, footIK, frames, null, null);
        var pin = new[] { Pins(contacts.left, free.left), Pins(contacts.right, free.right) };
        var locked = Play(clip, footIK, frames, pin, free);
        Debug.Log($"KIMODO retarget footIK={footIK} footLock=on targetHumanScale={locked.humanScale} frames={frames} duration={clip.length} root_end={locked.rootEnd}");
        var data = "{\"names\":[\"" + string.Join("\",\"", locked.names) + "\"],\"frames\":[" + string.Join(",", locked.samples)
            + "],\"root\":[" + string.Join(",", locked.roots) + "],\"unlocked\":{\"LeftFoot\":[" + string.Join(",", free.left.Select(v => JsonUtility.ToJson(v)))
            + "],\"RightFoot\":[" + string.Join(",", free.right.Select(v => JsonUtility.ToJson(v))) + "]},\"humanScale\":{\"source\":"
            + sourceScale.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",\"target\":"
            + locked.humanScale.ToString(System.Globalization.CultureInfo.InvariantCulture) + "}}";
        System.IO.File.WriteAllText("Assets/../kimodo-samples.json", data);
        Debug.Log("KIMODO SAMPLED");
    }

    [Serializable] class Contacts { public int[] left; public int[] right; }

    class Take {
        public List<string> samples = new List<string>(), roots = new List<string>();
        public List<Vector3> left = new List<Vector3>(), right = new List<Vector3>();
        public string[] names; public float humanScale; public Vector3 rootEnd;
    }

    /// <summary>
    /// Per frame: where the ankle should be (the landing spot of its contact window) and how
    /// strongly to pin it, ramping over EdgeFrames before and after each window to avoid pops.
    /// </summary>
    static (Vector3 target, float weight)[] Pins(int[] contact, List<Vector3> ankle) {
        const int EdgeFrames = 3;
        var n = contact.Length;
        var pins = new (Vector3, float)[n];
        for (int a = 0; a < n; a++) {
            if (contact[a] == 0 || (a > 0 && contact[a - 1] == 1)) continue;
            int b = a;
            while (b + 1 < n && contact[b + 1] == 1) b++;
            var spot = ankle[a];
            for (int f = Mathf.Max(0, a - EdgeFrames); f <= Mathf.Min(n - 1, b + EdgeFrames); f++) {
                float w = f < a ? 1f - (a - f) / (EdgeFrames + 1f) : f > b ? 1f - (f - b) / (EdgeFrames + 1f) : 1f;
                if (w > pins[f].Item2) pins[f] = (spot, w);
            }
        }
        return pins;
    }

    /// <summary>Animation job: shifts each foot IK goal by the given offset and re-solves IK.</summary>
    struct FootLockJob : IAnimationJob {
        public Vector3 leftOffset, rightOffset;
        public void ProcessRootMotion(AnimationStream stream) { }
        public void ProcessAnimation(AnimationStream stream) {
            var human = stream.AsHuman();
            human.SetGoalPosition(AvatarIKGoal.LeftFoot, human.GetGoalPosition(AvatarIKGoal.LeftFoot) + leftOffset);
            human.SetGoalPosition(AvatarIKGoal.RightFoot, human.GetGoalPosition(AvatarIKGoal.RightFoot) + rightOffset);
            human.SetGoalWeightPosition(AvatarIKGoal.LeftFoot, 1);
            human.SetGoalWeightPosition(AvatarIKGoal.RightFoot, 1);
            human.SolveIK();
        }
    }

    static Take Play(AnimationClip clip, bool footIK, int frames, (Vector3 target, float weight)[][] pin, Take free) {
        var actor = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Target));
        var anim = actor.GetComponent<Animator>();
        if (!anim || !anim.isHuman) throw new Exception("KIMODO Fencer is not Humanoid; run Test-Step.ps1 first");
        anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        anim.applyRootMotion = true;
        anim.Rebind();
        var leftFoot = anim.GetBoneTransform(HumanBodyBones.LeftFoot);
        var rightFoot = anim.GetBoneTransform(HumanBodyBones.RightFoot);
        var sword = actor.GetComponentsInChildren<Transform>().First(t => t.name == "Sword");
        var bones = Enum.GetValues(typeof(HumanBodyBones)).Cast<HumanBodyBones>()
            .Where(x => x != HumanBodyBones.LastBone && anim.GetBoneTransform(x) != null).ToArray();
        var take = new Take { names = bones.Select(x => x.ToString()).Concat(new[] { "Sword", "Tip" }).ToArray() };
        var graph = PlayableGraph.Create("Kimodo QA");
        try {
            var player = AnimationClipPlayable.Create(graph, clip);
            player.SetApplyFootIK(footIK);
            var job = new FootLockJob();
            var script = AnimationScriptPlayable.Create(graph, job, 1);
            graph.Connect(player, 0, script, 0);
            script.SetInputWeight(0, 1);
            AnimationPlayableOutput.Create(graph, "Body", anim).SetSourcePlayable(pin == null ? (Playable)player : script);
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            graph.Play();
            player.SetTime(0);
            for (int i = 0; i < frames; i++) {
                if (pin != null) {
                    // Offset = how far the free retarget would put the ankle from its landing spot.
                    job.leftOffset = (pin[0][i].target - free.left[i]) * pin[0][i].weight;
                    job.rightOffset = (pin[1][i].target - free.right[i]) * pin[1][i].weight;
                    script.SetJobData(job);
                }
                graph.Evaluate(i == 0 ? 0 : 1f / 30f);
                var points = bones.Select(x => JsonUtility.ToJson(anim.GetBoneTransform(x).position)).ToList();
                points.Add(JsonUtility.ToJson(sword.position));
                points.Add(JsonUtility.ToJson(sword.position + sword.up * .86f));
                take.samples.Add("[" + string.Join(",", points) + "]");
                take.roots.Add(JsonUtility.ToJson(actor.transform.position));
                take.left.Add(leftFoot.position);
                take.right.Add(rightFoot.position);
            }
            take.humanScale = anim.humanScale;
            take.rootEnd = actor.transform.position;
        } finally {
            graph.Destroy();
            UnityEngine.Object.DestroyImmediate(actor);
        }
        return take;
    }
}
