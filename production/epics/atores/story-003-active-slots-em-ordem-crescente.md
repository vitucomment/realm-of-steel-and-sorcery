# Story 003: ActiveSlots devolve os slots vivos em ordem crescente e só muda quando a fila é aplicada

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Iteração", e Implementation Guidelines 1 e 13)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores
**ADR Decision Summary**: `IActorRegistry.ActiveSlots` é um `ReadOnlySpan<int>` dos slots vivos em ordem crescente, refeito só quando a fila é aplicada; toda etapa que itera atores usa essa ordem.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, .NET Standard 2.1 (`ReadOnlySpan<int>`).

**Control Manifest Rules (this layer)**:
- Required: toda etapa que itera atores usa `IActorRegistry.ActiveSlots`, em ordem crescente de slot
- Forbidden: nunca guardar `ReadOnlySpan<int> ActiveSlots` nem um slot cru fora da iteração corrente
- Forbidden: nunca ordenar atores pela hierarquia da cena ou por `GetInstanceID`

---

## Acceptance Criteria

*Do ADR-009 §1 e Implementation Guidelines 1 e 13, escopo desta story:*

- [x] `ActiveSlots` lista os slots vivos (o 0 incluído) em ordem estritamente crescente, qualquer que seja a ordem dos nascimentos e liberações; entre duas aplicações da fila, pedidos novos não mudam o conteúdo nem o tamanho do span

---

## Implementation Notes

*Do ADR-009 §1:*

- Array `int[] activeSlots` pré-alocado com `max_atores` e um contador; reescrito por completo (varredura dos `occupied[]` em ordem) só dentro da aplicação da fila.
- `ActiveSlots => new ReadOnlySpan<int>(activeSlots, 0, activeCount)`: sem cópia, sem alocação.
- O slot 0 entra no span: quem não quer o ambiente pula `slot == 0` pelo `GetKind` (decisão desta story, coerente com "slots vivos"; o ADR não exclui o 0).
- O teste não guarda o span entre aplicações; lê de novo depois de cada uma (diretriz 13).

---

## Out of Scope

- Story 004: a fila em si
- Story 011: verificação de alocação

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryActiveSlotsTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ordem crescente e estabilidade entre aplicações
  - Given: jogador no 1 e inimigos ocupando 2, 3 e 4; liberar o 2 e aplicar; depois um nascimento de inimigo e aplicar (decidido pelo Igris 2026-12-25)
  - When: lê `ActiveSlots` depois de cada `ApplyPending()`
  - Then: depois da liberação, `[0,1,3,4]`; o nascimento recebe o slot 2 e `ActiveSlots` = `[0,1,2,3,4]`; em toda leitura o span tem o 0 e os vivos em ordem estritamente crescente, sem repetição, e `Length` = número de vivos
  - Given: span lido e copiado para um array do teste
  - When: novos `RequestSpawn`/`RequestRelease` sem aplicar
  - Then: uma nova leitura de `ActiveSlots` é igual à cópia (conteúdo e tamanho)
  - Edge cases: registro só com o ambiente → [0]; todos os slots ocupados → [0..max−1]; o teste nunca reusa um span de antes da aplicação (diretriz 13)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryActiveSlotsTests.cs`: must exist and pass

**Status**: [x] EditMode 191/191 — production/qa/evidence/sprint-001-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-002-menor-slot-livre-e-geracao.md`
- Unlocks: `production/epics/atores/story-004-fila-liberacoes-antes-de-nascimentos.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-001-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- ActiveSlots é reconstruído após liberações e antes de cada notificação de nascimento. Sem trabalho em lote vazio. Medir custo com lote cheio na 011.
