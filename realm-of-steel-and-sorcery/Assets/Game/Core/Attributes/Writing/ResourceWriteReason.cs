namespace Realm.Core.Attributes.Writing
{
    /// <summary>Motivo obrigatório de toda escrita de recurso; registrado no buffer de auditoria (ADR-008 §3).</summary>
    public enum ResourceWriteReason : byte
    {
        /// <summary>Dano do pipeline de acerto (15).</summary>
        Damage,
        /// <summary>Cura.</summary>
        Heal,
        /// <summary>Custo de ação (vigor, mana).</summary>
        Cost,
        /// <summary>Regeneração por tempo.</summary>
        Regeneration,
        /// <summary>Dano ou recuperação de postura (16).</summary>
        Posture,
        /// <summary>Reinício do recurso (nascimento, fase).</summary>
        Reset,
        /// <summary>Ferramenta de debug.</summary>
        Debug,
    }
}
