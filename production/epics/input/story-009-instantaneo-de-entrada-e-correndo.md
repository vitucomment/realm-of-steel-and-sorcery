# Story 009: Na etapa 1 de cada passo o Input monta um único instantâneo com a intenção, a marca correndo, o yaw e o alvo travado, e todo leitor da simulação vê os mesmos valores naquele passo

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rules 4 e 5; Interactions: Locomoção e Frame data)
**Requirement**: `TR-input-???` — nenhum TR do registro cobre a intenção de movimento e o instantâneo; ver relatório
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (emenda C12), com ADR-003 §4–5 (etapa 1 do passo)
**ADR Decision Summary**: Na etapa 1, o Input consome as bordas até o fim do passo e monta o instantâneo de entrada, copiando `Yaw` e o `ActorId` do alvo travado do `ICameraState`; Frame data e Locomoção leem o yaw pelo instantâneo, nunca direto.
**ADR Version**: ADR-005 2026-12-24; ADR-003 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: O `ISimulationStep` do Input roda na `SimStage` 1. Os valores contínuos são lidos com `ReadValue` dentro do `Step` (ADR-003 §5); o núcleo que monta o instantâneo recebe esses valores já lidos e é testável em EditMode com fontes falsas.

**Control Manifest Rules (this layer)**:
- Required: só o Input lê `ICameraState`, na etapa 1; leitores da simulação usam o instantâneo do passo — ADR-005 (C12)
- Forbidden: `Time.deltaTime`/`Time.time` na lógica de jogo (ADR-003)
- Guardrail: zero alocação no passo; Input ≤ 0,1 ms por quadro (GDD 1 F5)

---

## Acceptance Criteria

*Do ADR-005 (emenda C12) e GDD 1 regras 4 e 5, escopo desta story:*

- [ ] Em cada passo, a etapa 1 lê o `ICameraState` uma vez e publica um instantâneo com intenção (direção no mundo e intensidade, stories 005–008), marca `correndo`, `Yaw` e `ActorId` do alvo travado; se a câmera mudar o yaw entre a etapa 1 e a etapa 3, os leitores do passo continuam vendo o valor copiado, e o `ICameraState` não é lido de novo até a etapa 1 do passo seguinte

---

## Implementation Notes

*Do ADR-005 (C12), ADR-003 §4 e GDD 1 regras 4–5:*

- **Contrato não nomeado nos ADRs.** A arquitetura (`architecture.md`, Data Flow) fala em "instantâneo de entrada do passo", mas nenhum ADR fixa o tipo nem o assembly. Nome provisório `InputStepSnapshot` (readonly struct) e leitor `IInputSnapshotReader`; se Locomoção ou Frame data forem sem engine, o contrato precisa ir para Abstractions (ADR-007 §2, regra 6) — confirmar com o technical-director antes de implementar (ver relatório).
- `correndo`: Shift esquerdo segurado; no Controle, L3 alterna até a intenção parar (intensidade 0). Com `alternar_correr` verdadeiro, Shift também alterna. Sem stamina; velocidades são da Locomoção (3).
- Intenção só vale para o ator jogador (slot 1, ADR-009 diretriz 3); a IA publica a mesma forma por conta própria.
- O instantâneo é um valor copiado, não referência ao estado da câmera.
- Teste EditMode: `ICameraState` falso que muda o yaw depois da etapa 1; contador de leituras do `ICameraState` por passo = 1.

---

## Out of Scope

- Story 015: intenção zero com o mapa de gameplay desligado
- Consumo da intenção pela Locomoção e pelo Frame data (épicos `locomocao` e `frame-data`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Snapshot/InputStepSnapshot.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Snapshot/InputSnapshotBuilder.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/InputSimulationStep.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/InputSnapshotBuilderTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: instantâneo único por passo, copiado na etapa 1
  - Dependência: o tipo do instantâneo (`InputStepSnapshot` provisório) e seu assembly estão no lote de contratos do technical-director; os nomes nos testes seguem o contrato aprovado, o comportamento abaixo não muda
  - Given: `ICameraState` falso com contador de leituras, yaw 30° e alvo travado `ActorId` 7; fontes falsas de movimento (W) e `correndo` (Shift)
  - When: roda a etapa 1 de um passo
  - Then: o instantâneo publicado tem a intenção das stories 005–008 para yaw 30°, `correndo` verdadeiro, `Yaw` 30 e alvo 7; o contador de leituras do `ICameraState` = 1
  - When: a câmera falsa muda o yaw para 60° depois da etapa 1 e dois leitores (Locomoção e Frame data falsos) leem na etapa 3
  - Then: os dois veem 30° e o mesmo instantâneo; o contador segue em 1 até a etapa 1 do passo seguinte, que lê 60°
  - Edge cases: sem alvo travado → `ActorId` nulo; `correndo` pelo L3 alterna e desliga quando a intensidade chega a 0; com `alternar_correr` verdadeiro o Shift alterna; dois passos no mesmo quadro leem o `ICameraState` uma vez cada; a etapa 1 aquecida não aloca

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/InputSnapshotBuilderTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-007-teclado-vence-analogico-sem-soma.md`, `production/epics/input/story-008-direcao-no-mundo-pelo-yaw-f2.md`; laço de simulação (etapa 1) do épico bootstrap (`production/epics/bootstrap/`)
- Unlocks: `production/epics/input/story-015-carregando-sem-pedido-e-intencao-zero.md`, `production/epics/input/story-023-custo-do-input-por-quadro.md`; consumo da intenção em `production/epics/locomocao/` e `production/epics/frame-data/`
