# Story 026: Ataque apertado durante a pausa não dispara ao despausar, e uma esquiva já no buffer antes da pausa sai ao despausar

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-005`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5)
**ADR Decision Summary**: Com pausa ativa o mapa de gameplay fica desligado e as teclas vão para os mapas `sistema`/`ui`, nunca para o buffer; o buffer de pedidos (Frame data 5) congela porque a validade conta em tempo da ação, que para com o tempo de jogo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: `InputTestFixture` no Editor com a janela de Game em foco, nunca em `-batchmode` (spike do ADR-013, item 6). Desativar um mapa dispara `canceled`, que o Input (1) descarta (ADR-003, Verification Required 4).

**Control Manifest Rules (this layer)**:
- Required: o Input System mantém os mapas ativados pelo `GameStateMachine`; pausa no mapa `sistema`
- Forbidden: `wasPressedThisFrame` para gameplay
- Required: o tempo de combate vem só de `IActionClock`

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 15:*

- [ ] **GIVEN** Jogando, **WHEN** o jogador aperta ataque durante a pausa e despausa, **THEN** nenhuma ação de ataque é disparada. **GIVEN** uma esquiva no buffer antes da pausa, **THEN** ela sai ao despausar

---

## Implementation Notes

*Do GDD regra 11 e Edge Cases de Pausa; ADR-003 §5:*

- O Bootstrap entrega a troca de mapas (story 023) e a escala zero (story 004). O congelamento do buffer é consequência do `IActionClock` parado (Frame data 5, ADR-002) e não de código no Bootstrap.
- Teste ponta a ponta: arena de teste com jogador, Input (1) e Frame data (5) reais; dois cenários do critério. Se a story rodar antes de o Frame data existir, fica bloqueada (não usar falso para o buffer: o objeto do teste é justamente a integração).

---

## Out of Scope

- Story 023: a política de mapas em si
- Épicos `input` e `frame-data`: buffer, bordas e arbitragem

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/PauseInputBufferTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: entrada durante a pausa não vaza; buffer anterior sobrevive (DEFERRED em parte: com o buffer de entrada real, na integração do M1)
  - Given (PlayMode, `Tests/PlayMode/Bootstrap/`): Jogando, dispositivo de teclado virtual do Input System (`InputTestFixture`) e um consumidor de ações que registra o que sai do buffer
  - When: pausa, aperto de ataque durante a pausa, despausa e 10 quadros
  - Then: nenhuma ação de ataque registrada
  - Given: esquiva entrando no buffer no quadro anterior à pausa
  - When: pausa por 2 s e despausa
  - Then: a esquiva sai uma vez, no primeiro passo depois da despausa
  - Edge cases: ataque segurado desde antes da pausa e solto durante ela não dispara; validade do buffer conta em `GameTime` (não expira durante a pausa)
  - Integração do M1: repetir com o controlador do jogador real

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/PauseInputBufferTests.cs` (Editor com foco, não batchmode): must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-023-mapas-de-acao-por-estado.md`, épico `input` (stories a criar: buffer de bordas), épico `frame-data` (stories a criar: buffer de pedidos e esquiva)
- Unlocks: nenhuma story deste épico diretamente
