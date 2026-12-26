# Story 006: F2 — parado chega ao trote em 0.24 s, para em 0.16 s e inverte em 0.40 s

> **Epic**: Locomoção
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: Passo fixo de 1/60 s de tempo de jogo; a integração da velocidade livre não depende da taxa de render.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Integração pura em EditMode, chamando o solver passo a passo com dt = 1/60.

**Control Manifest Rules (this layer)**:
- Forbidden: `Time` ou passo real na simulação; LINQ ou closures no passo
- Guardrail: Locomoção ≤ 0,5 ms por passo com 20 atores

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 3 (F2):*

- [x] **GIVEN** ator parado e intenção de trote, **THEN** alcança 3.8 m/s em 0.24 s ± 1 passo. **WHEN** a intenção zera, **THEN** para em 0.16 s ± 1 passo. Na inversão de +3,8 para −3,8 m/s, cruzar zero em 0,16 s e chegar ao trote oposto em 0,40 s desde o comando, tolerância de um passo.

---

## Implementation Notes

*Do GDD, F2 e Core Rules 5:*

- `v_nova = v + limitar(v_alvo_vetor − v, taxa × dt)`, `taxa = aceleracao` se |v_alvo| ≥ |v|, senão `desaceleracao`.
- Produto escalar negativo: frear até zero por `min(dt, |v| / desaceleracao)` sem inverter o vetor; o resto do passo acelera a partir do repouso na direção nova.
- A velocidade alvo segue a intenção imediatamente; só a velocidade atual tem inércia.
- Garantia `|v_nova| ≤ max(|v|, |v_alvo_vetor|)` verificada em todos os passos do teste.

---

## Out of Scope

- Story 007: giro do corpo
- Story 011: zerar ao entrar em ação

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/AccelerationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F2, aceleração, parada e inversão
  - Given: ator parado, definição padrão (aceleração 16, desaceleração 24), dt = 1/60
  - When: intenção de trote (intensidade 1, direção +X) a partir do passo 0, solver chamado passo a passo
  - Then: |v| = 3,8 (± 1e-4) pela primeira vez no passo 14 ou 15 (0,24 s ± 1 passo) e nunca passa de 3,8
  - When: a intenção zera a partir de 3,8 m/s
  - Then: |v| = 0 pela primeira vez no passo 9 a 11 (0,16 s ± 1 passo)
  - When: a intenção inverte de +X para −X a 3,8 m/s
  - Then: a componente X cruza zero entre 0,16 s ± 1 passo e chega a −3,8 em 0,40 s ± 1 passo desde o comando; o vetor nunca aponta para −X antes de chegar a zero
  - Then (todos os passos dos três cenários): `|v_nova| ≤ max(|v|, |v_alvo_vetor|)`
  - Edge cases: mudança de 90° (+X para +Z) não excede 3,8 em nenhum passo; intenção de andar (1,6) a partir de 3,8 desacelera a 24; dt = 1/30 chega aos mesmos tempos com ± 1 passo de 1/30

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/AccelerationTests.cs`: must exist and pass

**Status**: [x] Created and passing (8 casos)

---

## Dependencies

- Depends on: story 004
- Unlocks: story 007, story 009, story 011

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: AccelerationTests: parado → 3,8 m/s no passo 15 (0,24 s ± 1) sem passar de 3,8; parada em 0,16 s ± 1; inversão cruza zero em 0,16 s e chega a −3,8 em 0,40 s ± 1, sem apontar para −X durante a frenagem; 90° não passa de 3,8; andar a partir do trote desacelera a 24; dt 1/30 com os mesmos tempos ± 1 passo; garantia |v_nova| ≤ max(|v|, |v_alvo|) conferida em todos os passos — passing
**Test Evidence**: `production/qa/evidence/sprint-010-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 638/638, Check-Assemblies OK (27 asmdefs).

## Calls beyond the design

- Criei o asmdef `Realm.Core.Locomotion` (Shared + Abstractions, com engine, como o épico prevê para o `CharacterController`) antes da locomocao-001, porque o M1 pôs a 006 primeiro; a 001 acrescenta o DTO e o Authoring.
- `AccelerationRates` (aceleracao, desaceleracao) é o parâmetro do solver até o DTO `LocomotionDefinition` existir; os valores padrão moram só nos testes, como fixture do GDD.
- Na inversão, se a frenagem termina dentro do passo, o resto do passo acelera do repouso (F2); se ocupa o passo todo, só encurta o vetor.
