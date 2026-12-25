# Story 017: Um acerto que leva a vida a 0 envia ao Frame data o pedido Morte, publica "ator morreu" uma vez e descarta os acertos seguintes no alvo

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 8; Core Rules, regras 7 e 9; States and Transitions; Edge Cases, "dois golpes de atacantes diferentes")
**Requirement**: `TR-dano-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (item 4; "Vida e morte: três estados com nomes distintos"; "Canais de passo do 15"), com ADR-008 (`ResourceChange.Zeroed`) e ADR-009 (`IForcedRequestSink`)
**ADR Decision Summary**: A morte vem de `ResourceChange.Zeroed` devolvido pelo `Alter`, nunca do evento; o 15 marca `LifeState.Dead` na hora, dentro do lote, envia o forçado Morte por `IForcedRequestSink.RequestForced` e publica `ActorDied` (sem fusão); um ator `Dead` não recebe mais pacotes no mesmo lote.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: morte atualizada no lote na hora (`LifeState`); ator `Dead` não recebe mais pacotes no mesmo lote; forçado Morte por `IForcedRequestSink.RequestForced`
- Required: quem decide morte usa o `ResourceChange` devolvido, nunca o evento
- Required: canais do 15 sem fusão, com `Sequence` e capacidade igual à do lote
- Forbidden: nunca adiar a morte para o fim do passo; nunca aplicar forçados no mesmo passo em que chegam (é do 5)

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 8:*

- [ ] **GIVEN** um alvo com vida 10 e dois acertos de atacantes diferentes no mesmo passo, o primeiro (pela ordem da regra 9) com dano ≥ 10, **THEN** o `IForcedRequestSink` falso recebe um `RequestForced(alvo, Morte)`, o canal `ActorDied` recebe exatamente um evento (alvo, atacante, origem), o segundo acerto é descartado sem chamar estágios, `IDamageQuery.IsDead(alvo)` é verdadeiro, e um acerto no passo seguinte também é descartado

---

## Implementation Notes

*Do ADR-001 "Vida e morte" e regra 7 do GDD 15:*

- `LifeStateTable`: array por slot (`Alive`/`Dead`), zerado no nascimento do ator (participante de ciclo de vida do registro de atores, ADR-009) e definitivo até a recarga.
- A morte é checada depois do estágio 6 do acerto (regra 7), a partir do `Zeroed` guardado no estágio 3. "Morte substitui a reação pedida no estágio 6" é a prioridade Morte > Reação no `forcedNext` do 5 (ADR-009); o 15 só pede.
- `ActorDied` (`unmanaged`, em `Realm.Core.Damage`) vai num `StepEventChannel` sem fusão (épico estrutura, story 005), entregue na 6b.
- O atacante que morre no mesmo passo ainda tem os acertos já emitidos resolvidos (regra 9, troca): o descarte olha só o alvo. Coberto na story 018.
- `IDamageQuery.IsDead` lê o `LifeStateTable`.

---

## Out of Scope

- Story 018: Derrota e morte simultânea
- Story 019: chefes com trava de fase
- `CombatState.Morto` (épico frame-data) e liberação do slot (épico atores)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/LifeStateTable.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageEvents.cs` (`ActorDied`)
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DeathInBatchTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/Fakes/FakeForcedRequestSink.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: morte no lote
  - Given: alvo com vida 10, dois acertos de atacantes distintos no mesmo passo, o primeiro (pela ordem da regra 9) com dano ≥ 10; `IResourceWriter` falso que devolve `Zeroed` na primeira escrita
  - When: o lote resolve e o canal faz flush
  - Then: o `IForcedRequestSink` falso recebe exatamente um `RequestForced(alvo, Morte)`, depois do estágio 6 do primeiro acerto; `ActorDied` recebe exatamente um evento com o alvo, o atacante do primeiro acerto e a origem; o segundo acerto não chama estágio nenhum; `IDamageQuery.IsDead(alvo)` é verdadeiro
  - Given: o passo seguinte com um novo acerto no alvo
  - Then: descartado sem chamar estágios
  - Edge cases: o atacante morto ainda tem o acerto que emitiu antes, no mesmo lote, resolvido (o descarte olha só o alvo); `HitResolved` do primeiro acerto com `Killed` verdadeiro; um novo nascimento no slot (`OnSpawned`) volta o estado a `Alive`; modo deus (sem `Zeroed`) não mata
  - Nota: o ADR-001 não fixa o tipo do campo "origem" de `ActorDied`; o teste compara com o campo do pacote que o doc comment de `ActorDied` indicar

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DeathInBatchTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-008-f1-dano-base.md`, `production/epics/estrutura/story-005-canal-sem-fusao-capacidade-e-transbordo.md`, `production/epics/atores/story-007-ordem-dos-participantes-de-ciclo-de-vida.md`, `production/epics/frame-data/` (`IForcedRequestSink`, `ForcedRequest`)
- Unlocks: `production/epics/dano/story-018-derrota-na-morte-simultanea.md`, `production/epics/dano/story-019-trava-de-fase-do-chefe.md`, `production/epics/dano/story-020-acerto-resolvido-com-cada-estagio.md`
