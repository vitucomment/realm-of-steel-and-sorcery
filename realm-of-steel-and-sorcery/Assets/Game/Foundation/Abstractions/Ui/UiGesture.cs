namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Gesto de interface que não é navegação (ADR-013).
    /// </summary>
    /// <remarks>Uso: <c>ui.Consume(UiGesture.ToggleInventory)</c>.</remarks>
    public enum UiGesture : byte
    {
        /// <summary>Menu de pausa.</summary>
        PauseMenu,

        /// <summary>Abre/fecha o inventário.</summary>
        ToggleInventory,

        /// <summary>Aba anterior.</summary>
        TabPrevious,

        /// <summary>Próxima aba.</summary>
        TabNext,

        /// <summary>Ação secundária.</summary>
        Secondary,

        /// <summary>Ação terciária.</summary>
        Tertiary,
    }
}
