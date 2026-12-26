# Story 012: Uma sessão de Play Mode terminada com pausa ativa começa a seguinte, sem recarga de domínio, com pedidos_pausa = 0 e escala 1

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: Nenhum `static` guarda estado de jogo; campos estáticos inevitáveis são zerados num método `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`, e eventos estáticos da engine são desinscritos no `Dispose` do serviço.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Desde o 6.6, projetos novos entram no Play Mode sem recarregar o domínio (ADR-003, Knowledge Risk). `RuntimeInitializeLoadType.SubsystemRegistration` não está na referência local: verificar no 6.7 (Verification Required 2). O teste precisa de duas entradas no Play Mode seguidas no mesmo domínio; fazer pelo Editor com Enter Play Mode Options sem domain reload, ou documentar a execução manual se o Test Runner não suportar reentrar.

**Control Manifest Rules (this layer)**:
- Forbidden: estado de jogo em campo `static`; o inevitável é zerado em `SubsystemRegistration` [static_game_state]
- Required: eventos estáticos da engine (`SceneManager.sceneLoaded`/`sceneUnloaded`, `Application.focusChanged`/`quitting`, `InputSystem.onDeviceChange`) são desinscritos no `Dispose` do serviço e limpos em `SubsystemRegistration`

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 4:*

- [x] **GIVEN** uma sessão de Play Mode que terminou com a pausa ativa, **WHEN** o Play Mode é iniciado de novo sem recarga de domínio, **THEN** pedidos_pausa = 0 e a escala de tempo = 1

---

## Implementation Notes

*Do ADR-003 §1 e Implementation Guidelines; GDD regra 4 e Edge Case "Play Mode sem recarga de domínio":*

- O estado vive em instâncias criadas pelo `GameRoot`; a cada Play Mode a composição cria tudo de novo. O teste prova que nada sobrevive: nem pedidos de pausa, nem de lentidão, nem assinaturas em eventos estáticos.
- O `GameRoot.OnDestroy` descarta o registro de serviços (`IDisposable` de cada serviço, em ordem inversa de criação).
- Um método `SubsystemRegistration` por assembly com estático inevitável; no Bootstrap, a meta é não ter nenhum (o teste falha se aparecer um estático mutável sem reset).
- Verificar também que a assinatura de `Application.focusChanged` (story 002) não dobra na segunda sessão.

---

## Out of Scope

- Story 013: `playModeStartScene`
- Story 002: a lógica da pausa em si

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameRoot.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/ServiceRegistry.cs` (alteração: `Dispose` em ordem inversa)
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/PlayModeResetTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: Play Mode sem recarga de domínio começa limpo
  - Given: Enter Play Mode Options com recarga de domínio desligada; uma sessão em que o jogo chegou a Jogando e ficou com pedido de pausa ativo
  - When: a sessão termina e uma nova começa no mesmo domínio
  - Then: na nova sessão `pedidos_pausa == 0` e a escala == 1 (também `Time.timeScale == 1`)
  - Harness: `yield return new EnterPlayMode()`/`ExitPlayMode()` só funciona em teste EditMode; em `Tests/PlayMode/Bootstrap/` simular o reinício descartando o `GameRoot` e rodando de novo o gancho `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` antes de recompor. O programador escolhe um dos dois e registra no teste
  - Edge cases: lentidão ativa ao sair não sobrevive; inscrições de eventos estáticos não se repetem (um handler chamado 1 vez, não 2); `Dispose` dos serviços em ordem inversa ao sair

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/PlayModeResetTests.cs` must exist and pass, ou playtest documentado em `production/qa/` se o Test Runner não reentrar no Play Mode no mesmo domínio

**Status**: [x] EditMode 332/332 — production/qa/evidence/sprint-004-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-010-composicao-e-ordem-de-inicializacao.md`, `production/epics/bootstrap/story-002-pausa-por-pedidos-e-foco.md`
- Unlocks: nenhuma story deste épico diretamente

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-004-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 332/332.

## Calls beyond the design

- Evidência principal em PlayMode 5/5 (production/qa/evidence/sprint-004-playmode.xml), PlayModeResetTests.
- Harness escolhido: reinício simulado em PlayMode, destruindo o GameRoot (com pausa Menu e lentidão ativas) e compondo outro no mesmo domínio. Não há gancho SubsystemRegistration porque o Bootstrap não tem estado estático.
- A varredura por reflexão falha com qualquer campo estático mutável no assembly Realm.Foundation.Bootstrap, inclusive campo de propriedade automática; vista falhando com uma sonda temporária antes do fechamento.
- O GameRoot usa a mensagem OnApplicationFocus, e não Application.focusChanged, então não há inscrição que possa dobrar; o teste confere que a perda de foco gera um único pedido na segunda sessão.
- GameRoot.OnDestroy descarta o ServiceRegistry (Dispose em ordem inversa de criação, coberto em RequiredServiceFailureTests.AllHealthy_InitializesInOrderAndStartsLoading).
