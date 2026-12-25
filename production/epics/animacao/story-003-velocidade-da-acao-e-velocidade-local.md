# Story 003: Velocidade da ação com teto e piso, e velocidade local que congela

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regras 4 e 5; F1; Tuning Knobs; critério 3)
**Requirement**: `TR-animacao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: O núcleo integra `dt × vel_local × vel_acao`; `RequestLocalSpeed` guarda pedidos com duração em tempo de jogo e aplica o menor; pedido feito durante o `Tick` vale no próximo passo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro no núcleo. O asset de configuração (`ScriptableObject`) é lido por referência direta pelo instalador (ADR-004: configuração fora do catálogo) e convertido em struct para o núcleo.

**Control Manifest Rules (this layer)**:
- Required: o tempo de combate vem só de `IActionClock`
- Required: o núcleo é C# puro, testável em EditMode com relógio injetado
- Forbidden: alterar `Time.timeScale` (a escala é do `GameClock`)
- Global: valores de jogo vêm de dados, nunca fixos no código

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 3:*

- [ ] (F1) **GIVEN** velocidade_base 1 e mod_velocidade 1.4, **THEN** vel_acao = 1.25. **GIVEN** mod 0, **THEN** vel_acao = 0.8. **GIVEN** um pedido de velocidade local 0 por 0.1 s, **THEN** t_acao não avança por 0.1 s de tempo de jogo e depois retoma. A 1,25× sem teto adicional ou pausa, o quadro 6 chega em 0,08 s de jogo (± um passo).

---

## Implementation Notes

*Do ADR-002 e do GDD, F1 e Tuning Knobs:*

- `vel_acao = clamp(velocidade_base × mod_velocidade, vel_min_acao, vel_max_acao)`; `delta_t_acao = delta_t_jogo × vel_local × vel_acao`.
- `mod_velocidade` chega por uma entrada injetada no núcleo (provedor por ator); o dono do valor é Atributos (58), fora deste épico. Sem provedor, vale 1.
- `LocalSpeedRequests`: pedidos `(SpeedSourceId, speed, gameSeconds)`, capacidade fixa, sem alocação; vale o menor ativo; cada um expira pela própria duração contada em **tempo de jogo** (não em tempo de ação). Sem pedidos, `vel_local = 1`. Ao expirar o menor, vale o próximo (edge case do GDD).
- `IsFrozen` = velocidade efetiva 0; `EffectiveSpeed` = `vel_local × vel_acao` do último passo. Os consumidores leem os dois pelo `IActionClockProvider.Get(ActorId)` (story 004); para ator não vivo o relógio nulo devolve congelado e quadro 0.
- `AnimationConfig` (ScriptableObject): `vel_min_acao` 0.8, `vel_max_acao` 1.25, `mistura_cancelamento` 0.05, `teto_animacao` 2.0 ms, `ik_pes_ativo` ligado, com as faixas seguras do GDD validadas no `OnValidate` do Editor.
- O "teto de velocidade da preparação" (campo da ficha do Frame data 5, Chefes 21) fica como ponto de extensão documentado: o critério pede "sem teto adicional".

---

## Out of Scope

- Story 004: pausa do Bootstrap (delta de jogo zero) integrada
- Quem pede hit-stop (Impacto 18) e quem fornece `mod_velocidade` (Atributos 58): épicos deles

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/LocalSpeedRequests.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/ActionTimeMath.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/AnimationConfig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/ActionSpeedTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: velocidade da ação (F1) e velocidade local
  - Given: velocidade_base 1 e mod_velocidade 1.4 / 0 / 2 / 0.5
  - Then: vel_acao = 1.25 / 0.8 / 1.25 / 0.8 (clamp de F1)
  - Given: um pedido de velocidade local 0 por 0.1 s de jogo
  - When: `Tick` em passos de 1/60 s durante 0.1 s de jogo e um passo a mais
  - Then: t_acao não muda e `IsFrozen` é true durante o pedido; no passo seguinte ao fim avança 1/60 × vel_acao
  - Given: vel_acao 1.25, sem teto de preparação nem pausa, passos de 1/60 s
  - Then: quadro_ref 6 aparece pela primeira vez com t_jogo em 0.08 s ± 1/60 s
  - Edge cases: dois pedidos de velocidade local sobrepostos → vale o menor; delta_t_jogo 0 → nada avança; ficha com teto de preparação 1× limita vel_acao a 1 na preparação

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/ActionSpeedTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-001-acao-termina-no-tempo-e-quadro-certos.md`
- Unlocks: `production/epics/animacao/story-004-pausa-do-bootstrap-retoma-no-mesmo-quadro.md`
