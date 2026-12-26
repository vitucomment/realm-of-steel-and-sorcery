# Story 003: F1 com espada 30, anel 5, Força +12% e conjunto +20% dá dano físico 35, multiplicador 1,32 e bruto 46,2; espada 20 com F14 dá 22,4

> **Epic**: Atributos, modificadores e recursos
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regras 1, 4, 5, 6; F1; AC 1)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§1)
**ADR Decision Summary**: Ficha de capacidade fixa por `ActorId.Slot` com `base[N]`, `final[N]`, `flags[N]`, bitset de chaves sujas e lista plana de modificadores; só recálculo (sem soma incremental), na ordem da F1, percorrendo a lista inteira filtrada pela chave.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, .NET Standard 2.1. Não é bit-determinístico entre Mono e IL2CPP: testes comparam com tolerância 1e-4.

**Control Manifest Rules (this layer)**:
- Required: ler um atributo é O(1) numa chave limpa e não aloca
- Forbidden: nunca guardar um valor final de atributo entre passos nem recalcular a cada leitura sem cache [attribute_value_cached_across_steps]
- Forbidden: nunca deixar a lista de modificadores crescer depois que a ficha nasce, nem indexá-la por chave
- Guardrail: atributos ≤ 0,2 ms para 20 fichas com 10 trocas no mesmo passo; ~1 KB por ator

---

## Acceptance Criteria

*Do GDD, AC 1, escopo desta story:*

- [x] Com catálogo de teste injetado, uma ficha com espada (plano 30) e anel (plano 5) em `dano_fisico` e Força (+0,12) e conjunto (+0,20) como percentuais em `mult_dano_fisico` lê `dano_fisico` 35 e `mult_dano_fisico` 1,32, cujo produto é 46,2; com só a espada 20 e Força +0,12, o produto é 22,4 (tolerância 1e-4)

---

## Implementation Notes

*Do ADR-008 §1:*

- `CreateSheet(actor, arquétipo)` aloca os arrays e a lista de modificadores com a capacidade do arquétipo; `base[]` vem do arquétipo (o caminho do jogador, F2, é a story 008).
- `IModifierWriter.Add` grava `Modifier { key, op, value, source }` e marca a chave como suja; `IAttributeReader.Get` recalcula só se suja, limpa o bit e devolve `final[key]`.
- F1: `(base + Σ planos) × (1 + Σ percentuais) × Π multiplicadores`, somando na ordem de inserção. O limite da chave fica para a story 007.
- O produto 46,2 é feito pelo Dano (15) no jogo; aqui o teste multiplica as duas leituras para conferir o exemplo do GDD.
- Chaves de máximo de recurso (recálculo imediato com F4) ficam para a story 014; aqui todas as chaves são preguiçosas.

---

## Out of Scope

- Story 004: multiplicadores (operação `Multiplier`)
- Story 005: `RemoveSource`
- Story 006: substituição por tupla
- Story 007: limites e `AttributeFlags`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeSheet.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeFormulaTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F1 com planos e percentuais
  - Given: catálogo de teste; ficha com `dano_fisico` base 0 e `mult_dano_fisico` base 1; espada (Flat 30, fonte item A) e anel (Flat 5, fonte item B) em `dano_fisico`; Força (Percent 0,12, `SourceId.Primaries`) e conjunto (Percent 0,20, fonte Set) em `mult_dano_fisico`
  - When: lê as duas chaves
  - Then: `dano_fisico` = 35 e `mult_dano_fisico` = 1,32 (`Is.EqualTo(x).Within(1e-4)`), produto 46,2
  - Given: ficha nova com só espada Flat 20 e Força Percent 0,12
  - Then: produto 20 × 1,12 = 22,4
  - Edge cases: a ordem de inserção dos quatro modificadores invertida dá o mesmo resultado dentro de 1e-4; ficha sem modificadores lê os padrões (0 e 1); um percentual negativo (−0,12) dá 0,88; ler duas vezes seguidas devolve o mesmo valor (cache)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeFormulaTests.cs`: must exist and pass

**Status**: [x] EditMode 528/528 — production/qa/evidence/sprint-008-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atributos/story-001-assemblies-leitura-e-escrita.md`, `production/epics/atributos/story-002-definicoes-do-catalogo-e-chaves.md`
- Unlocks: `production/epics/atributos/story-004-multiplicador-raro.md`, `production/epics/atributos/story-005-remover-fonte.md`, `production/epics/atributos/story-006-mesma-fonte-conta-uma-vez.md`, `production/epics/atributos/story-007-limite-e-marca-no-limite.md`, `production/epics/atributos/story-008-f2-primarios-do-jogador.md`, `production/epics/atributos/story-009-ficha-generica-por-ator.md`, `production/epics/atributos/story-010-f3-multiplicador-de-resistencia.md`, `production/epics/atributos/story-011-leitura-sem-alocacao.md`, `production/epics/atributos/story-012-add-recusado-sem-efeito.md`, `production/epics/atributos/story-013-alterar-recurso.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: AttributeSheetF1Tests 8/8: espada 30 + anel 5 = 35, Força +0,12 e conjunto +0,20 = 1,32, produto 46,2; espada 20 com F14 = 22,4 (tolerância 1e-4); ordem da F1; recálculo só da chave suja; lista cheia recusa sem efeito; ActorId antigo não lê nem escreve passing
**Test Evidence**: `production/qa/evidence/sprint-008-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 528/528.

## Calls beyond the design

- AttributeService.CreateSheet/ReleaseSheet internos, ficha por slot com dono por geração; leitura de ator sem ficha devolve 0
- Add e AddRange recusam (falso, sem efeito) quando a lista está cheia; AddRange é tudo ou nada. Diagnóstico da recusa fica para a atributos-012
- Arquétipo atributos.teste_neutro (sem bases) no TestAttributeCatalog para o exemplo do GDD com base 0
- Métodos ainda não cobertos lançam NotImplementedException com o nome da story dona
