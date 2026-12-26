using Realm.Shared;

namespace Realm.Core.Attributes.Writing
{
    /// <summary>Modificador de atributo; a tupla (Key, Source, Op) identifica e substitui (ADR-008).</summary>
    public readonly struct Modifier
    {
        /// <summary>Atributo modificado.</summary>
        public readonly AttributeKey Key;
        /// <summary>Fonte (item, efeito, primários, debug).</summary>
        public readonly SourceId Source;
        /// <summary>Operação.</summary>
        public readonly ModifierOp Op;
        /// <summary>Valor da operação.</summary>
        public readonly float Value;

        /// <summary>Cria o modificador.</summary>
        public Modifier(AttributeKey key, SourceId source, ModifierOp op, float value)
        {
            Key = key;
            Source = source;
            Op = op;
            Value = value;
        }
    }
}
