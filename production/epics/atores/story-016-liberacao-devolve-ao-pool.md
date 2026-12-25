# Story 016: Uma liberação aplicada desativa a instância e a devolve ao contêiner inativo do arquétipo, e um nascimento recusado deixa a instância reservada no pool sem ativá-la

> **Epic**: Registro de atores e spawner da arena
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Pool por arquétipo", "Morte não libera" e "Resultado do nascimento")
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (`ArenaSpawner` no Bootstrap, ADR-003)
**ADR Decision Summary**: A liberação só acontece quando a arena a pede (corpo some), entra pela fila e é aplicada entre passos; o pool reaproveita a instância. Uma recusa por `max_atores` chega como `ActorId.None`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: `OnDisable` roda ao desativar; o reuso roda `OnEnable` de novo (sem `Awake`). Verificar no 6.7 junto da story 014. Risco HIGH herdado do ADR-003.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca aplicar nascimento ou liberação durante uma etapa
- Guardrail: zero alocação por passo de combate

---

## Acceptance Criteria

*Do ADR-009 §1, escopo desta story:*

- [ ] Em PlayMode, depois de `RequestRelease` de um inimigo e da aplicação da fila, a instância está inativa sob o contêiner do seu arquétipo, com o binding limpo, e é a usada pelo nascimento seguinte do mesmo arquétipo; um nascimento recusado (`ActorId.None`) devolve a instância reservada ao contêiner sem nunca ativá-la

---

## Implementation Notes

*Do ADR-009 §1:*

- A instância só é desativada depois de todos os `OnReleased` dos sistemas. Dois caminhos aceitos, à escolha do programador: o spawner como **primeiro** participante na ordem dos dados (logo, o último a receber `OnReleased`, que vem em ordem inversa), ou uma leitura dos slots liberados ao fim do `ApplyPending`. O que não vale: desativar antes de algum sistema soltar o ator.
- Quem pede a liberação (fim da animação de morte, corpo some) é a arena/IA, fora deste épico; o teste pede direto.
- Nada de `Destroy` no combate.
- A capacidade que causa a recusa é `ArenaData.MaxActors` (`IArenaLimits.MaxActors`; decisão 15 do lote do TD); o teste a fixa por construção do registro.

---

## Out of Scope

- Decidir quando o corpo some (épicos de Dano/IA)
- Ragdoll e corpo persistente (Vertical Slice)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Arena/ArenaSpawner.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Arena/ArchetypePool.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ArenaSpawnerReleaseTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: liberação devolve ao pool; recusa nunca ativa
  - Given: PlayMode; inimigo vivo `id` na instância I do arquétipo H; participante falso anotando `OnReleased` e o `activeSelf` de I nessa hora
  - When: `RequestRelease(id)` e aplicação da fila
  - Then: I está inativa, filha do contêiner de H, com `ActorBinding` = `ActorId.None`; I estava ativa durante todos os `OnReleased`
  - When: novo nascimento do arquétipo H
  - Then: usa a instância I
  - Given: `max_atores` cheio e uma instância R reservada; sonda contando `OnEnable` em R
  - When: o nascimento é recusado (`ActorId.None`)
  - Then: R está sob o contêiner, inativa, contador `OnEnable` = 0
  - Edge cases: nenhum `Destroy` (a contagem de filhos do contêiner volta ao valor inicial)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ArenaSpawnerReleaseTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atores/story-006-recusa-por-max-atores.md`, `production/epics/atores/story-015-bind-do-actor-id-na-ativacao.md`
- Unlocks: `production/epics/atores/story-017-painel-de-atores-devtools.md`
