# Story 018: Com o chefe travado e outro candidato visível a 6 m, o chefe que fica "não travável" na troca de fase solta a trava sem transferir, e a trava não volta sozinha quando ele volta a ser travável

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regras 6 e 9; Edge Cases, Travar e trocar; critério 14)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (itens 4 e 5, com a emenda 2026-12-25, decisão 25)
**ADR Decision Summary**: A regra 9 tem precedência da troca de fase do chefe: soltar sem transferência. O dono marca a disponibilidade do candidato (`LockAvailability`).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode com um candidato falso de chefe.

**Control Manifest Rules (this layer)**:
- Forbidden: a câmera escrever em estado de simulação
- Forbidden: ler o Transform do ponto de trava na simulação [simulation_reads_visual_transform]

---

## Acceptance Criteria

*Do GDD 2, critério 14:*

- [ ] **GIVEN** o chefe travado e outro candidato visível a 6 m, **WHEN** o chefe entra na troca de fase (`Availability == PhaseTransition`), **THEN** a trava solta sem transferir ao candidato de 6 m e o enquadramento vai para Combate livre; **WHEN** o chefe volta a `Availability == Lockable`, **THEN** a trava continua solta até a tecla ser apertada de novo

---

## Implementation Notes

*Do GDD 2, regra 9 e Edge Cases e ADR-005 item 4:*

- **Contrato (decisão 25):** `ILockOnCandidate.Availability` é `LockAvailability { Lockable, PhaseTransition, Unlockable }` (story 010). `PhaseTransition` solta sem transferir e sem voltar sozinha; `Unlockable` (inclusive morte) transfere pela regra 9 (story 014).
- Morte do chefe (não troca de fase) segue a transferência normal da story 014.
- "Não volta sozinha": a câmera não guarda o último alvo para religar; nenhum estado de "trava pendente".
- Quem marca o chefe é o épico de Chefes (21), que ainda não existe; o teste usa o falso.

---

## Out of Scope

- Pontos de trava extras do chefe (cabeça, ponto fraco; GDD 21)
- Story 014: transferência na morte

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/ILockOnCandidate.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockOnKeeper.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnKeeperTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: chefe em troca de fase solta sem transferir nem voltar
  - Given: chefe falso travado e candidato C visível na tela a 6 m
  - When: o chefe passa a `Availability == PhaseTransition` e o rig roda
  - Then: a trava solta, não vai para C, `LockChanged` dispara uma vez com "nenhum" e o enquadramento-alvo é Combate livre
  - When: o chefe volta a `Lockable` e o rig roda 60 quadros sem a tecla
  - Then: a trava continua solta; ao consumir a tecla, a trava escolhe pela F1 normal
  - Edge cases: morte do chefe (não troca de fase) transfere como na story 014; `Unlockable` por motivo comum transfere; nenhum estado de "último alvo" fica guardado
  - Contrato: `LockAvailability` (emenda 2026-12-25 do ADR-005, decisão 25); o teste usa o falso de chefe

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnKeeperTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-014-transferencia-quando-o-alvo-morre.md`
- Unlocks: None
