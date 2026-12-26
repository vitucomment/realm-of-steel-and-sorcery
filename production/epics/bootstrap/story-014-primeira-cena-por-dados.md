# Story 014: Com cena_inicial = arena, ao fim da inicialização a arena é a cena carregada e o estado é Jogando

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: Cenas de conteúdo entram e saem com `SceneManager.LoadSceneAsync(..., LoadSceneMode.Additive)` por cima da cena persistente; objetos de cena recebem dependências por um `SceneContext` que pede os serviços ao `GameRoot`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: `SceneManager.LoadSceneAsync(..., LoadSceneMode.Additive)` e a descarga mantêm a cena persistente: verificar no 6.7 (ADR-003, Verification Required 3). `SceneManager.sceneLoaded`/`sceneUnloaded` são eventos estáticos: desinscrever no `Dispose`. Nada de `Application.LoadLevel`.

**Control Manifest Rules (this layer)**:
- Required: a cena `Bootstrap` nunca descarrega
- Required: menus, fades e telas de carga usam `UiTime`
- Forbidden: `Resources.Load`, `FindObjectOfType`/`FindFirstObjectByType` para ligar módulos [static_service_lookup]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 5:*

- [x] **GIVEN** `cena_inicial` = arena, **WHEN** a inicialização termina, **THEN** a arena é a cena carregada e o estado é Jogando

---

## Implementation Notes

*Do ADR-003 §1, diagrama (`SceneTransitioner`) e GDD regras 5, 12 e 13:*

- `SceneTransitioner` executa a sequência: fade de saída → descarregar a cena anterior → carregar a nova (aditiva) → esperar os participantes de prontidão (`IReadinessParticipant`) → fade de entrada → Jogando. Nesta story o fade é só o tempo (o véu visual é da story 028) e não há tela de carregamento (F2 é da story 016).
- A lista de cenas válidas (id → caminho da cena no build) fica no `BootstrapConfig`; `cena_inicial` é um id dessa lista.
- `SceneContext` (MonoBehaviour fino na cena de conteúdo) pede ao `GameRoot` os serviços registrados e registra os `IReadinessParticipant` da cena; nada de busca global.
- Teste PlayMode com uma cena de arena de teste (vazia, em `Assets/Tests/`) adicionada ao build de teste; verifica as duas cenas carregadas e `StateChanged(Carregando → Jogando)`.
- Os ganchos para save (participante de prontidão ao restaurar, VS) já ficam no contrato; nenhum participante de save no MVP.

---

## Out of Scope

- Story 016: F2 e a tela de carregamento
- Story 019: timeout de prontidão
- Story 020: cena inexistente
- Story 028: véu do fade e tela de carregamento visíveis
- Épico `atores`: o `ArenaSpawner` como participante de prontidão real

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/SceneTransitioner.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/SceneContext.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/IReadinessParticipant.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/BootstrapConfig.cs` (alteração: lista de cenas)
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/InitialSceneLoadTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/Scenes/TestArena.unity`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: primeira cena vem dos dados
  - Given (PlayMode, `Tests/PlayMode/Bootstrap/`): `BootstrapConfig` de teste com `cena_inicial` = `TestArena`, com um participante de prontidão que responde na hora
  - When: a inicialização termina (esperar até o estado mudar, com teto de 10 s)
  - Then: `TestArena` está carregada de forma aditiva e é a cena ativa; estado == Jogando
  - Edge cases: trocar `cena_inicial` no config troca a cena carregada sem mudar código; o Bootstrap continua carregado; o estado só chega a Jogando depois de todos os participantes de prontidão responderem

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/InitialSceneLoadTests.cs`: must exist and pass

**Status**: [x] EditMode 339/339 — production/qa/evidence/sprint-004-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-010-composicao-e-ordem-de-inicializacao.md`, `production/epics/bootstrap/story-013-play-pela-cena-bootstrap.md`
- Unlocks: `production/epics/bootstrap/story-015-servico-opcional-falha.md`, `production/epics/bootstrap/story-016-duracao-da-transicao-f2.md`, `production/epics/bootstrap/story-019-timeout-de-prontidao.md`, `production/epics/bootstrap/story-020-cena-inexistente.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-004-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 339/339.

## Calls beyond the design

- Evidência PlayMode 6/6 (InitialSceneLoadTests): TestArena entra aditiva, vira a cena ativa, o SceneContext é ligado e o estado passa por Carregando → Jogando. Sequência e prontidão cobertas em EditMode (SceneTransitionerTests).
- SceneTransitioner é C# puro sobre ISceneOps; UnitySceneOps usa SceneManager com carga aditiva e recusa cena fora do build; os testes carregam a TestArena pelo EditorSceneManager.LoadSceneAsyncInPlayMode.
- O SceneContext não procura o GameRoot: o transicionador entrega o contexto global no Activate. O SceneContext tem registro próprio com pai (ServiceRegistry(parent)), roda os instaladores da cena e é descartado com ela. Participantes de prontidão = componentes da própria cena que implementam IReadinessParticipant, consultados por IsReady a cada quadro.
- Fades t_fade_saida (0,35 s) e t_fade_entrada (0,5 s) entraram no BootstrapConfig como tempo em UiTime, sem véu visual. Cena inexistente já vira Erro com mensagem; os testes desse caso são da bootstrap-020.
- Provisório: o BootstrapConfig.asset real aponta "Arena" para Assets/Scenes/SampleScene.unity até a arena existir. Os testes PlayMode que só precisam do fluxo usam InstantSceneOps.
