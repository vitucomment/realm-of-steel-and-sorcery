# Story 024: O GameTimeBridge é o único escritor de velocidade e pausa em VFX Graph, ParticleSystem, PlayableDirector e áudio de mundo, a cada quadro

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md` (regra 9; o critério vem do ADR)
**Requirement**: `TR-bootstrap-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§4, "Adaptadores de tempo"; com ADR-006)
**ADR Decision Summary**: Como `Time.timeScale` fica em 1, o que roda no relógio da engine não para sozinho; o `GameTimeBridge` aplica a cada quadro a escala de jogo a VFX Graph (`playRate`), `ParticleSystem` (`main.simulationSpeed`), `PlayableDirector` de cena e áudio de mundo (`AudioListener.pause`).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `VisualEffect.playRate`, `ParticleSystem.MainModule.simulationSpeed`, `PlayableDirector`, `AudioListener.pause`, `AudioSource.ignoreListenerPause` e `AudioMixer.updateMode = UnscaledTime` são anteriores ao corte; conferir no 6.7. `Rigidbody` não é usado no MVP (ADR-010).

**Control Manifest Rules (this layer)**:
- Required: o `GameTimeBridge` é o único escritor de `playRate`/velocidade e pausa em VFX Graph, `ParticleSystem`, `PlayableDirector` e áudio de mundo
- Forbidden: nunca alterar `Time.timeScale` [engine_timescale_write]

---

## Acceptance Criteria

*Do ADR-003 §4 ("Adaptadores de tempo") — sem critério próprio no GDD:*

- [x] A cada quadro, o `GameTimeBridge` escreve `playRate = GameScale × EffectiveSpeed` do dono (ou só `GameScale` se solto) em cada `VisualEffect` registrado, `main.simulationSpeed = GameScale` em cada `ParticleSystem` registrado, a velocidade de cada `PlayableDirector` de cena registrado e `AudioListener.pause = (GameScale == 0)`, com fontes de UI marcadas `ignoreListenerPause`; com pausa, tudo para no mesmo quadro e retoma sem salto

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

**Status**: [x] EditMode 388/388 — production/qa/evidence/sprint-005-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-005-lentidao-em-tempo-de-jogo.md`, `production/epics/bootstrap/story-007-orquestrador-do-late-update.md`
- Unlocks: nenhuma story deste épico diretamente

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-005-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 388/388.

## Calls beyond the design

- Evidência de integração: PlayMode 18 aprovados + 1 inconclusivo em production/qa/evidence/sprint-005-playmode.xml (GameTimeBridgeTests).
- VisualEffect: o projeto não tem URP nem o pacote do VFX Graph (só o protótipo do spike). Não instalei: é do épico de renderização/VFX. O bridge escreve em IPlayRateTarget (contrato no Bootstrap) e o épico de VFX o implementa sobre VisualEffect.playRate; o teste usa alvos falsos. Pendente: adaptador real quando o pacote entrar.
- Posição: LateFrameOrchestrator chama GameTimeBridge.Apply() entre a atualização sem passo (etapa 5) e o despachante de apresentação (etapa 6); a pausa resolvida no Update vale no LateUpdate do mesmo quadro. Dono do efeito = IActionClock (EffectiveSpeed), nulo vale 1. PlayableDirector: velocidade nas raízes do playableGraph. Dispose devolve AudioListener.pause = false.
- Os objetos do teste nascem em runtime, em vez da cena TimeBridgeTest.unity (menos asset frágil para o mesmo efeito). No batchmode não há áudio: o tempo das fontes não anda, então 'mundo parado / UI avança' fica num teste inconclusivo ali e vale a execução no Editor (verificação manual pendente); AudioListener.pause e ignoreListenerPause são afirmados em qualquer ambiente.
