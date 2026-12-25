# Story 018: Com ActorId velho ou slot liberado, Get devolve o padrão, Alter devolve IsValid falso e Add devolve false, com diagnóstico

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (Edge Cases: ator morre; regra 10)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§7)
**ADR Decision Summary**: A ficha nasce com `CreateSheet` e termina com `ReleaseSheet`; com `ActorId` de geração velha ou slot liberado, há assert e diagnóstico em desenvolvimento; no build final, `Get` devolve o padrão da chave, `Alter` devolve `ResourceChange` com `IsValid = false` e sem efeito, e `Add` devolve `false`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. O assert de desenvolvimento não pode usar `UnityEngine.Debug` (módulo sem engine): vai pelo `IDiagnosticSink`, e o teste verifica o caminho de build final com um sink falso que não lança.

**Control Manifest Rules (this layer)**:
- Forbidden: código de desenvolvimento nunca em `#if` dentro de módulo de runtime
- Required: diagnóstico pelo `IDiagnosticSink` injetado

---

## Acceptance Criteria

*Do ADR-008 §7, escopo desta story:*

- [ ] Depois de `ReleaseSheet(ator)` e com um `ActorId` do mesmo slot e geração anterior, `Get` devolve o valor padrão da chave, `Alter` devolve `IsValid` falso sem enfileirar evento, `Add` devolve `false` e cada chamada gera um relato no `IDiagnosticSink`; a ficha nova do mesmo slot e geração nova não é afetada

---

## Implementation Notes

*Do ADR-008 §7 e ADR-009 (via EPIC):*

- Cada slot guarda a geração da ficha; toda chamada compara `ActorId.Generation`.
- Um ator morto mantém a ficha até `ReleaseSheet` (HUD e Loot leem valores finais).
- Como o "assert em desenvolvimento" se manifesta (exceção ou só diagnóstico) é escolha do `IDiagnosticSink` de desenvolvimento, não do 58; o 58 só relata.

---

## Out of Scope

- Story 022: chamadas de `CreateSheet`/`ReleaseSheet` pelo ciclo de vida dos atores

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/StaleActorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `ActorId` velho não lê nem escreve na ficha nova
  - Given: ator (slot 2, geração 1) com ficha e um modificador; `ReleaseSheet` dele; depois `CreateSheet` de (slot 2, geração 2); `IDiagnosticSink` falso que só conta (sem lançar exceção)
  - When: `Get(velho, vida_max)`
  - Then: devolve o padrão da chave no catálogo; 1 relato
  - When: `Alter(velho, vida, −25, fonte, Damage)`
  - Then: `IsValid` falso; nenhum evento no flush seguinte; 1 relato
  - When: `Add(velho, modificador)`
  - Then: `false`; 1 relato
  - Then: a ficha (slot 2, geração 2) não mudou: recursos cheios, sem o modificador da ficha antiga nem o tentado, contagem de entradas intacta
  - Edge cases: slot liberado sem ficha nova dá o mesmo resultado; `RemoveSource`, `GetFlags`, `GetBreakdown` (devolve 0) e `SetFloor` com o ID velho também relatam sem efeito; um `ActorId` de geração futura também é recusado; total de relatos = número de chamadas com ID velho

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/StaleActorTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-013-alterar-recurso.md`
- Unlocks: `production/epics/atributos/story-022-ficha-no-ciclo-de-vida-da-arena.md`
