# Story 007: Uma exceção dentro de um estágio falha o passo em desenvolvimento e, em build final, descarta só o acerto corrente com diagnóstico, sem nada aplicado pela metade, e o lote segue

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Core Rules, regra 6 "Contrato dos estágios")
**Requirement**: `TR-dano-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação ("Estágios", item Exceção dentro de um estágio)
**ADR Decision Summary**: Em desenvolvimento, exceção de estágio é falha do passo (assert com o pacote no diagnóstico); em build final, o acerto corrente é descartado com diagnóstico e o lote segue; as partes já calculadas de um acerto descartado não são publicadas.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. O módulo não tem engine, então não há `Debug.Assert` da Unity: a política (falhar ou descartar) é um valor injetado na construção, escolhido pelo instalador conforme o build. O teste cobre as duas políticas.

**Control Manifest Rules (this layer)**:
- Required: exceção dentro de estágio: em desenvolvimento, falha do passo com o pacote no diagnóstico; em build final, descarta o acerto corrente com diagnóstico e segue o lote
- Required: diagnóstico pelo `IDiagnosticSink` injetado

---

## Acceptance Criteria

*Do ADR-001 "Exceção dentro de um estágio":*

- [ ] Com três acertos no lote e um `IImpactStage` falso que lança no segundo: na política de desenvolvimento, `ResolveBatch` propaga a falha com o pacote no diagnóstico; na política de build final, o segundo acerto não aparece em `HitResolved` nem em `ActorDied`, um diagnóstico é reportado, e o primeiro e o terceiro resolvem normalmente

---

## Implementation Notes

*Do ADR-001 "Exceção dentro de um estágio":*

- "Nada aplicado pela metade" vem da ordem: a escrita de vida é no estágio 3, depois das anotações de 1 e 2. Uma exceção no 4 ou no 6 acontece depois da escrita: o ADR aceita isso e manda não publicar as partes do acerto descartado. Registrar no diagnóstico em que estágio foi, para o Debug.
- `try/catch` em volta do acerto inteiro, não de cada estágio; sem alocar no caminho feliz (o `catch` só roda no erro).
- Um `DiagnosticCode` próprio (ex.: `HitStageException`) é acrescentado à enumeração; conferir com o dono de `DiagnosticCode` (épico estrutura) onde a enumeração vive.

---

## Out of Scope

- Story 021: transbordo do lote (outro diagnóstico)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/StageFailurePolicy.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/StageExceptionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: exceção dentro de estágio
  - Given: três acertos (alvos distintos) e um `IImpactStage` falso que lança só no segundo; política de desenvolvimento
  - When: `ResolveBatch()`
  - Then: a falha se propaga (`Assert.Throws`) e o diagnóstico/mensagem identifica o pacote (alvo e `golpe_id`) e o estágio
  - Given: o mesmo cenário com a política de build final
  - When: `ResolveBatch()` e flush dos canais
  - Then: não lança; `HitResolved` traz só o primeiro e o terceiro, na ordem; `ActorDied` não traz o segundo alvo (mesmo com acerto letal); o `IDiagnosticSink` recebe um `HitStageException` (ou o código acordado com o dono de `DiagnosticCode`) com o estágio no detalhe; o primeiro e o terceiro têm vida e eventos normais
  - Edge cases: exceção no `IDefenseStage` (antes do estágio 3) não deixa `Alter` no segundo alvo; não afirmar sobre a vida do segundo alvo quando a exceção é no 4 ou no 6 (o ADR aceita a escrita já feita); caminho feliz sem exceção não aloca

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/StageExceptionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-003-invencivel-encerra-o-acerto.md`, `production/epics/dano/story-020-acerto-resolvido-com-cada-estagio.md` (para observar a não publicação)
- Unlocks: —
