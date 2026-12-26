using System;
using Realm.Foundation.Abstractions;

namespace Realm.Core.Input
{
    /// <summary>
    /// Etapa 1 do passo (ADR-003 §4): lê os valores do jogador pela <see cref="IPlayerInputSource"/> e monta o
    /// instantâneo pelo <see cref="InputSnapshotBuilder"/>. Registrado pela composição (registro de passos de módulo).
    /// </summary>
    /// <example>
    /// <code>steps.Register(new InputSimulationStep(source, builder));</code>
    /// </example>
    public sealed class InputSimulationStep : ISimulationStep
    {
        private readonly IPlayerInputSource _source;
        private readonly InputSnapshotBuilder _builder;

        /// <summary>Cria o passo.</summary>
        /// <param name="source">Fonte dos valores do jogador.</param>
        /// <param name="builder">Montador do instantâneo.</param>
        public InputSimulationStep(IPlayerInputSource source, InputSnapshotBuilder builder)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
            _builder = builder ?? throw new ArgumentNullException(nameof(builder));
        }

        /// <inheritdoc/>
        public SimStage Stage => SimStage.Input;

        /// <inheritdoc/>
        public void Step(in SimTick tick)
        {
            _source.Read(out PlayerInputFrame frame);
            _builder.Build(tick.Index, in frame);
        }
    }
}
