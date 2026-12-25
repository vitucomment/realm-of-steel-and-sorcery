using System;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Gestos de interface que não são navegação e rótulos de tecla; implementado pelo Input (ADR-013).
    /// </summary>
    /// <example>
    /// <code>if (ui.Consume(UiGesture.PauseMenu)) { /* abre */ } int n = ui.CopyBindingLabel(UiGesture.TabNext, buffer);</code>
    /// </example>
    public interface IUiCommandSource
    {
        /// <summary>Esquema de entrada ativo.</summary>
        InputSchemeKind ActiveScheme { get; }

        /// <summary>Sobe quando o esquema ativo ou um binding muda.</summary>
        int BindingsVersion { get; }

        /// <summary>Consome a borda do gesto, uma vez.</summary>
        /// <param name="gesture">Gesto.</param>
        /// <returns><c>true</c> se houve borda.</returns>
        bool Consume(UiGesture gesture);

        /// <summary>Copia o rótulo atual sem alocar.</summary>
        /// <param name="gesture">Gesto.</param>
        /// <param name="destination">Destino.</param>
        /// <returns>Número de caracteres escritos.</returns>
        int CopyBindingLabel(UiGesture gesture, Span<char> destination);
    }
}
