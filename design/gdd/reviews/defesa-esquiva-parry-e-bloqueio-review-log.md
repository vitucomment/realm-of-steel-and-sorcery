## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: L
Specialists: nenhum
Blocking items: 1 | Recommended: 1
Summary: As janelas de esquiva cobrem 17 de 36 quadros. A recuperação do parry tem dois inícios incompatíveis.
Prior verdict resolved: First review
Findings:
- [BLOCKING] Detailed Design, regra 1 e regra 5. A ficha de parry_sucesso abre cancelamentos no quadro 6 e o texto os abre imediatamente. Escolher uma janela e testar pedidos nos quadros 0, 5 e 6, separando entrada no buffer de execução.
- [RECOMMENDED] F4, linhas 141–143. A fórmula dá 36 − 18 = 18, enquanto o exemplo conta 9 quadros sem defesa. Usar início do cancelamento − fim da invencibilidade − 1 para a janela 19–27.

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
