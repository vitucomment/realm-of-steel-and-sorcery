# Story 020: Com a câmera em yaw de 90°, o Input que lê o yaw publicado transforma "para a frente" no analógico em +X no mundo

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 3; critério 15, entre sistemas 2 → 1)
**Requirement**: `TR-camera-003` (yaw publicado ao Input)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 8, com as emendas C3 e C12 e a emenda 2026-12-25, decisão 19+29)
**ADR Decision Summary**: O rig publica `ICameraState.Yaw` (graus, mundo) no `LateUpdate`; na simulação, só o Input (1) lê esse valor, na etapa 1 do passo seguinte, e o copia para `InputStepSnapshot.CameraYawDeg`, lido por `IInputSnapshotReader.Current` (Abstractions).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Teste de integração em EditMode: o asmdef de teste pode referenciar `Realm.Core.Camera` e `Realm.Core.Input` (os módulos não se referenciam). Sem dispositivo real: a leitura do analógico vem de um valor injetado no montador do `InputStepSnapshot`.

**Control Manifest Rules (this layer)**:
- Required: na simulação, só o Input (1) lê o `ICameraState` (o publicado no último `LateUpdate`), na etapa 1, ao montar o instantâneo; Frame data e Locomoção leem o yaw pelo instantâneo (emendas C3 e C12)
- Forbidden: `Realm.Core.Input` e `Realm.Core.Camera` se referenciarem [input_camera_cross_reference]

---

## Acceptance Criteria

*Do GDD 2, critério 15:*

- [ ] **GIVEN** o rig com yaw de 90° publicado em `ICameraState.Yaw` no `LateUpdate`, **WHEN** a etapa 1 do passo seguinte monta o instantâneo com o analógico esquerdo em (0, 1) ("para a frente"), **THEN** a direção no mundo do instantâneo (`PlayerIntent.DirectionWorldXZ`) é +X (± 0,001), e a mesma leitura feita antes do `LateUpdate` ainda usa o yaw anterior

---

## Implementation Notes

*Do ADR-005 item 8 e emendas C3 e C12:*

- Convenção a fixar e documentar no `ICameraState`: yaw 0° olha para +Z, positivo gira de +Z para +X (o padrão da Unity). Com isso, yaw 90° → frente = +X. O GDD 1 (F2 do Input) confere o mesmo critério; as duas stories devem citar a mesma convenção.
- A câmera publica o yaw da pose final do quadro (depois da órbita e do seguimento), uma vez por `Update` do rig.
- O lado do Input (cópia para o `InputStepSnapshot` e transformação da direção em `MoveIntent.DirectionWorldXZ`, `Float2` unitária ou zero) é do épico `input`; o instantâneo e o `MoveIntent` são contratos de Abstractions (decisão 19+29), sem aresta Input → Locomoção. Esta story entrega o lado da câmera e o teste entre sistemas; se a story do Input ainda não existir, o teste fica com um montador mínimo de teste e é trocado pelo real quando ele chegar (anotar no teste).
- A câmera nunca gira o personagem (regra 3).

---

## Out of Scope

- Montagem do instantâneo de entrada e direção relativa à câmera (épico `input`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraYawToInputTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: yaw publicado vira direção no Input
  - Given: rig com yaw 90° publicado em `ICameraState.Yaw` no `LateUpdate` do quadro N (convenção documentada: 0° = +Z, positivo gira de +Z para +X)
  - When: a etapa 1 do passo seguinte monta o instantâneo com analógico esquerdo (0, 1)
  - Then: `PlayerIntent.DirectionWorldXZ` do instantâneo é (1, 0) (+X) ± 0,001
  - Given: yaw muda de 0° para 90° no quadro N → Then: uma montagem feita antes do `LateUpdate` de N usa 0° (frente = +Z); a feita depois usa 90°
  - Edge cases: yaw 0° → +Z; yaw −90° → −X; o tremor não altera o yaw publicado; a câmera não escreve rotação no personagem
  - Nota: sem a story do épico `input`, o teste usa um montador mínimo de teste, trocado pelo real quando existir (anotar no teste)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraYawToInputTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-001-orbita-proporcional-a-sensibilidade.md`; instantâneo de entrada com direção relativa à câmera do épico `input` (stories em criação, em `production/epics/input/`)
- Unlocks: None
