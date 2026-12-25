# Story 001: Com a câmera seguindo o jogador, um delta fixo no eixo X da órbita muda o yaw na proporção da sensibilidade no mesmo quadro, e no sentido oposto com a inversão ligada

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 2; critério 1)
**Requirement**: `TR-camera-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (itens 1, 2 e 9, com a emenda C3 e a emenda 2026-12-25, decisão 27)
**ADR Decision Summary**: `CameraRig` em C# (sem `MonoBehaviour`) recebe `Update(uiDelta, gameDelta)` do orquestrador; a órbita lê o `CameraOrbitInput` (`PointerDelta` acumulado no quadro e `StickValue` atual) por `ICameraInputSource.ConsumeOrbit()` (Abstractions) e usa o tempo de interface.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: O rig e a órbita não usam API de engine além de tipos do próprio módulo; `Realm.Core.Camera` tem engine (o `ILockOnCandidate` e o `CameraView` usam `Transform`), mas esta story só cria o asmdef, a configuração e a órbita.

**Control Manifest Rules (this layer)**:
- Required: a entrada da câmera passa por `ICameraInputSource` (ADR-005, emenda C3)
- Required: órbita em tempo de interface; seguimento, mistura e retorno em tempo de jogo
- Forbidden: `Realm.Core.Input` e `Realm.Core.Camera` se referenciarem [input_camera_cross_reference]

---

## Acceptance Criteria

*Do GDD 2, critério 1:*

- [ ] **GIVEN** a câmera seguindo o jogador, **WHEN** o eixo X do `PointerDelta` da órbita (`ICameraInputSource.ConsumeOrbit()`) recebe um delta fixo, **THEN** o yaw muda na proporção de `sensibilidade_x` no mesmo `Update` do rig; com `inverter_x` ligado, muda no sentido oposto (o mesmo vale para o eixo Y e o pitch, com `sensibilidade_y`/`inverter_y`)

---

## Implementation Notes

*Do ADR-005 §Decision 1, 2 e 9 e GDD 2, regra 2 e Tuning Knobs:*

- Primeira story do módulo: cria `Realm.Core.Camera.asmdef` em `Assets/Game/Core/Camera/` pelo template do ADR-007 (`autoReferenced: false`, referências `Realm.Shared` e `Realm.Foundation.Abstractions`; **nunca** `Realm.Core.Input`) e a linha dele na matriz `tools/ci/assembly-matrix.json`; acrescenta a referência do módulo ao asmdef de testes EditMode da camada Core.
- `CameraTuning` (struct simples) com todos os knobs da tabela Tuning Knobs do GDD 2, preenchida por um `CameraConfig` (`ScriptableObject` do módulo). O rig recebe `CameraTuning` por construtor; nenhum valor de jogo fica fixo no código.
- `CameraOrbit.Apply(Float2 pointerDelta, in CameraTuning)` soma `pointerDelta.X × sensibilidade_x × (inverter_x ? −1 : 1)` ao yaw. A rotação feita pelo jogador **não** é suavizada (Game Feel: no máximo 1 quadro).
- No MVP, sensibilidade e inversão vêm do `CameraConfig`; a partir do Vertical Slice, das Configurações (53). Deixe a leitura atrás de um parâmetro do rig, não de um singleton.
- A entrada de órbita chega por `CameraOrbitInput` (decisão 27, ADR-005): `PointerDelta` é o delta do mouse acumulado no quadro, e `StickValue` é o valor atual do analógico direito, integrado pelo rig com `uiDelta` (a integração é coberta na story 005). Mouse e controle têm sensibilidade separada; aqui vale `sensibilidade_x/y` para o `PointerDelta`. O knob de sensibilidade do analógico não está na tabela Tuning Knobs do GDD 2 (ver relatório); o esquema ativo vem de `InputSchemeKind` (`IUiCommandSource`).
- O teste usa uma fonte falsa de `ICameraInputSource` (array pré-carregado de `CameraOrbitInput`) e chama `CameraRig.Update(uiDelta, gameDelta)` direto.

---

## Out of Scope

- Story 002: limite do pitch
- Story 003: suavização do seguimento (F4)
- Story 006: chamada pelo orquestrador e `CameraView`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/Realm.Core.Camera.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraTuning.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraConfig.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraOrbit.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraOrbitTests.cs`
- `tools/ci/assembly-matrix.json` (linha `Realm.Core.Camera`)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: órbita proporcional à sensibilidade, com inversão
  - Given: `CameraRig` com `CameraTuning` (sensibilidade_x 1,0, inverter_x falso), yaw 0 e fonte falsa de `ICameraInputSource` com `PointerDelta` (10, 0) num quadro
  - When: `CameraRig.Update(uiDelta, gameDelta)` roda uma vez
  - Then: yaw = 10 × 1,0 nesse mesmo `Update` (sem suavização: nada sobra para o quadro seguinte)
  - Given: sensibilidade_x 2,5 e o mesmo delta → Then: yaw = 25; com inverter_x ligado → yaw = −25
  - Given: delta (0, 10) com sensibilidade_y 1,5 → Then: pitch muda 15 (dentro dos limites); com inverter_y → −15
  - Edge cases: delta zero não muda yaw nem pitch; os eixos não vazam um no outro (delta só em X não muda pitch); sensibilidade nos extremos da faixa (0,1 e 5) aplica proporção exata; valores lidos do `CameraTuning` injetado, nunca constantes no código
  - Contrato: `ICameraInputSource.ConsumeOrbit()` (emenda 2026-12-25 do ADR-005); o teste usa a fonte falsa que devolve `CameraOrbitInput`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraOrbitTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/estrutura/story-002-realm-foundation-abstractions.md`, `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`, `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`
- Unlocks: `production/epics/camera/story-002-pitch-limitado.md`, `production/epics/camera/story-003-seguimento-f4-independente-de-fps.md`, `production/epics/camera/story-005-orbita-em-tempo-real-no-hit-stop.md`, `production/epics/camera/story-010-registro-de-candidatos.md`
