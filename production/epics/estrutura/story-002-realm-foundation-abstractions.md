# Story 002: Assembly Realm.Foundation.Abstractions com os contratos comuns

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: L
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-007 §2)
**Requirement**: N/A — sem TR registrado; contratos consumidos pelos TRs de 4, 5, 1, 2, 15, 58 e 59 (ADR-007 §2)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (com ADR-008 §5, ADR-009, ADR-013 e ADR-015 para as assinaturas)
**ADR Decision Summary**: Todo contrato que um módulo sem engine consome mora em `Realm.Foundation.Abstractions`, assembly sem engine que só contém interfaces, structs, enums e atributos.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Sem API da engine. Mesmo risco de asmdef/Test Framework da story 001.

**Control Manifest Rules (this layer)**:
- Required: Abstractions tem `noEngineReferences: true` e contém só interfaces, structs, enums e atributos, sem tipo da engine
- Required: contrato consumido por módulo sem engine mora em Abstractions ou no próprio módulo
- Forbidden: contratos em módulos `*.Contracts` separados no MVP (Abstractions único, em pastas por domínio com namespace único; ADR-007 §2, emenda 2026-12-25)

---

## Acceptance Criteria

*Do ADR-007 §2, escopo desta story:*

- [ ] `Realm.Foundation.Abstractions.asmdef` em `Assets/Game/Foundation/Abstractions/` com `noEngineReferences: true`, `autoReferenced: false` e `references` exatamente `["Realm.Shared"]`, contendo todos os contratos listados no ADR-007 §2 (inclusive a emenda de 2026-12-25), com os membros fixados pelo lote do TD (decisões 5, 7, 13, 15, 20, 23, 27), cada um num arquivo sob uma das pastas por domínio `Composition/`, `Simulation/`, `Actors/`, `Combat/`, `Locomotion/`, `Camera/`, `Presentation/`, `Ui/`, `Diagnostics/` e `DevTools/`, todos com o namespace `Realm.Foundation.Abstractions`; todo tipo público é interface, struct, enum ou atributo, e nenhum referencia assembly `UnityEngine*` (conferido por reflexão)

---

## Implementation Notes

*Do ADR-007 §2 e das Key Interfaces dos ADRs citados:*

- Lista do ADR-007 §2 (fonte da constante do teste): `IServiceInstaller`, `IServiceRegistry`, `IServiceResolver`, `ISimulationStep`, `IStepEventSink<T>`, `IStepEventSource<T>`, `IGameOutcomeSink`, `IActionClock`, `IGuardReleaseSource` (a fonte de soltura de guarda), `IDataCatalog<T>`, `IDiagnosticSink`, `SubscriptionToken`, `IDevInstaller`, `DevInstallerAttribute`, `IActorRegistry`, `IActorLifecycleParticipant`, `ISpawnResultSink`, `SpawnRequest`, `SpawnTicket`, `ActorKind`, `IActionArbiter`, `IPresentationQueue`, `IActionCommandSink`, `ICameraInputSource`, `ICameraState`, `LockTarget`, `Anchor`, `SignalType`, `ContinuousId`, `CombatState`, `WindowKind`, `ActionRequest`, `ActionCategory`, `RequestSource`, `IUiCommandSource`, `UiGesture`, `InputSchemeKind`, `IRumbleOutput` e `RumbleRequest` (ADR-015).
- **Acrescentados pelo lote do TD (2026-12-25; ADR-007 §2, emenda):** `IActionClockProvider` (decisão 5: `IActionClock Get(ActorId actor)`), `IFrameEventSink` (6; usa `FrameEvent` e `EventId` de Shared), `IActionFinishedSink` (7: `OnActionsFinished(ReadOnlySpan<ActionFinished> orderedBatch)`), `IDiagnosticTap` (13a: `Attach`/`Detach` de `IDiagnosticSink`), `IDevScope : IServiceResolver` (13b: `Publish<T>(T) where T : class`; `IDevInstaller.Install` passa a receber `IDevScope`), `IArenaLimits` (15: `MaxActors`, `MaxActiveHitWindows`, `MaxTargets`), `ILateFrameParticipant` com `LateStage` (18), `MoveIntent` e `IMoveIntentSink` (19), `InputStepSnapshot` e `IInputSnapshotReader` (29), `IFactionQuery` (22; usa `FactionId` de Shared), `ActionPhase` (23: `None`, `Preparacao`, `Ativa`, `Recuperacao`, usado por `IActionArbiter.GetPhase`), `IEngagementSource` (26a: `EngagedWithPlayerCount`) e `CameraOrbitInput` (27). Não vão para Abstractions: `ISimulationDebugControl` (Bootstrap), `ICameraFadeTarget` (`Realm.Core.Camera`, decisão 26b), `ArenaData`/`ArenaDefinition` (Bootstrap), `LocomotionAnimState` (Foundation.Animation).
- **Mudanças de assinatura dos contratos que já constavam:** `IActionClock` perde o `event Action ActionFinished` (decisão 7); `IActionArbiter` ganha `float GetMobilitySpeed(ActorId)` (20) e `ActionPhase GetPhase(ActorId)` (23), com `HasMobility` mantido; `ICameraInputSource` passa a `ConsumeOrbit()` (`CameraOrbitInput` com `Float2 PointerDelta` e `Float2 StickValue`), `ConsumeLockPressed()`, `ConsumeLockReleased()` e `IsLockHeld`, sem `ConsumeSwitchGesture` (27); `IDevInstaller.Install(IDevScope)` (13). `FactionId`, `ActionFinished`, `EventId`, `ElementKey` e `PrimaryStats` são de `Realm.Shared` (story 001).
- **`IGuardReleaseSource` (decidido pelo Igris 2026-12-25):** é o nome do contrato da fonte de soltura de guarda, na pasta `Simulation/`. A assinatura é definida pela input/story-011, que hoje não fixa membros: aqui nasce só a interface, sem membros, com o comentário `// assinatura: input/story-011`; a 011 acrescenta os membros, e a classe concreta `GuardReleaseSource` (Input) implementa a interface.
- **Pastas por domínio (decisão 1).** Distribuição sugerida (as decisões fixam só os nomes das pastas): `Composition/` serviços, instaladores, `ISimulationStep`, `ILateFrameParticipant`/`LateStage`, `IGameOutcomeSink`, `IDataCatalog<T>`, `SubscriptionToken`; `Simulation/` canais de passo, relógios de ação, sinks de lote (`IFrameEventSink`, `IActionFinishedSink`), `IGuardReleaseSource`, `InputStepSnapshot`/`IInputSnapshotReader`; `Actors/` registro, ciclo de vida, `SpawnRequest`/`SpawnTicket`/`ActorKind`, `IFactionQuery`, `IArenaLimits`; `Combat/` `IActionArbiter`, `IActionCommandSink`, `CombatState`, `WindowKind`, `ActionRequest`, `ActionCategory`, `RequestSource`, `ActionPhase`, `IEngagementSource`; `Locomotion/` `MoveIntent`, `IMoveIntentSink`; `Camera/` `ICameraInputSource`, `CameraOrbitInput`, `ICameraState`, `LockTarget`; `Presentation/` `IPresentationQueue`, `Anchor`, `SignalType`, `ContinuousId`, `IRumbleOutput`, `RumbleRequest`; `Ui/` `IUiCommandSource`, `UiGesture`, `InputSchemeKind`; `Diagnostics/` `IDiagnosticSink`, `IDiagnosticTap`; `DevTools/` `IDevInstaller`, `IDevScope`, `DevInstallerAttribute`. O namespace é um só em todas: dividir no futuro é mover pasta para asmdef, sem mudar código de consumidor.
- Copie as assinaturas das seções Key Interfaces dos ADRs donos (ADR-008 para `IStepEventSink<T>`/`IStepEventSource<T>`/`IDiagnosticSink`; ADR-009 para registro e arbitragem; ADR-002 emenda C2 para `IActionCommandSink`, ADR-005 emenda C3 para câmera; ADR-013 e ADR-015 para UI e vibração). Não invente membros: onde o ADR não dá a assinatura, crie a interface vazia com um comentário `// assinatura: story do épico <dono>`.
- `IStepEventSink<T>`/`IStepEventSource<T>` têm `where T : unmanaged`.
- O §2 atualizado (emenda de 2026-12-25) aceita enums explicitamente.
- **Não divida em `*.Contracts`** (decisão 1 do lote do TD, ADR-007 §2 e Alternative 4): um assembly só. O gatilho novo da divisão é medido, não contado a olho: recompilação incremental depois de mudar Abstractions > 15 s acima da linha de base, ou mais de 100 tipos. Anote o número de tipos e o tempo de compilação ao fechar a story, como linha de base.
- Story grande (Estimate L): são cerca de 60 tipos num único critério verificado por reflexão e por uma constante de nomes; escreva-a em uma só passada por pasta de domínio e deixe o teste apontar o que falta.

---

## Out of Scope

- Story 003–006: a implementação dos canais (`Realm.Foundation.Events`)
- Implementações dos contratos: cada épico dono

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/Realm.Foundation.Abstractions.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/{Composition,Simulation,Actors,Combat,Locomotion,Camera,Presentation,Ui,Diagnostics,DevTools}/*.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Abstractions/AbstractionsAssemblyTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: asmdef e conteúdo de Abstractions
  - Given: o asmdef
  - Then: `noEngineReferences: true`, `autoReferenced: false` e `references` é exatamente `["Realm.Shared"]`
  - Given: o assembly carregado
  - Then: cada tipo público é interface, struct, enum ou derivado de `System.Attribute`
  - Then: `GetReferencedAssemblies()` não contém `UnityEngine*`
  - Then: todo contrato listado no §2, inclusive os da emenda de 2026-12-25, existe pelo nome (lista numa constante do teste)
  - Then: todo tipo público tem o namespace `Realm.Foundation.Abstractions` e o seu arquivo-fonte fica sob uma das 10 pastas de domínio (varredura dos `.cs` da pasta do asmdef)
  - Edge cases: tipos aninhados públicos entram na varredura; um `delegate` público reprova (é classe); um `.cs` direto na raiz de Abstractions ou numa pasta fora das 10 reprova; um tipo com sufixo de namespace (`...Abstractions.Combat`) reprova; `IActionClock` não tem `event`; `IDevInstaller.Install` recebe `IDevScope`; `IGuardReleaseSource` existe na pasta `Simulation/`
  - Edge cases, membros do lote do TD (uma verificação por reflexão para cada; decidido pelo Igris 2026-12-25):
    - `IActionArbiter.GetMobilitySpeed(ActorId)` devolve `float` (decisão 20)
    - `IActionArbiter.GetPhase(ActorId)` devolve `ActionPhase` (decisão 23)
    - `ICameraInputSource` tem `ConsumeOrbit()` → `CameraOrbitInput`, `ConsumeLockPressed()` → `bool`, `ConsumeLockReleased()` → `bool` e a propriedade `IsLockHeld` (`bool`), e **não** tem `ConsumeSwitchGesture` (decisão 27)
    - `IActionFinishedSink.OnActionsFinished(ReadOnlySpan<ActionFinished>)` devolve `void` (decisão 7)
    - `IActionClockProvider.Get(ActorId)` devolve `IActionClock` (decisão 5)
    - `IArenaLimits` tem as propriedades `int` `MaxActors`, `MaxActiveHitWindows` e `MaxTargets` (decisão 15)
    - `ActionPhase` tem exatamente os valores `None`, `Preparacao`, `Ativa` e `Recuperacao`, nessa ordem (decisão 23)
    - `IDiagnosticTap` tem `void Attach(IDiagnosticSink)` e `void Detach(IDiagnosticSink)` (decisão 13a)
    - `IDevScope` herda de `IServiceResolver` e tem `void Publish<T>(T) where T : class` (decisão 13b)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Abstractions/AbstractionsAssemblyTests.cs`: must exist and pass

**Status**: [x] Exists — 35 casos desta story passam (EditMode batchmode 2026-12-25; 50/50 no assembly)

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md`
- Unlocks: `production/epics/estrutura/story-003-step-event-channel-buffer-duplo.md`

## Completion Notes
**Completed**: 2026-12-25
**Criteria**: 1/1 passing (AC-1 e todos os casos do QA cobertos por `AbstractionsAssemblyTests.cs`)
**Deviations**: ADVISORY — texto de ADR defasado frente ao lote do TD: ADR-007 Key Interfaces ainda mostra `IDevInstaller.Install(IServiceResolver)` e ADR-002 ainda mostra `event Action ActionFinished` no `IActionClock`; o código segue o lote (correto), o texto dos ADRs precisa de sincronização. ADVISORY — `DevInstallerAttribute` com descoberta por reflexão pode perder o construtor sob managed stripping em build IL2CPP; tratar com link.xml/Preserve quando o épico DevTools decidir se entra em development build.
**Linha de base (ADR-007 §2, gatilho de divisão)**: 58 tipos públicos (55 da lista + `SimStage`, `SimTick`, `DiagnosticCode`); compilação de scripts 1,30 s na recompilação incremental de 2026-12-25 (mediu a recompilação do assembly de teste; medir de novo na primeira mudança só em Abstractions).
**Test Evidence**: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Abstractions/AbstractionsAssemblyTests.cs`
**Reviewed by**: lead-programmer (LP-CODE-REVIEW APPROVE); QL-TEST-COVERAGE ADEQUATE; revisão de engine (unity-specialist) aprovada

## Calls beyond the design
Mantidas pelo Igris por delegação de Victor (modo automático, 2026-12-25); Victor pode mudar qualquer uma:
- `SimStage`, `SimTick` (Composition/) e `DiagnosticCode` (Diagnostics/) em Abstractions, para as assinaturas do ADR-003/008 compilarem · kept 2026-12-25
- Enums sem valores com comentário do épico dono (`SimStage`, `CombatState`, `WindowKind`, `ActionCategory`, `RequestSource`, `SignalType`, `DiagnosticCode`); `LateStage` só com `Ui` · kept 2026-12-25
- Structs vazios com comentário de assinatura (`SubscriptionToken`, `SpawnRequest`, `SpawnTicket`, `Anchor`, `ContinuousId`) · kept 2026-12-25
- Construtores posicionais em `ActionRequest`, `LockTarget`, `SimTick` · kept 2026-12-25
- `MoveIntent`, `InputStepSnapshot`, `CameraOrbitInput` como structs mutáveis só de campos · kept 2026-12-25
- `IEngagementSource` em `Combat/` · kept 2026-12-25
- Testes das bordas (delegate, aninhado, pasta, namespace) sobre os predicados da verificação, com fixtures no assembly de teste; subpastas aceitas dentro das pastas de domínio; nome de pasta sensível a maiúsculas · kept 2026-12-25

