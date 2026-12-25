# Story 010: Clipe STEP tocado inteiro com escala 1 avança 0,600 m e os pés plantados derivam menos de 1 cm

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: L
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regra 9; F5; critério 10)
**Requirement**: `TR-animacao-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: Uma ferramenta de Editor amostra cada clipe com root motion na importação e grava (pelo módulo dono do asset, ver Implementation Notes) na definição `acao` a trilha de raiz (XZ e giro Y acumulados a 60 Hz) e a trilha de combate (ossos locais à raiz), com o hash do clipe. Em execução, `delta = trilha(t1) − trilha(t0)` com interpolação linear, × `escala_root`, entregue **local à raiz** (emenda C5); o root motion nunca vem do `Animator`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Importação Humanoid pós-corte. Regra de importação: Root Transform Rotation e Position XZ **sem** Bake Into Pose, Position Y **com** Bake Into Pose (senão o deslocamento sai dobrado). O `StepCheck.cs` do pipeline usou outra combinação (rotação assada) para o ensaio; a ferramenta desta story segue o ADR. A amostragem no Editor usa `AnimationClip.SampleAnimation` ou grafo manual; confirmar no 6000.7.1f1.

**Control Manifest Rules (this layer)**:
- Required: importação de clipes com root motion conforme a regra acima; a ferramenta de trilha rejeita clipe fora disso
- Required: a trilha de raiz é regenerada a cada mudança de clipe; o validador rejeita ação com `root_motion` e trilha ausente ou hash divergente
- Required: o `Tick` entrega o `RootMotionDelta` em espaço local à raiz
- Forbidden: `ActionPlayer.Tick` escrever rotação ou posição da raiz; `OnAnimatorMove` para gameplay

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 10:*

- [ ] **GIVEN** o clipe do teste STEP importado no projeto do jogo, **WHEN** tocado inteiro com escala_root 1 e sem obstáculo, **THEN** o ator avança 0.600 m (± 3 cm) e os pés plantados derivam < 1 cm dentro das janelas de contato (critério do pipeline).

---

## Implementation Notes

*Do ADR-002 (Root motion pré-assado; Ossos de combate pré-assados), ADR-004 §2 e `design/animation/pipeline.md`:*

- Importar o FBX do ensaio STEP (`tools/animation/step.py` → `Step.fbx`) como Humanoid no projeto do jogo, com a regra de importação do ADR, em `Assets/Content/Animation/` (asset Addressable; a definição não).
- `ActionTrackBaker` (Editor, `Realm.Foundation.Animation.Editor`): **função pura** clipe → trilhas; amostra a 60 Hz a raiz (XZ, `YawDeg`) e os ossos de combate (incluindo os pés, para este teste) locais à raiz e devolve `trilha_raiz`, `trilha_combate` e `hash_clipe` para o `ActionAnimationData`. Rejeita clipe com a configuração de importação errada. Quem grava o resultado no asset `acao` é `Realm.Core.FrameData.Editor` (épico frame-data), que referencia o Editor do 4 (Editor → Editor, para baixo); o Editor do 4 não vê tipo de Core (lote do TD, decisão 4).
- `ActionAnimationDataValidator` (story 007) ganha a regra: `root_motion` com trilha ausente ou hash divergente → erro.
- `RootTrack.Delta(t0, t1, escala)` no núcleo; o `Tick` preenche `RootMotionDelta` (`PlanarXZ` em `Float2` de `Realm.Shared`, lote do TD, decisão 11; o struct continua em `Realm.Foundation.Animation`; `YawDeg`).
- `ICombatSkeleton` (`GetBone`, `GetBonePrevious`) lê a trilha de combate no `t_acao`, local à raiz, em `PoseF`. A pose de emissão dos `FrameEvent` (story 002) passa a vir daqui.
- Teste: soma os deltas por passos de 1/60 s até o fim e compara com 0,600 m; deriva dos pés = movimento da pose do pé composta com a raiz acumulada dentro das janelas de contato (as mesmas que o `step_review.py` usa).

---

## Out of Scope

- Story 011: invariância a queda de quadros
- Story 012: parede e colisão (Locomoção)
- Rotação do delta pela frente do ator e `Move`: épico locomocao

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/RootTrack.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/CombatTrack.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/CombatSkeleton.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Editor/ActionTrackBaker.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Editor/ClipImportRules.cs`
- `realm-of-steel-and-sorcery/Assets/Content/Animation/Step.fbx`
- `realm-of-steel-and-sorcery/Assets/Content/Definitions/acao/acao.teste.step.asset`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/StepRootMotionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: root motion do clipe STEP
  - Given: `Step.fbx` importado como Humanoid com a regra do ADR-002, trilhas assadas pelo `ActionTrackBaker`, escala_root 1, sem obstáculo
  - When: soma de `RootTrack.Delta` em passos de 1/60 s do início ao fim da ação
  - Then: o deslocamento XZ total é 0.600 m ± 0.03 m; a deriva de cada pé é < 1 cm em cada janela de contato do `step_review.py`
  - Edge cases: escala_root 1.1 → 0.66 m ± 0.03 m; hash do clipe divergente → o validador dá erro; importação com configuração errada → o baker rejeita

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/StepRootMotionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-001-acao-termina-no-tempo-e-quadro-certos.md`, `production/epics/animacao/story-007-mistura-efetiva-e-aviso-de-validacao.md`; `production/epics/frame-data/story-001-ficha-de-runtime-imutavel.md` e `production/epics/frame-data/story-026-validacao-das-fichas-no-build.md` (declaração de `ActionDefinition` e gravação das trilhas no asset pelo Editor do frame-data, usadas pelo asset `acao.teste.step.asset`)
- Unlocks: `production/epics/animacao/story-011-root-motion-igual-com-queda-de-quadros.md`, `production/epics/animacao/story-018-capturas-do-golpe-forte-no-impacto.md`
