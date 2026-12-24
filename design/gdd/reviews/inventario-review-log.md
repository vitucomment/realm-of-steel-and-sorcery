## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: M
Specialists: nenhum
Blocking items: 1 | Recommended: 1
Summary: A origem por instância sustenta a conquista de equipamento. A coleta direta exige separar descoberta e uso.
Prior verdict resolved: First review
Findings:
- [BLOCKING] States and Transitions (62) exige Nova → Vista antes de equipar. Loot 37 (51, 188) equipa sem abrir a tela e a regra 8 (52) preserva a marca até a exibição. Modelar novo e equipado como flags independentes. Testar E longo, primeira exibição e tentativa de remover a peça ainda equipada.
- [RECOMMENDED] F2 (99, 182) promete O(1) mesmo criando uma instância por unidade (47). Expressar O(k) para k instâncias afetadas e fixar k no teste de 0,05 ms.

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
