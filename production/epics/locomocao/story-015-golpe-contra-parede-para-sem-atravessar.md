# Story 015: Golpe com 1 m de root motion contra parede a 0.3 m para na parede sem atravessar

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (§2, paredes)
**ADR Decision Summary**: O `Move` aplica o deslocamento com varredura de colisão; o ator para na direção da normal e mantém só a componente tangencial que ele mesmo pediu, sem impulso lateral extra.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode com parede na camada 6 (`Environment`). O `skinWidth = 0,1 × raio` deixa uma folga entre cápsula e parede: "0 m da parede" é medido como distância da superfície da cápsula à parede ≤ `skinWidth` + 1 mm.

**Control Manifest Rules (this layer)**:
- Required: `Move` só na etapa 3
- Forbidden: deslize lateral automático no MVP

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 10 (regra 11):*

- [ ] **GIVEN** um golpe com root motion de 1 m contra uma parede a 0.3 m, **THEN** o ator para a 0 m da parede, sem atravessar, e a animação termina no tempo normal.

---

## Implementation Notes

*Do GDD, Core Rules 11 e Edge Cases; ADR-010 §2:*

- O lado da Locomoção: o `Move` recebe o delta inteiro do passo e a varredura do `CharacterController` impede a travessia, inclusive com um Δroot grande num passo só (GDD, Edge Cases: queda de quadros) — segundo cenário do mesmo teste, com o delta de 1 m entregue em um passo.
- Golpe em ângulo de 30° com a parede: a componente tangencial pedida é mantida, nada além dela.
- "Animação termina no tempo normal" é verificado com o `ActionPlayer` real entregando o mesmo `ActionFinished` (lote do `IActionFinishedSink`) com e sem parede (o lado do épico animacao está na animacao story 012; este teste compartilha a cena).

---

## Out of Scope

- Deslize lateral automático: pergunta em aberto do GDD (playtest do Nível 0)
- Recorte contra atores: story 016

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/WallCollisionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*Tolerância de distância à parede: skinWidth + 1 mm (decisão do Igris).*

- **AC-1**: golpe de 1 m contra parede a 0,3 m para sem atravessar e termina no tempo normal
  - Given: ator raio 0,4 (skinWidth 0,04) com a superfície da cápsula a 0,3 m de uma parede na camada 6, ação de golpe com 1 m de root motion perpendicular à parede e `ActionPlayer` real
  - When: a ação roda até o `ActionFinished` (recebido por um `IActionFinishedSink` de teste)
  - Then: a distância final da superfície da cápsula à parede está em [0, skinWidth + 0,001] m; em nenhum passo a cápsula penetra a parede (`Physics.ComputePenetration` sem sobreposição); `ActionFinished` sai no mesmo passo que na execução sem parede
  - Given: o mesmo golpe com o 1 m inteiro entregue num único passo (queda de quadros)
  - Then: o ator também para na parede sem atravessar
  - Edge cases: golpe a 30° da parede mantém só a componente tangencial pedida (deslocamento ao longo da parede = componente tangencial do delta ± 0,005 m, nada além); parede na camada 7 se comporta igual; parede a 0 m de início não move o ator para trás

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/WallCollisionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 002, story 011; `production/epics/animacao/story-012-golpe-contra-parede-para-e-termina-no-tempo.md`
- Unlocks: nenhuma story deste épico
