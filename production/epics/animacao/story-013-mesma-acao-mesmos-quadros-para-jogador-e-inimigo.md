# Story 013: Inimigo e jogador com a mesma ação têm os mesmos quadros e eventos

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regra 1; critério 13)
**Requirement**: `TR-animacao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual (com ADR-009 para o `ActorId`)
**ADR Decision Summary**: Um ActionPlayer por ator, o mesmo componente para jogador, inimigos e chefes; o núcleo não sabe se o ator é o jogador.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, EditMode.

**Control Manifest Rules (this layer)**:
- Required: slot 0 é o ambiente e slot 1 o jogador; nenhum sistema depende de outro número de slot
- Required: o núcleo é C# puro, testável em EditMode com relógio injetado

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 13:*

- [ ] **GIVEN** um inimigo e o jogador com a mesma ação, **WHEN** tocados, **THEN** quadros e eventos coincidem (mesmo componente, nenhuma regra de jogador).

---

## Implementation Notes

*Do GDD (regra 1) e do ADR-002:*

- Teste com dois núcleos pelo `ActionPlayerService` (slots 1 e 2, `ActorId` diferentes), mesma `ActionPlayback`, mesmos deltas: listas de (quadro_ref, `EventId`) e quadro de `ActionFinished` (no lote do `IActionFinishedSink`) idênticos; só `FrameEvent.Actor` e o `ActorId` do `ActionFinished` diferem.
- Guarda estática no teste: o código de `Realm.Foundation.Animation` não referencia `ActorKind`, slot 1 nem nada de jogador (checagem por busca de texto no assembly, como o check de assemblies do épico estrutura).

---

## Out of Scope

- Diferenças de esqueleto (Humanoid × Generic): story 018 e trabalho futuro de criaturas

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/ActionPlayerGenericTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: mesma ação, mesmos quadros para jogador e inimigo
  - Given: dois atores (ActorId do jogador e de um inimigo) com o mesmo componente e o mesmo `ActionAnimationData`
  - When: a mesma sequência de passos
  - Then: as listas de (quadro_ref, evento) são idênticas e `ActionFinished` sai no mesmo passo
  - Edge cases: o assembly `Realm.Foundation.Animation` não referencia tipos do jogador (teste de reflexão nas referências do assembly); a ordem do lote por ActorId não muda os quadros

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/ActionPlayerGenericTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-002-eventos-de-quadro-nunca-pulam.md`, `production/epics/animacao/story-004-pausa-do-bootstrap-retoma-no-mesmo-quadro.md`
- Unlocks: nenhuma story deste épico
