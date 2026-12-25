# Story 027: No meio de uma esquiva, Esc para o personagem no mesmo quadro e, ao despausar, ele continua sem salto

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Visual/Feel
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: A fila de transições é resolvida antes do laço no mesmo quadro e F1 zera a escala, então nenhum passo roda no quadro do Esc; a interpolação do filho visual usa o `alpha` congelado, e a despausa retoma do mesmo estado.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Verificação quadro a quadro por Profiler ou gravação a 60 fps no notebook de referência (RTX 4050 Laptop). O pedido de pausa chega pelo mapa `sistema` lido por callback; um atraso de 1 quadro do Input System no modo dinâmico entra no limite do Game Feel (≤ 16,7 ms).

**Control Manifest Rules (this layer)**:
- Required: a fila de transições é resolvida antes do laço de simulação no mesmo quadro
- Required: `IInterpolated` escreve só no filho visual

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 16 ([Play]):*

- [ ] **GIVEN** o jogador no meio de uma esquiva, **WHEN** aperta Esc, **THEN** o personagem para no mesmo quadro (verificado quadro a quadro no Profiler ou numa gravação a 60 fps) e, ao despausar, continua sem salto

---

## Implementation Notes

*Do GDD Game Feel ("Pausa no mesmo quadro", "Despausa limpa"):*

- Nenhum código novo esperado: a story verifica o feel das stories 002, 004, 006, 007 e 023 juntas com a esquiva real.
- Evidência: gravação a 60 fps (ou captura do Profiler) mais capturas do último quadro antes do Esc, do primeiro com pausa e do primeiro depois da despausa, retidas em `production/qa/evidence/`, com sign-off do lead (Visual/Feel).
- Se falhar, o primeiro suspeito é a ordem entre o callback de entrada e `ResolvePending()` no `Update` do `GameRoot`.

---

## Out of Scope

- Story 026: o buffer na pausa
- Épicos `locomocao` e `animacao`: a esquiva em si

---

## Files

- `production/qa/evidence/bootstrap-027-pausa-na-esquiva/` (gravação e capturas)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pausa congela a esquiva no mesmo quadro (DEFERRED: integração do M1, com personagem e animação reais)
  - Manual check:
    - Setup: build de desenvolvimento ou Editor na arena, 60 fps travados, gravação de tela a 60 fps (ou Profiler com marcador por quadro) e o painel "Estado de jogo" visível
    - Verify: iniciar uma esquiva e apertar Esc no meio dela; avançar a gravação quadro a quadro; despausar e repetir a leitura
    - Pass condition: no quadro seguinte ao aperto do Esc a pose e a posição do personagem não mudam mais (zero quadros de movimento depois do Esc); no primeiro quadro após despausar o deslocamento não é maior que o de um quadro normal da esquiva; a esquiva termina com a mesma distância total de uma sem pausa (± 1 quadro). Gravação e 3 capturas (antes, durante, depois) retidas em `production/qa/evidence/bootstrap-027-pausa-na-esquiva/`, com sign-off do lead

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**:
- Visual/Feel: gravação a 60 fps ou captura do Profiler e capturas retidas em `production/qa/evidence/bootstrap-027-pausa-na-esquiva/`, mais sign-off do lead

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-023-mapas-de-acao-por-estado.md`, `production/epics/bootstrap/story-007-orquestrador-do-late-update.md`, épico `locomocao` e épico `animacao` (stories a criar: esquiva jogável)
- Unlocks: nenhuma story deste épico diretamente
