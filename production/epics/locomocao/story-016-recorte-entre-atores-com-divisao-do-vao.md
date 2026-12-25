# Story 016: Dois atores correndo um contra o outro param encostados, com sobreposição ≤ 1 mm, em qualquer ordem de slot

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (§3)
**ADR Decision Summary**: `ActorBody × ActorBody` desligado; antes do `Move`, o deslocamento horizontal de cada ator é recortado contra os círculos dos outros nas posições do início do passo, com divisão do vão `parte_a = g × avanço_a / (avanço_a + avanço_b)` e manutenção da componente tangencial.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Matemática pura no plano XZ (`ActorSeparation`), testada em EditMode sem física.

**Control Manifest Rules (this layer)**:
- Required: bloqueio e separação entre atores matemáticos no plano XZ, em ordem de slot
- Forbidden: `CharacterController` colidindo com `CharacterController`; LINQ ou closures no passo

---

## Acceptance Criteria

*Do ADR-010, Validation Criteria (item 5), e GDD Core Rules 12:*

- [ ] Dois atores de raio 0,4 a 1,0 m de distância, correndo um contra o outro a 0,1 m por passo, param encostados com sobreposição ≤ 1 mm e o resultado é o mesmo com os slots trocados; quando só um avança ele recebe o vão inteiro; a componente tangencial do deslocamento pedido é mantida

---

## Implementation Notes

*Do ADR-010 §3:*

- Posições do início do passo para todos (fotografia antes do laço de slots): o resultado não depende da ordem.
- Atores mortos à espera de liberação não bloqueiam (lido do `IActionArbiter.GetState`); cenário extra do mesmo teste.
- O caso do GDD "root motion contra outro ator: bloqueado, golpeia no lugar" (Edge Cases) é este mesmo recorte aplicado ao delta de ação.
- O(n²) com buffers pré-alocados por slot; sem alocação.

---

## Out of Scope

- Story 017: separação depois dos `Move`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/ActorSeparation.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/ActorGapClipTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: recorte entre atores com divisão do vão, independente da ordem de slot
  - Given: dois atores de raio 0,4 com centros a 1,0 m, cada um pedindo 0,1 m por passo em direção ao outro
  - When: rodam 10 passos; depois o cenário se repete com os slots trocados
  - Then: param encostados com sobreposição ≤ 0,001 m (distância entre centros ≥ 0,799 m) e posições finais idênticas nas duas ordens
  - Given: só um avança e o outro parado
  - Then: o que avança recebe o vão inteiro (para encostado no parado, que não se move)
  - Given: um avança com deslocamento a 45° da linha entre centros
  - Then: a componente tangencial do pedido é mantida inteira; só a normal é recortada
  - Edge cases: ator morto à espera de liberação (`GetState` = morto) não bloqueia; root motion de ação contra outro ator é recortado do mesmo jeito (golpeia no lugar); zero alocação por passo após aquecer

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/ActorGapClipTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 003
- Unlocks: story 017, story 018
