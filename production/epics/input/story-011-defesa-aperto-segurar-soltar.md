# Story 011: Com t_segurar 0.25 s, Defesa solta após 0.12 s gera só parry no aperto, e segurada 0.3 s gera parry no aperto, bloqueio em 0.25 s e fim_bloqueio na soltura

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (QL-STORY-READY sprint 1)

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rules 6 e 7; F3; Acceptance Criterion 5)
**Requirement**: `TR-input-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5, soltura de guarda), com ADR-009 (`IActionRequestSink`)
**ADR Decision Summary**: Gestos em tempo real pelos carimbos; `parry` e `bloqueio` entram como pedidos voluntários no buffer; a soltura de guarda é uma borda própria, consumida na etapa 6 do passo fora do buffer da arbitragem (GDD 5, regra 15.6), por `IGuardReleaseSource`, declarada em Abstractions.
**ADR Version**: ADR-003 2026-12-25; ADR-009 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: C# puro. O `segurar` sai no instante `t_apertado + t_segurar` mesmo sem nova borda: o reconhecedor avalia, a cada etapa 1, se o fim real do passo passou desse instante.

**Control Manifest Rules (this layer)**:
- Required: gameplay consome entrada pelo buffer de bordas do Input (1)
- Forbidden: nunca pôr o buffer de pedidos no Input (1)
- Guardrail: zero alocação no passo

---

## Acceptance Criteria

*Do GDD 1, critério 5 (F3), escopo desta story:*

- [ ] **GIVEN** Defesa mapeada com `aperto → parry`, `segurar → bloqueio`, `soltar → fim_bloqueio` e `t_segurar` 0.25 s, **WHEN** apertada e solta após 0.12 s, **THEN** sai um pedido `parry` no passo do aperto e nada mais. **WHEN** segurada 0.3 s, **THEN** sai `parry` no passo do aperto, `bloqueio` no passo que contém t + 0.25 s e `fim_bloqueio` no passo da soltura

---

## Implementation Notes

*Do GDD 1 (regra 6, F3) e ADR-003 §5:*

- `Press` (aperto) sai sempre no aperto, mesmo com `Hold` mapeado no botão; por isso Defesa não usa `Tap`.
- `Hold` vira `Release` na soltura depois de `Hold`; solto antes de `t_segurar` não gera `Release`.
- **Destino do `fim_bloqueio`:** pelo GDD 5 (regra 15, subetapa 6) e o ADR-003 §5, a soltura de guarda é consumida na etapa 6 fora do buffer; o Input publica a borda pela `IGuardReleaseSource` (Abstractions, pasta `Simulation/`, ADR-007 §2), e não por `IActionRequestSink`. O teste confere a borda nessa fonte no passo da soltura. O GDD 1 trata `fim_bloqueio` como pedido da tabela; registrar a diferença (ver relatório).
- **Assinatura de `IGuardReleaseSource` (decidido pelo Igris 2026-12-25):** esta story define os membros da interface; a estrutura/story-002 cria a interface sem membros e esta story os acrescenta. A classe concreta `GuardReleaseSource` (Input) implementa `IGuardReleaseSource`.
- Troca de esquema no meio de um `segurar` (soltou Q, apertou RB): cada ação de input tem seu reconhecedor por binding/dispositivo; o `segurar` de Q termina com `Release` normal e RB começa gesto novo (borda do GDD 1) — coberto por um caso de teste.

---

## Out of Scope

- Story 004: Defesa apertada e mapa desligado antes de `t_segurar`
- Story 014: bloqueio segurado quando a pausa entra
- Regras de parry e bloqueio (GDD 13, épico de Defesa)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Gestures/GestureRecognizer.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Gestures/GuardReleaseSource.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/DefenseGestureTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: Defesa aperto/segurar/soltar
  - Given: Defesa com `aperto → parry`, `segurar → bloqueio`, `soltar → fim_bloqueio`, `t_segurar` 0.25 da definição; sink falso e `IGuardReleaseSource` falsa registrando o passo
  - When: aperto em t = 1.000 e soltura em t = 1.120
  - Then: `parry` no passo que contém 1.000 e nada mais (nem `bloqueio` nem soltura)
  - When: aperto em t = 1.000 e soltura em t = 1.300
  - Then: `parry` no passo de 1.000; `bloqueio` no passo que contém 1.250, emitido sem borda nova; a soltura de guarda é publicada pela `IGuardReleaseSource` (não no `IActionRequestSink`) no passo que contém 1.300
  - Edge cases: soltura exatamente em 1.250 conta como segurar (definir ≥ no teste); troca de esquema no meio (solta Q, aperta RB) encerra o de Q com soltura normal e RB começa gesto novo com `parry`; `t_segurar` alterado na definição (0.4) muda o passo do `bloqueio`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/DefenseGestureTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-010-toque-sem-segurar-no-quadro-do-aperto.md`; `IGuardReleaseSource` em `production/epics/estrutura/story-002-realm-foundation-abstractions.md`; consumo na etapa 6 pelo épico frame-data (`production/epics/frame-data/`)
- Unlocks: `production/epics/input/story-014-fim-bloqueio-ao-entrar-na-pausa.md`
