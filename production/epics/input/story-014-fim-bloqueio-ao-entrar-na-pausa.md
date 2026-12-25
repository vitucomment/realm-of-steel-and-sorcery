# Story 014: Defesa segurada na entrada da pausa e solta durante ela emite a soltura na retomada, na etapa 6

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (desbloqueada: decisão do Igris de seguir o ADR-003 e a regra 15.6 do GDD 5; o critério 8 do GDD 1 fica desatualizado e deve ser alinhado)

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Edge Case "o bloqueio está segurado quando a pausa entra"; Acceptance Criterion 8)
**Requirement**: `TR-input-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5, "Soltura de guarda na pausa")
**ADR Decision Summary**: Ao entrar em pausa, o Input guarda se Defesa estava segurada. Ao sair, se não estiver mais, emite uma borda de soltura com o tempo da retomada, consumida na etapa 6 do primeiro `Tick`, fora do buffer da arbitragem. O relógio não avança na pausa.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: C# puro sobre o estado do reconhecedor da Defesa e o aviso de pausa do `IGameClock`.

**Control Manifest Rules (this layer)**:
- Required: gameplay consome entrada pelo buffer de bordas do Input (1)
- Forbidden: lógica de jogo avançando na pausa (ADR-003, relógios)
- Guardrail: zero alocação no passo

---

## Acceptance Criteria

*Do ADR-003 ("Soltura de guarda na pausa") e GDD 5 regra 15.6, que substituem o critério 8 do GDD 1 (decisão do Igris, 2026-12-25):*

- [ ] **GIVEN** Defesa segurada quando a pausa entra, **WHEN** Defesa é solta durante a pausa e o jogo retoma, **THEN** nada de soltura é emitido durante a pausa e uma borda de soltura com o tempo da retomada é consumida na etapa 6 do primeiro `Tick`, fora do buffer da arbitragem; **GIVEN** Defesa ainda segurada na retomada, **THEN** nenhuma soltura é emitida (ADR-003, "Soltura de guarda na pausa")

---

## Implementation Notes

**Conflito resolvido (decisão do Igris, 2026-12-25): vale o ADR-003 e a regra 15.6 do GDD 5.**

- **GDD 1** (critério 8 e borda): ao desligar o mapa na pausa, o Input entrega `fim_bloqueio` **antes** da pausa congelar o mundo, no mesmo passo; ao despausar, é preciso apertar de novo.
- **ADR-003 §5** e **GDD 5 regra 15.6**: ao entrar na pausa, o Input só **guarda** que Defesa estava segurada; ao **sair**, se ela já não estiver segurada, emite a soltura com o tempo da retomada, consumida na etapa 6 do primeiro `Tick`. Se continuar segurada, o bloqueio continua (e a regra 10 do GDD 1 diz que o botão fica bloqueado até soltar, o que deixa o bloqueio preso até a soltura física).
- As duas versões davam resultados observáveis diferentes; o critério e o título já seguem o ADR. O GDD 1 (critério 8) deve ser alinhado na próxima revisão de design.
- Seja qual for a decisão, a soltura vai pela fonte de soltura de guarda (story 011), não pelo `IActionRequestSink`.

---

## Out of Scope

- Story 004: Defesa apertada antes de `t_segurar` quando a pausa entra
- Story 013: aperto fresco ao despausar

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Gestures/GuardReleaseSource.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/GuardReleaseOnPauseTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: soltura de guarda na retomada, etapa 6 (ADR-003)
  - Given: Defesa em Segurando (`bloqueio` já emitido) e `IGameClock` falso entrando em pausa
  - When: Defesa é solta durante a pausa e depois a pausa termina
  - Then: nada é publicado na fonte de soltura de guarda durante a pausa; no primeiro `Tick` após a retomada a soltura aparece com carimbo = tempo da retomada e é consumida na etapa 6; nada vai ao `IActionRequestSink`
  - Given: Defesa ainda segurada na retomada
  - Then: nenhuma soltura é emitida; a soltura física posterior segue a story 011
  - Edge cases: Defesa apertada antes de `t_segurar` na entrada da pausa segue a story 004 (sem soltura); soltar e re-apertar durante a pausa e retomar com ela segurada não emite soltura; o relógio de jogo não avança na pausa

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/GuardReleaseOnPauseTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-011-defesa-aperto-segurar-soltar.md`; `IGameClock` (pausa) do épico bootstrap (`production/epics/bootstrap/`)
- Unlocks: None
