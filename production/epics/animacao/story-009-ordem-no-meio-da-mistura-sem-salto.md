# Story 009: Ordem nova no meio de uma mistura não faz nenhum osso saltar mais de 2 cm

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: L
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regras 6, 11 e 12; Edge Cases "Ordens e misturas"; critério 8)
**Requirement**: `TR-animacao-???` — nenhum TR do registro cobre a mistura sem salto (o mais próximo é TR-animacao-005, esqueleto e camadas)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: Um `PlayableGraph` por ator em `DirectorUpdateMode.Manual`, ligado ao `Animator` sem controller; a pose recebe o tempo do núcleo por `SetTime` e chama `Evaluate(0)`. A mistura usa três slots em rodízio: uma ordem nova durante a mistura congela os dois slots atuais num sub-mixer no tempo e peso correntes e mistura dele para a ação nova.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: 6.7 é pós-corte; referência de animação escrita para 6.3. `SetApplyFootIK(false)` em todo `AnimationClipPlayable` (emenda do spike de 2026-12-25: o padrão do 6.7 é ligado e dois grafos idênticos divergiram 108,9 mm). Verification Required (1) e (2) do ADR-002: Humanoid com mistura de 2 entradas após `SetTime` + `Evaluate(0)`, e troca de pesos no mesmo quadro sem estalo. Evidência local do grafo manual: `tools/animation/ComboCheck.cs`, `StepCheck.cs`.

**Control Manifest Rules (this layer)**:
- Required: `PlayableGraph` em `DirectorUpdateMode.Manual`, criado no nascimento, destruído com `graph.Destroy()` no `OnDestroy`; `AnimationClipPlayable` dos slots reaproveitados
- Required: `Animator` habilitado, `cullingMode = AlwaysAnimate`, sem `RuntimeAnimatorController`, `applyRootMotion = false`
- Required: o núcleo passa ao `SetTime` o tempo já ajustado (loop, trava no fim), sem depender de `loopTime`
- Required: a pose visual lê o tempo interpolado do ADR-003 e nunca escreve no núcleo
- Forbidden: `Animator.Play`, `CrossFade`, Playables Delay, plugin de animação por código

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 8:*

- [ ] **GIVEN** uma ordem nova no meio de uma mistura (ordem A, ordem B na metade da mistura, ordem C na metade da segunda), **WHEN** a pose é amostrada a 60 Hz nos passos vizinhos à troca, **THEN** para todo osso a variação de posição no passo da troca difere da variação do passo anterior em ≤ 2 cm (|Δ_troca − Δ_anterior| ≤ 2 cm), ou seja, nenhum salto além do movimento que o clipe e a mistura já tinham.

---

## Implementation Notes

*Do ADR-002 (Decision, Architecture Diagram, Implementation Guidelines) e do ADR-003 §4 item 2:*

- `ActionPlayer` (componente do filho visual do ator): monta o grafo do diagrama do ADR-002 — `AnimationPlayableOutput` → (`AnimationScriptPlayable` do IK de pés, só Humanoid, peso 0 nesta story) → `AnimationLayerMixerPlayable` ([0] base, [1] aditiva com `SetLayerAdditive(1, true)`, vazia aqui) → base `AnimationMixerPlayable` com 3 slots (entrando, saindo, congelado).
- `Pose(double tVisual)`: `t_visual` vem do orquestrador do `LateUpdate` (ADR-003 §4 item 2); escreve `SetTime` em cada clipe e os pesos da mistura (progresso da story 006, duração da story 007) e chama `graph.Evaluate(0)`.
- Terceira ordem dentro da mesma mistura descarta o congelado mais antigo.
- Clipes carregados por `AssetReferenceT<AnimationClip>` (ADR-004), com handle mantido pelo ActionPlayer enquanto o ator existe.
- Teste PlayMode: ator Humanoid com dois clipes reais do pipeline (`tools/animation/`), ordem A, ordem B na metade da mistura, ordem C na metade da segunda mistura; amostra todos os ossos do `Animator` nos passos vizinhos à troca e mede a maior diferença.

---

## Out of Scope

- Story 018: julgamento visual em jogo (capturas)
- Camada aditiva de reação e IK de pés ligados: sem critério no GDD (ver relatório; dependem do Impacto 18 e da Locomoção 3)
- Story 014: pular a pose fora da tela

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Pose/ActionPlayer.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Pose/PoseSlots.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Pose/LocomotionMixer.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/BlendPoseContinuityTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ordem no meio da mistura sem salto
  - Given: ator Humanoid com clipes reais do pipeline (`tools/animation/`); ordem A; ordem B na metade da mistura A→B; ordem C na metade da mistura seguinte
  - When: `Pose()` amostrada a 60 Hz, gravando a posição de todos os ossos do `Animator` no passo anterior ao da troca, no da troca e no seguinte
  - Then: para todo osso, |Δ_troca − Δ_anterior| ≤ 2 cm, com Δ = posição no passo − posição no passo anterior
  - Edge cases: a terceira ordem descarta o slot congelado mais antigo sem salto; o passo seguinte ao da troca também fica dentro do limite; uma ordem com mistura 0 (corte seco) fica fora desta verificação

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/BlendPoseContinuityTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-007-mistura-efetiva-e-aviso-de-validacao.md`, `production/epics/animacao/story-008-fim-da-acao-volta-ao-neutro.md`
- Unlocks: `production/epics/animacao/story-014-evento-fora-da-tela-no-mesmo-quadro.md`, `production/epics/animacao/story-017-orcamento-de-animacao-com-6-atores.md`, `production/epics/animacao/story-018-capturas-do-golpe-forte-no-impacto.md`
