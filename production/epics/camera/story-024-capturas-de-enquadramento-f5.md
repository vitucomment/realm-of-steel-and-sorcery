# Story 024: Capturas na arena do MVP mostram o personagem com 30 a 42% da altura da tela no combate livre, chefe e jogador inteiros no travado de chefe e o personagem a ~25% na exploração

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Visual/Feel
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (F5; States and Transitions; Visual/Audio Requirements; critério 19)
**Requirement**: `TR-camera-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (módulo Framing)
**ADR Decision Summary**: Enquadramentos de dados (distância, altura, ombro, campo de visão) com mistura; o travado de chefe recua, desce e olha para cima.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Run-and-observe por `.claude/docs/run-and-observe.md`; capturas na resolução de referência 1920×1080 (16:9) e uma em 21:9 (ADR-005, verificação 3).

**Control Manifest Rules (this layer)**:
- Required: ponto de seguimento no filho visual interpolado
- Forbidden: desfoque de movimento por padrão (GDD 2, Visual/Audio)

---

## Acceptance Criteria

*Do GDD 2, critério 19 (F5):*

- [ ] Capturas na arena do MVP, retidas em `production/qa/evidence/`: Combate livre com o personagem medindo de 30 a 42% da altura da tela; Travado (chefe) com chefe e jogador inteiros no quadro e o chefe na metade de cima, visto de baixo; Exploração com o personagem medindo de 20 a 30% da altura da tela (F5 dá 0,25 a 6,5–7 m; faixa provisória do Igris, 2026-12-25, a confirmar pelo game-designer/lead de arte); com a medida anotada em cada captura e a assinatura do lead de arte

---

## Implementation Notes

*Do GDD 2, F5, Visual/Audio Requirements e art bible 5.4 e Seção 2:*

- `fracao_tela = altura_personagem / (2 × dist × tan(fov_vertical / 2))`: a 4,5 m e 55° dá 0,38; a 6,5–7 m, ~0,25. Meça na captura (altura do personagem em pixels / altura da imagem) e anote ao lado.
- Se os valores de dados não baterem, ajuste os knobs no `CameraConfig` (é Config/Data dentro desta story) e registre o valor final.
- O chefe da arena vem do épico de Chefes (21). Se ele ainda não existir quando a story for feita, use um ator de teste com `altura_alvo ≥ altura_chefe` e deixe a captura com o chefe real como pendência na evidência.
- O combate livre precisa do aviso "engajado" (story 007); sem a IA (20), force o enquadramento pelo comando de debug da story 026 e anote.

---

## Out of Scope

- Indicador de trava (HUD 50)
- Fade do jogador (Presentation, TR-camera-005)

---

## Files

- `production/qa/evidence/camera-enquadramento-combate-livre.png`
- `production/qa/evidence/camera-enquadramento-travado-chefe.png`
- `production/qa/evidence/camera-enquadramento-exploracao.png`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraConfig.asset` (se os knobs precisarem de ajuste)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: capturas de enquadramento (F5)
  - Manual check:
    - Setup: arena do MVP, resolução de captura fixa (anotada), `fov_vertical` padrão 55° e valores finais do `CameraConfig` registrados; Combate livre forçado pelo debug (story 026) se a IA 20 não existir; chefe real ou ator de teste com `altura_alvo` ≥ `altura_chefe` (anotado como pendência)
    - Verify: três capturas em `production/qa/evidence/` (Combate livre, Travado (chefe), Exploração); em cada uma, medir a altura do personagem em pixels e dividir pela altura da imagem, com o valor anotado ao lado
    - Pass condition: Combate livre de 30 a 42%; Exploração de 20 a 30% (faixa provisória, a confirmar pelo game-designer/lead de arte); no Travado (chefe), chefe e jogador inteiros no quadro, o chefe na metade de cima, visto de baixo; assinatura do lead de arte. Fora da faixa: ajustar knobs no `CameraConfig`, registrar o valor final e capturar de novo
  - DEFERRED (aceito): exige a arena do MVP

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**:
- Visual/Feel: três capturas retidas em `production/qa/evidence/` (combate livre, travado de chefe, exploração), com a fração medida, mais a assinatura do lead

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-006-rig-na-etapa-4-do-orquestrador.md`, `production/epics/camera/story-007-enquadramentos-exploracao-e-combate.md`, `production/epics/camera/story-017-distancia-travada-f3.md`; cena da arena do MVP (fora deste épico)
- Unlocks: `production/epics/camera/story-025-playtest-da-trava.md`
