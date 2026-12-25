# Story 011: Com as sobreposições ligadas, o ator selecionado é o alvo travado e, sem trava, o jogador

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 6)
**Requirement**: `TR-debug-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5, Leitura)
**ADR Decision Summary**: O debug lê os sistemas só por interfaces públicas; `ICameraState` (alvo travado) e `IActorRegistry` (slot 1 = jogador) moram em `Realm.Foundation.Abstractions`, então o núcleo não precisa referenciar Câmera nem o registro de atores.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; só contratos de Abstractions. Testes com falsos.

**Control Manifest Rules (this layer)**:
- Required: slot 1 é o jogador; nenhum sistema depende de outro número de slot
- Forbidden: guardar slot cru fora da iteração corrente [raw_slot_storage]; estado estático
- Guardrail: sem alocação por quadro

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 6), escopo desta story:*

- [ ] Com as sobreposições ligadas, o ator selecionado é o alvo travado de `ICameraState` quando há trava e o jogador (slot 1 do `IActorRegistry`) quando não há; quando a trava termina ou o alvo deixa de existir, a seleção volta ao jogador no quadro seguinte

---

## Implementation Notes

- A seleção é um `ActorId` completo (slot e geração), relido a cada quadro; um `ActorId` velho (geração diferente) conta como "sem alvo".
- O serviço de seleção é público no núcleo para as extensões (janelas sobre a cabeça do Frame data, ficha do Atributos etc.) lerem o mesmo ator.
- Com as sobreposições desligadas, a seleção não é calculada (custo zero).
- A troca do alvo de seguimento da câmera (câmera livre) é extensão do épico `camera`, não esta story.

---

## Out of Scope

- Story 020: desenho das sobreposições
- Épico `camera`: troca do alvo de seguimento

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Overlays/ActorSelection.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/ActorSelectionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: seleção = alvo travado ou jogador
  - Given: `ICameraState` e `IActorRegistry` falsos, jogador no slot 1, inimigo E vivo, sobreposições ligadas
  - When: a câmera trava em E e passa 1 quadro
  - Then: a seleção é o `ActorId` de E (slot e geração)
  - When: a trava termina
  - Then: no quadro seguinte a seleção é o jogador
  - When: a trava volta para E e E é removido (slot reutilizado com geração nova)
  - Then: no quadro seguinte a seleção é o jogador, não o ator novo do slot
  - Edge cases: sem trava desde o início = jogador; com as sobreposições desligadas, os falsos registram zero leituras (seleção não calculada)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/ActorSelectionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-004-estados-e-atalhos-do-debug.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`ICameraState`, `IActorRegistry`)
- Unlocks: `production/epics/debug/story-020-camada-de-sobreposicoes.md`
