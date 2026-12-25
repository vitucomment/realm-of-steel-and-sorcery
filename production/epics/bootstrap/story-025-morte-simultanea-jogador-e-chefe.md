# Story 025: Jogador e chefe morrendo no mesmo quadro levam a Derrota e, após a recarga, o chefe está vivo e não há drop na arena

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: O Bootstrap recebe Vitória/Derrota pela própria interface `IGameOutcomeSink`, que o Dano (15) chama ao fechar o lote; a Derrota tem prioridade e a recarga da arena é uma carga aditiva do zero.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode com a cena de arena de teste da story 014. Até o Dano (15) existir, um emissor falso chama `IGameOutcomeSink` com as duas mortes no mesmo lote; o chefe e o drop são marcadores de cena criados pelo `ArenaSpawner` (épico `atores`) ou por um falso equivalente.

**Control Manifest Rules (this layer)**:
- Required: só o `GameStateMachine` muda o estado; Derrota vence na fila
- Required: nascimentos entram só pela fila do registro de atores (o chefe renasce pela carga, não por escrita direta)

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 21:*

- [ ] **GIVEN** o jogador e o chefe morrem no mesmo quadro, **WHEN** os eventos são processados, **THEN** o estado vai para Derrota e, após a recarga, o chefe está vivo e não há drop na arena

---

## Implementation Notes

*Do GDD Edge Case "chefe também morre no quadro da morte do jogador" e Interactions (Dano, Loot):*

- A morte do jogador é avaliada primeiro: `ReportDefeat` no mesmo lote que a vitória faz Derrota vencer (a Vitória, se reportada, é descartada com registro).
- No MVP a arena recarrega do zero: tudo da cena de conteúdo é descarregado (o drop some com a cena, Interactions linha Loot) e o spawner recria o chefe.
- O teste usa a sequência completa: Derrota → continuar (story 022) → Carregando → Jogando, e então inspeciona a cena nova.

---

## Out of Scope

- Épico `dano`: a chamada real a `IGameOutcomeSink`
- Épico `atores`: o `ArenaSpawner` e o registro
- Loot (37, Feature): o drop real

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameOutcomeSink.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/SimultaneousDeathTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/Bootstrap/FakeOutcomeEmitter.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: morte simultânea favorece a derrota (DEFERRED em parte: a verificação com chefe e drop reais é da integração do M1)
  - Given (PlayMode, `Tests/PlayMode/Bootstrap/`): `FakeOutcomeEmitter` na `TestArena` com um "chefe" falso que registra vitória e um contador de drops
  - When: morte do jogador e morte do chefe publicadas no mesmo passo, nas duas ordens
  - Then: estado == Derrota; nenhum evento de vitória é aceito pelo `GameOutcomeSink`; depois do continuar e da recarga, o chefe falso está vivo e a cena tem 0 drops
  - Edge cases: chefe morre um passo antes do jogador → vitória (fora desta regra, registrar o resultado); a recarga recria a cena do zero (nenhum objeto da sessão anterior sobrevive)
  - Integração do M1: repetir com chefe e Dano reais, mesmo resultado

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/SimultaneousDeathTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-022-derrota-e-continuar-f3.md`, `production/epics/bootstrap/story-014-primeira-cena-por-dados.md`, épico `atores` (stories a criar: `ArenaSpawner` como participante de prontidão)
- Unlocks: nenhuma story deste épico diretamente
