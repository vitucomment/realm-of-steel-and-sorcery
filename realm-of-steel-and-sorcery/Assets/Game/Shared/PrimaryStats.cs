namespace Realm.Shared
{
    /// <summary>
    /// Os 4 atributos primários (ADR-008 §2–§3, decisão 3 do lote do TD), inteiros a partir de 1 (GDD 58,
    /// regra 3). Só dados: a fórmula F2 fica em <c>Realm.Core.Attributes</c>.
    /// </summary>
    /// <example>
    /// <code>
    /// var stats = new PrimaryStats(strength: 12, vitality: 10, dexterity: 8, intellect: 5);
    /// </code>
    /// </example>
    public readonly struct PrimaryStats
    {
        /// <summary>Força.</summary>
        public readonly int Strength;

        /// <summary>Vitalidade.</summary>
        public readonly int Vitality;

        /// <summary>Destreza.</summary>
        public readonly int Dexterity;

        /// <summary>Intelecto.</summary>
        public readonly int Intellect;

        /// <summary>Cria o conjunto de primários.</summary>
        /// <param name="strength">Força.</param>
        /// <param name="vitality">Vitalidade.</param>
        /// <param name="dexterity">Destreza.</param>
        /// <param name="intellect">Intelecto.</param>
        public PrimaryStats(int strength, int vitality, int dexterity, int intellect)
        {
            Strength = strength;
            Vitality = vitality;
            Dexterity = dexterity;
            Intellect = intellect;
        }
    }
}
