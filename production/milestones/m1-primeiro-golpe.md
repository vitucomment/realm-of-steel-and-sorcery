# Milestone: M1 — Primeiro golpe

## Overview

- **Target Date**: sem data (projeto hobby, sem velocidade medida; definir no primeiro `/sprint-plan`)
- **Type**: Prototype (integração interna, antes do Nível 0 completo)
- **Duration**: a estimar com `/estimate` depois das stories de `estrutura`, `catalogo` e `frame-data`
- **Number of Sprints**: a definir

> Decidido por Victor em 2026-12-25 (por voz), por recomendação do producer na revisão PR-EPIC: evitar meses de código sem nada jogável.

## Milestone Goal

O guerreiro anda pela arena, dá um golpe da espada e um boneco recebe dano, com hit-stop e o número de vida caindo no painel de debug. É a primeira vez que a cadeia inteira roda junta: entrada → arbitragem → animação → locomoção → varredura do golpe → pipeline de dano. Ao fim dá para sentir, ainda cru, se o golpe tem peso, e achar cedo os erros de integração entre os módulos.

## Success Criteria

- [ ] Em Play Mode, WASD/analógico move o guerreiro pela Locomoção (regime livre) a 60 Hz de simulação, estável a 30 e 60 Hz de render
- [ ] O botão de golpe fraco gera um pedido que o Frame data aceita, e o ActionPlayer toca `acao.guerreiro.fraco_1` com root motion aplicado pela Locomoção
- [ ] A varredura da lâmina na janela ativa acerta um boneco (ator com ficha de atributos, sem IA) uma vez por golpe
- [ ] O pipeline de Dano tira vida do boneco pelos Atributos; ao chegar a 0 ele morre no lote
- [ ] O painel de debug mostra a linha do tempo da ação e a vida do boneco
- [ ] Testes EditMode de Frame data, Atributos e Dano passando; um teste PlayMode da cadeia golpe → dano
- [ ] Screenshot retida em `production/qa/evidence/` do golpe acertando o boneco

## Feature List

### Must Ship (Milestone Fails Without These)

| Feature | Design Doc | Owner | Sprint Target | Status |
|---------|-----------|-------|--------------|--------|
| Épico `estrutura` | ADR-007 | gameplay/engine-programmer | — | Ready |
| Épico `catalogo` (tipos `acao` e `atributos`) | banco-de-dados-de-conteudo.md | engine-programmer | — | Ready |
| Épico `bootstrap` (passo, relógios, estado Jogando) | bootstrap-e-estados-de-jogo.md | engine-programmer | — | Ready |
| Épico `atores` | ADR-009 | engine-programmer | — | Ready |
| Épico `animacao` (sem camada aditiva) | controlador-de-animacao.md | animation-specialist / engine-programmer | — | Ready |
| Épico `frame-data` | frame-data-e-arbitragem.md | gameplay-programmer | — | Ready |
| Épico `locomocao` (regime livre e em ação) | locomocao.md | gameplay-programmer | — | Ready |
| Épico `input` (movimento e golpe fraco) | input-e-controlador-do-jogador.md | gameplay-programmer | — | Ready |
| Épico `atributos` | atributos-modificadores-e-recursos.md | gameplay-programmer | — | Ready |
| Épico `dano` (estágios de Feature por dublês) | dano-e-pipeline-de-acerto.md | gameplay-programmer | — | Ready |
| Ataque 12: só o golpe fraco 1 e a varredura | ataque-corpo-a-corpo.md | gameplay-programmer | — | épico a criar |
| Núcleo do `debug` (console e sobreposição de quadros) | debug-e-balanceamento.md | tools-programmer | — | Ready |

### Should Ship (Planned but Cuttable)

| Feature | Design Doc | Owner | Sprint Target | Cut Impact | Status |
|---------|-----------|-------|--------------|-----------|--------|
| Hit-stop local (pedaço do Impacto 18) | impacto-hit-stop-e-reacao.md | gameplay-programmer | — | Sem ele o golpe fica sem peso, mas a cadeia é validada | épico a criar |
| Câmera seguindo o jogador (sem lock-on) | camera-e-lock-on.md | gameplay-programmer | — | Câmera fixa de teste serve | Ready |

### Stretch Goals (Only if Ahead of Schedule)

| Feature | Design Doc | Owner | Value Add |
|---------|-----------|-------|----------|
| Combo fraco 1 → 2 → 3 | ataque-corpo-a-corpo.md | gameplay-programmer | Testa cancelamento e buffer |

## Quality Gates

| Gate | Threshold | Measurement Method |
|------|-----------|-------------------|
| Crash rate | 0 em 10 min de Play Mode | Observação manual |
| Frame rate | ≥ 60 FPS no PC de Victor (RTX 4050) | Profiler da Unity |
| Alocação no passo | 0 B por passo de combate | `Is.Not.AllocatingGCMemory()` (ADR-008) |
| Critical bugs | 0 abertos | Lista de bugs |
| Test coverage | Toda story Logic com teste passando | Test Runner |

## Risk Register

| Risk | Probability | Impact | Mitigation | Owner | Status |
|------|------------|--------|-----------|-------|--------|
| Camada aditiva Humanoid (ADR-002) falha | Média | Alto | Fora do M1: o primeiro golpe não usa reação aditiva | animation-specialist | Aberto |
| Divisão de Abstractions no meio do Core | Média | Médio | Decidido (TD nº 1, 2026-12-25): não dividir agora; pastas por domínio; gatilho de divisão = recompilação +15 s ou > 100 tipos | technical-director | Fechado |
| Addressables no 6.7 | Baixa | Médio | Referência direta em assets do MVP como débito (ADR-004) | engine-programmer | Aberto |

## Dependencies

### Internal Dependencies

| Feature | Depends On | Owner of Dependency | Status |
|---------|-----------|-------------------|--------|
| Ataque 12 | `frame-data`, `locomocao`, `dano` | gameplay-programmer | Pendente |
| Clipe `fraco_1` Humanoid | pipeline `tools/animation/` (combo e passo aprovados em 2026-12-22) | animation-specialist | Existe no laboratório |

### External Dependencies

| Dependency | Provider | Status | Risk if Delayed |
|-----------|---------|--------|----------------|
| Unity 6000.7.1f1 | Unity | Instalado | — |

## Review Schedule

| Date | Review Type | Attendees |
|------|-----------|-----------|
| Ao fechar `frame-data` e `locomocao` | Criar o épico do Ataque (12) | Victor, producer |
| Fim do marco | `/milestone-review` + Victor joga e julga o peso do golpe | Victor |
