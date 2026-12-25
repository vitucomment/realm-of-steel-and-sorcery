# Story 010: Um diagnóstico enviado por qualquer sistema aparece no console com o sistema de origem e no log do Unity

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 9)
**Requirement**: `TR-debug-???` (nenhum TR cobre o log do console)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5), com ADR-008 (diagnóstico sem debug no runtime)
**ADR Decision Summary**: Os módulos reportam problemas a um `IDiagnosticSink` (contrato em `Realm.Foundation.Abstractions`, `Report(DiagnosticCode, ActorId, int)`); em desenvolvimento quem mostra é o `Realm.Foundation.DevTools`, no build final eles vão para o log. Nenhum runtime referencia o debug.
**ADR Version**: 2026-12-25 (ADR-007); 2026-12-25 (ADR-008)

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Use `UnityEngine.Debug.LogWarning`/`LogError` qualificado: o namespace `Realm.Foundation.DevTools` não sombreia, mas qualificar evita surpresa.

**Control Manifest Rules (this layer)**:
- Required: runtime nunca referencia `*.DevTools`; o debug só observa
- Forbidden: estado estático; `IDebugViewRegistry` no runtime
- Guardrail: zero alocação no passo (o diagnóstico é guardado como struct e formatado fora do passo)

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 9), escopo desta story:*

- [ ] Um `IDiagnosticSink.Report` feito por um módulo em desenvolvimento aparece no histórico do console com o sistema de origem, o código e o ator, e também no log do Unity com a severidade do código (aviso ou erro)

---

## Implementation Notes

*Do ADR-008 (Diagnóstico sem debug no runtime) e ADR-007 §5:*

- O `IDiagnosticSink` do runtime é registrado pelo Bootstrap e vai ao log no build final. O sink do Bootstrap é um distribuidor com anel dos últimos 64 diagnósticos e expõe `IDiagnosticTap { Attach(IDiagnosticSink); Detach(IDiagnosticSink) }` (Abstractions; ADR-007 §5, emenda 2026-12-25). O núcleo resolve o `IDiagnosticTap` e se anexa no próprio `Install`; o anel é reenviado no `Attach`, então o que veio antes também aparece, sem que o runtime conheça o núcleo.
- `Report` é chamado dentro do passo: o núcleo só copia o struct para um buffer circular pré-alocado; a formatação do texto acontece no `LateUpdate` e só com o console aberto (ou na escrita para o log do Unity, que já acontece no runtime e não deve duplicar a linha).
- Sistema de origem: derivado do `DiagnosticCode` (cada código pertence a um módulo dono), sem campo novo no contrato.
- Erros de ID ausente do catálogo (GDD 6, regra 10) chegam pelo mesmo caminho.

---

## Out of Scope

- Story 018: exibição na interface do console
- Épico `bootstrap`: o distribuidor do sink do runtime e o `IDiagnosticTap`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Console/DiagnosticConsoleListener.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DiagnosticConsoleListenerTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: diagnóstico no console e no log do Unity
  - Given: o núcleo instalado, anexado por `IDiagnosticTap.Attach` ao `IDiagnosticSink` do runtime, e um código de aviso do módulo X com um ator conhecido
  - When: X chama `Report` dentro de um passo e o console é aberto no `LateUpdate`
  - Then: o histórico tem 1 linha com o nome do módulo X, o código e o ator
  - And: `LogAssert.Expect(LogType.Warning, ...)` vê exatamente 1 linha no log do Unity (sem duplicar a do runtime)
  - Given: um código de erro
  - Then: o log do Unity recebe `LogType.Error` e o histórico mostra severidade erro
  - Edge cases: `Report` com o console fechado guarda e mostra a linha ao abrir; mais diagnósticos que a capacidade do buffer mantêm os mais recentes sem realocar; `Report` dentro do passo não aloca; diagnóstico sem ator mostra o campo vazio sem exceção

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DiagnosticConsoleListenerTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-002-registro-e-execucao-de-comandos.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`IDiagnosticSink`); épico `bootstrap` (`production/epics/bootstrap/EPIC.md`, distribuidor do `IDiagnosticSink` com `IDiagnosticTap`, story bootstrap/010)
- Unlocks: `production/epics/debug/story-018-interface-do-console.md`
