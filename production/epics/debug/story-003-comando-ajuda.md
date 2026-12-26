# Story 003: `ajuda` lista os comandos registrados com a ajuda de cada um, e `ajuda <comando>` mostra a ajuda daquele comando

> **Epic**: Debug e balanceamento
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 3, comando `ajuda [comando]`)
**Requirement**: `TR-debug-???` (nenhum TR cobre os comandos do console)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5, `AddCommand(name, help, handler)`)
**ADR Decision Summary**: Cada comando entra no registro com nome e texto de ajuda; o núcleo deriva a ajuda do próprio registro, sem lista paralela.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: serviço C# puro, testável em EditMode
- Forbidden: estado estático
- Guardrail: nenhuma alocação com o console fechado

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 3), escopo desta story:*

- [x] `ajuda` lista todos os comandos registrados (núcleo e extensões) em ordem alfabética, cada um com a primeira linha da sua ajuda; `ajuda <comando>` mostra a ajuda completa daquele comando; `ajuda <inexistente>` responde "comando desconhecido: <nome>"

---

## Implementation Notes

- `ajuda` é registrado pelo próprio núcleo com `AddCommand`, como qualquer outro comando, e aparece na própria lista.
- A ajuda de um comando é o texto passado em `AddCommand`; a primeira linha é o resumo, o resto (uso, faixa dos argumentos) só aparece em `ajuda <comando>`.
- A lista reflete o registro no momento da chamada: uma extensão registrada depois do núcleo aparece sem passo extra.
- `ajuda` não depende do estado de jogo (roda em Derrota e Carregando; ver story 013).

---

## Out of Scope

- Story 018: autocompletar por Tab (usa o mesmo registro)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Console/HelpCommand.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/HelpCommandTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `ajuda`, `ajuda <comando>` e `ajuda <inexistente>`
  - Given: o núcleo instalado e comandos `zeta` ("Resumo Z\nUso: zeta <n>") e `alfa` ("Resumo A") registrados nessa ordem
  - When: `ajuda` é executado
  - Then: a resposta lista `ajuda`, `alfa` e `zeta` em ordem alfabética, cada um com só a primeira linha da ajuda ("Uso: zeta <n>" não aparece)
  - When: `ajuda zeta`
  - Then: a resposta contém a ajuda completa, incluindo "Uso: zeta <n>"
  - When: `ajuda nada`
  - Then: a resposta é "comando desconhecido: nada"
  - Edge cases: comando registrado depois da primeira chamada aparece na segunda `ajuda`; `ajuda ZETA` encontra `zeta`; ajuda vazia lista o nome sem resumo e sem erro; `ajuda` roda com o estado em Derrota e em Carregando

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/HelpCommandTests.cs`: must exist and pass

**Status**: [x] EditMode 520/520 — production/qa/evidence/sprint-008-editmode.xml

---

## Dependencies

- Depends on: `production/epics/debug/story-002-registro-e-execucao-de-comandos.md`
- Unlocks: `production/epics/debug/story-017-build-final-sem-debug.md`, `production/epics/debug/story-018-interface-do-console.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: HelpCommandTests 4/4 e DevToolsInstallerTests: ajuda lista em ordem alfabética com a primeira linha, ajuda <comando> mostra a ajuda completa, inexistente responde comando desconhecido, extensão registrada depois aparece passing
**Test Evidence**: `production/qa/evidence/sprint-008-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 520/520.

## Calls beyond the design

- HelpCommand registrado pelo DevToolsInstaller no núcleo; formato 'nome — resumo' por linha
