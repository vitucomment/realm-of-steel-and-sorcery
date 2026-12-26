using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Fim de quadro na thread principal. Ex.: GameRoot chama orchestrator.LateTick().</summary>
    public sealed class LateFrameOrchestrator
    {
        private readonly SimulationLoop _loop;
        private readonly ILateFrameParticipant[] _pose;
        private readonly ILateFrameParticipant[] _attachments;
        private readonly ILateFrameParticipant _camera;
        private readonly ILateFrameParticipant[] _presentation;
        private readonly ILateFrameParticipant _ui;
        private readonly GameTimeBridge _timeBridge;

        /// <summary>Congela os participantes da composição. Ex.: new LateFrameOrchestrator(loop, participants).</summary>
        /// <param name="timeBridge">Escritor de tempo da engine, entre as etapas 5 e 6; nulo em testes sem engine.</param>
        public LateFrameOrchestrator(SimulationLoop loop, ILateFrameParticipant[] participants = null,
            GameTimeBridge timeBridge = null)
        {
            _timeBridge = timeBridge;
            _loop = loop ?? throw new ArgumentNullException(nameof(loop));
            var pose = new List<ILateFrameParticipant>();
            var attachments = new List<ILateFrameParticipant>();
            var presentation = new List<ILateFrameParticipant>();
            foreach (var participant in participants ?? Array.Empty<ILateFrameParticipant>())
            {
                switch (participant.Stage)
                {
                    case LateStage.Pose: pose.Add(participant); break;
                    case LateStage.Attachments: attachments.Add(participant); break;
                    case LateStage.Camera:
                        if (_camera != null) throw new ArgumentException("Câmera duplicada.", nameof(participants));
                        _camera = participant;
                        break;
                    case LateStage.Presentation: presentation.Add(participant); break;
                    case LateStage.Ui:
                        if (_ui != null) throw new ArgumentException("UI duplicada.", nameof(participants));
                        _ui = participant;
                        break;
                    default: throw new ArgumentOutOfRangeException(nameof(participants));
                }
            }
            _pose = pose.ToArray();
            _attachments = attachments.ToArray();
            _presentation = presentation.ToArray();
        }

        /// <summary>Executa as sete etapas do ADR-003 §4. Ex.: orchestrator.LateTick().</summary>
        public void LateTick()
        {
            _loop.Interpolate();
            foreach (var participant in _pose) participant.LateTick();
            foreach (var participant in _attachments) participant.LateTick();
            _camera?.LateTick();
            _loop.ApplyWithoutStep();
            _timeBridge?.Apply();
            foreach (var participant in _presentation) participant.LateTick();
            _ui?.LateTick();
        }
    }
}
