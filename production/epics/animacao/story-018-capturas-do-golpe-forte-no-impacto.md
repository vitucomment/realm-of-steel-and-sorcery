# Story 018: Capturas frontal e lateral do golpe forte do guerreiro no quadro de impacto, com pé plantado e equipamento sem atravessar

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Visual/Feel
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regras 11 e 12; Visual/Audio Requirements; critério 18)
**Requirement**: `TR-animacao-005`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: Todos os humanoides compartilham um esqueleto Humanoid, onde o equipamento modular se prende; o IK de pés fica num `AnimationScriptPlayable` desligável por peso e é desligado em ações de combate, para não mexer no que o pipeline assou.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Humanoid pós-corte. `SetApplyFootIK(false)` em todos os clipes (emenda do spike). A cena `AnimationReview.unity` do spike ainda espera o julgamento visual de Victor: o resultado dela é entrada desta story.

**Control Manifest Rules (this layer)**:
- Required: todo `AnimationClipPlayable` criado com `SetApplyFootIK(false)`
- Required: IK de pés num `AnimationScriptPlayable` desligável por peso, desligado em ações de combate (`GetJobData`/`SetJobData`); atores Generic sem o job Humanoid
- Forbidden: a pose visual escrever no núcleo

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 18:*

- [ ] Capturas frontal e lateral do golpe forte do guerreiro em jogo, no quadro de impacto, retidas em `production/qa/evidence/`, com o pé de apoio plantado e o equipamento sem atravessar o corpo.

---

## Implementation Notes

*Do ADR-002 (Implementation Guidelines) e de `.claude/docs/run-and-observe.md`:*

- Golpe forte do guerreiro: clipe do pipeline (`tools/animation/step.py` ou `twohand.py`, conforme a ficha aprovada) importado com a regra do ADR-002 e definição `acao` (`ActionDefinition`, declarada pelo épico frame-data em `Realm.Core.FrameData.Authoring`, que compõe `ActionAnimationData`) com evento `impacto` no quadro de contato.
- `FootIkJob : IAnimationJob` no `AnimationScriptPlayable`: ligado em Neutro/locomoção, peso 0 em ações de combate, pelos dados do job. `ik_pes_ativo` do `AnimationConfig` desliga globalmente.
- Captura: cena de revisão com o ator no chão plano, câmeras frontal e lateral, núcleo pausado (velocidade local 0) no quadro do evento `impacto`; `ScreenCapture.CaptureScreenshot` para `production/qa/evidence/animacao-golpe-forte-impacto-frontal-[data].png` e `-lateral-[data].png`.
- "Equipamento": o Equipamento modular (36, Feature) ainda não existe; as capturas usam as peças rígidas do manequim do pipeline presas ao esqueleto Humanoid. Ver relatório.
- Sign-off do lead (art-director ou technical-artist) registrado junto das capturas.

---

## Out of Scope

- Playtest de peso do golpe (critério 19, adiado)
- Equipamento modular de verdade (épico do 36)
- Camada aditiva de reação

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Pose/FootIkJob.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Pose/ActionPlayer.cs`
- `realm-of-steel-and-sorcery/Assets/Scenes/Review/AnimationImpactReview.unity`
- `realm-of-steel-and-sorcery/Assets/Content/Definitions/acao/acao.guerreiro.forte_1.asset`
- `production/qa/evidence/animacao-golpe-forte-impacto-frontal-[data].png`
- `production/qa/evidence/animacao-golpe-forte-impacto-lateral-[data].png`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: capturas do golpe forte no impacto
  - Manual check:
    - Setup: cena de revisão, chão plano, ator com o manequim rígido do pipeline, núcleo pausado (velocidade local 0) no quadro do evento `impacto`, câmeras frontal e lateral
    - Verify: o pé de apoio toca o chão sem flutuar nem afundar; as peças rígidas não atravessam o corpo; as duas imagens estão em `production/qa/evidence/animacao-golpe-forte-impacto-frontal-[data].png` e `-lateral-[data].png`
    - Pass condition: as duas capturas retidas no disco e o sign-off do lead (art-director ou technical-artist) registrado ao lado

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**:
- Visual/Feel: as duas capturas retidas em `production/qa/evidence/` e o sign-off do lead

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-009-ordem-no-meio-da-mistura-sem-salto.md`, `production/epics/animacao/story-010-root-motion-do-clipe-step.md`; `production/epics/frame-data/story-001-ficha-de-runtime-imutavel.md` (declaração de `ActionDefinition`, para o asset `acao.guerreiro.forte_1.asset`); julgamento de Victor na cena `AnimationReview.unity` do spike
- Unlocks: nenhuma story deste épico
