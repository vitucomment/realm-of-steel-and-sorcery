# Story 028: Captura retida da tela de carregamento, com indicador discreto sobre fundo escuro e véu do fade, navegável e com folga de 30%

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation (código da tela em Presentation: `Realm.Presentation.SystemScreens`)
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md` (UX de tela ainda não escrita: `design/ux/` não tem documento das telas de sistema)
**Requirement**: `TR-bootstrap-006`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-013: UI de runtime — HUD, telas de sistema e inventário (com ADR-003 para `UiTime`)
**ADR Decision Summary**: Telas de sistema em UI Toolkit de runtime, um `UIDocument` por tela em painel `ScreenSpaceOverlay` definido como asset; carregamento, derrota, erro e o véu do fade ficam no `PS_Sistema` (`sortingOrder` 200), atualizados por apresentador explícito na etapa 7 do `LateUpdate` em tempo real de interface.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Referência local `modules/ui.md` é de 6.3. `UIDocument.m_PanelSettings` precisa ficar serializado por `SerializedObject` e asset recarregado (emenda do spike do ADR-013); a validação recusa `fileID: 0`. Mostrar/ocultar por `style.display`, nunca `UIDocument.enabled`. Prioridade de seletores de tema mudou no 6.7 (resumo): conferir o `RealmTheme.tss`.

**Control Manifest Rules (this layer)**:
- Required: menus, fades e telas de carga usam `UiTime`
- Forbidden: `Canvas` (UGUI), `Text`/`Image` de UGUI
- Required (Presentation, ADR-013): `PanelSettings` e `UIDocument` como assets versionados; UI só dentro de `IUiFrameDriver.LateTick`; nenhum `EventSystem` em cena

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 22, parte da tela de carregamento (o critério 22 cobre as quatro telas e foi dividido em uma story por tela):*

- [ ] Captura da tela de carregamento retida em `production/qa/evidence/`, mostrando fundo escuro com indicador discreto de progresso (sem barra de porcentagem), o véu do fade para escuro neutro, textos com folga de +30% (locale `pt-BR-x-30`) e a tela em `PS_Sistema`, animada em `UiTime`

---

## Implementation Notes

*Do ADR-013 §1, §3, §9 e Implementation Guidelines; GDD Visual/Audio e UI Requirements:*

- `LoadingScreen` (UXML/USS + apresentador + view model) e `FadeVeil` no `PS_Sistema`. O véu usa a cor neutra escura; a cor exata é questão aberta do art-director (GDD Open Questions): usar um placeholder neutro e registrar.
- A tela informa ao `SceneTransitioner` o instante do primeiro quadro visível (`t_exibicao`, F2, story 016).
- Sem foco interativo na tela de carregamento (Carregando não tem mapa de UI); "navegável" aqui = nenhuma entrada vaza para o jogo.
- Textos pelo `ITextLocalizer` por chave; nenhum `Label` com largura fixa.
- Evidência: captura no Editor em 1080p (e uma em 720p) com o locale de +30%.

---

## Out of Scope

- Story 016: a lógica de tempo F2
- Story 029, 030, 031: as outras telas
- Base de UI (`Realm.Presentation.Ui`): `IUiFrameDriver`, `FocusController`, `PanelSettings`, `ITextLocalizer`, tema

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/Realm.Presentation.SystemScreens.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/LoadingScreen.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/LoadingScreen.uxml`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/LoadingScreen.uss`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/FadeVeil.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/SystemScreensInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Presentation/SystemScreens/LoadingScreenViewModelTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: tela de carregamento e fade (layout final depois da spec UX)
  - Manual check:
    - Setup: build de desenvolvimento ou Editor, locale `pt-BR-x-30`, uma carga forçada acima de `limiar_tela` (atraso de teste no participante de prontidão)
    - Verify: capturar o fade de saída no meio, a tela de carregamento visível e o fade de entrada; observar o indicador por 1 s com a escala de jogo em 0
    - Pass condition: fundo escuro; indicador de progresso discreto e sem barra nem número de porcentagem; véu do fade em escuro neutro (sem tom de cor); nenhum texto cortado ou sobreposto com +30%; a tela está no `PS_Sistema` (conferido no UI Toolkit Debugger) e o indicador se anima com a escala em 0 (prova de `UiTime`). Capturas retidas em `production/qa/evidence/` com nome `bootstrap-028-*`

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: captura retida da tela de carregamento e do véu do fade em `production/qa/evidence/` (1080p e 720p, locale +30%)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-016-duracao-da-transicao-f2.md`, base de UI `Realm.Presentation.Ui` (épico `ui-base`: `/create-epics layer: presentation` e `/create-stories` dele antes desta story; ADR-003 §4, decisão de 2026-12-25), UX das telas de sistema em `design/ux/` (a escrever com `/ux-design`)
- Unlocks: `production/epics/bootstrap/story-029-menu-de-pausa.md`
