// PROTOTYPE - NOT FOR PRODUCTION
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Spike;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

/// <summary>Bloco 3, ADR-002 (1, 2, 4, 5), com o Humanoid do laboratório (.animation-lab, copiado para Assets/Spike/Art).</summary>
public class AnimationSpikeTests
{
    const string Dir = "Assets/Spike/Art/";
    const double Dt = 1.0 / 60.0;
    static AnimationClip Clip(string fbx, string name) => AssetDatabase.LoadAllAssetsAtPath(Dir + fbx + ".fbx").OfType<AnimationClip>().First(c => c.name == name);

    readonly List<GameObject> _made = new List<GameObject>(); readonly List<ActionGraphRig> _rigs = new List<ActionGraphRig>();
    AnimationClip _two, _step, _combo, _add;

    [SetUp] public void SetUp() { _two = Clip("TwoHand", "TwoHand"); _step = Clip("Step", "Step"); _combo = Clip("Combo", "Combo"); _add = Clip("Combo", "ComboAdditive"); }
    [TearDown] public void TearDown() { foreach (var r in _rigs) r.Dispose(); foreach (var g in _made) UnityEngine.Object.DestroyImmediate(g); _rigs.Clear(); _made.Clear(); }

    (ActionGraphRig rig, Animator anim, Transform[] bones) Actor()
    {
        var go = (GameObject)UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Dir + "Combo.fbx")); _made.Add(go);
        var anim = go.GetComponent<Animator>(); Assert.IsTrue(anim.avatar.isValid && anim.avatar.isHuman, "Avatar Humanoid válido");
        var rig = new ActionGraphRig(anim); _rigs.Add(rig);
        var bones = Enum.GetValues(typeof(HumanBodyBones)).Cast<HumanBodyBones>().Where(b => b != HumanBodyBones.LastBone).Select(anim.GetBoneTransform).Where(t => t != null).ToArray();
        return (rig, anim, bones);
    }
    struct Pose { public Quaternion[] R; public Vector3[] P; }
    static Pose Snap(Transform[] b) => new Pose { R = b.Select(t => t.rotation).ToArray(), P = b.Select(t => t.position).ToArray() };
    static float MaxAngle(Pose a, Pose b) { float m = 0; for (int i = 0; i < a.R.Length; i++) m = Math.Max(m, Quaternion.Angle(a.R[i], b.R[i])); return m; }
    static float MaxDist(Pose a, Pose b) { float m = 0; for (int i = 0; i < a.P.Length; i++) m = Math.Max(m, (a.P[i] - b.P[i]).magnitude); return m; }

    [Test]
    public void ADR002_1_ManualGraphPosesHumanoidWithTwoInputMixAndAdditive()
    {
        var (rig, anim, bones) = Actor();
        var bind = Snap(bones);
        // referência: grafo só com o clipe, avançado por Evaluate(dt) (o caminho do laboratório)
        var refGo = (GameObject)UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Dir + "Combo.fbx")); _made.Add(refGo);
        var refAnim = refGo.GetComponent<Animator>(); refAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var refBones = Enum.GetValues(typeof(HumanBodyBones)).Cast<HumanBodyBones>().Where(b => b != HumanBodyBones.LastBone).Select(refAnim.GetBoneTransform).Where(t => t != null).ToArray();
        var g = PlayableGraph.Create("ref"); g.SetTimeUpdateMode(DirectorUpdateMode.Manual);
        var cp = AnimationClipPlayable.Create(g, _two); cp.SetApplyFootIK(false); AnimationPlayableOutput.Create(g, "o", refAnim).SetSourcePlayable(cp); g.Play(); cp.SetTime(0);
        float maxVsRef = 0, maxFromBind = 0;
        try
        {
            for (int f = 0; f <= 120; f++)
            {
                g.Evaluate(f == 0 ? 0f : (float)Dt);
                rig.SetSlot(ActionGraphRig.Entering, _two, cp.GetTime(), 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); rig.Pose();
                var a = Snap(bones); maxVsRef = Math.Max(maxVsRef, MaxDist(a, Snap(refBones))); maxFromBind = Math.Max(maxFromBind, MaxDist(a, bind));
            }
        }
        finally { g.Destroy(); }
        // mistura de 2 entradas a 50 %: entre as duas poses
        double t = 0.9;
        rig.SetSlot(ActionGraphRig.Entering, _two, t, 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); rig.Pose(); var pa = Snap(bones);
        rig.SetSlot(ActionGraphRig.Entering, _step, t, 1f); rig.Pose(); var pb = Snap(bones);
        rig.SetSlot(ActionGraphRig.Entering, _two, t, 0.5f); rig.SetSlot(ActionGraphRig.Leaving, _step, t, 0.5f); rig.Pose(); var pm = Snap(bones);
        int between = 0, considered = 0;
        for (int i = 0; i < pa.R.Length; i++)
        {
            // por posição: a rotação é inútil com os giros de torção de 180 graus dos clipes (ver ADR002_Diag)
            float ab = (pa.P[i] - pb.P[i]).magnitude; if (ab < 0.02f) continue; considered++;
            if ((pm.P[i] - pa.P[i]).magnitude < ab && (pm.P[i] - pb.P[i]).magnitude < ab) between++;
        }
        // aditiva no quadro de referência não altera a pose
        rig.SetSlot(ActionGraphRig.Entering, _combo, 0, 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); rig.SetAdditive(null, 0, 0); rig.Pose(); var guard = Snap(bones);
        rig.SetAdditive(_add, 0, 1f); rig.Pose(); var guardAdd = Snap(bones);
        float addAtRef = MaxAngle(guard, guardAdd);
        Debug.Log($"ADR002_1 SetTime+Evaluate(0) x Evaluate(dt): desvioMax={maxVsRef * 1000f:F4} mm em 121 quadros; afastamento da pose de bind={maxFromBind * 100f:F1} cm; mistura 50%: {between}/{considered} ossos entre A e B; aditiva no quadro de referência: {addAtRef:F4} graus");
        Assert.That(maxVsRef, Is.LessThan(0.0005f)); Assert.That(maxFromBind, Is.GreaterThan(0.10f), "o grafo posou (não ficou na pose de bind)");
        Assert.That(considered, Is.GreaterThan(3)); Assert.AreEqual(considered, between); Assert.That(addAtRef, Is.LessThan(0.5f));
    }

    static bool UsePositions = true;
    static float MaxJump(ActionGraphRig rig, Transform[] bones, Func<double, bool> apply, double from, double to, out double atT)
    {
        float m = 0; atT = 0; Pose? prev = null;
        for (double t = from; t <= to + 1e-9; t += Dt)
        {
            apply(t); rig.Pose(); var p = Snap(bones);
            if (prev.HasValue) { float j = UsePositions ? MaxDist(prev.Value, p) * 1000f : MaxAngle(prev.Value, p); if (j > m) { m = j; atT = t; } }
            prev = p;
        }
        return m;
    }

    [Test]
    public void ADR002_2_WeightSwapSameFrameHasNoPop()
    {
        var (rig, anim, bones) = Actor();
        const double tB = 0.8, tC = 0.86, fade = 0.12;
        // linha de base: maior variação natural quadro a quadro de cada clipe sozinho
        float natural = 0;
        foreach (var c in new[] { _two, _step, _combo })
            natural = Math.Max(natural, MaxJump(rig, bones, t => { rig.SetSlot(ActionGraphRig.Entering, c, t, 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); rig.SetFrozen(null, 0, 0, null, 0, 0, 0); return true; }, 0, c.length, out _));
        float blend = MaxJump(rig, bones, t => { ComboScript.Apply(rig, _two, _step, _combo, t, tB, tC, fade, false); return true; }, tB - 0.1, tC + 0.3, out double atBlend);
        float cut = MaxJump(rig, bones, t => { ComboScript.Apply(rig, _two, _step, _combo, t, tB, tC, fade, true); return true; }, tB - 0.1, tC + 0.3, out double atCut);
        // naturais na mesma janela, para comparar com o pior quadro da mistura
        float naturalWindow = 0;
        foreach (var c in new[] { (_two, 0.0), (_step, tB), (_combo, tC) })
            naturalWindow = Math.Max(naturalWindow, MaxJump(rig, bones, t => { rig.SetSlot(ActionGraphRig.Entering, c.Item1, Math.Max(0, t - c.Item2), 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); rig.SetFrozen(null, 0, 0, null, 0, 0, 0); return true; }, tB - 0.1, tC + 0.3, out _));
        Debug.Log($"ADR002_2 salto máx de posição de osso entre quadros a 60 Hz (mm): natural (clipes inteiros)={natural:F2}; natural na janela={naturalWindow:F2}; mistura 3 slots com ordem no meio da mistura={blend:F2} (t={atBlend:F3}); controle troca seca={cut:F2} (t={atCut:F3})");
        Assert.That(blend, Is.LessThanOrEqualTo(naturalWindow * 1.1f), "a mistura não pode criar salto acima da variação natural dos clipes na janela");
        Assert.That(cut, Is.GreaterThan(naturalWindow * 1.1f), "controle: a troca seca precisa aparecer na métrica");
    }

    [Test]
    public void ADR002_4_SkippingPoseOffscreenResumesAtCurrentTime()
    {
        var (a, _, ba) = Actor(); var (b, _, bb) = Actor();
        float maxResume = 0; int compared = 0;
        for (int f = 0; f <= 180; f++)
        {
            double t = f * Dt;
            ComboScript.Apply(a, _two, _step, _combo, t, 0.8, 0.86, 0.12, false); a.Pose();
            ComboScript.Apply(b, _two, _step, _combo, t, 0.8, 0.86, 0.12, false);
            bool visible = f < 30 || f > 70; // fora da tela de 0,5 s a 1,17 s, atravessando as duas ordens
            if (visible) { b.Pose(); maxResume = Math.Max(maxResume, Math.Max(MaxAngle(Snap(ba), Snap(bb)), MaxDist(Snap(ba), Snap(bb)) * 1000f)); compared++; }
        }
        Debug.Log($"ADR002_4 pulando Pose() de 0,50 a 1,17 s (atravessa as ordens B e C): diferença máx contra o ator sempre posado={maxResume:F5} (graus ou mm) em {compared} quadros");
        Assert.That(maxResume, Is.LessThan(0.01f));
    }

    [Test]
    public void ADR002_5_AdditiveOnGuardHasNoDrift()
    {
        var (rig, _, bones) = Actor();
        rig.SetSlot(ActionGraphRig.Entering, _combo, 0, 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); rig.SetAdditive(null, 0, 0); rig.Pose(); var guard = Snap(bones);
        float peak = 0, atRef = 0, atEnd = 0;
        for (int cycle = 0; cycle < 20; cycle++)
            for (double t = 0; t <= _add.length + 1e-9; t += Dt)
            {
                rig.SetAdditive(_add, t, 1f); rig.Pose(); var p = Snap(bones); float d = MaxAngle(guard, p);
                peak = Math.Max(peak, d); if (t == 0) atRef = Math.Max(atRef, d);
                if (t + Dt > _add.length) atEnd = Math.Max(atEnd, d);
            }
        rig.SetAdditive(null, 0, 0); rig.Pose(); var after = Snap(bones);
        float drift = MaxAngle(guard, after), driftPos = MaxDist(guard, after);
        // aditiva sobre base em movimento (passo): no quadro de referência a base não muda
        float onMoving = 0;
        for (double t = 0; t <= _step.length; t += 0.1)
        {
            rig.SetSlot(ActionGraphRig.Entering, _step, t, 1f); rig.SetAdditive(null, 0, 0); rig.Pose(); var bse = Snap(bones);
            rig.SetAdditive(_add, 0, 1f); rig.Pose(); onMoving = Math.Max(onMoving, MaxAngle(bse, Snap(bones)));
        }
        Debug.Log($"ADR002_5 aditiva Humanoid (SetLayerAdditive, referência = quadro 1 da guarda): pico do tranco={peak:F2} graus; no quadro de referência={atRef:F4}; no fim do clipe={atEnd:F2}; deriva após 20 trancos e peso 0={drift:F5} graus / {driftPos * 1000f:F5} mm; sobre o passo no quadro de referência={onMoving:F4}");
        Assert.That(peak, Is.GreaterThan(10f), "o tranco aparece"); Assert.That(atRef, Is.LessThan(0.5f)); Assert.That(drift, Is.LessThan(0.01f)); Assert.That(onMoving, Is.LessThan(0.5f));
    }
    [Test]
    public void ADR002_Diag_PerBoneFrameJump()
    {
        var (rig, anim, bones) = Actor();
        var log = new System.Text.StringBuilder();
        foreach (var c in new[] { _two, _step, _combo })
        {
            var max = new float[bones.Length]; var at = new double[bones.Length]; Pose? prev = null;
            for (double t = 0; t <= c.length; t += Dt)
            {
                rig.SetSlot(ActionGraphRig.Entering, c, t, 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); rig.Pose(); var p = Snap(bones);
                if (prev.HasValue) for (int i = 0; i < bones.Length; i++) { float j = Quaternion.Angle(prev.Value.R[i], p.R[i]); if (j > max[i]) { max[i] = j; at[i] = t; } }
                prev = p;
            }
            var top = Enumerable.Range(0, bones.Length).OrderByDescending(i => max[i]).Take(4).Select(i => $"{bones[i].name}={max[i]:F1}@{at[i]:F3}");
            log.Append(c.name + ": " + string.Join(" ", top) + "; ");
        }
        // mesmo clipe num grafo simples (só AnimationClipPlayable): o giro de 180 graus vem do clipe/retarget, não do mixer?
        var go2 = (GameObject)UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Dir + "Combo.fbx")); _made.Add(go2);
        var an2 = go2.GetComponent<Animator>(); var rl = an2.GetBoneTransform(HumanBodyBones.RightLowerArm);
        var g = PlayableGraph.Create("plain"); g.SetTimeUpdateMode(DirectorUpdateMode.Manual); var cp = AnimationClipPlayable.Create(g, _two); cp.SetApplyFootIK(false);
        AnimationPlayableOutput.Create(g, "o", an2).SetSourcePlayable(cp); g.Play(); float mx = 0, swing = 0; Quaternion? pr = null; Vector3? pd = null; var child = an2.GetBoneTransform(HumanBodyBones.RightHand);
        for (double t = 0; t <= _two.length; t += Dt) { cp.SetTime(t); g.Evaluate(0); if (pr.HasValue) { mx = Math.Max(mx, Quaternion.Angle(pr.Value, rl.rotation)); swing = Math.Max(swing, Vector3.Angle(pd.Value, child.position - rl.position)); } pr = rl.rotation; pd = child.position - rl.position; }
        g.Destroy();
        log.Append($"grafo simples TwoHand RightLowerArm: giro total máx/quadro={mx:F1} graus, só direção do osso (swing)={swing:F1} graus");
        Debug.Log("ADR002_Diag " + log); Assert.Pass(log.ToString());
    }
}
