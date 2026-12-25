// PROTOTYPE - NOT FOR PRODUCTION
using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Spike
{
    /// <summary>
    /// Grafo manual do ADR-002, reduzido ao que o spike verifica:
    /// saída → FootIkJob (AnimationScriptPlayable) → LayerMixer [0 base, 1 aditiva] ;
    /// base = Mixer de 3 slots (entrando, saindo, congelado), o congelado é um sub-mixer de 2 clipes.
    /// DirectorUpdateMode.Manual, sem RuntimeAnimatorController, applyRootMotion=false; Pose() = SetTime + Evaluate(0).
    /// </summary>
    public sealed class ActionGraphRig : IDisposable
    {
        public const int Entering = 0, Leaving = 1, Frozen = 2;
        readonly Animator _animator;
        PlayableGraph _graph;
        AnimationMixerPlayable _base, _frozenMixer;
        AnimationLayerMixerPlayable _layers;
        AnimationScriptPlayable _ik;
        readonly AnimationClipPlayable[] _slot = new AnimationClipPlayable[2];
        readonly AnimationClip[] _slotClip = new AnimationClip[2];
        readonly AnimationClipPlayable[] _frozen = new AnimationClipPlayable[2];
        readonly AnimationClip[] _frozenClip = new AnimationClip[2];
        AnimationClipPlayable _additive; AnimationClip _additiveClip;

        /// <summary>O grafo (exposto para medição).</summary>
        public PlayableGraph Graph => _graph;

        /// <summary>Cria o grafo para um Animator Humanoid ou Generic.</summary>
        public ActionGraphRig(Animator animator, string name = "ActionGraph")
        {
            _animator = animator;
            animator.runtimeAnimatorController = null;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            _graph = PlayableGraph.Create(name);
            _graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            _base = AnimationMixerPlayable.Create(_graph, 3);
            _frozenMixer = AnimationMixerPlayable.Create(_graph, 2);
            _graph.Connect(_frozenMixer, 0, _base, Frozen);
            _layers = AnimationLayerMixerPlayable.Create(_graph, 2);
            _graph.Connect(_base, 0, _layers, 0);
            _layers.SetInputWeight(0, 1f);
            _layers.SetLayerAdditive(1, true);
            _ik = AnimationScriptPlayable.Create(_graph, new FootIkJob { weight = 0f }, 1);
            _graph.Connect(_layers, 0, _ik, 0);
            _ik.SetInputWeight(0, 1f);
            var output = AnimationPlayableOutput.Create(_graph, "Body", animator);
            output.SetSourcePlayable(_ik);
            _graph.Play();
        }

        static AnimationClipPlayable Bind(PlayableGraph g, Playable parent, int port, ref AnimationClipPlayable current, ref AnimationClip currentClip, AnimationClip clip)
        {
            if (currentClip == clip && current.IsValid()) return current;
            if (current.IsValid()) { g.Disconnect(parent, port); current.Destroy(); }
            current = AnimationClipPlayable.Create(g, clip);
            current.SetApplyFootIK(false);
            current.Pause();
            g.Connect(current, 0, parent, port);
            currentClip = clip;
            return current;
        }

        /// <summary>Define o clipe, o tempo e o peso de um slot direto (Entering ou Leaving).</summary>
        public void SetSlot(int slot, AnimationClip clip, double time, float weight)
        {
            if (clip == null) { _base.SetInputWeight(slot, 0f); return; }
            var p = Bind(_graph, _base, slot, ref _slot[slot], ref _slotClip[slot], clip);
            p.SetTime(Math.Min(time, clip.length));
            _base.SetInputWeight(slot, weight);
        }

        /// <summary>Define o sub-mixer congelado (dois clipes parados no tempo e peso da mistura interrompida).</summary>
        public void SetFrozen(AnimationClip a, double ta, float wa, AnimationClip b, double tb, float wb, float weight)
        {
            if (a != null) { var p = Bind(_graph, _frozenMixer, 0, ref _frozen[0], ref _frozenClip[0], a); p.SetTime(Math.Min(ta, a.length)); }
            if (b != null) { var p = Bind(_graph, _frozenMixer, 1, ref _frozen[1], ref _frozenClip[1], b); p.SetTime(Math.Min(tb, b.length)); }
            _frozenMixer.SetInputWeight(0, a != null ? wa : 0f);
            _frozenMixer.SetInputWeight(1, b != null ? wb : 0f);
            _base.SetInputWeight(Frozen, weight);
        }

        /// <summary>Camada aditiva (tranco). Peso 0 desliga.</summary>
        public void SetAdditive(AnimationClip clip, double time, float weight)
        {
            if (clip == null) { _layers.SetInputWeight(1, 0f); return; }
            var p = Bind(_graph, _layers, 1, ref _additive, ref _additiveClip, clip);
            p.SetTime(Math.Min(time, clip.length));
            _layers.SetInputWeight(1, weight);
        }

        /// <summary>Liga/desliga o IK de pés pelos dados do job (GetJobData/SetJobData).</summary>
        public void SetFootIk(float weight)
        {
            var d = _ik.GetJobData<FootIkJob>(); d.weight = weight; _ik.SetJobData(d);
        }

        /// <summary>Avalia a pose no tempo já definido (Evaluate(0)).</summary>
        public void Pose() => _graph.Evaluate(0f);

        /// <summary>Destrói o grafo.</summary>
        public void Dispose() { if (_graph.IsValid()) _graph.Destroy(); }
    }

    /// <summary>IK de pés mínimo: prende cada pé à própria pose (mais um piso em y=0) e resolve o IK Humanoid.</summary>
    public struct FootIkJob : IAnimationJob
    {
        public float weight;
        public void ProcessRootMotion(AnimationStream stream) { }
        public void ProcessAnimation(AnimationStream stream)
        {
            if (weight <= 0f || !stream.isHumanStream) return;
            var h = stream.AsHuman();
            Goal(h, AvatarIKGoal.LeftFoot); Goal(h, AvatarIKGoal.RightFoot);
            h.SolveIK();
        }
        void Goal(AnimationHumanStream h, AvatarIKGoal g)
        {
            var p = h.GetGoalPositionFromPose(g); var r = h.GetGoalRotationFromPose(g);
            if (p.y < 0f) p.y = 0f;
            h.SetGoalPosition(g, p); h.SetGoalRotation(g, r);
            h.SetGoalWeightPosition(g, weight); h.SetGoalWeightRotation(g, weight);
        }
    }

    /// <summary>
    /// Roteiro de ordens usado pela medição e pela cena de revisão (rodízio de 3 slots do ADR-002).
    /// A: TwoHand desde 0; ordem B (Step) em tB com mistura `fade`; ordem C (Combo) em tC no meio da mistura:
    /// congela A+B no tempo e peso correntes e mistura do congelado para C.
    /// </summary>
    public static class ComboScript
    {
        /// <summary>Aplica ao rig o estado do roteiro no instante t. hardCut=true é o controle (troca 1→0 sem mistura, sem congelar).</summary>
        public static void Apply(ActionGraphRig rig, AnimationClip a, AnimationClip b, AnimationClip c, double t, double tB, double tC, double fade, bool hardCut)
        {
            if (hardCut)
            {
                if (t < tB) { rig.SetSlot(ActionGraphRig.Entering, a, t, 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); }
                else if (t < tC) { rig.SetSlot(ActionGraphRig.Entering, b, t - tB, 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); }
                else { rig.SetSlot(ActionGraphRig.Entering, c, t - tC, 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); }
                rig.SetFrozen(null, 0, 0, null, 0, 0, 0f);
                return;
            }
            if (t < tB)
            {
                rig.SetSlot(ActionGraphRig.Entering, a, t, 1f); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0); rig.SetFrozen(null, 0, 0, null, 0, 0, 0f);
            }
            else if (t < tC)
            {
                float w = (float)Math.Min(1.0, (t - tB) / fade);
                rig.SetSlot(ActionGraphRig.Entering, b, t - tB, w); rig.SetSlot(ActionGraphRig.Leaving, a, t, 1f - w); rig.SetFrozen(null, 0, 0, null, 0, 0, 0f);
            }
            else
            {
                float wFrozenB = (float)Math.Min(1.0, (tC - tB) / fade); // pesos no instante da interrupção
                float w = (float)Math.Min(1.0, (t - tC) / fade);
                rig.SetSlot(ActionGraphRig.Entering, c, t - tC, w); rig.SetSlot(ActionGraphRig.Leaving, null, 0, 0);
                rig.SetFrozen(a, tC, 1f - wFrozenB, b, tC - tB, wFrozenB, 1f - w);
            }
        }
    }
}
