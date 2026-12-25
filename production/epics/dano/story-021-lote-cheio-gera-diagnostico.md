# Story 021: Um pacote submetido com o lote cheio gera HitBatchFull no IDiagnosticSink, os pacotes dentro da capacidade resolvem e o excedente nunca chega ao passo seguinte

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Formulas, F4; Core Rules, regra 3 — sem critério de aceite próprio no GDD)
**Requirement**: `TR-dano-004` ("com diagnóstico de lote cheio")
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (seção "Capacidade do lote"; Validation Criteria)
**ADR Decision Summary**: A capacidade do lote é calculada na composição (janelas `golpe` ativas máximas × alvos máximos, dos dados da arena); transbordo é defeito de dados: assert em desenvolvimento e `DiagnosticCode.HitBatchFull` pelo `IDiagnosticSink`; o excedente nunca passa ao passo seguinte.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. Como na story 007, o assert é uma política injetada (o módulo não tem engine).

**Control Manifest Rules (this layer)**:
- Required: transbordo do lote: assert em desenvolvimento e `DiagnosticCode.HitBatchFull` pelo `IDiagnosticSink`
- Required: capacidade = janelas `golpe` ativas máximas × alvos máximos, provada pelo validador
- Forbidden: nunca levar um pacote excedente para o passo seguinte [hit_packet_carried_to_next_step]

---

## Acceptance Criteria

*Do ADR-001 "Capacidade do lote" e Validation Criteria:*

- [ ] **GIVEN** um resolvedor com capacidade 4 e a política de build final, **WHEN** 5 pacotes são submetidos no mesmo passo, **THEN** um `HitBatchFull` é reportado com o atacante do pacote recusado, os 4 primeiros resolvem e, no passo seguinte sem novos pacotes, nenhum acerto resolve; na política de desenvolvimento, o quinto `Submit` falha o assert

---

## Implementation Notes

- "Preservar os contatos" (ADR-001, linha 21) quer dizer que nenhum pacote dentro da capacidade é descartado; o excedente é perdido com diagnóstico.
- Qual pacote é recusado: o que chega quando o array está cheio (ordem de chegada, não de resolução). Isso é aceitável porque transbordo é defeito de dados; documentar.
- A prova de que a capacidade dos dados da arena cabe é do validador de dados (ADR-004); aqui só a capacidade como parâmetro do construtor. Os canais do 15 usam a mesma capacidade (story 020).

---

## Out of Scope

- A regra de validação da capacidade nos dados da arena: épico catálogo / conteúdo do Nível 0

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitBatchCapacityTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: lote cheio gera diagnóstico
  - Given: resolvedor com capacidade 4 e política de build final, `IDiagnosticSink` falso
  - When: 5 pacotes distintos são submetidos no mesmo passo e o lote resolve
  - Then: um `Report(HitBatchFull, atacante do quinto pacote, …)`; os 4 primeiros (ordem de chegada) resolvem; no passo seguinte, sem novos pacotes, nenhum estágio é chamado e nada é publicado
  - Given: a política de desenvolvimento
  - When: o quinto `Submit`
  - Then: falha o assert (`Assert.Throws` da exceção de assert da política)
  - Edge cases: exatamente 4 pacotes não gera diagnóstico; 6 pacotes geram dois diagnósticos; o array não cresce (nenhuma alocação no `Submit` excedente)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitBatchCapacityTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-002-ordem-deterministica-do-lote.md`
- Unlocks: `production/epics/dano/story-024-orcamento-de-20-acertos-no-player.md`
