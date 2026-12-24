## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: L
Specialists: nenhum
Blocking items: 1 | Recommended: 1
Summary: A percepção atrasada preserva a possibilidade de enganar a IA. O exemplo defensivo exige distinguir a observação histórica do instante de resposta.
Prior verdict resolved: First review
Findings:
- [BLOCKING] Regras 2 e 4, F3, L53–58 e L147–158 — O registro do início do forte contém 22 quadros restantes, mas o exemplo espera 7 após 15 transcorridos. Definir como projetar o contato descontando a idade real da amostra e como agendar entre decisões de 10 Hz. Testar com decisão aos 0,30 s, restando 4 quadros a 60 Hz e velocidade 1, sem consultar input futuro.
- [RECOMMENDED] F2, L136 — Definir retorno à guarda ou aproximação quando a soma dos pesos elegíveis for zero e testar com todos os golpes indisponíveis.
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
