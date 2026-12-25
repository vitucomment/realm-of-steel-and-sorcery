# Story 019: Pausa congela todos; hit-stop escala Δroot, velocidade livre e empurrão pela velocidade local

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (§4, com ADR-003 para a pausa)
**ADR Decision Summary**: Com `dt_local = 0` (hit-stop pela velocidade local do `IActionClock`, obtido por `IActionClockProvider.Get(actor)`), o empurrão e o root motion ficam parados sem código especial; com pausa, o laço do ADR-003 não executa passos e nenhum `Move` acontece.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode com o `SimulationLoop` e o `ActionPlayer` reais (a velocidade local do ator vem de `IActionClockProvider.Get(actor)`, referência nunca guardada além da iteração); hit-stop por pedido de velocidade local 0 (animacao story 003).

**Control Manifest Rules (this layer)**:
- Required: empurrão pela integral analítica com o tempo local do ator
- Forbidden: `Time` ou passo real na simulação

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 12 (regra 15):*

- [ ] **GIVEN** pausa ativa, **THEN** posição e yaw de todos os atores ficam idênticos por N passos e, ao despausar, a trajetória é igual à de uma execução sem pausa. **GIVEN** hit-stop com velocidade local s ∈ {0; 0,1}, num ator Em ação e num ator Livre, **THEN** Δroot, a velocidade livre e o avanço do empurrão escalam por s (com s = 0, param) e retomam depois; o recuo total do empurrão continua v0 × tau ± 1 mm

---

## Implementation Notes

*Do GDD, Core Rules 15 e Edge Cases; ADR-010 §4:*

- Pausa: posições e yaws de todos os atores idênticos antes e depois de N quadros pausados; ao despausar, a trajetória continua igual à de uma execução sem pausa (comparada passo a passo).
- Hit-stop: durante 0,1 s de velocidade local 0, posição constante (salvo gravidade, que usa tempo de jogo: conferir que no chão ela não move nada); depois, o recuo total do empurrão ainda é `v_emp0 × tau`.
- Velocidade livre em hit-stop: ator Livre leva hit-stop quando a super armor absorve a reação (GDD 18, regras 1, 7 e 9). Decisão do Igris (2026-12-25): a velocidade livre também escala pela velocidade local. `vel_hitstop` padrão é 0,1 (desacelera, não para); s = 0 para.

---

## Out of Scope

- Estados de pausa e Derrota: épico bootstrap

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/PauseAndHitStopTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pausa congela todos; hit-stop escala Δroot, velocidade livre e empurrão pela velocidade local
  - Given: 3 atores em movimento (um Livre, um Em ação, um com empurrão ativo) e uma execução de referência sem pausa
  - When: pausa por 30 quadros e despausa
  - Then: posição e yaw de todos idênticos durante a pausa; depois, a trajetória passo a passo é igual à da referência (deslocada pelos passos pausados)
  - Given: ator Em ação com root motion e empurrão de 4 m/s (tau 0,15), e ator Livre a 3,8 m/s com o mesmo empurrão
  - When: hit-stop de 6 passos com velocidade local s = 0 e, em outra execução, s = 0,1
  - Then: com s = 0, Δroot, deslocamento pela velocidade livre e avanço do empurrão são 0 em cada passo do hit-stop (no chão a gravidade não move nada); com s = 0,1 são 10% (± 1e-4 m) dos valores do passo sem hit-stop
  - Then: ao acabar o hit-stop o movimento retoma do mesmo estado (a velocidade livre não é perdida nem acumulada) e o recuo total do empurrão é v0 × tau = 0,6 m ± 0,001
  - Edge cases: hit-stop durante a pausa não avança; dois hit-stops sobrepostos usam o menor s; o giro em ação também escala (story 012)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/PauseAndHitStopTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 011, story 014; `production/epics/bootstrap/story-002-pausa-por-pedidos-e-foco.md`, `production/epics/animacao/story-003-velocidade-da-acao-e-velocidade-local.md`, `production/epics/animacao/story-004-pausa-do-bootstrap-retoma-no-mesmo-quadro.md`
- Unlocks: nenhuma story deste épico
