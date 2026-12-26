# Story 002: Limiares, tempos e a tabela gesto → pedido controle.guerreiro vêm da definição de dados do Input no Catálogo, com os padrões do GDD e nenhum valor de ajuste fixo no código

> **Epic**: Input e controlador do jogador
> **Status**: Complete
> **Layer**: Core
> **Type**: Config/Data
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 7, Tuning Knobs)
**Requirement**: `TR-input-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo (definições e padrão Authoring, com a emenda do ADR-007), com ADR-015 §3 (dados da vibração)
**ADR Decision Summary**: Valores de ajuste e tabelas são definições do Catálogo lidas por `IDataCatalog<T>`, nunca constantes no código; `escala_vibracao` e `vibracao_max` vêm da definição de dados do Input.
**ADR Version**: ADR-004 2026-12-24; ADR-015 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: ScriptableObject de definição; `Realm.Core.Input` tem engine, então o SO pode morar no próprio módulo. Se a story de padrão Authoring do catálogo exigir `*.Authoring` para todo módulo, criar `Realm.Core.Input.Authoring` e registrar a escolha.

**Control Manifest Rules (this layer)**:
- Required: definições lidas pelo Catálogo (`IDataCatalog<T>`), estado de instância nunca em definição
- Forbidden: valor de jogo fixo no código (Coding Standards: gameplay data-driven)
- Guardrail: leitura da definição na composição, não por passo

---

## Acceptance Criteria

*Do GDD 1 (regra 7 e Tuning Knobs), escopo desta story:*

- [x] O Input lê da definição de dados `zona_morta` 0.15, `zona_externa` 0.05, `intensidade_andar` 0.5, `t_segurar` 0.25 s, `limiar_atividade` 0.3, `escala_vibracao` 1.0, `vibracao_max` 0.8, `duracao_max_vibracao` 0.5 s e `alternar_correr` falso, e da definição `controle.guerreiro` a tabela ação de input → gesto → pedido da regra 7; trocar um valor na definição muda o comportamento sem recompilar, e nenhum desses números aparece como literal no código do módulo

---

## Implementation Notes

*Do GDD 1 (regra 7, Tuning Knobs, Dependencies) e ADR-004:*

- Toda definição herda de `Definition`, fica em `Assets/Content/Definitions/<tipo>/` e tem o prefixo do tipo registrado (`input.`, `controle.`), conforme o manifesto. Dois tipos de dados simples no módulo: `InputTuningDef` (knobs com as faixas seguras do GDD como `[Range]` no SO) e `ControlTableDef` (`controle.<classe>`: por ação de input, a lista de pares gesto → `ActionRequest` com `ActionCategory`/`ActionId`).
- Os gestos são `Press` (aperto), `Tap` (toque), `Hold` (segurar) e `Release` (soltar); a story 010 e a 011 os interpretam.
- A tabela do MVP espelha a regra 7: Fraco toque → `fraco`; Forte toque → `forte`; Esquiva toque → `esquiva`; Defesa aperto → `parry`, segurar → `bloqueio`, soltar → `fim_bloqueio`; Contramágica reservada (sem pedido no MVP); Slots 1–4 toque → `slot_n`; Interagir toque → `interagir`, segurar → `pegar_e_equipar`.
- Conteúdo da tabela é dos GDDs 12, 13 e 22; o formato é do 6. Esta story cria o formato do lado do Input e o asset do guerreiro com os padrões.
- A validação "segurar mapeado em botão de golpe" (borda do GDD 1) é do validador do Catálogo; aqui só se expõe um método de consulta `HasHold(action)` que a validação pode usar.
- Teste EditMode com a definição padrão e com uma definição alterada (fixture) mostrando que o leitor usa o valor da definição.

---

## Out of Scope

- Story 010 e 011: reconhecimento dos gestos
- Configurações (53, VS): escrita de `escala_vibracao` e `alternar_correr` pelo jogador
- Validação de build do Catálogo (épico `catalogo`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Data/InputTuningDef.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Data/ControlTableDef.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Data/InputTuningAsset.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Data/ControlTableAsset.cs`
- `realm-of-steel-and-sorcery/Assets/Content/Definitions/input/input.ajustes.asset`
- `realm-of-steel-and-sorcery/Assets/Content/Definitions/controle/controle.guerreiro.asset`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/InputDefinitionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: valores de ajuste e tabela `controle.guerreiro` vêm da definição de dados
  - Given: a definição padrão `input.ajustes` e uma fixture constante com os padrões do GDD (`zona_morta` 0.15, `zona_externa` 0.05, `intensidade_andar` 0.5, `t_segurar` 0.25, `limiar_atividade` 0.3, `escala_vibracao` 1.0, `vibracao_max` 0.8, `duracao_max_vibracao` 0.5, `alternar_correr` falso)
  - When: o leitor do Input é composto com essa definição
  - Then: cada valor exposto é igual ao da fixture; `controle.guerreiro` tem os pares da regra 7 (Fraco/Forte/Esquiva toque; Defesa aperto → `parry`, segurar → `bloqueio`, soltar → `fim_bloqueio`; Slots 1–4 toque; Interagir toque/segurar; Contramágica sem pedido); `HasHold(Defesa)` e `HasHold(Interagir)` verdadeiros, `HasHold(Fraco)` falso
  - Given: uma definição alterada (fixture: `t_segurar` 0.4, `zona_morta` 0.2)
  - Then: o mesmo leitor, sem recompilar, devolve os valores alterados (o comportamento muda pela definição)
  - Given: busca nos `.cs` de `Assets/Game/Core/Input/`
  - Then: nenhum dos valores padrão acima aparece como literal (os limites de `[Range]` são faixas seguras do GDD, não valores de ajuste, e ficam permitidos)
  - Edge cases: definição ausente gera diagnóstico e não cai em constante escondida; `[Range]` segue as faixas seguras do GDD; smoke check registra os valores carregados em `production/qa/smoke-[data].md`

---

## Test Evidence

**Story Type**: Config/Data
**Required evidence**:
- Config/Data: smoke check em `production/qa/smoke-[data].md`; `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/InputDefinitionTests.cs` must exist and pass

**Status**: [x] EditMode 499/499 — production/qa/evidence/sprint-007-editmode.xml

---

## Dependencies

- Depends on: `production/epics/input/story-001-asset-de-acoes-e-assembly-do-input.md`; consulta por ID e padrão de definição do épico catalogo (`production/epics/catalogo/`)
- Unlocks: `production/epics/input/story-005-zona-morta-radial-f1.md`, `production/epics/input/story-006-movimento-pelo-teclado-f4.md`, `production/epics/input/story-010-toque-sem-segurar-no-quadro-do-aperto.md`, `production/epics/input/story-011-defesa-aperto-segurar-soltar.md`, `production/epics/input/story-016-troca-automatica-de-esquema.md`, `production/epics/input/story-019-vibracao-escala-teto-e-pausa.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: Ajustes e controle.guerreiro lidos da definição (input.ajustes, controle.guerreiro em Assets/Content/Definitions); fixture alterada lida sem recompilar; varredura sem literais; smoke production/qa/smoke-2026-12-26.md passing
**Test Evidence**: `production/qa/evidence/sprint-007-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 499/499.

## Calls beyond the design

- Realm.Core.Input.Authoring criado (ADR-007: SO de definição fora do módulo), linha na matriz
- Definição ausente reporta DiagnosticCode.InputDefinitionMissing=24 e deixa a parte nula, sem constante de reserva
- Slots 1–4 na categoria Skill; Interagir na categoria None até o GDD 22 definir
