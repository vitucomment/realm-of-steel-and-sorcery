## Review — 2026-12-24 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: L
Specialists: nenhum
Blocking items: 2 | Recommended: 1
Summary: Os cinco blocos respeitam o HUD mínimo. Dois critérios numéricos divergem das fórmulas.
Prior verdict resolved: First review
Findings:
- [BLOCKING] F1 e teste 1 (203): após 0,25 s, 128 + 72 exp(−0,25/0,06) ≈ 129,12. Definir tolerância de 2 unidades nesse teste com valores padrão ou encaixe explícito no alvo. A barra de perda ainda está em 154,49 a 0,75 s desde o golpe.
- [BLOCKING] Regra 11 e F2: 1080p a 80% produz 19,2 px contra o piso de 24 px da bíblia de arte. Aplicar piso ao texto após escalar e validar os blocos em 720p, 1080p e 1440p nas duas escalas extremas.
- [RECOMMENDED] Contexto e perguntas abertas: registrar a decisão sobre o indicador fora da tela solicitado por VFX (351). Se ficar para o VS junto com Áudio, explicitar o comportamento do MVP ao lutar de costas.

Reviewed-Content-Hash: design/gdd/hud-de-combate.md c16c78d90fc7cae6361346671cc1cb8bbfadca18
Reviewed-Content-Hash: design/registry/entities.yaml c402f5405f94d0ace3064c20c520da745b4410eb
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/art/art-bible.md 09632466dc8ef0124231d95f828b212fc231568a
Reviewed-Content-Hash: design/gdd/game-concept.md 35e7a257ae2572722a56e9b1da1caa4bbab70064
Reviewed-Content-Hash: design/gdd/systems-index.md 5f76785e0934f98265080b05bd3781a2a870310b
Reviewed-Content-Hash: design/gdd/camera-e-lock-on.md 53f1bdb6da10c8ef620705b12f0c7a59cda7a1a5
Reviewed-Content-Hash: design/gdd/chefes.md beb6f629f789cfa48ee24e21834be3f8885477ed
Reviewed-Content-Hash: design/gdd/postura.md dd1a5ffdb89d88ad0dd082d2f208f3500924d608
Reviewed-Content-Hash: design/gdd/audio.md 2fd2fb489354d6869c4326debc493e46296322a9
Reviewed-Content-Hash: design/gdd/vfx-e-particulas.md 08a654d321c0b3310522f3435d732ff9560e806d
