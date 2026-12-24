## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: L
Specialists: nenhum
Blocking items: 1 | Recommended: 1
Summary: A hierarquia de transições é explícita. O tempo mínimo de exibição diverge do cálculo de espera.
Prior verdict resolved: First review
Findings:
- [BLOCKING] F2 e regra 12 (59, 132, 140–141). Com carga de 0,6 s, limiar 0,5 s e mínimo 1 s, a fórmula encerra em 1 s e a tela aparece por apenas 0,5 s. Após ultrapassar o limiar usar max(t_carga, instante_real_de_exibição + t_min_tela), ambos relativos ao início da carga. Testar 0,5 s sem tela e 0,6 s com espera de pelo menos 1,5 s. Recalcular F3.
- [RECOMMENDED] Regras 8–9 e F1 (55–56, 113). Documentar a autorização de passo único de Debug 56 (65) no relógio central. Testar pausa simultânea por foco e debug.

Reviewed-Content-Hash: design/registry/entities.yaml c402f5405f94d0ace3064c20c520da745b4410eb
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/gdd/ataque-corpo-a-corpo.md d87566426b9031b0f00ce99ed54c0d9027131ee6
Reviewed-Content-Hash: design/gdd/atributos-modificadores-e-recursos.md b47f92b44bbcf96ea6a5de9eaa3d3c2271c30ead
Reviewed-Content-Hash: design/gdd/banco-de-dados-de-conteudo.md 6cf0569e69a32897b6c36d42caa2c01bdbfbd374
Reviewed-Content-Hash: design/gdd/bootstrap-e-estados-de-jogo.md ec269ee89ccb4b899514ae87dd4d629baea47f6a
Reviewed-Content-Hash: design/gdd/debug-e-balanceamento.md c5347295b51adffb6a1de3fab44d0bb07305a665
Reviewed-Content-Hash: design/gdd/equipamento-modular-visivel.md 49afeb1af416496f85c65c47e14a76af02fd250a
Reviewed-Content-Hash: design/gdd/game-concept.md 35e7a257ae2572722a56e9b1da1caa4bbab70064
Reviewed-Content-Hash: design/gdd/hud-de-combate.md c16c78d90fc7cae6361346671cc1cb8bbfadca18
Reviewed-Content-Hash: design/gdd/input-e-controlador-do-jogador.md a7097b21b071819dfb8bb33390771b0e86a9a00a
Reviewed-Content-Hash: design/gdd/inventario.md 2e1b7a888503adbc41a3e18a9cef8591d022f1f7
Reviewed-Content-Hash: design/gdd/loot-desenhado.md 7fef1f04a84eb03e937be9010962437a401db279
