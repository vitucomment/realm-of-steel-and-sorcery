namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Liga exatamente os mapas pedidos e desliga os outros. Implementado pelo Input (1); o Bootstrap fala só com este
    /// contrato para não referenciar o Input System.
    /// </summary>
    public interface IInputMapSwitch
    {
        /// <summary>Deixa ligados só os mapas de <paramref name="maps"/>.</summary>
        void Apply(InputMaps maps);
    }
}
