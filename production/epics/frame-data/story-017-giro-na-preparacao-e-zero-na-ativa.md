# Story 017: Com vel_giro 540°/s e alvo a 40°, o golpe gira 9° num passo de 1/60 s na preparação e 0° na fase ativa

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 12; regra 11; F3)
**Requirement**: `TR-framedata-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§5 "Giro e mobilidade")
**ADR Decision Summary**: A Locomoção (3) consulta `GetTurnLimit(actor)` na etapa 3, depois do `Tick`: graus por segundo de ação dentro da janela `giro`, 0 fora dela.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, `System.Math` (nada de `Mathf`).

**Control Manifest Rules (this layer)**:
- Required: Frame data e Locomoção leem o yaw pelo instantâneo de entrada, nunca da câmera direto
- Forbidden: nunca deixar as consultas de `IActionArbiter` mudarem estado

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 12 (F3):*

- [ ] **GIVEN** um golpe com vel_giro 540°/s e alvo a 40°, **WHEN** avança 1/60 s na preparação, **THEN** gira 9° (`GetTurnLimit` = 540 e F3 = 9°); **WHEN** na fase ativa, **THEN** gira 0° (`GetTurnLimit` = 0)

---

## Implementation Notes

*Do ADR-009 §5 e F3:*

- `GetTurnLimit` lê a janela `giro` ativa por `curFrame`.
- A F3 (`clamp(angulo, −vel × dt, +vel × dt)`) entra como função pura `TurnMath.StepLimit` em `Realm.Shared` (matemática pura, usada pelo 5 e pela Locomoção (3); decidido pelo Igris 2026-12-25). Esta story cria o arquivo em `Assets/Game/Shared/`; quem aplica o giro à raiz é a Locomoção, que reusa a função.
- `delta_t_acao` é o passo do tempo da ação, nunca o tempo real.

---

## Out of Scope

- Aplicação do giro e escolha do alvo (trava, input, IA): épico `locomocao`. O alvo vem do `InputStepSnapshot` (`IInputSnapshotReader`) para o jogador ou de `MoveIntent.FacingTarget` (`IMoveIntentSink`) para a IA; ambos são contratos de Abstractions (ADR-003 §5; emenda 2026-12-25)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Shared/TurnMath.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/TurnLimitTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F3 e `GetTurnLimit`
  - Given: golpe com janela `giro` vel_giro 540°/s cobrindo a preparação e nenhuma na fase ativa
  - When: o ator está num quadro da preparação
  - Then: `GetTurnLimit` = 540 e `TurnMath.StepLimit(40, 540, 1f/60)` = 9 (`Is.EqualTo(9f).Within(1e-4f)`)
  - When: o ator está num quadro da fase ativa
  - Then: `GetTurnLimit` = 0 e `StepLimit(40, 0, 1f/60)` = 0
  - Edge cases: alvo a −40° → −9; alvo a 5° → 5 (não passa do alvo); vel 1080 com dt 1/60 → ±18; dt 0 (congelado) → 0; ator em Livre → `GetTurnLimit` = 0 pelo 5 (o giro livre é da Locomoção)
  - `TurnMath.StepLimit` mora em `Realm.Shared` (decidido pelo Igris 2026-12-25); o teste fica em `Assets/Tests/EditMode/Core/FrameData/`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/TurnLimitTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-005-invencibilidade-quadro-a-quadro.md`, `production/epics/estrutura/story-001-realm-shared.md`
- Unlocks: épico `locomocao` (giro na etapa 3)
