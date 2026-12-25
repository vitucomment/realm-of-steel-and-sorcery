# Story 023: Em dois Play Mode seguidos sem domain reload, nenhuma ficha mantém modificadores do anterior

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regras 10 e 14; Edge Cases: arena recarrega; AC 14)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§7; Engine Compatibility, verificação 3)
**ADR Decision Summary**: O estado por ator vive num serviço do `SceneContext` da arena, nunca em campo estático; recarregar recria tudo. A verificação é automatizada com `[UnityTest]` e `EnterPlayMode`/`ExitPlayMode`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Desde o 6.6, projetos novos entram em Play Mode sem domain reload por padrão (`VERSION.md`); o teste precisa rodar com essa configuração. `EnterPlayMode`/`ExitPlayMode` são instruções de `[UnityTest]` em teste de Editor; confirmar a disponibilidade no Test Framework 1.9.0 antes de começar (ADR-008, Verification Required 3).

**Control Manifest Rules (this layer)**:
- Forbidden: nunca guardar estado de jogo em campo `static`; o inevitável é zerado em `SubsystemRegistration` [static_game_state]
- Required: estado por ator do 58 num serviço do `SceneContext` da arena

---

## Acceptance Criteria

*Do GDD, AC 14, escopo desta story:*

- [ ] Um `[UnityTest]` entra em Play Mode na arena, adiciona um modificador de teste à ficha do jogador e confirma o valor, sai, entra de novo sem domain reload e confirma que a ficha nova do jogador lê o valor base, sem o modificador, com recursos cheios

---

## Implementation Notes

*Do ADR-008 §7 e ADR-003 (via manifesto):*

- O teste fica no asmdef de testes de Editor que pode usar `EnterPlayMode`/`ExitPlayMode` (definido pela story 008 do `estrutura`); se precisar de um asmdef de teste novo, ele segue o template da story 009.
- Se o teste falhar, procurar estado estático no 58 ou nos canais; a correção nunca é ligar o domain reload.
- O modificador de teste entra por `IModifierWriter` obtido do contexto da arena, com uma fonte de teste.

---

## Out of Scope

- Story 024: desempenho em player

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Attributes/AttributesReloadTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: nenhum modificador atravessa Play Modes
  - Given: Enter Play Mode Options com domain reload desligado (confirmado no início do teste; se ligado, o teste falha em vez de passar por acaso)
  - When: `[UnityTest]` faz `yield return new EnterPlayMode()` na arena, obtém `IModifierWriter` do contexto, adiciona Flat +50 em `vida_max` do jogador com uma fonte de teste, confirma 250, causa dano de 30 com `Alter`, e faz `yield return new ExitPlayMode()`
  - When: `yield return new EnterPlayMode()` de novo
  - Then: o jogador novo lê `vida_max` 200, `GetBreakdown` sem parcela da fonte de teste, e vida, mana e postura cheias
  - Edge cases: o `ActorId` do jogador da primeira sessão é inválido na segunda; os canais da segunda sessão começam com lote vazio (nenhum evento da primeira é entregue); o teste roda em CLI pelo comando da story 008 do `estrutura`

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Attributes/AttributesReloadTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-022-ficha-no-ciclo-de-vida-da-arena.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`; cena da arena e `GameRoot` do épico `bootstrap` (`production/epics/bootstrap/`, stories a criar); spawn do jogador do épico `atores` (`production/epics/atores/`, stories a criar)
- Unlocks: None
