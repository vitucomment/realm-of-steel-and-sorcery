# Story 012: Golpe com 0,6 m de root motion contra parede a 0,3 m para na parede, termina no tempo normal e não pula eventos

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regra 9; Edge Cases "Root motion"; critério 12)
**Requirement**: `TR-animacao-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (com ADR-002, emenda C5)
**ADR Decision Summary**: O ActionPlayer entrega o delta local à raiz; a Locomoção (3) é dona do yaw, rotaciona o delta pela frente nova e chama `CharacterController.Move` uma vez por ator na etapa 3. Se a parede bloqueia, o corpo para e a animação segue no tempo normal.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Física em `SimulationMode.Script`, `CharacterController` com `minMoveDistance = 0` (ADR-010). Teste PlayMode com a Locomoção real.

**Control Manifest Rules (this layer)**:
- Forbidden: `ActionPlayer.Tick` escrever rotação ou posição da raiz
- Required: o `Tick` entrega o `RootMotionDelta` em espaço local à raiz; giro e rotação do delta são da Locomoção (3)
- Required: ordem do `Tick` — etapa 3 `ActionPlayer.Tick` + Locomoção, em ordem de `ActorId` → 3b `Physics.SyncTransforms()`

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 12:*

- [ ] **GIVEN** uma parede a 0.3 m à frente, **WHEN** o golpe com 0.6 m de root motion é tocado, **THEN** o ator para na parede, a ação termina no tempo normal e nenhum evento é pulado.

---

## Implementation Notes

*Do ADR-002 (Ordem dentro do passo) e do ADR-010 §2 e §6:*

- O lado deste épico é a garantia de que o núcleo não lê o deslocamento aplicado: tempo, eventos e `ActionFinished` (entregue ao `IActionFinishedSink`) são idênticos com e sem parede. O delta chega à Locomoção como `RootMotionDelta` com `PlanarXZ` em `Float2` (`Realm.Shared`, decisão 11 do lote do TD). Não há nenhum caminho de retorno da Locomoção para o ActionPlayer.
- Teste PlayMode: cena com parede na camada de cenário a 0,3 m, ator com a ação STEP (story 010) ou um golpe de 0,6 m; compara com a mesma ação sem parede: mesmo quadro de `ActionFinished` no `IActionFinishedSink`, mesma lista de eventos, posição final ≤ 0,3 m menos o raio da cápsula.
- Deslize lateral automático: fora (GDD, edge case; decisão do GDD 3 após o playtest).

---

## Out of Scope

- Aplicação do giro, recorte contra atores e separação: épico locomocao (ADR-010 AC 10 do GDD 3)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/RootMotionWallTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: golpe contra parede para e termina no tempo
  - Given: cena PlayMode com parede na camada de cenário a 0.3 m, ator com a ação de 0.6 m de root motion (STEP), e uma corrida de referência sem parede
  - When: a ação toca até `ActionFinished` nas duas cenas
  - Then: posição final ≤ 0.3 m menos o raio da cápsula, sem atravessar a parede em nenhum passo; `ActionFinished` no mesmo quadro nas duas corridas; mesma lista de eventos, na mesma ordem
  - Edge cases: o núcleo não lê o deslocamento aplicado (o tempo da ação é idêntico com e sem parede); depende do épico `locomocao` para o `CharacterController.Move`

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/RootMotionWallTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-011-root-motion-igual-com-queda-de-quadros.md`, `production/epics/animacao/story-004-pausa-do-bootstrap-retoma-no-mesmo-quadro.md`; `production/epics/locomocao/` (aplicação do delta com `CharacterController.Move`; stories a criar)
- Unlocks: nenhuma story deste épico
