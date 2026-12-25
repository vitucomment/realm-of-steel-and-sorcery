# Story 019: Resistência do jogador com peças somando 1,2 tem uma parcela por fonte no GetBreakdown e as marcas "no limite" e "excedente"

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (UI Requirements; Edge Cases: resistência do jogador soma 120%; Game Feel: limite visível)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§6; Key Interfaces `GetBreakdown`, `GetFlags`)
**ADR Decision Summary**: Consultas para a UI escrevem num `Span<T>` fornecido por quem chama e devolvem quantos itens escreveram (`GetBreakdown(actor, key, Span<ModifierView>)`); `AttributeFlags` traz `AtLimit` e `Excess`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, `Span<T>` do .NET Standard 2.1.

**Control Manifest Rules (this layer)**:
- Required: ler um atributo é O(1) numa chave limpa e não aloca (a consulta de parcelas é O(capacidade) e também não aloca)
- Forbidden: nunca usar `MemoryExtensions.Sort` sobre `Span`; para ordenar, `Array.Sort(arr, 0, n, comparer)` com comparador em cache

---

## Acceptance Criteria

*Do GDD UI Requirements e Edge Cases, escopo desta story:*

- [ ] Num jogador com `resist_fogo` vinda de três fontes (0,5 + 0,4 + 0,3), `GetBreakdown` num `Span<ModifierView>` de 8 escreve três parcelas com fonte, operação e valor e devolve 3, sem alocar; `Get` lê 0,75 e `GetFlags` devolve `AtLimit` e `Excess` ligados; com um `Span` de 2, escreve 2 e devolve 2

---

## Implementation Notes

*Do ADR-008 §6:*

- `ModifierView` é struct com `SourceId`, `ModifierOp` e `float value` (mais o que o inventário precisar, sem tipo gerenciado).
- `Excess` liga quando o valor antes do limite passa do teto e o excedente não tem efeito (GDD: "excedente" mostrado no inventário).
- A ordem das parcelas é a de inserção; sem ordenação.
- Comportamento com `Span` menor que o número de parcelas (escreve até caber e devolve o que escreveu) é proposta desta story; o ADR só diz "devolve quantos itens escreveram".

---

## Out of Scope

- Telas do inventário (35/51) que mostram as parcelas: épicos de Presentation/Feature
- Story 025: painel de debug que usa a mesma consulta

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/ModifierView.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeBreakdownTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: detalhamento por fonte e marcas de limite
  - Given: jogador com `resist_fogo` Flat 0,5 (fonte A), 0,4 (fonte B) e 0,3 (fonte C), nessa ordem; um `ModifierView[8]` pré-alocado como `Span`
  - When: `GetBreakdown(jogador, resist_fogo, span)`
  - Then: devolve 3; as posições 0..2 têm fonte A/B/C, operação Flat e valores 0,5/0,4/0,3, na ordem de inserção; `Is.Not.AllocatingGCMemory()` passa após aquecimento
  - Then: `Get` = 0,75; `GetFlags` contém `AtLimit` e `Excess`
  - When: `GetBreakdown` com `Span` de 2
  - Then: devolve 2 e escreve A e B, sem exceção
  - Edge cases: soma exatamente 0,75 dá `AtLimit` sem `Excess`; soma 0,5 dá nenhuma das duas; inimigo com a mesma soma 1,2 dá 1,0 com `AtLimit` e `Excess` (teto do inimigo); `Span` vazio devolve 0; chave sem modificadores devolve 0; parcelas de outras chaves nunca aparecem

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeBreakdownTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-007-limite-e-marca-no-limite.md`
- Unlocks: `production/epics/atributos/story-025-painel-da-ficha-devtools.md`
