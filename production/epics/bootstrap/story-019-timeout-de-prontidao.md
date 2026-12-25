# Story 019: Um participante de prontidão que nunca responde leva a Erro aos 10 s (± 1 quadro), com o nome dele no log

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: O `SceneTransitioner` só sai de Carregando quando todos os `IReadinessParticipant` (`Name`, `IsReady`) avisaram ou quando estoura `timeout_carregamento`, que leva a Erro.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro com relógio `UiTime` falso; o teste usa `timeout_carregamento` = 10 s num `BootstrapConfig` de teste (o mínimo da faixa segura).

**Control Manifest Rules (this layer)**:
- Required: telas de carga e esperas em `UiTime`
- Required: knobs no `BootstrapConfig`

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 9 (F4):*

- [ ] **GIVEN** um participante de prontidão que nunca responde e `timeout_carregamento` = 10 s no teste, **WHEN** a carga começa, **THEN** aos 10 s (± 1 quadro) o estado vai para Erro e o log nomeia o participante

---

## Implementation Notes

*Do GDD regra 13, F4 e Edge Case "participante de prontidão nunca responde":*

- `falha_carga = t_carga > timeout_carregamento`, com `t_carga` medido em tempo real desde o início da carga.
- Mensagem: "Carregamento não concluído: [participante]"; com vários pendentes, todos os nomes.
- O pedido de Erro entra pela fila (prioridade Erro); "Tentar de novo" recarrega a mesma cena do zero (tela de erro, story 031).
- A consulta `IsReady` é feita uma vez por quadro, sem alocar.

---

## Out of Scope

- Story 018: Encerrar pendente liberado pelo mesmo timeout
- Story 031: a tela de erro

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/SceneTransitioner.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/ReadinessTimeoutTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: timeout de prontidão (F4), relógio real falso a 60 fps
  - Given: participante falso "ArenaSpawner" que nunca responde, `timeout_carregamento` = 10 s
  - When: a carga começa
  - Then: em 9.98 s ainda Carregando; aos 10 s (± 1 quadro) estado == Erro; o log contém "ArenaSpawner" (formato "Carregamento não concluído: ArenaSpawner")
  - Edge cases: participante que responde em 9.9 s → Jogando, sem Erro; dois travados → o log nomeia os dois; o tempo conta em tempo real, não em `GameTime` (escala 0 não congela o timeout)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/ReadinessTimeoutTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-014-primeira-cena-por-dados.md`
- Unlocks: `production/epics/bootstrap/story-031-tela-de-erro.md`
