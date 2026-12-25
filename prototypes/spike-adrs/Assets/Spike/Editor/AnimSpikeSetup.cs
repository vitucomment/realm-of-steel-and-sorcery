// PROTOTYPE - NOT FOR PRODUCTION
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Spike.EditorTools
{
    /// <summary>Bloco 3: importa os FBX como Humanoid, cria o clipe aditivo, a cena de revisão e liga o Probe. -executeMethod Spike.EditorTools.AnimSpikeSetup.Run</summary>
    public static class AnimSpikeSetup
    {
        public const string Dir = "Assets/Spike/Art/";

        static void Import(string name, bool additiveCopy)
        {
            var path = Dir + name + ".fbx";
            var imp = (ModelImporter)AssetImporter.GetAtPath(path);
            imp.animationType = ModelImporterAnimationType.Human;
            imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            imp.animationCompression = ModelImporterAnimationCompression.Off;
            imp.importAnimation = true;
            var src = imp.defaultClipAnimations.First();
            ModelImporterClipAnimation Make(string clipName, bool additive)
            {
                var c = new ModelImporterClipAnimation
                {
                    name = clipName, takeName = src.takeName, firstFrame = src.firstFrame, lastFrame = src.lastFrame,
                    lockRootRotation = true, lockRootHeightY = true, lockRootPositionXZ = true, // tudo assado na pose (applyRootMotion=false no ADR-002)
                    keepOriginalOrientation = true, keepOriginalPositionY = true, keepOriginalPositionXZ = true,
                    hasAdditiveReferencePose = additive, additiveReferencePoseFrame = src.firstFrame,
                };
                return c;
            }
            imp.clipAnimations = additiveCopy ? new[] { Make(name, false), Make(name + "Additive", true) } : new[] { Make(name, false) };
            imp.SaveAndReimport();
            var desc = imp.humanDescription;
            if (!desc.human.Any(h => h.humanName == "Chest"))
            {
                desc.human = desc.human.Concat(new[] { new HumanBone { humanName = "Chest", boneName = "Chest", limit = new HumanLimit { useDefaultValues = true } } }).ToArray();
                imp.humanDescription = desc; imp.SaveAndReimport();
            }
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path); var anim = go.GetComponent<Animator>();
            Debug.Log($"ANIM_IMPORT {name} avatarValid={anim && anim.avatar && anim.avatar.isValid} human={anim && anim.avatar && anim.avatar.isHuman} clips={string.Join(",", AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(x => !x.name.StartsWith("__")).Select(x => x.name + ":" + x.length.ToString("F3") + (x.humanMotion ? ":human" : "")))}");
        }

        /// <summary>Carrega um clipe importado pelo nome.</summary>
        public static AnimationClip Clip(string fbx, string clip) => AssetDatabase.LoadAllAssetsAtPath(Dir + fbx + ".fbx").OfType<AnimationClip>().First(c => c.name == clip);
        /// <summary>Modelo (Combo.fbx).</summary>
        public static GameObject Model() => AssetDatabase.LoadAssetAtPath<GameObject>(Dir + "Combo.fbx");

        static void Wire(UnityEngine.Object target)
        {
            var so = new SerializedObject(target);
            if (so.FindProperty("_model") != null) so.FindProperty("_model").objectReferenceValue = Model();
            if (so.FindProperty("_animModel") != null) so.FindProperty("_animModel").objectReferenceValue = Model();
            so.FindProperty("_twoHand").objectReferenceValue = Clip("TwoHand", "TwoHand");
            so.FindProperty("_step").objectReferenceValue = Clip("Step", "Step");
            so.FindProperty("_combo").objectReferenceValue = Clip("Combo", "Combo");
            so.FindProperty("_comboAdditive").objectReferenceValue = Clip("Combo", "ComboAdditive");
            so.ApplyModifiedPropertiesWithoutUndo();
        }


        public static void Run()
        {
            Import("Combo", true); Import("Step", false); Import("TwoHand", false);
            // cena de revisão
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var cam = UnityEngine.Object.FindAnyObjectByType<Camera>(); cam.transform.SetPositionAndRotation(new Vector3(0, 1.4f, -5.5f), Quaternion.Euler(8, 0, 0));
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.name = "Chao"; floor.transform.localScale = new Vector3(2, 1, 2);
            var review = new GameObject("AnimationReview").AddComponent<Spike.AnimationReview>(); Wire(review);
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/AnimationReview.unity");
            // Probe com referências para o custo no player
            var probe = EditorSceneManager.OpenScene("Assets/Scenes/Probe.unity");
            var pp = UnityEngine.Object.FindAnyObjectByType<Spike.PlayerProbe>(); Wire(pp); EditorUtility.SetDirty(pp);
            EditorSceneManager.SaveScene(probe);
            var scenes = EditorBuildSettings.scenes.ToList();
            if (!scenes.Any(s => s.path == "Assets/Scenes/AnimationReview.unity")) scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/AnimationReview.unity", true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("ANIM_SETUP_DONE");
        }
    }
}
