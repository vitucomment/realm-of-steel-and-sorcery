# Story 012: Um pedido voluntário que chega em Postura quebrada ou Morto é descartado na chegada, sem entrar no buffer

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Edge Case "pedido durante Postura quebrada ou Morto"; F2, `valido(p)`)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§3, último parágrafo)
**ADR Decision Summary**: Pedidos durante PosturaQuebrada ou Morto são descartados na chegada; um pedido novo substitui o pendente.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: o 5 é o único escritor de `combatState`
- Forbidden: nunca usar LINQ ou closures no passo

---

## Acceptance Criteria

*Do GDD (Edge Cases, pedidos) e ADR-009 §3:*

- [ ] Com o ator em PosturaQuebrada ou Morto, `Request` não grava nada no buffer (o pedido pendente anterior, se houver, também já foi limpo pela entrada no estado) e nenhuma ordem sai na etapa 2 seguinte; ao voltar a Livre depois da quebra, o buffer está vazio

---

## Implementation Notes

*Do ADR-009 §3:*

- Teste de estado no início de `Request`, sem alocar e sem diagnóstico (é esperado, não é erro).
- A limpeza do buffer na entrada em PosturaQuebrada e Morto é da story 013; aqui só a recusa na chegada.

---

## Out of Scope

- Story 013: matriz de forçados e limpeza do buffer

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/RequestRejectionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: recusa na chegada em PosturaQuebrada e Morto
  - Given: ator em PosturaQuebrada (e, num segundo caso, em Morto) com buffer vazio
  - When: `Request(esquiva)` na etapa 1
  - Then: o buffer continua vazio, nenhuma `PlayAction` sai na etapa 2 seguinte e o `IDiagnosticSink` falso não recebe nada
  - Given: ator em PosturaQuebrada que recebeu pedidos durante a quebra
  - When: a ação de quebra termina (`ActionFinished`) e o ator volta a Livre
  - Then: o buffer está vazio e a etapa 2 seguinte não chama `PlayAction`
  - Edge cases: `Request` em PosturaQuebrada não aloca (`Is.Not.AllocatingGCMemory`); um pedido feito no mesmo passo em que a quebra é aplicada, mas antes dela (etapa 1, ainda EmAcao), é limpo pela entrada no estado (story 013)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/RequestRejectionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-013-matriz-de-forcados.md`
- Unlocks: None
