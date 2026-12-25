# Story 030: Captura retida da tela de derrota, dessaturada, com vinheta e sem vermelho, texto central sobre a cena e dica "Continuar" depois de t_derrota_min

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
**ADR Decision Summary**: A tela de derrota é um `UIDocument` no `PS_Sistema`; a dessaturação é do Volume do mundo (o texto da tela não é dessaturado), e "Continuar" sai por `IUiSystemRequests`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: A dessaturação e a vinheta vêm de um Volume do URP (pós-processamento, antes dos painéis; ADR-013 §2), cuja autoria pode ser do épico de renderização (ADR-016). Os painéis nunca passam pelo pós-processamento.

**Control Manifest Rules (this layer)**:
- Required: menus, fades e telas usam `UiTime`
- Forbidden: `Canvas` (UGUI)
- Required (Presentation, ADR-013): mostrar/ocultar por `style.display`; UI só no `LateTick`

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 22, parte da tela de derrota:*

- [ ] Captura da tela de derrota retida em `production/qa/evidence/`, mostrando a cena dessaturada até quase monocromática, com vinheta e sem vermelho (art bible, Seção 2), o único ponto quente âmbar da entrada da arena, o texto de derrota grande e centralizado sobre a cena (sem corte para preto), a dica "Continuar" visível só depois de `t_derrota_min` e textos com folga de +30%

---

## Implementation Notes

*Do GDD Visual/Audio ("Tela de derrota"), UI Requirements e regra 14; ADR-013 §2 e §3:*

- A dica "Continuar" aparece quando o `DefeatController` (story 022) libera o aperto; a tela só lê esse estado pelo `UiFrame` e envia o comando por `IUiSystemRequests`.
- Os contadores usam `UiDelta`; a dessaturação de ≈ 0,5 s acompanha `t_congelar_derrota`.
- Foco: a única ação é "continuar" (Submit); não há outro elemento focável.
- O ponto âmbar é um elemento do mundo (a entrada da arena), não da UI; se ainda não existir na arena de teste, registrar na evidência.
- Duas capturas: antes e depois de `t_derrota_min`.

---

## Out of Scope

- Story 022: timers e lógica de continuar
- Épico de renderização (ADR-016): o Volume de dessaturação, se não existir ainda (usar um Volume de teste e registrar)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/DefeatScreen.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/DefeatScreen.uxml`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/DefeatScreen.uss`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Presentation/SystemScreens/DefeatScreenViewModelTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: tela de derrota (layout final depois da spec UX e do art bible)
  - Manual check:
    - Setup: arena com a luz âmbar da entrada (placeholder aceito), locale `pt-BR-x-30`, morte forçada pelo painel de debug
    - Verify: capturar em ~1.0 s depois da entrada em Derrota (antes de `t_derrota_min`) e em ~2.0 s (depois)
    - Pass condition: a cena continua visível (sem corte para preto), dessaturada até quase monocromática, com vinheta; nenhum vermelho na imagem; a entrada da arena é o único ponto quente âmbar; texto de derrota grande e centralizado; a dica "Continuar" ausente na captura de 1.0 s e presente na de 2.0 s; nenhum texto cortado com +30%. Capturas retidas em `production/qa/evidence/` com nome `bootstrap-030-*`
  - Automatizado de apoio: `DefeatScreenViewModelTests` confirma que a dica fica oculta antes de `t_derrota_min` e visível depois

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: duas capturas retidas da tela de derrota (antes e depois de `t_derrota_min`) em `production/qa/evidence/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-022-derrota-e-continuar-f3.md`, `production/epics/bootstrap/story-029-menu-de-pausa.md`, base de UI `Realm.Presentation.Ui` (épico `ui-base`, a criar e quebrar em stories antes desta), UX das telas de sistema em `design/ux/` (`/ux-design`, antes desta story)
- Unlocks: `production/epics/bootstrap/story-031-tela-de-erro.md`
