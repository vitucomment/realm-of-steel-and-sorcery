# Story 015: Com o Bootstrap em Carregando, qualquer tecla de gameplay apertada não gera pedido e a intenção é zero

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 2; States and Transitions; Acceptance Criterion 9)
**Requirement**: `TR-input-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5)
**ADR Decision Summary**: O `GameStateMachine` ativa os mapas por estado a partir de dados; em Carregando nenhum mapa de gameplay está ligado, e o Input nunca liga um mapa por conta própria.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Com o mapa desligado, o Input System não chama os callbacks; mas `ReadValue` de uma ação desligada devolve o padrão, e o leitor do teclado cru não deve contornar isso. O núcleo recebe "mapa gameplay ligado?" e zera a intenção explicitamente, sem depender só do Input System.

**Control Manifest Rules (this layer)**:
- Required: o Bootstrap liga e desliga os mapas; o Input segue o mapa ativo (GDD 1 regra 2)
- Forbidden: leitura de dispositivo fora do asset de ações (`Keyboard.current` direto no gameplay)
- Guardrail: zero alocação no passo

---

## Acceptance Criteria

*Do GDD 1, critério 9 (regra 2), escopo desta story:*

- [ ] **GIVEN** o Bootstrap em Carregando (mapa `gameplay` desligado), **WHEN** qualquer tecla de gameplay (WASD, botões de ação) é apertada, **THEN** nenhum pedido chega ao `IActionRequestSink`, nenhuma borda entra no buffer e o instantâneo publica `PlayerIntent` zero (`Intensity` 0, `Running` falso)

---

## Implementation Notes

*Do GDD 1 (tabela de situações) e ADR-003 §5:*

- A tabela de situações do GDD 1 vale como fixture do teste: Jogando com pausa, Carregando, Derrota e Menu principal → intenção zero, nenhum pedido.
- Intenção zero é o estado sem chamada: com o mapa desligado o Input não chama `IMoveIntentSink.SetIntent` (a intenção vale só no passo em que foi dada, TD 2026-12-25 #19), e o instantâneo traz `PlayerIntent` zerado.
- Durante Carregando o `SimulationLoop` pode nem rodar passos; o teste cobre os dois casos (sem passo e com passo manual).
- O estado do mapa vem do contrato de troca de mapas do Bootstrap (story 023 do épico `bootstrap`).

---

## Out of Scope

- Story 013: o que acontece ao religar o mapa
- Ativação de mapas (épico `bootstrap`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Snapshot/InputSnapshotBuilder.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/MapOffSilenceTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/LoadingStateInputTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: Carregando → nenhum pedido e intenção zero
  - Núcleo (EditMode, CI): fixture da tabela de situações do GDD 1 (Jogando com pausa, Carregando, Derrota, Menu principal)
  - Given: estado do mapa `gameplay` = desligado (Carregando) e teclas de gameplay (WASD, Fraco, Forte, Esquiva, Defesa, Shift) apertadas nas fontes falsas
  - When: (a) nenhum passo roda; (b) um passo manual roda
  - Then: o sink falso não recebe pedido; o buffer de bordas está vazio; o instantâneo publica `PlayerIntent` zero (`Intensity` 0, `Running` falso), mesmo com `ReadValue` falso devolvendo valor
  - Edge cases: a mesma asserção para cada linha da tabela de situações; ao religar o mapa vale a story 013
  - Adaptador (PlayMode, Editor com foco): `InputTestFixture` com o mapa desligado pelo contrato do Bootstrap; nenhum callback grava borda

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/MapOffSilenceTests.cs`: must exist and pass; `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/LoadingStateInputTests.cs` (Editor com foco): must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-004-canceled-da-desativacao-descartado.md`, `production/epics/input/story-009-instantaneo-de-entrada-e-correndo.md`, `production/epics/bootstrap/story-023-mapas-de-acao-por-estado.md`
- Unlocks: None
