# Story 008: Esquiva pedida no quadro 12 do fraco_2 com cancelamento_defesa [16, 30] sai no 16; com o cancelamento em [24, 30], expira no 23

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 4; regras 6 e 7; F2)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§2 "Idade do buffer" e §3 item 3)
**ADR Decision Summary**: A idade do buffer é inteira, em quadros de ação, e envelhece no lote do fim da etapa 3 pelo avanço do `Tick`; na etapa 2, o pedido válido (`ageFrames ≤ janela_buffer`) é aceito se o ator está em Livre ou se uma janela de cancelamento ativa contém a categoria na bitmask; expirado, é descartado sem efeito.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; relógio falso avançando 1 quadro por passo.

**Control Manifest Rules (this layer)**:
- Required: a idade do buffer é inteira, em quadros de ação, e envelhece depois do `Tick`
- Forbidden: nunca usar `Time` ou o passo real para a idade do buffer

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 4 (F2):*

- [ ] **GIVEN** o fraco_2 com `cancelamento_defesa` [16, 30], **WHEN** esquiva é pedida no quadro 12, **THEN** ela é aceita no quadro 16 (idade 4); **GIVEN** o cancelamento em [24, 30], **THEN** o pedido expira no 23 e a esquiva não sai

---

## Implementation Notes

*Do ADR-009 §2–3 e F2:*

- `janela_buffer` vem do asset de configuração global do módulo (DTO pelo `IDataCatalog<T>`, padrão 10, faixa 4–20 conferida na story 026). Nada de constante no código.
- Envelhecimento: `curFrame − prevFrame` sem troca de ação; `curFrame` da ação nova se houve `PlayAction` na etapa 2; 0 congelado; pedido nascido na etapa 1 recebe só o avanço do próprio passo (`bornThisStep`).
- F2: `valido ∧ (Livre ∨ ∃ janela de cancelamento ativa com a categoria na bitmask)`; `cancelamento_defesa` aceita esquiva e defesa, `cancelamento_combo` aceita os ataques e skills listados.
- Aceito em EmAcao → `PlayAction(ação, isCancel: true)`.
- A F2 vira uma função pura reutilizada por `WouldAccept` (story 020).

---

## Out of Scope

- Story 009: substituição do pedido
- Story 010: idade no hit-stop
- Story 011: ligação de combo

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/RequestAcceptance.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/FrameDataConfig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/CancelWindowAcceptanceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F2 com `cancelamento_defesa` [16, 30] e [24, 30]
  - Given: config global de teste com `janela_buffer` = 10; ator em EmAcao com fraco_2 de teste, `cancelamento_defesa` [16, 30] aceitando esquiva; relógio falso avançando 1 por passo
  - When: `Request(esquiva)` na etapa 1 do passo em que o ator está no quadro 12
  - Then: nenhuma `PlayAction` nos passos dos quadros 12 a 15; na etapa 2 do passo em que `curFrame` é 16, sai exatamente uma `PlayAction(esquiva, isCancel: true)` com a idade do pedido = 4; estado EmAcao, ação atual = esquiva, buffer vazio
  - Given: o mesmo roteiro com `cancelamento_defesa` [24, 30]
  - Then: no passo do quadro 23 o pedido está expirado (idade 11 > 10) e é descartado; nenhuma `PlayAction` sai até o fim da ação, inclusive no quadro 24
  - Edge cases: limite exato, janela em [22, 30] → aceito com idade 10; janela em [23, 30] → não sai (idade 11); `janela_buffer` lido do config (trocar para 4 muda o resultado do caso [16, 30] para expirado); janela `cancelamento_combo` que não lista a categoria esquiva não aceita

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/CancelWindowAcceptanceTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-004-fim-de-acao-volta-a-livre.md`
- Unlocks: `production/epics/frame-data/story-009-ultimo-pedido-vence.md`, `production/epics/frame-data/story-010-idade-do-buffer-congela-no-hit-stop.md`, `production/epics/frame-data/story-011-ligacao-de-combo.md`, `production/epics/frame-data/story-020-would-accept-sem-efeito.md`
