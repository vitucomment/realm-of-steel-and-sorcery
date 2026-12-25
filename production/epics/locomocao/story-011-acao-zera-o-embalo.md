# Story 011: Ator a 5.8 m/s que começa uma ação de 0.5 m de root motion se desloca 0.5 m (sem embalo)

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: O `ActionPlayer.Tick` entrega o `RootMotionDelta` local à raiz (XZ e `YawDeg`, já com `escala_root`); a Locomoção gira, rotaciona o delta pela frente nova e chama `Move` com colisão.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Teste PlayMode com `CharacterController` real, `IActionArbiter` em dublê (estado `EmAcao`) e trilha de root motion sintética de 0.5 m (ou a ação STEP da animacao story 010).

**Control Manifest Rules (this layer)**:
- Required: ordem giro → rotação do delta → `Move`
- Forbidden: `ActionPlayer.Tick` escrever rotação ou posição da raiz

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 7 (regra 8):*

- [ ] **GIVEN** ator a 5.8 m/s, **WHEN** uma ação com root motion de 0.5 m começa, **THEN** o deslocamento total da ação é 0.5 m ± 0.01 (sem embalo).

---

## Implementation Notes

*Do GDD, Core Rules 8, States and Transitions; ADR-002 (Ordem dentro do passo):*

- No passo em que `IActionArbiter.GetState` passa a `EmAcao`, a velocidade livre do slot vai a zero antes de compor o deslocamento; a intenção é ignorada (salvo mobilidade, story 013).
- O mesmo código cobre "ao sair de Em ação, a velocidade livre começa em zero" (States and Transitions): não há caminho que restaure a velocidade anterior; o teste confere v = 0 no primeiro passo Livre depois do `ActionFinished` (segundo cenário do mesmo teste).
- `ActionFinished` chega em lote ordenado por `ActorId` pelo `IActionFinishedSink.OnActionsFinished` no fim da etapa 3 (decisão #7 do TD; o evento sai do `IActionClock`); a Locomoção só precisa ver o `IActionArbiter.GetState` voltar a Livre no passo seguinte, e o teste detecta o fim pelo `ActionFinished` do lote.
- Delta do passo: `RootMotionDelta.PlanarXZ` rotacionado pela frente já girada (story 012) e somado à gravidade e ao empurrão (story 014) antes do `Move`.

---

## Out of Scope

- Story 012: giro em ação; story 013: mobilidade
- Root motion do clipe e trilha: animacao story 010

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSystem.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/ActionMomentumTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ação a partir de 5,8 m/s desloca só o root motion
  - Given: ator em Livre a 5,8 m/s estáveis e uma ação de teste cujo root motion soma 0,5 m em linha reta, intenção mantida cheia durante a ação
  - When: a ação começa (`IActionArbiter.GetState` passa a `EmAcao`) e roda até o fim natural (`ActionFinished` entregue por `IActionFinishedSink`)
  - Then: o deslocamento da raiz entre o passo de início e o do `ActionFinished` é 0,5 m ± 0,01; no passo de início a velocidade livre é 0 antes de compor o deslocamento
  - Then: no primeiro passo Livre depois do `ActionFinished` a velocidade livre é 0 e sobe pela F2
  - Edge cases: ação sem root motion a partir de 5,8 m/s → deslocamento 0 ± 0,001; ação iniciada no meio de uma desaceleração não herda nada

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/ActionMomentumTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 003, story 006; `production/epics/animacao/story-010-root-motion-do-clipe-step.md`, `production/epics/frame-data/story-004-fim-de-acao-volta-a-livre.md`
- Unlocks: story 012, story 013, story 015
