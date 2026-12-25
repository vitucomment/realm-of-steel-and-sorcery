# Story 013: Um forçado recebido num passo é aplicado no passo seguinte pela matriz de transição, com PlayAction antes de gravar o estado

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (regras 8 e 15.6; States and Transitions)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§3 itens 1–2; Implementation Guidelines 7 e 12)
**ADR Decision Summary**: `RequestForced` grava em `forcedNext`; na etapa 2 do passo seguinte, `forcedNow ← forcedNext`; se a matriz permite, o 5 chama `PlayAction(forçada, isCancel: true)` e só então grava Morto, PosturaQuebrada ou Reagindo, limpa o buffer em PosturaQuebrada e Morto e pula o voluntário; forçado que não se aplica vai ao `IDiagnosticSink` em desenvolvimento.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; dublês de `IActionCommandSink` (grava a ordem das chamadas) e `IDiagnosticSink`.

**Control Manifest Rules (this layer)**:
- Required: forçados valem só no passo seguinte ao pedido (`forcedNext`/`forcedNow`)
- Required: o 5 chama `PlayAction` da ação forçada antes de gravar Morto ou PosturaQuebrada
- Forbidden: nunca aplicar forçados no mesmo passo em que chegam [forced_same_step]

---

## Acceptance Criteria

*Do ADR-009 §3 (matriz de transição) e da regra 15.6 do GDD:*

- [ ] Um forçado pedido no passo N não muda nada no passo N e é aplicado na etapa 2 do N+1 conforme a matriz (Livre/EmAcao/Reagindo aplicam Morte, Quebra e Reação; PosturaQuebrada só aplica Morte; Morto ignora tudo), com `PlayAction(forçada, isCancel: true)` chamado antes da escrita do estado, buffer limpo em PosturaQuebrada e Morto e o forçado ignorado reportado ao `IDiagnosticSink`

---

## Implementation Notes

*Do ADR-009 §3–4:*

- `IForcedRequestSink` (módulo) é implementado pelo `FrameDataArbiter`; a matriz de assemblies restringe quem o referencia (15, 16, 18 e DevTools).
- O teste prova a ordem "`PlayAction` antes do estado" com um dublê de `IActionCommandSink` que lê `GetState` durante a chamada e vê o estado antigo.
- Reação aplicada em Reagindo é "Reagindo (nova)".
- A ação forçada vem de `ForcedRequest.Action`; o 5 não escolhe animação de reação (é do 18).

---

## Out of Scope

- Story 014: prioridade entre forçados no mesmo passo e contra o voluntário
- Story 015: super armor

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/IForcedRequestSink.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/ForcedTransitionMatrix.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ForcedTransitionTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/FakeDiagnosticSink.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: matriz de transição dos forçados, aplicada no passo seguinte
  - Given: ator no estado E (Livre, EmAcao, Reagindo, PosturaQuebrada, Morto) e `RequestForced(K)` com K em {Morte, Quebra, Reação}, recebido na etapa 5 do passo N (`[TestCase]` para as 15 combinações)
  - When: termina o passo N e roda a etapa 2 do passo N+1
  - Then: no passo N nada muda (estado, ação, buffer; nenhuma `PlayAction`); no N+1, as células "aplica" geram `PlayAction(ForcedRequest.Action, isCancel: true)` e o estado vira Morto / PosturaQuebrada / Reagindo; as células "ignora" não chamam `PlayAction`, não mudam o estado e mandam um relato ao `IDiagnosticSink` falso
  - Then: o dublê de `IActionCommandSink` lê `GetState` dentro de `PlayAction` e vê o estado antigo (ordem "PlayAction antes do estado")
  - Then: com um pedido voluntário pendente, a entrada em PosturaQuebrada ou Morto limpa o buffer; a entrada em Reagindo não limpa
  - Edge cases: Reação em Reagindo gera nova `PlayAction` ("Reagindo (nova)"); forçado aplicado pula o voluntário naquele passo; `forcedNext` do N não vaza para o N+2

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ForcedTransitionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-004-fim-de-acao-volta-a-livre.md`
- Unlocks: `production/epics/frame-data/story-012-pedido-descartado-em-postura-quebrada-ou-morto.md`, `production/epics/frame-data/story-014-prioridade-no-mesmo-passo.md`, `production/epics/frame-data/story-015-super-armor-e-quebra.md`, `production/epics/frame-data/story-016-troca-de-golpes-independe-da-ordem.md`, `production/epics/frame-data/story-029-zero-alocacao-em-1000-passos.md`
