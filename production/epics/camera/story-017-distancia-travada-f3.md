# Story 017: Travada num alvo de 4 m a 5 m, a distância da câmera converge para 8,4 m (± 0,1); num alvo de 12 m a 6 m, para 12 m

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 11; F3; States and Transitions, Travado e Travado (chefe); critério 13)
**Requirement**: `TR-camera-002` (enquadramento travado; o registro não tem TR próprio para o Framing)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (módulo Framing; F3)
**ADR Decision Summary**: No enquadramento travado, a distância cresce com o tamanho do alvo (`FrameSize`) e com a separação (F3); o giro horizontal segue o alvo e o pitch fica limitado.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode; convergência pela F4 com tau travado 0,06 s.

**Control Manifest Rules (this layer)**:
- Required: seguimento, mistura e retorno em tempo de jogo
- Forbidden: valores de jogo fixos no código

---

## Acceptance Criteria

*Do GDD 2, critério 13 (F3):*

- [ ] **GIVEN** a trava num alvo com `altura_alvo` 4 m a 5 m do jogador, **WHEN** o rig roda até convergir, **THEN** a distância da câmera fica em 8,4 m (± 0,1); **GIVEN** um alvo de 12 m a 6 m, **THEN** fica em 12 m (`dist_max`)

---

## Implementation Notes

*Do GDD 2, F3, regra 11 e States and Transitions:*

- `dist_travada = clamp(dist_base + k_tamanho × altura_alvo + k_sep × separacao, dist_min, dist_max)`; padrões 4,5 / 0,6 / 0,3 / 3 / 12.
- Travado: câmera atrás do jogador olhando para um ponto entre jogador e ponto de trava (`peso_alvo`); órbita horizontal desligada (o yaw segue o alvo); pitch limitado a −20° / 35°. `peso_alvo` aparece na regra 11 mas não na tabela Tuning Knobs: ponha no `CameraTuning` com padrão 0,4 (provisório, GDD Tuning Knobs, decidido em 2026-12-25).
- Travado (chefe): alvo com `altura_alvo ≥ altura_chefe` (3 m) usa o enquadramento mais recuado e baixo, olhando para cima (art bible, Seção 2). O alvo de 4 m do critério cai nele; o valor da F3 vale para os dois enquadramentos.
- A separação muda a cada quadro: o teste congela as posições para convergir.

---

## Out of Scope

- Story 024: verificação visual do enquadramento de chefe (captura)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraFraming.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockedFramingTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: distância travada (F3)
  - Given: padrões (4,5 / 0,6 / 0,3 / 3 / 12), trava num alvo com `altura_alvo` 4 m a 5 m do jogador, posições congeladas
  - When: o rig roda até convergir (ex.: 2 s de tempo de jogo)
  - Then: a distância da câmera ao ponto de seguimento fica em 8,4 m (± 0,1) e o enquadramento é Travado (chefe), porque 4 m ≥ `altura_chefe`
  - Given: alvo de 12 m a 6 m → Then: 12 m (`dist_max`)
  - Then (unitário): soldado de 1,8 m a 3 m → `dist_travada` 6,48 m; o enquadramento é Travado comum
  - Edge cases: separação 0 → base + tamanho; altura 20 m bate no clamp; nunca abaixo de `dist_min`; a órbita horizontal não muda o yaw durante a trava; pitch limitado a −20°/35°

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockedFramingTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-007-enquadramentos-exploracao-e-combate.md`, `production/epics/camera/story-011-travar-pela-pontuacao-f1.md`
- Unlocks: `production/epics/camera/story-024-capturas-de-enquadramento-f5.md`
