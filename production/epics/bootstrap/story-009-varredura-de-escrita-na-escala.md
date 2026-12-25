# Story 009: Um teste de varredura não encontra escrita direta na escala de tempo da engine fora do Bootstrap

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: `Time.timeScale` fica sempre em 1 e nenhum sistema escreve nele nem em `Time.fixedDeltaTime`; a escala é do `GameClock`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Teste EditMode que lê os `.cs` de `Assets/Game/` como texto. É exceção declarada à regra "unit test sem I/O de arquivo": o objeto do teste é o próprio código-fonte.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca alterar `Time.timeScale` nem `Time.fixedDeltaTime` [engine_timescale_write]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 17:*

- [ ] **GIVEN** um sistema qualquer, **WHEN** ele tenta mudar a escala de tempo da engine por fora do Bootstrap, **THEN** um teste de varredura do código não encontra nenhuma escrita direta fora do Bootstrap

---

## Implementation Notes

*Do ADR-003 Implementation Guidelines:*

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

- **AC-1**: varredura de escritas em `Time.timeScale`
  - Given: todos os `.cs` sob `Assets/Game/`, excluído `Assets/Game/Foundation/Bootstrap/`
  - When: o teste varre por escrita (`Time.timeScale =`, `+=`, `-=`, `*=`, `/=`, com espaços variáveis e `UnityEngine.Time.timeScale`)
  - Then: zero ocorrências; a mensagem de falha lista arquivo e linha
  - Given: o controle positivo `TimeScaleWriteSample.txt` com escritas conhecidas
  - Then: o mesmo varredor encontra todas elas (o teste falha se o varredor não pegar o exemplo)
  - Edge cases: leitura (`var s = Time.timeScale;`, `== Time.timeScale`) não conta; escrita em comentário ou string não conta; `Time.fixedDeltaTime =` também é escrita proibida se o ADR-003 a reservar ao Bootstrap (confirmar com o programador antes de incluir)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/TimeScaleWriteScanTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`
- Unlocks: nenhuma story deste épico diretamente
