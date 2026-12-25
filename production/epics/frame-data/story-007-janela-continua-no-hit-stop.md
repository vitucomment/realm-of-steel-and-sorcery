# Story 007: Com hit-stop de 0.1 s no quadro 10 de uma janela [8, 14], a janela fica ativa no hit-stop e termina no quadro 14 do tempo da ação

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 3; regra 4)
**Requirement**: `TR-framedata-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual (com ADR-009 §5)
**ADR Decision Summary**: As janelas são avaliadas pelo quadro de referência do relógio de ação do ator; o relógio para no hit-stop e na pausa, e as janelas param junto.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW (no módulo; o relógio real é HIGH no épico `animacao`)
**Engine Notes**: C# puro; relógio falso com `IsFrozen` e `ReferenceFrame` parado por 6 passos (0.1 s a 60 Hz).

**Control Manifest Rules (this layer)**:
- Required: tempo de combate só pelo `IActionClock`
- Forbidden: nunca usar `Time` ou o passo real

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 3:*

- [ ] **GIVEN** um hit-stop de 0.1 s no quadro 10 de uma janela [8, 14], **THEN** a janela continua ativa durante todo o hit-stop e termina no quadro 14 do tempo da ação

---

## Implementation Notes

*Do ADR-002 e ADR-009 §5:*

- Nada de contador próprio: congelado, `prevFrame = curFrame = 10`, e `IsWindowActive` por `curFrame` continua verdadeiro.
- Atenção ao intervalo: congelado, `(10, 10]` é vazio. Para as janelas avaliadas por intervalo (invencibilidade, super armor), **uma janela que já estava ativa precisa continuar ativa no passo congelado**. O ADR-009 §5 não trata esse caso explicitamente; o predicado da story 006 deve incluir `curFrame` quando `prevFrame == curFrame` (ver relatório do épico). O teste cobre a janela `golpe` (por `curFrame`) e uma invencibilidade [8, 14] (por intervalo).

---

## Out of Scope

- Story 010: idade do buffer no hit-stop
- O hit-stop em si: épicos `animacao` e Impacto (18)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/HitStopWindowTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: janela [8, 14] atravessa um hit-stop de 0.1 s iniciado no quadro 10
  - Given: uma ação de teste com janela `golpe` [8, 14] e janela `invencibilidade` [8, 14]; relógio falso que chega ao quadro 10 e fica `IsFrozen` com `ReferenceFrame` = 10 por 6 passos (0.1 s a 60 Hz), depois avança 1 por passo
  - When: o ator atravessa os 6 passos congelados e segue até o quadro 15
  - Then: em cada passo congelado, `IsWindowActive(golpe)` e `IsInvulnerable` são verdadeiros (`prevFrame` = `curFrame` = 10)
  - Then: depois de descongelar, ambos continuam verdadeiros de 11 a 14 e ficam falsos no 15 (o fim é no quadro 14 do tempo da ação, não 6 passos antes)
  - Edge cases: (a) janela que termina no próprio quadro congelado, invencibilidade [8, 10] com hit-stop no 10: deve continuar ativa em todos os passos congelados (com o predicado da story 006, `10 > 10` é falso e ela desligaria; este é o caso que exige a inclusão de `curFrame` quando `prevFrame == curFrame`, nota de implementação); (b) janela que começa no quadro congelado, [10, 14] com hit-stop no 10 → ativa; (c) janela que já terminou, [5, 9] com hit-stop no 10 → inativa durante todo o congelamento; (d) a regra de "congelado inclui `curFrame`" não se aplica à varredura de início de sinal (story 019): um sinal que começa no 10 não é republicado nos passos congelados
  - Julgamento do critério: testável como escrito; o caso [8, 14] passa já com o predicado da story 006, então a story só prova a regra do congelamento com o caso de borda (a), que o ADR-009 §5 não cobre. O predicado ajustado é decisão de implementação registrada na nota da story; confirmar com o technical-director no lote, sem bloquear

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/HitStopWindowTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-005-invencibilidade-quadro-a-quadro.md`, `production/epics/frame-data/story-006-avaliacao-por-intervalo-na-queda-de-quadros.md`
- Unlocks: None
