# Story 022: Um inimigo e o jogador com as mesmas fichas e os mesmos pedidos recebem decisões idênticas da arbitragem

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 16; regra 1)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§7; TD B4)
**ADR Decision Summary**: A arbitragem e as consultas são iguais para todos os atores; nada sabe se o ator é o jogador.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: toda etapa que itera atores usa `IActorRegistry.ActiveSlots`
- Required: slot 1 é o jogador, e nenhum sistema depende de outro número de slot

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 16:*

- [ ] **GIVEN** um inimigo e o jogador com as mesmas fichas e os mesmos pedidos, **THEN** as decisões da arbitragem são idênticas (mesmas chamadas a `PlayAction`, mesmos estados e mesmas respostas de consulta, quadro a quadro), com `RequestSource` Input para um e IA para o outro

---

## Implementation Notes

*Do ADR-009 §7 e regra 1:*

- Nenhum ramo do 5 lê `ActorKind` nem `RequestSource` para decidir; `RequestSource` serve só ao diagnóstico e ao Debug.
- Roteiro do teste: pedido em Livre, cancelamento por defesa, combo e um forçado de reação, igual para os dois.

---

## Out of Scope

- Story 030: reprodutibilidade em 100 execuções

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ActorAgnosticArbitrationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: jogador e inimigo julgados igual
  - Given: dois atores (`ActorKind` jogador e inimigo) com as mesmas fichas e relógios falsos idênticos, e o mesmo roteiro: pedido em Livre, esquiva por `cancelamento_defesa`, combo fraco_1 → fraco_2, Reação forçada; `RequestSource` Input para um e IA para o outro
  - When: o roteiro roda quadro a quadro
  - Then: a cada passo, as chamadas `PlayAction` (ação, isCancel), `GetState`, `GetCurrentAction`, `IsWindowActive`, `IsInvulnerable`, `WouldAccept` e `FramesUntilWindowAccepting` são iguais para os dois
  - Edge cases: trocar os slots dos dois não muda nada; trocar só o `RequestSource` de um ator não muda nenhuma decisão

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ActorAgnosticArbitrationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-011-ligacao-de-combo.md`, `production/epics/frame-data/story-013-matriz-de-forcados.md`, `production/epics/frame-data/story-020-would-accept-sem-efeito.md`
- Unlocks: None
