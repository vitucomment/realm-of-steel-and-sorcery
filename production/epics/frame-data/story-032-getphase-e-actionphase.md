# Story 032: GetPhase devolve a ActionPhase do ator, calculada pelo 5 a partir da ficha e de curFrame, sem mudar estado

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (regra das fases) e `design/gdd/dano-e-pipeline-de-acerto.md` (F3, contra)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§7, emenda 2026-12-25, decisão 23 do lote do TD)
**ADR Decision Summary**: `IActionArbiter` ganha `ActionPhase GetPhase(ActorId actor)`, com `ActionPhase { None, Preparacao, Ativa, Recuperacao }` em Abstractions, calculada pelo 5 a partir da ficha e de `curFrame`; o 15 não lê a ficha do Frame data.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; a consulta não aloca e não muda estado.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca deixar as consultas de `IActionArbiter` mudarem estado
- Required: `Realm.Core.FrameData` com `noEngineReferences: true`

---

## Acceptance Criteria

*Da decisão 23 do lote do TD (2026-12-25) e da F3 do GDD de Dano:*

- [ ] **GIVEN** uma ação de ficha com `inicio_ativa` 10 e `fim_ativa` 14, **THEN** `GetPhase` devolve `Preparacao` nos quadros 0 a 9, `Ativa` nos quadros 10 a 14 e `Recuperacao` do quadro 15 até o fim da ação; para ator em Livre, sem ação, morto ou de geração antiga devolve `None`; e chamá-la não altera estado, `currentAction`, buffer nem forçados

---

## Implementation Notes

*Do ADR-009 §7 e da decisão 23:*

- `ActionPhase` (Abstractions, pasta `Combat/`) e o método novo em `IActionArbiter`; o 5 calcula a fase pela `ActionFrameSheet` da ação corrente (story 001) e por `curFrame` (story 003).
- A consulta lê o estado da última etapa 2 ou 3 concluída, como as demais consultas do §7.
- Todo acesso por `ActorId` confere a geração com `IActorRegistry.IsAlive`.

---

## Out of Scope

- O uso da fase no cálculo de `contra`: épico `dano`, story 013

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/Combat/ActionPhase.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/Combat/IActionArbiter.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/ActionPhaseQuery.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ActionPhaseTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `GetPhase` = fase da ficha em `curFrame`, `None` fora de ação, sem efeito
  - Given: um ator vivo tocando uma ação de ficha com `inicio_ativa` 10, `fim_ativa` 14 e `fim_acao` 24 (fábrica de fichas de teste), com `curFrame` posto pelo relógio da story 003 após a etapa 3
  - When: `GetPhase(ator)` é chamado em cada quadro de 0 a 24 (`[TestCase]` por quadro, ou laço com assert por quadro)
  - Then: quadros 0 a 9 → `Preparacao`; 10 a 14 → `Ativa`; 15 a 24 → `Recuperacao`; as bordas 9/10, 14/15 e o quadro 24 têm caso próprio
  - Given: o ator em cada caso: Livre; vivo sem ação corrente; Morto; `ActorId` com geração antiga (slot reusado, `IActorRegistry.IsAlive` falso); `ActorId.None` (`[TestCase]`)
  - When: `GetPhase(ator)` é chamado
  - Then: devolve `ActionPhase.None`; com a geração antiga, não devolve a fase do ator novo que ocupa o slot
  - Given: o ator no quadro 12 (`Ativa`), com um pedido no buffer e um forçado em `forcedNext`
  - When: `GetPhase` é chamado 10 vezes
  - Then: o instantâneo do slot (estado, `currentAction`, buffer, `forcedNext`, `forcedNow`, `curFrame`, `prevFrame`) é igual antes e depois, e a etapa 2 seguinte decide o mesmo que num arbiter clonado sem as chamadas
  - Edge cases: ação que termina e volta a Livre no mesmo passo → `None` no passo seguinte, nunca `Recuperacao` presa; queda de quadros que pula de 8 para 16 → `Recuperacao` (a fase é a de `curFrame`, não do intervalo); hit-stop com `curFrame` congelado em 12 → `Ativa` em todos os passos do congelamento; consulta durante a etapa 1 devolve a fase da última etapa 2 ou 3 concluída; ficha com `inicio_ativa` 0 → `Ativa` já no quadro 0, sem `Preparacao`; chamada sem alocação (`GC.GetAllocatedBytesForCurrentThread` antes e depois)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ActionPhaseTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/estrutura/story-002-realm-foundation-abstractions.md`, `production/epics/frame-data/story-001-ficha-de-runtime-imutavel.md`, `production/epics/frame-data/story-003-quadros-do-relogio-apos-o-tick.md`
- Unlocks: `production/epics/dano/story-013-contra-na-preparacao.md`

## Notas do lead (decidido pelo Igris 2026-12-25)
- Em `Reagindo` e `PosturaQuebrada`, `GetPhase` segue a ficha da ação de reação corrente (reações são ações com ficha), sem regra especial.
- Ação sem fase ativa (ex.: esquiva): a ficha tem janela ativa vazia; `GetPhase` passa de `Antecipacao` direto para `Recuperacao` e nunca devolve `Ativa`. Caso coberto como borda na implementação.
