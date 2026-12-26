using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Animation
{
    /// <summary>
    /// Núcleo de tempo do ActionPlayer de um ator, em C# puro (ADR-002). Guarda <c>t_acao</c> em double e
    /// <c>quadro_ref</c> (F2) e é a fonte única de tempo de combate desse ator (<see cref="IActionClock"/>).
    /// O fim natural é registrado no passo em que o tempo chega ao fim e só sai em <see cref="FlushFinished"/>,
    /// chamado no lote do fim da etapa 3; nunca no meio de <see cref="Tick"/>. Os eventos de quadro (F4) também
    /// são juntados em <see cref="Tick"/> e entregues por <see cref="FlushStep"/>, antes do fim de ação.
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
        /// <summary>Capacidade padrão do lote de eventos de quadro por passo.</summary>
        public const int DefaultEventCapacity = 16;

        private readonly ActionFinished[] _finishedBuffer = new ActionFinished[1];
        private readonly FrameEventBatch _events;
        private ActionPlayback _playback;
        private double _absoluteTime;
        private long _previousAbsoluteFrame = FrameEventCursor.StartFrame;
        private bool _finishPending;
        private bool _ended;

        /// <summary>Cria o núcleo do ator, sem ação (quadro 0).</summary>
        /// <param name="actorId">Ator dono deste relógio.</param>
        /// <param name="eventCapacity">Capacidade declarada do lote de eventos de quadro por passo.</param>
        public ActionPlayerCore(ActorId actorId, int eventCapacity = DefaultEventCapacity)
        {
            ActorId = actorId;
            _events = new FrameEventBatch(eventCapacity);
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

        /// <summary>Eventos de quadro juntados desde o último flush, em ordem.</summary>
        public ReadOnlySpan<FrameEvent> PendingFrameEvents => _events.AsSpan();

        /// <summary>Eventos descartados por lote cheio desde a criação (diagnóstico).</summary>
        public int DroppedFrameEvents => _events.Dropped;

        /// <summary>Começa uma ação do tempo 0. Descarta um fim ainda não entregue da ação anterior.</summary>
        /// <param name="actionId">Ação a tocar.</param>
        /// <param name="playback">Dados de reprodução.</param>
        /// <exception cref="ArgumentNullException"><paramref name="playback"/> nulo.</exception>
        public void Play(ActionId actionId, ActionPlayback playback)
        {
            _playback = playback ?? throw new ArgumentNullException(nameof(playback));
            CurrentAction = actionId;
            ActionTime = 0.0;
            _absoluteTime = 0.0;
            _previousAbsoluteFrame = FrameEventCursor.StartFrame;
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

            double time = _absoluteTime + ActionTimeMath.Advance(gameDelta, localSpeed, actionSpeed);
            double duration = _playback.Duration;
            if (!_playback.Loop && time >= duration - ActionTimeMath.EndEpsilon)
            {
                time = duration;
                _ended = true;
                _finishPending = true;
            }

            _absoluteTime = time;
            long absoluteFrame = (long)Math.Floor(time * ActionTimeMath.ReferenceRate + ActionTimeMath.FrameEpsilon);
            FrameEventCursor.Collect(_playback.Events, _playback.LoopFrames, _previousAbsoluteFrame, absoluteFrame,
                ActorId, CurrentAction, _events);
            if (absoluteFrame > _previousAbsoluteFrame) _previousAbsoluteFrame = absoluteFrame;

            if (_playback.Loop)
            {
                int n = _playback.LoopFrames;
                ReferenceFrame = (int)(absoluteFrame % n);
                double local = time - Math.Floor(time / duration) * duration;
                ActionTime = local < duration ? local : 0.0;
            }
            else
            {
                ActionTime = time;
                ReferenceFrame = (int)absoluteFrame;
            }
        }

        /// <summary>
        /// Entrega do fim do passo: primeiro os eventos de quadro a <paramref name="frameEvents"/>, depois o fim
        /// natural a <paramref name="finished"/> (um evento no último quadro sai antes do fim, GDD 4). Esvazia os dois.
        /// </summary>
        /// <param name="frameEvents">Destino dos eventos de quadro.</param>
        /// <param name="finished">Destino do fim de ação.</param>
        public void FlushStep(IFrameEventSink frameEvents, IActionFinishedSink finished)
        {
            FlushFrameEvents(frameEvents);
            FlushFinished(finished);
        }

        /// <summary>Entrega os eventos de quadro juntados, se houver, e esvazia o lote.</summary>
        /// <param name="sink">Destino.</param>
        /// <returns>Verdadeiro se houve entrega.</returns>
        public bool FlushFrameEvents(IFrameEventSink sink)
        {
            if (_events.Count == 0) return false;
            sink.OnFrameEvents(_events.AsSpan());
            _events.Clear();
            return true;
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
