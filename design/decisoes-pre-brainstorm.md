# Decisões pré-brainstorm

Decisões de Victor ao revisar a análise do Skyrim (`design/analise-skyrim/`), frente por frente. Entram no `/brainstorm` como fatos, não como perguntas.

## 1. Progressão (2026-12-21)

**Decidido:**
- **Sem regiões de nível fixo explícito.** Nível fixo engessa a gameplay.
- **O poder do mundo vem do equipamento.** A dificuldade de uma área é implícita: está no equipamento que os NPCs e inimigos dali usam. Um NPC com equipamento forte é uma luta difícil.
- **Só as skills de combate (armas e magia) evoluem por uso e dão progressão.** Nada de 18 skills.
- **Forja, alquimia e crafting saem do sistema de skills** (fonte de exploits, como no Skyrim). Viram outras mecânicas, a definir depois.

**Implicações para o brainstorm:**
- **Decidido:** os itens dos NPCs são os mesmos itens do jogador, com os mesmos atributos (lógica do Skyrim). O que o NPC veste e empunha é o que ele deixa cair ao morrer: "vejo a armadura, quero a armadura".
- O equipamento precisa mostrar força só pelo visual, para o jogador ler o perigo antes da luta.
- A curva de poder se apoia em equipamento + skills de combate, sem nível de mundo escondido.

## 2. Combate (2026-12-21)

**Decidido:**
- **Base do Skyrim:** mãos independentes (arma, escudo ou feitiço) e estamina como recurso central.
- **Peso e reação no estilo Sekiro:** esquiva com invencibilidade curta, parry/deflexão com janela de tempo, pausa de impacto (hit-stop), mira travada opcional e **barra de postura** nos inimigos. O ponto fraco do chefe quebra a postura mais rápido.
- **Referências de combate:** **Sekiro** (postura, deflexão) e **Phantom Blade Zero** (parecido com Sekiro, mais simples e fluido). Victor adorou as duas.
- **Tetos:** ataque furtivo limitado a 3 ou 4x; armadura com retorno decrescente.
- **Fora do primeiro protótipo:** câmeras de golpe final, combate direcional estilo Kingdom Come.
- **Armas iniciais:** uma mão, duas mãos, arco, escudo e magia.

**Tensão a resolver no brainstorm:** o combate do Sekiro é corpo a corpo. Arqueiro, mago e feiticeiro precisam do próprio jeito de "postura e deflexão" (ex.: magia que quebra postura à distância, esquiva com contra-ataque mágico) para não virarem builds de segunda classe.

## 3. Magia e aprendizado de skills (2026-12-21, em discussão)

**Decidido por Victor:**
- Gosta da **combinação de elementos**, mas a magia não se resume a elementos: também **invocação** e outras escolas.
- **Classes mágicas aprendem magias; classes marciais (espada, arco etc.) aprendem técnicas/skills.**
- **Nada de "chegou no nível X, desbloqueou a magia".** O aprendizado vem do mundo:
  - ver um NPC ou chefe usar a skill e aprender com ele (se for compatível com a classe);
  - grimórios específicos, tomos de feitiço e outras fontes raras;
  - raridades: comum, rara, exclusiva, **única de herói**; **armas com skills exclusivas**.
- **Perks na árvore influenciam o aprendizado** (aprender mais rápido, aprender de outras fontes).
- Continua havendo **nível e pontos de atributo** para distribuir e montar o personagem.
- O mundo precisa parecer **vivo**: as skills que os NPCs e chefes usam são as que o jogador pode ganhar.

**Proposta do Igris (a confirmar):** sistema "Aprender com o mundo", com 4 fontes e loadout limitado. Detalhes na conversa de 2026-12-21; referências: SaGa (lampejo), Blue Mage de Final Fantasy, Final Fantasy IX (skills de equipamento), Elden Ring (Cinzas de Guerra), Nioh (Soul Cores), Black Myth: Wukong (transformações de chefe), Dragon's Dogma 2 (mestres), Avowed (grimórios), Path of Exile (gemas).

**Atualização (2026-12-21), Victor:**
- O aprendizado pelo mundo vale para **todos os tipos de skill**, não só parry. Observar também ensina; o mago não dá parry em magia, precisa do próprio jeito de aprender.
- O mago deve poder **criar magias novas**: combinar elementos e aprender a skill resultante; observar fenômenos do mundo (ex.: gravidade) e replicá-los.
- **Alternativa segura**, se a criação não for viável: árvore de skills fixa + skills por grimórios e tomos.

**Proposta do Igris:** cada classe tem um verbo de aprender (guerreiro: parry/bloqueio; arqueiro: esquiva precisa e acerto em ponto fraco; mago: observar/analisar com proteção; feiticeiro: absorver a magia no corpo, arriscado). Mago cria magias por gramática Elemento + Forma + Modificador; os componentes se aprendem no mundo; a primeira vez que uma combinação é lançada vira "feitiço descoberto", recebe nome e vai para o grimório. Pesquisa em `pesquisa-criacao-de-magias.md`.

**Maestria das skills (2026-12-21, direção aceita na conversa):**
- Aprender: cada skill/magia vista no inimigo ganha uma barra de compreensão; defender bem (verbo da classe) enche rápido, apanhar enche devagar ou nada. Cheia + compatível com a classe = aprendida.
- Depois de aprendida, a skill sobe com o uso (lógica do Skyrim). Cada marco de maestria libera algo novo (variação, modificador, custo menor), não só dano. Uso em luta difícil rende mais; repetição em inimigo fraco rende cada vez menos; teto contra exploits. Vale também para feitiços criados pelo mago.
- Pesquisa de criação de magia (`pesquisa-criacao-de-magias.md`): gramática determinística (6 elementos, 5 formas, 8 modificadores, até 2 por feitiço), componentes com 4 estados (Desconhecido, Entrevisto, Compreendido, Dominado), montagem fora de combate, descoberta nomeada e salva. IA em tempo de execução só para nome e descrição, se tanto.

## 4. Inimigos e chefes (2026-12-21, em andamento)

**Proposta aceita em bloco:** perigo pelo equipamento; inimigos como professores de skills; no máximo 2 ou 3 atacantes ao mesmo tempo; golpes telegrafados; chefes com partes, fases e pontos fracos ligados aos elementos; IA em máquina de estados, chefes com controlador próprio.

**Decidido:**
1. **Ponto fraco do chefe: misto.** Na maioria dos chefes, o jogador descobre observando a luta. Nos chefes mais obscuros, o jogo dá uma pista (brilho, fala de NPC, texto de livro).
2. **Sem escalada em monstros gigantes por enquanto.** Fica para depois; o básico primeiro.
3. **Build de assassino completa existe**, mas o golpe furtivo sozinho não mata chefe por multiplicador quebrado: o assassino abre com 1 ou 2 ataques furtivos e depois enfrenta o chefe. Matar um chefe num golpe é possível quando merecido (postura quebrada, ponto fraco exposto, equipamento muito superior), não por exploit de furtividade. Inimigos comuns podem morrer em silêncio. **Aceito:** furtivo no chefe tira uma barra de vida (estilo golpe mortal do Sekiro); o assassino tem ferramentas para sumir no meio da luta (fumaça, sombra, distração), com limite de usos.
4. **Parry e esquiva também contra inimigos grandes e chefes**, como no Sekiro. Alguns golpes "perigosos" (agarrão, varrida, estocada) não aceitam parry e exigem esquiva, pulo ou contra-ataque específico, com aviso visual claro.
5. **Eventos aleatórios únicos no mundo aberto** (estilo Red Dead Redemption e Crimson Desert): acontecem ou não enquanto o jogador explora, sem garantia por área; cada um acontece uma vez só. Variados: monstro forte, alguém pedindo ajuda, NPC novo, loja nova ou secreta etc. Não é regra fixa do loop, é tempero da exploração. *(sugestão do Igris: um "baralho" de eventos por região, sorteados sem repetição, com condições como hora do dia, clima e progresso)*

**Frente 4 concluída.**

## 5. Itens, crafting e economia (2026-12-21, em andamento)

**Proposta apresentada:** crafting por materiais e receitas (sem skill), bônus somados com teto, 4 tiers de material que mudam o jogo, runas elementais (desmontar ensina), tipos de dano (corte, perfuração, impacto, elemento), 3 estações (forja, runas, alquimia com 6 a 8 poções fixas), ouro com destinos recorrentes, 10 a 15 artefatos únicos.

**Decidido:**
1. **Sem durabilidade nem reparo.** Equipamento é eterno. (O reparo sai da lista de destinos do ouro.)
2. **Sem limite de peso no inventário.** *(implicação: sem peso, o jogador saqueia tudo; para o ouro não explodir, menos loot lixo e itens comuns valendo pouco na venda; o inventário precisa de filtros e busca bons)*
3. **Loot 100% desenhado à mão.** Cada item tem atributos fixos e identidade: espada de ferro é espada de ferro (não vira overpower por upgrade nem encantamento), e itens lendários são únicos, com nome, atributos altos próprios e skill exclusiva. Nada de afixos aleatórios nem "+10 dá o mesmo atributo". Cada região define o equipamento dos seus inimigos; masmorras terminam com equipamento lendário ou único. Cada item conquistado é uma conquista do jogador.
   *(a revisar: a melhoria na forja, se existir, é pequena e com teto, sem mudar a identidade do item; a forja serve mais para criar itens de receita com atributos fixos)*
4. **Builds OP são desejadas (princípio central, 2026-12-21).** Nada de balancear capando o poder do personagem. Montar a build perfeita, casando equipamento, skills da árvore, atributos e elementos, e ficar muito forte por ter sabido montá-la é a diversão de um single player. Equipamento lendário precisa ter efeito forte que dá vantagem real. A proporção equipamento × skills não é uma conta fixa.
   **Linha que separa (confirmada por Victor):** poder **conquistado** (sinergia que o jogador descobriu e montou) não tem teto; o que se evita é poder **de graça**: loops que geram poder sem escolha (ex.: ciclo alquimia → encantamento → forja infinito) e um único truque básico que vence tudo sem build (ex.: furtivo x30 para qualquer um).
   **Revisão das decisões anteriores:** os "tetos" do combate (furtivo 3–4x, armadura com retorno decrescente) e os "bônus somados com teto" do crafting passam a valer só para o **básico, sem build**. Com a build certa (perks, itens, skills), os multiplicadores podem ir muito além.

**Frente 5 concluída.**

## 6. Mundo e masmorras (2026-12-21, em andamento)

**Proposta apresentada:** região densa (1 cidade-hub, várias masmorras com regra elemental própria, chefes, lugares médios e pequenos, marcos altos), masmorras terminando em equipamento lendário/único, eventos aleatórios nos espaços entre lugares, masmorras em kit modular.

**Decidido:**
1. **Marcadores como no Skyrim** (lugares e missões marcados no mapa e na bússola).
2. **Mundo aberto 3D de verdade, estilo Skyrim / Elden Ring, com viagem rápida.** Não é mapa pequeno: o protótipo começa com uma região, e o jogo cresce região por região.
3. **Regiões com trava de progresso:** só se avança para a próxima região depois de cumprir um objetivo na atual (conquistar uma masmorra, matar um chefe específico, fazer uma missão ou achar um item). A transição entre regiões é pelo próprio mundo aberto, sem tela de fase.
4. **Cada região tem vários chefes, várias masmorras e várias missões.** O jogo se expande por regiões.
5. **Primeira região: Strada** (grafia confirmada: S-T-R-A-D-A)..
6. **Viagem rápida por totens** (estilo Elden Ring / Dark Souls): só entre totens em pontos específicos de cada região, ativados ao serem descobertos.
   - **Totens revelam o mapa:** ativar um totem tira a névoa do mapa-múndi naquela área e revela os pontos de interesse ao redor (missões, NPCs pedindo ajuda, marcos, colecionáveis). Estilo torres de Ubisoft / Breath of the Wild. **Aceito:** eventos aleatórios e alguns segredos ficam fora da revelação, para ainda haver descoberta a pé.
7. **Só a pé por enquanto:** sem montaria e sem voo (Victor cogitou voo com asas/equipamento e descartou por ora). Totens cuidam do deslocamento.
8. **Masmorras únicas, com história própria, guiadas pelo chefe e pelo tema da masmorra.** O elemento pode aparecer quando a história pede, mas não é obrigatório nem fixo. A identidade vem da história e do chefe.

**Frente 6 concluída.**

## 7. Narrativa e protagonista (2026-12-21, em andamento)

**Proposta apresentada:** protagonista meio-termo (aparência e build livres, motivação e personalidade escritas, falas em texto sem dublagem), facções com exclusividade parcial, 5 a 8 grandes decisões por região com efeito visível, missões escritas à mão.

**Decidido:**
1. **Três origens (backgrounds) à escolha do jogador**, para começar no mundo: **O Forjador de Ruínas**, **O Mensageiro sem Selo** e **A Dívida da Brasa** (ver `analise-skyrim/07-narrativa-protagonista.md`). No começo, histórias mais simples; aprofundadas à mão com o tempo.
2. **Criação de personagem:** sexo, aparência e raça. Raças com afinidade por certas classes/estilos (como elfos e magia/arco no Skyrim), com raças originais.

**Proposta do Igris (aceita por Victor):**
- Origens no modelo de Cyberpunk 2077 / Dragon Age Origins: cada uma tem um prólogo curto próprio, um bônus inicial, falas e reações exclusivas e um fio de missão pessoal; todas convergem para a Strada e o mundo é o mesmo.
- Raças: desenhar agora (dados e bônus), mas o protótipo usa só humanos, porque cada raça custa modelo, animação e equipamento ajustado. Bônus de raça como peça de build (sinergia), sem prender classe.
   - **Refinado por Victor:** as raças entram já com a parte mecânica (atributos, status, afinidades, interferência na build), usando o modelo humano como provisório; os modelos visuais de cada raça vêm depois.
3. **Sem companheiros:** o protagonista anda sozinho (nada de seguidores estilo Skyrim nem grupo estilo Baldur's Gate 3).
4. **As ações do jogador transformam a região:** escolhas e conquistas mudam o mapa, a história e a evolução de cidades, vilas e regiões.
5. **Laço de libertação:** postos avançados, vilas e cidades tomados por bandidos (ou outros inimigos). Libertar um lugar libera missões, NPCs, equipamentos e serviços novos, e a vila evolui visivelmente. Pilar do loop de exploração, ao lado das masmorras.
   *(facções com exclusividade parcial: não discutido diretamente; segue a proposta até o brainstorm)*

**Frente 7 concluída.**

## 8. Interface e controles (2026-12-21, em andamento)

**Proposta apresentada:** HUD do Skyrim (barras que somem, bússola com marcadores, ícone além de cor), inventário moderno (filtros, busca, ordenação, comparação), roda radial em câmera lenta no lugar de favoritos que pausam, mãos independentes nos cliques/gatilhos, combate legível (telegrafia, aviso de golpe perigoso, hit-stop, números opcionais), mira travada opcional e mira livre para arco/magia, elementos por teclas 1–5 segurando a mão de magia.

**Decidido:**
1. **Só terceira pessoa.**
2. **Combate mais frenético, um pouco hack and slash:** o ritmo puxa para Phantom Blade Zero (combos rápidos e fluidos) sobre a base Sekiro (parry, esquiva, postura). Atualiza a frente 2. *(implicação: cadeias de combo por arma, cancelamento de animação em esquiva/parry, e o limite de atacantes simultâneos pode subir com inimigos fracos em grupo)*
3. **Roda radial para trocar no meio da luta** (estilo Crimson Desert), com o tempo desacelerado: alterna armas, cajados, feitiços e magias equipados.
4. **Acessibilidade básica desde o começo:** teclas totalmente reconfiguráveis, legendas e opção de daltonismo (ícone além de cor). O resto (dificuldade, tempo de parry, texto, tremor de câmera) entra aos poucos.

**Frente 8 concluída. Revisão das 8 frentes concluída em 2026-12-21; próximo passo: /brainstorm.**
