# Story 009: Um teste de varredura não encontra escrita direta na escala de tempo da engine fora do Bootstrap

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: `Time.timeScale` fica sempre em 1 e nenhum sistema escreve nele nem em `Time.fixedDeltaTime`; a escala é do `GameClock`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Teste EditMode que lê os `.cs` de `Assets/Game/` como texto. É exceção declarada à regra "unit test sem I/O de arquivo": o objeto do teste é o próprio código-fonte.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca alterar `Time.timeScale` nem `Time.fixedDeltaTime` [engine_timescale_write]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 17:*

- [x] **GIVEN** um sistema qualquer, **WHEN** ele tenta mudar a escala de tempo da engine por fora do Bootstrap, **THEN** um teste de varredura do código não encontra nenhuma escrita direta em `Time.timeScale` fora do Bootstrap, nem nenhuma escrita em `Time.fixedDeltaTime` em lugar nenhum, inclusive no Bootstrap (decisão 17 do lote do TD)

---

## Implementation Notes

*Do ADR-003 Implementation Guidelines:*

- `Time.fixedDeltaTime` não é reservado a ninguém (ADR-003 §4, esclarecimento de 2026-12-25): nem o Bootstrap escreve; com `SimulationMode.Script` o valor não tem efeito e o do Project Settings fica como está. A varredura o inclui sem exceção.
- Padrões procurados: atribuição a `Time.timeScale` e a `Time.fixedDeltaTime` (com `=`, `+=`, `*=` etc.), também com `UnityEngine.Time.` qualificado.
- Como o próprio Bootstrap também não escreve (`Time.timeScale` fica em 1), a lista de exceções é vazia; se um dia houver a escrita de `1` na composição, ela é a única exceção, por caminho exato.
- O teste falha com arquivo e linha de cada ocorrência. Uma fixture com um `.cs` de exemplo (fora de `Assets/Game/`) prova que a varredura acha a escrita.
- Ordem com o `/code-review`: a varredura é a barreira automática; a revisão continua valendo para reflexão ou escrita indireta.

---

## Out of Scope

- Story 004: a escala própria do `GameClock`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/TimeScaleWriteScanTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/Bootstrap/TimeScaleWriteSample.txt`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: varredura de escritas em `Time.timeScale` e `Time.fixedDeltaTime`
  - Given: todos os `.cs` sob `Assets/Game/`, excluído `Assets/Game/Foundation/Bootstrap/`
  - When: o teste varre por escrita (`Time.timeScale =`, `+=`, `-=`, `*=`, `/=`, com espaços variáveis e `UnityEngine.Time.timeScale`)
  - Then: zero ocorrências; a mensagem de falha lista arquivo e linha
  - Given: o controle positivo `TimeScaleWriteSample.txt` com escritas conhecidas
  - Then: o mesmo varredor encontra todas elas (o teste falha se o varredor não pegar o exemplo)
  - Edge cases: leitura (`var s = Time.timeScale;`, `== Time.timeScale`) não conta; escrita em comentário ou string não conta; `Time.fixedDeltaTime =` (e `+=` etc.) também é escrita proibida e a varredura a inclui

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/TimeScaleWriteScanTests.cs`: must exist and pass

**Status**: [x] EditMode 305/305 — production/qa/evidence/sprint-004-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`
- Unlocks: nenhuma story deste épico diretamente

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-004-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 305/305.

## Calls beyond the design

- O varredor fica no assembly de testes e troca comentários, strings, strings verbatim e interpoladas e chars por espaços antes da regex. Strings interpoladas com strings aninhadas nas chaves podem confundir o varredor, mas só gerariam falso positivo, nunca falso negativo em código real.
- Escrita indireta (using static, reflexão) continua com o /code-review, como prevê a story.
