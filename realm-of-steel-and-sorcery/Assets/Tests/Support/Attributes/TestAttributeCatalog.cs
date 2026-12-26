using System.Collections.Generic;
using System.Linq;
using Realm.Core.Attributes;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Tests.Support.Attributes
{
    /// <summary>
    /// Catálogo de atributos de teste (fábrica, sem arquivo): as chaves da regra 2 do GDD 58, a classe
    /// <c>atributos.jogador.guerreiro</c> e o arquétipo <c>atributos.teste_inimigo</c>. Reutilizado pelas stories seguintes.
    /// </summary>
    public sealed class TestAttributeCatalog : IAttributeContent
    {
        /// <summary>ID da classe do guerreiro.</summary>
        public const string WarriorId = "atributos.jogador.guerreiro";
        /// <summary>ID do arquétipo de teste.</summary>
        public const string EnemyId = "atributos.teste_inimigo";
        /// <summary>Arquétipo sem bases próprias: toda chave no padrão (dano_fisico 0, mult_dano_fisico 1).</summary>
        public const string NeutralId = "atributos.teste_neutro";
        /// <summary>Teto de resistência do jogador.</summary>
        public const float PlayerResistCap = 0.75f;
        /// <summary>Elementos com resistência no MVP.</summary>
        public static readonly IReadOnlyList<string> Elements = new[] { "fogo", "gelo", "raio", "veneno", "fisico" };

        private readonly List<ContentEntry<AttributeDefinitionData>> _attributes = new List<ContentEntry<AttributeDefinitionData>>();
        private readonly List<ContentEntry<ArchetypeData>> _archetypes = new List<ContentEntry<ArchetypeData>>();
        private int _nextHandle = 1;

        /// <summary>Cria o catálogo com o conteúdo do MVP, opcionalmente sem algumas chaves.</summary>
        public TestAttributeCatalog(params string[] omit)
        {
            var skip = new HashSet<string>(omit);
            // Ordem propositalmente fora da ordem ordinal: a montagem é que ordena.
            Add(skip, "vida_max", Int(0, Min(1), Min(1), true));
            Add(skip, "nivel_super_armor_base", Int(0, Range(0, 3), Range(0, 3), false));
            Add(skip, "mana_max", Int(0, Min(0), Min(0), true));
            Add(skip, "postura_max", Int(0, Min(1), Min(1), true));
            Add(skip, "dano_fisico", Frac(0, Min(0), Min(0), true));
            Add(skip, "dano_magico", Frac(0, Min(0), Min(0), true));
            Add(skip, "mult_dano_fisico", Frac(1, Min(0), Min(0), false));
            Add(skip, "mult_dano_magico", Frac(1, Min(0), Min(0), false));
            Add(skip, "mult_dano_postura", Frac(1, Min(0), Min(0), false));
            Add(skip, "defesa_fisica", Frac(0, Min(0), Min(0), true));
            foreach (string element in Elements)
                Add(skip, "resist_" + element, Frac(0, Range(-1f, PlayerResistCap), Range(-1f, 1f), true));
            Add(skip, "mult_vel_movimento", Frac(1, Range(0.5f, 1.3f), Range(0.5f, 1.3f), false));
            Add(skip, "mult_vel_acao", Frac(1, Range(0.8f, 1.25f), Range(0.8f, 1.25f), false));
            Add(skip, "mult_regen_postura", Frac(1, Min(0), Min(0), false));

            _archetypes.Add(new ContentEntry<ArchetypeData>(new DefHandle(_nextHandle++), WarriorId, new ArchetypeData
            {
                actorKind = ActorKind.Player,
                bases = new[] { new AttributeBaseData { attribute = "dano_fisico", value = 8 } },
                playerClass = new PlayerClassData
                {
                    strength = 14, vitality = 12, dexterity = 10, intellect = 6,
                    lifeBase = 80, postureBase = 60, manaBase = 0,
                },
            }));
            _archetypes.Add(new ContentEntry<ArchetypeData>(new DefHandle(_nextHandle++), EnemyId, new ArchetypeData
            {
                actorKind = ActorKind.Enemy,
                modifierCapacity = 16,
                bases = new[]
                {
                    new AttributeBaseData { attribute = "vida_max", value = 60 },
                    new AttributeBaseData { attribute = "postura_max", value = 40 },
                    new AttributeBaseData { attribute = "dano_fisico", value = 12 },
                    new AttributeBaseData { attribute = "defesa_fisica", value = 4 },
                },
            }));
            _archetypes.Add(new ContentEntry<ArchetypeData>(new DefHandle(_nextHandle++), NeutralId, new ArchetypeData
            {
                actorKind = ActorKind.Enemy,
                modifierCapacity = 8,
            }));
        }

        /// <inheritdoc/>
        public IReadOnlyList<ContentEntry<AttributeDefinitionData>> Attributes => _attributes;

        /// <inheritdoc/>
        public IReadOnlyList<ContentEntry<ArchetypeData>> Archetypes => _archetypes;

        /// <summary>Handle da definição pelo ID.</summary>
        public DefHandle HandleOf(string id) =>
            _attributes.Where(e => e.Id == id).Select(e => e.Handle)
                .Concat(_archetypes.Where(e => e.Id == id).Select(e => e.Handle)).FirstOrDefault();

        /// <summary>DTO de atributo pelo nome (para mutação nos testes de imutabilidade).</summary>
        public AttributeDefinitionData DataOf(string name) => _attributes.First(e => e.Id == AttributeCatalog.AttributePrefix + name).Data;

        /// <summary>DTO de arquétipo pelo ID.</summary>
        public ArchetypeData ArchetypeOf(string id) => _archetypes.First(e => e.Id == id).Data;

        private void Add(HashSet<string> skip, string name, AttributeDefinitionData data)
        {
            if (skip.Contains(name)) return;
            _attributes.Add(new ContentEntry<AttributeDefinitionData>(new DefHandle(_nextHandle++), AttributeCatalog.AttributePrefix + name, data));
        }

        private static AttributeDefinitionData Int(float def, AttributeLimitData player, AttributeLimitData enemy, bool displayed) =>
            new AttributeDefinitionData { kind = AttributeValueKind.Integer, defaultValue = def, playerLimit = player, enemyLimit = enemy, displayed = displayed };

        private static AttributeDefinitionData Frac(float def, AttributeLimitData player, AttributeLimitData enemy, bool displayed) =>
            new AttributeDefinitionData { kind = AttributeValueKind.Fraction, defaultValue = def, playerLimit = player, enemyLimit = enemy, displayed = displayed };

        private static AttributeLimitData Min(float min) => new AttributeLimitData { hasMin = true, min = min };

        private static AttributeLimitData Range(float min, float max) => new AttributeLimitData { hasMin = true, min = min, hasMax = true, max = max };
    }
}
