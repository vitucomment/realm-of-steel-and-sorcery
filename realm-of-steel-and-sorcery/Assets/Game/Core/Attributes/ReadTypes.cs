using System;
using Realm.Shared;

namespace Realm.Core.Attributes
{
    /// <summary>Marcas de um atributo lido.</summary>
    [Flags]
    public enum AttributeFlags : byte
    {
        /// <summary>Nenhuma.</summary>
        None = 0,
        /// <summary>O valor está no limite do atributo.</summary>
        AtLimit = 1 << 0,
        /// <summary>Havia excesso cortado pelo limite.</summary>
        Excess = 1 << 1,
    }

    /// <summary>Valor atual e máximo de um recurso.</summary>
    public readonly struct ResourceValue
    {
        /// <summary>Valor atual.</summary>
        public readonly float Current;
        /// <summary>Máximo.</summary>
        public readonly float Max;

        /// <summary>Cria o valor.</summary>
        public ResourceValue(float current, float max)
        {
            Current = current;
            Max = max;
        }
    }

    /// <summary>Linha do detalhamento de um atributo (tela de personagem, debug).</summary>
    public readonly struct ModifierView
    {
        /// <summary>Fonte.</summary>
        public readonly SourceId Source;
        /// <summary>Operação.</summary>
        public readonly ModifierOp Op;
        /// <summary>Valor.</summary>
        public readonly float Value;

        /// <summary>Cria a linha.</summary>
        public ModifierView(SourceId source, ModifierOp op, float value)
        {
            Source = source;
            Op = op;
            Value = value;
        }
    }

    /// <summary>Evento de passo: um atributo final mudou.</summary>
    public struct AttributeChanged
    {
        /// <summary>Ator.</summary>
        public ActorId Actor;
        /// <summary>Atributo.</summary>
        public AttributeKey Key;
        /// <summary>Valor antes.</summary>
        public float Before;
        /// <summary>Valor depois.</summary>
        public float After;
    }

    /// <summary>Evento de passo: um recurso mudou.</summary>
    public struct ResourceChanged
    {
        /// <summary>Ator.</summary>
        public ActorId Actor;
        /// <summary>Recurso.</summary>
        public ResourceKey Resource;
        /// <summary>Valor antes.</summary>
        public float Before;
        /// <summary>Valor depois.</summary>
        public float After;
        /// <summary>Máximo.</summary>
        public float Max;
        /// <summary>Chegou a zero.</summary>
        public bool Zeroed;
        /// <summary>Última fonte que escreveu.</summary>
        public SourceId LastSource;
    }

    /// <summary>Leitura de atributos sem alocação. Nunca guarde o valor entre passos (GDD 58, regra 12).</summary>
    public interface IAttributeReader
    {
        /// <summary>Valor final do atributo.</summary>
        float Get(ActorId actor, AttributeKey key);

        /// <summary>Marcas do atributo.</summary>
        AttributeFlags GetFlags(ActorId actor, AttributeKey key);

        /// <summary>Escreve o detalhamento no destino; devolve quantas linhas.</summary>
        int GetBreakdown(ActorId actor, AttributeKey key, Span<ModifierView> destination);

        /// <summary>F3: multiplicador de dano recebido, com teto por tipo de ator.</summary>
        float GetDamageTakenMultiplier(ActorId actor, ElementKey element);
    }

    /// <summary>Leitura de recursos.</summary>
    public interface IResourceReader
    {
        /// <summary>Valor atual e máximo.</summary>
        ResourceValue Get(ActorId actor, ResourceKey resource);
    }
}
