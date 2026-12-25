# Story 024: O GameTimeBridge é o único escritor de velocidade e pausa em VFX Graph, ParticleSystem, PlayableDirector e áudio de mundo, a cada quadro

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md` (regra 9; o critério vem do ADR)
**Requirement**: `TR-bootstrap-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§4, "Adaptadores de tempo"; com ADR-006)
**ADR Decision Summary**: Como `Time.timeScale` fica em 1, o que roda no relógio da engine não para sozinho; o `GameTimeBridge` aplica a cada quadro a escala de jogo a VFX Graph (`playRate`), `ParticleSystem` (`main.simulationSpeed`), `PlayableDirector` de cena e áudio de mundo (`AudioListener.pause`).
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `VisualEffect.playRate`, `ParticleSystem.MainModule.simulationSpeed`, `PlayableDirector`, `AudioListener.pause`, `AudioSource.ignoreListenerPause` e `AudioMixer.updateMode = UnscaledTime` são anteriores ao corte; conferir no 6.7. `Rigidbody` não é usado no MVP (ADR-010).

**Control Manifest Rules (this layer)**:
- Required: o `GameTimeBridge` é o único escritor de `playRate`/velocidade e pausa em VFX Graph, `ParticleSystem`, `PlayableDirector` e áudio de mundo
- Forbidden: nunca alterar `Time.timeScale` [engine_timescale_write]

---

## Acceptance Criteria

*Do ADR-003 §4 ("Adaptadores de tempo") — sem critério próprio no GDD:*

- [ ] A cada quadro, o `GameTimeBridge` escreve `playRate = GameScale × EffectiveSpeed` do dono (ou só `GameScale` se solto) em cada `VisualEffect` registrado, `main.simulationSpeed = GameScale` em cada `ParticleSystem` registrado, a velocidade de cada `PlayableDirector` de cena registrado e `AudioListener.pause = (GameScale == 0)`, com fontes de UI marcadas `ignoreListenerPause`; com pausa, tudo para no mesmo quadro e retoma sem salto

---

## Implementation Notes

*Do ADR-003 §4 e ADR-006:*

- Registro de instâncias: o VFX (ADR-006) registra e desregistra as instâncias no `GameTimeBridge`; aqui só o registro e a escrita. `EffectiveSpeed` do ator dono vem de um contrato de leitura (o dono é a Animação/Ação; no MVP, se ausente, vale 1).
- Roda no `LateUpdate` antes do despachante de apresentação (etapa 6), ou como participante próprio registrado na etapa 5/6 do orquestrador (story 007); definir na implementação e documentar a posição.
- Coleções pré-alocadas; sem alocação por quadro.
- Evidência: teste PlayMode com uma cena de teste com um `VisualEffect`, um `ParticleSystem` e um `AudioSource` de mundo e um de UI; verifica valores depois de pausar e despausar.

---

## Out of Scope

- Épico de VFX/Áudio (Presentation, a criar): quem registra as instâncias e o snapshot de mixagem
- Story 005: duração da lentidão

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameTimeBridge.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/GameTimeBridgeTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/Scenes/TimeBridgeTest.unity`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `GameTimeBridge` aplica a escala a VFX, partículas, timeline e áudio
  - Given (PlayMode, cena `TimeBridgeTest`): um `VisualEffect` com dono de `EffectiveSpeed` 0.5 e outro solto, um `ParticleSystem`, um `PlayableDirector`, uma fonte de jogo e uma de UI com `ignoreListenerPause`; `IGameClock` falso
  - When: escala 0.5 por um quadro
  - Then: `playRate` == 0.25 (com dono) e 0.5 (solto); `main.simulationSpeed` == 0.5; velocidade do director == 0.5; `AudioListener.pause` == false
  - When: pausa (escala 0)
  - Then: no mesmo quadro tudo vai a 0 e `AudioListener.pause` == true; a fonte de UI continua tocando (`time` avança)
  - When: despausa
  - Then: "sem salto" = no primeiro quadro depois da pausa, `ParticleSystem.time`, `PlayableDirector.time` e `AudioSource.time` da fonte de jogo avançam no máximo 1 quadro × escala em relação ao valor congelado
  - Edge cases: objeto destruído sem se descadastrar não lança; registro durante a pausa já nasce parado; `EffectiveSpeed` do dono mudando no meio é lido a cada quadro

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/GameTimeBridgeTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-005-lentidao-em-tempo-de-jogo.md`, `production/epics/bootstrap/story-007-orquestrador-do-late-update.md`
- Unlocks: nenhuma story deste épico diretamente
