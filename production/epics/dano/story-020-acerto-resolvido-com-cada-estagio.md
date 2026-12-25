# Story 020: Todo acerto resolvido publica um único HitResolved com o pacote, o resultado de cada estágio, o dano final e as flags Killed, Immune e Invulnerable

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 16; Core Rules, regra 8; UI Requirements)
**Requirement**: `TR-dano-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação ("Canais de passo do 15"), com ADR-008 §5 (canais, 6b, buffer duplo) e ADR-006 (consumidores de apresentação)
**ADR Decision Summary**: `HitResolved` é um canal sem fusão, um evento por acerto, com `Sequence` e capacidade igual à do lote, entregue na 6b a HUD (50), IA (20) e Debug (56). VFX e Áudio do impacto saem do 18 pela `IPresentationQueue` no estágio 6: quem assina `HitResolved` não pede efeito de impacto.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; `HitResolved` é `unmanaged` porque leva `HitPacket` e as saídas de estágio (story 001).

**Control Manifest Rules (this layer)**:
- Required: canais do 15 (`HitResolved`, `ActorDied`, `PhaseThresholdReached`) sem fusão, com `Sequence` e capacidade igual à do lote
- Required: inscrições em `IStepEventSink<T>` só na composição
- Forbidden: nunca inserir dano no lote corrente a partir de um assinante de apresentação
- Forbidden: nunca usar eventos C# síncronos a cada `Alter` nem `event Action` no passo

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 16:*

- [ ] **GIVEN** um lote com um acerto normal, um com bloqueio, um com parry, um `invencivel` e um letal, **WHEN** o canal faz flush, **THEN** o assinante falso recebe exatamente cinco `HitResolved`, na ordem de resolução, cada um com o `HitPacket`, o `DefenseOutcome`, o `PostureOutcome`, o `ImpactOutcome` e o dano final daquele acerto, `Invulnerable` só no invencível, `Killed` só no letal, e o flush não aloca

---

## Implementation Notes

*Do ADR-001 "Canais de passo do 15":*

- `HitResolved` (`unmanaged`, em `Realm.Core.Damage`): `HitPacket`, as saídas de estágio, dano final, flags `Killed`/`Immune`/`Invulnerable`, e os termos de F1 (para o log do Debug, story 025; confirmar no QL-STORY-READY se o tamanho do struct pede separar os termos num canal só de desenvolvimento).
- Publicação com `Publish(in T)` ao fim de cada acerto (não do lote), para preservar a ordem; entrega na 6b pelo `StepEventChannel` sem fusão do épico estrutura.
- Acertos descartados (duplicata, facção, alvo morto, exceção) não publicam.
- Um acerto que matou: `Killed` verdadeiro no `HitResolved` **e** um `ActorDied` (story 017).

---

## Out of Scope

- Story 021: transbordo do lote
- Os assinantes (HUD, IA, Debug): épicos próprios
- Pedidos de VFX e Áudio do impacto: Impacto (18), Feature

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageEvents.cs` (`HitResolved`)
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitResolvedEventTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `HitResolved` único com cada estágio
  - Given: um lote com cinco acertos em alvos distintos: normal, com bloqueio (`Block`), com parry, invencível e letal; assinante falso no canal `HitResolved`
  - When: `ResolveBatch` e flush
  - Then: o assinante recebe exatamente cinco eventos, na ordem de resolução; cada um traz o `HitPacket`, o `DefenseOutcome`, o `PostureOutcome`, o `ImpactOutcome` e o dano final daquele acerto; `Invulnerable` só no invencível; `Killed` só no letal; o flush aquecido passa `Is.Not.AllocatingGCMemory()`
  - Edge cases: o invencível tem `PostureOutcome`/`ImpactOutcome` padrão (estágios não chamados); acertos descartados (duplicata, alvo morto, exceção em build final) não publicam; o letal também gera um `ActorDied`; `Immune` sai no acerto com resistência 1,0
  - Nota: consumidores do `HitResolved` = HUD, IA e Debug (emenda do ADR-001); o tamanho do struct com os termos de F1 é medido na story 024 antes de separar canal

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitResolvedEventTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-005-parry-sem-dano-com-postura-no-atacante.md`, `production/epics/dano/story-017-morte-no-lote.md`, `production/epics/estrutura/story-005-canal-sem-fusao-capacidade-e-transbordo.md`
- Unlocks: `production/epics/dano/story-007-excecao-dentro-de-estagio.md`, `production/epics/dano/story-023-instalador-na-arena-e-etapa-5.md`, `production/epics/dano/story-025-log-de-acertos-devtools.md`
