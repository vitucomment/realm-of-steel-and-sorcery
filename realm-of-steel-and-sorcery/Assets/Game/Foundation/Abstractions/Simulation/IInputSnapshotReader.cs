namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Leitura do instantâneo de entrada do passo; implementado pelo Input (lote do TD, decisão 29).
    /// </summary>
    /// <example>
    /// <code>ref readonly InputStepSnapshot s = ref reader.Current;</code>
    /// </example>
    public interface IInputSnapshotReader
    {
        /// <summary>Instantâneo do passo atual, sem cópia.</summary>
        ref readonly InputStepSnapshot Current { get; }
    }
}
