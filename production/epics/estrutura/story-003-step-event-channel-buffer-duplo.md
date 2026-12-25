# Story 003: StepEventChannel com buffer duplo e flush sem alocação

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-008 §5)
**Requirement**: N/A — sem TR registrado; mecanismo usado por TR-atributos-002 e TR-dano-004 (eventos de passo)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (com ADR-007 §2 para o assembly)
**ADR Decision Summary**: Eventos de passo vão por `StepEventChannel<T>` em `Realm.Foundation.Events` (sem engine), com buffer duplo, entregues em lote na subetapa 6b ou no `LateUpdate` quando nenhum passo roda.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, .NET Standard 2.1 (`ReadOnlySpan<T>`). `Is.Not.AllocatingGCMemory()` vem de `UnityEngine.TestTools.Constraints`; funciona porque o asmdef de teste tem engine, embora o módulo não tenha.

**Control Manifest Rules (this layer)**:
- Required: `Realm.Foundation.Events` com `noEngineReferences: true`, referenciando só Shared e Abstractions
- Required: tipos de evento `unmanaged`, do assembly do dono
- Guardrail: zero alocação por passo de combate (`Is.Not.AllocatingGCMemory()`)

---

## Acceptance Criteria

*Do ADR-008 §5, escopo desta story:*

- [ ] Em `Realm.Foundation.Events`, o flush do `StepEventChannel<T>` entrega o lote corrente a cada assinante na ordem de inscrição; eventos publicados dentro de `OnEvents` saem no flush seguinte e o lote corrente não muda; flush sem eventos não chama ninguém; o flush não aloca

---

## Implementation Notes

*Do ADR-008 §5 e Implementation Guidelines 6–8:*

- Asmdef `Realm.Foundation.Events` em `Assets/Game/Foundation/Events/`, `noEngineReferences: true`, `autoReferenced: false`, referências `Realm.Shared` e `Realm.Foundation.Abstractions`.
- Implementa `IStepEventSource<T>` (Subscribe) e um `Publish(in T)` usado pelo dono do domínio; `T : unmanaged`.
- **Buffer duplo:** no flush, o canal entrega o buffer A (como `ReadOnlySpan<T>`) e passa a gravar no B. O que um assinante publicar dentro de `OnEvents` vai para o B e sai no próximo lote.
- Buffers pré-alocados no construtor (capacidade declarada); nada de `List<T>` crescendo, LINQ, closures ou boxing no flush.
- Quem chama o flush (subetapa 6b do `SimulationLoop` ou `LateUpdate` sem passo) é do épico `bootstrap`; aqui só o método `Flush()`.
- Assinante nunca guarda o span nem muda estado de jogo em `OnEvents` (diretriz 6): isso é regra do consumidor, não teste daqui.

---

## Out of Scope

- Story 004: variante com fusão por chave
- Story 005: capacidade, transbordo e `Sequence`
- Story 006: `Seal()` e descarte de `SubscriptionToken`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Events/Realm.Foundation.Events.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Events/StepEventChannel.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/StepEventChannelTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: buffer duplo e flush
  - Given: assinantes A, B e C inscritos nessa ordem e 3 eventos publicados
  - When: há flush
  - Then: cada um recebe o lote [e1, e2, e3], na ordem A, B, C
  - Given: B publica e4 dentro de `OnEvents`
  - Then: C ainda vê o lote original; e4 só sai no flush seguinte
  - Given: canal e assinantes aquecidos
  - Then: `Assert.That(() => channel.Flush(), Is.Not.AllocatingGCMemory())`
  - Edge cases: flush sem eventos não chama nenhum assinante; flush sem assinantes descarta o lote; dois flushes seguidos não reentregam nada

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/StepEventChannelTests.cs`: must exist and pass

**Status**: [x] Exists — 19 testes desta story passam (EditMode batchmode 2026-12-25; 70/70 no assembly)

---

## Dependencies

- Depends on: `production/epics/estrutura/story-002-realm-foundation-abstractions.md`
- Unlocks: `production/epics/estrutura/story-004-canal-fundido-por-chave.md`, `production/epics/estrutura/story-005-canal-sem-fusao-capacidade-e-transbordo.md`, `production/epics/estrutura/story-006-inscricao-so-na-composicao.md`

## Completion Notes
**Completed**: 2026-12-25
**Criteria**: 1/1 passing (AC-1 e todos os casos do QA cobertos por `StepEventChannelTests.cs`)
**Deviations**: ADVISORY — o teste de alocação mede o Mono do Editor; zero alocação num player IL2CPP só se prova com `ProfilerRecorder` de GC.Alloc num development build (fica para o perf do M1). ADVISORY — LP-CODE-REVIEW CONCERNS resolvidos nesta story com 3 testes (assinante que lança, Subscribe dentro de OnEvents, mesma instância duas vezes); notas repassadas à estrutura-004 (gancho de ordenação) e à bootstrap-006 (proteger o laço de flush).
**Test Evidence**: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/StepEventChannelTests.cs`
**Reviewed by**: lead-programmer (LP-CODE-REVIEW CONCERNS → revisado: testes acrescentados); QL-TEST-COVERAGE ADEQUATE; revisão de engine (unity-specialist) aprovada

## Calls beyond the design
Mantidas pelo Igris por delegação de Victor (modo automático, 2026-12-25); Victor pode mudar qualquer uma:
- Capacidade obrigatória e > 0, sem padrão (`StepEventChannel.cs`) · kept 2026-12-25
- Tabela fixa de 8 assinantes por padrão; `Subscribe` lança quando enche (só na composição) · kept 2026-12-25
- `Publish` devolve `bool`; com o lote cheio descarta o evento mais novo, `OnOverflow` vazio até a 005 · kept 2026-12-25
- `Subscribe` devolve `default(SubscriptionToken)` até a 006 · kept 2026-12-25
- Mesma instância inscrita duas vezes recebe o lote duas vezes (a 006 deve identificar a inscrição, não a instância, no descarte do token) · kept 2026-12-25
- `Flush`/`Subscribe` dentro de `OnEvents` lançam; exceção de assinante propaga e os seguintes perdem o lote · kept 2026-12-25
- Classe não `sealed`, com `virtual Append`/`OnOverflow` e `protected PendingEvents` para 004/005; só thread principal · kept 2026-12-25

