# Story 014: `recarregar` com uma definição inválida não muda o catálogo e o erro aparece no console

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 7; Edge Case "recarregar falha na validação"; Acceptance Criterion 6)
**Requirement**: `TR-debug-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables (§5 e §6)
**ADR Decision Summary**: O catálogo candidato passa pela mesma validação do build (`ContentValidator`); com erro, a versão ativa é mantida e os erros são listados.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Risco herdado do ADR-004. As cópias do candidato recusado também são destruídas (`Object.Destroy`), para não vazar.

**Control Manifest Rules (this layer)**:
- Required: validação bloqueia; recarga só entre passos e só no Editor ou build de desenvolvimento
- Forbidden: setter público em definição
- Guardrail: nenhum

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (critério 6), escopo desta story:*

- [ ] `recarregar` com uma definição inválida não muda o catálogo (`IContentCatalog.Version` e as consultas ficam iguais às de antes) e o console lista cada erro de validação com o ID e o campo

---

## Implementation Notes

- Mesmo comando da story 009; aqui só o ramo de falha e a formatação dos erros (um por linha, severidade erro). Avisos da validação aparecem como aviso e não impedem a publicação.
- A lista de erros vem do resultado da recarga do catálogo (épico `catalogo`); o núcleo não revalida nada.
- Uma segunda recarga depois de corrigir o arquivo publica normalmente (coberto pela story 009).

---

## Out of Scope

- Story 009: recarga válida
- Épico `catalogo`: regras de validação

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Commands/ReloadCommand.cs` (ramo de falha)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/ReloadCommandInvalidTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: recarga inválida não muda o catálogo
  - Given: catálogo de teste publicado com `Version = v` e uma definição D lida antes; a fonte da recarga traz D com um campo inválido e uma definição E com outro erro
  - When: `recarregar`
  - Then: `Version == v`; a consulta de D devolve os valores de antes; o console lista 2 linhas de severidade erro, cada uma com o ID e o campo
  - Edge cases: um aviso de validação junto de definições válidas aparece como aviso e a recarga publica (`v + 1`); recarga com erro seguida de recarga corrigida publica normalmente

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/ReloadCommandInvalidTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-009-recarregar-valido.md`; épico `catalogo` (`production/epics/catalogo/EPIC.md`, stories a criar: validação do candidato)
- Unlocks: None
