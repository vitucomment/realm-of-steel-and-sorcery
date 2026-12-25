# Story 024: Cada mudança de estado de combate publica um CombatStateChanged entregue na subetapa 6b

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (States and Transitions; Interactions: HUD, Debug, Chefes)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§8; com ADR-008 §5 para o canal)
**ADR Decision Summary**: O 5 publica `CombatStateChanged { ActorId, From, To, ActionId }` por um canal `IStepEventSource` do ADR-008, entregue na 6b; HUD, Debug e Chefes assinam.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; `StepEventChannel<T>` de `Realm.Foundation.Events`.

**Control Manifest Rules (this layer)**:
- Required: tipos de evento `unmanaged`, do assembly do dono, com capacidade declarada ou fundidos por chave
- Forbidden: nunca usar `event Action` no passo
- Forbidden: nunca inscrever em canal de passo durante o passo [subscribe_during_step]

---

## Acceptance Criteria

*Do ADR-009 §8:*

- [ ] Cada transição publica um `CombatStateChanged { ActorId, From, To, ActionId }`, entregue no flush da 6b, na ordem de slot: a mudança de enum (Livre → EmAcao, forçados, fim de ação → Livre) e a troca de ação sem mudança de enum (EmAcao → EmAcao por cancelamento, Reagindo → Reagindo nova), esta com `From == To` e o `ActionId` novo; `ActionId` é a ação que entra (`ActionId.None` ao ir para Livre); uma escrita sem mudança de enum nem de ação não publica nada; o assinante não recebe nada antes da 6b

---

## Implementation Notes

*Do ADR-009 §8 e ADR-008 §5:*

- Decidido (ADR-009 §8, emenda 2026-12-25): publica também quando a ação corrente muda e o enum não (`From == To`, `ActionId` novo, p.ex. EmAcao → EmAcao por cancelamento), e ao ir para Livre com `ActionId.None` (Shared). Um único canal; HUD, Debug e Chefes veem combos e reações repetidas.
- Canal sem fusão, com capacidade = `max_atores` × trocas possíveis por passo (2: forçado ou voluntário, e fim de ação), declarada na composição.
- `CombatStateChanged` mora no 5 (emenda C13).

---

## Out of Scope

- Assinantes (HUD, Debug, Chefes)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/CombatStateChanged.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/CombatStateChangedTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `CombatStateChanged` por transição, entregue na 6b
  - Given: canal com assinante espião; atores nos slots 2 e 3
  - When: num passo, o slot 3 passa Livre → EmAcao (ação A) e o slot 2 recebe uma Reação forçada aplicada (EmAcao → Reagindo, ação R)
  - Then: antes do flush da 6b o espião não recebeu nada; no flush recebe [slot 2: EmAcao → Reagindo, R], [slot 3: Livre → EmAcao, A], nessa ordem
  - Given: ator em EmAcao com A, cancelado para B; e ator em Reagindo com R1 que recebe nova Reação R2
  - Then: um evento cada, `From == To` (EmAcao/EmAcao com B; Reagindo/Reagindo com R2)
  - Given: `ActionFinished` da ação corrente
  - Then: evento EmAcao → Livre com `ActionId.None`
  - Given: escrita sem mudança de enum nem de ação (forçado ignorado, pedido expirado, `ActionFinished` de outra ação, `PlayResult` recusado)
  - Then: nenhum evento
  - Edge cases: forçado e fim de ação no mesmo passo para o mesmo ator → dois eventos na ordem em que ocorrem (etapa 2, depois lote da 3), dentro da capacidade declarada (`max_atores` × 2); flush sem transições não chama o assinante; publicação sem alocação
  - Regra: eventos com `From == To` e `ActionId.None` ao ir para Livre fazem parte do ADR-009 §8 (emenda 2026-12-25)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/CombatStateChangedTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-013-matriz-de-forcados.md`, `production/epics/estrutura/story-005-canal-sem-fusao-capacidade-e-transbordo.md`
- Unlocks: `production/epics/frame-data/story-031-painel-de-linha-do-tempo-devtools.md`
