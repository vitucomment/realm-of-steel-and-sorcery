# Story 015: Com a trava ativa, uma parede que bloqueia a visão por 1,0 s e libera mantém a trava; um bloqueio de 1,6 s solta a trava

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 10; Edge Cases, Linha de visão e distância; critério 11)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 5)
**ADR Decision Summary**: A perda de visão é medida por `Linecast` na máscara `CameraOccluder` e contada em tempo de jogo; passou de `t_perda_visao` seguido, a trava solta.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode com a visão vinda do adaptador falso (`ILockOnGeometry`), alternada por quadro.

**Control Manifest Rules (this layer)**:
- Required: linha de visão usa só a máscara `CameraOccluder`
- Required: seguimento, mistura e retorno em tempo de jogo (a contagem também)

---

## Acceptance Criteria

*Do GDD 2, critério 11:*

- [ ] **GIVEN** a trava ativa, **WHEN** a visão do alvo fica bloqueada por 1,0 s de tempo de jogo e depois libera, **THEN** a trava continua e a contagem zera; **WHEN** fica bloqueada por 1,6 s seguidos, **THEN** a trava solta no quadro em que a contagem passa de `t_perda_visao` (1,5 s)

---

## Implementation Notes

*Do GDD 2, regra 10 e Edge Cases:*

- A contagem usa `gameDelta`: pausa não solta a trava. Um quadro com visão zera a contagem (o caso comum de circular uma coluna).
- A visão testada é a do ponto de seguimento ao ponto de trava (a mesma linha da story 019); se a câmera ainda está se aproximando para liberar a visão (regra 12), a contagem corre do mesmo jeito.
- Soltar volta ao enquadramento de Combate livre e publica `LockChanged`.

---

## Out of Scope

- Story 016: quebra por distância
- Story 019: aproximação da câmera para liberar a visão

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockOnKeeper.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnKeeperTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: quebra por perda de visão
  - Given: trava ativa e visão do ponto de seguimento ao ponto de trava controlável no teste (parede ligada/desligada), `gameDelta` 1/60 s
  - When: a visão fica bloqueada por 1,0 s e depois libera
  - Then: a trava continua e a contagem volta a 0 no primeiro quadro com visão
  - When: a visão fica bloqueada por 1,6 s seguidos
  - Then: a trava solta no primeiro quadro em que a contagem passa de 1,5 s (não antes); `LockChanged` dispara com "nenhum" e o enquadramento-alvo é Combate livre
  - Edge cases: 1,4 s bloqueado + 1 quadro livre + 1,4 s bloqueado não solta; com `gameDelta` 0 (pausa) a contagem não avança; a contagem corre mesmo enquanto a câmera se aproxima para liberar a visão (story 019)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnKeeperTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-011-travar-pela-pontuacao-f1.md`
- Unlocks: `production/epics/camera/story-019-colisao-com-trava-libera-a-visao.md`
