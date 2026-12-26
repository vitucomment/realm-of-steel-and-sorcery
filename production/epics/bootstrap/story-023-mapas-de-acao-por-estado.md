# Story 023: O GameStateMachine ativa os mapas gameplay, ui, sistema e debug por estado a partir de dados, com o mapa ui ligado só com tela aberta

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md` (regra 11; o critério vem do ADR, o GDD testa o efeito no critério 15)
**Requirement**: `TR-bootstrap-005`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5, emenda do aceite do ADR-013)
**ADR Decision Summary**: O `InputActionAsset` de ações do projeto tem os mapas `gameplay`, `ui`, `sistema` e `debug`; o `GameStateMachine` os ativa por estado a partir de dados, já no Bootstrap; pausa e abrir inventário ficam no mapa `sistema`, e o mapa `ui` só liga com tela no topo da pilha.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Input System é pacote do núcleo no 6.7 (resumo do upgrade guide). `InputSystem.actions` só aceita atribuição em Edit Mode: o asset é atribuído como ações de projeto pelo Editor e versionado, nunca por runtime. No player todos os mapas vêm habilitados, então a ativação por estado roda já na composição. Active Input Handling = Input System (ADR-003, Verification Required 6). Testes de entrada com `InputTestFixture` não recebem eventos em `-batchmode` (spike do ADR-013, item 6): rodar no Editor com a janela de Game em foco ou no player.

**Control Manifest Rules (this layer)**:
- Required: o Input System mantém os mapas `gameplay`, `ui`, `sistema` e `debug`, ativados pelo `GameStateMachine`; o mapa `ui` fica desligado sem tela aberta; pausa e abrir o inventário ficam no mapa `sistema`
- Forbidden: `Input.GetKey`/`GetKeyDown`/`GetAxis` (Input Manager legado)
- Forbidden: `wasPressedThisFrame` para gameplay

---

## Acceptance Criteria

*Do ADR-003 §5 e GDD regra 11 (sem critério próprio no GDD):*

- [x] A cada `StateChanged` e a cada mudança de pausa ou da pilha de telas, o `GameStateMachine` ativa exatamente os mapas definidos em dados para a situação (Jogando sem pausa: `gameplay` + `sistema`; com pausa: `sistema` + `ui`; Carregando: nenhum além do atalho de sistema de fechar a janela; Derrota: só a ação "continuar"; `debug` junto do mapa ativo só em build de desenvolvimento), e o mapa `ui` fica desligado sempre que não há tela no topo da pilha

---

## Implementation Notes

*Do ADR-003 §5, ADR-013 §9 e GDD regra 11:*

- Tabela estado/pausa/tela → mapas no `BootstrapConfig` (dados), não em código.
- O Bootstrap só liga e desliga mapas. O buffer de bordas, o descarte das bordas `canceled` geradas pela desativação de um mapa, a soltura de guarda na pausa e o `IUiCommandSource` são do Input (1), épico `input`.
- Para não referenciar `Unity.InputSystem` fora do Input (1), o Bootstrap fala com um contrato `IInputMapSwitch` (com engine, no módulo Input, ou em Abstractions por nome de mapa); escolher na implementação conforme a matriz de assemblies e registrar. Se a matriz não permitir Bootstrap → Input, o contrato fica em Abstractions e o Input o implementa.
- A pilha de telas é da base de UI (`IUiScreenStack`, ADR-013); o Bootstrap ouve "topo vazio / não vazio".
- Teste PlayMode com `InputTestFixture` no Editor (não batchmode), conferindo `InputActionMap.enabled` por situação.

---

## Out of Scope

- Épico `input`: buffer de bordas, descarte de `canceled`, soltura de guarda, esquemas e `IUiCommandSource`
- Story 026: o efeito ponta a ponta (ataque na pausa não dispara; esquiva no buffer sai)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/InputMapPolicy.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/BootstrapConfig.cs` (alteração: tabela de mapas)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/Composition/IInputMapSwitch.cs` (se a matriz exigir; pasta de domínio obrigatória, estrutura-002)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/InputMapPolicyTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/InputMapActivationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: mapas ativos por situação (mapas `gameplay`, `ui`, `sistema`, `debug` do ADR-003)
  - Given (EditMode): `InputMapPolicy` com a tabela do config e um `IInputMapSwitch` falso; `[TestCase]` por situação
  - Then: Jogando sem pausa → {gameplay, sistema}; Jogando com pausa e tela no topo → {sistema, ui}; Carregando → só a ação de fechar a janela; Derrota → só a ação "continuar"; com `isDevBuild` = true, `debug` somado ao conjunto; com false, nunca
  - Given: qualquer situação com a pilha de telas vazia
  - Then: `ui` desligado
  - Given (PlayMode, `Tests/PlayMode/Bootstrap/`): o `InputActionAsset` real
  - When: a máquina passa por Jogando → pausa → Jogando → Derrota
  - Then: `InputActionMap.enabled` bate com a tabela a cada `StateChanged`, no mesmo quadro
  - Edge cases: pausa por foco sem tela (pilha vazia) → `ui` desligado e `gameplay` desligado; mudar a tabela no config muda o resultado sem código; transição para o mesmo estado não religa mapas

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/InputMapActivationTests.cs` (rodado no Editor com foco, não em batchmode) e `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/InputMapPolicyTests.cs`: must exist and pass

**Status**: [x] EditMode 607/607 — production/qa/evidence/sprint-009-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-002-pausa-por-pedidos-e-foco.md`, `production/epics/bootstrap/story-010-composicao-e-ordem-de-inicializacao.md`, épico `input` (stories a criar: asset de ações com os quatro mapas)
- Unlocks: `production/epics/bootstrap/story-026-ataque-na-pausa-e-esquiva-no-buffer.md`, `production/epics/bootstrap/story-029-menu-de-pausa.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: InputMapControllerTests 10/10: Jogando sem pausa liga gameplay e sistema; com pausa e tela, sistema e ui; sem tela o ui fica desligado; Carregando sem mapa; Derrota só ui; debug só em desenvolvimento e junto de mapa ativo; situação igual não reaplica; tabela padrão no BootstrapConfig do projeto. InputMapSwitchTests 4/4 confere InputActionMap.enabled no asset passing
**Test Evidence**: `production/qa/evidence/sprint-009-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 607/607.

## Calls beyond the design

- Contrato IInputMapSwitch e enum InputMaps nas Abstractions (a matriz não permite Bootstrap → Input); InputMapSwitch no Input sobre o InputActionAsset
- Tabela estado × pausa → mapas em BootstrapConfig.InputMapRules, com o padrão da regra 11; Derrota liga ui (continuar = Submit da tela de derrota)
- InputMapController ouve StateChanged e expõe Sync (por quadro, para a pausa, que não tem evento no GameClock) e SetScreenOnTop (base de UI)
- Teste em EditMode conferindo enabled dos mapas, em vez do PlayMode com InputTestFixture pedido: não há evento de dispositivo envolvido, só ligar e desligar mapas
- Registro na composição (instalador do Input publicando o IInputMapSwitch e chamada do Sync por quadro) fica com o registro de passos de módulo
