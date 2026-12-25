# Story 016: Com esquema Teclado+Mouse, o analógico do controle acima de 0.3 troca o esquema ativo para Controle e avisa o HUD no mesmo quadro, e a 0.2 nada muda

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 3; Edge Case "o esquema muda no meio de um `segurar`"; Acceptance Criterion 10)
**Requirement**: `TR-input-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5, troca automática de esquema), com ADR-013 §9 (`IUiCommandSource` expõe o esquema ativo)
**ADR Decision Summary**: O esquema ativo é o do último dispositivo que passou de `limiar_atividade` (eixo) ou teve um botão apertado; os dois esquemas funcionam sempre. O esquema ativo chega à UI por `IUiCommandSource` como `InputSchemeKind`, com troca no mesmo quadro (GDD 50, CA 9).
**ADR Version**: ADR-003 2026-12-25; ADR-013 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Detecção por atividade de dispositivo: não usar `PlayerInput`/troca automática de control scheme do Input System (ela desliga o outro esquema, e a regra 3 quer os dois ativos). Ler a atividade das próprias ações (`activeControl.device`) ou de `InputSystem.onEvent` filtrado; o limiar vem de dados. O núcleo (`ActiveSchemeTracker`) é C# puro alimentado por (dispositivo, magnitude, botão?) e testável em EditMode.

**Control Manifest Rules (this layer)**:
- Required: os dois esquemas sempre funcionam; o esquema ativo só muda ícones, textos e a forma de leitura (GDD 1 regra 3)
- Forbidden: `Unity.InputSystem` fora do Input (a UI lê só `InputSchemeKind`, ADR-007 matriz)
- Guardrail: zero alocação por quadro

---

## Acceptance Criteria

*Do GDD 1, critério 10 (regra 3), escopo desta story:*

- [ ] **GIVEN** esquema ativo Teclado+Mouse, **WHEN** o analógico do controle passa de |v| = 0.3 (`limiar_atividade`), **THEN** o esquema ativo vira Controle e `IUiCommandSource` informa `InputSchemeKind.Gamepad` no mesmo quadro. **WHEN** o analógico só passa de 0.2, **THEN** o esquema não muda

---

## Implementation Notes

*Do GDD 1 (regra 3) e ADR-013 §9:*

- Qualquer botão apertado conta como atividade (sem limiar); eixos (analógicos, gatilhos, delta de mouse) usam `limiar_atividade`. Para o mouse, definir a escala do delta que equivale ao limiar e registrar (o GDD não fixa).
- A troca de esquema não interrompe gestos em curso: cada botão tem seu reconhecedor (borda do GDD 1, story 011).
- O `RumbleService` (stories 019–020) lê o esquema e o controle ativo deste rastreador; nunca `Gamepad.current`.
- A borda "controle desconecta fora de Jogando → esquema volta ao teclado" fica com o tratamento de desconexão (TR-input-004, Vertical Slice).

---

## Out of Scope

- Story 018: rótulos de tecla e gestos de UI no `IUiCommandSource`
- Ícones no HUD (épico do HUD, GDD 50)
- Controle desconectado (Vertical Slice)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Schemes/ActiveSchemeTracker.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Schemes/DeviceActivityAdapter.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/ActiveSchemeTrackerTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/SchemeSwitchDeviceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: troca automática de esquema por `limiar_atividade`
  - Núcleo (EditMode, CI): `ActiveSchemeTracker` alimentado por (dispositivo, magnitude, botão?)
  - Given: esquema ativo Teclado+Mouse e `limiar_atividade` 0.3 da definição
  - When: o analógico do controle chega a |v| = 0.31
  - Then: o esquema vira Controle e `IUiCommandSource` informa `InputSchemeKind.Gamepad` no mesmo quadro
  - When: (estado inicial de novo) o analógico só chega a 0.2
  - Then: o esquema continua Teclado+Mouse
  - Edge cases: exatamente 0.3 não troca ("passa de" = maior que); qualquer botão do controle troca sem limiar; tecla ou clique volta para Teclado+Mouse; delta de mouse usa a escala registrada na implementação; gesto em curso não é interrompido; sem alocação por quadro
  - Adaptador (PlayMode, Editor com foco): gamepad virtual do `InputTestFixture` move o analógico a 0.31 e a 0.2; os dois esquemas continuam lendo

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/ActiveSchemeTrackerTests.cs`: must exist and pass; `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/SchemeSwitchDeviceTests.cs` (Editor com foco): must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-001-asset-de-acoes-e-assembly-do-input.md`, `production/epics/input/story-002-definicao-de-dados-do-input.md`; `InputSchemeKind` em `production/epics/estrutura/story-002-realm-foundation-abstractions.md`
- Unlocks: `production/epics/input/story-018-ui-command-source.md`, `production/epics/input/story-019-vibracao-escala-teto-e-pausa.md`
