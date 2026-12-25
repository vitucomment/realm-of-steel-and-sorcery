# Story 025: No playtest do Nível 0, em 10 travas seguidas num grupo de 3 inimigos, a trava vai para o inimigo pretendido em pelo menos 9

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Visual/Feel
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (Game Feel, "trava confiável"; critério 20)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 5)
**ADR Decision Summary**: A F1 pesa o centro da tela em 70%: a trava vai para onde o jogador aponta a câmera.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Playtest no Editor ou build de desenvolvimento; a sobreposição de candidatos da story 026 ajuda a explicar erros, mas fica desligada durante as 10 travas.

**Control Manifest Rules (this layer)**:
- Required: tremor respeita `amp_max` e `config_tremor`
- Forbidden: Cinemachine no MVP

---

## Acceptance Criteria

*Do GDD 2, critério 20:*

- [ ] No Nível 0, com um grupo de 3 inimigos, o testador anuncia o inimigo pretendido antes de cada uma de 10 travas seguidas e a trava acerta em pelo menos 9; o registro (pretendido × travado, por tentativa) e uma captura por erro ficam retidos em `production/qa/evidence/`, com a assinatura do lead

---

## Implementation Notes

*Do GDD 2, Game Feel e F1:*

- Sessão curta, documentada no formato de playtest do projeto (`production/qa/evidence/playtest-camera-trava-AAAA-MM-DD.md`): configuração (pesos, `ang_max_lockon`, `raio_lockon`), dispositivo (mouse e controle, uma rodada cada se houver tempo) e resultado.
- Abaixo de 9/10: anote o padrão do erro (borda da tela, distância, oclusão) e abra ajuste de `w_ang`/`ang_max_lockon` com o game-designer; não feche a story.
- Se a IA (20) ainda não existir, inimigos parados ou andando por script servem; anote.

---

## Out of Scope

- Troca por gesto (avaliação de sensação fica para o playtest geral do Nível 0)

---

## Files

- `production/qa/evidence/playtest-camera-trava-AAAA-MM-DD.md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: playtest da trava (9 de 10)
  - Manual check:
    - Setup: Nível 0, grupo de 3 inimigos (parados ou por script se a IA 20 não existir, anotado), configuração registrada (pesos, `ang_max_lockon`, `raio_lockon`, dispositivo)
    - Verify: antes de cada uma de 10 travas seguidas o testador anuncia o alvo pretendido; registrar pretendido × travado por tentativa e uma captura por erro em `production/qa/evidence/playtest-camera-trava-AAAA-MM-DD.md`
    - Pass condition: ≥ 9 acertos em 10, registro e capturas retidos e assinatura do lead; abaixo disso, padrão do erro anotado e ajuste aberto com o game-designer, story não fecha
  - DEFERRED (aceito): exige o Nível 0

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**:
- Visual/Feel: playtest documentado retido em `production/qa/evidence/`, com capturas dos erros e a assinatura do lead

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-011-travar-pela-pontuacao-f1.md`, `production/epics/camera/story-024-capturas-de-enquadramento-f5.md`; Nível 0 com inimigos (fora deste épico)
- Unlocks: None
