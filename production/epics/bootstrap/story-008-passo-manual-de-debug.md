# Story 008: Em Jogando com pausa só de debug, F5 injeta um passo de 1/60 s sem liberar gameplay; com perda de foco junto, F5 não avança nem deixa pedido

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: Sob pausa exclusiva de debug, cada F5 aceito executa exatamente um `Tick(1/60)` sem tocar o acumulador e sem ativar o mapa de gameplay; depois dele, `alpha = 1`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. A tecla F5 é do mapa `debug` e do épico debug; aqui só o canal `RequestSingleStep()` do Bootstrap, em `ISimulationDebugControl`.

**Control Manifest Rules (this layer)**:
- Required: o acumulador é `double`; o passo manual não o toca
- Forbidden: código de desenvolvimento em `#if` dentro de módulo de runtime (o canal fica no runtime, sem chamador no build final)

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 24:*

- [x] Em Jogando, pausar apenas por debug. F5 injeta um passo de 1/60 s sem liberar gameplay. Com perda de foco simultânea, F5 não avança nem deixa pedido para a volta do foco

---

## Implementation Notes

*Do ADR-003 §4 ("Passo manual de debug") e GDD regra 9:*

- O canal é `ISimulationDebugControl.RequestSingleStep()` (`bool`; contrato em `Realm.Foundation.Bootstrap`, ADR-003 §4, emenda 2026-12-25; registrado pelo instalador do Bootstrap, resolvido só por `*.DevTools`). É aceito só se `Current == Jogando` e o único pedido de pausa ativo tem `PauseReason.Debug`; devolve `false` nos demais casos. Qualquer outro motivo ou estado descarta o pedido **no próprio quadro**, sem acumular passos para depois.
- Aceito: o laço executa um `Tick(1/60)` no próximo `Update`, depois da fila de transições, fora do acumulador; `GameScale` continua 0; o mapa de gameplay continua desligado; `alpha = 1` depois do passo.
- O canal fica na API pública do Bootstrap (o debug só escreve por canais declarados, ADR-007 §5) e existe no build final sem chamador (risco aceito no EPIC do debug); só os assemblies `*.DevTools` o resolvem (conferido em revisão de código).

---

## Out of Scope

- Épico `debug`: a tecla F5, o F4 que pede a pausa debug e o painel
- Story 032: o comando de passo na extensão DevTools deste módulo

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/SimulationLoop.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/ManualStepTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: passo manual de 1/60 s (o "F5" do critério é exercitado por `RequestSingleStep()`; a tecla é do épico `debug`)
  - Given: Jogando com um único pedido de pausa de motivo Debug
  - When: `RequestSingleStep()` e o quadro seguinte rodam
  - Then: exatamente 1 `Tick(1/60)`; acumulador inalterado; escala continua 0; mapa de gameplay continua desligado; `alpha == 1`
  - Given: pausa Debug e pausa Foco ativas ao mesmo tempo
  - When: `RequestSingleStep()`, e depois o foco volta
  - Then: nenhum tick no quadro seguinte nem depois da volta do foco (o pedido foi descartado no próprio quadro, com registro)
  - Edge cases: pedido fora de Jogando (Carregando, Derrota) descartado; pedido sem pausa nenhuma descartado; três pedidos no mesmo quadro dão 1 tick, não 3; pausa Menu + Debug também recusa

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/ManualStepTests.cs`: must exist and pass

**Status**: [x] EditMode 305/305 — production/qa/evidence/sprint-004-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-006-simulation-loop-passo-fixo.md`, `production/epics/bootstrap/story-002-pausa-por-pedidos-e-foco.md`
- Unlocks: `production/epics/bootstrap/story-032-extensao-devtools-do-bootstrap.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-004-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 305/305.

## Calls beyond the design

- O pedido recusado gera o diagnóstico novo SingleStepRejected (18). As condições são conferidas no pedido e de novo no Advance, depois da fila do quadro, o que cobre a perda de foco que chega após o aceite.
- Alpha fica em 1 depois do passo manual até o próximo passo normal, e não só no quadro do passo, para a pose visual não voltar à fração antiga do acumulador.
- O mapa de gameplay não existe ainda (bootstrap-023). O passo manual não toca em input; o teste confere GameScale = 0.
