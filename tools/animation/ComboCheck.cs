using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public static class ComboCheck {
    public static void Run() {
        const string path = "Assets/Combo.fbx";
        var imp = (ModelImporter)AssetImporter.GetAtPath(path);
        imp.animationType = ModelImporterAnimationType.Human;
        imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        imp.animationCompression = ModelImporterAnimationCompression.Off;
        imp.importAnimation = true;
        var clips = imp.defaultClipAnimations;
        foreach(var c in clips) {
            c.lockRootRotation = c.lockRootHeightY = c.lockRootPositionXZ = true;
            c.keepOriginalOrientation = c.keepOriginalPositionY = c.keepOriginalPositionXZ = true;
        }
        imp.clipAnimations=clips;
        imp.SaveAndReimport();
        var desc = imp.humanDescription;
        if (!desc.human.Any(h=>h.humanName=="Chest")) {
            var chest = new HumanBone { humanName="Chest", boneName="Chest", limit=new HumanLimit { useDefaultValues=true } };
            desc.human = desc.human.Concat(new[]{chest}).ToArray();
            imp.humanDescription = desc;
            imp.SaveAndReimport();
        }
        var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
            .First(c => !c.name.StartsWith("__"));
        var actor = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
        var anim = actor.GetComponent<Animator>();
        if (!anim || !anim.avatar || !anim.avatar.isValid || !anim.isHuman || !clip.humanMotion)
            throw new Exception("COMBO invalid Humanoid");
        anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        anim.applyRootMotion = true;
        anim.Rebind();
        var hand = anim.GetBoneTransform(HumanBodyBones.RightHand);
        var foot = anim.GetBoneTransform(HumanBodyBones.LeftFoot);
        var other = anim.GetBoneTransform(HumanBodyBones.RightFoot);
        var sword = actor.GetComponentsInChildren<Transform>().First(t=>t.name=="Sword");
        var samples = new System.Collections.Generic.List<string>();
        var bones = Enum.GetValues(typeof(HumanBodyBones)).Cast<HumanBodyBones>()
            .Where(x => x!=HumanBodyBones.LastBone && anim.GetBoneTransform(x)!=null).ToArray();
        var graph = PlayableGraph.Create("Combo QA");
        try {
            var player = AnimationClipPlayable.Create(graph, clip);
            AnimationPlayableOutput.Create(graph,"Body",anim).SetSourcePlayable(player);
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            graph.Play();
            var origin = Vector3.zero;
            var a = Vector3.zero;
            var b = Vector3.zero;
            float drift=0, light=0, heavy=0;
            for(int i=0;i<=72;i++) {
                player.SetTime(i/30.0);
                graph.Evaluate(0);
                if (i==0) { origin=hand.position; a=foot.position; b=other.position; }
                drift=Mathf.Max(drift,Vector3.Distance(a,foot.position),Vector3.Distance(b,other.position));
                var points = bones.Select(x => JsonUtility.ToJson(anim.GetBoneTransform(x).position)).ToList();
                points.Add(JsonUtility.ToJson(sword.position));
                points.Add(JsonUtility.ToJson(sword.position + sword.up*.86f));
                samples.Add("[" + string.Join(",",points) + "]");
                var d=Vector3.Distance(origin,hand.position);
                if (i==12) light=d;
                if (i==50) heavy=d;
            }
            var end=Vector3.Distance(origin,hand.position);
            Debug.Log($"COMBO Humanoid duration={clip.length} light={light} heavy={heavy} drift={drift} return={end}");
            if (!(Mathf.Abs(clip.length-2.4f)<.01f && light>.15f && heavy>.15f && drift<.03f && end<.015f))
                throw new Exception("COMBO metrics failed");
            var names = bones.Select(x => x.ToString()).Concat(new[]{"Sword","Tip"});
            var data = "{\"names\":[\"" + string.Join("\",\"",names) + "\"],\"frames\":[" + string.Join(",",samples) + "]}";
            System.IO.File.WriteAllText("Assets/../samples.json",data);
            Debug.Log("COMBO PASS");
        } finally { graph.Destroy(); }
    }
}




