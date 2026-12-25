# Story 019: Numa ação imbloqueável com sinal [0, 20], o pedido de sinal sai no quadro 0 com fim no 20, no mesmo passo para VFX e Áudio

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 14; regra 13)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§6; com ADR-006 para `IPresentationQueue`)
**ADR Decision Summary**: Ao processar o lote da etapa 3, o 5 percorre as janelas `sinal` com início em `(prevFrame, curFrame]` e chama `IPresentationQueue.RequestSignal(tipo, ator, fim)`; o evento de sinal para o Áudio segue pela mesma fila.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; dublê de `IPresentationQueue` (Abstractions).

**Control Manifest Rules (this layer)**:
- Required: sinal avaliado pelo intervalo `(prevFrame, curFrame]` (base −1 na troca de ação)
- Forbidden: nunca usar LINQ ou closures no passo

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 14:*

- [ ] **GIVEN** uma ação imbloqueável com sinal [0, 20], **THEN** o VFX recebe o pedido de sinal no quadro 0 com fim no 20 e o Áudio recebe o evento no mesmo passo (uma única chamada `RequestSignal(Imbloqueavel, ator, 20)` no passo em que a ação começa, e nenhuma nos passos seguintes)

---

## Implementation Notes

*Do ADR-009 §6 e ADR-006:*

- A detecção do quadro 0 depende de `prevFrame = −1` na troca (story 003).
- **Ambiguidade:** o ADR-009 diz que o evento para o Áudio "segue pela mesma fila", mas `IPresentationQueue` só tem `RequestSignal` e `RequestSound(DefHandle, Anchor)`. A story assume que o despachante do ADR-006 entrega o mesmo `RequestSignal` ao VFX e ao Áudio; se o technical-director decidir por um `RequestSound` separado, o critério muda (ver relatório do épico).
- Sinal de parry termina no início da fase ativa do atacante (regra 13): dado da ficha, conferido pela validação (story 026).

---

## Out of Scope

- Desenho e som do sinal: VFX (10) e Áudio (52), épicos de Presentation

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/SignalScanner.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/SignalScannerTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: sinal imbloqueável publicado uma vez, no quadro 0
  - Given: ação `imbloqueavel` com janela `sinal` Imbloqueavel [0, 20] e uma `IPresentationQueue` falsa que grava as chamadas
  - When: a etapa 2 toca a ação (`prevFrame` = −1) e o lote da etapa 3 é processado no mesmo passo, com o relógio no quadro 0; depois o ator avança até o quadro 25
  - Then: exatamente uma chamada `RequestSignal(Imbloqueavel, ator, 20)`, no passo em que a ação começa; zero chamadas nos passos seguintes
  - Edge cases: hit-stop congelando o ator no quadro 0 por vários passos → nenhuma republicação; sinal [3, 20] com salto de quadros 1 → 5 → publicado uma vez no passo do salto; duas ações seguidas com sinal → um pedido por ação; ator sem janela de sinal → nenhuma chamada
  - Ponto aberto (technical-director, rota do Áudio): o critério testa a única chamada `RequestSignal`; a entrega ao VFX e ao Áudio no mesmo passo é do despachante do ADR-006 e é verificada no épico de apresentação. Se a decisão for um `RequestSound` separado, este caso ganha uma segunda asserção (uma chamada `RequestSound` no mesmo passo)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/SignalScannerTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-003-quadros-do-relogio-apos-o-tick.md`, `production/epics/frame-data/story-006-avaliacao-por-intervalo-na-queda-de-quadros.md`
- Unlocks: None
