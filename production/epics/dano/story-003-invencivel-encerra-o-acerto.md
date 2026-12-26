# Story 003: Com o estágio 1 respondendo "invencível", nenhum dos estágios 2 a 6 é chamado e o resultado é invencivel

> **Epic**: Dano e pipeline de acerto
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 4; Core Rules, regras 5 e 6)
**Requirement**: `TR-dano-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (seção "Estágios": estágio 1 e tabela de pulos)
**ADR Decision Summary**: O estágio 1 é do próprio 15 e lê `IActionArbiter.IsInvulnerable` (intervalo `(prev, cur]`, ADR-009); se o alvo está invencível, o resolvedor encerra o acerto com resultado `invencivel`. O 15 é o dono da tabela de pulos.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. O "estágio 1 falso" do AC é um `IActionArbiter` falso injetado (ADR-001).

**Control Manifest Rules (this layer)**:
- Required: cada estágio lê `in HitResult soFar` e escreve só a sua parte por `out`; só o 15 monta o `HitResult` e decide os pulos pela tabela
- Required: defesa e invencibilidade são avaliadas pelo intervalo `(prevFrame, curFrame]` (no 5; o 15 só consulta)
- Forbidden: nunca implementar estágios como assinantes de evento

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 4:*

- [x] **GIVEN** um `IActionArbiter` falso cujo `IsInvulnerable(alvo)` responde verdadeiro, **WHEN** o lote resolve um acerto nesse alvo, **THEN** nenhum dos estágios 2 a 6 é chamado, a vida do alvo não muda e o `HitResult` sai com `Invulnerable` verdadeiro

---

## Implementation Notes

*Do ADR-001 "Estágios" e tabela de pulos:*

- O laço por acerto em `HitBatchResolver` segue a tabela: estágio 1 (interno) → 2 (`IDefenseStage`) → 3 (interno) → 4 → 5 (opcional) → 6. Esta story implementa o estágio 1 e o encerramento; as demais linhas da tabela vêm nas stories 004 a 005.
- Consultar o estágio 1 é chamar `IsInvulnerable` uma vez por acerto; a consulta não muda estado (ADR-009).
- Um acerto encerrado por invencibilidade ainda conta como consumido pelo `golpe_id` (ADR-001 item 2, "inclusive para invencíveis"); a memória de consumidos do 15 é da story 015.
- O resultado `invencivel` ainda é publicado em `HitResolved` (story 020), para HUD, IA e Debug.

---

## Out of Scope

- Story 004: pulos por flag
- Story 005: parry
- A janela de invencibilidade em si: épico frame-data

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitStageFlowTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/Fakes/FakeActionArbiter.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: invencível encerra o acerto
  - Given: `IActionArbiter` falso com `IsInvulnerable(alvo)` = verdadeiro, estágios 2, 4, 5 e 6 falsos que contam chamadas e `IResourceWriter` falso que grava escritas
  - When: o lote resolve um acerto nesse alvo
  - Then: `IsInvulnerable` é chamado exatamente uma vez; os estágios 2, 4, 5 e 6 têm zero chamadas; nenhum `Alter` é gravado (vida inalterada); o `HitResult` tem `Invulnerable` verdadeiro e dano final 0
  - Edge cases: com `IsInvulnerable` falso para o mesmo pacote, o 2, o 4 e o 6 são chamados (controle do teste); dois acertos no lote, só um alvo invencível: o outro resolve normalmente; a consulta não muda estado do falso (ADR-009)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitStageFlowTests.cs`: must exist and pass

**Status**: [x] EditMode 535/535 — production/qa/evidence/sprint-008-editmode.xml

---

## Dependencies

- Depends on: `production/epics/dano/story-002-ordem-deterministica-do-lote.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`IActionArbiter`)
- Unlocks: `production/epics/dano/story-004-flags-pulam-estagios.md`, `production/epics/dano/story-005-parry-sem-dano-com-postura-no-atacante.md`, `production/epics/dano/story-006-composicao-dos-estagios.md`, `production/epics/dano/story-007-excecao-dentro-de-estagio.md`, `production/epics/dano/story-008-f1-dano-base.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: InvulnerableStageTests 4/4: alvo invencível não chama os estágios 2 a 6, resultado com Invulnerable e dano 0; uma consulta por acerto; alvo vulnerável segue a ordem; um invencível não interrompe o resto do lote passing
**Test Evidence**: `production/qa/evidence/sprint-008-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 535/535.

## Calls beyond the design

- HitBatchResolver recebe IActionArbiter no construtor (estágio 1, só leitura); HitOrderTests passa um FakeArbiter
- Vida não muda por construção: o lote ainda não escreve recurso (estágio 6 real é de stories seguintes)
