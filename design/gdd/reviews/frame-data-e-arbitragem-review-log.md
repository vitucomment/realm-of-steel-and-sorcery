## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: XL
Specialists: nenhum
Blocking items: 1 | Recommended: 1
Summary: A vantagem de recuperação de +6 está correta. Ela não garante uma ligação em qualquer ponto da janela.
Prior verdict resolved: First review
Findings:
- [BLOCKING] F4 e critério 18. Ataque 12 inicia a hitbox de fraco_2 em 10 e não em 8. Impacto 18 permite defesa no quadro 20 da reação. Contato em 12 e ligação em 26 levam a novo contato em 36, após abertura defensiva em 32. Calcular por instante de ligação e primeira defesa possível, incluindo velocidade e prioridade no empate. Testar ligações em 16 e 26.
- [RECOMMENDED] Open Questions. Atualizar os itens sobre super armor e técnica de arma com as decisões dos GDDs 18 e 12.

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
