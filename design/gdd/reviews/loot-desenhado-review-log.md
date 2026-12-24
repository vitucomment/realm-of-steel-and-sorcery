## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: M
Specialists: nenhum
Blocking items: 1 | Recommended: 1
Summary: A ordem de morte evita duplicatas no mesmo passo. A confirmação ao jogador precisa acompanhar o resultado da troca.
Prior verdict resolved: First review
Findings:
- [BLOCKING] Core Rules 8–9 (51–52) permitem coleta em guarda e avisam Equipado mesmo que a troca espere Livre (36, 55 e 139). Mostrar Pego ou Pendente até o evento equipamento mudou para aquela instância. Testar guarda, substituição do pedido e morte antes da aplicação, sem confirmação falsa.
- [RECOMMENDED] F3 (105–111) limita drops por campanha, mas descarte (116) e saída da zona (53) liberam nova queda. Limitar a afirmação ao MVP por tentativa sem perda de itens. Testar saída e retorno no VS.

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
