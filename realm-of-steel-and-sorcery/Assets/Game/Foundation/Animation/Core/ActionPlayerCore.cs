using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Animation
{
    /// <summary>
    /// Núcleo de tempo do ActionPlayer de um ator, em C# puro (ADR-002). Guarda <c>t_acao</c> em double e
    /// <c>quadro_ref</c> (F2) e é a fonte única de tempo de combate desse ator (<see cref="IActionClock"/>).
    /// O fim natural é registrado no passo em que o tempo chega ao fim e só sai em <see cref="FlushFinished"/>,
    /// chamado no lote do fim da etapa 3; nunca no meio de <see cref="Tick"/>.
    /// </summary>
    /// <example>
    /// <code>
    /// var core = new ActionPlayerCore(actor);
    /// core.Play(new ActionId(3), playback);
    /// core.Tick(1.0 / 60.0, out RootMotionDelta delta);   // etapa 3
    /// core.FlushFinished(frameData);                      // fim da etapa 3
    /// </code>
    /// </example>
    public sealed class ActionPlayerCore : IActionClock
    {
        private readonly ActionFinished[] _finishedBuffer = new ActionFinished[1];
        private ActionPlayback _playback;
        private bool _finishPending;
        private bool _ended;

        /// <summary>Cria o núcleo do ator, sem ação (quadro 0).</summary>
        /// <param name="actorId">Ator dono deste relógio.</param>
        public ActionPlayerCore(ActorId actorId)
        {
            ActorId = actorId;
            CurrentAction = ActionId.None;
        }

        /// <summary>Ator dono deste relógio.</summary>
        public ActorId ActorId { get; }

        /// <inheritdoc/>
        public ActionId CurrentAction { get; private set; }

        /// <inheritdoc/>
        public double ActionTime { get; private set; }

        /// <inheritdoc/>
        public int ReferenceFrame { get; private set; }

        /// <inheritdoc/>
        public float EffectiveSpeed { get; private set; }

        /// <inheritdoc/>
        public bool IsFrozen => EffectiveSpeed == 0f;

        /// <summary>A ação corrente chegou ao fim natural (sem loop) e o tempo está travado na duração.</summary>
        public bool HasEnded => _ended;

        /// <summary>Começa uma ação do tempo 0. Descarta um fim ainda não entregue da ação anterior.</summary>
        /// <param name="actionId">Ação a tocar.</param>
        /// <param name="playback">Dados de reprodução.</param>
        /// <exception cref="ArgumentNullException"><paramref name="playback"/> nulo.</exception>
        public void Play(ActionId actionId, ActionPlayback playback)
        {
            _playback = playback ?? throw new ArgumentNullException(nameof(playback));
            CurrentAction = actionId;
            ActionTime = 0.0;
            ReferenceFrame = 0;
            EffectiveSpeed = 0f;
            _finishPending = false;
            _ended = false;
        }

        /// <summary>
        /// Avança o tempo da ação um passo (F1, com vel_local = 1 até a animacao-003) e atualiza quadro_ref (F2).
        /// Sem loop, o tempo trava na duração e o fim natural é registrado uma única vez.
        /// </summary>
        /// <param name="gameDelta">Delta de jogo do passo, em segundos (nunca <c>Time.deltaTime</c>).</param>
        /// <param name="delta">Root motion do passo; zero até a animacao-010.</param>
        public void Tick(double gameDelta, out RootMotionDelta delta)
        {
            delta = RootMotionDelta.Zero;
            if (_playback == null)
            {
                EffectiveSpeed = 0f;
                return;
            }

            const float localSpeed = 1f;
            float actionSpeed = _playback.BaseSpeed;
            EffectiveSpeed = localSpeed * actionSpeed;
            if (_ended) return;

            double time = ActionTime + ActionTimeMath.Advance(gameDelta, localSpeed, actionSpeed);
            double duration = _playback.Duration;
            if (!_playback.Loop && time >= duration - ActionTimeMath.EndEpsilon)
            {
                time = duration;
                _ended = true;
                _finishPending = true;
            }

            ActionTime = time;
            ReferenceFrame = ActionTimeMath.ReferenceFrame(time);
        }

        /// <summary>
        /// Entrega ao <paramref name="sink"/> o fim natural registrado desde o último flush, se houver; depois
        /// esquece. O serviço de ActionPlayers (animacao-004) junta os fins de todos os atores num lote só.
        /// </summary>
        /// <param name="sink">Destino do lote.</param>
        /// <returns>Verdadeiro se houve entrega.</returns>
        public bool FlushFinished(IActionFinishedSink sink)
        {
            if (!TryTakeFinished(out ActionFinished finished)) return false;
            _finishedBuffer[0] = finished;
            sink.OnActionsFinished(new ReadOnlySpan<ActionFinished>(_finishedBuffer, 0, 1));
            return true;
        }

        /// <summary>Retira o fim natural pendente, para o serviço montar o lote de todos os atores.</summary>
        /// <param name="finished">Fim pendente, se houver.</param>
        /// <returns>Verdadeiro se havia fim pendente.</returns>
        public bool TryTakeFinished(out ActionFinished finished)
        {
            if (!_finishPending)
            {
                finished = default;
                return false;
            }

            _finishPending = false;
            finished = new ActionFinished(ActorId, CurrentAction);
            return true;
        }
    }
}
