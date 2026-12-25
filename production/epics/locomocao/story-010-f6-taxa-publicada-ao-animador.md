# Story 010: F6 — clipe de trote com referência 3.6 m/s e ator a 3.8 m/s publica taxa 1.06

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: Na pose neutra, a Locomoção chama `IActionPlayer.SetLocomotionIntent(Float2 localVelocity)`; o `LocomotionMixer` calcula os pesos em C# e aplica a taxa dos clipes em loop.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Contrato congelado do ADR-002 com `Float2` (emenda C2). Teste EditMode com dublê de `IActionPlayer` que grava o que recebe.

**Control Manifest Rules (this layer)**:
- Required: velocidade vem do estado da Locomoção
- Forbidden: `CharacterController.velocity`

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 14 (F6):*

- [ ] **GIVEN** clipe de trote com referência 3.6 m/s e ator a 3.8 m/s, **THEN** a taxa publicada é 1.06 ± 0.01.

---

## Implementation Notes

*Do GDD, F6 e Core Rules 14; ADR-002 (`SetLocomotionIntent`):*

- Saída por passo da Locomoção ao Controlador (4): velocidade local (frente, lado) em m/s, regime (Livre/Guarda/Ação), "no chão" e a velocidade de referência normalizada; esta story monta essa saída (`LocomotionOutput`) e a entrega pelo `SetLocomotionIntent` e pelo `ILocomotionReader.GetLocalVelocity`. A taxa F6 é calculada da mesma saída e testada aqui (mesmo código: um único ponto de publicação).
- `taxa = clamp(|v_real| / vel_referencia_clipe, taxa_min, taxa_max)` com `v_real` = deslocamento horizontal efetivo depois do `Move` ÷ dt (não a velocidade pedida).
- `vel_referencia_clipe` é dado do clipe medido no pipeline (épico animacao); fora de 0.7–1.3 quem troca de clipe é o mixer do 4, não a Locomoção.
- O ADR-002 só expõe `SetLocomotionIntent(Float2)`: regime, "no chão" e taxa não têm método no `IActionPlayer`. Esta story publica a taxa e o regime pelo `ILocomotionReader` e deixa o canal ao 4 para confirmação (ver relatório do épico).

---

## Out of Scope

- Aplicação da taxa nos clipes e troca andar ↔ trote: épico animacao

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionOutput.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/ILocomotionReader.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/ClipRateTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*O canal de regime, "no chão" e taxa ao animador está no lote do technical-director: o teste lê a taxa e o regime pelo `ILocomotionReader`/`LocomotionOutput`; só o ponto de leitura muda se o canal ao 4 for outro.*

- **AC-1**: F6, taxa publicada pela velocidade real
  - Given: clipe de trote de teste com `vel_referencia_clipe` 3,6 m/s, ator em Livre a 3,8 m/s estáveis em cena plana sem obstáculos
  - When: um passo da etapa 3 roda
  - Then: a taxa publicada é 1,06 ± 0,01 (3,8 / 3,6 = 1,0556)
  - Given: o mesmo ator pedindo 3,8 m/s contra uma parede (deslocamento real 0)
  - Then: a taxa vem da velocidade real depois do `Move`, não da pedida (cai para `taxa_min`)
  - Edge cases: velocidade real acima do teto → `taxa_max`; ator parado → `taxa_min` sem divisão por zero; `vel_referencia_clipe` 0 não lança exceção; a velocidade local publicada e a taxa saem da mesma saída do passo (um só ponto de publicação)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/ClipRateTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 003, story 008, story 009; `production/epics/animacao/story-003-velocidade-da-acao-e-velocidade-local.md`
- Unlocks: story 026
