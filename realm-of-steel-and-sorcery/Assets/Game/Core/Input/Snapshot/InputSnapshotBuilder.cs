using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.Input
{
    /// <summary>
    /// Monta, na etapa 1, o instantâneo de entrada do passo (ADR-005 emenda C12; ADR-003 §4). Lê o
    /// <see cref="ICameraState"/> uma única vez por passo e copia <c>Yaw</c> e o alvo travado; os leitores da
    /// simulação (Locomoção, Frame data) usam <see cref="Current"/> até a etapa 1 seguinte, mesmo que a câmera
    /// mude no meio do passo. Também entrega a intenção do jogador ao <see cref="IMoveIntentSink"/>. Não aloca.
    /// </summary>
    /// <example>
    /// <code>
    /// builder.Build(tick.Index, in frame);              // etapa 1
    /// float yaw = snapshots.Current.CameraYawDeg;       // etapa 3, qualquer leitor
    /// </code>
    /// </example>
    public sealed class InputSnapshotBuilder : IInputSnapshotReader
    {
        private readonly ICameraState _camera;
        private readonly IMoveIntentSink _intentSink;
        private readonly bool _toggleRun;
        private InputStepSnapshot _snapshot;
        private bool _runToggled;

        /// <summary>Cria o montador.</summary>
        /// <param name="camera">Estado da câmera; só este montador o lê na simulação.</param>
        /// <param name="intentSink">Destino da intenção do jogador.</param>
        /// <param name="toggleRun"><c>alternar_correr</c> de <c>InputTuning.ToggleRun</c>: o Shift também alterna.</param>
        public InputSnapshotBuilder(ICameraState camera, IMoveIntentSink intentSink, bool toggleRun)
        {
            _camera = camera ?? throw new ArgumentNullException(nameof(camera));
            _intentSink = intentSink ?? throw new ArgumentNullException(nameof(intentSink));
            _toggleRun = toggleRun;
            _snapshot.LockTarget = ActorId.None;
            _snapshot.PlayerIntent.FacingTarget = ActorId.None;
        }

        /// <summary>Ator jogador (slot 1, ADR-009); definido pela composição no spawn. <c>None</c> não entrega intenção.</summary>
        public ActorId PlayerActor { get; set; } = ActorId.None;

        /// <inheritdoc/>
        public ref readonly InputStepSnapshot Current => ref _snapshot;

        /// <summary>
        /// Etapa 1: monta o instantâneo do passo e entrega a intenção do jogador. <c>correndo</c>: Shift segurado, ou
        /// alternado pelo L3 (e pelo Shift com <c>alternar_correr</c>); a alternância desliga quando a intensidade
        /// chega a 0, então alternar parado não tem efeito.
        /// </summary>
        /// <param name="stepIndex">Índice do passo.</param>
        /// <param name="frame">Valores de entrada lidos neste passo.</param>
        public void Build(long stepIndex, in PlayerInputFrame frame)
        {
            float yaw = _camera.Yaw;
            LockTarget? locked = _camera.LockedTarget;
            ActorId lockActor = locked.HasValue ? locked.Value.Actor : ActorId.None;

            ScreenMoveIntent screen = MovementIntentSelector.Select(frame.Keyboard, frame.Stick);
            float intensity = screen.Intensity;
            Float2 world = intensity > 0f
                ? WorldDirectionMath.ToWorld(new Float2(screen.Direction.x, screen.Direction.y), yaw)
                : Float2.Zero;

            if (frame.RunTogglePressed || (_toggleRun && frame.RunKeyPressed)) _runToggled = !_runToggled;
            if (intensity <= 0f) _runToggled = false;
            bool running = _runToggled || (!_toggleRun && frame.RunHeld);

            _snapshot.StepIndex = stepIndex;
            _snapshot.CameraYawDeg = yaw;
            _snapshot.LockTarget = lockActor;
            _snapshot.PlayerIntent.DirectionWorldXZ = world;
            _snapshot.PlayerIntent.Intensity = intensity;
            _snapshot.PlayerIntent.Running = running;
            _snapshot.PlayerIntent.FacingTarget = lockActor;

            if (PlayerActor != ActorId.None) _intentSink.SetIntent(PlayerActor, in _snapshot.PlayerIntent);
        }
    }
}
