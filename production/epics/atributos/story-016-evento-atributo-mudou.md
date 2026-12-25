# Story 016: Um assinante de vida_max recebe exatamente um evento com antes e depois corretos quando uma peça muda o valor

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regra 7; AC 11)
**Requirement**: `TR-atributos-001` (regra 7, evento de mudança de atributo)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§5 "Atributo mudou", fusão; §6 View models)
**ADR Decision Summary**: "Atributo mudou" só existe para chaves marcadas como exibidas; no flush, as chaves exibidas sujas são recalculadas e só as que mudaram publicam `AttributeChanged` (ator, chave, antes, depois), fundido por (ator, chave) e entregue por (`ActorId.Slot`, índice da chave).
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. O view model do teste é um `IStepEventSink<AttributeChanged>` falso que copia o que recebe dentro de `OnEvents` (não guarda o span).

**Control Manifest Rules (this layer)**:
- Required: inscrições em `IStepEventSink<T>` só na composição; o `SubscriptionToken` é descartado com o contexto
- Required: tipos de evento são `unmanaged` e fundidos por chave
- Forbidden: nunca mudar estado de jogo dentro de `OnEvents` nem guardar o `ReadOnlySpan` [game_state_change_in_on_events]
- Forbidden: nunca inscrever em canal de passo durante o passo [subscribe_during_step]

---

## Acceptance Criteria

*Do GDD, AC 11, escopo desta story:*

- [ ] Com um assinante inscrito no canal `AttributeChanged` na composição e `vida_max` exibida em 200, adicionar uma peça de +50 e depois um anel de +10 no mesmo lote faz o flush entregar exatamente um `AttributeChanged` para (ator, `vida_max`) com `Before` 200 e `After` 260; um modificador numa chave não exibida não gera evento, e uma troca que deixa o valor igual também não

---

## Implementation Notes

*Do ADR-008 §5 e §6:*

- O 58 mantém, por chave exibida, o último valor publicado; no flush recalcula as exibidas sujas e publica só se mudou.
- Chaves de máximo já foram recalculadas na hora (story 014); o `Before` do evento é o último valor publicado, não o do recálculo.
- A ordem do flush entre canais (`BootstrapConfig`: Atributos primeiro) é do épico `bootstrap`; aqui o teste chama o flush do canal do 58 direto.
- O 58 nunca conhece o HUD: o view model real é da Presentation (HUD 50, Inventário 35).

---

## Out of Scope

- View models do HUD e do inventário: épicos de Presentation
- Story 022: inscrição real pelo instalador da arena

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeChanged.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeEventTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: um `AttributeChanged` fundido por (ator, chave exibida)
  - Given: assinante de teste inscrito no canal `AttributeChanged` na composição; `vida_max` marcada exibida e lendo 200; um flush inicial para zerar o lote
  - When: `Add(vida_max, Flat 50, peça)` e `Add(vida_max, Flat 10, anel)` no mesmo lote, depois flush
  - Then: exatamente 1 `AttributeChanged` para (ator, `vida_max`) com `Before` 200 e `After` 260
  - Given: uma chave marcada não exibida na fixture
  - When: um modificador nela e flush
  - Then: nenhum `AttributeChanged`
  - Given: `vida_max` 260
  - When: `RemoveSource(anel)` e `Add(vida_max, Flat 10, outra fonte)` no mesmo lote, depois flush
  - Then: nenhum evento (valor final igual)
  - Edge cases: `vida_max` é chave de máximo e recalcula na hora, então o rastreio de "mudou desde o último flush" não pode depender só do bit de suja (o teste acima pega isso); um segundo flush sem mudança não reentrega; duas chaves exibidas mudadas saem ordenadas pelo índice da chave

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeEventTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-014-f4-proporcao-ao-mudar-maximo.md`, `production/epics/estrutura/story-004-canal-fundido-por-chave.md`, `production/epics/estrutura/story-006-inscricao-so-na-composicao.md`
- Unlocks: `production/epics/atributos/story-022-ficha-no-ciclo-de-vida-da-arena.md`
