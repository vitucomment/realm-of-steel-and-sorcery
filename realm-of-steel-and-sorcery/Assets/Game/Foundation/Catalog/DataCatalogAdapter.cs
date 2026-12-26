using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEngine;

namespace Realm.Foundation.Catalog
{
    /// <summary>
    /// Base do padrão Authoring (ADR-004 §1, emenda do ADR-007): a subclasse no assembly
    /// <c>Realm.&lt;Camada&gt;.&lt;Módulo&gt;.Authoring</c> embrulha o DTO <c>[Serializable]</c> do módulo. Na montagem o
    /// catálogo copia o DTO para uma tabela de runtime; o módulo lê por <see cref="IDataCatalog{T}"/> e nunca vê o asset.
    /// Ex.: <c>[DefinitionType("acao", "FrameData")] sealed class ActionDefinition : DataDefinition&lt;ActionFrameData&gt; { }</c>
    /// </summary>
    /// <typeparam name="TDto">DTO serializável do módulo dono, struct ou classe.</typeparam>
    public abstract class DataDefinition<TDto> : Definition, IDataDefinition
    {
        [SerializeField] private TDto dados;

        /// <summary>DTO serializado no asset, para o Editor e para o validador. O runtime lê a cópia do catálogo.</summary>
        public TDto Data => dados;

        DataTable IDataDefinition.CreateTable(int capacity) => new DataTable<TDto>(capacity);

        void IDataDefinition.CopyInto(DataTable table, int index) =>
            ((DataTable<TDto>)table).Set(index, DataCopy.Deep(dados));

        System.Type IDataDefinition.DataType => typeof(TDto);
    }

    /// <summary>Definição que leva dados de módulo. A própria definição cria a tabela tipada: sem reflexão no boot.</summary>
    internal interface IDataDefinition
    {
        System.Type DataType { get; }
        DataTable CreateTable(int capacity);
        void CopyInto(DataTable table, int index);
    }

    internal abstract class DataTable { }

    /// <summary>
    /// Cópias de runtime indexadas pelo valor do handle. Consulta O(1) sem alocação. Handle inválido, fora da faixa ou
    /// de definição sem este DTO devolve falso.
    /// </summary>
    internal sealed class DataTable<T> : DataTable, IDataCatalog<T>
    {
        private readonly T[] _values;
        private readonly bool[] _present;

        internal DataTable(int capacity)
        {
            _values = new T[capacity];
            _present = new bool[capacity];
        }

        internal void Set(int index, T value)
        {
            _values[index] = value;
            _present[index] = true;
        }

        public bool TryGet(DefHandle handle, out T data)
        {
            int index = handle.Value;
            if ((uint)index < (uint)_present.Length && _present[index])
            {
                data = _values[index];
                return true;
            }
            data = default;
            return false;
        }
    }

    /// <summary>Leitor vazio para um DTO que nenhuma definição do manifesto usa.</summary>
    internal sealed class EmptyDataCatalog<T> : IDataCatalog<T>
    {
        internal static readonly EmptyDataCatalog<T> Instance = new EmptyDataCatalog<T>();

        public bool TryGet(DefHandle handle, out T data)
        {
            data = default;
            return false;
        }
    }

    internal static class DataCopy
    {
        // Cópia profunda pela serialização da engine: listas e classes internas do DTO não ficam compartilhadas com o
        // asset. Só na montagem.
        internal static T Deep<T>(T value)
        {
            if (value == null) return default;
            return (T)JsonUtility.FromJson(JsonUtility.ToJson(value), typeof(T));
        }
    }
}
