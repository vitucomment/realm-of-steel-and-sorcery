# Story 029: Captura retida do menu de pausa, com a cena congelada visível e escurecida por trás, foco inicial em Continuar e folga de 30%

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation (código da tela em Presentation: `Realm.Presentation.SystemScreens`)
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md` (UX de tela ainda não escrita em `design/ux/`)
**Requirement**: `TR-bootstrap-006`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-013: UI de runtime — HUD, telas de sistema e inventário (com ADR-003)
**ADR Decision Summary**: O menu de pausa é um `UIDocument` no `PS_Menus` (`sortingOrder` 100); escreve no Bootstrap só por `IUiSystemRequests` (pausa com motivo "menu de pausa" e as transições "Reiniciar arena" e "Sair"), com navegação nativa do UI Toolkit pelo mapa `ui` e foco inicial definido.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Confirmação por `NavigationSubmitEvent` (ou `Button.clicked`), não só `ClickEvent`. A navegação por teclado funciona pela entrada nativa sem `EventSystem` (spike do ADR-013, item 6); gamepad ficou sem medição válida no spike: medir nesta story. Teste de navegação no Editor com foco ou no player, nunca em batchmode.

**Control Manifest Rules (this layer)**:
- Required: o mapa `ui` fica desligado sem tela aberta; pausa no mapa `sistema`
- Forbidden: `Canvas` (UGUI); `EventSystem` em cena
- Required (Presentation, ADR-013): só o `IUiFrameDriver` recebe `IGameClock`/`IGameState`; telas escrevem por `IUiSystemRequests`

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 22, parte do menu de pausa:*

- [ ] Captura do menu de pausa retida em `production/qa/evidence/`, mostrando a cena congelada visível por trás com leve escurecimento, as opções Continuar, Reiniciar arena e Sair, o foco inicial em Continuar, navegação por teclado e controle, e textos com folga de +30%

---

## Implementation Notes

*Do ADR-013 §4 e §9; GDD UI Requirements e Visual/Audio ("Pausa"):*

- Abre pelo gesto `PauseMenu` do mapa `sistema` (via `IUiCommandSource`, Input 1); ao abrir, pede pausa com motivo MenuDePausa e guarda o `IDisposable`; ao fechar (Continuar ou Cancel), descarta.
- Reiniciar arena = `RequestTransition` Carregar cena da arena atual; Sair = Encerrar (story 021).
- `FocusController`: foco inicial em Continuar, foco preso no modal, restaurado ao fechar. O Esc que fecha o menu não o reabre no mesmo quadro (consumo único de borda).
- Escurecimento leve por um véu no próprio documento; a cena por trás não passa por pós-processamento extra.
- MVP: três opções. Configurações e Voltar ao menu principal são VS.

---

## Out of Scope

- Story 002: contagem de pedidos de pausa
- Story 023: troca de mapas
- Menus (51, VS) e Configurações (53, VS)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/PauseMenuScreen.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/PauseMenuScreen.uxml`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/PauseMenuScreen.uss`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Presentation/SystemScreens/PauseMenuViewModelTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/SystemScreens/PauseMenuNavigationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: menu de pausa (layout final depois da spec UX)
  - Manual check:
    - Setup: arena em Jogando, locale `pt-BR-x-30`, teclado e um controle conectados
    - Verify: apertar Esc e capturar; navegar com setas/Tab e com o direcional do controle; voltar com Esc e com o botão de voltar
    - Pass condition: a cena congelada aparece por trás com escurecimento leve (ainda legível); só as opções Continuar, Reiniciar arena e Sair; foco inicial em Continuar, visível; teclado e controle percorrem as 3 opções e acionam a focada; nenhum texto cortado com +30%. Capturas retidas em `production/qa/evidence/` com nome `bootstrap-029-*`
  - Automatizado de apoio: `PauseMenuNavigationTests` (PlayMode) confirma foco inicial em Continuar e a navegação com dispositivo virtual

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: captura retida do menu de pausa sobre a cena congelada em `production/qa/evidence/` (1080p, locale +30%, foco visível em Continuar)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-023-mapas-de-acao-por-estado.md`, `production/epics/bootstrap/story-021-encerrar-com-timeout-dos-ouvintes.md`, `production/epics/bootstrap/story-028-tela-de-carregamento-e-fade.md`, base de UI `Realm.Presentation.Ui` (épico `ui-base`, a criar e quebrar em stories antes desta), UX das telas de sistema em `design/ux/` (`/ux-design`, antes desta story), épico `input` (stories a criar: `IUiCommandSource`)
- Unlocks: `production/epics/bootstrap/story-030-tela-de-derrota.md`
