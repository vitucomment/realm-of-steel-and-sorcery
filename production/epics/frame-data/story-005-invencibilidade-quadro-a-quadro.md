# Story 005: Numa esquiva com invencibilidade [2, 18], "invencível?" responde não no 1, sim do 2 ao 18 e não no 19

> **Epic**: Frame data e arbitragem
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 1; regras 4 e 9; F1)
**Requirement**: `TR-framedata-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§5 e §7)
**ADR Decision Summary**: `IsWindowActive(actor, tipo)` aplica a F1 (`inicio ≤ quadro_ref ≤ fim`) a `curFrame`; `IsInvulnerable` usa o intervalo `(prevFrame, curFrame]`; as consultas não têm efeito colateral.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; relógio falso avançado de 1 em 1 quadro.

**Control Manifest Rules (this layer)**:
- Required: defesa e invencibilidade avaliadas pelo intervalo `(prevFrame, curFrame]`
- Forbidden: nunca deixar as consultas de `IActionArbiter` mudarem estado

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 1 (F1):*

- [x] **GIVEN** uma esquiva com invencibilidade [2, 18], **WHEN** avançada quadro a quadro, **THEN** "invencível?" (`IsInvulnerable`) responde não no 1, sim do 2 ao 18 e não no 19

---

## Implementation Notes

*Do ADR-009 §5 e §7:*

- Busca de janela por tipo no array ordenado por início da ficha (story 001); sem alocação.
- Avançando de 1 em 1, `(prevFrame, curFrame]` contém só `curFrame`, então o resultado coincide com a F1; a queda de quadros é a story 006.
- `IsWindowActive(actor, WindowKind.Invencibilidade)` responde pela F1 no mesmo cenário; o teste confere os dois.

---

## Out of Scope

- Story 006: intervalo com quadros pulados
- Integração com o estágio 1 do pipeline do Dano (critério 10 do GDD, épico `dano`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/FrameDataArbiter.Queries.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/WindowQueryTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F1 da invencibilidade [2, 18]
  - Given: uma esquiva de teste com janela `invencibilidade` [2, 18] e relógio falso avançando 1 quadro por passo a partir da troca de ação
  - When: o ator passa pelos quadros 0 a 20
  - Then: `IsInvulnerable` é falso em 0 e 1, verdadeiro de 2 a 18 inclusive e falso em 19 e 20 (`[TestCase]` por quadro ou um laço com mensagem do quadro)
  - Then: `IsWindowActive(ator, WindowKind.Invencibilidade)` dá o mesmo resultado nos mesmos quadros
  - Edge cases: ação sem janela de invencibilidade → falso em todos os quadros; ator em Livre → falso; consulta repetida no mesmo passo não muda o resultado nem aloca

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/WindowQueryTests.cs`: must exist and pass

**Status**: [x] EditMode 582/582 — production/qa/evidence/sprint-009-editmode.xml

---

## Dependencies

- Depends on: `production/epics/frame-data/story-003-quadros-do-relogio-apos-o-tick.md`
- Unlocks: `production/epics/frame-data/story-006-avaliacao-por-intervalo-na-queda-de-quadros.md`, `production/epics/frame-data/story-007-janela-continua-no-hit-stop.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: ArbiterWindowTests: esquiva com invencibilidade [2, 18] avançada quadro a quadro responde não no 1, sim do 2 ao 18 e não no 19, em IsInvulnerable e IsWindowActive passing
**Test Evidence**: `production/qa/evidence/sprint-009-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 582/582.

## Calls beyond the design

- IActionSheetTable injetada no FrameDataArbiter; FakeSheetTable monta as fichas com o FrameSheetBuilder real
