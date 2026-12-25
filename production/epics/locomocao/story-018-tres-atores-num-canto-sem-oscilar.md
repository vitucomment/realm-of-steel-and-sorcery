# Story 018: Três atores contra um canto não entram na parede e não oscilam nos últimos 5 s

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (§3, Validation Criteria)
**ADR Decision Summary**: A separação trata cantos com parede; o afastamento é aplicado por `Move` curto para que nenhum ator entre no cenário.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode com canto de duas paredes da camada 6 e `enableOverlapRecovery = true`.

**Control Manifest Rules (this layer)**:
- Required: separação depois de todos os `Move`, com `Move` curto
- Forbidden: `Rigidbody` ou `Physics.Simulate`

---

## Acceptance Criteria

*Do ADR-010, Validation Criteria (item 8):*

- [ ] Três atores com intenção cheia contra um canto de duas paredes, por 10 s de jogo: em nenhum passo uma cápsula penetra as paredes (`Physics.ComputePenetration`, tolerância 1 mm); nos últimos 5 s a sobreposição entre eles é ≤ 1 mm no fim de cada passo e cada ator se afasta menos de 1 mm em XZ da posição que tinha em t = 5 s

---

## Implementation Notes

*Do ADR-010 §3:*

- Cenário de pior caso para a interação recorte (story 016) + `Move` + separação (story 017) + parede; os três nascem com 0,2 m de sobreposição para exercitar a separação (o empurrão da story 014 passa pelo recorte e não cria sobreposição; pode entrar só para comprimir o grupo).
- Limiares (1 mm, últimos 5 s) confirmados no QL-STORY-READY (2026-12-25); a sobreposição só é exigida nos últimos 5 s, porque o ADR-010 §3 admite sobreposição transitória em cantos com parede.

---

## Out of Scope

- Desempenho com 20 atores: story 025

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/CornerStabilityTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*Os três atores nascem sobrepostos para exercitar a separação (o empurrão passa pelo recorte e não cria sobreposição; ele pode entrar só para comprimir o grupo).*

- **AC-1**: três atores num canto, sem penetrar a parede e sem oscilar
  - Given: canto de duas paredes na camada 6, três atores de raio 0,4 nascidos a menos de 1 m do canto com 0,2 m de sobreposição entre cada par vizinho, intenção cheia em direção ao canto
  - When: rodam 600 passos (10 s de jogo)
  - Then: em todos os passos `Physics.ComputePenetration` de cada cápsula com cada parede não acusa penetração além de 0,001 m
  - Then: nos passos 300 a 600, a sobreposição de cada par é ≤ 0,001 m no fim do passo
  - Then: nos passos 300 a 600, cada ator fica a menos de 0,001 m em XZ da posição que tinha no passo 300
  - Edge cases: a mesma cena com os slots permutados chega ao mesmo critério; correção de separação por passo nunca passa de `vel_separacao` × dt; duas execuções dão posições finais idênticas (determinismo)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/CornerStabilityTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 014, story 016, story 017
- Unlocks: nenhuma story deste épico
