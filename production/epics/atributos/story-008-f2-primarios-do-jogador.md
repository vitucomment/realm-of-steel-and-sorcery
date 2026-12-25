# Story 008: Guerreiro F14 V12 D10 I6 tem vida_max 200, postura_max 124 e percentual de dano físico +0,12

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regra 3; F2; AC 3)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§2)
**ADR Decision Summary**: `PrimaryStats` por ficha de jogador, fora das N chaves; a F2 escreve em `base[]` as bases derivadas e substitui os percentuais da fonte `SourceId.Primaries` (`RemoveSource` + `AddRange`), na criação e sempre que um primário muda por `IPrimaryStatsWriter.SetPrimaries`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: todo número de design vive numa definição do catálogo (coeficientes e bases da classe)
- Forbidden: nunca deixar a lista de modificadores crescer depois que a ficha nasce (a reserva dos primários entra na capacidade)

---

## Acceptance Criteria

*Do GDD, AC 3, escopo desta story:*

- [ ] Ao criar a ficha do jogador com a classe `guerreiro` de teste (bases 80/60/0, coeficientes padrão da F2) e primários F14 V12 D10 I6, `vida_max` lê 200, `postura_max` lê 124, `mana_max` lê 48 e a fonte `SourceId.Primaries` contribui +0,12 em `mult_dano_fisico`, +0,08 em `mult_dano_postura` e +0 em `mult_vel_acao`

---

## Implementation Notes

*Do ADR-008 §2 e GDD F2:*

- Bases: `vida_max_base = vida_classe + 10 × V`; `postura_max_base = postura_classe + 3 × V + 2 × F`; `mana_max_base = mana_classe + 8 × I`.
- Percentuais (fonte `Primaries`): físico `0,03 × (F − 10)`, mágico `0,03 × (I − 10)`, postura `0,02 × (F − 10)`, vel. de ação `0,01 × (D − 10)`, regen de postura `0,02 × (D − 10)`. Podem ser negativos abaixo de 10. Coeficientes lidos da classe.
- `SetPrimaries` faz `RemoveSource(Primaries)` + `AddRange` e reescreve as bases; no MVP só a criação chama (a Experiência, 28, é VS).
- Inimigos não têm primários: o arquétipo escreve `base[]` direto (story 009).
- `PrimaryStats` é o struct de `Realm.Shared` (lote do TD, decisão 3), lido e escrito por `IPrimaryStatsWriter.SetPrimaries`; a F2 (`PrimaryStatsFormula`) fica em `Realm.Core.Attributes`, **não** em `Realm.Core.Attributes.Writing`.

---

## Out of Scope

- Persistência dos primários (TR-atributos-004, Vertical Slice)
- Story 014: F4 quando `SetPrimaries` muda um máximo com o recurso já parcial

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/PrimaryStatsFormula.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/PrimaryStatsTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F2 na criação da ficha do jogador
  - Given: classe `guerreiro` de teste (bases 80/60/0, coeficientes padrão: 10, 3, 2, 8, 0,03, 0,03, 0,02, 0,01, 0,02) e primários F14 V12 D10 I6
  - When: `CreateSheet` do jogador
  - Then: `vida_max` = 200, `postura_max` = 124, `mana_max` = 48
  - Then: `GetBreakdown` mostra, com fonte `SourceId.Primaries`, Percent 0,12 em `mult_dano_fisico`, 0,08 em `mult_dano_postura` e 0 em `mult_vel_acao` (ou ausência de parcela, se a implementação omitir zeros: o teste aceita os dois e confirma `mult_vel_acao` = 1)
  - Then: `mult_dano_magico` recebe −0,12 (I6) e `mult_regen_postura` recebe 0 (D10)
  - Edge cases: `SetPrimaries` com V13 leva `vida_max` a 210 e aplica F4 ao atual; reaplicar os mesmos primários não duplica parcelas de `Primaries`; primário 1 (mínimo) dá percentuais negativos sem erro; coeficiente alterado na fixture (Vitalidade 20) muda o resultado (vem de dados)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/PrimaryStatsTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-002-definicoes-do-catalogo-e-chaves.md`, `production/epics/atributos/story-003-f1-valor-final.md`
- Unlocks: `production/epics/atributos/story-009-ficha-generica-por-ator.md`
