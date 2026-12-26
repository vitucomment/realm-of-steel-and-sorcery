# Story 007: F3 — o corpo completa 180° em 0.25 s e o movimento já aponta para a direção nova

> **Epic**: Locomoção
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (yaw da raiz, emenda C10)
**ADR Decision Summary**: A Locomoção é dona do yaw da raiz e o escreve na etapa 3, por ator, antes do `Move`; em Livre e Guarda o giro é o da F3 do GDD 3 (ADR-002, emenda C10).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: A escrita `transform.rotation = Quaternion.Euler(0, yaw, 0)` na raiz antes do `Move` foi confirmada no spike (ADR-010, diretriz 10). O cálculo do giro é puro e testado em EditMode.

**Control Manifest Rules (this layer)**:
- Required: ordem giro → rotação do delta → `Move`
- Forbidden: escrever a raiz fora de `Move`, `Teleport` ou do yaw da etapa 3

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 4 (F3):*

- [x] **GIVEN** ator virado a norte e intenção para sul, **THEN** o corpo completa 180° em 0.25 s ± 1 passo e o movimento já aponta para sul quando a velocidade volta a subir.

---

## Implementation Notes

*Do GDD, F3 e F2; ADR-010 §2 (Yaw da raiz por passo):*

- `Δψ = clamp(ângulo(frente, direção_intenção), ±vel_giro_livre × dt)`; intenção nula mantém o giro.
- O giro e a velocidade são independentes: a velocidade segue a F2 (story 006) na direção da intenção, não na direção do corpo.
- Em 180° exatos o sentido do giro precisa ser determinístico (regra fixa: sentido horário, por exemplo) para trajetórias idênticas (story 020).
- O yaw resultante vai para `LocomotionState.Yaw`; a escrita na raiz é da `LocomotionSystem` (story 003).

---

## Out of Scope

- Story 008: giro para o alvo na guarda
- Story 012: giro em ação

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/FreeTurnTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F3, giro de 180° em 0,25 s com o movimento já na direção nova
  - Given: ator parado virado a norte (+Z), velocidade de trote para norte, `vel_giro_livre` 720°/s, dt = 1/60
  - When: a intenção passa a sul a partir do passo 0
  - Then: o yaw fica a 180° (± 0,01°) pela primeira vez no passo 14 a 16 (0,25 s ± 1 passo) e cada passo gira no máximo 12°
  - Then: no primeiro passo em que |v| volta a subir depois de cruzar zero, v aponta para sul (ângulo entre v e −Z ≤ 0,5°)
  - Edge cases: 180° exatos giram sempre no mesmo sentido (regra fixa, conferida em duas execuções); intenção nula mantém o yaw; intenção a 10° gira 10° num passo sem passar do alvo; yaw cruzando ±180° não dá volta inteira

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/FreeTurnTests.cs`: must exist and pass

**Status**: [x] Created and passing (6 casos)

---

## Dependencies

- Depends on: story 006
- Unlocks: story 008, story 012

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: FreeTurnTests: norte → sul chega a 180° ± 0,01° no passo 14 a 16, no máximo 12° por passo; 180° exatos giram sempre no sentido horário (duas execuções idênticas); com F2 junto, quando |v| volta a subir v aponta para sul (≤ 0,5°); intenção nula mantém o yaw; 10° gira 10° sem passar; 170° → −170° vai pelo caminho curto — passing
**Test Evidence**: `production/qa/evidence/sprint-010-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 644/644.

## Calls beyond the design

- Convenção de yaw igual à do Input (`WorldDirectionMath`): graus de mundo, 0 = +Z, 90 = +X, devolvido em (−180, 180].
- 180° exatos giram no sentido horário visto de cima (yaw crescente).
- `LocomotionSolver.Turn` recebe `vel_giro` como parâmetro para a guarda (story 008) reusar com `vel_giro_guarda`; `LocomotionState.Yaw` e a escrita na raiz ficam para a story 003.
