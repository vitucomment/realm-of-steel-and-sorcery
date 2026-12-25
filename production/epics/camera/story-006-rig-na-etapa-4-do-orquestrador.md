# Story 006: Com o orquestrador do LateUpdate, o CameraRig roda uma vez por quadro na etapa 4, depois da interpolação e da pose, seguindo o ponto de câmera no filho visual, sem Update próprio

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 1; sem critério próprio: cobre o "rodando após a interpolação visual" do TR)
**Requirement**: `TR-camera-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (itens 1 e 3), com ADR-003 §4 (etapa 4 do `LateUpdate`)
**ADR Decision Summary**: O orquestrador do ADR-003 chama `CameraRig.Update(uiDelta, gameDelta)` depois da pose; o `CameraView` (MonoBehaviour fino) escreve no Transform da `Camera`; o ponto de câmera é filho do filho visual interpolado do jogador.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode com cena de teste mínima (GameRoot de teste, um ator com raiz de simulação + filho visual). O `CameraView` não pode ter `Update`/`LateUpdate`; a ordem vem só do orquestrador (`DefaultExecutionOrder` dele, ADR-003).

**Control Manifest Rules (this layer)**:
- Required: a câmera é atualizada só pelo orquestrador, depois da pose (etapa 4 do `LateUpdate`)
- Required: ponto de seguimento e pontos de trava ficam no filho visual interpolado
- Forbidden: `Update`/`LateUpdate` próprio da câmera [camera_own_update]
- Forbidden: a câmera escrever em estado de simulação ou rodar dentro do passo

---

## Acceptance Criteria

*Do ADR-005 itens 1 e 3 e ADR-003 §4 (sem critério próprio no GDD):*

- [ ] **GIVEN** a cena de teste com o orquestrador do `LateUpdate` e um jogador com raiz de simulação e filho visual interpolado, **WHEN** vários quadros rodam com 0, 1 e 2 passos de simulação, **THEN** o `CameraRig.Update` é chamado exatamente uma vez por quadro, depois da interpolação e da pose e antes do despachante, o ponto seguido é o ponto de câmera do filho visual (não a raiz), e nenhum tipo do módulo declara `Update`, `LateUpdate` ou `FixedUpdate`

---

## Implementation Notes

*Do ADR-005 §Decision 1 e 3 e ADR-003 §4:*

- `CameraView : MonoBehaviour` só guarda a `Camera` e aplica a pose calculada pelo rig (`ApplyPose`); o `CameraInstaller` (`IServiceInstaller`, ADR-007) cria o rig, registra `ICameraState` e `ICameraShake` e entrega o rig ao orquestrador como participante da etapa 4.
- O ponto de câmera (`CameraFollowPoint`, altura do ombro) é um Transform filho do filho visual do jogador; o adaptador implementa `IFollowTarget` lendo esse Transform no `LateUpdate`. Debug (56) pode trocar o alvo de seguimento (story 026).
- A prova de ordem usa participantes falsos das etapas 1, 2 e 6 que anotam a sequência num array pré-alocado, como na story 007 do épico `bootstrap`.
- A ausência de métodos de ciclo de vida é checada por reflexão sobre os tipos do assembly `Realm.Core.Camera` no próprio teste (ou pela varredura de padrões proibidos, se o épico `estrutura` já a tiver).
- A câmera nunca lê a Locomoção nem o Input para seguir (nota TD A4, regra 1).

---

## Out of Scope

- Ordem do orquestrador em si (épico `bootstrap`)
- Story 008: corte ao entrar em Jogando
- Story 009: colisão

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraView.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraFollowPoint.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Camera/CameraOrchestrationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: rig na etapa 4, seguindo o filho visual
  - Given: cena de teste PlayMode com o orquestrador do `LateUpdate`, participantes falsos das etapas 1, 2 e 6 anotando num array pré-alocado, e um jogador com raiz de simulação e filho visual interpolado com `CameraFollowPoint`
  - When: rodam quadros com 0, 1 e 2 passos de simulação (pelo menos 3 de cada)
  - Then: `CameraRig.Update` é chamado exatamente uma vez por quadro, depois da interpolação e da pose e antes do despachante, em todos os quadros
  - Then: com raiz e filho visual em posições diferentes (meio de interpolação), o ponto seguido é o do `CameraFollowPoint` do filho visual (± 1 mm), não a raiz
  - Then: reflexão sobre os tipos de `Realm.Core.Camera` não acha método `Update`, `LateUpdate` ou `FixedUpdate` declarado em `MonoBehaviour` (o `CameraView` só tem `ApplyPose`)
  - Edge cases: quadro com 0 passos ainda chama o rig uma vez; quadro com 2 passos não chama duas vezes; o rig não referencia tipos de Locomoção ou Input (asmdef sem essas referências)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Camera/CameraOrchestrationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-003-seguimento-f4-independente-de-fps.md`; orquestrador do `LateUpdate` e composição por instaladores do épico `bootstrap` (stories em `production/epics/bootstrap/`, em revisão); filho visual interpolado (`IInterpolated`, épico `bootstrap`)
- Unlocks: `production/epics/camera/story-008-corte-ao-entrar-em-jogando.md`, `production/epics/camera/story-009-colisao-sem-atravessar-parede.md`, `production/epics/camera/story-024-capturas-de-enquadramento-f5.md`
