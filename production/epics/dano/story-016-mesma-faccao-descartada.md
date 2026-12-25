# Story 016: Quando um inimigo acerta outro inimigo da mesma facção, o acerto é descartado

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 12; Core Rules, regra 4 "Facções"; Detailed Design, tensão 3)
**Requirement**: `TR-dano-???` — nenhum TR do registro cobre facções
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (Decisão: só o resolvedor aplica o pipeline), com ADR-010 §5 ("Facção … são regras do Ataque")
**ADR Decision Summary**: O ADR-010 põe o filtro de facção no Ataque, na geração dos pacotes; o GDD 15 regra 4 manda o 15 descartar acertos da mesma facção. Esta story implementa o descarte no 15 como defesa em profundidade, igual à regra 3.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: só o resolvedor aplica o pipeline
- Global: facção vem de dados do arquétipo, nunca fixa no código

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 12:*

- [ ] **GIVEN** dois inimigos da mesma facção, **WHEN** um pacote de um contra o outro chega ao lote, **THEN** o acerto é descartado antes do estágio 1 com um diagnóstico (indica defeito no Ataque): nenhum estágio é chamado, nenhum `HitResolved` sai, e um pacote do mesmo atacante contra o jogador (outra facção) resolve; pacotes de ambiente (slot 0) nunca são descartados por facção

---

## Implementation Notes

- Fonte única de facção (ADR-010 §5; ADR-001 Contratos; emenda 2026-12-25): `FactionId` (Shared) e `IFactionQuery { FactionId GetFaction(ActorId actor); }` (Abstractions), implementado pelo registro de atores (`Realm.Foundation.Actors`), que guarda a facção por slot a partir do `SpawnRequest`. Slot 0 (ambiente) é `Neutral` e acerta todos. O filtro principal é do Ataque (12), que não gera o pacote; o 15 mantém o descarte da regra 4 como defesa em profundidade, **com diagnóstico** (indica defeito no 12). Nos testes, uma `IFactionQuery` falsa.
- A exceção futura `fogo_amigo` (Magia 22, VS) fica fora; deixar o ponto de extensão como flag de pacote não lida.

---

## Out of Scope

- `fogo_amigo` (VS)
- O filtro na geração dos pacotes: épico Ataque (12)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/FactionFilterTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: mesma facção descartada
  - Given: dois inimigos (slots 2 e 3) da mesma facção e o jogador (slot 1) de outra, pela `IFactionQuery` falsa
  - When: chegam ao lote um pacote 2 → 3 e um pacote 2 → 1
  - Then: o 2 → 3 não chama estágio nenhum (nem o 1), não publica `HitResolved` e gera um diagnóstico no `IDiagnosticSink` falso; o 2 → 1 resolve e publica
  - Edge cases: pacote ambiental (slot 0) contra o slot 3 resolve (slot 0 é `Neutral` e acerta todos); a flag futura `fogo_amigo` não é lida
  - Facção: `IFactionQuery` injetada (falsa nos testes); o filtro principal é do Ataque (ADR-010) e o descarte do 15 é defesa em profundidade, com diagnóstico

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/FactionFilterTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-002-ordem-deterministica-do-lote.md`, `production/epics/atores/story-013-populacao-inicial-na-ordem-da-lista.md` (o `SpawnRequest` leva a facção)
- Unlocks: —
