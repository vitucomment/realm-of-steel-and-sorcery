# Story 002: Três acertos no mesmo passo, em ordem aleatória de chegada, resolvem sempre na mesma ordem (quadro, atacante, alvo, golpe_id) em 100 execuções, com empate e pacote ambiental

> **Epic**: Dano e pipeline de acerto
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 9; Core Rules, regra 9)
**Requirement**: `TR-dano-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (Decisão, itens 1 e 3; Validation Criteria)
**ADR Decision Summary**: O Dano resolve um lote síncrono por passo; os pacotes recebidos por `IHitPacketSink.Submit` são ordenados pela chave da regra 9 do GDD 15 antes de qualquer estágio, em arrays pré-alocados e reutilizados, com ambiente no atacante 0.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. Ordenação por `Array.Sort(arr, 0, n, comparer)` com comparador em cache (sem `MemoryExtensions.Sort` sobre `Span`, que não existe no .NET Standard 2.1).

**Control Manifest Rules (this layer)**:
- Required: o Dano (15) resolve um lote síncrono por passo, na etapa 5; só o resolvedor aplica o pipeline
- Required: pacotes ordenados pela chave da regra 9 do GDD 15; lote em arrays pré-alocados na composição, sem `List<T>`
- Required: para ordenar, `Array.Sort(arr, 0, n, comparer)` com comparador em cache
- Forbidden: nunca resolver cada pacote na chegada, sem ordenar; nunca aplicar dano na ordem dos contatos; nunca usar LINQ ou closures no passo

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 9:*

- [x] **GIVEN** três acertos no mesmo passo submetidos em ordem aleatória de chegada, **THEN** a ordem de resolução é sempre a mesma (quadro, ID do atacante, ID do alvo, `golpe_id`) em 100 execuções, incluindo um empate nos três primeiros campos (desempate por `golpe_id`) e um pacote ambiental (atacante slot 0)

---

## Implementation Notes

*Do ADR-001 itens 1 e 3 e Validation Criteria:*

- `HitBatchResolver` implementa `IHitPacketSink.Submit(in HitPacket)`: copia para `packets[count++]` (array pré-alocado na construção). `ResolveBatch()` ordena e percorre; ao fim, `count = 0`. Nada de `List<T>`.
- `HitOrderComparer : IComparer<HitPacket>`, instância única em cache. A chave compara `ActorId` pelo slot (IDs estáveis do registro de atores; slot 0 é o ambiente, então pacotes ambientais vêm antes no empate de quadro). Para fontes de ambiente simultâneas, o desempate final é o `golpe_id` atribuído na ordem da lista de fontes da arena (Nota de leitura do ADR-001).
- `Array.Sort` não é estável: a chave precisa ser total. Dois pacotes com a chave inteira igual são duplicata (mesmo golpe, mesmo alvo) e caem na story 015.
- O teste usa estágios falsos que gravam a ordem de chamada. Permutação: com 3 pacotes, enumerar as 6 ordens; Fisher-Yates com `System.Random` de semente fixa para completar 100 repetições, **reutilizando a mesma instância do resolvedor** para pegar estado velho no armazenamento reutilizado (Validation Criteria do ADR-001).

---

## Out of Scope

- Story 003 em diante: o que cada estágio faz
- Story 015: descarte de `golpe_id` repetido
- Story 021: transbordo da capacidade
- A atribuição de `golpe_id` antes das consultas é do Ataque (12), não deste épico

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitOrderComparer.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitOrderTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/Fakes/FakeStages.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ordem determinística do lote
  - Given: um `HitBatchResolver` (reutilizado nas 100 execuções) com estágios falsos que gravam a ordem de chamada, e três pacotes do mesmo quadro: P1 (atacante slot 1, alvo slot 2, `golpe_id` 5), P2 (atacante slot 1, alvo slot 2, `golpe_id` 3: empate nos três primeiros campos com P1) e P3 (ambiental, atacante slot 0, alvo slot 2, `golpe_id` 9)
  - When: os pacotes são submetidos nas 6 permutações e depois em ordens Fisher-Yates com `System.Random(semente fixa)` até completar 100 execuções, cada uma seguida de `ResolveBatch()`
  - Then: a ordem gravada é sempre P3, P2, P1 (quadro, slot do atacante, slot do alvo, `golpe_id`) em todas as 100
  - Edge cases: pacote de quadro menor vem antes mesmo com atacante de slot maior; desempate por alvo quando quadro e atacante empatam; depois de cada `ResolveBatch` o contador volta a 0 (um `ResolveBatch` vazio em seguida não chama estágio nenhum); o comparador é uma instância única em cache (sem alocação por chamada)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitOrderTests.cs`: must exist and pass

**Status**: [x] EditMode 484/484 — production/qa/evidence/sprint-007-editmode.xml

---

## Dependencies

- Depends on: `production/epics/dano/story-001-tipos-do-lote-e-assembly.md`, `production/epics/atores/story-001-slots-reservados-ambiente-e-jogador.md`
- Unlocks: `production/epics/dano/story-003-invencivel-encerra-o-acerto.md`, `production/epics/dano/story-015-golpe-id-repetido-descartado.md`, `production/epics/dano/story-016-mesma-faccao-descartada.md`, `production/epics/dano/story-021-lote-cheio-gera-diagnostico.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-007-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 484/484.

## Calls beyond the design

- HitBatchResolver recebe capacidade e os estágios pelo construtor (efeitos opcional); nesta story só percorre defesa, postura, efeitos e impacto respeitando Stop; invencibilidade, dano e tabela de pulos ficam para as stories seguintes
- Submit acima da capacidade é recusado e contado em Overflowed; o tratamento é da story 021
- Resultados do lote em array pré-alocado, expostos por LastResults (ReadOnlySpan)
