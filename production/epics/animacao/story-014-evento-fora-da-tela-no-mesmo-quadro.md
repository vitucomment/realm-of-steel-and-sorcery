# Story 014: Inimigo fora da câmera dispara o evento de contato no mesmo quadro_ref que visível

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regra 13; Edge Cases "Tempo e eventos"; critério 14)
**Requirement**: `TR-animacao-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: `Tick` roda para todos os atores ativos na etapa 3, visíveis ou não; `Pose()` pode ser pulado fora da tela (`CullingGroup` ou `Renderer.isVisible`) e, ao voltar, a primeira pose usa o tempo atual sem recalcular o passado. O `Animator` fica em `AlwaysAnimate`; a visibilidade é decidida pelo nosso `CullingGroup`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Verification Required (4) do ADR-002: pular `Evaluate` de atores fora da tela não quebra a pose ao voltar. `CullingGroup` não mudou na página de upgrade do 6.7, mas a referência é do 6.3; confirmar no 6000.7.1f1.

**Control Manifest Rules (this layer)**:
- Required: `Tick` roda para todos os atores ativos na etapa 3; `Pose()` pode ser pulado fora da tela
- Required: `Animator` com `cullingMode = AlwaysAnimate`
- Forbidden: a animação de gameplay depender do culling de renderização

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 14:*

- [ ] **GIVEN** um inimigo fora da câmera no meio de um golpe, **WHEN** o golpe chega ao evento de contato, **THEN** o evento dispara no mesmo quadro_ref que dispararia visível.

---

## Implementation Notes

*Do ADR-002 (Implementation Guidelines) e do ADR-003 §4:*

- `ActorVisibility`: um `CullingGroup` com esferas por ator, mantido pelo serviço; o orquestrador do `LateUpdate` (etapa 2, "pose") chama `Pose()` só dos visíveis. O núcleo não consulta visibilidade.
- Teste PlayMode: dois atores com a mesma ação; um sai do frustum no meio do golpe (câmera girada). Comparar o quadro_ref do evento de contato e confirmar que o `Evaluate` do oculto não rodou (contador de poses). Ao voltar à tela, a primeira pose usa o `t_acao` atual.
- O custo do oculto entra na F6 como `c_oculto` (medido na story 017).

---

## Out of Scope

- Story 017: medição do orçamento

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Pose/ActorVisibility.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Pose/ActionPlayer.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/OffscreenEventTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: evento fora da tela no mesmo quadro
  - Given: dois atores com o mesmo golpe, ambos visíveis
  - When: a câmera gira e um deles sai do frustum antes do evento de contato
  - Then: o evento de contato dos dois sai no mesmo quadro_ref; o contador de `Pose()` do oculto não avança enquanto ele está fora; ao voltar, a primeira pose usa o t_acao atual
  - Edge cases: o root motion acumulado do oculto é igual ao do visível

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/OffscreenEventTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-004-pausa-do-bootstrap-retoma-no-mesmo-quadro.md`, `production/epics/animacao/story-009-ordem-no-meio-da-mistura-sem-salto.md`
- Unlocks: `production/epics/animacao/story-017-orcamento-de-animacao-com-6-atores.md`
