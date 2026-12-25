# Story 018: Com jogador e chefe zerando a vida no mesmo passo, o Bootstrap recebe uma única ReportDefeat ao fechar o lote e entra em Derrota

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 10; Core Rules, regras 9 e 10; Detailed Design, tensão 2; Edge Cases, "jogador e o chefe morrem no mesmo passo")
**Requirement**: `TR-dano-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (seção "Derrota"; caso "Troca letal na fase final"), com ADR-003 (`IGameOutcomeSink`, fila do `GameStateMachine`)
**ADR Decision Summary**: O 15 chama `IGameOutcomeSink.ReportDefeat()` no máximo uma vez por passo, ao fechar o lote, se o slot 1 ficou `Dead`; na morte simultânea de jogador e chefe só `ReportDefeat` é chamado; a chamada só enfileira o pedido no `GameStateMachine`, idempotente.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; `IGameOutcomeSink` está em `Realm.Foundation.Abstractions`.

**Control Manifest Rules (this layer)**:
- Required: `ReportDefeat()` no máximo uma vez por passo, ao fechar o lote, se o slot 1 ficou `Dead`; na morte simultânea de jogador e chefe, só Derrota
- Forbidden: nunca mudar estado de jogo dentro de `OnEvents` (por isso a Derrota não sai de um assinante de `ActorDied`)

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 10:*

- [ ] **GIVEN** o jogador (slot 1) e o chefe acertando-se no mesmo passo com golpes letais, **THEN** os dois acertos resolvem (o atacante que morre ainda tem o seu acerto já emitido resolvido), os dois ficam `Dead`, o canal `ActorDied` recebe dois eventos e o `IGameOutcomeSink` falso recebe exatamente uma `ReportDefeat()`, chamada depois do último acerto do lote

---

## Implementation Notes

*Do ADR-001 "Derrota":*

- Ao fim de `ResolveBatch`, se `LifeState[1]` mudou para `Dead` neste lote, chamar `ReportDefeat()` uma vez. Não há `ReportVictory` (nenhum GDD define Vitória).
- "O Bootstrap entra em Derrota" é do lado do 59: aqui o teste para no falso; a transição real e a recarga sem drop são do épico bootstrap (story de morte simultânea).
- O drop do chefe não acontece porque a arena recarrega (Edge Cases); não é lógica do 15.

---

## Out of Scope

- A máquina de estados e a tela de Derrota: épico bootstrap
- Loot (37): Feature

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DefeatReportTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: derrota na morte simultânea
  - Given: jogador (slot 1) e chefe (slot 2) com vida 10, um pacote letal de cada lado no mesmo passo; `IGameOutcomeSink` falso e um registro de chamadas compartilhado com os estágios falsos
  - When: o lote resolve e o canal faz flush
  - Then: os dois acertos resolvem; `IsDead` verdadeiro para os dois; `ActorDied` recebe dois eventos; `ReportDefeat()` é chamado exatamente uma vez, depois da última chamada de estágio do lote
  - Edge cases: só o chefe morrendo → zero `ReportDefeat`; jogador recebendo dois acertos letais no mesmo passo → uma `ReportDefeat`; jogador já `Dead` em passo anterior não gera nova `ReportDefeat`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DefeatReportTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-017-morte-no-lote.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`IGameOutcomeSink`)
- Unlocks: `production/epics/bootstrap/` (story de morte simultânea de jogador e chefe)
