# Story 008: `tempo 0.5` deixa a escala de tempo do jogo em 0,5 e, com uma pausa ativa, em 0

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 3, comando `tempo`; Edge Case "tempo 0.1 e uma pausa"; Acceptance Criterion 4)
**Requirement**: `TR-debug-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§3 e §4)
**ADR Decision Summary**: O `GameClock` é o dono único da escala de tempo, combinada por F1 do GDD 59 (`pausas > 0 → 0`; senão lentidão × `mult_debug`, limitada a `escala_max`); `Time.timeScale` fica sempre em 1.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Teste EditMode com o `GameClock` real do Bootstrap (C# puro) e relógio injetado; nada de `Time`.

**Control Manifest Rules (this layer)**:
- Required: a escala é do `GameClock`; o Debug só pede
- Forbidden: alterar `Time.timeScale` ou `Time.fixedDeltaTime` [engine_timescale_write]
- Guardrail: `max_passos_por_quadro` = 16 em desenvolvimento, para o multiplicador 4× a 30 fps

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (critério 4), escopo desta story:*

- [ ] Sem outros pedidos, `tempo 0.5` faz `IGameClock.GameScale` ler 0,5; com uma pausa ativa, lê 0; `tempo 0.1` e `tempo 4` são aceitos; `tempo 0.05` e `tempo 4.5` são recusados no console com a faixa 0,1–4 de `mult_debug` (dados do Bootstrap, dono GDD 59), e a escala não muda

---

## Implementation Notes

*Do GDD 59 F1 e Tuning Knobs, ADR-003 §4:*

- O comando `tempo` é registrado pelo núcleo e chama o canal de multiplicador de debug do Bootstrap (GDD 59, Interactions: "pedido de lentidão (multiplicador)"). o canal do `mult_debug` é `ISimulationDebugControl.SetDebugTimeScale(float)` (ADR-003 §4, emenda 2026-12-25), que limita a 0,1–4 e entra como fator da F1 no `GameClock`; `DebugTimeScale` lê o valor.
- **Faixa de `tempo` = `mult_debug` 0.1–4** (GDD 59, decisão do Igris 2026-12-25; o GDD 56 foi alinhado). O teste lê a faixa dos dados do Bootstrap, não uma constante do núcleo.
- `tempo` sem argumento mostra o multiplicador atual; `tempo 1` volta ao normal.
- Comando marcado "depende de Jogando"? Não: o multiplicador é aceito em qualquer estado e só tem efeito em Jogando (F1 já zera fora dele).

---

## Out of Scope

- Story 006/007: pausa de debug e passo único
- Épico `bootstrap`: F1 e a combinação de pedidos

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Commands/TimeScaleCommand.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/TimeScaleCommandTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `tempo` define o multiplicador de debug, a pausa vence, a faixa é 0,1–4
  - Given: Bootstrap real (ou um `ISimulationDebugControl` do `GameClock`) com faixa 0,1–4 lida dos dados, estado Jogando, sem pedidos de pausa nem de lentidão
  - When: `tempo 0.5`
  - Then: `IGameClock.GameScale == 0,5`
  - When: um pedido de pausa fica ativo
  - Then: `GameScale == 0`; ao descartar a pausa, volta a 0,5
  - When: `tempo 0.1`; depois `tempo 4`
  - Then: os dois são aceitos; `GameScale` lê 0,1 e depois `min(4, escala_max)` (F1 do GDD 59)
  - When: `tempo 0.05`; depois `tempo 4.5`
  - Then: cada um é recusado no console com a faixa 0,1–4 na resposta, e `GameScale` não muda
  - Edge cases: `tempo` sem argumento mostra o multiplicador atual; `tempo 1` volta ao normal; `tempo abc` é recusado sem mudar a escala; `tempo 0.5` em Derrota é aceito e só tem efeito ao voltar a Jogando; os limites vêm dos dados, então mudar a faixa nos dados de teste muda o resultado (o núcleo não tem constante própria)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/TimeScaleCommandTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-002-registro-e-execucao-de-comandos.md`; épico `bootstrap` (`production/epics/bootstrap/EPIC.md`, `GameClock` com F1 e `ISimulationDebugControl`: bootstrap/story-004 e 006)
- Unlocks: None
