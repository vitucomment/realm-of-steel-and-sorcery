# Story 016: Cargas de 0, 0,3 e 0,5 s transitam em 0,85, 1,15 e 1,35 s sem tela; carga de 0,6 s com tela visível em 0,5 ou 0,55 s a mostra por 1,0 s e transita em 2,35 ou 2,40 s

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: O `SceneTransitioner` aplica a F2 (fade, limiar da tela, tela mínima) e usa `UiTime`, o tempo real de interface, nunca o tempo de jogo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: A lógica de tempo do `SceneTransitioner` é C# pura sobre um relógio `UiTime` injetado; o teste simula a carga e o instante do primeiro quadro visível da tela, sem cena.

**Control Manifest Rules (this layer)**:
- Required: menus, fades e telas de carga usam `UiTime`
- Forbidden: `Time.deltaTime`, `Time.time` ou `WaitForSeconds` para a lógica
- Required: knobs de tempo no `BootstrapConfig`, nunca no código

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 18 (F2):*

- [x] **GIVEN** cargas de 0, 0.3 e 0.5 s, **THEN** sem tela e transições de 0.85, 1.15 e 1.35 s. **GIVEN** carga de 0.6 s com primeiro quadro visível em 0.5 ou 0.55 s, **THEN** a tela aparece por 1.0 s e a transição dura 2.35 ou 2.40 s, respectivamente (± 1 quadro)

---

## Implementation Notes

*Do GDD F2 e Tuning Knobs:*

- `t_transicao = t_fade_saida + t_espera + t_fade_entrada`, com `t_espera = (t_carga ≤ limiar_tela) ? t_carga : max(t_carga, t_exibicao + t_min_tela)`.
- `limiar_tela` é inclusivo (0,5 s exatos não mostra tela). `t_exibicao` é medido na mesma origem de `t_carga` (início da carga) até o primeiro quadro visível da tela, informado pela tela de carregamento (story 028) por um callback; no teste, injetado.
- Padrões: `t_fade_saida` 0,35 s, `t_fade_entrada` 0,5 s, `limiar_tela` 0,5 s, `t_min_tela` 1,0 s, no `BootstrapConfig`.
- Registrar `t_espera` no log a cada transição (o critério 20 do GDD, adiado, lê esse valor).
- "± 1 quadro": o teste avança `UiTime` em passos de 1/60 s.

---

## Out of Scope

- Story 028: a tela de carregamento e o véu do fade visíveis
- Story 019: timeout de carga

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/SceneTransitioner.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/TransitionTiming.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/TransitionTimingTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F2, duração da transição (`t_fade_saida` 0.35, `t_fade_entrada` 0.5, `limiar_tela` 0.5, `t_min_tela` 1.0, de config de teste; relógio falso a 60 fps)
  - Given: `[TestCase]` cargas 0, 0.3 e 0.5 s
  - Then: a tela não aparece; transição == 0.85, 1.15 e 1.35 s (± 1 quadro)
  - Given: carga 0.6 s com primeiro quadro visível em 0.5 s e, noutro caso, em 0.55 s
  - Then: a tela fica visível 1.0 s (± 1 quadro); transição == 2.35 e 2.40 s (± 1 quadro)
  - Edge cases: carga 0.51 s com tela visível em 0.5 s → transição 2.35 s; carga 2.0 s com tela visível em 0.5 → espera 2.0 (a carga domina, não a tela); carga exatamente no limiar (0.5) não mostra tela (limite inclusivo)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/TransitionTimingTests.cs`: must exist and pass

**Status**: [x] EditMode 373/373 — production/qa/evidence/sprint-005-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-014-primeira-cena-por-dados.md`
- Unlocks: `production/epics/bootstrap/story-028-tela-de-carregamento-e-fade.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-005-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 373/373.

## Calls beyond the design

- F2 em TransitionTiming (puro) e aplicada no SceneTransitioner. limiar_tela e t_min_tela entram no BootstrapConfig (ScreenThresholdSeconds 0,2–1, MinScreenSeconds 0,5–2).
- Com a carga ainda em curso ao chegar ao limiar, a tela é pedida já no limiar (ScreenRequested), para poder estar visível nele; carga que termina no limiar exato não mostra tela. A tela avisa o primeiro quadro visível por ReportScreenVisible; sem aviso, vale o instante do pedido (a bootstrap-028 liga o aviso).
- Prazos e limiar toleram 1 µs, porque UiTime é soma de quadros (30 × 1/60 não dá 0,5 exato e acendia a tela no limiar inclusivo). t_espera fica em LastWaitSeconds e vai ao log a cada transição. A duração medida vai até o pedido de LoadComplete; a fila o resolve no quadro seguinte.
