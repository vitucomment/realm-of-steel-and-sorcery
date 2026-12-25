# Story 023: Instalado no SceneContext da arena, o Dano resolve o lote na etapa 5 de cada Tick com os Atributos e o Frame data reais, e os seus eventos chegam aos assinantes na 6b do mesmo passo

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Core Rules, regras 6 "os estágios rodam no mesmo passo" e 15 "Sem estado estático"; Edge Cases, "acerto com o jogo pausado")
**Requirement**: `TR-dano-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (Decisão; "Composição"), com ADR-003 (etapas 4–6 e 6b do `SimulationLoop`, raiz de composição) e ADR-008 (flush na 6b)
**ADR Decision Summary**: O serviço do 15 é criado pelo instalador da arena com os estágios injetados por construtor e resolve o lote na etapa 5, depois da coleta de contatos da etapa 4; os canais esvaziam na 6b; o passo não roda em pausa.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH (vem do bootstrap e do passo próprio, ADR-003; o módulo em si é LOW)
**Engine Notes**: Teste PlayMode com a arena mínima de teste do épico bootstrap; estágios 2, 4 e 6 ainda são falsos (os reais são de Feature). Play Mode sem domain reload: nenhum estado estático (épico bootstrap, zerar estado sem recarga).

**Control Manifest Rules (this layer)**:
- Required: o Dano (15) resolve um lote síncrono por passo, na etapa 5
- Required: estágios injetados por construtor no instalador da arena; registros congelam ao fim da composição
- Required: canais de passo esvaziam na subetapa 6b (`EventFlush`) com buffer duplo
- Forbidden: nunca `FindObjectOfType` ou campos estáticos mutáveis para ligar módulos [static_service_lookup]

---

## Acceptance Criteria

*Do ADR-001 Decisão e do ADR-003 (ordem do passo), escopo desta story:*

- [ ] Numa arena de teste com o `DamageInstaller` no `SceneContext`, ficha real do jogador e de um inimigo e estágios falsos, um pacote submetido na etapa 4 de um `Tick` é resolvido na etapa 5 do mesmo `Tick` (a vida real cai pelo `IResourceWriter`), o assinante de teste de `HitResolved` o recebe na 6b do mesmo `Tick`, e com o jogo em pausa nenhum lote é resolvido

---

## Implementation Notes

- `DamageInstaller` implementa `IServiceInstaller`: cria `HitBatchResolver` com capacidade dos dados da arena, `DamageTuning` da definição (story 022), `IAttributeReader`/`IResourceWriter`, `IActionArbiter`, `IForcedRequestSink`, `IGameOutcomeSink`, `IDiagnosticSink` e os três estágios obrigatórios; registra `IHitPacketSink`, `IPhaseGuard`, `IDamageQuery` e as fontes dos três canais; registra o resolvedor como participante da etapa 5 (`ISimulationStep`).
- O `LifeStateTable` participa do ciclo de vida dos atores (zera no `OnSpawned`).
- O 15 consome a soltura de guarda depois dos contatos (ADR-001 item 5) só se o 13 pedir; nada a fazer aqui além de respeitar a etapa.

---

## Out of Scope

- Estágios reais: Defesa (13), Postura (16), Impacto (18)
- Emissor real de pacotes: Ataque (12)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs` (participante da etapa 5)
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Damage/DamageArenaIntegrationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: instalador na arena, lote na etapa 5, eventos na 6b
  - Given: teste PlayMode numa arena de teste com o `DamageInstaller` no `SceneContext`, fichas reais do jogador e de um inimigo, estágios falsos e um assinante de teste de `HitResolved` que grava o `Tick` e a etapa em que recebe
  - When: um participante de teste da etapa 4 submete um pacote do jogador no inimigo num `Tick`
  - Then: no mesmo `Tick`, a vida real do inimigo cai pelo `IResourceWriter` na etapa 5 e o assinante recebe o `HitResolved` na 6b
  - Given: o jogo em pausa
  - When: um pacote é submetido e o tempo avança
  - Then: nenhum `Tick` roda, nenhum lote é resolvido e a vida não muda
  - Edge cases: `IHitPacketSink`, `IPhaseGuard` e `IDamageQuery` resolvem do contêiner para a mesma instância; o resolvedor aparece uma vez na lista de participantes da etapa 5; o `LifeStateTable` volta a `Alive` no `OnSpawned` de um ator novo

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Damage/DamageArenaIntegrationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-006-composicao-dos-estagios.md`, `production/epics/dano/story-020-acerto-resolvido-com-cada-estagio.md`, `production/epics/dano/story-022-ajustes-do-dano-por-dados.md`, `production/epics/estrutura/story-006-inscricao-so-na-composicao.md`, `production/epics/bootstrap/` (`SimulationLoop` e composição), `production/epics/atributos/` (ficha no ciclo de vida da arena), `production/epics/frame-data/` (`IActionArbiter` real), `production/epics/atores/story-012-pre-passo-no-tick-e-no-late-update.md`
- Unlocks: `production/epics/dano/story-024-orcamento-de-20-acertos-no-player.md`, `production/epics/dano/story-025-log-de-acertos-devtools.md`
