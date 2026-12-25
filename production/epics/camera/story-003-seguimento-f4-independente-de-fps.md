# Story 003: Com um salto de 1 m do alvo de seguimento e tau 0,08, a câmera percorre 63% (± 2%) em 0,08 s tanto a 30 quanto a 144 fps

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 4; F4; critério 3)
**Requirement**: `TR-camera-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 2)
**ADR Decision Summary**: Posição e mira seguem os alvos com suavização exponencial (F4) no `gameDelta`; com `gameDelta = 0` a câmera congela.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: `exp` de `System.Math`/`MathF`; o módulo pode usar `Mathf`, mas a função de suavização deve ficar sem engine para ser testada em EditMode sem cena.

**Control Manifest Rules (this layer)**:
- Required: seguimento, mistura e retorno em tempo de jogo (ADR-005)
- Forbidden: `Time.deltaTime`/`Time.time` para lógica (ADR-003)

---

## Acceptance Criteria

*Do GDD 2, critério 3 (F4):*

- [ ] **GIVEN** um salto do alvo de seguimento de 1 m com `tau` 0,08, **WHEN** o rig é atualizado com `gameDelta` de 1/30 s e, noutra execução, de 1/144 s, **THEN** após 0,08 s de tempo de jogo a câmera percorreu 63% (± 2%) do salto nas duas taxas

---

## Implementation Notes

*Do GDD 2, F4 e ADR-005 item 2:*

- `CameraFollow.Fraction(gameDelta, tau) = 1 − exp(−gameDelta / tau)`; `pos_nova = lerp(pos_atual, pos_alvo, fração)`, aplicada à posição e ao ponto de mira.
- O `tau` vem do enquadramento atual (exploração 0,15, combate 0,08, travado 0,06; story 007); aqui o teste fixa o combate.
- 0,08 s não é múltiplo de 1/30 nem de 1/144: o teste avança até o instante mais próximo e compara com o valor analítico `1 − exp(−t/tau)` no mesmo instante, ou interpola o último quadro. Escreva no teste qual das duas formas usa.
- `gameDelta = 0` dá fração 0 (base da story 004).

---

## Out of Scope

- Story 004: pausa congela a câmera
- Story 007: tau por enquadramento e mistura

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraFollow.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraFollowTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: seguimento F4 independente da taxa de quadros
  - Given: câmera parada na posição desejada, `tau` 0,08 (combate) e o alvo de seguimento salta 1 m num eixo
  - When: o rig é atualizado com `gameDelta` 1/30 s até t = 0,08 s; noutra execução, com 1/144 s
  - Then: a fração percorrida fica em 0,632 ± 0,02 (absoluto, faixa 0,612–0,652) nas duas taxas; o teste declara o método de amostragem (avança até o quadro mais próximo e compara com `1 − exp(−t/tau)` nesse t, ou interpola o último quadro)
  - Then (unitário): `CameraFollow.Fraction(1/60, 0,08)` ≈ 0,188 e `Fraction(1/30, 0,08)` ≈ 0,340 (± 0,001), exemplos do GDD
  - Edge cases: `gameDelta` 0 → fração 0; `gameDelta` muito maior que tau (0,1 s com tau 0,02) → fração < 1 e sem ultrapassar o alvo; a mesma fração vale para a posição e para o ponto de mira

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraFollowTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-001-orbita-proporcional-a-sensibilidade.md`
- Unlocks: `production/epics/camera/story-004-pausa-congela-a-camera.md`, `production/epics/camera/story-006-rig-na-etapa-4-do-orquestrador.md`, `production/epics/camera/story-007-enquadramentos-exploracao-e-combate.md`
