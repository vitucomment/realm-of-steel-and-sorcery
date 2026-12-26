# Story 001: Ação de 24 quadros a 30 fps termina em 0,8 s com último quadro_ref 48

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regras 3 e 8; F1, F2; critério 1)
**Requirement**: `TR-animacao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: O núcleo de tempo do ActionPlayer é C# puro, guarda `t_acao` em `double` e `quadro_ref` (F2) e é a fonte única de tempo do combate (`IActionClock`); o grafo só posa. `ActionFinished` sai no fim natural da ação, no lote do fim da etapa 3.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Núcleo sem `UnityEngine.Object`, testável em EditMode com relógio injetado. Nenhuma API pós-corte nesta story; o risco HIGH do ADR-002 fica nas stories de grafo (009, 010, 014, 017, 018).

**Control Manifest Rules (this layer)**:
- Required: o tempo de combate vem só de `IActionClock`
- Required: o núcleo é C# puro, testável em EditMode com relógio injetado
- Forbidden: contar timer próprio para uma ação ou ler `Playable.GetTime()` como verdade
- Forbidden: `Time.deltaTime`/`Time.time` para lógica de jogo

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 1:*

- [x] **GIVEN** uma ação de 24 quadros de clipe a 30 fps, **WHEN** tocada a velocidade 1 até o fim, **THEN** o aviso "ação terminou" chega em t_acao = 0.8 s (± 1/60 s) e o último quadro_ref reportado é 48 (F2).

---

## Implementation Notes

*Do ADR-002 (Decision, Key Interfaces, Implementation Guidelines) e do GDD, F1/F2:*

- Cria o asmdef `Realm.Foundation.Animation` em `Assets/Game/Foundation/Animation/` pelo template de `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`, referenciando `Realm.Shared` e `Realm.Foundation.Abstractions` (matriz da story 007 do épico estrutura).
- `ActionPlayerCore` (C# puro) implementa `IActionClock` (Abstractions): `CurrentAction`, `ActionTime` (`double`), `ReferenceFrame`, `EffectiveSpeed`, `IsFrozen`. O aviso de fim **não** é membro do `IActionClock` (retirado, lote do TD, decisão 7): o fim natural é registrado pelo núcleo e entregue em lote por `IActionFinishedSink.OnActionsFinished(ReadOnlySpan<ActionFinished>)` (Abstractions; `ActionFinished { ActorId, ActionId }` em `Realm.Shared`), montado na story 004.
- Os consumidores sem engine (Frame data, VFX, Áudio, Debug) obtêm o relógio por ator por `IActionClockProvider.Get(ActorId)` (Abstractions), implementado pelo serviço de ActionPlayers (story 004): devolve o relógio pré-criado do slot (sem alocação) e, para ator não vivo, um relógio nulo (congelado, quadro 0) com diagnóstico; a referência devolvida nunca é guardada além da iteração corrente. Esta story só implementa `IActionClock` no núcleo.
- Dados de reprodução chegam como estrutura de runtime imutável `ActionPlayback` (fps do clipe, número de quadros, loop, velocidade base, eventos), montada a partir do DTO `ActionAnimationData` (campos de animação da definição `acao`, em `Realm.Foundation.Animation`) numa story posterior (007). Aqui o teste a constrói por fábrica.
- `Tick(double gameDelta, out RootMotionDelta delta)`: `t_acao += gameDelta × vel_local × vel_acao` (F1; nesta story vel_local = vel_acao = 1, a F1 completa é da story 003). `quadro_ref = floor(t_acao × 60 + 1e-4)` (F2); `taxa_referencia` = 60 é constante.
- Sem loop: o tempo trava em `duracao` (24/30 = 0,8 s), e o fim natural (`ActionFinished`) é registrado uma vez, no passo em que o tempo chega ao fim, e entregue ao `IActionFinishedSink` no lote do fim do passo (nunca no meio do `Tick`). `RootMotionDelta` fica em `Realm.Foundation.Animation`, com `PlanarXZ` em `Float2` de `Realm.Shared` (decisão 11), sem tipos da engine.
- O teste avança com passos fixos de 1/60 s, como o `SimulationLoop` do ADR-003.

---

## Out of Scope

- Story 002: eventos de quadro (F4)
- Story 003: F1 completa (clamp, velocidade local)
- Story 008: volta ao Neutro e locomoção após o fim
- Story 009: pose e `PlayableGraph`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Realm.Foundation.Animation.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/ActionPlayerCore.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/ActionPlayback.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/ActionTimeMath.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/ActionPlayerCoreTimeTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ação de 24 quadros a 30 fps termina em 0.8 s no quadro_ref 48
  - Given: `ActionAnimationData` de 24 quadros de clipe, fps_clipe 30, velocidade_base 1, mod_velocidade 1, vel_local 1, sem eventos
  - When: `Tick` em passos fixos de 1/60 s até o `ActionFinished` chegar ao `IActionFinishedSink` (sink falso injetado)
  - Then: `ActionFinished` chega uma única vez, no passo em que t_acao está em 0.8 ± 1/60 s; o último quadro_ref reportado é 48 e nunca passa de 48
  - Edge cases: passos de 1/30 s e de 1/20 s também terminam em 0.8 s ± um passo, sem quadro_ref > 48; 15 passos de 1/60 s somados em float dão quadro_ref 15 (o epsilon de F2 absorve o erro de soma); t_acao 0.25 s → quadro_ref 15 e quadro_clipe 7 (exemplo de F2)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/ActionPlayerCoreTimeTests.cs`: must exist and pass

**Status**: [x] Created and passing (12 casos)

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`, `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`
- Unlocks: `production/epics/animacao/story-002-eventos-de-quadro-nunca-pulam.md`, `production/epics/animacao/story-003-velocidade-da-acao-e-velocidade-local.md`, `production/epics/animacao/story-010-root-motion-do-clipe-step.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: ActionPlayerCoreTimeTests: 24 quadros a 30 fps em passos de 1/60 s termina no passo 48 com t_acao 0,8 s, último quadro_ref 48 e um único ActionFinished entregue no flush; passos de 1/30 e 1/20 s terminam em 0,8 s ± um passo sem passar de 48; 15 passos em float dão quadro_ref 15; t_acao 0,25 s dá quadro_ref 15 e quadro_clipe 7 — passing
**Test Evidence**: `production/qa/evidence/sprint-010-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 619/619, Check-Assemblies OK (26 asmdefs).

## Calls beyond the design

- `Realm.Foundation.Animation` com `noEngineReferences: false`, porque o mesmo assembly recebe o `PlayableGraph` nas stories 009+; o núcleo em `Core/` não usa `UnityEngine`.
- `EndEpsilon` de 1e-9 s para dar a ação por terminada: sem ele, 16 passos de 0,05 s somam 0,7999… em double e o fim esperaria um passo a mais.
- Fim pendente sai por `FlushFinished(sink)` (um núcleo) ou `TryTakeFinished` (para o serviço da story 004 montar o lote de todos os atores). `Play` antes do flush descarta o fim pendente da ação anterior.
- Sem ação, o relógio fica congelado no quadro 0 com `CurrentAction = ActionId.None`.
- `RootMotionDelta` (sempre zero até a story 010) leva `PlanarXZ` e `YawDegrees`.
