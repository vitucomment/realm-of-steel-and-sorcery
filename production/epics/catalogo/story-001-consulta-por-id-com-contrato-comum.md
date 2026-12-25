# Story 001: Consulta por ID no catálogo Pronto devolve a definição com o contrato comum preenchido

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: L
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 7; regras 1, 4, 5 e 8)
**Requirement**: `TR-catalogo-001`, `TR-catalogo-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: Um ScriptableObject por definição, serializado como texto, com tipos registrados pelos donos; um `CatalogManifest` gerado no Editor lista as definições e é lido pelo Bootstrap por referência direta; o `ContentCatalog` monta no boot `id → DefHandle`, um array indexado pelo handle e listas por tipo e tag.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `ScriptableObject`, `ScriptableObject.CreateInstance` e `Object.Instantiate` são anteriores ao corte e não foram reverificados para 6.7 na referência local. Esta story não usa Addressables nem `IPreprocessBuildWithReport` (os dois itens HIGH do ADR ficam nas stories 013 e 020). Asset Serialization: Force Text (ADR-004 §1, Migration Plan).

**Control Manifest Rules (this layer)**:
- Required: toda definição herda de `Definition`, fica em `Assets/Content/Definitions/<tipo>/` e tem o prefixo do tipo registrado
- Required: campos de definição são privados serializados, com getters
- Required: configuração do catálogo lida por referência direta, fora do catálogo
- Forbidden: setter público ou método que altere definição em jogo; JSON/YAML próprio, tabela única ou planilha como formato
- Guardrail: montagem única no boot dentro da F2 do GDD 6; consulta O(1)

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [x] **GIVEN** o catálogo Pronto, **WHEN** se consulta `item.espada_longa_ferro`, **THEN** volta a definição com todos os campos do contrato comum preenchidos (`id`, `tipo`, `chave_nome`, `tags`, `versao_dados`) (AC 7)

---

## Implementation Notes

*Do ADR-004 §1, §3, §4, §5 e Implementation Guidelines:*

- Asmdef `Realm.Foundation.Catalog` em `Assets/Game/Foundation/Catalog/`, gerado pelo template da story 009 do épico `estrutura`, com referências `Realm.Shared` e `Realm.Foundation.Abstractions` (linha nova em `tools/ci/assembly-matrix.json`, story 007 do `estrutura`). `DefHandle` já existe em `Realm.Shared` (story 001 do `estrutura`); não o redeclare.
- `Definition : ScriptableObject` abstrata com o contrato comum: `id`, `tipo`, `chave_nome`, `tags` (lista de `DefinitionRef` para `tag.*`), `versao_dados`. Campos `[SerializeField] private`, só getters. `tags` exposta como `ReadOnlyCollection` sobre cópia privada (ADR-004 §5c), nunca array ou `List<T>`.
- `DefinitionRef`: ID textual serializável, validado depois (story 011). Uma definição nunca guarda campo do tipo `Definition`.
- `DefinitionTypeAttribute(prefix, owner)` declarado aqui; a tabela prefixo → tipo vem pronta no manifesto (gerada no Editor por `TypeCache`, story 008), nunca por reflexão no boot.
- `CatalogManifest : ScriptableObject` com a lista de definições, a tabela prefixo → tipo, a lista de apelidos e a de aposentados. Nesta story ele pode ser montado à mão no teste; o gerador de Editor vem com a validação (story 008).
- `CatalogConfig : ScriptableObject` (lido por referência direta) com os knobs do GDD: `teto_mem_catalogo` 64 MB, `meta_t_catalogo` 1,0 s, `teto_consultas_quadro` 0,1 ms, `tamanho_max_id` 64, `idioma_base` pt-BR (só documental: a fonte única é o `FallbackCode` do ADR-013, ver story 019). `max_cadeia_apelidos` = 8 é constante, não knob.
- `IContentCatalog` com a assinatura do ADR-004 (Key Interfaces). `ContentCatalog.Build(manifest, config)` monta `Dictionary<string, DefHandle>` (capacidade pré-dimensionada), o array por handle (handle 0 = inválido) e passa ao estado Pronto. No Editor, o catálogo ativo usa cópias (`ScriptableObject.Instantiate`) feitas no boot (ADR-004 §5); no build final, os originais.
- Estados nesta story: Não iniciado → Pronto. Falhou entra na story 018; o comportamento de Não iniciado, na 005.
- Ativar **Asset Serialization: Force Text** no projeto `realm-of-steel-and-sorcery/` (ADR-004, Migration Plan) e criar `Assets/Content/Definitions/`.

---

## Out of Scope

- Story 002: listas por tipo e por tag
- Story 003: resolução de apelidos
- Story 004: ID ausente; Story 005: consulta antes do boot
- Story 006: `IDataCatalog<T>` (padrão Authoring)
- Story 008: gerador do manifesto e validador

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Realm.Foundation.Catalog.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Definition.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/DefinitionRef.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/DefinitionTypeAttribute.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/CatalogManifest.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/CatalogConfig.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/IContentCatalog.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ContentCatalog.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/CatalogFixtures.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogLookupTests.cs`
- `realm-of-steel-and-sorcery/ProjectSettings/EditorSettings.asset` (Force Text)
- `tools/ci/assembly-matrix.json` (linha de `Realm.Foundation.Catalog`)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: consulta por ID devolve a definição com o contrato comum preenchido
  - Given: um `CatalogManifest` montado pela fábrica de `CatalogFixtures` com `item.espada_longa_ferro` (tipo `item`, `chave_nome` `item.espada_longa_ferro.nome`, tags [`tag.arma.espada`], `versao_dados` 1) e mais uma definição qualquer; `ContentCatalog.Build(manifest, config)` executado
  - When: `Resolve("item.espada_longa_ferro", "teste")` e depois `Get<ItemDefTeste>(handle)`
  - Then: estado `Ready`; handle `IsValid`; a definição devolvida tem `id`, `tipo`, `chave_nome`, `tags` e `versao_dados` iguais aos valores da fábrica (igualdade, não só "não nulo"); `TryGet<ItemDefTeste>("item.espada_longa_ferro", out def, "teste")` devolve `true` e a mesma definição
  - Edge cases: `tags` é `ReadOnlyCollection` (cast para `IList` e `Add` lança `NotSupportedException`); handle 0 nunca é atribuído a uma definição; no Editor a definição devolvida é uma cópia (`!ReferenceEquals` com o asset do manifesto) com os mesmos valores; dois `Build` sobre o mesmo manifesto dão o mesmo handle para o mesmo ID; `Get` não aloca (`Is.Not.AllocatingGCMemory()`); o asmdef de teste referencia só o que a matriz de assemblies permite

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogLookupTests.cs`: must exist and pass

**Status**: [x] EditMode 191/191 — production/qa/evidence/sprint-001-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md`, `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`, `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`
- Unlocks: `production/epics/catalogo/story-002-consulta-por-tipo-e-tag.md`, `production/epics/catalogo/story-003-resolucao-de-apelido.md`, `production/epics/catalogo/story-004-id-ausente-sem-excecao.md`, `production/epics/catalogo/story-005-consulta-antes-do-boot.md`, `production/epics/catalogo/story-006-data-catalog-padrao-authoring.md`, `production/epics/catalogo/story-007-alteracao-em-jogo-recusada.md`, `production/epics/catalogo/story-008-validacao-id-duplicado.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-001-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado. Revisão de engine pelo implementador, com revisão independente de código e QA.

## Calls beyond the design

- Force Text já ativo. Índices por tipo e tag ficam para catalogo-002. O dono do contexto deve chamar Dispose para destruir as cópias do Editor.
