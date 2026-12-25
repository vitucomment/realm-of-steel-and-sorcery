# Story 015: Ação de morte termina congelada no último quadro e ordem posterior é ignorada com log

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regra 14; States and Transitions "Morto"; Edge Cases "Dados ausentes e morte"; critério 15)
**Requirement**: `TR-animacao-???` — nenhum TR do registro cobre a morte congelada
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual (emenda do ADR-009)
**ADR Decision Summary**: O 4 marca o ator como Morto só depois de tocar uma ação de categoria `morte`; daí em diante devolve `IgnoredDead` para qualquer ordem. Ações de morte congelam no último quadro: o núcleo para em `duracao` e o grafo continua posando esse tempo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, EditMode; log por `IDiagnosticSink` (Abstractions) injetado.

**Control Manifest Rules (this layer)**:
- Required: ações de morte congelam no último quadro
- Required: o núcleo é C# puro, testável em EditMode com relógio injetado

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 15:*

- [ ] **GIVEN** a ação de morte, **WHEN** termina, **THEN** a pose fica no último quadro e uma ordem de tocar posterior é ignorada com log.

---

## Implementation Notes

*Do ADR-002 (Morte e fim de ação) e do GDD (regra 14):*

- `PlayAction` com ação de categoria `morte` (campo de `ActionAnimationData`, story 007) entra normalmente (o 5 manda com `isCancel: true`, mistura de reação 0,03 s); os eventos restantes da ação interrompida não disparam (já garantido pela story 005).
- No fim da ação de morte: estado `Dead`, `t_acao` travado em `duracao`, sem volta ao Neutro. O tempo que o núcleo entrega à pose é `duracao` (a pose do grafo vem desse tempo; o teste confere o tempo entregue, a pose real fica coberta pela story 009).
- Ordem em ator `Dead` → `PlayResult.IgnoredDead` + log com `ActorId` e `ActionId`; nada muda. Só a remoção (ou o ragdoll 19, VS) tira o ator de `Dead`.
- `ActionFinished` da ação de morte: entregue uma vez ao `IActionFinishedSink` no fim natural (regra do ADR-002), sem retorno ao Neutro.

---

## Out of Scope

- Ragdoll (19, Vertical Slice)
- Gravação do estado Morto no Frame data: épico frame-data

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/ActionPlayerCore.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/DeathActionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: morte congela e ignora ordens
  - Given: ação de categoria `morte` tocada com `PlayAction(morte, isCancel: true)`
  - When: ela termina e depois chega `PlayAction(outra)`
  - Then: quadro_ref fica no último quadro em todos os passos seguintes; `PlayAction` devolve `IgnoredDead`, nada toca e há log (`LogAssert.Expect`)
  - Edge cases: ordem chegando durante a ação de morte, antes do fim, também devolve `IgnoredDead` (emenda do ADR-009 ao ADR-002); nenhum evento de quadro depois do fim

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/DeathActionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-005-acao-interrompida-nao-dispara-eventos-futuros.md`, `production/epics/animacao/story-007-mistura-efetiva-e-aviso-de-validacao.md`
- Unlocks: nenhuma story deste épico
