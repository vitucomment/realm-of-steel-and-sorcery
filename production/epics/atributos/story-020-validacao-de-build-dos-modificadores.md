# Story 020: Item comum com modificador multiplicador gera aviso de validação, e modificador para chave inexistente gera erro que bloqueia o build

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regra 4, aviso do multiplicador; Edge Cases: chave inexistente; AC 15 [Build])
**Requirement**: `TR-atributos-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables (§6 Validação), com ADR-008 §1 (capacidade validada nos dados)
**ADR Decision Summary**: O `ContentValidator` do Editor roda os validadores próprios de cada tipo (`IDefinitionValidator<T>`, registrados pelo dono); um `IPreprocessBuildWithReport` lança `BuildFailedException` em qualquer erro, e avisos vão ao console e ao relatório.
**ADR Version**: ADR-004 2026-12-24; ADR-008 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH (do catálogo: `IPreprocessBuildWithReport`, `BuildFailedException`, `TypeCache` não verificados no 6.7, ADR-004 Verification Required)
**Engine Notes**: A regra de validação dos modificadores é C# puro no módulo, chamável sem Editor; o adaptador `IDefinitionValidator<T>` fica no `Authoring`/Editor. O bloqueio do build em si é provado pelo épico `catalogo`; esta story testa a regra em EditMode, como permite o brief para [Build] testável pelo validador.

**Control Manifest Rules (this layer)**:
- Required: todo número de design vive numa definição do catálogo, com validação que bloqueia o build
- Required: os módulos 5, 13, 15, 16 e 58 mantêm `noEngineReferences: true` (a regra fica no módulo; a ponte com o Editor, fora)

---

## Acceptance Criteria

*Do GDD, AC 15, escopo desta story:*

- [ ] A regra de validação de modificadores do 58, aplicada a uma definição de teste de item de raridade comum com um modificador de operação `Multiplier`, emite um aviso (não erro) com o ID da definição e a chave; aplicada a um modificador cuja chave não existe no catálogo de atributos, emite um erro com o ID e o nome da chave; o adaptador `IDefinitionValidator<T>` repassa os dois ao `IValidationContext`

---

## Implementation Notes

*Do ADR-004 §6 e ADR-008 §1:*

- O 58 expõe uma regra reutilizável (`ModifierDefinitionRules.Validate(lista de modificadores em DTO, raridade, catálogo de chaves, ctx)`) que o Equipamento (36) e os Efeitos (17, VS) chamam dos seus validadores. Como ainda não há definição de item, o teste usa uma definição falsa em `Realm.Tests.Support`.
- "Raridade comum" é campo do item (36). A regra recebe a raridade como parâmetro; o 58 não define o enum de raridade.
- Fica junto: validador da definição de arquétipo que confere `capacidade ≥ soma das fontes possíveis` (peças × máximo por peça + primários + reserva de debug, ADR-008 §1) **somente se** o qa-lead julgar o mesmo código; senão vira story nova quando o Equipamento existir.
- Os modificadores de DTO guardam nome de chave, não `AttributeKey` (ADR-008 §1).

---

## Out of Scope

- Validador do item real e ligação ao build: épico do Equipamento (36, Feature, ainda sem épico)
- Prova de que `BuildFailedException` bloqueia o build: épico `catalogo`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/ModifierDefinitionRules.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/Authoring/ModifierDefinitionValidator.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/Attributes/FakeItemDefinition.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ModifierValidationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: aviso para multiplicador em item comum, erro para chave inexistente
  - Given: um `IValidationContext` falso que registra severidade, ID e mensagem; catálogo de atributos de teste
  - When: a regra valida um item de teste de raridade comum com um modificador `Multiplier` em `mult_dano_fisico`
  - Then: 1 entrada de severidade aviso (nenhum erro) contendo o ID da definição e `mult_dano_fisico`
  - When: a regra valida um modificador com chave `nao_existe`
  - Then: 1 erro contendo o ID da definição e `nao_existe`
  - When: os dois casos passam pelo adaptador `IDefinitionValidator<T>`
  - Then: o contexto recebe as mesmas duas entradas, com a mesma severidade
  - Edge cases: item raro (ou de chefe) com `Multiplier` não gera aviso; item comum com só Flat e Percent em chaves válidas não gera nada; um item com os dois problemas gera 1 aviso e 1 erro; a comparação de nome de chave é exata (maiúsculas diferentes contam como inexistente, a menos que o catálogo diga o contrário)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ModifierValidationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-002-definicoes-do-catalogo-e-chaves.md`; `IDefinitionValidator<T>`, `IValidationContext` e `ContentValidator` do épico `catalogo` (`production/epics/catalogo/`, stories a criar)
- Unlocks: `production/epics/atributos/story-021-definicoes-do-mvp.md`
