# Story 008: Ação sem loop que termina sem nova ordem volta ao Neutro e toca a locomoção

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regras 8 e 10; States and Transitions; critério 9)
**Requirement**: `TR-animacao-???` — nenhum TR do registro cobre o retorno ao Neutro e a locomoção contínua
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: No fim natural, `ActionFinished` sai no lote do passo e o slot de entrada passa ao `LocomotionMixer`, cujos pesos são calculados em C# a partir da intenção de movimento (`SetLocomotionIntent(Float2)`); na pose neutra, a lógica usa a trilha do clipe de locomoção de maior peso.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro: estado e pesos de locomoção no núcleo; o `AnimationMixerPlayable` que os aplica é da story 009.

**Control Manifest Rules (this layer)**:
- Forbidden: Animator Controller, parâmetros, transições ou Animator só para locomoção
- Required: o núcleo é C# puro, testável em EditMode com relógio injetado

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 9:*

- [ ] **GIVEN** uma ação sem loop que termina, **WHEN** nenhuma ordem nova chega, **THEN** o ator volta ao Neutro e toca a locomoção.

---

## Implementation Notes

*Do GDD (regras 8 e 10) e do ADR-002:*

- Fim da ação sem loop: `Executing` → `Neutral`, `ActionFinished(ActorId, ActionId)` uma vez, no lote do fim da etapa 3.
- Neutro: `LocomotionBlend` escolhe pesos entre parado, andar, correr, partida e parada (MVP, regra 10) pela intenção local (`Float2` de `Realm.Shared`). Os clipes de locomoção vêm de um conjunto de locomoção por ator (dados), não de código.
- A entrada no Neutro usa a `mistura_entrada` de locomoção (padrão 0.2 s, Tuning Knobs).
- Nascimento do ator começa em Neutro (tabela de estados).
- Viradas no lugar e passos laterais de guarda ficam fora (dependem do GDD 3).

---

## Out of Scope

- Story 009: aplicação dos pesos no grafo
- Story 015: ação de morte (não volta ao Neutro)
- Publicação da intenção de movimento: épico locomocao

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/LocomotionBlend.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/ActionPlayerCore.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/NeutralReturnTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: fim da ação volta ao Neutro e toca a locomoção
  - Given: ação sem loop perto do fim e nenhuma ordem pendente
  - When: o passo em que ela termina
  - Then: `ActionFinished(ActorId, ActionId)` uma vez, no lote do fim da etapa 3; o estado vira `Neutral`; o slot de entrada passa ao `LocomotionBlend` com mistura de 0.2 s; com intenção (0, 0), o peso do parado é 1 ao fim da mistura
  - Edge cases: ação em loop nunca volta sozinha ao Neutro; ordem dada por assinante de `ActionFinished` vale no passo seguinte (sem reentrada, ADR-002); ator recém-nascido começa em `Neutral`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/NeutralReturnTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-006-tempo-corre-durante-a-mistura.md`
- Unlocks: `production/epics/animacao/story-009-ordem-no-meio-da-mistura-sem-salto.md`
