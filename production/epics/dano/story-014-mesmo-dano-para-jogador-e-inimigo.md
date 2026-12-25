# Story 014: Jogador e inimigo com fichas idênticas trocando o mesmo golpe recebem danos idênticos

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 14; Core Rules, regra 14 "Genérico por ator")
**Requirement**: `TR-dano-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (Decisão; estágio 3)
**ADR Decision Summary**: Um único resolvedor aplica o mesmo pipeline e as mesmas fórmulas a qualquer ator, endereçado por `ActorId`; nenhum ramo depende de o alvo ser o jogador, exceto o `ReportDefeat` ao fechar o lote.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: o Dano (15) resolve um lote síncrono por passo; só o resolvedor aplica o pipeline

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 14:*

- [ ] **GIVEN** o jogador (slot 1) e um inimigo (slot 2) com atributos idênticos se acertando no mesmo passo com o mesmo golpe, **THEN** os dois `Alter` de vida têm o mesmo valor e os dois `HitResult` têm termos de F1 iguais

---

## Implementation Notes

- Teste de regressão contra qualquer `if (alvo é jogador)` no caminho do dano. A única diferença permitida é o `ReportDefeat` (story 018), fora deste teste (as vidas não zeram).
- Ambos os acertos resolvem (Edge Cases, "jogador e inimigo se acertam no mesmo passo").

---

## Out of Scope

- Story 018: morte simultânea

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageSymmetryTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: mesmo dano para jogador e inimigo
  - Given: jogador (slot 1) e inimigo (slot 2) com atributos idênticos no `IAttributeReader` falso, vidas altas (nenhum zera), dois pacotes do mesmo golpe no mesmo passo, um de cada lado
  - When: o lote resolve
  - Then: os dois `Alter` de vida têm o mesmo valor e os dois `HitResult` têm os mesmos termos de F1 e o mesmo dano final; ambos os acertos resolvem
  - Edge cases: o `IGameOutcomeSink` falso não é chamado; repetir com ponto fraco e com bloqueio nos dois lados mantém a igualdade; trocar a ordem de submissão não muda os valores

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageSymmetryTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-008-f1-dano-base.md`
- Unlocks: —
