# Story 024: No Nível 0, Victor joga 10 minutos no teclado e 10 no controle e faz fraco-fraco-forte, esquiva e parry em cada um sem consultar a tabela depois de 2 minutos

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Visual/Feel
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Player Fantasy; Game Feel; Acceptance Criterion 17; Open Question "parry e bloqueio no mesmo botão")
**Requirement**: `TR-input-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5), com ADR-015 (vibração em hardware)
**ADR Decision Summary**: Gestos medidos em tempo real e entregues no mesmo passo; os dois esquemas funcionam ao mesmo tempo; a vibração só chega ao controle ativo.
**ADR Version**: ADR-003 2026-12-24; ADR-015 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Playtest em build de desenvolvimento (ou Editor) com controle Xbox real. Aproveitar para registrar as verificações de hardware abertas do ADR-015 (1, 2, 3 e 5): o controle vibra, para ao sair do Play/fechar o player, não volta a vibrar com valor antigo ao reconectar, e com Steam Input.

**Control Manifest Rules (this layer)**:
- Required: os dois esquemas sempre ativos (GDD 1 regra 3)
- Forbidden: —
- Guardrail: latência do aperto até o pedido ≤ 1 quadro (GDD 1 F5)

---

## Acceptance Criteria

*Do GDD 1, critério 17 ([Play]), escopo desta story:*

- [ ] No Nível 0, Victor joga 10 minutos no teclado e 10 no controle e consegue fazer fraco-fraco-forte, esquiva e parry em cada um sem consultar a tabela depois de 2 minutos; o relatório registra os parries involuntários ao tentar bloquear e o tempo entre o aperto e a entrada efetiva em bloqueio em cada dispositivo, com screenshots retidos em `production/qa/evidence/` e sign-off do lead

---

## Implementation Notes

*Do GDD 1 (critério 17, Game Feel, Open Questions):*

- Story de validação, não de código: roda quando Locomoção, Frame data, Animação, Câmera, Ataque (12) e Defesa (13) estiverem jogáveis no Nível 0.
- Usar o painel Input do DevTools (story 026) para medir o tempo aperto → bloqueio e contar parries involuntários.
- O resultado alimenta `t_segurar` (knob ★) e fecha a pergunta aberta "parry e bloqueio no mesmo botão" (GDD 13). Ajuste de valor vira mudança na definição (story 002), não no código.
- Usar `/playtest-report` para o relatório.

---

## Out of Scope

- Ajuste dos valores de Defesa e Ataque (GDDs 12 e 13)

---

## Files

- `production/qa/playtests/playtest-input-nivel0-[data].md`
- `production/qa/evidence/` (screenshots do playtest e notas de hardware da vibração)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: playtest Nível 0 no teclado e no controle
  - DEFERRED: exige build jogável com Locomoção, Frame data, Animação, Câmera, Ataque e Defesa
  - Manual check:
    - Setup: build de desenvolvimento (ou Editor) no Nível 0, controle Xbox real, painel Input (story 026) visível, cronômetro; formulário de `/playtest-report`
    - Verify: Victor joga 10 min no teclado e 10 no controle; a partir do minuto 2, sem consultar a tabela, executa fraco-fraco-forte, esquiva e parry em cada dispositivo; anota parries involuntários ao tentar bloquear e o tempo aperto → entrada em bloqueio (painel) em cada dispositivo; registra as verificações de hardware do ADR-015 (vibra, para ao sair do Play/fechar o player, não volta com valor antigo ao reconectar, Steam Input)
    - Pass condition: as três ações feitas sem consulta após 2 min nos dois dispositivos; contagens e tempos registrados no relatório em `production/qa/playtests/`; screenshots retidos em `production/qa/evidence/` e sign-off do lead

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**:
- Visual/Feel: relatório de playtest em `production/qa/playtests/`, screenshots retidos em `production/qa/evidence/` e sign-off do lead

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-011-defesa-aperto-segurar-soltar.md`, `production/epics/input/story-016-troca-automatica-de-esquema.md`, `production/epics/input/story-020-vibracao-escrita-so-na-mudanca.md`, `production/epics/input/story-026-painel-input-devtools.md`; épicos `production/epics/frame-data/`, `production/epics/locomocao/`, `production/epics/animacao/`, `production/epics/camera/`; épicos de Ataque (12) e Defesa (13), ainda sem pasta
- Unlocks: None
