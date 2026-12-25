# Story 005: Ação interrompida no quadro 30 nunca dispara o evento do quadro 40

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regras 6 e 7; Edge Cases "Ordens e misturas"; critério 5)
**Requirement**: `TR-animacao-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: `PlayAction(id, isCancel)` toca toda ordem válida e reinicia o cursor de eventos no quadro 0 da ação nova; `ActionFinished` é emitido só no fim natural da ação corrente, nunca para uma ação cancelada por outra.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro no núcleo.

**Control Manifest Rules (this layer)**:
- Required: eventos saem em ordem crescente de quadro e, no mesmo quadro, na ordem da lista
- Required: o núcleo é C# puro, testável em EditMode com relógio injetado

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 5:*

- [ ] **GIVEN** uma ação interrompida no quadro 30 que tinha um evento no quadro 40, **WHEN** a nova ação começa, **THEN** o evento 40 nunca dispara.

---

## Implementation Notes

*Do ADR-002 e dos Edge Cases do GDD:*

- `PlayAction` troca a ação corrente: novo `t_acao = 0`, `quadro_anterior = −1`, cursor de eventos da ação nova; o cursor da antiga é descartado. Nenhum `ActionFinished` para a antiga (o lote do `IActionFinishedSink` só leva fim natural).
- Mesma ação pedida de novo enquanto toca: recomeça no quadro 0 e os eventos já disparados disparam de novo (outra execução). Mesmo código; o qa-lead decide se vira caso de teste.
- Duas ordens no mesmo passo para o mesmo ator: vale a última, a primeira nunca dispara eventos, e há aviso no log de desenvolvimento (`IDiagnosticSink`). Mesmo código da troca.
- Ordem chega na etapa 2 (antes do `Tick` da etapa 3): os eventos da ação antiga até o quadro já alcançado saíram no passo anterior. Ver nota no relatório da criação de stories sobre o edge case "interrompida no mesmo passo em que cruzaria um evento".

---

## Out of Scope

- Story 006: o tempo da ação nova corre durante a mistura
- Story 009: pose da mistura

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/ActionPlayerCore.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/ActionInterruptTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ação interrompida não dispara eventos futuros
  - Given: ação A com evento no quadro 40, avançada até o quadro 30
  - When: `PlayAction(B)` e `Tick` até que o tempo de A tivesse passado de 40, inclusive durante a mistura em que A sai
  - Then: o evento 40 de A nunca dispara; os eventos de B disparam a partir do quadro 0 de B; nenhum `ActionFinished` de A no `IActionFinishedSink`
  - Edge cases: o mesmo com `isCancel: true`; slots saindo ou congelados nunca emitem eventos

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/ActionInterruptTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-002-eventos-de-quadro-nunca-pulam.md`
- Unlocks: `production/epics/animacao/story-006-tempo-corre-durante-a-mistura.md`, `production/epics/animacao/story-015-morte-congela-e-ignora-ordens.md`
