# Story 006: Inscrição em canais só na composição, com token descartável

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-008 §5, "Ciclo de vida")
**Requirement**: N/A — sem TR registrado; regra de ciclo de vida dos canais de evento
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação
**ADR Decision Summary**: `Subscribe` só pode ser chamado na composição e devolve um `SubscriptionToken` descartável; inscrição fora da composição é recusada com diagnóstico. Os canais da arena são recriados a cada recarga.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: inscrições na composição; o `SubscriptionToken` é descartado junto com o contexto
- Forbidden: campos estáticos mutáveis para ligar módulos

---

## Acceptance Criteria

*Do ADR-008 §5, escopo desta story (revisado no QL-STORY-READY):*

- [x] O canal tem `Seal()`, chamado ao fim da composição; `Subscribe` depois de `Seal` devolve `default(SubscriptionToken)` e reporta um diagnóstico, sem exceção; descartar o token remove o assinante, e se o descarte ocorrer durante um flush ele não é mais chamado naquele lote enquanto os demais seguem recebendo; descarte duplo e descarte de `default` não fazem nada

---

## Implementation Notes

*Do ADR-008 §5 e Implementation Guideline 7:*

- Quem chama `Seal()` é o `GameRoot`/`SceneContext` ao fim da composição (épico `bootstrap`). Aqui só o método e o comportamento.
- `SubscriptionToken` é struct (Abstractions) com o índice do assinante e uma geração, para que descartar um token velho não remova um assinante novo no mesmo índice; `default` não aponta para nenhum assinante.
- Descarte durante o flush: marque o assinante como removido e pule-o no laço de entrega; compacte a lista fora do flush (sem alocação).
- Descarte duplo e de `default` não geram diagnóstico.

---

## Out of Scope

- Chamada de `Seal()` e recriação dos canais por recarga de arena: épico `bootstrap`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Events/StepEventChannel.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/StepEventSubscriptionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE na 2ª rodada, 2026-12-25):*

- **AC-1**: inscrição e descarte
  - Given: `Seal()` chamado
  - When: há `Subscribe`
  - Then: volta `default(SubscriptionToken)`, 1 diagnóstico, nenhuma exceção, e o flush não chama o recusado
  - Given: A, B e C inscritos e o token de B descartado antes do flush
  - Then: só A e C recebem
  - Given: A, B e C, com A descartando o token de C dentro de `OnEvents`
  - Then: B recebe e C não recebe naquele lote
  - Edge cases: descarte duplo e descarte de `default` não fazem nada e não geram diagnóstico; descartar o token de um assinante que já recebeu não altera o lote corrente; inscrever A, descartar, inscrever B no mesmo índice e descartar de novo o token de A → B continua inscrito e recebe (geração do token; decidido pelo Igris 2026-12-25)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/StepEventSubscriptionTests.cs`: must exist and pass

**Status**: [x] EditMode 167/167 ? production/qa/evidence/estrutura-006-atores-001-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-003-step-event-channel-buffer-duplo.md`
- Unlocks: None

---

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/estrutura-006-atores-001-editmode.xml`
**Reviewed by**: lead-programmer CONCERNS (recusa silenciosa corrigida), qa-lead ADEQUATE, unity-specialist sem bloqueios.

## Calls beyond the design

- **Abstractions (mínimo):** `SubscriptionToken` ganhou campos (dono, índice, geração), `IsValid` e `IDisposable`; novo contrato `ISubscriptionOwner` (`Composition/ISubscriptionOwner.cs`, `Release(in SubscriptionToken)`) para o token alcançar o canal sem o Abstractions conhecer o Events. Não está na lista de Key Interfaces do ADR-008 — registrado no ADR/manifest.
- **`DiagnosticCode.SubscribeAfterSeal = 4`** (novo valor).
- **`MergingStepEventChannel<T>`** passa o `diagnostics` à base por um novo construtor `protected` (transbordo continua silencioso; só a recusa de inscrição usa o sink). Sem isso a fusão recusaria em silêncio.
- Construtor sem diagn?stico obsoleto. Migrar para (capacity, overflow, diagnostics). Seal falha na composi??o se faltar o destino. Teste de regress?o em StepEventChannelTests falhou antes da corre??o e passou depois.
- `Subscribe(null)` depois do selo continua lançando `ArgumentNullException` (erro de programação, não inscrição fora da composição).
- Antes do selo, `Subscribe` durante o flush e tabela cheia continuam lançando (comportamento da 003); depois do selo vira recusa com diagnóstico.
- Índice livre é reaproveitado, mas o assinante novo entra no fim da ordem de entrega.
