# Story 017: O ICameraInputSource entrega o delta de órbita acumulado desde a última leitura e cada borda de trava uma única vez, fora do buffer de gameplay e sem referência a Realm.Core.Camera

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 11; Interactions: Câmera)
**Requirement**: `TR-input-???` — o registro não tem TR para os sinais crus da câmera (regra 11); o contrato vem do ADR-005 (registro `camera_input`); ver relatório
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (emenda C3)
**ADR Decision Summary**: A entrada de quadro da câmera é separada do buffer de gameplay: o Input implementa `ICameraInputSource` (Abstractions), com bordas gravadas por callback e consumidas uma vez, e delta de órbita acumulado desde a última leitura; o `CameraRig` consome no `LateUpdate`. Input e Câmera não se referenciam.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Delta do mouse e analógico direito chegam em unidades diferentes; o contrato entrega "unidades do mapa" e sensibilidade/inversão são da câmera (GDD 1 regra 11). O analógico direito, por ser contínuo, é integrado por tempo real de interface (`ctx.time`/delta de quadro de UI); definir na implementação se o Input entrega velocidade × dt ou valor cru por quadro e registrar com o dono da câmera.

**Control Manifest Rules (this layer)**:
- Required: a entrada da câmera passa por `ICameraInputSource` — ADR-005 (C3, C12)
- Forbidden: `Realm.Core.Input` e `Realm.Core.Camera` se referenciando [input_camera_cross_reference]
- Guardrail: zero alocação por quadro

---

## Acceptance Criteria

*Do ADR-005 (emenda C3) e GDD 1 regra 11, escopo desta story:*

- [ ] Com três deltas de órbita gravados num quadro, `ConsumeOrbitDelta()` devolve a soma e a leitura seguinte devolve (0, 0); um aperto de trava faz `ConsumeLockPressed()` devolver verdadeiro uma vez e falso nas leituras seguintes; nenhuma dessas bordas aparece no buffer de gameplay; e o asmdef `Realm.Core.Input` não referencia `Realm.Core.Camera` (`Check-Assemblies.ps1` verde)

---

## Implementation Notes

*Do ADR-005 (Key Interfaces) e GDD 1 regra 11:*

- `CameraInputSource : ICameraInputSource` com acumulador de órbita e bordas de trava próprias, separados do `InputEdgeBuffer` (story 003).
- `ConsumeSwitchGesture(out Float2 direction)`: o gesto de troca de alvo é definido pelo GDD 2 (Câmera); ler a seção de troca de alvo do GDD 2 na implementação e repassar o gesto cru (o Input não decide o alvo). Se o GDD 2 não definir o gesto em termos de entrada, registrar a lacuna.
- Com o mapa `gameplay` desligado (pausa), o acumulador zera e nenhuma borda é gravada.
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
  - Given: `CameraInputSource` alimentado por métodos internos com três deltas de órbita (1, 0), (0.5, 0.5), (−0.25, 0) no quadro
  - When: `ConsumeOrbitDelta()` é chamado duas vezes
  - Then: a primeira devolve (1.25, 0.5) e a segunda (0, 0)
  - Given: um aperto de trava gravado
  - Then: `ConsumeLockPressed()` devolve verdadeiro uma vez e falso nas leituras seguintes; o `InputEdgeBuffer` de gameplay não contém nenhuma dessas bordas
  - Given: o asmdef `Realm.Core.Input`
  - Then: não referencia `Realm.Core.Camera` e `Check-Assemblies.ps1` sai com 0
  - Edge cases: com o mapa `gameplay` desligado o acumulador zera e nada é gravado; dois apertos de trava antes da leitura (registrar se viram um ou dois; o contrato do ADR-005 decide); `ConsumeSwitchGesture` repassa o gesto cru; sem alocação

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
