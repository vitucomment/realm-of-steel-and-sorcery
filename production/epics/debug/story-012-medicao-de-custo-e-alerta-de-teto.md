# Story 012: O núcleo mede o custo por quadro de cada painel e sobreposição aberta e alerta quando a soma passa de `teto_debug`

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 10, Formula F2, Tuning Knob `teto_debug`)
**Requirement**: `TR-debug-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5, núcleo com "medição de custo")
**ADR Decision Summary**: O núcleo `Realm.Foundation.DevTools` reúne console, registro de painéis e comandos, sobreposições e medição de custo; ligado, o debug custa até `teto_debug` por quadro, fora do orçamento do jogo.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: O relógio de medição é injetado (`Stopwatch` no jogo, relógio falso no teste) para o teste ser determinístico.

**Control Manifest Rules (this layer)**:
- Required: números de design em dados
- Forbidden: estado estático; `Time` para lógica
- Guardrail: `custo_debug ≤ teto_debug` (2,0 ms) ligado; não entra no orçamento de 16,7 ms

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 10, F2 e Tuning Knobs), escopo desta story:*

- [ ] Com painéis ou sobreposições abertos, o núcleo soma por quadro o tempo de cada `IDevPanel.Draw` e de cada desenho de sobreposição em `custo_debug`; quando a soma passa de `teto_debug` (padrão 2,0 ms, faixa 1–4, de dados) o alerta aparece com o maior contribuinte, e abaixo do teto não há alerta

---

## Implementation Notes

*Do GDD 56 F2 e regra 10:*

- A medição embrulha cada chamada de painel e de sobreposição; com tudo fechado não há embrulho nem leitura do relógio (story 016 mede isso).
- Alerta: linha no histórico do console (uma vez por entrada acima do teto, não a cada quadro) e indicador no host de painéis (story 019).
- `teto_debug` vem do `DevToolsConfig` (story 005); valor fora de 1–4 é recusado na validação do asset.
- O teste do critério 9 do GDD "tudo ligado com 20 atores ≤ 2,0 ms" só faz sentido com as extensões dos módulos instaladas: fica para uma medição de integração depois delas (ver relatório). Aqui a prova é a soma e o alerta com custos falsos.

---

## Out of Scope

- Story 016: custo com tudo desligado
- Story 019: onde o alerta é exibido no host de painéis
- Medição real com 20 atores e todas as extensões (depois dos épicos com extensão)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Cost/DevCostMeter.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Cost/IDevStopwatch.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DevCostMeterTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: soma do custo e alerta acima de `teto_debug`
  - Given: relógio de medição injetado (falso, determinístico), painéis falsos A (0,8 ms) e B (0,5 ms) e uma sobreposição C (0,4 ms), `teto_debug = 2,0`
  - When: um quadro com os três abertos
  - Then: `custo_debug == 1,7 ms` e nenhum alerta
  - When: A passa a custar 1,2 ms (soma 2,1)
  - Then: 1 alerta no histórico citando A como maior contribuinte, e o indicador do host ligado
  - When: mais 10 quadros acima do teto
  - Then: ainda 1 alerta só (uma vez por entrada acima do teto); ao cair abaixo e subir de novo, um segundo alerta
  - Edge cases: soma exatamente 2,0 = sem alerta (o alerta é "passa de"); `teto_debug` 0,9 ou 4,1 no asset é recusado pela validação e o valor anterior fica; com tudo fechado o relógio não é lido (zero chamadas no falso); o "tudo ligado com 20 atores ≤ 2,0 ms" do critério 9 fica adiado

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DevCostMeterTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-004-estados-e-atalhos-do-debug.md`
- Unlocks: `production/epics/debug/story-016-custo-desligado.md`, `production/epics/debug/story-019-host-de-paineis.md`
