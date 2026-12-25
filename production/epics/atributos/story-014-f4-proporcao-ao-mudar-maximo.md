# Story 014: Vida 150/200 vai a 188/250 e volta a 150/200; mana 10/20 vai a 0/0 e fica 0/20

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regra 9; F4; AC 6; Edge Cases: `vida_max` cai abaixo do atual)
**Requirement**: `TR-atributos-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§1, chaves de máximo imediatas e arredondamento da F4)
**ADR Decision Summary**: Em `Add`, `AddRange` e `RemoveSource`, as chaves de máximo de recurso são recalculadas na hora, a F4 é aplicada ao atual e `ResourceChanged` entra no canal; `MathF.Round(x, MidpointRounding.AwayFromZero)` só quando a chave do máximo é de tipo inteiro.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: `MathF.Round` com `MidpointRounding` é .NET Standard 2.1. Mono e IL2CPP podem diferir em bits perto de .5 (risco aceito no ADR-008).

**Control Manifest Rules (this layer)**:
- Required: toda escrita de recurso passa por `IResourceWriter.Alter` (a F4 é interna ao 58, não uma escrita externa)
- Forbidden: nunca guardar um valor final de atributo entre passos [attribute_value_cached_across_steps]

---

## Acceptance Criteria

*Do GDD, AC 6, escopo desta story:*

- [ ] Com vida 150/200 e `vida_max` inteiro, um `Add` que leva `vida_max` a 250 deixa o atual em 188 já no retorno do `Add`, e um `Alter(vida, +100)` no mesmo passo limita em 250; o `RemoveSource` dessa fonte deixa 150/200; com mana 10/20, remover a fonte do máximo deixa 0/0 e devolver a fonte deixa 0/20

---

## Implementation Notes

*Do ADR-008 §1 e GDD F4:*

- `atual_novo = (atual > 0 e max_antigo > 0 e max_novo > 0) ? max(1, arred(atual × max_novo / max_antigo)) : 0`.
- Recálculo imediato só nas chaves que servem de máximo (`vida_max`, `mana_max`, `postura_max`); as outras continuam preguiçosas.
- Arredondamento só para chaves de máximo de tipo inteiro (regra 2); recurso fracionário não arredonda.
- Um atual acima de zero nunca vira zero com novo máximo positivo; trocar de peça não cura (Game Feel: 150 → 188 → 150).
- A mudança de máximo também vale quando vem de `SetPrimaries` (story 008).

---

## Out of Scope

- Story 015: fusão do `ResourceChanged` gerado pela F4 com `Alter` do mesmo lote
- Story 016: `AttributeChanged` de `vida_max`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/ResourceProportion.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ResourceProportionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F4 imediata nas chaves de máximo
  - Given: vida 150/200, `vida_max` de tipo inteiro
  - When: `Add(vida_max, Flat 50, fonte P)`
  - Then: no retorno do `Add`, sem nenhuma leitura de atributo antes, `IResourceReader.Get(vida)` lê 188/250 (187,5 arredondado com `MidpointRounding.AwayFromZero`)
  - When: no mesmo passo, `Alter(vida, +100)`
  - Then: `After` 250
  - Given: vida 188/250 com a fonte P
  - When: `RemoveSource(P)`
  - Then: 150/200 (150,4 → 150)
  - Given: mana 10/20 com o máximo vindo de uma fonte M (base 0)
  - When: `RemoveSource(M)`
  - Then: 0/0
  - When: `Add` de novo da fonte M
  - Then: 0/20
  - Edge cases: atual 1 com máximo 200 → 100 dá 1 (nunca vira 0: `max(1, …)`); atual 0 com máximo subindo continua 0; o `Add` de máximo enfileira `ResourceChanged`; com a chave do máximo de postura definida como fração na fixture, 61/124 → 186 dá 91,5 (sem arredondar; como inteiro daria 92); `SetPrimaries` que muda `vida_max` também aplica F4

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ResourceProportionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-005-remover-fonte.md`, `production/epics/atributos/story-013-alterar-recurso.md`
- Unlocks: `production/epics/atributos/story-016-evento-atributo-mudou.md`
