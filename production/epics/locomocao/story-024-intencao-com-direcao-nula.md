# Story 024: Intenção com intensidade > 0 e direção nula é tratada como intensidade 0 e registrada

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: A Locomoção integra a velocidade livre na etapa 3 a partir da intenção do passo (`IMoveIntentSink.SetIntent`, vale só no passo em que foi dada); diagnósticos vão pelo `IDiagnosticSink` injetado.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Teste EditMode com `IDiagnosticSink` em dublê.

**Control Manifest Rules (this layer)**:
- Forbidden: LINQ ou closures no passo; alocação por passo

---

## Acceptance Criteria

*Do GDD, Edge Cases (primeiro item):*

- [ ] Uma intenção com intensidade 0.8 e direção (0, 0) produz v_alvo 0 (como intensidade 0), não gira o corpo e gera um diagnóstico com o `ActorId` pelo `IDiagnosticSink`, sem exceção e sem alocação

---

## Implementation Notes

*Do GDD, Edge Cases:*

- Saneamento no ponto de entrada (`IMoveIntentSink.SetIntent`, story 004): `|DirectionWorldXZ|² < ε` com `Intensity > 0` → `Intensity = 0` e diagnóstico; direção não unitária é normalizada.
- Um diagnóstico por ocorrência, mas no máximo um por ator por passo (sem inundar o log).

---

## Out of Scope

- Montagem da intenção do jogador: épico `production/epics/input/`

---

## Files

- Usa (criado em estrutura/story-002): `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/Locomotion/MoveIntent.cs` (o saneamento fica na implementação do sink em `Realm.Core.Locomotion`)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/IntentSanitizeTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*Contrato de intenção decidido (`IMoveIntentSink.SetIntent`): o saneamento é testado nesse ponto de entrada.*

- **AC-1**: intenção com direção nula vira intensidade 0
  - Given: ator parado virado a norte e um dublê de `IDiagnosticSink`
  - When: `SetIntent(actor, direção (0, 0), intensidade 0,8)` e um passo roda
  - Then: v_alvo 0, yaw inalterado, um diagnóstico com o `ActorId`, nenhuma exceção; `Assert.That(() => sink.SetIntent(...), Is.Not.AllocatingGCMemory())` após aquecer
  - Edge cases: direção (1e-8, 0) com intensidade > 0 tratada igual; direção (0, 0) com intensidade 0 não gera diagnóstico; direção (2, 0) é normalizada para (1, 0); a mesma intenção inválida em 10 passos gera no máximo um diagnóstico por passo; intensidade fora de 0–1 é limitada

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/IntentSanitizeTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 004; `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`IDiagnosticSink`)
- Unlocks: nenhuma story deste épico
