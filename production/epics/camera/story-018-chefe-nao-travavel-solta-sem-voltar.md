# Story 018: Com o chefe travado e outro candidato visível a 6 m, o chefe que fica "não travável" na troca de fase solta a trava sem transferir, e a trava não volta sozinha quando ele volta a ser travável

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regras 6 e 9; Edge Cases, Travar e trocar; critério 14)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (itens 4 e 5)
**ADR Decision Summary**: A regra 9 tem precedência da troca de fase do chefe: soltar sem transferência. O dono marca o candidato "não travável".
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode com um candidato falso de chefe.

**Control Manifest Rules (this layer)**:
- Forbidden: a câmera escrever em estado de simulação
- Forbidden: ler o Transform do ponto de trava na simulação [simulation_reads_visual_transform]

---

## Acceptance Criteria

*Do GDD 2, critério 14:*

- [ ] **GIVEN** o chefe travado e outro candidato visível a 6 m, **WHEN** o chefe entra na troca de fase e fica "não travável", **THEN** a trava solta sem transferir ao candidato de 6 m e o enquadramento vai para Combate livre; **WHEN** o chefe volta a ser travável, **THEN** a trava continua solta até a tecla ser apertada de novo

---

## Implementation Notes

*Do GDD 2, regra 9 e Edge Cases e ADR-005 item 4:*

- **Lacuna de contrato:** o `ILockOnCandidate` do ADR-005 só tem `bool IsLockable`, que não distingue "troca de fase" (soltar sem transferir) de "não travável por outro motivo" (transferir, regra 9). Como o `ILockOnCandidate` mora no módulo da câmera, a story pode trocar o booleano por um motivo (ex.: `LockableState { Lockable, PhaseTransition, Unlockable }`), mas a mudança de interface precisa ser registrada como emenda do ADR-005 pelo technical-director antes de fechar a story (ver relatório).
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
  - When: o chefe passa ao estado de troca de fase ("não travável" por fase) e o rig roda
  - Then: a trava solta, não vai para C, `LockChanged` dispara uma vez com "nenhum" e o enquadramento-alvo é Combate livre
  - When: o chefe volta a ser travável e o rig roda 60 quadros sem a tecla
  - Then: a trava continua solta; ao consumir a tecla, a trava escolhe pela F1 normal
  - Edge cases: morte do chefe (não troca de fase) transfere como na story 014; não travável por motivo comum transfere; nenhum estado de "último alvo" fica guardado
  - Depende de contrato pendente: o motivo de não travável (`IsLockable` com motivo) está no lote do technical-director como emenda do ADR-005; o teste usa o estado de fase do falso e só fecha com a emenda registrada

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
