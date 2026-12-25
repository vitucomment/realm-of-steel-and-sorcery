# Story 022: Um pedido de tremor 1,0 aplica amplitude 0,6; com config_tremor 0 aplica 0; e o ponto de seguimento nunca se move

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 13; F6; critério 17)
**Requirement**: `TR-camera-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 7, com a emenda 2026-12-25, decisão 28)
**ADR Decision Summary**: `ICameraShake.RequestShake(in ShakeRequest request)`, com `ShakeRequest { Intensity; GameSeconds; Source; WorldDirection }`, soma pedidos ativos limitados por `amp_max`, multiplicados por `config_tremor`; ruído determinístico por semente, aplicado só ao Transform da câmera.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode; o ruído usa gerador próprio com semente (sem `UnityEngine.Random`, sem `System.Random` alocado por pedido).

**Control Manifest Rules (this layer)**:
- Required: tremor respeita `amp_max` e `config_tremor`
- Forbidden: mover o ponto de seguimento pelo tremor
- Guardrail: câmera ≤ 0,2 ms por quadro (pedidos em array fixo, sem alocação)

---

## Acceptance Criteria

*Do GDD 2, critério 17 (F6):*

- [ ] **GIVEN** um pedido de tremor de intensidade 1,0 com `amp_max` 0,6 e `config_tremor` 1,0, **THEN** a amplitude aplicada é 0,6; **GIVEN** `config_tremor` 0, **THEN** a amplitude é 0 e a pose da câmera é a mesma sem tremor; em todos os casos, o ponto de seguimento e o yaw publicado não mudam por causa do tremor

---

## Implementation Notes

*Do GDD 2, F6, regra 13 e Visual/Audio Requirements e ADR-005 item 7:*

- `amp_aplicada = min(intensidade_pedida, amp_max) × config_tremor`. "Soma pedidos ativos limitados por `amp_max`" (ADR): a soma dos ativos também passa pelo `min` com `amp_max` antes da escala; teste com dois pedidos de 0,45.
- Duração em tempo de jogo (`gameDelta`): pausa congela o tremor. Tremor curto e direcional, nunca ondulante (Visual/Audio); a direção vem de `ShakeRequest.WorldDirection` (zero = sem direção; decisão 28); o documento de decisões não define como a direção entra no deslocamento nem como pedidos de direções diferentes se combinam (ver relatório), e a amplitude F6 não depende dela.
- O deslocamento entra só na pose final entregue ao `CameraView`; o yaw publicado (`ICameraState.Yaw`) e o ponto de seguimento ficam sem tremor, para não vazar para a simulação.
- `config_tremor` vem do `CameraConfig` no MVP e das Configurações (53) no Vertical Slice.
- Pedidos em array fixo (capacidade declarada); excedente descarta o mais fraco, sem alocar.

---

## Out of Scope

- Quem pede tremor (Impacto 18, Chefes 21)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraShake.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/ICameraShake.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraShakeTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: tremor F6 com teto e escala
  - Given: `amp_max` 0,6, `config_tremor` 1,0 e um pedido de intensidade 1,0
  - When: o rig roda um quadro
  - Then: amplitude aplicada = 0,6
  - Given: `config_tremor` 0,5 → 0,3; `config_tremor` 0 → 0 e a pose final é idêntica à de uma execução sem pedido
  - Given: dois pedidos ativos de 0,45 → Then: amplitude = min(0,9; 0,6) × config = 0,6
  - Then (todos os casos): o ponto de seguimento e `ICameraState.Yaw` são iguais aos de uma execução sem tremor
  - Edge cases: `gameDelta` 0 congela a duração; pedido expirado zera a amplitude; pedidos além da capacidade descartam o mais fraco sem alocar
  - Contrato: `RequestShake(in ShakeRequest)` (emenda 2026-12-25 do ADR-005); o teste monta `ShakeRequest` com `WorldDirection` zero; o efeito da direção não é assertiva desta story

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraShakeTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-003-seguimento-f4-independente-de-fps.md`
- Unlocks: `production/epics/camera/story-023-orcamento-da-camera.md`
