# Análise de Skyrim — 01. Progressão do Personagem

> Frente: atributos, skills, nível, perks, pedras de signo, treinadores, livros, escalonamento.
> Objetivo: extrair MECÂNICAS de gênero para "Realm of Steel and Sorcery". Nada do mundo/IP do Skyrim.
> Os números abaixo vêm de memória (versão 1.9+ / Special Edition); valores exatos podem variar por patch e devem ser conferidos antes de virar referência cravada.

---

## 1. Como funciona

### 1.1 Atributos
- Três barras: **Vida**, **Magia** (Magicka) e **Estamina**. Todas começam em **100** (raças dão pequenos bônus).
- Não existem Força/Inteligência/etc. A "força" do personagem vem das skills e dos perks; os atributos são só reservatórios.
- A cada **subida de nível** o jogador escolhe UM atributo: **+10** em Vida, Magia ou Estamina. Mais **1 ponto de perk**.
- Estamina move ataque pesado, corrida, bloqueio; Magia paga feitiços; Vida é a "sobrevivência".
- Recuperação: regeneração passiva (ex.: Estamina rápida, Magia lenta); poções e feitiços aceleram. Perks e itens modificam regeneração.

### 1.2 As 18 skills e os 3 grupos
| Grupo | Skills |
|---|---|
| Combate | Uma Mão, Duas Mãos, Arquearia, Bloqueio, Forja (Smithing), Armadura Pesada |
| Magia | Alteração, Conjuração, Destruição, Ilusão, Restauração, Encantamento |
| Furtividade | Furtividade (Sneak), Arrombamento, Furto (Pickpocket), Armadura Leve, Oratória (Speech), Alquimia |

- Faixa de **0 a 100**. A maioria dos personagens começa por volta de **15** nas skills (raça/escolha dá +5 a +10 em algumas).
- Há skills "de combate direto" (armas, magia ofensiva) e skills "de suporte/economia" (Forja, Alquimia, Encantamento, Oratória). As últimas também contam para o nível.

### 1.3 Subida por uso
- Cada skill acumula XP de skill **ao ser usada**. Ao encher a barra, a skill sobe +1.
- Ganho por ação (resumo, não exaustivo):
  - Armas: por golpe que acerta (proporcional ao dano causado, em geral).
  - Arquearia: por flecha que acerta.
  - Bloqueio: por dano absorvido ao bloquear.
  - Armadura Pesada/Leve: por dano recebido vestindo aquela armadura.
  - Magias (Destruição, Restauração, etc.): por Magia gasta / efeito aplicado.
  - Furtividade: por tempo/ação agachado e não detectado; Arrombamento: por fechadura tentada/aberta; Furto: por valor roubado.
  - Forja/Alquimia/Encantamento: por item melhorado/criado/encantado, proporcional ao valor.
  - Oratória: por barganha/persuasão com sucesso.
- **Curva**: o XP exigido para a próxima subida cresce de forma **superlinear** (na ordem de nível^~1,95 vezes um multiplicador por skill). Subir de 15 para 30 é rápido; de 80 para 100 é muito lento se feito só "naturalmente".
- Cada skill tem multiplicadores próprios (quanto XP cada ação rende e quanto custa subir), o que cria velocidades diferentes entre skills.

### 1.4 Nível do personagem derivado das skills
- O nível **não** vem de matar monstros. Cada subida de skill dá XP de personagem **aproximadamente igual ao novo nível da skill** (skill 40 → 41 rende ~41 de XP de nível).
- XP necessário para o nível N: aproximadamente **25·N + 75** (nível 1→2: 100 XP; cresce linearmente).
- Efeito: subir skills altas rende mais XP que skills baixas, e todas as skills contam igualmente — inclusive Alquimia ou Oratória.
- Nível máximo "natural" ≈ **81** (todas as 18 skills em 100). Com a mecânica de skill lendária, o teto de nível deixa de existir na prática.

### 1.5 Pontos de perk e árvores
- **1 ponto por subida de nível** (~80 pontos até o nível 81) + alguns poucos de quests/livros.
- Cada skill tem sua **árvore de perks** (algo em torno de **~250 perks** no total no jogo base; árvores de 10 a 15+ nós).
- Estrutura: uma árvore tem uma "raiz" (perk de nível baixo) e ramos que exigem **nível mínimo da skill** (ex.: 0, 20, 40, 60, 80, 100) e **perk anterior**. Muitos perks têm até 3–5 ranks (ex.: +20% dano por rank).
- Perks "nó-chave": os de topo (skill 100 ou 90), que mudam o jeito de jogar (efeitos de execução, dupla conjuração, ataque furtivo letal, etc.), além de perks de Forja/Alquimia/Encantamento que alimentam a economia do personagem.
- Perks são **gastos livremente** nas árvores desbloqueadas (sem "classe" que restrinja). Há respec apenas por mods ou por eventos raros, no vanilla.

### 1.6 Skill lendária / reset
- Ao chegar a 100, a skill pode ser tornada **Lendária**: volta ao nível **~15**, o jogador **recupera os pontos de perk gastos** naquela árvore (um bônus de reset sob a regra do patch) e pode subir de novo.
- Dá longevidade ao fim da progressão e permite "rebuild" parcial. Ao subir de novo, o nível do personagem continua a subir.

### 1.7 Pedras de signo (Standing Stones)
- **13 pedras** espalhadas pelo mapa; o jogador só tem **uma ativa por vez** (trocar = ir a outra pedra).
- Três pedras de **grupo** (Guerreiro, Mago, Ladino): **+20% de velocidade de aprendizado** nas skills do grupo.
- Três "guardiãs" (cada uma ligada a um grupo) com poder ativo diário ou passivo; as demais dão bônus pontuais (regeneração, carga de peso, imunidade, magia diária, etc.).
- Efeito: escolha **reversível**, mas custa exploração; é um sistema de "build na estrada".

### 1.8 Treinadores e livros de skill
- **Treinadores**: NPCs que sobem a skill em **+1 por sessão** por ouro. Limite: **5 treinos por nível de personagem**. Custo cresce com o nível da skill. Cada treinador só leva até um teto (Novato, Adepto, Perito, Mestre; a skill máxima treinável vai até ~90).
- **Livros de skill**: itens encontrados no mundo; ao ler, **+1 nível** na skill (uma vez por exemplar). Várias cópias por skill espalhadas (uma dúzia de títulos por skill, aprox.).
- Treino e livros também **elevam o nível do personagem** (pois contam como subida de skill), o que cria atalhos para nível.

### 1.9 Ausência de classe
- No início escolhe-se raça (bônus iniciais), mas **não há classe**. Qualquer personagem pode ficar mestre de tudo, dado tempo.
- A "classe" é emergente: o que o jogador **usa** define o que cresce.

### 1.10 Escalonamento de nível (level scaling)
- Inimigos e loot escalam com o **nível do jogador**, mas com **faixas** (nível mínimo e máximo por criatura/zona), e listas de loot que "destravam" itens em marcos de nível.
- Dificuldade (Novato…Lendário) multiplica dano dado/recebido, em separado.
- Resultado: o mundo se adapta, mas não completamente; há masmorras que "congelam" no nível em que você as limpou primeiro (varia por masmorra).

---

## 2. Por que funciona

- **"Você é o que faz"**: a progressão responde ao comportamento, não a um menu. Usar espada → fica melhor de espada. Dá agência sem planilha e uma sensação de **crescimento orgânico**, consistente com a fantasia de "viver o mundo".
- **Feedback frequente**: ouvir o som e ver "Skill aumentada" no meio da ação é um ciclo curto de recompensa. Subir nível é a soma de várias micro-vitórias.
- **Liberdade de build**: sem classe, o jogador experimenta sem "estragar o personagem". Ideal para arquetipos híbridos (mago de espada, arqueiro furtivo). Atende ao pilar "armas e magia em pé de igualdade".
- **Pontos de perk têm peso**: poucos pontos, nós visualmente satisfatórios (constelações) e perks que mudam o jogo, não só números. Escolher um perk é uma pequena decisão de identidade.
- **Atributos simples**: só 3 barras, mais fáceis de entender e de balancear; a decisão +10 por nível é rápida e legível.
- **Fluxo de camadas**: atributo (curto prazo), skill (médio), perks (identidade), pedra (ajuste), lendária (longo prazo). Há sempre algo a mirar.
- **Escalonamento leve** mantém a maior parte do mundo "jogável" em qualquer ordem, apoiando a exploração livre.

---

## 3. Problemas conhecidos

- **Nível sem relação com combate**: pode-se chegar ao nível 30 só fazendo Alquimia/Forja/Oratória e depois enfrentar inimigos com nível alto sem ter treinado combate ("armadilha de nível" / level-up trap). Críticos e a comunidade citam muito.
- **Exploits de skill**: forjar adagas de ferro em série, poção-loop de Alquimia/Encantamento, spam de Arrombamento, ficar agachado em loop, dar golpes em aliado/NPC amigável. Quebra a intenção de "subir pelo uso".
- **Skills de crescimento muito desigual**: Bloqueio, Armadura Pesada e Arquearia sobem devagar; Forja e Alquimia sobem rápido. Isso cria sensação de injustiça entre arquétipos.
- **Escalonamento inconsistente**: inimigos e loot escalam, mas o jogador "lendário" pode ser one-shotted por dragões em nível baixo e esmagar tudo em nível alto; a curva de poder real é dominada por Forja + Encantamento + Alquimia (build "quebrado" sem custo).
- **Equilíbrio de atributos**: Vida costuma ser a escolha mais segura; Magia e Estamina sofrem para competir. Resulta em decisão pouco interessante para muitos.
- **Perks "estatísticos"**: muitos nós são só "+X% dano" (rank 1/2/3), sem mudar o jogo; árvores com buracos de utilidade (ex.: Bloqueio, Arquearia no vanilla) e skills de suporte que parecem obrigatórias para o poder.
- **Fim de jogo vazio**: após nível ~50 o jogador já tem tudo; a lendária é opcional, repetitiva e dá retorno baixo.
- **Falta de respec** no vanilla: erro na escolha de perk custa horas.
- **Mods populares que corrigem** (conceitos): *Ordinator* e *Vokrii* (reescrevem árvores de perks com nós mais interessantes), *Requiem* (reformulação total de progressão e dificuldade), *Experience* (XP de nível por combate/quests em vez de só skills), mods de rebalance de velocidade de skill, e mods que removem/limitam exploits de Forja/Alquimia. Isso indica a direção da comunidade: mais **significado** nos perks, mais **coerência** entre nível e combate.

---

## 4. Lições para Realm of Steel and Sorcery

### 4.1 MANTER
- **Subida por uso** como espinha dorsal: skills sobem fazendo a coisa. Implementação simples: um evento "ação → XP_skill" por skill e uma curva única.
- **Sem classe** e **atributos curtos (Vida/Magia/Estamina)** com **escolha por nível**. Baixo custo de UI e de balanceamento para dev solo.
- **Perks como identidade**, não só números. Poucas árvores bem feitas > muitas árvores enchidas.
- **Pedras de signo como "escolha de rota"** (um ativo por vez) — barato de implementar (um buff global) e vira recompensa de exploração nas "poucas regiões densas".
- **Livros e treinadores** como alternativas: livros no mundo (recompensa de exploração), treinadores como "sumidouro de ouro" com limite por nível.

### 4.2 MELHORAR
- **Menos skills, mais coesas**. 18 é muito para um solo dev. Sugestão de partida: **~10–12 skills** em **3 grupos** (Combate, Magia, Utilidade). Ex.: Uma Mão, Duas Mãos, Arco, Bloqueio, Armadura, Furtividade; e magia por **elementos** (alinhado à ideia aprovada de "magia por combinação"): uma skill por elemento OU uma skill "Conjurar" + níveis de elemento. Cortar Forja/Alquimia/Encantamento como skills separadas (fonte de exploit) ou fundi-las em uma só "Ofício".
- **Nível ligado ao combate**: evitar a armadilha de nível. Opções: só **skills de combate/magia** dão XP de nível; skills de utilidade dão XP de ofício sem subir o nível. Ou ponderar: peso 1,0 para combate/magia, 0,25 para o resto.
- **Anti-exploit desde o início**: XP de skill proporcional ao **valor real** da ação (dano efetivo em inimigo hostil, custo real de magia que acerta), com **rendimento decrescente** (cooldown ou saturação por alvo/receita). Dano em inimigos "treino" não rende.
- **Velocidade de skills equilibrada**: definir um "tempo-alvo" por skill (ex.: ~X minutos de uso ativo de 15→50) e ajustar o multiplicador por skill para igualar. Registrar em dados externos (tabela), nunca hardcoded (regra do projeto).
- **Perks com ranks e variedade**: no mínimo 1/3 dos perks devem alterar comportamento (nova ação, nova combinação), não só %.
- **Respec parcial**: um altar/NPC que devolve pontos por ouro. Barato e remove medo de errar.
- **Pontos fracos de chefe** (ideia aprovada): perks que dialogam com isso (ex.: perk de arco "revela ponto fraco", perk elemental "rompe resistência") ligam progressão ao design de chefes.
- **Tela de perks simples** (lista/constelação) — UI barata no Unity 6 (UI Toolkit).

### 4.3 EVITAR
- **Escalonamento total**. Preferir **zonas com nível fixo** ("poucas regiões densas") + um pouco de escala em chefes. Dá sensação de poder real e de mundo com perigos legíveis; muito mais simples de balancear.
- **Dezenas de skills e centenas de perks** com pouca diferença. Escopo solo: **~60–100 perks totais**, cada um testado.
- **Atributo trivial**. Se mantiver 3 barras, dar a cada uma papel claro (ex.: Estamina limita esquiva e ataque pesado; Magia limita mix de elementos) para a escolha por nível ter peso.
- **Skill lendária infinita**. Em vez disso, um "segundo círculo" opcional (mais um nível-teto por skill) ou reaproveitar perks por respec; menos código.
- **Pedras/treinadores demais**. 6–8 pedras e 1 treinador por região já bastam.

### 4.4 Esboço de números iniciais (para tuning, não decisão)
| Parâmetro | Proposta inicial | Observação |
|---|---|---|
| Skills | 10–12 | em 3 grupos |
| Skill máx. | 100 | curva ~ nível^1,8 |
| Nível máx. | 40–50 | com skills de combate/magia contando |
| Pontos de perk | 1 por nível (+ extras de chefe) | ~50 totais |
| Atributo por nível | +10 em uma barra | ou +5 em duas |
| Pedras | 6–8 | um buff ativo |
| Treino | 3 por nível | teto = Perito |

---

## 5. Perguntas de design para o dono decidir

1. **O nível do personagem sobe por quê?** (a) igual ao Skyrim: soma de todas as skills; (b) só skills de combate e magia; (c) skills + XP de quests/chefes (estilo mod Experience). Isso decide se existe "armadilha de nível" e como o mundo escala.
2. **Quantas skills e quais?** Magia por combinação de elementos vira UMA skill (ex.: "Arcano") ou uma skill por elemento? Forja/Alquimia/Encantamento entram como skills, como sistema separado de ofício, ou ficam de fora do escopo?
3. **Escalonamento**: o mundo escala com o nível (como Skyrim), tem níveis fixos por região (estilo "souls/Gothic") ou híbrido (regiões fixas, chefes ajustáveis)? Isso afeta a promessa de "liberdade total de exploração".
4. **Perks**: quer árvores grandes com muitos números (fácil, baixo impacto) ou poucas árvores com perks que mudam o jogo (mais trabalho de design, mais identidade)? E quer **respec** livre, pago ou nenhum?
5. **Fim da progressão**: nível teto fixo e jogo termina na plenitude do personagem, ou existe um sistema pós-teto (skill lendária, prestígio, segundo círculo)? Para um projeto hobby solo, o teto fixo reduz o escopo, mas a escolha é sua.
