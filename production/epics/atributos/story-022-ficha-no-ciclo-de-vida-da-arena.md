# Story 022: Na arena composta, um ator que nasce ganha ficha com recursos cheios e, ao ser liberado, a ficha some

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regras 1, 10 e 14)
**Requirement**: `TR-atributos-001` (com `TR-atributos-003`: o catálogo injetado sem estático)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§3 instalador, §5 ciclo de vida dos canais, §7)
**ADR Decision Summary**: `AttributeService` e os canais do 58 vivem no `SceneContext` da arena e são recriados a cada recarga; o `AttributesInstaller` registra só as interfaces; a ficha nasce com `CreateSheet` e termina com `ReleaseSheet`, chamadas pelo fluxo de nascimento do ADR-009.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW (módulo); a composição depende do Bootstrap (ADR-003)
**Engine Notes**: `AttributesInstaller` com construtor sem parâmetros, preservado (`[Preserve]` ou `link.xml` com o nome completo do assembly) e só registrando fábricas (ADR-007, emenda do spike). O teste de integração roda em EditMode com o contexto de composição de teste, sem cena.

**Control Manifest Rules (this layer)**:
- Required: inscrições em `IStepEventSink<T>` só na composição; o `SubscriptionToken` é descartado com o contexto
- Required: todo `IServiceInstaller` tem construtor sem parâmetros, é preservado e só registra fábricas
- Forbidden: nunca guardar estado de jogo em campo `static` [static_game_state]
- Forbidden: nunca `FindObjectOfType` ou campos estáticos mutáveis para ligar módulos [static_service_lookup]

---

## Acceptance Criteria

*Do GDD regras 1 e 10 e ADR-008 §7, escopo desta story:*

- [ ] Com o `AttributesInstaller` e o registro de atores compostos num contexto de arena de teste, o nascimento de um ator de arquétipo de teste cria a ficha pelo `IActorLifecycleParticipant` com vida, mana e postura no máximo; a liberação chama `ReleaseSheet` e o mesmo `ActorId` passa a ser inválido; o contexto expõe só `IAttributeReader`, `IResourceReader`, `IResourceWriter`, `IModifierWriter`, `IPrimaryStatsWriter` e as fontes dos canais `AttributeChanged` e `ResourceChanged`, nunca o tipo concreto

---

## Implementation Notes

*Do ADR-008 §3, §5, §7 e ADR-009 (via EPIC do `atores`):*

- O 58 implementa `IActorLifecycleParticipant` (contrato do registro de atores) para `CreateSheet`/`ReleaseSheet`; o arquétipo vem por `DefHandle` do catálogo.
- Os canais (`MergingStepEventChannel<ResourceChanged>`, `MergingStepEventChannel<AttributeChanged>`) são criados pelo instalador com capacidade atores máximos × (recursos | chaves exibidas).
- A ordem dos canais no flush da 6b vem do `BootstrapConfig` (épico `bootstrap`); aqui só se registra o canal para o flush.
- `IPrimaryStatsWriter` fica em `Realm.Core.Attributes.Writing` e usa `PrimaryStats` de `Realm.Shared` (lote do TD, decisão 3): quem só lê primários (HUD, tela de personagem) não referencia `Writing`.
- Recarga da arena recria serviço e canais (regra 10); a prova em Play Mode é a story 023.

---

## Out of Scope

- Story 023: dois Play Mode seguidos sem domain reload
- Ordem de flush e `SimulationLoop`: épico `bootstrap`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributesInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeService.cs` (participante do ciclo de vida)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributesCompositionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ficha acompanha nascimento e liberação do ator
  - Given: contexto de arena de teste com `AttributesInstaller`, registro de atores e catálogo de teste com um arquétipo (vida 100, mana 0, postura 50)
  - When: o registro faz nascer um ator desse arquétipo
  - Then: `IResourceReader` lê vida 100/100, mana 0/0 e postura 50/50 sem nenhuma chamada direta a `CreateSheet` pelo teste (veio do `IActorLifecycleParticipant`)
  - When: o registro libera o ator
  - Then: `ReleaseSheet` foi chamado (o `IDiagnosticSink` falso recebe relato ao usar o mesmo `ActorId` em `Get`, e `Alter` com ele devolve `IsValid` falso)
  - Given: o contêiner do contexto
  - Then: resolver `IAttributeReader`, `IResourceReader`, `IResourceWriter`, `IModifierWriter`, `IPrimaryStatsWriter`, `IStepEventSource<AttributeChanged>` e `IStepEventSource<ResourceChanged>` funciona; nenhum registro do contêiner tem como tipo de serviço `AttributeService` ou outro tipo concreto do módulo (inspeção da lista de registros)
  - Edge cases: dois atores nascidos recebem slots diferentes e fichas independentes; um ator novo no slot liberado nasce com recursos cheios; descartar o contexto não deixa estado em campo `static` (verificar com um segundo contexto criado no mesmo teste)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributesCompositionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-015-fusao-de-resource-changed.md`, `production/epics/atributos/story-016-evento-atributo-mudou.md`, `production/epics/atributos/story-018-actor-id-velho.md`, `production/epics/atributos/story-021-definicoes-do-mvp.md`, `production/epics/estrutura/story-006-inscricao-so-na-composicao.md`; `IServiceInstaller` e `SceneContext` do épico `bootstrap` (`production/epics/bootstrap/`, stories a criar); `IActorLifecycleParticipant` e o registro do épico `atores` (`production/epics/atores/`, stories a criar)
- Unlocks: `production/epics/atributos/story-023-play-mode-sem-domain-reload.md`, `production/epics/atributos/story-024-orcamento-f5-no-player.md`, `production/epics/atributos/story-025-painel-da-ficha-devtools.md`
