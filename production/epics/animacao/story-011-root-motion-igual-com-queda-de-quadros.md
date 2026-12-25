# Story 011: A mesma ação a 60 fps e com quedas para 20 fps desloca o mesmo total (diferença < 1 cm)

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regra 9; F5; Edge Cases "Tempo e eventos"; critério 11)
**Requirement**: `TR-animacao-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: O delta de root motion é amostrado da trilha entre dois tempos da ação (`trilha(t1) − trilha(t0)`), nunca multiplicado pelo delta de tempo, então o total não depende do tamanho dos passos.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro no núcleo, EditMode. A trilha do teste vem da fábrica (ou do `ActionAnimationData` do STEP gerado na story 010, lido como dado).

**Control Manifest Rules (this layer)**:
- Required: o núcleo é C# puro, testável em EditMode com relógio injetado
- Required: o `Tick` entrega o `RootMotionDelta` em espaço local à raiz

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 11:*

- [ ] (F5) **GIVEN** a mesma ação tocada a 60 fps e com quedas para 20 fps, **WHEN** comparada, **THEN** o deslocamento total difere < 1 cm.

---

## Implementation Notes

*Do ADR-002 e do GDD, F5:*

- "Queda para 20 fps" no núcleo = deltas de jogo maiores por chamada de `Tick` (o `SimulationLoop` passaria vários passos de 1/60 s; o teste cobre os dois: vários passos por quadro e um delta grande), sem mudar o tempo total.
- Em loop, o delta acumula os trechos atravessados nas viradas de ciclo (F4/F5: "acumular o root motion dos trechos atravessados"); o caso com virada entra no mesmo teste.
- `RootMotionDelta.PlanarXZ` é `Float2` (`Realm.Shared`, decisão 11 do lote do TD): o teste soma e compara em `Float2`, sem `Vector2`.
- Interpolação linear entre amostras de 60 Hz; o fim travado em `duracao` não acrescenta deslocamento.

---

## Out of Scope

- Story 012: aplicação com colisão contra parede

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/RootTrack.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/RootMotionFrameDropTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: root motion igual com queda de quadros (F5)
  - Given: a mesma ação com trilha de raiz (STEP assada ou trilha sintética fixa)
  - When: corrida A em passos de 1/60 s; corrida B com padrão fixo de passos de 1/60 s e de 1/20 s (ex.: 3 × 1/60, 2 × 1/20, repetido) até o fim
  - Then: |deslocamento_A − deslocamento_B| < 1 cm e o giro total coincide
  - Edge cases: passo que cruza o fim da ação é cortado no fim; em loop, um passo que atravessa o ciclo acumula os dois trechos

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/RootMotionFrameDropTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-010-root-motion-do-clipe-step.md`
- Unlocks: `production/epics/animacao/story-012-golpe-contra-parede-para-e-termina-no-tempo.md`
