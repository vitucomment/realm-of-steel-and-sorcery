# Story 017: O ICameraInputSource entrega o delta de ponteiro acumulado e o valor atual do analógico em `ConsumeOrbit()` e cada borda de trava (aperto e soltura) uma única vez, com `IsLockHeld`, fora do buffer de gameplay e sem referência a Realm.Core.Camera

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 11; Interactions: Câmera)
**Requirement**: `TR-input-???` — o registro não tem TR para os sinais crus da câmera (regra 11); o contrato vem do ADR-005 (registro `camera_input`); ver relatório
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (emenda C3)
**ADR Decision Summary**: A entrada de quadro da câmera é separada do buffer de gameplay: o Input implementa `ICameraInputSource` (Abstractions), com bordas gravadas por callback e consumidas uma vez; contrato do lote 2026-12-25 (#27): `CameraOrbitInput ConsumeOrbit()` (`Float2 PointerDelta` acumulado no quadro, `Float2 StickValue` atual), `ConsumeLockPressed()`, `ConsumeLockReleased()`, `IsLockHeld`; o `CameraRig` consome no `LateUpdate`. Input e Câmera não se referenciam.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Delta do mouse e analógico direito chegam em unidades diferentes; o contrato entrega "unidades do mapa" e sensibilidade/inversão são da câmera (GDD 1 regra 11). O analógico direito é entregue como valor atual (`StickValue`, sem integrar): o rig o integra com `uiDelta`. A sensibilidade por dispositivo é da câmera, que escolhe o esquema ativo por `InputSchemeKind` (do `IUiCommandSource`, story 018).

**Control Manifest Rules (this layer)**:
- Required: a entrada da câmera passa por `ICameraInputSource` — ADR-005 (C3, C12)
- Forbidden: `Realm.Core.Input` e `Realm.Core.Camera` se referenciando [input_camera_cross_reference]
- Guardrail: zero alocação por quadro

---

## Acceptance Criteria

*Do ADR-005 (emenda C3) e GDD 1 regra 11, escopo desta story:*

- [ ] Com três deltas de ponteiro gravados num quadro, `ConsumeOrbit().PointerDelta` devolve a soma e a leitura seguinte devolve (0, 0), com `StickValue` igual ao valor atual do analógico; um aperto de trava faz `ConsumeLockPressed()` devolver verdadeiro uma vez e falso nas leituras seguintes, uma soltura faz `ConsumeLockReleased()` devolver verdadeiro uma vez, e `IsLockHeld` é verdadeiro entre o aperto e a soltura; com o mapa `gameplay` desligado, `IsLockHeld` é falso e `StickValue` é zero; nenhuma dessas bordas aparece no buffer de gameplay; e o asmdef `Realm.Core.Input` não referencia `Realm.Core.Camera` (`Check-Assemblies.ps1` verde)

---

## Implementation Notes

*Do ADR-005 (Key Interfaces) e GDD 1 regra 11:*

- `CameraInputSource : ICameraInputSource` com acumulador de órbita e bordas de trava próprias, separados do `InputEdgeBuffer` (story 003).
- `ConsumeSwitchGesture` saiu do contrato: a detecção do gesto F2 de troca de alvo é do rig da câmera, com os limiares da câmera, sobre o mesmo `CameraOrbitInput` (o Input não detecta nem decide o alvo).
- Com o mapa `gameplay` desligado (pausa), o acumulador zera, nenhuma borda é gravada, `IsLockHeld` devolve falso e `StickValue` devolve zero.
- Teste EditMode alimentando o acumulador por métodos internos (sem dispositivo).

---

## Out of Scope

- Sensibilidade, inversão, modo da trava e escolha de alvo (épico `camera`)
- Story 009: leitura do `ICameraState` (o caminho de volta, 2 → 1)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Camera/CameraInputSource.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/CameraInputSourceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `ICameraInputSource` com consumo único, separado do gameplay
  - Given: `CameraInputSource` alimentado por métodos internos com três deltas de ponteiro (1, 0), (0.5, 0.5), (−0.25, 0) no quadro e o analógico direito em (0.3, −0.2)
  - When: `ConsumeOrbit()` é chamado duas vezes
  - Then: a primeira devolve `PointerDelta` (1.25, 0.5) e `StickValue` (0.3, −0.2); a segunda devolve `PointerDelta` (0, 0) e o `StickValue` atual
  - Given: um aperto de trava gravado, depois a soltura
  - Then: `ConsumeLockPressed()` devolve verdadeiro uma vez e falso nas leituras seguintes; `IsLockHeld` é verdadeiro entre o aperto e a soltura; `ConsumeLockReleased()` devolve verdadeiro uma vez e falso depois; o `InputEdgeBuffer` de gameplay não contém nenhuma dessas bordas
  - Given: o asmdef `Realm.Core.Input`
  - Then: não referencia `Realm.Core.Camera` e `Check-Assemblies.ps1` sai com 0
  - Edge cases: com o mapa `gameplay` desligado o acumulador zera, nada é gravado, `IsLockHeld` devolve falso e `StickValue` devolve (0, 0); dois apertos de trava antes da leitura (registrar se viram um ou dois; o contrato do ADR-005 decide); `ConsumeSwitchGesture` não existe no contrato; sem alocação

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/CameraInputSourceTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-001-asset-de-acoes-e-assembly-do-input.md`; `ICameraInputSource` em `production/epics/estrutura/story-002-realm-foundation-abstractions.md`
- Unlocks: consumo pelo `CameraRig` no épico camera (`production/epics/camera/`)
