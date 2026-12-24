## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: L
Specialists: nenhum
Blocking items: 1 | Recommended: 1
Summary: Os primários geram 200 de vida e 124 de postura como previsto. A aplicação do bônus de Força tem duas interpretações.
Prior verdict resolved: First review
Findings:
- [BLOCKING] F1, F2 e critério 1. O exemplo soma Força em dano_fisico, mas F2 a envia a mult_dano_fisico e Dano F1 multiplica ambos. Fixar uma única aplicação. Para espada 20 e F14 sem outros bônus, testar base 20, multiplicador 1,12 e bruto 22,4.
- [RECOMMENDED] F4. Se mana_max cair a zero com mana positiva, max(1, ...) devolve 1/0. Tratar máximo novo zero antes da proporção e definir retorno de 0/0.

Reviewed-Content-Hash: design/gdd/ataque-corpo-a-corpo.md d87566426b9031b0f00ce99ed54c0d9027131ee6
Reviewed-Content-Hash: design/gdd/atributos-modificadores-e-recursos.md b47f92b44bbcf96ea6a5de9eaa3d3c2271c30ead
Reviewed-Content-Hash: design/gdd/dano-e-pipeline-de-acerto.md a56d41220223910f6077a51d90e3e57378dac275
Reviewed-Content-Hash: design/gdd/defesa-esquiva-parry-e-bloqueio.md e3ef999fd95a73abc2474f9d89ab5cc0ce6b911c
Reviewed-Content-Hash: design/gdd/frame-data-e-arbitragem.md e80b85aee18162bcdb4a1d935cc91df14e99b1a9
Reviewed-Content-Hash: design/gdd/impacto-hit-stop-e-reacao.md 04f85ef1cd2baac689fb0ceaec3f1e7fd2c596ef
Reviewed-Content-Hash: design/gdd/postura.md dd1a5ffdb89d88ad0dd082d2f208f3500924d608
Reviewed-Content-Hash: design/gdd/game-concept.md 35e7a257ae2572722a56e9b1da1caa4bbab70064
Reviewed-Content-Hash: design/gdd/ia-de-inimigos.md 95f12bdb696f15f1ce34961462784f427cbfa0d2
Reviewed-Content-Hash: design/registry/entities.yaml c402f5405f94d0ace3064c20c520da745b4410eb
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
