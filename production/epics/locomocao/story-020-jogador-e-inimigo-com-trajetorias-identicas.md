# Story 020: Inimigo de teste com a mesma definição e a mesma intenção do jogador faz a trajetória idêntica

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (com ADR-003)
**ADR Decision Summary**: Um componente de locomoção genérico por ator, movido no passo próprio; a fonte da intenção (Input ou IA) não muda o código.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode; os dois atores em pontos de partida distantes para que o recorte entre atores não interfira (ou em cenas separadas).

**Control Manifest Rules (this layer)**:
- Required: estado por slot em arrays; nada estático (Play Mode sem domain reload)

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 13 (regra 1, B4):*

- [ ] **GIVEN** um inimigo de teste com a mesma definição e a mesma intenção do jogador, **THEN** as trajetórias são idênticas.

---

## Implementation Notes

*Do GDD, Core Rules 1, 2 e 16:*

- A intenção do jogador entra pelo mesmo `ILocomotionIntentSink` (story 004) que a da IA; o teste injeta a mesma sequência nos slots 1 e N e compara posições relativas ao ponto de partida e yaws, passo a passo, com igualdade exata de float.
- Inclui uma ação com giro (story 012) e um empurrão (story 014) na sequência.
- O teste roda duas vezes no mesmo Play Mode, sem recarga de domínio, e o resultado é igual (GDD regra 16).

---

## Out of Scope

- Decisão da IA: épico IA (20, ainda não criado)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/PlayerEnemyParityTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*Depende do contrato de intenção (`ILocomotionIntentSink`) no lote do technical-director. Igualdade exata de float só vale com o mesmo ponto de partida: o teste roda o jogador e o inimigo a partir da mesma posição, em fases separadas (o outro inativo), e compara posições absolutas.*

- **AC-1**: jogador e inimigo de teste com trajetórias idênticas
  - Given: jogador no slot 1 e inimigo de teste no slot N com a mesma `LocomotionDefinition`, mesma posição e yaw iniciais, e a mesma sequência de 300 intenções que inclui uma ação com giro (story 012) e um empurrão (story 014)
  - When: cada um percorre a sequência pelo mesmo `ILocomotionIntentSink`
  - Then: posição e yaw de cada passo são iguais com igualdade exata de float
  - When: o teste roda duas vezes no mesmo Play Mode, sem recarga de domínio
  - Then: as duas execuções dão o mesmo resultado (nada estático vaza entre execuções)
  - Edge cases: slots com números diferentes não mudam o resultado; a intenção do jogador não tem caminho próprio (nenhum ramo de código por "é jogador")

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/PlayerEnemyParityTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 012, story 014; `production/epics/bootstrap/story-012-zerar-estado-sem-recarga-de-dominio.md`
- Unlocks: nenhuma story deste épico
