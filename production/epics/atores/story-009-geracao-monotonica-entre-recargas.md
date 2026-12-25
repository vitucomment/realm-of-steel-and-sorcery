# Story 009: Um registro novo, criado na recarga da arena com o contador de gerações do contexto persistente, nunca repete um ActorId já emitido no processo

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Escopo e gerações")
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (com ADR-003 §1: contexto persistente e `SceneContext`)
**ADR Decision Summary**: O registro é serviço do `SceneContext` da arena, mas o contador de geração por slot é monotônico no processo: vive no contexto persistente e não recomeça na recarga, para que um `ActorId` velho guardado fora da arena nunca coincida com um ator novo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. O contador é objeto injetado, nunca campo `static` (ADR-003: Play Mode sem recarga de domínio no 6.6+).

**Control Manifest Rules (this layer)**:
- Required: `ActorId` é `(Slot, Generation)`, atribuído só pelo registro de atores
- Forbidden: nunca guardar estado de jogo em campo `static` (Cross-Cutting, ADR-003)

---

## Acceptance Criteria

*Do ADR-009 §1, escopo desta story:*

- [x] Dois `ActorRegistry` construídos em sequência com o mesmo `ActorGenerationStore` (simulando recarga da arena) atribuem ao mesmo slot gerações sempre maiores que as do registro anterior, e um `ActorId` emitido pelo primeiro dá `IsAlive == false` no segundo, inclusive para os slots 0 e 1

---

## Implementation Notes

*Do ADR-009 §1:*

- `ActorGenerationStore` (classe C# pura em `Realm.Foundation.Actors`): array de gerações por slot, dimensionado pelo maior `max_atores` visto (cresce só na construção de um registro, nunca no passo).
- Quem cria o store no contexto persistente e o entrega ao registro da arena é a instalação (story 012). Aqui, o registro só o recebe por construtor.
- O ambiente do slot 0 também ganha geração nova a cada registro.
- Overflow do `int` de geração: fora do alcance prático; documentar o comportamento (sem wrap silencioso: diagnóstico).

---

## Out of Scope

- Story 012: instalação do store no contexto persistente

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorGenerationStore.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorGenerationStoreTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: gerações monotônicas entre registros com o mesmo store
  - Given: um `ActorGenerationStore`; registro R1 com ambiente, jogador e inimigo no 2; `ActorId` de 0, 1 e 2 guardados
  - When: R2 é construído com o mesmo store e recebe o jogador e um inimigo
  - Then: para os slots 0, 1 e 2, `Generation` em R2 > a de R1; `R2.IsAlive(idDeR1) == false` para os três
  - Given: R3 com `max_atores` maior que R1 e R2 no mesmo store
  - Then: os slots antigos seguem crescendo e os novos começam válidos (geração ≥ 1)
  - Edge cases: dois stores diferentes não compartilham gerações (controle); geração no limite do `int` gera diagnóstico, sem wrap silencioso (store semeado no teste)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorGenerationStoreTests.cs`: must exist and pass

**Status**: [x] EditMode 225/225 — production/qa/evidence/sprint-002-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-008-is-alive-com-id-velho.md`
- Unlocks: `production/epics/atores/story-012-pre-passo-no-tick-e-no-late-update.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-002-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- Store explícito no construtor de três argumentos. O construtor de dois argumentos cria contexto independente. Esgotamento recusa o nascimento e relata o slot. Se faltar geração ao ambiente, a construção falha após diagnóstico.
