using System;

namespace Realm.Foundation.Catalog
{
    /// <summary>Registro usado pelo gerador no Editor. Ex.: [DefinitionType("item", "Inventario")].</summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class DefinitionTypeAttribute : Attribute
    {
        /// <summary>Registra prefixo e sistema dono, como ("item", "Inventario").</summary>
        public DefinitionTypeAttribute(string prefix, string owner)
        {
            Prefix = prefix;
            Owner = owner;
        }

        /// <summary>Prefixo do ID, como item.</summary>
        public string Prefix { get; }
        /// <summary>Dono do tipo, como Inventario.</summary>
        public string Owner { get; }
    }
}
