# Story 002: Assembly Realm.Foundation.Abstractions com os contratos comuns

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: — (épico sem GDD; fonte: ADR-007 §2)
**Requirement**: N/A — sem TR registrado; contratos consumidos pelos TRs de 4, 5, 1, 2, 15, 58 e 59 (ADR-007 §2)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (com ADR-008 §5, ADR-009, ADR-013 e ADR-015 para as assinaturas)
**ADR Decision Summary**: Todo contrato que um módulo sem engine consome mora em `Realm.Foundation.Abstractions`, assembly sem engine que só contém interfaces, structs, enums e atributos.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Sem API da engine. Mesmo risco de asmdef/Test Framework da story 001.

**Control Manifest Rules (this layer)**:
- Required: Abstractions tem `noEngineReferences: true` e contém só interfaces, structs, enums e atributos, sem tipo da engine
- Required: contrato consumido por módulo sem engine mora em Abstractions ou no próprio módulo
- Forbidden: contratos em módulos `*.Contracts` separados no MVP (Abstractions único)

---

## Acceptance Criteria

*Do ADR-007 §2, escopo desta story:*

- [ ] `Realm.Foundation.Abstractions.asmdef` em `Assets/Game/Foundation/Abstractions/` com `noEngineReferences: true` e `references` exatamente `["Realm.Shared"]`, contendo todos os contratos listados no ADR-007 §2; todo tipo público é interface, struct, enum ou atributo, e nenhum referencia assembly `UnityEngine*` (conferido por reflexão)

---

## Implementation Notes

*Do ADR-007 §2 e das Key Interfaces dos ADRs citados:*

- Lista do ADR-007 §2 (fonte da constante do teste): `IServiceInstaller`, `IServiceRegistry`, `IServiceResolver`, `ISimulationStep`, `IStepEventSink<T>`, `IStepEventSource<T>`, `IGameOutcomeSink`, `IActionClock`, a fonte de soltura de guarda, `IDataCatalog<T>`, `IDiagnosticSink`, `SubscriptionToken`, `IDevInstaller`, `DevInstallerAttribute`, `IActorRegistry`, `IActorLifecycleParticipant`, `ISpawnResultSink`, `SpawnRequest`, `SpawnTicket`, `ActorKind`, `IActionArbiter`, `IPresentationQueue`, `IActionCommandSink`, `ICameraInputSource`, `ICameraState`, `LockTarget`, `Anchor`, `SignalType`, `ContinuousId`, `CombatState`, `WindowKind`, `ActionRequest`, `ActionCategory`, `RequestSource`, `IUiCommandSource`, `UiGesture`, `InputSchemeKind`, `IRumbleOutput` e `RumbleRequest` (ADR-015).
- Copie as assinaturas das seções Key Interfaces dos ADRs donos (ADR-008 para `IStepEventSink<T>`/`IStepEventSource<T>`/`IDiagnosticSink`; ADR-009 para registro e arbitragem; ADR-002 emenda C2 para `IActionCommandSink`, ADR-005 emenda C3 para câmera; ADR-013 e ADR-015 para UI e vibração). Não invente membros: onde o ADR não dá a assinatura, crie a interface vazia com um comentário `// assinatura: story do épico <dono>`.
- `IStepEventSink<T>`/`IStepEventSource<T>` têm `where T : unmanaged`.
- O §2 atualizado (emenda de 2026-12-25) aceita enums explicitamente.
- Abstractions já passou dos ~30 tipos em que o ADR-007 prevê dividir em `*.Contracts`. **Não divida nesta story** (risco registrado no épico; decisão antes de abrir `frame-data`).

---

## Out of Scope

- Story 003–006: a implementação dos canais (`Realm.Foundation.Events`)
- Implementações dos contratos: cada épico dono

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/Realm.Foundation.Abstractions.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/*.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Abstractions/AbstractionsAssemblyTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: asmdef e conteúdo de Abstractions
  - Given: o asmdef
  - Then: `noEngineReferences: true` e `references` é exatamente `["Realm.Shared"]`
  - Given: o assembly carregado
  - Then: cada tipo público é interface, struct, enum ou derivado de `System.Attribute`
  - Then: `GetReferencedAssemblies()` não contém `UnityEngine*`
  - Then: todo contrato listado no §2 existe pelo nome (lista numa constante do teste)
  - Edge cases: tipos aninhados públicos entram na varredura; um `delegate` público reprova (é classe)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Abstractions/AbstractionsAssemblyTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md`
- Unlocks: `production/epics/estrutura/story-003-step-event-channel-buffer-duplo.md`
