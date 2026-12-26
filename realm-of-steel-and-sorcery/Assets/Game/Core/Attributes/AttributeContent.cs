using System.Collections.Generic;
using Realm.Shared;

namespace Realm.Core.Attributes
{
    /// <summary>Uma definição de conteúdo com o handle, o ID e o DTO.</summary>
    public readonly struct ContentEntry<T>
    {
        /// <summary>Cria a entrada.</summary>
        public ContentEntry(DefHandle handle, string id, T data)
        {
            Handle = handle;
            Id = id;
            Data = data;
        }

        /// <summary>Handle do catálogo.</summary>
        public DefHandle Handle { get; }
        /// <summary>ID textual (ex.: <c>atributo.vida_max</c>).</summary>
        public string Id { get; }
        /// <summary>DTO (cópia do catálogo).</summary>
        public T Data { get; }
    }

    /// <summary>
    /// Conteúdo do 58 lido na composição: definições <c>atributo.*</c> e <c>atributos.*</c>. Injetado (o catálogo do
    /// Banco 6 em produção, <c>TestAttributeCatalog</c> nos testes); nada estático.
    /// </summary>
    public interface IAttributeContent
    {
        /// <summary>Definições <c>atributo.&lt;nome&gt;</c>, em qualquer ordem.</summary>
        IReadOnlyList<ContentEntry<AttributeDefinitionData>> Attributes { get; }

        /// <summary>Definições <c>atributos.*</c> (arquétipos e classes do jogador), em qualquer ordem.</summary>
        IReadOnlyList<ContentEntry<ArchetypeData>> Archetypes { get; }
    }
}
