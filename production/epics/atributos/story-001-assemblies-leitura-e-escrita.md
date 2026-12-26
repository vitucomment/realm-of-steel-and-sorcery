# Story 001: Assemblies de leitura e escrita, com o serviço interno inalcançável pelo leitor

> **Epic**: Atributos, modificadores e recursos
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regras 8 e 14; fonte do critério: ADR-008, Validation Criteria)
**Requirement**: `TR-atributos-001` (com `TR-atributos-002`: a escrita de recursos passa pelo assembly restrito)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§3; com ADR-007 §7 para a matriz)
**ADR Decision Summary**: A escrita fica num assembly só de interfaces, `Realm.Core.Attributes.Writing` (`autoReferenced: false`), que só os assemblies da matriz referenciam; a implementação `AttributeService` é `internal sealed` com implementação explícita, e o instalador registra só as interfaces.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, .NET Standard 2.1, `noEngineReferences: true` nos três asmdefs de runtime. Nenhuma API pós-corte no runtime.

**Control Manifest Rules (this layer)**:
- Required: `AttributeService` é `internal`, com implementação explícita; toda escrita de recurso passa por `IResourceWriter.Alter` com um `ResourceWriteReason`
- Required: só os assemblies da matriz referenciam `Realm.Core.Attributes.Writing`, que tem `autoReferenced: false`
- Forbidden: nunca usar token de escrita verificado em runtime no lugar da matriz de assemblies (ADR-008, Alternative 3)
- Forbidden: nunca guardar estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do ADR-008 §3 e Validation Criteria, escopo desta story:*

- [x] Os asmdefs `Realm.Core.Attributes` e `Realm.Core.Attributes.Writing` (este com `autoReferenced: false` e só interfaces e tipos de escrita) existem sem engine, cada um com sua linha em `tools/ci/assembly-matrix.json`; um asmdef fora da matriz que referencie `Writing` faz o `Check-Assemblies.ps1` falhar, e um teste confirma que nenhum tipo público de `Realm.Core.Attributes` implementa `IResourceWriter`, `IModifierWriter` ou `IPrimaryStatsWriter`

---

## Implementation Notes

*Do ADR-008 §3 e Key Interfaces:*

- `Realm.Core.Attributes.Writing` (`Assets/Game/Core/Attributes/Writing/`): `IResourceWriter`, `IModifierWriter`, `IPrimaryStatsWriter`, `Modifier`, `ResourceChange`, `ResourceWriteReason`. `PrimaryStats` **não** mora aqui: é um struct de 4 valores, sem comportamento, em `Realm.Shared` (lote do TD, decisão 3), para que a tela de personagem (51, VS) e o HUD leiam primários sem referenciar `Writing`; `IPrimaryStatsWriter` o usa na assinatura. Referências: `Realm.Shared` só.
- `Realm.Core.Attributes` (`Assets/Game/Core/Attributes/`): `IAttributeReader`, `IResourceReader`, `ResourceValue`, `AttributeFlags`, `ModifierView`, `AttributeChanged`, `ResourceChanged` e o `AttributeService` `internal sealed` (aqui só o esqueleto com implementação explícita; o comportamento vem nas stories seguintes). Referências: `Realm.Shared`, `Realm.Foundation.Abstractions`, `Realm.Foundation.Events`, `Realm.Core.Attributes.Writing`, e o assembly do catálogo que expõe `IDataCatalog<T>` conforme a coluna "Depende de" da `architecture.md` (linha 58).
- Linhas da matriz: `Writing` referenciável só por Dano (15), Postura (16), Equipamento (36), `Realm.Core.Attributes`, `Realm.Core.Attributes.DevTools`, as extensões `*.DevTools` que usam canais de debug, `Realm.Tests.EditMode.Core`, `Realm.Tests.EditMode.Feature` e `Realm.Tests.Support` (tabela do §3). As linhas do VS (17, 22, 28, 40) entram quando esses módulos existirem.
- Use o template de asmdef da story 009 do épico `estrutura`.
- `[assembly: InternalsVisibleTo("Realm.Tests.EditMode.Core")]` e, mais tarde, `"Realm.Core.Attributes.DevTools"` (story 025).
- Caso de fixture do `Check-Assemblies.ps1`: um asmdef `Realm.Fake.Leitor` que referencia `Writing` sem estar na coluna da matriz falha na regra 1.

---

## Out of Scope

- Story 002: definições do catálogo e o asmdef `Realm.Core.Attributes.Authoring`
- Story 003 em diante: comportamento da ficha e dos recursos
- Story 025: asmdef `Realm.Core.Attributes.DevTools`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/Realm.Core.Attributes.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/*.cs` (contratos de leitura, tipos de evento, `AttributeService.cs` esqueleto, `AssemblyInfo.cs`)
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/Writing/Realm.Core.Attributes.Writing.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/Writing/*.cs`
- `tools/ci/assembly-matrix.json` (linhas novas)
- `tools/ci/tests/fixtures/` (caso do leitor fora da matriz)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributesAssemblyTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: asmdefs de leitura e escrita, matriz e ausência de escritor público
  - Given: os asmdefs `Realm.Core.Attributes` e `Realm.Core.Attributes.Writing` lidos como JSON no teste
  - When: o teste inspeciona os campos
  - Then: os dois têm `noEngineReferences: true`; `Writing` tem `autoReferenced: false`; cada um tem linha em `tools/ci/assembly-matrix.json`
  - Given: todos os tipos do assembly `Writing` por reflexão
  - Then: cada tipo é interface, struct ou enum (nenhuma classe com lógica)
  - Given: todos os tipos `public` de `Realm.Core.Attributes` por reflexão (`Assembly.GetExportedTypes()`)
  - Then: nenhum é atribuível a `IResourceWriter`, `IModifierWriter` ou `IPrimaryStatsWriter`; `AttributeService` existe, não é público e é `sealed`
  - Given: a fixture `Realm.Fake.Leitor` que referencia `Writing` sem estar na coluna da matriz
  - When: `Check-Assemblies.ps1` roda sobre a fixture (`Test-CheckAssemblies.ps1`)
  - Then: sai com código diferente de zero e cita a regra 1 e o nome do asmdef
  - Edge cases: a mesma fixture listada na matriz passa (o teste não é falso positivo); o repositório real passa no `Check-Assemblies.ps1` sem erro

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributesAssemblyTests.cs`: must exist and pass
- Logic: `tools/ci/tests/Test-CheckAssemblies.ps1` com o caso do leitor fora da matriz: must pass

**Status**: [x] EditMode 422/422 — production/qa/evidence/sprint-006-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md`, `production/epics/estrutura/story-003-step-event-channel-buffer-duplo.md`, `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`, `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`
- Unlocks: `production/epics/atributos/story-002-definicoes-do-catalogo-e-chaves.md`, `production/epics/atributos/story-003-f1-valor-final.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-006-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 422/422.

## Calls beyond the design

- ModifierOp (Flat, Percent, Multiplier) adicionado ao Realm.Shared, onde o ADR-008 o põe e ainda faltava
- Valores de ResourceWriteReason: Damage, Heal, Cost, Regeneration, Posture, Reset, Debug
- Esqueleto do AttributeService lança NotImplementedException até a story atributos-003 em vez de devolver padrões silenciosos
- Realm.Core.Attributes não referencia o catálogo: IDataCatalog<T> está em Realm.Foundation.Abstractions
- Realm.Core.Damage passa a referenciar Attributes e Attributes.Writing (pendência da dano-001); fixtures regra-1-escrita e regra-1-escrita-ok em tools/ci/tests (saída em production/qa/evidence/sprint-006-check-assemblies-fixtures.txt)
