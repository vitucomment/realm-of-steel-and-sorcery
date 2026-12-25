# Story 023: Ator que sai da área jogável volta ao último ponto com chão e o erro é registrado

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (§2, gravidade, chão e fora da área)
**ADR Decision Summary**: A gravidade é aplicada pela Locomoção no `Move`; o chão vem de `CollisionFlags.Below` do `Move` principal e zera a velocidade vertical; a arena declara um polígono jogável e, se a raiz sai dele ou cai abaixo de `y_min`, a Locomoção devolve o ator ao último ponto com chão por `Teleport` e reporta pelo `IDiagnosticSink`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode; o `Move` curto da separação nunca altera o estado de chão.

**Control Manifest Rules (this layer)**:
- Required: estado de chão vem do `Move` principal
- Forbidden: `OnControllerColliderHit`

---

## Acceptance Criteria

*Do GDD, Core Rules 13 e Edge Cases (saída da área), com ADR-010 §2:*

- [ ] Um ator sobre uma plataforma que termina fora do polígono jogável cai por `gravidade`, e no passo em que a raiz sai do polígono ou passa abaixo de `y_min` volta por `Teleport` ao último ponto em que o `Move` principal marcou chão, com um diagnóstico de erro registrado com o `ActorId`; enquanto está no chão, `IsGrounded` é verdadeiro e a velocidade vertical é zero

---

## Implementation Notes

*Do ADR-010 §2 e GDD Core Rules 13:*

- Polígono jogável e `y_min` nos dados da arena (definição a criar no épico da arena/Nível 0; aqui um dado de teste via `PlayableArea`).
- Último ponto com chão guardado por slot a cada `Move` principal com `CollisionFlags.Below`.
- Código de diagnóstico novo (`DiagnosticCode.ActorOutOfBounds` ou o nome que o catálogo de códigos adotar) pelo `IDiagnosticSink`.
- Sem pulo no MVP; a velocidade vertical só acumula gravidade.

---

## Out of Scope

- Polígono da arena real: épico da arena/Nível 0 (ainda não criado)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/PlayableArea.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSystem.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/GroundAndBoundsTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: gravidade, chão e retorno fora da área jogável
  - Given: ator sobre uma plataforma de teste cuja borda termina fora do polígono de `PlayableArea`, com `y_min` abaixo dela, andando para a borda
  - When: ele sai da plataforma
  - Then: cai pela `gravidade` (velocidade vertical cresce g × dt por passo); no passo em que a raiz sai do polígono ou passa abaixo de `y_min`, volta por `Teleport` ao último ponto em que o `Move` principal marcou `CollisionFlags.Below`; um diagnóstico de erro com o `ActorId` chega ao `IDiagnosticSink`
  - Given: ator parado no chão
  - Then: `IsGrounded` verdadeiro e velocidade vertical 0 em todos os passos
  - Edge cases: um ator que nunca tocou o chão desde o nascimento volta ao ponto de nascimento; sair só pelo polígono (ainda acima de `y_min`) também dispara; um diagnóstico por ocorrência, não um por passo; depois do retorno empurrão e velocidade vertical estão zerados (story 022)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/GroundAndBoundsTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 022; `production/epics/debug/story-010-log-de-diagnosticos.md`
- Unlocks: nenhuma story deste épico
