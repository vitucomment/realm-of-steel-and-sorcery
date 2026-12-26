# Story 004: Um pacote imbloqueavel não chama o estágio 2, e um pacote sem_defesa não chama nem o 1 nem o 2

> **Epic**: Dano e pipeline de acerto
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 6; Core Rules, regras 5 e 11; Edge Cases, "golpe imbloqueavel encontra um bloqueio")
**Requirement**: `TR-dano-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (tabela de pulos)
**ADR Decision Summary**: O 15 é o dono da tabela de pulos: `sem_defesa` pula os estágios 1 e 2; `imbloqueavel` pula o 2. Os estágios só anotam.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: só o 15 monta o `HitResult` e decide os pulos pela tabela
- Forbidden: nunca deixar um estágio reescrever a anotação de outro [stage_overwrites_prior_outcome]

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 6 (dois GIVENs do mesmo ramo de código, por isso numa story):*

- [x] **GIVEN** um pacote com a flag `imbloqueavel`, **THEN** o `IDefenseStage` falso não é chamado e o estágio 1 é; **GIVEN** um pacote com `sem_defesa`, **THEN** nem o estágio 1 (`IsInvulnerable`) nem o 2 são chamados; nos dois casos os estágios 3, 4 e 6 rodam e o `DefenseOutcome` anotado é `None`

---

## Implementation Notes

*Do ADR-001 tabela de pulos e da regra 11 do GDD 15:*

- Os dois GIVENs são o mesmo trecho (a decisão de pulo antes de 1 e 2), por isso ficam juntos.
- `imbloqueavel` não desliga a invencibilidade: a esquiva ainda funciona (Edge Cases do GDD 15).
- Pacotes de ambiente e de efeito contínuo chegam com `sem_defesa` (regra 11); a F1 sem atacante é da story 011.

---

## Out of Scope

- Story 005: parry e bloqueio
- Story 011: F1 de ambiente

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitStageFlowTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: flags pulam estágios
  - Given: um pacote com `Unblockable`, `IActionArbiter` e estágios 2, 4 e 6 falsos que contam chamadas
  - When: o lote resolve o acerto
  - Then: `IsInvulnerable` é chamado uma vez; o `IDefenseStage` tem zero chamadas; o estágio 3 escreve vida (um `Alter`), o 4 e o 6 são chamados uma vez; o `DefenseOutcome` no `HitResult` é `None`
  - Given: um pacote com `NoDefense`
  - When: o lote resolve o acerto
  - Then: `IsInvulnerable` e o `IDefenseStage` têm zero chamadas; 3, 4 e 6 rodam; `DefenseOutcome` = `None`
  - Edge cases: `Unblockable` com o alvo invencível encerra em `invencivel` (a esquiva ainda vale); `Unblockable | NoDefense` juntos se comportam como `NoDefense`; pacote sem flags chama 1 e 2 (controle)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitStageFlowTests.cs`: must exist and pass

**Status**: [x] EditMode 593/593 — production/qa/evidence/sprint-009-editmode.xml

---

## Dependencies

- Depends on: `production/epics/dano/story-003-invencivel-encerra-o-acerto.md`
- Unlocks: `production/epics/dano/story-011-ambiente-sem-atacante.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: StageSkipFlagsTests 4/4: imbloqueável não chama a defesa mas consulta o estágio 1; sem_defesa não chama 1 nem 2; nos dois os estágios seguintes rodam e a defesa anotada é None; imbloqueável respeita invencibilidade passing
**Test Evidence**: `production/qa/evidence/sprint-009-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 593/593.

## Calls beyond the design

- Decisão de pulo antes dos estágios 1 e 2 no HitBatchResolver.Resolve
