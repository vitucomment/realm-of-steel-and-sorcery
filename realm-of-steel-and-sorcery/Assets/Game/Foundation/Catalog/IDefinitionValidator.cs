namespace Realm.Foundation.Catalog
{
    /// <summary>
    /// Validador próprio de um tipo de definição, registrado pelo dono (ADR-004 Key Interfaces). O ContentValidator
    /// do Editor o descobre e chama para cada definição do tipo. Precisa de construtor vazio.
    /// Ex.: <c>sealed class ActionValidator : IDefinitionValidator&lt;ActionDefinition&gt; { ... }</c>
    /// </summary>
    /// <typeparam name="T">Tipo de definição validado.</typeparam>
    public interface IDefinitionValidator<in T> where T : Definition
    {
        /// <summary>Valida uma definição e registra erros e avisos no contexto.</summary>
        void Validate(T def, IValidationContext ctx);
    }
}
