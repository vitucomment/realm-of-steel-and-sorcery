# Story 015: O mesmo golpe_id acertando o mesmo alvo em dois passos resolve só o primeiro acerto

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 7; Core Rules, regra 3; Edge Cases, "duas hitboxes no mesmo passo")
**Requirement**: `TR-dano-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (item 2; GDD Requirements Addressed, regra 3; Nota de leitura), com ADR-010 §5 (o conjunto consumido principal é do Ataque)
**ADR Decision Summary**: O Ataque (12) mantém o conjunto de alvos consumidos até fechar a janela, inclusive para invencíveis; o 15 mantém o segundo descarte por (`golpe_id`, alvo), com memória limitada, como defesa em profundidade.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. Memória limitada e pré-alocada (sem `HashSet<T>` crescendo no passo).

**Control Manifest Rules (this layer)**:
- Required: o conjunto de alvos consumidos dura até a janela fechar, inclusive para invencíveis (no emissor; o 15 faz o segundo descarte)
- Required: lote e resultados em arrays pré-alocados na composição
- Forbidden: nunca usar LINQ ou closures no passo

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 7:*

- [ ] **GIVEN** um pacote com `golpe_id` 7 no alvo B resolvido no passo N, **WHEN** outro pacote com `golpe_id` 7 no alvo B chega no passo N+1 (e, em caso separado, uma duplicata no próprio passo N), **THEN** só o primeiro resolve: nenhum estágio é chamado para a duplicata e nenhum `HitResolved` sai para ela; o `golpe_id` 7 no alvo C ainda resolve

---

## Implementation Notes

*Do ADR-001 item 2 e GDD Requirements Addressed:*

- `ConsumedHitSet`: anel pré-alocado de pares (`golpe_id`, alvo) de capacidade `C = capacidade_do_lote × duracao_max_janela_golpe_em_passos`, calculada na composição (a duração máxima vem do validador do catálogo, a 1,25×; ADR-001, emenda 2026-12-25). `golpe_id` é crescente; ao encher, sai o par mais antigo, com diagnóstico em desenvolvimento.
- O 15 não sabe quando uma janela fecha. Como o `golpe_id` é único por ativação da janela e cresce em ordem de ativação, é seguro expirar pares mais velhos que a janela mais longa possível.
- Duplicata no mesmo passo: depois da ordenação (story 002) as duplicatas ficam adjacentes; a primeira resolve, as demais são descartadas.
- Incluir o caso invencível: o primeiro acerto encerrado em `invencivel` consome o par; o segundo, já sem invencibilidade, é descartado (caso "Esquiva na primeira amostra, contato mantido → sem dano tardio" do ADR-001).

---

## Out of Scope

- O conjunto consumido do Ataque (12) e a escolha da hitbox `ponto_fraco`: épico Ataque, Feature

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/ConsumedHitSet.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/ConsumedHitSetTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `golpe_id` repetido descartado
  - Given: pacote `golpe_id` 7 no alvo B resolvido no passo N
  - When: no passo N+1 chega outro pacote `golpe_id` 7 no alvo B e um `golpe_id` 7 no alvo C
  - Then: a duplicata em B não chama estágio nenhum nem publica `HitResolved`; o de C resolve e publica
  - Given: duas cópias de `golpe_id` 7 no alvo B no mesmo passo
  - Then: só uma resolve (um `HitResolved`, um conjunto de chamadas de estágio)
  - Edge cases: primeiro acerto encerrado em `invencivel` consome o par; o segundo, já sem invencibilidade, é descartado; o conjunto consumido não aloca e não cresce além da capacidade
  - Capacidade `C` do anel (ADR-001, emenda): com o anel cheio, um par novo remove o mais antigo, com diagnóstico em desenvolvimento, sem afetar os pares recentes; as asserções acima independem do tamanho

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/ConsumedHitSetTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-002-ordem-deterministica-do-lote.md`
- Unlocks: —
