# Story 020: O conjunto de definições do MVP valida no build com esquemas válidos, e um prefixo de tipo desconhecido bloqueia o build

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: L
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 18, [Build]; regras 5, 6, 7 e 8)
**Requirement**: `TR-catalogo-001`, `TR-catalogo-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: Tipos registrados pelos donos com `DefinitionTypeAttribute` e `IDefinitionValidator<T>`; assets pesados por `AssetReferenceT<T>` do Addressables; build na ordem validação → manifesto → build de conteúdo Addressables → Player; prefixo desconhecido bloqueia (Validation Criteria).
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Verificações (1), (2), (5) e (6) do ADR-004: pacote Addressables instala e constrói no 6000.7.1f1 (versão fixada 2.10.4 pelo spike, citada no ADR-013 §8); definição com `AssetReferenceT<AnimationClip>` não carrega o clipe ao carregar o manifesto; build por Build Profile executa o pré-processamento; Content Directories (6.6) não interfere. Se o Addressables falhar, o ADR-004 admite referência direta só em assets do MVP como débito registrado.

**Control Manifest Rules (this layer)**:
- Required: referências a malha, textura, clipe, prefab ou áudio são `AssetReferenceT<T>`
- Required: todo build passa pelo `ContentValidator`, na ordem validação → manifesto → build de conteúdo Addressables → build do Player
- Forbidden: marcar definições como Addressable; referenciar asset pesado diretamente em cena ou definição; `Resources.Load` para conteúdo

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [ ] Validar `atributos.jogador.guerreiro` com `item.espada`, `golpes.espada`, `golpes.desarmado` e respectivas ações `acao.*`, um `chefe.*` ligado a `arquetipo.*`, ficha e `locomocao.*`, e eventos `vfx.*` e `som.*` de impacto. Todos devem resolver com esquemas válidos. Trocar o prefixo de um conjunto para um tipo desconhecido deve bloquear o build (AC 18)

---

## Implementation Notes

*Do ADR-004 §2, §6, Migration Plan e Implementation Guidelines:*

- Instalar o Addressables no `realm-of-steel-and-sorcery/` (Migration Plan do ADR-004) com "Build Addressables on Player Build" ligado ou passo equivalente no pré-build, completando a ordem da story 013. Registrar a versão instalada e o resultado das verificações (1), (2), (5) e (6) em `production/qa/evidence/catalogo-020-evidence.md`.
- Regra de validação nova (mitigação do ADR-004, Risks): campo serializado `UnityEngine.Object` pesado (malha, textura, clipe, prefab, áudio) que não seja `AssetReference` é erro.
- Os tipos e esquemas (`item`, `golpes`, `acao`, `chefe`, `arquetipo`, `atributos`, `locomocao`, `vfx`, `som`) são dos épicos donos (35, 12, 4/5, 21, 20, 58, 3, 10, 52). Esta story monta o conjunto do MVP em `Assets/Content/Definitions/` com as definições que esses épicos entregarem e prova o build ponta a ponta; ela fecha **depois** dos tipos donos existirem.
- Evidência no pipeline de build: build com o conjunto válido passa; o mesmo conjunto com o prefixo de `golpes.espada` trocado para um tipo não registrado falha antes do Player, com o erro no relatório.

---

## Out of Scope

- Épicos donos: subclasses de `Definition`, DTOs Authoring e `IDefinitionValidator<T>` de cada tipo
- Story 015: memória dos metadados

---

## Files

- `realm-of-steel-and-sorcery/Packages/manifest.json` (Addressables)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/HeavyAssetReferenceRule.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/CatalogPreprocessBuild.cs` (passo Addressables)
- `realm-of-steel-and-sorcery/Assets/Content/Definitions/<tipo>/*.asset` (conjunto do MVP, dos donos)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/HeavyAssetReferenceRuleTests.cs`
- `production/qa/evidence/catalogo-020-evidence.md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25; build ponta a ponta DEFERRED até os tipos donos existirem — risco aceito pelo Igris, não BLOCKED):*

- **AC-1**: conjunto do MVP valida no build; prefixo desconhecido bloqueia
  - Given: (EditMode) definição de teste com um campo `AnimationClip` direto, outra com `AssetReferenceT<AnimationClip>`
  - When: a validação roda
  - Then: a primeira gera Erro de asset pesado com caminho e nome do campo; a segunda não gera erro
  - Given: (build real) `Assets/Content/Definitions/` com `atributos.jogador.guerreiro`, `item.espada`, `golpes.espada`, `golpes.desarmado`, as `acao.*` referenciadas, um `chefe.*` com `arquetipo.*`, ficha e `locomocao.*`, e `vfx.*`/`som.*` de impacto
  - When: o build do Player é iniciado (Build Profile)
  - Then: a validação passa sem Erro, todas as referências resolvem, o Addressables constrói antes do Player e o build termina com sucesso
  - Given: o mesmo conjunto com o prefixo de `golpes.espada` trocado para um tipo não registrado
  - Then: o build falha antes do Player, com o erro de tipo não registrado no relatório
  - Edge cases: carregar o manifesto não carrega o `AnimationClip` referenciado por `AssetReferenceT` (verificação 2 do ADR-004); a versão do Addressables instalada é a fixada (2.10.4) e fica registrada; Content Directories (6.6) não interfere (verificação 6); se o Addressables falhar, a referência direta só em assets do MVP fica registrada como débito na evidência; tudo em `production/qa/evidence/catalogo-020-evidence.md`

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/HeavyAssetReferenceRuleTests.cs` passando + registro dos dois builds e das verificações do ADR-004 em `production/qa/evidence/catalogo-020-evidence.md`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-011-validacao-referencia-inexistente.md`, `production/epics/catalogo/story-013-erro-de-validacao-bloqueia-build.md`; stories de tipos de definição dos épicos `atributos`, `animacao`, `frame-data`, `locomocao` (criados, stories a criar) e dos épicos de Ataque (12), Chefes (21), IA (20), Inventário (35), VFX (10) e Áudio (52) (ainda não criados)
- Unlocks: None
