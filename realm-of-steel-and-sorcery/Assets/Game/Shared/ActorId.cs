using System;

namespace Realm.Shared
{
    /// <summary>
    /// Identidade de ator: slot denso mais geração (ADR-008, ADR-009 §1). Só o registro de atores atribui
    /// valores; slot 0 é o ambiente e slot 1 o jogador. <c>default(ActorId)</c> = (0, 0) nunca é um ator
    /// válido, porque todo slot nasce com geração ≥ 1. Igualdade e hash por (Slot, Generation), sem alocar.
    /// </summary>
    /// <example>
    /// <code>
    /// var a = new ActorId(3, 1);
    /// bool stale = a != new ActorId(3, 2);   // true: geração velha não é o mesmo ator
    /// bool none = a == ActorId.None;         // false
    /// </code>
    /// </example>
    public readonly struct ActorId : IEquatable<ActorId>
    {
        /// <summary>Nenhum ator (slot −1, ADR-009). Difere de qualquer ator válido e de <c>default</c>.</summary>
        public static readonly ActorId None = new ActorId(-1, 0);

        /// <summary>Índice denso do slot no registro de atores.</summary>
        public readonly int Slot;

        /// <summary>Geração do slot; muda a cada reaproveitamento, invalidando IDs antigos.</summary>
        public readonly int Generation;

        /// <summary>Cria um ID. Uso esperado: só o registro de atores e os testes.</summary>
        /// <param name="slot">Índice do slot.</param>
        /// <param name="generation">Geração do slot.</param>
        public ActorId(int slot, int generation)
        {
            Slot = slot;
            Generation = generation;
        }

        /// <inheritdoc/>
        public bool Equals(ActorId other) => Slot == other.Slot && Generation == other.Generation;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is ActorId other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => unchecked((Slot * 397) ^ Generation);

        /// <summary>Igualdade por (Slot, Generation).</summary>
        public static bool operator ==(ActorId left, ActorId right) => left.Equals(right);

        /// <summary>Desigualdade por (Slot, Generation).</summary>
        public static bool operator !=(ActorId left, ActorId right) => !left.Equals(right);

        /// <summary>Texto "(slot,geração)" para diagnóstico; aloca, não usar no passo.</summary>
        public override string ToString() => $"({Slot},{Generation})";
    }
}
