# Story 006: Compor o serviço do Dano sem IDefenseStage, IPostureStage ou IImpactStage, ou com dois implementadores do mesmo estágio, é erro de composição, e um registro depois do congelamento é recusado com diagnóstico

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Dependencies: Defesa 13, Postura 16 e Impacto 18 implementam os estágios 2, 4 e 6; Core Rules, regra 15)
**Requirement**: `TR-dano-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação ("Estágios", item Composição; Validation Criteria)
**ADR Decision Summary**: Cada estágio é injetado pelo construtor do serviço do 15 no instalador da arena, um implementador por estágio; falta de estágio obrigatório (2, 4 ou 6) ou dois implementadores é erro de composição, nunca pulo silencioso; os registros congelam ao fim da composição.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: estágios injetados por construtor no instalador da arena, um implementador por estágio; falta de estágio obrigatório ou dois implementadores é erro de composição; registros congelam ao fim da composição
- Forbidden: nunca `FindObjectOfType` ou estado estático para ligar módulos

---

## Acceptance Criteria

*Do ADR-001 "Estágios" (Composição) e Validation Criteria:*

- [ ] Montar o resolvedor com `IPostureStage` nulo (e, em casos separados, `IDefenseStage` ou `IImpactStage` nulos) falha com um erro de composição que nomeia o estágio; registrar um segundo `IDefenseStage` falha; `IStatusEffectStage` ausente é aceito; um registro tentado depois do congelamento da composição é recusado com um diagnóstico no `IDiagnosticSink`

---

## Implementation Notes

*Do ADR-001 "Composição":*

- O construtor recebe os estágios explicitamente; o "registro" de estágio no instalador é um slot único por tipo, que falha no segundo preenchimento.
- O congelamento acompanha o `Seal()` da composição (épico estrutura, story 006) e o fim da composição do Bootstrap; um registro tardio não lança exceção no passo, reporta e é ignorado.
- O erro de composição segue o caminho de serviço obrigatório falho do Bootstrap (épico bootstrap): aqui só se testa que o erro é levantado com o nome do estágio.

---

## Out of Scope

- Story 023: o instalador real na arena
- Os implementadores reais dos estágios: épicos de Feature (13, 16, 18)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageStageSlots.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageCompositionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: composição dos estágios
  - Given: os demais parâmetros válidos
  - When: o resolvedor é montado com `IPostureStage` nulo (e, em casos separados, `IDefenseStage` nulo e `IImpactStage` nulo)
  - Then: cada montagem lança o erro de composição e a mensagem contém o nome do estágio que falta
  - Given: o slot de registro de estágios do instalador já com um `IDefenseStage`
  - When: um segundo `IDefenseStage` é registrado
  - Then: falha com erro de composição nomeando `IDefenseStage`
  - Given: `IStatusEffectStage` nulo
  - Then: a montagem é aceita e um lote resolve sem chamá-lo
  - Given: a composição congelada (`Seal()`)
  - When: um registro de estágio é tentado
  - Then: não lança; o `IDiagnosticSink` falso recebe exatamente um diagnóstico e o estágio original continua sendo o chamado
  - Edge cases: dois estágios ausentes ao mesmo tempo nomeiam pelo menos o primeiro; registro tardio repetido gera um diagnóstico por tentativa

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageCompositionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-003-invencivel-encerra-o-acerto.md`, `production/epics/estrutura/story-006-inscricao-so-na-composicao.md`
- Unlocks: `production/epics/dano/story-023-instalador-na-arena-e-etapa-5.md`
