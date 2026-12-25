# Story 014: Com a trava em A e um candidato visível a 6 m, a morte de A passa a trava ao candidato no mesmo quadro; só com candidatos além de 8 m ou fora da tela, a trava solta e o enquadramento vai para Combate livre

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 9; Edge Cases, Travar e trocar; critério 10)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 5)
**ADR Decision Summary**: A regra 9 roda no rig: alvo morto ou `Unlockable` transfere ao candidato de maior pontuação a até `raio_troca_auto` e visível na tela, com precedência da troca de fase do chefe (story 018).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode com registro e geometria falsos.

**Control Manifest Rules (this layer)**:
- Required: linha de visão usa só a máscara `CameraOccluder`
- Forbidden: a câmera escrever em estado de simulação (ela só lê a morte)

---

## Acceptance Criteria

*Do GDD 2, critério 10:*

- [ ] **GIVEN** a trava em A e um candidato visível na tela a 6 m do jogador, **WHEN** A morre, **THEN** a trava passa a esse candidato no mesmo `Update` do rig; **GIVEN** só candidatos a mais de `raio_troca_auto` (8 m) ou fora da tela, **WHEN** A morre, **THEN** a trava solta e o enquadramento vai para Combate livre

---

## Implementation Notes

*Do GDD 2, regra 9 e Edge Cases:*

- A transferência escolhe pela F1 entre os candidatos a até `raio_troca_auto` **do jogador** e **na tela** (não basta a visão: o caso "um a 6 m visível e outro a 3 m atrás do jogador" fica com o de 6 m; inclua no teste).
- Morte detectada pelo registro (`IsAlive` falso ou `Availability == Unlockable`; story 010) no começo do `Update`, antes do gesto. Se houver gesto no mesmo quadro, ele é descartado (Edge Cases: sem troca dupla).
- `raio_troca_auto = 0` desliga a transferência (Tuning Knobs).
- A precedência da troca de fase do chefe (soltar sem transferir) é a story 018.

---

## Out of Scope

- Story 018: chefe não travável e precedência

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockOnKeeper.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnKeeperTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: transferência quando o alvo morre
  - Given: trava em A, candidato C visível na tela a 6 m do jogador e candidato X a 3 m atrás do jogador (fora da tela)
  - When: A morre (`IsAlive` falso no registro) e o rig roda um quadro
  - Then: no mesmo `Update`, a trava vai para C (não para X) e `LockChanged` dispara uma vez com C
  - Given: só candidatos a 8,5 m ou fora da tela → Then: a trava solta e o enquadramento-alvo é Combate livre
  - Given: A morre no mesmo quadro de um gesto de troca → Then: vale a transferência e o gesto é descartado (uma única mudança de alvo)
  - Edge cases: candidato a exatamente 8 m na tela é elegível; `raio_troca_auto` 0 desliga a transferência (solta); A com `Availability` `Unlockable` por motivo comum também transfere (`PhaseTransition` não transfere: story 018); vários elegíveis → escolhe pela F1

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnKeeperTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-011-travar-pela-pontuacao-f1.md`, `production/epics/camera/story-013-troca-por-gesto-f2.md`
- Unlocks: `production/epics/camera/story-018-chefe-nao-travavel-solta-sem-voltar.md`
