## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: M
Specialists: nenhum
Blocking items: 1 | Recommended: 1
Summary: A curva de trote confere em 0,75 (2,7 m/s). A inversão e o recuo têm resultados diferentes dos exemplos.
Prior verdict resolved: First review
Findings:
- [BLOCKING] F2 L119–129 e regra 5 — Inverter +3,8 para −3,8 seleciona aceleração 16 e cruza zero em 0,2375 s, não em 0,16 s. Definir frenagem a 24 até zero e depois aceleração a 16, ou rever tempos e direção imediata. Corrigir o limite de saída, pois ao frear a velocidade ainda excede a meta zero. Testar a inversão partindo do trote.
- [RECOMMENDED] F5 L163–174 e CA9 — A soma à esquerda a 60 Hz dá 0,634 m para v inicial 4 e tau 0,15, além do teto 0,63. Integrar cada passo com v(t) × tau × (1 − exp(−dt/tau)) e testar 30 e 60 Hz.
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
