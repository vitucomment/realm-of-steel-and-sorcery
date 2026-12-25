# Story 019: Sem texto em inglês, o nome aparece em pt-BR; sem pt-BR, a validação já avisou e o build de desenvolvimento mostra [chave]

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 17; regra 1 `chave_nome`; regra 7 avisos; Edge Cases "Localização")
**Requirement**: `TR-catalogo-005`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-013: UI de runtime: HUD, telas de sistema e inventário (§8 Localização), com ADR-004 para o contrato comum
**ADR Decision Summary**: Textos pelo sistema de localização embutido do 6.7 (tabela `Conteudo` com chaves = `chave_nome`), locale base pt-BR, outros locales com `FallbackCode = pt-BR`, provedor `ReferencedAssetProvider`; sem pt-BR, `[chave]`; o validador de localização, registrado como `IDefinitionValidator`, avisa (não bloqueia) quando a `chave_nome` não tem texto pt-BR.
**ADR Version**: ADR-013 2026-12-25; ADR-004 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Módulo embutido `com.unity.modules.localizationruntime` 1.0.0, namespace `Unity.Localization` (pós-corte). Fallback en → pt-BR e consulta síncrona com `ReferencedAssetProvider` confirmados no spike (`production/qa/evidence/spike-adr013-2026-12-25.md`, item 7+15). Marca de pré-carga e fallback só por `SerializedObject` (sem API pública). O pacote `com.unity.localization` 2.0.0 **nunca** é adicionado (ADR-013 diretriz 13). `Unity.Localization` só é permitido nos asmdefs de UI do ADR-013 (matriz de assemblies).

**Control Manifest Rules (this layer)**:
- Required: campos de definição privados serializados, com getters (`chave_nome`)
- Forbidden (ADR-013): definição guardando texto exibido; `Unity.Localization` referenciado fora dos asmdefs de UI

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [ ] **GIVEN** uma definição cuja `chave_nome` não tem texto em inglês, **WHEN** o idioma ativo é inglês, **THEN** o nome aparece em pt-BR. **GIVEN** que nem pt-BR existe, **THEN** a validação já tinha emitido o aviso e o build de desenvolvimento mostra `[chave]` (AC 17)

---

## Implementation Notes

*Do ADR-013 §8 e ADR-004 §6:*

- Divisão de dono: o catálogo entrega `chave_nome` no contrato comum (story 001) e a regra de aviso no relatório de validação; o `ITextLocalizer` (em `Realm.Presentation.Ui`, ADR-013) faz a cadeia de fallback e o `[chave]`. Como `Realm.Foundation.Catalog` não pode referenciar `Unity.Localization`, o validador de localização mora no assembly de Editor da UI (`Realm.Presentation.Ui.Editor`) como `IDefinitionValidator<Definition>`, descoberto pelo `ContentValidator` por `TypeCache`.
- O aviso de "chave sem texto pt-BR na tabela `Conteudo`" é **aviso**, nunca erro (GDD regra 7).
- Teste de integração: uma definição de teste com `chave_nome` presente só em pt-BR, locale ativo `en` com `FallbackCode = pt-BR` → o localizador devolve o texto pt-BR; uma segunda chave ausente nos dois → o relatório de validação contém o aviso e o localizador devolve `[chave]` em build de desenvolvimento.
- O `idioma_base` do `CatalogConfig` (GDD Tuning Knobs) e o `FallbackCode` do `LocalizationSettings` (ADR-013) dizem a mesma coisa em dois lugares. Decisão do Igris (2026-12-25): o `FallbackCode` do ADR-013 é a fonte única; o knob `idioma_base` só documenta e não é lido pelo localizador.
- Comportamento em release sem pt-BR: o ADR-013 usa o mesmo `[chave]` e registra a pergunta; não teste release.

---

## Out of Scope

- Épico de UI de runtime `ui-base` / `Realm.Presentation.Ui` (ADR-013; decisão 18 do lote do TD: criar com `/create-epics layer: presentation` e `/create-stories` antes desta story): `ITextLocalizer`, tabelas `Conteudo`/`UI`/`Sistema`, locale de teste `pt-BR-x-30`
- Troca de locale em jogo (VS)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Presentation/Ui/Editor/ContentNameKeyValidator.cs` (validador de localização, assembly do dono da UI)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Presentation/Ui/ContentNameLocalizationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: nome localizado com fallback para pt-BR e `[chave]` sem pt-BR
  - Given: tabela `Conteudo` de teste com `teste.nome_a` só em pt-BR ("Espada de teste"); locale ativo `en`; `FallbackCode` do `LocalizationSettings` = pt-BR (fonte única do idioma base, ADR-013)
  - When: o `ITextLocalizer` pede o texto da `chave_nome` `teste.nome_a`
  - Then: devolve "Espada de teste"
  - Given: uma definição de teste com `chave_nome` `teste.nome_b`, ausente em `en` e em pt-BR
  - When: a validação roda e, depois, o localizador pede `teste.nome_b` em desenvolvimento
  - Then: o relatório de validação tem um Aviso (não Erro) com a chave e o caminho da definição; o localizador devolve `[teste.nome_b]`
  - Edge cases: chave presente em `en` devolve o texto em inglês (sem fallback); `chave_nome` vazia gera Aviso; o `ContentValidator` descobre o `ContentNameKeyValidator` do assembly de UI por `TypeCache` sem o Catalog referenciar `Unity.Localization`; o teste confere que o `FallbackCode` é pt-BR (o knob `idioma_base` do `CatalogConfig` só documenta e não é lido pelo localizador); release sem pt-BR não é testado aqui

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Presentation/Ui/ContentNameLocalizationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-001-consulta-por-id-com-contrato-comum.md`, `production/epics/catalogo/story-008-validacao-id-duplicado.md`; `ITextLocalizer` e asmdefs `Realm.Presentation.Ui`/`.Editor` do épico `ui-base` (ADR-013; criado por `/create-epics layer: presentation`, com stories geradas antes desta, decisão 18 do lote do TD)
- Unlocks: None
