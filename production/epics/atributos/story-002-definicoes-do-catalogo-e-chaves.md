# Story 002: Definições de atributo, arquétipo e classe montadas do catálogo, com chaves densas resolvidas uma vez

> **Epic**: Atributos, modificadores e recursos
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regras 1, 2, 14)
**Requirement**: `TR-atributos-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables (padrão Authoring emendado pelo ADR-007), com ADR-008 §1
**ADR Decision Summary**: Definições `atributo.<nome>`, `atributos.<arquetipo>` e `atributos.jogador.<classe>` são DTOs `[System.Serializable]` do módulo, embrulhados por ScriptableObjects em `Realm.Core.Attributes.Authoring`; na montagem o catálogo copia cada DTO para uma estrutura imutável lida por `IDataCatalog<T>`, e cada chave recebe um índice denso, resolvido por nome uma única vez na composição.
**ADR Version**: ADR-004 2026-12-24; ADR-008 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH (vem do catálogo, ADR-004: Addressables e 6.7 pós-corte); o módulo em si é LOW
**Engine Notes**: Os DTOs ficam no módulo sem engine: campos públicos, sem `readonly`, propriedades, `Dictionary` ou nullable, nomes congelados (sem `[FormerlySerializedAs]`). Só o `Authoring` vê `ScriptableObject`. Nada aqui usa Addressables.

**Control Manifest Rules (this layer)**:
- Required: todo número de design vive numa definição do catálogo, com validação que bloqueia o build
- Required: os módulos 5, 13, 15, 16 e 58 mantêm `noEngineReferences: true`; contrato consumido por módulo sem engine mora em Abstractions ou no próprio módulo
- Forbidden: nunca `Resources.Load`, `FindObjectOfType` ou campos estáticos mutáveis para ligar módulos [static_service_lookup]
- Guardrail: resolução de chaves por nome e cópia dos DTOs só na montagem; nenhuma busca por texto durante o jogo

---

## Acceptance Criteria

*Do GDD, regras 1 e 2, e ADR-008 §1, escopo desta story:*

- [x] Com um catálogo de teste injetado contendo as chaves da regra 2 do GDD, a classe `guerreiro` e um arquétipo de teste, a montagem atribui a cada `atributo.<nome>` um `AttributeKey` denso de 0 a N−1 e a `vida`, `mana` e `postura` um `ResourceKey`, preenche o `AttributeKeys` injetado por nome uma única vez, e `IDataCatalog<T>` devolve estruturas de runtime imutáveis com tipo (inteiro ou fração), padrão, limites por tipo de ator e marca de exibida de cada chave, e com os primários F14 V12 D10 I6 e as bases 80/60/0 da classe

---

## Implementation Notes

*Do ADR-008 §1 e ADR-004 §1, §4 e Implementation Guidelines:*

- DTOs no módulo: `AttributeDefinitionData`, `ArchetypeData`, `PlayerClassData`. Guardam nomes e `DefHandle`, nunca `AttributeKey`.
- `Realm.Core.Attributes.Authoring` (`Assets/Game/Core/Attributes/Authoring/`): subclasses de `Definition` registradas com `[DefinitionType("atributo", owner: "GDD 58")]` e `[DefinitionType("atributos", owner: "GDD 58")]`, cada uma embrulhando o DTO. Linha própria na matriz.
- `ArchetypeData` traz a capacidade de modificadores da ficha (padrão 48) e o tipo de ator (jogador/inimigo) que seleciona os limites da regra 2.
- Fórmulas da F2 ficam na definição da classe (coeficientes da Tuning Knobs, valores padrão do GDD); a aplicação é da story 008.
- Mudanças de definição em jogo não alteram estruturas já montadas (imutabilidade, ADR-004 §5).

---

## Out of Scope

- Story 020: validadores de build (`IDefinitionValidator<T>`) das definições e dos modificadores
- Story 021: os assets reais do MVP em `Assets/Content/Definitions/`
- Story 008: aplicação da F2

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeDefinitionData.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/ArchetypeData.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/PlayerClassData.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeKeys.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/Authoring/Realm.Core.Attributes.Authoring.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/Authoring/*Definition.cs`
- `tools/ci/assembly-matrix.json` (linha do Authoring)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeCatalogTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/Attributes/TestAttributeCatalog.cs` (catálogo de teste injetável, reutilizado pelas stories seguintes)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: montagem do catálogo, chaves densas e estruturas de runtime
  - Given: um catálogo de teste injetado (fábrica de fixtures, sem arquivo) com as chaves da regra 2 do GDD, a classe `guerreiro` e um arquétipo de teste
  - When: a montagem roda
  - Then: os `AttributeKey.Index` atribuídos formam exatamente o conjunto {0..N−1}, sem repetição, com N igual ao número de definições `atributo.<nome>`
  - Then: `vida`, `mana` e `postura` recebem `ResourceKey` distintos; o `AttributeKeys` injetado tem `vida_max`, `postura_max`, `mana_max` e as demais chaves usadas pelo código resolvidas para os índices certos (comparar pelo nome de cada definição)
  - Then: para cada chave, `IDataCatalog<T>` devolve tipo (inteiro/fração), padrão, limites por tipo de ator e marca de exibida iguais aos da fixture (ex.: `resist_fogo` com teto 0,75 jogador e 1,0 inimigo, piso −1,0; `mult_vel_acao` 0,8–1,25)
  - Then: a classe `guerreiro` devolve primários F14 V12 D10 I6 e bases 80/60/0
  - Then: a estrutura de runtime é imutável (campos `readonly` ou só propriedades get; mudar o DTO depois da montagem não muda o que o catálogo devolve)
  - Edge cases: montar duas vezes o mesmo catálogo dá os mesmos índices (ordem determinística); uma chave de código ausente do catálogo falha a montagem com erro nomeando a chave; o resolvedor por nome é chamado uma única vez (contador na fixture); nenhum campo `static` guarda o catálogo

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeCatalogTests.cs`: must exist and pass

**Status**: [x] EditMode 471/471 — production/qa/evidence/sprint-007-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atributos/story-001-assemblies-leitura-e-escrita.md`; `IDataCatalog<T>`, `Definition`, `DefinitionTypeAttribute` e a montagem do catálogo do épico `catalogo` (`production/epics/catalogo/`, stories a criar)
- Unlocks: `production/epics/atributos/story-003-f1-valor-final.md`, `production/epics/atributos/story-008-f2-primarios-do-jogador.md`, `production/epics/atributos/story-020-validacao-de-build-dos-modificadores.md`, `production/epics/atributos/story-021-definicoes-do-mvp.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-007-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 471/471.

## Calls beyond the design

- IAttributeContent (entradas com handle, ID e DTO) é a entrada da montagem; o adaptador sobre o ContentCatalog entra com o instalador do módulo
- Chaves densas pela ordem ordinal dos IDs atributo.*; o nome da chave é o segundo nível do ID, sem campo de nome no DTO
- Classe do jogador composta no ArchetypeData (playerClass, válido só com ActorKind.Player), porque arquétipo e classe dividem o prefixo atributos
- Limites: Player usa playerLimit; Enemy, Boss e os demais usam enemyLimit; ausente vira infinito
- Recursos com ResourceKey fixos: vida 0, mana 1, postura 2, no próprio AttributeKeys; segunda resolução do AttributeKeys é recusada (o contador da fixture virou essa recusa)
- Chave inexistente nas bases de um arquétipo falha a montagem; ausente usa o padrão da chave
- Teste de estático mutável dos atributos passa a ignorar caches de lambda do compilador
