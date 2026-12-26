# Story 007: Em build de desenvolvimento, alterar um campo de definição em tempo de jogo é recusado com erro no log

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 12; regra 4; Edge Cases "Em tempo de jogo")
**Requirement**: `TR-catalogo-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: Coleções expostas como `ReadOnlyCollection<T>`; em build de desenvolvimento o catálogo guarda um hash do conteúdo serializado de cada definição ao montar, e a divergência leva à restauração a partir da cópia de referência e a um erro no log com ID e campo (§5c).
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: O hash do conteúdo serializado e a restauração dependem de serialização de `ScriptableObject` (`JsonUtility.ToJson`/`FromJsonOverwrite` ou `EditorJsonUtility`, a escolher na implementação), não reverificada no 6.7. Em release não há verificação (`#if DEVELOPMENT_BUILD || UNITY_EDITOR`).

**Control Manifest Rules (this layer)**:
- Required: campos de definição são privados serializados, com getters
- Forbidden: setter público ou método que altere definição em jogo
- Guardrail: ferramentas de desenvolvimento com custo zero no build final

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [x] **GIVEN** um build de desenvolvimento, **WHEN** um sistema tenta alterar um campo de uma definição em tempo de jogo, **THEN** a alteração é recusada e há erro no log (AC 12)

---

## Implementation Notes

*Do ADR-004 §5c e Validation Criteria:*

- Três camadas: (1) sem setter público (compilador); (2) coleções como `ReadOnlyCollection<T>` sobre cópia privada; (3) em desenvolvimento, hash por definição ao montar e método `VerifyIntegrity()` (ou equivalente) que compara, restaura a definição a partir da cópia de referência e registra erro com ID e campo.
- "Recusada" no GDD = restaurada pelo ADR: o valor alterado não sobrevive à verificação. O teste altera um campo por reflexão (o único jeito, já que não há setter), chama a verificação e confere valor restaurado + `LogAssert.Expect(LogType.Error, ...)` com o ID.
- Quem agenda a verificação a cada recarga e a cada `intervalo_hash` (2 s de tempo real, em lotes) é o Debug (56): story 022. Aqui só o método e o estado de referência.
- O código de hash e restauração fica atrás de `DEVELOPMENT_BUILD || UNITY_EDITOR`; no build final não existe.
- O ADR-004 Validation Criteria pede este caso em PlayMode (desenvolvimento). O núcleo é testável em EditMode; se a implementação precisar de Play Mode, mova o teste para `Assets/Tests/PlayMode/Catalog/` e registre o desvio.

---

## Out of Scope

- Story 022: agendamento da verificação pelo Debug e exibição na tela
- Story 021: recarga

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ContentCatalog.cs` (hash e `VerifyIntegrity`)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/DefinitionIntegrity.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/DefinitionIntegrityTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: alteração em jogo é recusada (restaurada pela cópia de referência) com erro no log
  - Given: catálogo Pronto em Editor/desenvolvimento com `item.espada_longa_ferro` (`versao_dados` 1) e hash de referência gravado na montagem
  - When: o teste muda `versao_dados` para 2 por reflexão no campo privado e chama `VerifyIntegrity()`
  - Then: o valor volta a 1; `LogAssert.Expect(LogType.Error, new Regex("item\\.espada_longa_ferro.*versao_dados"))` (ID e campo)
  - Edge cases: sem alteração, `VerifyIntegrity()` não registra nada; alteração em coleção (`tags`, por reflexão na lista privada) também é restaurada; duas definições alteradas geram dois erros; o tipo público não tem setter (verificação por reflexão: nenhuma propriedade pública de `Definition` com `set` público); o código de verificação está atrás de `DEVELOPMENT_BUILD || UNITY_EDITOR` (revisão de código)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/DefinitionIntegrityTests.cs`: must exist and pass

**Status**: [x] EditMode 400/400 — production/qa/evidence/sprint-006-editmode.xml

---

## Dependencies

- Depends on: `production/epics/catalogo/story-001-consulta-por-id-com-contrato-comum.md`
- Unlocks: `production/epics/catalogo/story-022-devtools-do-catalogo.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-006-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 400/400.

## Calls beyond the design

- DefinitionIntegrity guarda na montagem o JSON (JsonUtility) e o hash de cada definição de runtime; ContentCatalog.VerifyIntegrity() compara, restaura com FromJsonOverwrite, descarta o cache de Tags e registra erro com ID e os campos de primeiro nível que mudaram. Tudo atrás de DEVELOPMENT_BUILD || UNITY_EDITOR.
- Núcleo em EditMode (não precisou de Play Mode). O agendamento a cada intervalo_hash fica com a catalogo-022 (Debug).
