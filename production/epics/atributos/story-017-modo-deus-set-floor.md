# Story 017: Com SetFloor de debug ativo, Alter não desce a vida abaixo do piso nem publica zerou, e outra fonte é recusada

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (Edge Cases: vida chega a 0 com modo deus)
**Requirement**: `TR-atributos-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§8 Modo deus)
**ADR Decision Summary**: `IResourceWriter.SetFloor(actor, recurso, piso, fonte)` aceita só `SourceId.Debug`; as demais fontes são recusadas com diagnóstico. Com o piso ativo, `Alter` limita o atual ao piso e não publica "zerou". Fica no build final sem chamador (risco aceito no ADR-007).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, sem `#if` no módulo de runtime.

**Control Manifest Rules (this layer)**:
- Required: modo deus é `SetFloor(SourceId.Debug)` no 58
- Forbidden: código de desenvolvimento nunca em `#if` dentro de módulo de runtime

---

## Acceptance Criteria

*Do ADR-008 §8, escopo desta story:*

- [ ] Com `SetFloor(ator, vida, 1, SourceId.Debug)` ativo e vida 10, `Alter(vida, −25)` devolve `After` 1 e `Zeroed` falso, e o flush não entrega `Zeroed` verdadeiro; `SetFloor` com uma fonte que não é `Debug` não muda nada e gera um relato no `IDiagnosticSink`; `SetFloor` com piso 0 desliga o piso

---

## Implementation Notes

*Do ADR-008 §8 e GDD Edge Cases:*

- O piso é por (ator, recurso), guardado na ficha; não é um modificador da lista (o GDD fala em "operação especial só para a fonte debug").
- Desligar o piso com valor 0 é proposta desta story (o ADR não fixa como desligar); confirmar com o technical-director na revisão.
- O comando do console que liga o modo deus fica nos épicos do Dano e da Postura (EPIC do `debug`); aqui só o canal.
- O piso de fase dos chefes é do Dano (15), não daqui.

---

## Out of Scope

- Comando `deus` do console: extensões nos épicos `dano`/postura
- Story 025: painel da ficha

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ResourceFloorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: piso de debug por (ator, recurso)
  - Given: vida 10/200; `SetFloor(ator, vida, 1, SourceId.Debug)`; assinante de teste em `ResourceChanged`
  - When: `Alter(vida, −25, fonte, Damage)`
  - Then: `After` 1 e `Zeroed` falso
  - When: flush
  - Then: nenhum `ResourceChanged` desse lote tem `Zeroed` verdadeiro
  - Given: vida 10/200 sem piso; `IDiagnosticSink` falso
  - When: `SetFloor(ator, vida, 1, fonte Item)`
  - Then: nada muda (um `Alter(−25)` seguinte zera normalmente) e o sink recebe 1 relato
  - Given: piso 1 ativo
  - When: `SetFloor(ator, vida, 0, SourceId.Debug)` e depois `Alter(vida, −25)` com vida 10
  - Then: `After` 0 e `Zeroed` verdadeiro (piso desligado)
  - Edge cases: o piso é por recurso (piso na vida não afeta a postura do mesmo ator); o piso é por ator (outro ator zera normalmente); o piso não entra na lista de modificadores (contagem de entradas e `GetBreakdown` inalterados); `Alter` positivo com piso ativo funciona normal; `ReleaseSheet` descarta o piso (a ficha nova do slot nasce sem piso)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ResourceFloorTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-013-alterar-recurso.md`
- Unlocks: None
