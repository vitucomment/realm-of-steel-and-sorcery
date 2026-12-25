# Story 019: Chefe com vida 450 e limiar 400 fica em 401 com um evento de limiar e sem morte, sob dano 50 ou 900; outro golpe na trava mantém 401; após a última fase, 401 de dano mata

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 11; Core Rules, regra 13; States and Transitions, "Vivo (limiar de fase)"; Edge Cases, "chefe com `imortal_ate_fase`")
**Requirement**: `TR-dano-???` — nenhum TR do registro cobre o piso de fase (o ADR-001 o cobre em "GDD Requirements Addressed", regras 12 e 13)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (seção "Chefes"; estágio 3; caso "Capitão a 420, impactos de 60 e 900")
**ADR Decision Summary**: O 21 chama `IPhaseGuard.Arm(chefe, limiar)` e `Disarm(chefe)`; o estado fica no 15, por slot. Quando um dano cruzaria o limiar, o 15 limita a perda a `max(0, vida − (L + 1))` antes do `Alter`, liga a trava e publica `PhaseThresholdReached` uma vez; durante a trava a perda é zero; um novo `Arm` destrava; `Disarm` na última fase permite a morte.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: piso de fase: perda limitada a `max(0, vida − (L + 1))`, trava ligada e `PhaseThresholdReached` publicado uma vez
- Required: o piso de fase é aplicado antes de `IResourceWriter.Alter(vida, …, ResourceWriteReason.Damage)`
- Required: canais do 15 sem fusão, com `Sequence` e capacidade igual à do lote

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 11:*

- [ ] **GIVEN** chefe com vida 450 e `Arm(chefe, 400)`, **WHEN** um acerto de dano 50 (e, em teste separado, 900), **THEN** vida 401, um `PhaseThresholdReached` e nenhuma morte; **WHEN** outro acerto durante a trava, **THEN** vida 401 e nenhum evento novo; **WHEN** o 21 chama `Disarm(chefe)` (última fase) e chega um acerto de 401, **THEN** o chefe morre

---

## Implementation Notes

*Do ADR-001 "Chefes" e regra 13 do GDD 15:*

- `PhaseGuard` implementa `IPhaseGuard` com arrays por slot (limiar armado, trava). `Arm` e `Disarm` são chamados pelo participante de passo do 21, nunca dentro de `OnEvents`; valem a partir do próximo estágio 5 (etapa 5 do passo).
- Ordem no estágio 3: F1 → piso de fase → `Alter`. "Durante a trava, perda zero, sem morte prevista nem efeitos finais": com perda zero não chamar `Alter`.
- Incluir o caso do ADR-001: vida 420, limiar 400, acertos de 60 e 900 → vida 401, uma transição, perda total 19.
- `PhaseThresholdReached` (`unmanaged`: chefe, limiar) num canal sem fusão.
- Modo deus (`SetFloor(SourceId.Debug)` no 58) é outro mecanismo: não interage com o `PhaseGuard`; ele simplesmente impede o `Zeroed` (épico atributos).

---

## Out of Scope

- A máquina de fases: épico Chefes (21), Feature

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/PhaseGuard.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageEvents.cs` (`PhaseThresholdReached`)
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/PhaseGuardTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: trava de fase do chefe em L + 1
  - Given: chefe com vida 450 e `Arm(chefe, 400)` antes do lote
  - When: um acerto de dano 50 (em teste separado, 900)
  - Then: o `Alter` deixa a vida em 401 (perda 49), `PhaseThresholdReached` (chefe, 400) sai uma vez, nenhum `ActorDied` nem `RequestForced(Morte)`
  - When: outro acerto durante a trava
  - Then: vida 401, nenhum `Alter` (perda zero), nenhum evento novo
  - When: `Disarm(chefe)` e um acerto de 401
  - Then: o chefe morre (`ActorDied`, `IsDead` verdadeiro)
  - Edge cases: caso do ADR-001: vida 420, limiar 400, acertos de 60 e 900 no mesmo passo → vida 401, uma transição, perda total 19; um novo `Arm(chefe, 200)` destrava e o próximo dano volta a tirar vida; dano que não cruza o limiar (vida 450, dano 40) não publica evento; `Arm` em um slot não afeta outro

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/PhaseGuardTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-017-morte-no-lote.md`
- Unlocks: —
