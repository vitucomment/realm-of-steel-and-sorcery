## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: L
Specialists: nenhum
Blocking items: 2 | Recommended: 1
Summary: A prioridade dos sinais preserva a leitura do combate. O limite de fontes e o disparo do alerta de postura precisam de regras reproduzíveis.
Prior verdict resolved: First review
Findings:
- [BLOCKING] Regra 7, F2, caso da linha 135 e teste 2: com reserva rígida de 4 em 32, cabem 28 sons comuns, mas o exemplo admite 31. Definir reserva emprestável com retomada imediata e especificar onde ocorre o fade de 30 ms sem atrasar o sinal. Testar 32 comuns + sinal e saturação exclusiva por sinais separadamente.
- [BLOCKING] Regra 4 e lista mínima (167): o aviso de chefe prestes a quebrar não consta da lista e não há gatilho definido em Chefes. Vincular à passagem de ≥25% para menos de 25% de postura positiva, uma vez por cruzamento, e testar que a quebra direta só toca o evento de quebra.
- [RECOMMENDED] F3: medir separadamente a emissão no mesmo passo do VFX e a saída audível em até 36,7 ms a 60 fps. Evita aceitar um pedido visualmente atrasado por causa da tolerância do mixer.

Reviewed-Content-Hash: design/gdd/audio.md 2fd2fb489354d6869c4326debc493e46296322a9
Reviewed-Content-Hash: design/registry/entities.yaml c402f5405f94d0ace3064c20c520da745b4410eb
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/art/art-bible.md 09632466dc8ef0124231d95f828b212fc231568a
Reviewed-Content-Hash: design/gdd/game-concept.md 35e7a257ae2572722a56e9b1da1caa4bbab70064
Reviewed-Content-Hash: design/gdd/systems-index.md 5f76785e0934f98265080b05bd3781a2a870310b
Reviewed-Content-Hash: design/gdd/camera-e-lock-on.md 53f1bdb6da10c8ef620705b12f0c7a59cda7a1a5
Reviewed-Content-Hash: design/gdd/chefes.md beb6f629f789cfa48ee24e21834be3f8885477ed
Reviewed-Content-Hash: design/gdd/postura.md dd1a5ffdb89d88ad0dd082d2f208f3500924d608
Reviewed-Content-Hash: design/gdd/hud-de-combate.md c16c78d90fc7cae6361346671cc1cb8bbfadca18
Reviewed-Content-Hash: design/gdd/vfx-e-particulas.md 08a654d321c0b3310522f3435d732ff9560e806d
