# Story 006: Na metade de uma mistura de 0,08 s o quadro_ref já é pelo menos 2

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regra 6; States and Transitions; critério 6)
**Requirement**: `TR-animacao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: Durante uma mistura a lógica usa a ação nova, cujo tempo já corre desde o quadro 0 da ordem; a mistura é só visual (três slots em rodízio no grafo).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro no núcleo: estado de reprodução e progresso da mistura, sem grafo.

**Control Manifest Rules (this layer)**:
- Required: mistura em três slots em rodízio (entrando, saindo, congelado) — aqui só o estado lógico que o grafo lerá
- Required: o tempo de combate vem só de `IActionClock`

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 6:*

- [ ] **GIVEN** uma ordem de tocar com mistura de 0.08 s e vel_acao 1, **WHEN** a mistura está na metade, **THEN** o quadro_ref já é ≥ 2 (o tempo começa no quadro 0 da ordem, não no fim da mistura).

---

## Implementation Notes

*Do GDD (States and Transitions) e do ADR-002:*

- Estados de reprodução no núcleo: `Neutral`, `Blending`, `Executing`, `Dead`, `Inactive`; `Frozen` é modificador (velocidade efetiva 0), não estado.
- `Blending` entra com mistura > 0; `Executing` com mistura 0 ou no fim da mistura. O progresso da mistura avança com o **tempo da ação** (congela junto no hit-stop e na pausa, edge case do GDD).
- O núcleo expõe o progresso e a duração da mistura para a pose (story 009); a duração vem da F3 (story 007), aqui é dada pelo teste.
- Eventos disparam normalmente durante a mistura (já garantido pela story 002).
- `IActionClock` reflete o tempo da ação nova desde o quadro 0 da ordem, também durante a mistura, para todo consumidor que o obtém por `IActionClockProvider.Get(ActorId)` (story 004).

---

## Out of Scope

- Story 007: cálculo da mistura efetiva (F3) e validação
- Story 009: pose misturada sem salto

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/PlaybackState.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/ActionPlayerCore.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/BlendTimingTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: o tempo da ação corre durante a mistura
  - Given: ação com mistura_entrada 0.08 s, vel_acao 1, vel_local 1
  - When: `Tick` de 1/60 s até 0.04 s depois da ordem (metade da mistura)
  - Then: quadro_ref ≥ 2 (esperado 2 = floor(2.4)) e o peso da mistura está perto de 0.5
  - Edge cases: com vel_acao 1.25, quadro_ref 3 na metade; o evento do quadro 0 dispara no primeiro passo, ainda dentro da mistura

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/BlendTimingTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-005-acao-interrompida-nao-dispara-eventos-futuros.md`
- Unlocks: `production/epics/animacao/story-007-mistura-efetiva-e-aviso-de-validacao.md`, `production/epics/animacao/story-008-fim-da-acao-volta-ao-neutro.md`
