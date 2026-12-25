# Story 010: F3 dá 0,25 ao jogador com resist_fogo 0,9, 0 ao inimigo com 1,0 e 2,0 com −1,5

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regra 2, `resist_<elemento>`; F3; AC 5)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§2, F3)
**ADR Decision Summary**: O 58 entrega `IAttributeReader.GetDamageTakenMultiplier(actor, elemento) = 1 − limitar(resist, −1,0, teto)`, com teto 0,75 para jogador e 1,0 para inimigo; quem aplica é o Dano (15).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. `ElementKey` mora em `Realm.Shared`, ao lado de `AttributeKey` e `ResourceKey` (lote do TD, decisão 2; ADR-008 §3), declarado pela story 001 do `estrutura`.

**Control Manifest Rules (this layer)**:
- Required: ler um atributo é O(1) numa chave limpa e não aloca
- Forbidden: nunca aplicar dano fora do pipeline do 15 [damage_outside_pipeline] (aqui só se entrega o multiplicador)

---

## Acceptance Criteria

*Do GDD, AC 5, escopo desta story:*

- [ ] `GetDamageTakenMultiplier` devolve 0,25 para um jogador com modificadores de `resist_fogo` somando 0,9, 0 para um inimigo com `resist_fogo` 1,0 e 2,0 para um ator com `resist_fogo` −1,5 (tolerância 1e-4)

---

## Implementation Notes

*Do ADR-008 §2 e GDD F3:*

- `ElementKey` mapeia cada elemento para o `AttributeKey` de `resist_<elemento>`, resolvido na composição (story 002), sem busca por texto no jogo.
- `ElementKey` é chave de valor lida por 58, 15, 12 (pacote) e 36/37 (itens); o ADR-001 exige que pacotes montados usem só tipos de `Realm.Shared`. Esta story usa o tipo e não o declara.
- O teto vem do limite por tipo de ator da chave (regra 2), não de constante no código.
- As chaves finais de elemento dependem da Magia (22, VS); o MVP usa as cinco da regra 2.

---

## Out of Scope

- Aplicação do multiplicador no pipeline: épico `dano`
- Story 019: marca `Excess` para resistência acima do teto

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Shared/ElementKey.cs` (declarado pela story 001 do `estrutura`; aqui só é usado)
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ResistanceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F3 com teto por tipo de ator
  - Nota de leitura: "`resist_fogo` final 0,9" no critério significa modificadores somando 0,9; o valor final lido pelo jogador já sai limitado a 0,75 pela regra 2. O teste monta os casos pelos modificadores.
  - Given: jogador com modificadores de `resist_fogo` somando 0,9
  - When: `GetDamageTakenMultiplier(jogador, fogo)`
  - Then: 0,25 (tolerância 1e-4) e `Get(resist_fogo)` = 0,75
  - Given: inimigo com `resist_fogo` 1,0 (base do arquétipo)
  - Then: 0
  - Given: ator com modificadores de `resist_fogo` somando −1,5
  - Then: 2,0
  - Edge cases: resistência 0 dá 1,0; jogador com 0,75 exata dá 0,25; inimigo com 1,2 somado dá 0 (nunca negativo); cada um dos cinco elementos da regra 2 mapeia para a sua `resist_<elemento>` (um `[TestCase]` por elemento, com 0,5 só nele e 0 nos outros, dá 0,5 só nele); o teto vem do limite da definição (trocar o teto do jogador na fixture para 0,9 dá 0,1 com 0,9 somado)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ResistanceTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-007-limite-e-marca-no-limite.md`, `production/epics/estrutura/story-001-realm-shared.md` (declara `ElementKey`)
- Unlocks: None
