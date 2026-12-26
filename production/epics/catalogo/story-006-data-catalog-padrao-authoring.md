# Story 006: Módulo sem engine lê os dados da sua definição por IDataCatalog<T>, a partir de uma cópia imutável montada no boot

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (regras 4 e 5; sem critério de aceite próprio: fonte é a emenda do ADR-007 ao ADR-004 §1)
**Requirement**: `TR-catalogo-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables (§1, emenda do ADR-007 de 2026-12-24, padrão Authoring); ADR-007 §2 para os assemblies
**ADR Decision Summary**: Para os módulos sem engine (5, 13, 15, 16, 58), a subclasse de `Definition` fica em `Realm.<Camada>.<Módulo>.Authoring` e embrulha um DTO `[Serializable]` do módulo; na montagem, o DTO é copiado para uma estrutura de runtime imutável, lida pelo módulo por `IDataCatalog<T>.TryGet(DefHandle, out T)`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: `IDataCatalog<T>` já está em `Realm.Foundation.Abstractions` (story 002 do `estrutura`), sem engine. Nenhuma API pós-corte.

**Control Manifest Rules (this layer)**:
- Required: toda definição herda de `Definition` e tem o prefixo do tipo registrado
- Forbidden: estático vivo; reflexão no boot (IL2CPP)
- Guardrail: consulta O(1), sem alocação

---

## Acceptance Criteria

*Do ADR-004 §1 (emenda do ADR-007), escopo desta story:*

- [x] Uma definição de teste no padrão Authoring (subclasse que embrulha um DTO `[Serializable]`) é registrada no catálogo por um adaptador; `IDataCatalog<TDto>.TryGet(handle)` devolve os valores do DTO; alterar o asset depois da montagem não muda o que o leitor recebe; handle inválido ou de outro tipo devolve `false` sem exceção; o `TryGet` não aloca

---

## Implementation Notes

*Do ADR-004 §1 e ADR-007 §2 (padrão Authoring):*

- O catálogo publica um mecanismo para o Authoring de cada módulo registrar um adaptador que, na montagem, copia o DTO para um array de runtime indexado pelo handle. O módulo recebe `IDataCatalog<TDto>` por injeção no seu instalador (ADR-007 §4); nunca vê `ScriptableObject`.
- O registro do adaptador é por dados (o Authoring é carregado pelo manifesto), nunca por referência de código do Catalog ao Authoring (ADR-007: "Bootstrap e Catalog carregam Authoring por dados").
- Cópia imutável: o DTO é copiado no boot. Se `TDto` for classe, o leitor recebe a cópia e não o objeto serializado no asset; documente se a cópia é `struct` ou classe somente leitura, sem decidir aqui o formato de cada dono.
- `TryGet` é O(1) e não aloca; teste com `Is.Not.AllocatingGCMemory()`.
- Nesta story vale um DTO de teste. Os DTOs reais (fichas de quadros, atributos, dano) são dos épicos donos.

---

## Out of Scope

- Épicos `frame-data`, `atributos`, `dano` e demais: DTOs e Authoring reais
- Story 021: recarga (handles e cópias preservados)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/DataCatalogAdapter.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ContentCatalog.cs` (registro dos adaptadores)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/DataCatalogTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `IDataCatalog<TDto>` entrega cópia imutável do DTO, O(1) e sem alocação
  - Given: uma definição de teste no padrão Authoring (`teste.dto_a`, subclasse de `Definition` que embrulha `DtoTeste { int valor = 7; }`), seu adaptador registrado por dados no manifesto e o catálogo montado
  - When: `dataCatalog.TryGet(handle_de_teste_dto_a, out DtoTeste dto)`
  - Then: devolve `true` e `dto.valor == 7`
  - Given: depois da montagem, o campo do DTO no asset original é mudado para 99
  - Then: `TryGet` continua devolvendo 7
  - Edge cases: `TryGet(default)` e `TryGet` com handle de definição de outro tipo devolvem `false` sem exceção; com o catálogo aquecido, `Assert.That(() => dataCatalog.TryGet(h, out _), Is.Not.AllocatingGCMemory())`; se `TDto` for classe, o objeto recebido não é o mesmo do asset (`!ReferenceEquals`); o asmdef do leitor de teste tem `noEngineReferences: true` e só vê `IDataCatalog<T>` (o Catalog não referencia o Authoring por código)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/DataCatalogTests.cs`: must exist and pass

**Status**: [x] EditMode 395/395 — production/qa/evidence/sprint-006-editmode.xml

---

## Dependencies

- Depends on: `production/epics/catalogo/story-001-consulta-por-id-com-contrato-comum.md`
- Unlocks: stories de Authoring dos épicos `frame-data`, `atributos` e `dano` (a criar); `production/epics/catalogo/story-021-recarga-validada-durante-golpe.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-006-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 395/395.

## Calls beyond the design

- Mecanismo: base genérica DataDefinition<TDto> no Catalog, que a subclasse do Authoring de cada módulo herda. Na montagem, cada definição cria a tabela tipada do seu DTO e copia o próprio dado nela, indexado pelo handle: o Catalog não conhece o Authoring por código e não usa reflexão (a definição carrega o tipo genérico). ContentCatalog.Data<T>() entrega o IDataCatalog<T>; o instalador do módulo o registra.
- Cópia: profunda, pela serialização da engine (JsonUtility) só na montagem, para struct e classe; listas internas do DTO não ficam compartilhadas com o asset. Para DTO classe o leitor recebe a mesma cópia em toda consulta: é somente leitura por contrato, não por tipo (o dono do DTO decide se o expõe imutável). DTO que nenhuma definição usa devolve leitor vazio.
- Leitor sem engine: o teste lê só por IDataCatalog<T>, mas no asmdef EditMode da Foundation (que tem engine); o asmdef noEngineReferences do leitor real nasce com o primeiro módulo (frame-data-001).
