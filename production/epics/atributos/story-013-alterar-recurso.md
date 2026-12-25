# Story 013: alterar(vida, −25) com vida 10 deixa 0 com um único evento de zerou; alterar(vida, +500) com máximo 200 deixa 200

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regras 8 e 10; States and Transitions dos recursos; AC 9)
**Requirement**: `TR-atributos-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§4, §5)
**ADR Decision Summary**: `IResourceWriter.Alter(actor, recurso, delta, fonte, motivo)` limita a 0..máximo, devolve na hora um `ResourceChange { IsValid, Before, After, Max, Zeroed, LeftZero }` e enfileira um `ResourceChanged` no canal fundido por (ator, recurso), entregue uma vez por lote na subetapa 6b.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. O canal é o `MergingStepEventChannel<T>` de `Realm.Foundation.Events`; o teste chama `Flush()` direto, sem `SimulationLoop`.

**Control Manifest Rules (this layer)**:
- Required: toda escrita de recurso passa por `IResourceWriter.Alter` com um `ResourceWriteReason`
- Required: quem decide morte, quebra ou falta de mana usa o `ResourceChange` devolvido, nunca o evento
- Required: tipos de evento são `unmanaged`, pertencem ao assembly do dono e são fundidos por chave
- Forbidden: nunca escrever recurso fora de `IResourceWriter.Alter` [resource_write_outside_writer]
- Forbidden: nunca usar eventos C# síncronos a cada `Alter` nem `event Action` no passo

---

## Acceptance Criteria

*Do GDD, AC 9, escopo desta story:*

- [ ] Com vida 10/200, `Alter(vida, −25, fonte, Damage)` devolve `Before` 10, `After` 0 e `Zeroed` verdadeiro, e o flush seguinte entrega um único `ResourceChanged` desse ator e recurso com `Zeroed` verdadeiro; com vida 150/200, `Alter(vida, +500, fonte, Heal)` devolve `After` 200 e `Zeroed` falso; com vida já em 0, um novo `Alter` negativo devolve `Zeroed` falso (zerou é só a transição, decisão do Igris 2026-12-25)

---

## Implementation Notes

*Do ADR-008 §4, §5 e GDD regras 8 e 10:*

- Recurso = `(atual, chave do máximo)`. Ao nascer, todos começam no máximo (regra 10); a ficha guarda o atual em `float`.
- O 58 **não** decide morte: só devolve o `ResourceChange`. O Dano (15) decide pela devolução, dentro do lote.
- `LeftZero` verdadeiro quando o atual sai de 0 para > 0 (faixa Zerado → Parcial).
- `ResourceChanged` entra no `MergingStepEventChannel` da story 004 do `estrutura`, com capacidade atores × recursos; a função `merge` completa (dano e cura no mesmo lote) é a story 015. Aqui, um `Alter` por lote.
- Valores de `ResourceWriteReason` do MVP: `Damage`, `Heal`, `PostureDamage`, `PostureRegen`, `Debug` (a lista exata é do implementador, desde que obrigatória).
- Registro de cada escrita no buffer circular interno lido pela `IAttributesDevView` (§3) fica para a story 025.

---

## Out of Scope

- Story 014: F4 ao mudar o máximo
- Story 015: fusão de vários `Alter` no mesmo lote
- Story 017: piso de debug (`SetFloor`)
- Story 018: `ActorId` velho

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/ResourceState.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/ResourceChanged.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/Writing/ResourceChange.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/Writing/ResourceWriteReason.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ResourceAlterTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `Alter` limita a 0..máximo e devolve o resultado síncrono
  - Given: vida 10/200; um assinante de teste no canal `ResourceChanged` inscrito na composição
  - When: `Alter(vida, −25, fonte, Damage)`
  - Then: `IsValid` verdadeiro, `Before` 10, `After` 0, `Max` 200, `Zeroed` verdadeiro; `IResourceReader.Get` lê 0 logo após, antes do flush
  - When: flush
  - Then: o assinante recebe um único `ResourceChanged` desse ator e de `vida`, com `Zeroed` verdadeiro
  - Given: vida 150/200
  - When: `Alter(vida, +500, fonte, Heal)`
  - Then: `After` 200 e `Zeroed` falso
  - Edge cases: `Alter` com delta 0 devolve `Before` = `After` e não zera; `Alter(−5)` com vida já 0 devolve `After` 0 (o valor de `Zeroed` nesse caso é pergunta aberta: o GDD diz "transição para Zerado" em States e "fica em 0 no fim de uma alteração" em Edge Cases; o teste fixa o que o game-designer decidir); `Alter(+10)` partindo de 0 devolve `LeftZero` verdadeiro; mana e postura seguem a mesma regra; o assinante não recebe nada antes do flush

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ResourceAlterTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-003-f1-valor-final.md`, `production/epics/estrutura/story-004-canal-fundido-por-chave.md`
- Unlocks: `production/epics/atributos/story-014-f4-proporcao-ao-mudar-maximo.md`, `production/epics/atributos/story-015-fusao-de-resource-changed.md`, `production/epics/atributos/story-017-modo-deus-set-floor.md`, `production/epics/atributos/story-018-actor-id-velho.md`
