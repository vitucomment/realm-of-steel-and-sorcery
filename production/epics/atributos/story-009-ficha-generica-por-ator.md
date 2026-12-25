# Story 009: Inimigo e jogador com a mesma base de vida e os mesmos modificadores têm valores finais idênticos

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regras 1 e 11; AC 12)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§1, §2)
**ADR Decision Summary**: Jogador e inimigos usam a mesma `AttributeSheet` e a mesma API; a diferença é só a origem de `base[]` (F2 dos primários ou arquétipo direto).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: ler um atributo é O(1) numa chave limpa e não aloca
- Forbidden: nunca guardar estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do GDD, AC 12, escopo desta story:*

- [ ] Um inimigo criado por arquétipo com `vida_max` base 200 e o jogador guerreiro (base 200 pela F2) recebem os mesmos modificadores de duas fontes e leem valores finais iguais em `vida_max`; o arquétipo do inimigo escreve `base[]` sem `PrimaryStats`

---

## Implementation Notes

*Do ADR-008 §2 e GDD regra 11:*

- Um único caminho de `CreateSheet`: o arquétipo diz se há `PrimaryStats` (jogador; struct de `Realm.Shared`, decisão 3 do lote do TD) ou bases diretas (inimigo).
- Para comparar só a base de vida, os modificadores do teste não tocam chaves afetadas pela fonte `Primaries`.
- Limites por tipo de ator diferem (ex.: teto de resistência); o teste usa uma chave com o mesmo limite nos dois tipos.

---

## Out of Scope

- Story 010: diferença de teto de resistência entre jogador e inimigo

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeSheetGenericTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: mesma ficha e mesma API para jogador e inimigo
  - Given: inimigo de arquétipo de teste com `vida_max` base 200 e jogador guerreiro (F2 dá 200)
  - When: os dois recebem os mesmos modificadores de duas fontes (ex.: Flat +40 da fonte A e Percent +0,10 da fonte B em `vida_max`)
  - Then: os dois leem `vida_max` = 264 e os valores são iguais entre si (tolerância 1e-4)
  - Then: a ficha do inimigo não tem `PrimaryStats` e `GetBreakdown` dela não lista parcela de `SourceId.Primaries`; a base vem do arquétipo
  - Edge cases: os dois atores usam a mesma instância de serviço e a mesma interface (nenhum caminho de código por tipo, salvo o limite por tipo de ator); uma chave com limite diferente por tipo (`resist_fogo` 0,9 somada) dá 0,75 no jogador e 0,9 no inimigo, o que confirma que a única diferença é o limite; remover a fonte A das duas fichas deixa as duas em 220

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeSheetGenericTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-008-f2-primarios-do-jogador.md`
- Unlocks: None
