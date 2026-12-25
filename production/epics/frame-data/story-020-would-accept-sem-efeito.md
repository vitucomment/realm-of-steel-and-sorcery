# Story 020: WouldAccept responde pela F2 o mesmo que a etapa 2 decidiria, sem mudar estado nem buffer

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (regra 14, "o pedido X seria aceito agora?")
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§7)
**ADR Decision Summary**: `WouldAccept(actor, request)` é a F2 sem efeito; as consultas leem o estado da última etapa 2 ou 3 concluída e são iguais para todos os atores.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca deixar as consultas de `IActionArbiter` mudarem estado

---

## Acceptance Criteria

*Do ADR-009 §7 e regra 14 do GDD:*

- [ ] Para cada combinação de estado (Livre, EmAcao dentro e fora de uma janela de cancelamento que aceita a categoria, PosturaQuebrada, Morto), `WouldAccept` devolve o mesmo que a etapa 2 decide para um pedido novo idêntico, e chamá-lo não altera estado, `currentAction`, buffer nem forçados

---

## Implementation Notes

*Do ADR-009 §7:*

- Reusa a função pura da F2 da story 008, com idade 0 (pedido hipotético novo).
- O teste compara um instantâneo do estado do slot antes e depois de N chamadas.

---

## Out of Scope

- Story 021: quadros até a próxima janela

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/WouldAcceptTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `WouldAccept` = decisão da etapa 2, sem efeito
  - Given: o ator em cada caso: Livre; EmAcao dentro de janela de cancelamento que aceita a categoria; EmAcao fora de janela; PosturaQuebrada; Morto (`[TestCase]`)
  - When: `WouldAccept(pedido)` é chamado 10 vezes, e depois o mesmo pedido é feito por `Request` e a etapa 2 roda num arbiter clonado do mesmo arranjo
  - Then: `WouldAccept` devolve verdadeiro exatamente quando a etapa 2 chama `PlayAction` (Livre e dentro da janela: verdadeiro; fora, PosturaQuebrada e Morto: falso)
  - Then: o instantâneo do slot (estado, `currentAction`, buffer, `forcedNext`, `forcedNow`, quadros) é igual antes e depois das 10 chamadas
  - Edge cases: com um pedido antigo no buffer, `WouldAccept` de outro pedido não o substitui; Reagindo sem janela → falso; categoria fora da bitmask da janela ativa → falso; chamada sem alocação

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/WouldAcceptTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-008-aceitacao-por-janela-de-cancelamento.md`, `production/epics/frame-data/story-013-matriz-de-forcados.md`
- Unlocks: `production/epics/frame-data/story-022-mesmas-decisoes-para-jogador-e-inimigo.md`
