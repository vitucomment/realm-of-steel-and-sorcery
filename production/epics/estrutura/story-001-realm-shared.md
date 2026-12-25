# Story 001: Assembly Realm.Shared com os tipos de valor comuns

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-007 §2)
**Requirement**: N/A — sem TR registrado; base dos contratos que os TRs dos outros épicos usam (ADR-007 §2)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes
**ADR Decision Summary**: Um assembly por módulo com referências explícitas conferidas por script. `Realm.Shared` guarda os tipos de valor e IDs usados por todos, sem engine.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: asmdef e Test Framework existem desde antes do corte, mas o comportamento no 6.7 não foi reverificado (Test Framework 1.9.0, pacotes de teste `builtin`). API Compatibility .NET Standard 2.1: `Span<T>`, `MathF` e `MidpointRounding` disponíveis; APIs só do .NET 5+ não existem.

**Control Manifest Rules (this layer)**:
- Required: `Realm.Shared`, `Realm.Foundation.Abstractions`, `Realm.Foundation.Events` e `Realm.Foundation.Actors` têm `noEngineReferences: true`
- Required: todo asmdef de runtime tem `autoReferenced: false` e referências por nome
- Forbidden: `Mathf`, `Vector3` ou qualquer tipo da engine em módulo sem engine

---

## Acceptance Criteria

*Do ADR-007 §2, escopo desta story:*

- [ ] `Realm.Shared.asmdef` em `Assets/Game/Shared/` com `noEngineReferences: true`, `autoReferenced: false` e sem referências, contendo só structs, enums e classes `static` de matemática própria, com os tipos `ActorId(Slot, Generation)`, `DefHandle`, `ActionId`, `FrameEvent`, `SpeedSourceId`, `SourceId`, `AttributeKey`, `ResourceKey`, `Float2`, `Float3`, `QuatF`, `PoseF`, `CapsuleShape`, `PhysicsLayers`, `PlayResult`, `ElementKey`, `PrimaryStats`, `EventId`, `ActionFinished` e `FactionId`; `ActorId` com igualdade e hash por (Slot, Generation) e a constante `ActorId.None` com slot −1 (ADR-009), diferente de qualquer ator válido; os membros `ActionId.None`, `FactionId.Neutral` e `SourceId.Debug` existem; `ActionFinished` tem exatamente os campos `ActorId` e `ActionId`, e `PrimaryStats` os 4 campos dos primários (decisões 3 e 7 do lote do TD)

---

## Implementation Notes

*Do ADR-007 §1–§2 e Implementation Guidelines:*

- Pasta `Assets/Game/Shared/`, asmdef e namespace `Realm.Shared`. É o primeiro assembly do projeto (Ordering Note do ADR-007).
- Só structs, enums e funções matemáticas próprias: os módulos puros não têm `Mathf` nem `Vector3`. `PoseF` = `Float3 Position` + `QuatF Rotation`; `QuatF` é quaternion como 4 floats.
- `ActorId` é `readonly struct` com `IEquatable<ActorId>`, `==`/`!=` e `GetHashCode` sem alocar; `default(ActorId)` nunca é um ator válido (o registro de atores do ADR-009 atribui IDs; slot 0 é o ambiente, slot 1 o jogador).
- `Slot` é `int` (o ADR-009 fixa `ActorId.None` com slot −1). `default(ActorId)` = (0, 0) não é ator válido porque o ambiente (slot 0) nasce com geração ≥ 1 (story 001 do épico `atores`).
- *Lote do TD (2026-12-25):* entram também em Shared `ElementKey` (decisão 2, ao lado de `AttributeKey` e `ResourceKey`: chave de valor lida por 58, 15, 12, pacote e itens), `PrimaryStats` (decisão 3: struct de 4 valores, sem comportamento; os campos vêm do ADR-008 §3; a F2 fica em `Realm.Core.Attributes`, e `Realm.Core.Attributes.Writing` não declara o tipo), `EventId` (decisão 6), `ActionFinished { ActorId, ActionId }` (decisão 7) e `FactionId` (decisão 22, com o membro `Neutral`, que é o do slot 0; demais valores do ADR-010 §5). `ActionId.None` já está na lista (decisão 9). Todos são structs ou enums sem engine; a story 002 depende deles (`IFrameEventSink`, `IActionFinishedSink`, `IFactionQuery`).
- `SourceId` inclui o valor `Debug` (ADR-008 §8 usa `SourceId.Debug`).
- *Membros conferidos pelo teste (decidido pelo Igris 2026-12-25):* `ActionId.None`, `FactionId.Neutral` e `SourceId.Debug`; `ActionFinished { ActorId ActorId; ActionId ActionId }`; `PrimaryStats` com os 4 primários do ADR-008 §2 (Força, Vitalidade, Destreza, Intelecto), campos `int` (GDD 58 regra 3: inteiros a partir de 1) nomeados `Strength`, `Vitality`, `Dexterity` e `Intellect` (nomes C# decididos pelo Igris 2026-12-25; o ADR fixa só os primários). `default(ActorId)` = (0, 0) também difere de (0, 1), o primeiro ID do ambiente.
- Os campos exatos de `FrameEvent`, `PlayResult`, `CapsuleShape` e `PhysicsLayers` vêm dos ADRs que os introduzem (002, 010). Onde o ADR não fixa um campo, crie o mínimo e deixe a story do módulo dono acrescentar.
- `[assembly: InternalsVisibleTo("Realm.Tests.EditMode.Foundation")]` só se o teste precisar de algo `internal`.

---

## Out of Scope

- Story 002: os contratos de `Realm.Foundation.Abstractions`
- Story 007: a linha de `Realm.Shared` na matriz e o script que a confere

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Shared/Realm.Shared.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/ActionFinished.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/ActionId.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/ActorId.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/AttributeKey.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/CapsuleShape.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/DefHandle.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/ElementKey.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/EventId.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/FactionId.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/Float2.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/Float3.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/FrameEvent.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/PhysicsLayers.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/PlayResult.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/PoseF.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/PrimaryStats.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/QuatF.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/ResourceKey.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/SourceId.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/SourceKind.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Shared/SpeedSourceId.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Shared/SharedAssemblyTests.cs` (13 testes)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Realm.Tests.EditMode.Foundation.asmdef` (referência a Realm.Shared)

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: asmdef e conteúdo do `Realm.Shared`
  - Given: o `Realm.Shared.asmdef`
  - When: o JSON é lido
  - Then: `noEngineReferences == true`, `autoReferenced == false`, `references` vazio
  - Given: o assembly carregado
  - When: os tipos públicos são listados
  - Then: os 20 tipos nomeados existem; cada tipo é struct, enum ou classe `static`; nenhuma classe instanciável
  - Then: `ActionId.None`, `FactionId.Neutral` e `SourceId.Debug` existem (por reflexão: membro de enum ou campo/propriedade `static`)
  - Then: por reflexão, os campos públicos de instância de `ActionFinished` são exatamente `ActorId` (tipo `ActorId`) e `ActionId` (tipo `ActionId`), e os de `PrimaryStats` exatamente `Strength`, `Vitality`, `Dexterity` e `Intellect`, todos `int` (decidido pelo Igris 2026-12-25)
  - When: `GetReferencedAssemblies()` é chamado
  - Then: nenhum nome começa com `UnityEngine` ou `UnityEditor`
  - Given: `ActorId(3,1)` e `ActorId(3,1)`
  - Then: `Equals`, `==` e `GetHashCode` coincidem
  - Edge cases: `ActorId.None.Slot == -1`; `(3,1)` ≠ `(3,2)` (geração velha); `(3,1)` ≠ `(4,1)`; `default(ActorId)` ≠ `ActorId.None` e ≠ `(0,1)`; comparar não aloca

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Shared/SharedAssemblyTests.cs`: must exist and pass

**Status**: [x] Exists — 13/13 desta story passam (EditMode batchmode 2026-12-25; 14/14 no assembly com o teste de infraestrutura)

---

## Dependencies

- Depends on: None
- Unlocks: `production/epics/estrutura/story-002-realm-foundation-abstractions.md`

## Completion Notes
**Completed**: 2026-12-25
**Criteria**: 1/1 passing (AC-1 coberto pelos 13 testes de `SharedAssemblyTests.cs`)
**Deviations**: ADVISORY — `Float2`, `Float3`, `QuatF`, `PoseF` e demais structs compostos sem `IEquatable<T>`; comparar ou usar como chave cai em `ValueType.Equals` (boxing). Resolver antes de o determinismo do combate (ADR-003) compará-los. ADVISORY — `ModifierOp` está em Shared na tabela do ADR-008 e não na lista desta story; a story de `Realm.Core.Attributes.Writing` o cria, ou o ADR-007 §2 o acrescenta.
**Test Evidence**: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Shared/SharedAssemblyTests.cs`
**Reviewed by**: lead-programmer (LP-CODE-REVIEW APPROVE); QL-TEST-COVERAGE ADEQUATE; /code-review APPROVED WITH SUGGESTIONS

## Calls beyond the design
Mantidas pelo Igris por delegação de Victor (modo automático, 2026-12-25); Victor pode mudar qualquer uma:
- `SourceKind` em Shared, valores do ADR-008 (`SourceKind.cs`) · kept 2026-12-25
- `ActionId.None` = índice −1; `default(ActionId)` é a ação 0 (`ActionId.cs`) · kept 2026-12-25
- `ActorId.None` = (−1, 0) como `static readonly` (`ActorId.cs`) · kept 2026-12-25
- `FactionId : byte` com `Neutral = 0`, `Player = 1`, `Enemy = 2` (`FactionId.cs`) · kept 2026-12-25
- `FrameEvent.BonePose` (`PoseF`), nome do campo da emenda C4 (`FrameEvent.cs`) · kept 2026-12-25
- Todos os IDs e chaves com `IEquatable`, `==`, `!=` (arquivos de ID) · kept 2026-12-25
- `Float2`/`Float3` com `Zero`, `Dot`, `+`, `-`, `*` (e `Cross`, `SqrMagnitude` no `Float3`); `QuatF` só `Identity` · kept 2026-12-25
- `DefHandle.IsValid => Value > 0` (ADR-004) · kept 2026-12-25
