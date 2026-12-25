# Story 031: Captura retida da tela de erro, com a mensagem nomeando o serviço ou a cena, Tentar de novo e Sair, foco inicial definido e folga de 30%

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation (código da tela em Presentation: `Realm.Presentation.SystemScreens`)
> **Type**: UI
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md` (UX de tela ainda não escrita em `design/ux/`)
**Requirement**: `TR-bootstrap-006`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-013: UI de runtime — HUD, telas de sistema e inventário (com ADR-003)
**ADR Decision Summary**: A tela de erro é um `UIDocument` no `PS_Sistema`; "Tentar de novo" e "Sair" saem por `IUiSystemRequests` como transições do Bootstrap.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Confirmação por `NavigationSubmitEvent`. Navegação testada no Editor com foco ou no player.

**Control Manifest Rules (this layer)**:
- Forbidden: `Canvas` (UGUI); `EventSystem` em cena
- Required (Presentation, ADR-013): toda tela declara foco inicial; modais prendem o foco

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 22, parte da tela de erro:*

- [ ] Captura da tela de erro retida em `production/qa/evidence/`, mostrando a mensagem com o nome do serviço ou da cena ("Falha ao iniciar: [serviço]", "Cena desconhecida: [id]" ou "Carregamento não concluído: [participante]"), as opções Tentar de novo e Sair com foco inicial definido, navegação por teclado e controle e textos com folga de +30%

---

## Implementation Notes

*Do GDD UI Requirements, tabela de estados (Erro) e Edge Cases de Inicialização e carga:*

- A mensagem vem do motivo do `StateChanged` para Erro; o mesmo texto já está no log (stories 011, 019, 020).
- Tentar de novo = recarregar a última cena pedida; Sair = Encerrar.
- Foco inicial em Tentar de novo; questão em aberto sobre "Tentar de novo" em erro de inicialização (sem cena pedida) registrada na story 011.
- Três capturas, uma por tipo de mensagem.

---

## Out of Scope

- Stories 011, 019 e 020: a lógica de cada erro

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/ErrorScreen.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/ErrorScreen.uxml`
- `realm-of-steel-and-sorcery/Assets/Game/Presentation/SystemScreens/ErrorScreen.uss`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Presentation/SystemScreens/ErrorScreenViewModelTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: tela de erro (layout final depois da spec UX)
  - Manual check:
    - Setup: locale `pt-BR-x-30`, teclado e controle conectados; três provocações: serviço obrigatório falso que falha, pedido de cena inexistente pelo debug, participante travado com `timeout_carregamento` = 10 s
    - Verify: capturar a tela em cada um dos três casos; navegar com teclado e com o controle; acionar Tentar de novo e Sair
    - Pass condition: a mensagem nomeia o item em cada caso ("Falha ao iniciar: [serviço]", "Cena desconhecida: [id]", "Carregamento não concluído: [participante]"); só as opções Tentar de novo e Sair, com o foco inicial definido e visível; teclado e controle alternam entre elas e acionam a focada; nenhum texto cortado com +30%, inclusive com nome longo de serviço. Três capturas retidas em `production/qa/evidence/` com nome `bootstrap-031-*`
  - Automatizado de apoio: `ErrorScreenViewModelTests` confirma a mensagem montada para os três motivos

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: três capturas retidas da tela de erro (serviço, cena, participante) em `production/qa/evidence/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-011-servico-obrigatorio-falha.md`, `production/epics/bootstrap/story-019-timeout-de-prontidao.md`, `production/epics/bootstrap/story-020-cena-inexistente.md`, `production/epics/bootstrap/story-021-encerrar-com-timeout-dos-ouvintes.md`, `production/epics/bootstrap/story-030-tela-de-derrota.md`, base de UI `Realm.Presentation.Ui` (épico `ui-base`, a criar e quebrar em stories antes desta), UX das telas de sistema em `design/ux/` (`/ux-design`, antes desta story)
- Unlocks: `production/epics/bootstrap/story-032-extensao-devtools-do-bootstrap.md`
