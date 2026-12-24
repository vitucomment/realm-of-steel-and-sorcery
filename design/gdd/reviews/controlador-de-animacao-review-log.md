## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: L
Specialists: nenhum
Blocking items: 1 | Recommended: 1
Summary: O primeiro quadro está coberto pelo índice inicial −1. Falta garantir que eventos de passos sobrevivam à repetição do clipe.
Prior verdict resolved: First review
Findings:
- [BLOCKING] Regras 7–8 e F4, L66–67 e L171 — Ao passar de 46 para 2 em um ciclo de 48 quadros, o intervalo (46,2] perde eventos. Definir tempo absoluto ou dividir por ciclo e testar eventos 47, 0 e 2 em ordem, uma vez cada, inclusive após congelamento. Locomoção L245 usa esses contatos para áudio.
- [RECOMMENDED] F1 e L91 — Qualificar a promessa de quadro 6 em 0,1 s. A velocidade 1,25 leva 0,08 s de jogo sem pausa local. Verificar a leitura de ataques com modificadores.
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/registry/entities.yaml c402f5405f94d0ace3064c20c520da745b4410eb
Reviewed-Content-Hash: design/gdd/game-concept.md 35e7a257ae2572722a56e9b1da1caa4bbab70064
Reviewed-Content-Hash: design/gdd/dano-e-pipeline-de-acerto.md a56d41220223910f6077a51d90e3e57378dac275
Reviewed-Content-Hash: design/gdd/frame-data-e-arbitragem.md e80b85aee18162bcdb4a1d935cc91df14e99b1a9
Reviewed-Content-Hash: design/gdd/defesa-esquiva-parry-e-bloqueio.md e3ef999fd95a73abc2474f9d89ab5cc0ce6b911c
Reviewed-Content-Hash: design/gdd/camera-e-lock-on.md 53f1bdb6da10c8ef620705b12f0c7a59cda7a1a5
Reviewed-Content-Hash: design/gdd/chefes.md beb6f629f789cfa48ee24e21834be3f8885477ed
Reviewed-Content-Hash: design/gdd/controlador-de-animacao.md 188d9c4cccf6f27dbe2fcf3332f5d229fff95677
Reviewed-Content-Hash: design/gdd/ia-de-inimigos.md 95f12bdb696f15f1ce34961462784f427cbfa0d2
Reviewed-Content-Hash: design/gdd/input-e-controlador-do-jogador.md a7097b21b071819dfb8bb33390771b0e86a9a00a
Reviewed-Content-Hash: design/gdd/locomocao.md 18a348f6ac382b0acb6d685dc82917e6234abfff
