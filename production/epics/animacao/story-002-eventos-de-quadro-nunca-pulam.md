# Story 002: Eventos de quadro nunca pulam, com queda de quadros e em loop

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regra 7; F4; critério 2)
**Requirement**: `TR-animacao-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: `eventos_quadro` da ação é a única fonte de eventos; o núcleo mantém um cursor de eventos com intervalo absoluto (anterior, atual], em ordem crescente de quadro e, no mesmo quadro, na ordem da lista, entregues em lote ordenado por (`ActorId`, quadro, índice) ao fim da etapa 3.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro no núcleo. O lote usa `FrameEvent` e `EventId` de `Realm.Shared` e `IFrameEventSink.OnFrameEvents(ReadOnlySpan<FrameEvent>)` (contrato em `Realm.Foundation.Abstractions`; lote do TD, decisão 6); zero alocação por passo.

**Control Manifest Rules (this layer)**:
- Required: eventos saem em ordem crescente de quadro e, no mesmo quadro, na ordem da lista; loops usam o intervalo absoluto de F4
- Forbidden: `AnimationEvent`, `StateMachineBehaviour`, Timeline ou o componente `Animation` para lógica de jogo
- Guardrail: zero alocação por passo de combate

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 2:*

- [x] **GIVEN** eventos nos quadros 0, 12 e 14, **WHEN** a ação é avançada com passos que vão de 10 direto para 14, **THEN** disparam 0 (no início), depois 12 e 14 no mesmo passo, nessa ordem (F4). Em loop de 48 quadros, congelar em 46 e avançar até 50 após retomar. Exigir silêncio durante a pausa e eventos 47, 0 e 2 uma vez cada, nessa ordem.

---

## Implementation Notes

*Do ADR-002 e do GDD, F4:*

- `FrameEventCursor`: `dispara(e) ⇔ quadro_anterior < quadro(e) ≤ quadro_atual`; `quadro_anterior = −1` no início da ação, para o evento do quadro 0 disparar no primeiro passo.
- Loop de N quadros: eventos locais em [0, N); emitir cada ocorrência `k × N + e` dentro do intervalo absoluto (anterior, atual], k ≥ 0, em ordem, mesmo atravessando vários ciclos. No exemplo N = 48, de 46 a 50, os eventos locais 47, 0 e 2 ocorrem nos absolutos 47, 48 e 50. O `FrameEvent.ReferenceFrame` emitido é o quadro **local** (47, 0, 2), como o critério pede; diga isso no doc comment.
- "Congelar" no teste = velocidade efetiva 0 (delta zero); não depende da F1 completa da story 003, só de o núcleo aceitar delta 0.
- Buffer do lote pré-alocado (capacidade declarada); um evento no último quadro sai antes de `ActionFinished`, no mesmo passo (edge case do GDD): o lote de eventos é entregue aos `IFrameEventSink` antes do lote de `IActionFinishedSink`.
- Ordem entre sinks reais: a ordem fixada nos dados da composição, Frame data (5) primeiro e `FrameEventPresenter` (ADR-006) depois; esta story testa com sinks falsos, e a montagem da entrega é da story 004.
- A posição de emissão (pose do osso, `PoseF` local à raiz) vem da trilha de combate: fora desta story; aqui o campo fica com o valor padrão até a story 010.

---

## Out of Scope

- Story 005: eventos de ação interrompida
- Story 010: trilha de combate (osso de emissão)
- Entrega dos eventos ao Áudio (52), VFX (10) e Frame data (5): épicos deles

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/FrameEventCursor.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/FrameEventBatch.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/ActionPlayerCore.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/FrameEventCursorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: eventos de quadro nunca pulam, inclusive no loop
  - Given: ação sem loop com eventos nos quadros 0, 12 e 14
  - When: o primeiro `Tick` (quadro_anterior −1 → 0) e depois um passo que leva o quadro_ref de 10 direto a 14
  - Then: o evento 0 sai no primeiro passo; no passo 10 → 14 saem 12 e depois 14, no mesmo lote; nenhum se repete
  - Given: ação em loop de 48 quadros com eventos 47, 0 e 2, parada no quadro 46 com velocidade local 0 por vários passos
  - When: a velocidade volta e um passo leva o tempo absoluto de 46 a 50
  - Then: nenhum evento durante a pausa; depois, 47, 0 e 2 uma vez cada, nessa ordem, emitidos com o quadro local (ADR-002)
  - Edge cases: dois eventos no mesmo quadro saem na ordem da lista; evento no quadro_atual dispara e no quadro_anterior não (intervalo semiaberto de F4); um passo que atravessa dois ciclos emite cada ocorrência de cada ciclo, em ordem

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/FrameEventCursorTests.cs`: must exist and pass

**Status**: [x] Created and passing (11 casos)

---

## Dependencies

- Depends on: `production/epics/animacao/story-001-acao-termina-no-tempo-e-quadro-certos.md`
- Unlocks: `production/epics/animacao/story-005-acao-interrompida-nao-dispara-eventos-futuros.md`, `production/epics/animacao/story-013-mesma-acao-mesmos-quadros-para-jogador-e-inimigo.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: FrameEventCursorTests: evento 0 no primeiro passo e 12, 14 no mesmo lote no salto 10 → 14; loop de 48 congelado em 46 sem eventos e depois 47, 0, 2 uma vez cada com quadro local; passo que atravessa dois ciclos emite cada ocorrência em ordem; mesmo quadro na ordem da lista; intervalo semiaberto; evento no último quadro antes do ActionFinished — passing
**Test Evidence**: `production/qa/evidence/sprint-010-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 630/630, Check-Assemblies OK.

## Calls beyond the design

- O núcleo guarda o tempo absoluto (soma dos ciclos) para detectar eventos; `ActionTime` e `ReferenceFrame` do `IActionClock` continuam locais ao ciclo.
- `ActionFrameEvent { ReferenceFrame, Id }` é o evento dos dados; `ActionPlayback.Create` copia e ordena de forma estável e recusa quadro fora da ação (em loop, fora de [0, N)) e loop mais curto que um quadro de referência.
- `FrameEventBatch` com capacidade padrão 16 por ator e passo; o excedente é descartado e contado em `DroppedFrameEvents` (diagnóstico para o Debug).
- `FlushStep(eventos, fins)` entrega os eventos antes do fim de ação; o serviço da story 004 monta o lote de todos os atores.
- "Congelar" no teste é delta 0; `EffectiveSpeed` só passa a refletir a pausa com a F1 completa (story 003).
