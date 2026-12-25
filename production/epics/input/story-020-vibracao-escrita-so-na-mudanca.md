# Story 020: O RumbleService escreve no motor só quando o valor muda além de epsilon_motor ou na transição para 0, zera o controle anterior na troca, e escreve 0 na construção e no Dispose, com InputSystem.ResetHaptics no Dispose

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 13, emenda de 2026-12-25)
**Requirement**: `TR-input-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-015: Vibração do controle (§3, Implementation Guidelines)
**ADR Decision Summary**: `SetMotorSpeeds` envia um comando a cada chamada; o serviço guarda o último valor e só escreve quando a diferença passa de `epsilon_motor = 0,01` ou na transição para 0 (uma vez). Para parar usa `SetMotorSpeeds(0, 0)`, nunca só `ResetHaptics()` do aparelho. Na troca de esquema/controle, o anterior recebe 0 antes do novo. Escreve 0 na construção e no `Dispose`, e chama `InputSystem.ResetHaptics()` no `Dispose`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Verificações abertas do ADR-015: (1) Xbox/DualSense vibram com `SetMotorSpeeds` no 6000.7.1f1 (DualSense por Bluetooth provavelmente não, `FIXME` no pacote; a barra de luz pode apagar); (2) motores param ao sair do Play Mode; (3) controle reconectado não volta a vibrar com valor antigo. Esta story cobre a lógica com motor falso; as verificações de hardware vão para a evidência manual da story 024.

**Control Manifest Rules (this layer)**:
- Required: escrita só na mudança além de `epsilon_motor` ou na transição para 0; 0 na construção e no `Dispose`; `InputSystem.ResetHaptics()` no `Dispose` — ADR-015
- Forbidden: parar um controle só com `Gamepad.ResetHaptics()`; `PauseHaptics`/`ResumeHaptics` [rumble_resumed_after_pause]
- Guardrail: uma comparação por quadro; comando ao dispositivo só na mudança

---

## Acceptance Criteria

*Do ADR-015 §3, escopo desta story:*

- [ ] Com `IGamepadMotor` falso contando chamadas: a sequência de quadros 0.5, 0.505, 0.5, 0.0, 0.0 gera exatamente 2 escritas (0.5 e 0); ao trocar do controle A para o B com A vibrando, A recebe (0, 0) antes de B receber qualquer valor; a construção escreve 0 no controle ativo; e o `Dispose` escreve 0 e chama o reset global de háptica uma vez

---

## Implementation Notes

*Do ADR-015 §3 e Implementation Guidelines:*

- `epsilon_motor` = 0,01 (constante de regra do ADR, não knob do jogador; se o game-designer quiser em dados, vai para `InputTuningDef`).
- O reset global (`InputSystem.ResetHaptics()`) fica atrás do mesmo adaptador (`IGamepadMotor.ResetAll()` ou um `IHapticsReset` interno) para o teste contar a chamada.
- Desconexão do controle ativo: soltar a referência sem chamar nada nele (ADR-015 §3); o resto da desconexão é do Vertical Slice.
- Inscrição em `InputSystem.onDeviceChange` (se usada para a desconexão) desinscrita no `Dispose` (ADR-003, eventos estáticos).

---

## Out of Scope

- Story 019: fórmula, esquema e pausa
- Verificação em hardware (story 024, evidência manual)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Rumble/RumbleService.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Rumble/GamepadMotorAdapter.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/RumbleServiceWriteTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: escrita só na mudança, troca de controle, construção e `Dispose`
  - Given: `IGamepadMotor` falso contando chamadas por controle e `IHapticsReset` falso; contador zerado depois da escrita de construção
  - When: quadros 0.5, 0.505, 0.5, 0.0, 0.0
  - Then: exatamente 2 escritas: 0.5 e 0
  - Given: controle A vibrando a 0.5 e troca do controle ativo para B
  - Then: A recebe (0, 0) antes de B receber qualquer valor
  - Given: uma instância nova
  - Then: a construção escreve 0 no controle ativo
  - When: `Dispose`
  - Then: escreve 0 e o reset global de háptica é chamado uma vez
  - Edge cases: 0.5 → 0.511 escreve (diferença > 0.01); desconexão do ativo solta a referência sem chamar nada nele; sem controle ativo na construção não escreve; verificações de hardware vão para a story 024

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/RumbleServiceWriteTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-019-vibracao-escala-teto-e-pausa.md`
- Unlocks: `production/epics/input/story-021-estado-limpo-sem-recarga-de-dominio.md`
