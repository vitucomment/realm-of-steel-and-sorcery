namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Tipo de janela do Frame data (ADR-009, <c>IActionArbiter.IsWindowActive</c>).
    /// </summary>
    /// <remarks>Uso: <c>arbiter.IsWindowActive(a, kind)</c>.</remarks>
    public enum WindowKind
    {
        /// <summary>Golpe (com o ID da forma de acerto, dono 12/22).</summary>
        Strike,
        /// <summary>Cancelamento por combo (categorias e ligações).</summary>
        ComboCancel,
        /// <summary>Cancelamento por defesa (esquiva e defesa).</summary>
        DefenseCancel,
        /// <summary>Invencibilidade.</summary>
        Invulnerability,
        /// <summary>Super armor (com nível).</summary>
        SuperArmor,
        /// <summary>Giro (com velocidade máxima).</summary>
        Turn,
        /// <summary>Mobilidade (multiplicador da velocidade, 0–1).</summary>
        Mobility,
        /// <summary>Sinal (imbloqueável ou parry).</summary>
        Signal,
    }
}
