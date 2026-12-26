# Story 001: HitPacket, HitResult e as saídas de estágio são readonly struct unmanaged em Realm.Core.Damage, assembly sem engine que passa na verificação da matriz

> **Epic**: Dano e pipeline de acerto
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Core Rules, regra 1 "Pacote de acerto"; regra 15 "Sem estado estático")
**Requirement**: `TR-dano-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (seção "Tipos do lote"; com ADR-007 para a matriz e ADR-008 regra 8 para tipos de evento unmanaged)
**ADR Decision Summary**: `HitPacket`, `HitResult` e as saídas de estágio ficam em `Realm.Core.Damage` (sem engine), como `readonly struct` unmanaged montados só com tipos de `Realm.Shared` (`ActorId`, `ActionId`, `DefHandle`, `Float3`, enums), para poderem viajar dentro do evento `HitResolved` sem alocação.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, `noEngineReferences: true`. A restrição `unmanaged` é verificada pelo compilador (um método genérico `where T : unmanaged` no teste instanciado com cada tipo).

**Control Manifest Rules (this layer)**:
- Required: `HitPacket`, `HitResult` e saídas de estágio são `readonly struct` unmanaged em `Realm.Core.Damage`, só com tipos de `Realm.Shared`
- Required: tipos de evento são `unmanaged` e pertencem ao assembly do dono (ADR-008)
- Forbidden: nada estático mutável; serviço criado pelo Bootstrap (regra 15 do GDD)

---

## Acceptance Criteria

*Do ADR-001 "Tipos do lote" e da regra 1 do GDD 15, escopo desta story:*

- [x] `HitPacket`, `HitResult`, `DefenseOutcome`, `PostureOutcome`, `StatusOutcome` e `ImpactOutcome` existem em `Realm.Core.Damage` como `readonly struct` unmanaged sem campos de referência, com os campos da regra 1 do GDD 15 no `HitPacket`; o asmdef `Realm.Core.Damage` (`noEngineReferences: true`) tem sua linha em `tools/ci/assembly-matrix.json` e o `Check-Assemblies.ps1` passa

---

## Implementation Notes

*Do ADR-001 "Tipos do lote" e "Estágios":*

- `HitPacket`: `Attacker` (`ActorId`, `ActorId` do slot 0 = ambiente), `Target`, `Action` (`ActionId`) e índice da janela de golpe, `HitId` (`uint`, atribuído pelo Ataque 12 antes da varredura), `DamageType` (`DefHandle`), `HitMultiplier`, `PostureDamage`, `ImpactLevel` (0–3), `Flags` (enum `[Flags]`: `Unblockable`, `Parryable`, `NoDefense`), `ContactPoint` e `Normal` (`Float3`), `Material` (`DefHandle`), `Part` (enum `Normal`, `WeakPoint`), `Frame`, e `BaseDamage` (só para atacante ausente, não negativo).
- `HitResult`: a cópia de cada parte (`DefenseOutcome`, `PostureOutcome`, `StatusOutcome`, `ImpactOutcome`), dano final, termos de F1 para o log do Debug (story 025) e flags `Killed`, `Immune`, `Invulnerable`. Só o resolvedor monta o `HitResult` (stories seguintes).
- `DefenseOutcome` carrega o tipo (`None`, `Block`, `Parry`, `Counterspell`) e o `BlockFactor`.
- `StageVerdict { Continue, Stop }` e as interfaces de estágio do ADR-001 (`IDefenseStage`, `IPostureStage`, `IStatusEffectStage`, `IImpactStage`, `IHitPacketSink`, `IPhaseGuard`, `IDamageQuery`) são declaradas aqui com as assinaturas literais do ADR; o comportamento vem nas stories 002 em diante.
- Asmdef pelo template da story 009 do épico estrutura; referências: `Realm.Shared`, `Realm.Foundation.Abstractions`, `Realm.Core.Attributes`, `Realm.Core.Attributes.Writing` (o 15 está na matriz de escrita de recursos), `Realm.Core.FrameData` (para `IForcedRequestSink`). A linha da matriz lista exatamente essas.

---

## Out of Scope

- Story 002: o resolvedor e a ordenação do lote
- Story 020: o canal `HitResolved` que transporta estes tipos

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/Realm.Core.Damage.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitPacket.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitResult.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/StageOutcomes.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/StageContracts.cs`
- `tools/ci/assembly-matrix.json` (linha de `Realm.Core.Damage`)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageTypesTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: tipos do lote unmanaged em `Realm.Core.Damage` e linha da matriz
  - Given: um método genérico de teste `AssertUnmanaged<T>() where T : unmanaged`
  - When: ele é instanciado com `HitPacket`, `HitResult`, `DefenseOutcome`, `PostureOutcome`, `StatusOutcome` e `ImpactOutcome` (o teste só compila se todos forem unmanaged)
  - Then: por reflexão, cada tipo é `IsValueType`, tem `IsReadOnly` (atributo `IsReadOnlyAttribute`), vive no namespace/assembly `Realm.Core.Damage` e nenhum campo é tipo de referência; o `HitPacket` tem os campos da regra 1 do GDD 15 listados nas Implementation Notes (`Attacker`, `Target`, `Action`, `HitId`, `DamageType`, `HitMultiplier`, `PostureDamage`, `ImpactLevel`, `Flags`, `ContactPoint`, `Normal`, `Material`, `Part`, `Frame`, `BaseDamage`)
  - Given: o asmdef `Realm.Core.Damage.asmdef`
  - Then: `noEngineReferences` é `true`; as referências são exatamente as da linha nova de `tools/ci/assembly-matrix.json`; `Check-Assemblies.ps1` sai com código 0 (saída retida como evidência)
  - Edge cases: `HitPacketFlags` é `[Flags]` com `Unblockable`, `Parryable`, `NoDefense` em bits distintos; nenhum campo estático mutável no assembly (reflexão: nenhum `static` não `readonly`/`const`); uma referência extra no asmdef (fora da matriz) faz o `Check-Assemblies.ps1` falhar (teste negativo manual ou de CI)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageTypesTests.cs`: must exist and pass
- Saída do `Check-Assemblies.ps1` sem erro com a linha nova da matriz

**Status**: [x] EditMode 417/417 — production/qa/evidence/sprint-006-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md`, `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`, `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`
- Unlocks: `production/epics/dano/story-002-ordem-deterministica-do-lote.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-006-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 417/417.

## Calls beyond the design

- A linha da matriz lista as cinco referências do ADR; o asmdef referencia por ora só Realm.Shared e Realm.Foundation.Abstractions, porque Attributes, Attributes.Writing e FrameData ainda não existem (entram nas stories atributos-001 e frame-data-001)
- Campos não detalhados no ADR: StrikeWindow (int), ImpactLevel (byte), PostureOutcome {Recipient, Applied, Broken}, StatusOutcome {Effect, AppliedCount}, ImpactOutcome {HitStopFrames, ReactionLevel, Knockback}
- Termos da F1 num readonly struct DamageTerms e marcas Killed/Immune/Invulnerable no enum [Flags] HitResultFlags
- Teste extra confere in/in/out nas assinaturas dos estágios (regra 6 do GDD 15)
