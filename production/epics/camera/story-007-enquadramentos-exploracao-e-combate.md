# Story 007: A câmera passa de Exploração a Combate livre quando um inimigo se engaja e volta após t_sair_combate sem engajados, misturando distância, altura, ombro, campo de visão e tau em t_mistura_enquadramento

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 5; States and Transitions; sem critério próprio na lista: é a base dos critérios 13 e 19)
**Requirement**: `TR-camera-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (módulo Framing do diagrama; item 2)
**ADR Decision Summary**: Enquadramentos explícitos com mistura no `gameDelta`; o estado de combate vem do aviso "engajado com o jogador" da IA (20), nunca de distância.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Lógica pura em EditMode; o aviso de engajamento vem de uma fonte falsa.

**Control Manifest Rules (this layer)**:
- Required: seguimento, mistura e retorno em tempo de jogo
- Forbidden: valores de jogo fixos no código

---

## Acceptance Criteria

*Do GDD 2, regra 5 e tabela States and Transitions:*

- [ ] **GIVEN** a câmera em Exploração, **WHEN** a fonte de engajamento passa a informar um inimigo engajado, **THEN** o enquadramento vai para Combate livre com mistura linear de distância, altura, ombro, campo de visão e tau em `t_mistura_enquadramento` (0,35 s de tempo de jogo); **WHEN** passa `t_sair_combate` (3 s) seguidos sem engajados, **THEN** volta a Exploração com a mesma mistura; um engajamento antes dos 3 s zera a contagem

---

## Implementation Notes

*Do GDD 2, States and Transitions, Tuning Knobs e Edge Cases:*

- `CameraFraming` guarda o enquadramento atual, o anterior e o progresso da mistura; os parâmetros de cada enquadramento (Exploração: `dist_exploracao` 6,5 m, tau 0,15; Combate livre: `dist_base` 4,5 m, tau 0,08; altura, ombro e campo de visão) vêm de `CameraTuning`.
- O aviso "engajado" é da IA (20), que ainda não tem épico. O contrato é `IEngagementSource { int EngagedWithPlayerCount { get; } }` em `Realm.Foundation.Abstractions` (emenda 2026-12-25 do ADR-005, decisão 26), implementado pela IA (20) e lido pelo rig no `LateUpdate`; a Câmera (Core) não referencia a IA. Sem implementador registrado, a câmera fica em Exploração.
- A mistura e a contagem de `t_sair_combate` usam `gameDelta`: pausa congela as duas (completa o caso "mistura congelada" da story 004).
- Travado e Travado (chefe) entram nas stories de lock-on (011 e 017); o modificador Congelado não é estado aqui, é `gameDelta = 0`.

---

## Out of Scope

- Story 017: enquadramento travado (F3) e travado de chefe
- Story 024: capturas da F5

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraFraming.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraFramingTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: Exploração ↔ Combate livre com mistura
  - Given: rig em Exploração e `IEngagementSource` falso com `EngagedWithPlayerCount` 0
  - When: `EngagedWithPlayerCount` vira 1 e o rig roda com `gameDelta` 1/60 s
  - Then: o enquadramento-alvo é Combate livre; aos 0,175 s distância, altura, ombro, FOV e tau estão no meio (± 1%) entre os valores dos dois enquadramentos (mistura linear); aos 0,35 s, iguais aos de Combate livre
  - Given: Combate livre e `EngagedWithPlayerCount` volta a 0 → Then: aos 2,9 s continua em Combate livre; ao passar 3,0 s inicia a mistura para Exploração, que termina 0,35 s depois
  - Given: engajamento volta aos 2,0 s e some de novo → Then: a contagem zera e a volta só acontece 3 s depois do novo zero
  - Edge cases: `gameDelta` 0 congela mistura e contagem (fecha o caso da story 004); sem implementador de `IEngagementSource` a câmera fica em Exploração; engajamento que some no meio da mistura de ida não inverte a mistura antes de cumprir os 3 s
  - Contrato: `IEngagementSource` em Abstractions (emenda 2026-12-25 do ADR-005); o teste usa o falso

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraFramingTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-003-seguimento-f4-independente-de-fps.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`IEngagementSource`)
- Unlocks: `production/epics/camera/story-017-distancia-travada-f3.md`, `production/epics/camera/story-024-capturas-de-enquadramento-f5.md`
