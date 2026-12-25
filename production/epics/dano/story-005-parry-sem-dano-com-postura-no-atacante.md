# Story 005: Com o estágio 2 devolvendo parry, a vida do alvo não muda, o estágio 4 é chamado com o atacante como alvo da postura e o estágio 6 é chamado

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 5; Core Rules, regras 5 e 6; Edge Cases, "golpe parado com parry")
**Requirement**: `TR-dano-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (tabela de pulos; Validation Criteria, "Parry")
**ADR Decision Summary**: `DefenseOutcome` = Parry ou Contramagica faz o 15 pular os estágios 3 e 5 e rodar o 4 (postura no atacante) e o 6; o 13 nunca devolve `Stop` por parry, porque o parry é uma anotação e o pulo é do 15.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: cada estágio lê `in HitResult soFar` e escreve só a sua parte por `out`; só o 15 decide os pulos
- Forbidden: nunca deixar um estágio reescrever a anotação de outro [stage_overwrites_prior_outcome]

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 5:*

- [ ] **GIVEN** um `IDefenseStage` falso que devolve `Continue` com `DefenseOutcome` = `Parry`, **THEN** nenhum `IResourceWriter.Alter` de vida é feito no alvo, o `IPostureStage` falso é chamado com um `soFar` em que o atacante é o alvo da postura, o estágio 5 não é chamado e o `IImpactStage` falso é chamado

---

## Implementation Notes

*Do ADR-001 tabela de pulos:*

- A linha `Bloqueio` da tabela (segue; o estágio 3 aplica o `BlockFactor` anotado) é exercida na F1 (story 008); aqui só o ramo Parry/Contramagica.
- "O atacante como alvo da postura" é lido pelo 16 a partir do `DefenseOutcome` em `soFar`; o 15 não troca campos do pacote (o pacote é `in`). Documentar no comentário do contrato do `IPostureStage` que, com `Parry`, a postura vai ao atacante.
- `Stop` de qualquer estágio encerra os seguintes: incluir no mesmo teste um `IPostureStage` falso que devolve `Stop` e conferir que o 6 não roda (linha da tabela; mesmo laço).
- O estágio 5 sem implementação no MVP é pulado sempre (linha da tabela); com implementação, Parry também o pula.

---

## Out of Scope

- A decisão de parry: épico Defesa (13), Feature
- A postura aplicada: épico Postura (16), Feature

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/StageContracts.cs` (comentário do contrato)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitStageFlowTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: parry sem dano, postura no atacante
  - Given: `IDefenseStage` falso que devolve `Continue` com `DefenseOutcome.Parry`, `IPostureStage` falso que grava o `soFar` recebido, `IStatusEffectStage` falso registrado, `IImpactStage` falso e `IResourceWriter` falso
  - When: o lote resolve o acerto
  - Then: nenhum `Alter` de vida no alvo; o `IPostureStage` é chamado uma vez com `soFar.Defense` = `Parry` (o leitor deduz que a postura vai ao atacante); o estágio 5 tem zero chamadas; o `IImpactStage` é chamado uma vez
  - Given: o mesmo cenário com o `IPostureStage` falso devolvendo `Stop`
  - Then: o `IImpactStage` tem zero chamadas (Stop encerra os seguintes)
  - Edge cases: `Counterspell` segue o mesmo ramo de `Parry`; com `DefenseOutcome.Block` o 3 roda e o 5 (se registrado) também (controle); o pacote passado ao 4 é idêntico ao submetido (o 15 não troca campos)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitStageFlowTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-003-invencivel-encerra-o-acerto.md`, `production/epics/atributos/` (`IResourceWriter`, story de assemblies de leitura e escrita)
- Unlocks: `production/epics/dano/story-020-acerto-resolvido-com-cada-estagio.md`
