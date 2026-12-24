# Systems Index: Realm of Steel and Sorcery

> **Status**: Approved (enumeração aprovada por Victor em 2026-12-24; gate Concept → Systems Design: CONCERNS aceitos)
> **Created**: 2026-12-24
> **Last Updated**: 2026-12-24
> **Source Concept**: design/gdd/game-concept.md

---

## Overview

Realm of Steel and Sorcery é um RPG de ação em terceira pessoa, single player, em zonas conectadas, feito por um time indie de dois (Victor + Igris com os agentes do estúdio), sem prazo: as fases abaixo são **ordem de construção, não datas**, e só se avança de fase quando o que existe funciona e foi testado. O laço central (conceito, Unique Hook) é *lutar bem → conquistar o poder de alguém → mudar o mundo → enfrentar quem volta*, e a hierarquia dos pilares decide os conflitos: **1. maestria do combate > 2. build > 3. libertação**.

São **58 sistemas**, em seis grupos:

- **Fundação e núcleo técnico (59, 6, 4, 2, 10, 7, 5, 1, 3, 58, 8, 9, 11, 35, 56).** Sustentam tudo. O princípio "a animação manda" (pilar 2: Golpe com peso) vive na separação entre o controlador de animação (4), que só toca animações e root motion, e o frame data com arbitragem (5), que decide se uma ação pode começar ou ser cancelada. Todo pedido de ação, do jogador ou da IA, passa pelo 5. A locomoção (3) consome uma *intenção de movimento*, que vem do controlador do jogador (1) ou da IA (20), e a câmera (2) só segue um alvo: assim o mesmo corpo serve para jogador e inimigo. Atributos e modificadores (58) é o único lugar onde equipamento, classe, conjuntos e efeitos escrevem valores; o dano lê dali. Estado do mundo (8) guarda só fatos do mundo (IDs mortos ou abertos, marcos, eventos) e é por ele que sistemas distantes conversam.
- **Combate (12, 13, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 57).** É a hipótese central do MVP. O Dano (15) é dono do **pipeline de acerto**, em ordem fixa: invencibilidade (5) → bloqueio, parry ou contramágica (13/23) → dano (15) → postura (16) → efeitos de estado (17) → impacto (18). Quem gera acertos (12, 22, 24, 25, 57) só emite o evento. Os sistemas de combate são genéricos por ator: o inimigo usa o mesmo ataque, defesa e dano do jogador. Não há vigor/stamina (decisão de 2026-12-24): o ritmo vem de postura, esquiva com recuperação e parry.
- **Progressão (28, 29, 30, 31, 32, 33, 34, 42).** Serve o pilar 1 (O mundo é a fonte do poder): regiões da árvore (29) abrem por feitos registrados no estado do mundo; maestria (30) e observação (31) transformam luta em poder. A criação de magia por gramática (42) é uma das quatro fantasias centrais de Victor e o sistema de maior risco de design: entra no Nível 2 depois de um protótipo isolado.
- **Itens (35, 36, 37, 38, 39, 40, 41).** "O que o NPC veste é o que ele deixa cair" depende do equipamento modular visível (36), que expõe um contrato de *equipamento atual* lido pelo combate (12) e pela lâmina arcana (41). O fluxo de produção das peças (Meshy → corte por espaço → pesos) está no art bible, 8.A, e é hipótese a validar com um personagem só.
- **Mundo e narrativa (43, 44, 45, 46, 47, 48, 49).** Serve o pilar 4 (A Strada lembra). Libertação (43), Nêmesis (45) e missões (46) não se chamam: ouvem e escrevem eventos no estado do mundo (8). História em texto e ambiente, sem cinemáticas nem dublagem (Restrição indie do conceito).
- **Apresentação e polimento (50, 51, 52, 53, 54, 55).** Leem os sistemas por view models e eventos genéricos (o áudio assina eventos de animação do 4 e o evento de acerto do 15), para não acoplar a interface a cada regra.

---

## Systems Enumeration

| # | System Name | Category | Priority | Status | Design Doc | Depends On |
|---|-------------|----------|----------|--------|------------|------------|
| 59 | Bootstrap e estados de jogo (inferido) | Core | MVP | In Review | [bootstrap-e-estados-de-jogo.md](bootstrap-e-estados-de-jogo.md) | — (suave: Banco de dados) |
| 6 | Banco de dados de conteúdo (inferido) | Core | MVP | In Review | [banco-de-dados-de-conteudo.md](banco-de-dados-de-conteudo.md) | — (inicializado pelo Bootstrap) |
| 4 | Controlador de animação e estados de ação | Core | MVP | In Review | [controlador-de-animacao.md](controlador-de-animacao.md) | Bootstrap, Banco de dados |
| 2 | Câmera de terceira pessoa e lock-on | Core | MVP | In Review | [camera-e-lock-on.md](camera-e-lock-on.md) | Bootstrap (suave: Banco de dados) |
| 10 | VFX e partículas (inferido) | Core | MVP | In Review | [vfx-e-particulas.md](vfx-e-particulas.md) | Bootstrap, Banco de dados, Controlador de animação (suave: Câmera) |
| 5 | Frame data e arbitragem de ações | Core | MVP | In Review | [frame-data-e-arbitragem.md](frame-data-e-arbitragem.md) | Controlador de animação, Banco de dados, Bootstrap (suave: Câmera, VFX) |
| 1 | Input e controlador do jogador (inferido) | Core | MVP | In Review | [input-e-controlador-do-jogador.md](input-e-controlador-do-jogador.md) | Câmera, Bootstrap, Frame data (suave: Banco de dados) |
| 3 | Locomoção com root motion (inferido) | Core | MVP | In Review | [locomocao.md](locomocao.md) | Controlador de animação, Frame data, Input/IA (intenção), Bootstrap (suave: Câmera, Atributos, Impacto) |
| 58 | Atributos, modificadores e recursos (inferido) | Core | MVP | In Review | [atributos-modificadores-e-recursos.md](atributos-modificadores-e-recursos.md) | Banco de dados |
| 35 | Inventário (inferido) | Economy | MVP | In Review | [inventario.md](inventario.md) | Banco de dados (suave: Bootstrap, Input, Atributos) |
| 56 | Debug e balanceamento (inferido) | Meta | MVP | In Review | [debug-e-balanceamento.md](debug-e-balanceamento.md) | Frame data, Banco de dados, Bootstrap, Input |
| 15 | Dano e pipeline de acerto | Gameplay | MVP | In Review | [dano-e-pipeline-de-acerto.md](dano-e-pipeline-de-acerto.md) | Frame data, Atributos (contratos de estágio: Defesa, Postura, Impacto) |
| 36 | Equipamento modular visível | Economy | MVP | In Review | [equipamento-modular-visivel.md](equipamento-modular-visivel.md) | Controlador de animação, Banco de dados, Inventário, Atributos, Frame data |
| 12 | Ataque corpo a corpo | Gameplay | MVP | In Review | [ataque-corpo-a-corpo.md](ataque-corpo-a-corpo.md) | Locomoção, Controlador de animação, Frame data, Banco de dados, Dano, Equipamento modular |
| 13 | Defesa: esquiva, parry e bloqueio | Gameplay | MVP | In Review | [defesa-esquiva-parry-e-bloqueio.md](defesa-esquiva-parry-e-bloqueio.md) | Frame data, Ataque corpo a corpo, Dano, Input |
| 16 | Postura e quebra de postura | Gameplay | MVP | In Review | [postura.md](postura.md) | Defesa, Dano, Atributos, Frame data |
| 18 | Impacto: hit-stop e reação ao golpe | Gameplay | MVP | In Review | [impacto-hit-stop-e-reacao.md](impacto-hit-stop-e-reacao.md) | Frame data, Dano, Controlador de animação (suave: Atributos, Câmera, VFX, Áudio) |
| 20 | IA de inimigos, navegação, percepção e arquétipos reutilizáveis | Gameplay | MVP | In Review | [ia-de-inimigos.md](ia-de-inimigos.md) | Locomoção, Controlador de animação, Frame data, Ataque corpo a corpo, Defesa; Carregamento de zonas a partir do 1A (no MVP, NavMesh da arena) |
| 21 | Chefes: fases, ponto fraco, golpe perigoso (revanche repetível no Nível 1B) | Gameplay | MVP | In Review | [chefes.md](chefes.md) | Postura, IA de inimigos, Dano, Ataque corpo a corpo, Frame data |
| 37 | Loot desenhado ("o que veste deixa cair") | Economy | MVP | In Review | [loot-desenhado.md](loot-desenhado.md) | IA de inimigos, Equipamento modular, Inventário, Dano (suave: Chefes, Input) |
| 50 | HUD de combate (inferido) | UI | MVP | In Review | [hud-de-combate.md](hud-de-combate.md) | Câmera, Dano, Postura, Chefes, Atributos (suave: Ataque, Input, Loot); Efeitos de estado e Magia de combate a partir do 1A |
| 52 | Áudio | Audio | MVP | In Review | [audio.md](audio.md) | Controlador de animação, Dano, Banco de dados, Bootstrap (suave: Impacto, VFX, Frame data) |
| 7 | Carregamento de zonas | Core | Vertical Slice | Not Started | — | — |
| 8 | Estado do mundo | Persistence | Vertical Slice | Not Started | — | Banco de dados |
| 9 | Save/load com versão de formato | Persistence | Vertical Slice | Not Started | — | Estado do mundo |
| 11 | Iluminação por zona | Core | Vertical Slice | Not Started | — | Carregamento de zonas, VFX |
| 26 | Morte e retorno ao santuário (inferido) | Gameplay | Vertical Slice | Not Started | — | Estado do mundo, Dano |
| 27 | Interação e coleta (inferido) | Gameplay | Vertical Slice | Not Started | — | Input, Banco de dados |
| 22 | Magia de combate | Gameplay | Vertical Slice | Not Started | — | Controlador de animação, Frame data, Banco de dados, Dano, Atributos |
| 23 | Contramágica | Gameplay | Vertical Slice | Not Started | — | Defesa, Magia de combate |
| 17 | Efeitos de estado (inferido) | Gameplay | Vertical Slice | Not Started | — | Banco de dados, Dano, Atributos |
| 28 | Experiência e nível | Progression | Vertical Slice | Not Started | — | Banco de dados, Atributos |
| 29 | Árvore de habilidades com regiões por feitos | Progression | Vertical Slice | Not Started | — | Estado do mundo, Experiência e nível |
| 33 | Classes, estilos e híbridos | Progression | Vertical Slice | Not Started | — | Ataque corpo a corpo, Magia de combate, Árvore |
| 47 | Diálogo em texto e NPCs (inferido) | Narrative | Vertical Slice | Not Started | — | Banco de dados, Estado do mundo |
| 43 | Libertação e evolução da vila | Gameplay | Vertical Slice | Not Started | — | Estado do mundo |
| 46 | Missões principais e secundárias | Narrative | Vertical Slice | Not Started | — | Estado do mundo, Diálogo |
| 38 | Forja de alma e troféus de caça (mínima no 1A: 1 receita de alma + 1 troféu; completa no Nível 1B) | Economy | Vertical Slice | Not Started | — | Inventário, Loot |
| 44 | Placar de cor da região | Gameplay | Vertical Slice | Not Started | — | VFX, Iluminação por zona, Libertação |
| 51 | Menus de inventário, equipamento, árvore e grimório (inferido) | UI | Vertical Slice | Not Started | — | Experiência e nível, Árvore, Grimórios, Classes, Inventário, Equipamento modular, Criação de magia, Missões, Bestiário |
| 54 | Prólogo e tutorial | Meta | Vertical Slice | Not Started | — | Ataque corpo a corpo, Defesa, Loot |
| 19 | Física de reação e morte (ragdoll) | Gameplay | Vertical Slice | Not Started | — | Impacto |
| 53 | Configurações e acessibilidade (inferido) | Meta | Vertical Slice | Not Started | — | Input, HUD |
| 55 | Menu principal (inferido) | Meta | Vertical Slice | Not Started | — | Save/load, Bootstrap |
| 24 | Tags de ambiente e reações elementais | Gameplay | Alpha | Not Started | — | Efeitos de estado, Magia de combate |
| 25 | Invocações, runas e armadilhas | Gameplay | Alpha | Not Started | — | IA de inimigos, Magia de combate |
| 30 | Maestria das skills pelo uso | Progression | Alpha | Not Started | — | Ataque corpo a corpo, Magia de combate |
| 31 | Aprendizado por observação | Progression | Alpha | Not Started | — | IA de inimigos, Chefes, Maestria |
| 32 | Grimórios, tomos e mestres | Progression | Alpha | Not Started | — | Magia de combate, Interação, Diálogo |
| 39 | Conjuntos | Economy | Alpha | Not Started | — | Equipamento modular |
| 40 | Armas com memória | Economy | Alpha | Not Started | — | Maestria, Equipamento modular |
| 49 | Bestiário | Meta | Alpha | Not Started | — | Estado do mundo, IA de inimigos |
| 45 | Nêmesis | Gameplay | Alpha | Not Started | — | Estado do mundo, IA de inimigos, Chefes |
| 48 | Exploração (mapa, totens, viagem; eventos e errantes; masmorras de desafio) | Gameplay | Alpha | Not Started | — | Carregamento de zonas, Estado do mundo, IA de inimigos, Chefes |
| 41 | Lâmina arcana e armas transformáveis | Economy | Alpha | Not Started | — | Ataque corpo a corpo, Magia de combate, Equipamento modular |
| 34 | Origens e raças | Progression | Alpha | Not Started | — | Classes, Equipamento modular |
| 42 | Criação de magia por gramática | Progression | Alpha | Not Started | — | Magia de combate, Tags de ambiente |
| 57 | Agarrões | Gameplay | Full Vision | Not Started | — | Frame data, Ataque corpo a corpo, IA de inimigos |

Os números são identificadores estáveis do mapeamento (o 14, vigor, foi removido em 2026-12-24); a ordem das linhas segue a ordem de construção.

---

## Categories

| Category | Description | Typical Systems |
|----------|-------------|-----------------|
| **Core** | Foundation systems everything depends on | Bootstrap, animação, frame data, câmera, locomoção, atributos, zonas |
| **Gameplay** | The systems that make the game fun | Combate, IA, chefes, magia, libertação, Nêmesis, exploração |
| **Progression** | How the player grows over time | Nível, árvore por feitos, maestria, observação, classes, criação de magia |
| **Economy** | Resource creation and consumption | Inventário, equipamento modular, loot, forja, conjuntos |
| **Persistence** | Save state and continuity | Estado do mundo, save/load |
| **UI** | Player-facing information displays | HUD, menus |
| **Audio** | Sound and music systems | Áudio (efeitos, música por IA, ambiente) |
| **Narrative** | Story and dialogue delivery | Diálogo em texto, missões |
| **Meta** | Systems outside the core game loop | Debug, bestiário, configurações, prólogo, menu principal |

---

## Priority Tiers

| Tier | Definition | Target Milestone | Design Urgency |
|------|------------|------------------|----------------|
| **MVP** | Required for the core loop to function. Without these, you can't test "is this fun?" | Nível 0: arena, **guerreiro**, 1 inimigo comum, 1 chefe que deixa equipamento que o jogador pega e veste. Contramágica e slots se validam no 1A, com o mago | Design FIRST |
| **Vertical Slice** | Required for one complete, polished area. Demonstrates the full experience. | Nível 1A: 1 vila libertada, 1 masmorra com chefe, guerreiro e mago | Design SECOND |
| **Alpha** | All features present in rough form. Complete mechanical scope, placeholder content OK. | Duas metades, cada uma entregável sozinha, com os nomes do conceito (Scope Tiers): **Nível 1B** (24, 25, 30, 31, 32, 39, 40, 45 roteirizado com 1 general, 49, forja completa do 38, revanche do 21, arqueiro no 33, protótipo isolado do 42) e depois **Nível 2** (48, 41, 34, 42) | Design THIRD |
| **Full Vision** | Polish, edge cases, nice-to-haves, and content-complete features. | Nível 3: agarrões (57) e extensões: 9 estilos completos (33), armas transformáveis (41), modelos de raça (34), dia/noite dinâmico e clima (11), eventos ampliados (48) | Design as needed |

> **Producer Note — PR-SCOPE: OPTIMISTIC (2026-12-24), ajustes aplicados.** Sem prazo (Victor): as estimativas de calendário do producer (Nível 0 em 5–8 semanas, 1A em 3–5 meses, Alpha em 6–12 meses, confiança baixa) ficam só como referência. Aplicado: **MVP em versão mínima** — 5 editado no Inspector (ferramenta própria no 1A, se preciso); 36 com troca de arma e 1 peça de armadura visível (5 espaços no 1A); 20 com máquina de estados e NavMesh simples, sem coordenador de agressão (entra no 1A); 18 só hit-stop e reação (empurrão no 1A); 37 drop fixo do chefe; 52 efeitos provisórios, sem música; 56 console com spawn e modo deus; 35 lista simples. **1A com ordem interna:** primeiro 7, 8, 9, 26, 27, 22, 28, 47, 43, 46; por último, e cortáveis se preciso, 19, 53, 55. 44 mínimo (troca entre 2 perfis de Volume ao libertar); 51 ganha uma aba por sistema. 38 Forja voltou ao 1A em versão mínima por apontamento do CD-SYSTEMS; 57 Agarrões e as extensões de 41 e 34 foram para o Full Vision (adiados, não cortados). **Divergências de Igris (decisão delegada por Victor):** 23 Contramágica fica no 1A, porque é o parry do mago, que está no 1A; 42 Criação de magia fica no Nível 2, com protótipo isolado em paralelo no Nível 1B, por ser uma das quatro fantasias centrais.

> **Creative Director Note — CD-SYSTEMS: CONCERNS (2026-12-24), todos aplicados (decisão delegada por Victor a Igris).** (1) **Vertical Slice:** 38 Forja volta ao 1A em versão mínima (1 receita de alma + 1 troféu), logo depois do 43, porque é a fantasia "a alma do monstro vira arma" e a mudança sistêmica da vila exigida pela Unidade mínima do pilar 4. (2) **Alpha:** 45 Nêmesis roteirizado (1 general) no Nível 1B, fechando o laço do Unique Hook; 42 com protótipo em paralelo no Nível 1B; nomes dos tiers alinhados ao conceito (Nível 1B / Nível 2). (3) **Alpha — válvulas do pilar 3:** revanche dos chefes no 21 (Nível 1B); arquétipos reutilizáveis (resistências, contramágica inimiga, super armor) no 20 + 58, com super armor no 5/18; masmorras de desafio como módulo do 48 (Nível 2). (4) **MVP:** os GDDs de 37 e 36 definem coleta e equipamento mínimos (prompt "pegar e equipar", aviso no 50), porque pegar e vestir o drop é metade da hipótese central. (5) **MVP = guerreiro;** 50 → 17/22 e 20 → 7 valem a partir do 1A. **Notas para os GDDs:** o estado dos componentes de magia (Desconhecido → Entrevisto → Compreendido → Dominado) pertence ao 32; a "skill ativa" (combo fraco/forte que solta skill + slots) precisa de dono único, a definir entre 12 e 22 no GDD do 12 (**resolvido em 2026-12-24: técnicas de arma = 12; magias = 22; ambos usam os slots**); o retorno decrescente de inimigos repetidos (anti-pilar "sem grind") vai no GDD do 28.

---

## Dependency Map

### Foundation Layer (no dependencies)

1. Bootstrap e estados de jogo (59) — cena persistente, pausa e transições: carregamento, save e morte precisam dele desde o primeiro dia.
2. Banco de dados de conteúdo (6) — itens, inimigos, skills e IDs de evento em dados (padrão de valores data-driven do projeto).
3. Controlador de animação (4) — toca animações, camadas, root motion e eventos de animação; não decide nada.
4. Câmera e lock-on (2) — segue um Transform alvo; o lock-on publica o alvo atual para locomoção e HUD.
5. VFX e partículas (10) — sinais de combate (4.2 do art bible), impacto e elementos.
6. Carregamento de zonas (7) — zonas conectadas, cenas por zona, Addressables (sem streaming contínuo).

### Core Layer (depends on foundation)

1. Frame data e arbitragem de ações (5) — depends on: Controlador de animação
2. Input e controlador do jogador (1) — depends on: Câmera
3. Locomoção (3) — depends on: Controlador de animação
4. Atributos, modificadores e recursos (58) — depends on: Banco de dados
5. Inventário (35) — depends on: Banco de dados
6. Estado do mundo (8) — depends on: Banco de dados
7. Save/load (9) — depends on: Estado do mundo
8. Iluminação por zona (11) — depends on: Carregamento de zonas, VFX
9. Dano e pipeline de acerto (15) — depends on: Frame data, Atributos
10. Debug e balanceamento (56) — depends on: Frame data, Banco de dados

### Feature Layer (depends on core)

1. Equipamento modular (36) — depends on: Controlador de animação (padrão de esqueleto), Banco de dados, Inventário
2. Ataque corpo a corpo (12) — depends on: Locomoção, Controlador de animação, Frame data, Banco de dados, Dano, Equipamento modular
3. Defesa (13) — depends on: Frame data, Ataque corpo a corpo
4. Postura (16) — depends on: Defesa, Dano
5. Impacto (18) — depends on: Frame data, Dano
6. Efeitos de estado (17) — depends on: Banco de dados, Dano, Atributos
7. IA de inimigos (20) — depends on: Locomoção, Controlador de animação, Frame data, Carregamento de zonas, Ataque corpo a corpo, Defesa
8. Chefes (21) — depends on: Postura, IA de inimigos
9. Loot (37) — depends on: IA de inimigos, Equipamento modular
10. Magia de combate (22) — depends on: Controlador de animação, Frame data, Banco de dados, Dano, Atributos
11. Contramágica (23) — depends on: Defesa, Magia de combate
12. Tags de ambiente e reações (24) — depends on: Efeitos de estado, Magia de combate
13. Invocações, runas e armadilhas (25) — depends on: IA de inimigos, Magia de combate
14. Morte e retorno (26) — depends on: Estado do mundo, Dano
15. Interação e coleta (27) — depends on: Input, Banco de dados
16. Experiência e nível (28) — depends on: Banco de dados, Atributos
17. Árvore por feitos (29) — depends on: Estado do mundo, Experiência e nível
18. Maestria (30) — depends on: Ataque corpo a corpo, Magia de combate
19. Observação (31) — depends on: IA de inimigos, Chefes, Maestria
20. Diálogo em texto (47) — depends on: Banco de dados, Estado do mundo
21. Grimórios, tomos e mestres (32) — depends on: Magia de combate, Interação, Diálogo
22. Classes (33) — depends on: Ataque corpo a corpo, Magia de combate, Árvore
23. Origens e raças (34) — depends on: Classes, Equipamento modular
24. Forja de alma (38) — depends on: Inventário, Loot (mínima no 1A)
25. Conjuntos (39) — depends on: Equipamento modular
26. Armas com memória (40) — depends on: Maestria, Equipamento modular
27. Lâmina arcana e transformáveis (41) — depends on: Ataque corpo a corpo, Magia de combate, Equipamento modular
28. Criação de magia (42) — depends on: Magia de combate, Tags de ambiente
29. Libertação (43) — depends on: Estado do mundo (ouve "chefe derrotado")
30. Missões (46) — depends on: Estado do mundo, Diálogo
31. Nêmesis (45) — depends on: Estado do mundo, IA de inimigos, Chefes
32. Exploração (48) — módulo (a) mapa, névoa, totens e viagem rápida: Carregamento de zonas, Estado do mundo; módulo (b) eventos e chefes errantes: Estado do mundo, IA de inimigos, Chefes
33. Agarrões (57) — depends on: Frame data, Ataque corpo a corpo, IA de inimigos

### Presentation Layer (depends on features)

1. Física de reação e morte (19) — depends on: Impacto
2. Placar de cor da região (44) — depends on: VFX, Iluminação por zona, Libertação
3. HUD de combate (50) — depends on: Câmera, Dano, Postura, Efeitos de estado, Chefes, Magia de combate, Atributos (por view models)
4. Menus (51) — depends on: Experiência e nível, Árvore, Grimórios, Classes, Inventário, Equipamento modular, Criação de magia, Missões, Bestiário (uma aba por sistema, à medida que cada um existir)
5. Áudio (52) — depends on: Controlador de animação, Dano (eventos genéricos)

### Polish Layer (depends on everything)

1. Bestiário (49) — depends on: Estado do mundo, IA de inimigos
2. Configurações e acessibilidade (53) — depends on: Input, HUD
3. Prólogo e tutorial (54) — depends on: Ataque corpo a corpo, Defesa, Loot
4. Menu principal (55) — depends on: Save/load, Bootstrap

> **Technical Director Note — TD-SYSTEM-BOUNDARY: CONCERNS (2026-12-24), ajustes A aplicados.** Aplicado no mapa: A1 sistema 58 (Atributos, modificadores e recursos) criado; A2 resolvido pela remoção do vigor; A3 o 15 é dono do pipeline de acerto, com 12 → 15 (pede **ADR crítico**); A4 locomoção por intenção de movimento e câmera por Transform alvo, desfazendo o ciclo 2 ↔ 3; A5 o 5 passa a ser "Frame data e arbitragem de ações", com a ferramenta num assembly só do Editor; A6 Bootstrap (59) na Fundação, só o visual do menu (55) no Polimento. **Para os GDDs (B):** B1 o 8 guarda só fatos do mundo, cada sistema persistente (28, 29, 30, 35, 36, 43, 45, 46, 49) registra no 9 uma seção salvável com versão própria, chaves de evento são IDs em dados (6) e nenhum leitor supõe ordem de escrita no mesmo frame; B2 43 e 48 ouvem eventos em vez de depender de 20/21 (aplicado ao 43); B3 o 36 expõe o contrato de equipamento atual e registra o padrão de esqueleto; B4 3, 12, 13 e 15 genéricos por ator, NavMesh por zona no 20; B5 o 48 em dois módulos (aplicado); B6 UI por view models, áudio por eventos genéricos (aplicado nas dependências); B7 dia/noite dinâmico impede luz pré-calculada e o URP 6.7 usa Surface Cache GI no lugar do Enlighten: spike de GI na RTX 4050 antes de qualquer extensão dinâmica do 11 (a 1ª versão usa luz fixa por zona).

---

## Recommended Design Order

| Order | System | Priority | Layer | Agent(s) | Est. Effort |
|-------|--------|----------|-------|----------|-------------|
| 1 | Bootstrap e estados de jogo (59) | MVP | Foundation | technical-director, engine-programmer | S |
| 2 | Banco de dados de conteúdo (6) | MVP | Foundation | systems-designer, engine-programmer | M |
| 3 | Controlador de animação (4) | MVP | Foundation | animation-specialist, gameplay-programmer | L |
| 4 | Câmera e lock-on (2) | MVP | Foundation | game-designer, gameplay-programmer | M |
| 5 | VFX e partículas (10) | MVP | Foundation | technical-artist | S |
| 6 | Frame data e arbitragem de ações (5) | MVP | Core | game-designer, gameplay-programmer, tools-programmer | L |
| 7 | Input e controlador do jogador (1) | MVP | Core | game-designer, ux-designer | S |
| 8 | Locomoção (3) | MVP | Core | game-designer, animation-specialist | M |
| 9 | Atributos, modificadores e recursos (58) | MVP | Core | systems-designer | M |
| 10 | Inventário (35) | MVP | Core | economy-designer | S |
| 11 | Dano e pipeline de acerto (15) | MVP | Core | systems-designer, game-designer | M |
| 12 | Debug e balanceamento (56) | MVP | Core | tools-programmer | S |
| 13 | Equipamento modular (36) | MVP | Feature | game-designer, technical-artist | L |
| 14 | Ataque corpo a corpo (12) | MVP | Feature | game-designer, animation-specialist | L |
| 15 | Defesa (13) | MVP | Feature | game-designer | M |
| 16 | Postura (16) | MVP | Feature | systems-designer | M |
| 17 | Impacto (18) | MVP | Feature | game-designer, technical-artist | S |
| 18 | IA de inimigos (20) | MVP | Feature | ai-programmer, game-designer | L |
| 19 | Chefes (21) | MVP | Feature | game-designer, ai-programmer | M |
| 20 | Loot (37) | MVP | Feature | economy-designer | S |
| 21 | HUD de combate (50) | MVP | Presentation | ux-designer, ui-programmer | M |
| 22 | Áudio (52) | MVP | Presentation | audio-director, sound-designer | S |
| 23 | Carregamento de zonas (7) | Vertical Slice | Foundation | technical-director, engine-programmer | M |
| 24 | Estado do mundo (8) | Vertical Slice | Core | systems-designer, technical-director | M |
| 25 | Save/load (9) | Vertical Slice | Core | engine-programmer | M |
| 26 | Morte e retorno (26) | Vertical Slice | Feature | game-designer | S |
| 27 | Interação e coleta (27) | Vertical Slice | Feature | game-designer | S |
| 28 | Magia de combate (22) | Vertical Slice | Feature | game-designer, systems-designer | L |
| 29 | Contramágica (23) | Vertical Slice | Feature | game-designer | M |
| 30 | Experiência e nível (28) | Vertical Slice | Feature | systems-designer | S |
| 31 | Diálogo em texto (47) | Vertical Slice | Feature | narrative-director, writer | M |
| 32 | Libertação (43) | Vertical Slice | Feature | game-designer, level-designer | L |
| 33 | Forja de alma (38), mínima | Vertical Slice | Feature | economy-designer | S |
| 34 | Missões (46) | Vertical Slice | Feature | narrative-director | M |
| 35 | Efeitos de estado (17) | Vertical Slice | Feature | systems-designer | M |
| 36 | Árvore por feitos (29) | Vertical Slice | Feature | systems-designer, game-designer | M |
| 37 | Classes (33) | Vertical Slice | Feature | game-designer | M |
| 38 | Iluminação por zona (11) | Vertical Slice | Core | technical-artist | S |
| 39 | Placar de cor da região (44) | Vertical Slice | Presentation | technical-artist, art-director | S |
| 40 | Menus (51) | Vertical Slice | Presentation | ux-designer, ui-programmer | M |
| 41 | Prólogo e tutorial (54) | Vertical Slice | Polish | game-designer, writer | M |
| 42 | Física de reação e morte (19) | Vertical Slice | Presentation | gameplay-programmer | S |
| 43 | Configurações e acessibilidade (53) | Vertical Slice | Polish | accessibility-specialist, ux-designer | M |
| 44 | Menu principal (55) | Vertical Slice | Polish | ux-designer | S |
| 45 | Tags de ambiente e reações (24) | Alpha | Feature | systems-designer | M |
| 46 | Invocações, runas e armadilhas (25) | Alpha | Feature | game-designer, ai-programmer | L |
| 47 | Maestria (30) | Alpha | Feature | systems-designer | M |
| 48 | Observação (31) | Alpha | Feature | game-designer | M |
| 49 | Grimórios, tomos e mestres (32) | Alpha | Feature | game-designer, writer | M |
| 50 | Conjuntos (39) | Alpha | Feature | economy-designer | S |
| 51 | Armas com memória (40) | Alpha | Feature | economy-designer, writer | M |
| 52 | Bestiário (49) | Alpha | Polish | game-designer, writer | S |
| 53 | Nêmesis (45), roteirizado | Alpha | Feature | game-designer, narrative-director | L |
| 54 | Exploração (48) | Alpha | Feature | level-designer, game-designer | L |
| 55 | Lâmina arcana e transformáveis (41) | Alpha | Feature | game-designer | M |
| 56 | Origens e raças (34) | Alpha | Feature | game-designer, world-builder | M |
| 57 | Criação de magia por gramática (42) | Alpha | Feature | systems-designer, game-designer, creative-director | L |
| 58 | Agarrões (57) | Full Vision | Feature | game-designer, animation-specialist | L |

> **Ordem de trabalho após o gate Concept → Systems Design (2026-12-24, CONCERNS aceitos):** escrever só os GDDs do MVP (ordens 1–22), com os ADRs críticos (pipeline de acerto do 15; Animancer/Playables/Mecanim para o 4 e o 5) logo depois dos GDDs de Fundação e Núcleo. Números de combate são provisórios até o Nível 0. Depois, `/prototype` do Nível 0 com REPORT.md (incluindo o teste do fluxo Meshy → armadura modular, art bible 8.A). Só com PROCEED vêm os GDDs do Vertical Slice; Alpha e Full Vision ficam para depois. Relatório: `production/gate-checks/2026-12-24-concept-to-systems-design.md`.

Sistemas independentes na mesma camada podem ser desenhados em paralelo. O 42 exige um protótipo isolado (Nível 1B) antes do GDD final. A Forja (38) é desenhada inteira no 1A e implementada em duas etapas (mínima no 1A, completa no Nível 1B).

---

## Circular Dependencies

- **Libertação (43) ↔ Nêmesis (45):** a libertação gera o Nêmesis, e o Nêmesis vem das fortalezas. Resolução: os dois se comunicam só por eventos gravados no Estado do mundo (8), sem chamada direta.
- **Missões (46) ↔ Libertação (43):** missões destravam libertações e libertações cumprem missões. Resolução: as duas leem e escrevem marcos no Estado do mundo (8).
- **Câmera (2) ↔ Locomoção (3)** (achado do TD): resolvido estruturalmente — a locomoção consome intenção de movimento e a câmera segue um Transform alvo.

---

## High-Risk Systems

| System | Risk Type | Risk Description | Mitigation |
|--------|-----------|-----------------|------------|
| Controlador de animação (4) e Frame data (5) | Technical | Animação de qualidade sem animador nem pacotes comprados; janelas e cancelamentos em volume | Pipeline Kimodo + Blender + Meshy já validado (STEP/KIMODO PASS); frame data no Inspector no MVP; ferramenta só se preciso |
| Dano e pipeline de acerto (15) | Technical | Contrato mais usado do combate; ordem errada vira bug sistêmico | ADR crítico antes do código; testes unitários da ordem dos estágios |
| Equipamento modular (36) | Technical / Production | Peças do Meshy precisam encaixar no mesmo esqueleto e entre si | Art bible 8.A: teste com 1 personagem antes de produzir em série; MVP com 1 peça |
| IA de inimigos (20) | Technical | Telegrafia justa, coordenação de grupo, NavMesh por zona | MVP com máquina de estados simples; coordenador no 1A |
| Criação de magia (42) | Design | Combinações sem graça ou quebradas; balanceamento difícil | Protótipo isolado (Nível 1B) antes do Nível 2; gramática determinística, começando em 2 elementos × 2 formas |
| Nêmesis (45) | Design / Scope | Variação e persistência caras; risco HIGH junto com mundo e save | Poucos generais escritos à mão; eventos via Estado do mundo |
| Iluminação por zona (11) — extensão dinâmica | Technical | Dia/noite dinâmico impede bake; Surface Cache GI no URP 6.7 | 1ª versão com luz fixa; spike de GI na RTX 4050 antes da extensão |
| Agarrões (57) | Technical / Production | Animação em par é o ponto mais frágil da cadeia Kimodo/Meshy | Full Vision; teste de animação em par antes do GDD |

---

## Progress Tracker

| Metric | Count |
|--------|-------|
| Total systems identified | 58 |
| Design docs started | 22 |
| Design docs reviewed | 22 |
| Design docs approved | 0 |
| MVP systems designed | 22/22 |
| Vertical Slice systems designed | 0/22 |

---

## Next Steps

- [x] Review and approve this systems enumeration (2026-12-24)
- [x] Design MVP-tier systems first (22/22, 2026-12-24)
- [x] Revisão individual dos 22 GDDs. [Pareceres e correções](reviews/README.md)
- [ ] Validar os cenários da [revisão global](gdd-cross-review-2026-12-24.md) e fechar a aprovação dos sistemas.
- [ ] Run `/gate-check technical-setup` when MVP systems are designed
- [ ] Validate the highest-risk systems with `/vertical-slice` before committing to Production
