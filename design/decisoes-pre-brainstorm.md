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
