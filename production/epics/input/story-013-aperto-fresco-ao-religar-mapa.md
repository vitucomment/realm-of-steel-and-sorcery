# Story 013: Com fraco segurado durante a pausa, ao fim da pausa nenhum pedido sai até soltar e apertar de novo, e a intenção de W segurado vale no primeiro quadro

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 10; States and Transitions "Bloqueado até soltar"; Edge Case "a janela perde o foco"; Acceptance Criterion 7)
**Requirement**: `TR-input-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5)
**ADR Decision Summary**: O Bootstrap liga e desliga os mapas por estado; o Input trata o que fica apertado através da troca (bordas da desativação descartadas, valores contínuos lidos no passo).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Ao religar um mapa, o Input System pode reenviar `started`/`performed` para botões já apertados (verificação 4 do ADR-003, não confirmada no 6.7); o reconhecedor precisa ignorá-los. Perda de foco: `Application.runInBackground = true` e o Windows pode não mandar a soltura.

**Control Manifest Rules (this layer)**:
- Required: gameplay consome entrada pelo buffer de bordas do Input (1)
- Forbidden: `wasPressedThisFrame` para gameplay (ADR-003)
- Guardrail: zero alocação no passo

---

## Acceptance Criteria

*Do GDD 1, critério 7 (regra 10), escopo desta story:*

- [ ] **GIVEN** fraco segurado durante a pausa, **WHEN** a pausa termina e o mapa `gameplay` é religado, **THEN** nenhum pedido sai enquanto o botão segue apertado nem na sua soltura, e o próximo aperto gera `fraco`; **AND** a intenção de W segurado vale no primeiro passo depois da pausa

---

## Implementation Notes

*Do GDD 1 (regra 10, estados) e ADR-003 §5:*

- Na notificação de religar o mapa (do `IInputMapSwitch` do Bootstrap ou do próprio `actionMap.enabled`), todo reconhecedor cujo botão esteja apertado (`IsPressed()` lido uma vez) vai para **Bloqueado até soltar**; a soltura o devolve a Solto sem gesto.
- Vale para fim da pausa, fim do carregamento e volta da Derrota.
- **Mesmo código, mesma story:** a perda de foco (borda do GDD 1) usa o mesmo caminho: ao perder o foco o Input zera os botões (estado Solto, sem gesto) e, ao voltar, a religação aplica o bloqueio. A inscrição em `Application.focusChanged` é desinscrita no `Dispose` (ADR-003, eventos estáticos). Um caso de teste cobre a perda de foco.
- Intenção não é afetada: é contínua e lida no passo (story 009).

---

## Out of Scope

- Story 004: descarte do `canceled` da desativação
- Story 014: `fim_bloqueio` na pausa
- Pausa por foco no Bootstrap (épico `bootstrap`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Gestures/GestureRecognizer.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Gestures/FreshPressGate.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/FreshPressTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/FreshPressRebindMapTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: aperto fresco ao religar o mapa; intenção vale na hora
  - Núcleo (EditMode, CI): reconhecedores com `IsPressed` falso e notificação de religar mapa
  - Given: Fraco apertado (IsPressed verdadeiro) e W segurado quando chega a notificação de religar `gameplay` no fim da pausa, com `started`/`performed` reenviados
  - When: rodam passos com Fraco ainda apertado e depois a soltura
  - Then: nenhum pedido sai nem com o botão apertado nem na soltura; o reconhecedor passa por Bloqueado até soltar → Solto; o próximo aperto gera `fraco`; no primeiro passo após religar a intenção de W tem intensidade 1
  - Edge cases: perda de foco zera os botões sem gesto e a volta aplica o mesmo bloqueio; o mesmo vale para fim do carregamento e volta da Derrota; a inscrição em `Application.focusChanged` some no `Dispose`
  - Adaptador (PlayMode, Editor com foco): `InputTestFixture` confirma no 6.7 se religar reenvia `started`; registrar a observação

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/FreshPressTests.cs`: must exist and pass; `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/FreshPressRebindMapTests.cs` (Editor com foco): must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-004-canceled-da-desativacao-descartado.md`, `production/epics/input/story-010-toque-sem-segurar-no-quadro-do-aperto.md`; `production/epics/bootstrap/story-023-mapas-de-acao-por-estado.md`, `production/epics/bootstrap/story-002-pausa-por-pedidos-e-foco.md`
- Unlocks: None
