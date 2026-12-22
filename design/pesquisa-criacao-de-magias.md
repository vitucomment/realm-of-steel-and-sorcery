# Pesquisa: criação de magias pelo jogador (inspiração para o mago)

Projeto: Realm of Steel and Sorcery (Unity 6, RPG de ação single player, dev solo). Data da pesquisa: 2026-12-21.
Método: buscas na web (trechos de resultados; poucas páginas foram abertas na íntegra). O que não tem fonte está marcado "(não confirmado)".

## Resumo

- Sistemas de criação de magia bem-sucedidos usam poucos componentes (elementos, formas, modificadores) com regras claras de combinação, e não texto livre.
- Os exemplos mais citados (Magicka, Noita, Two Worlds II, Magicraft) têm o mesmo problema: ótimos para quem estuda, confusos para quem chega, e o jogador converge para poucas combinações dominantes.
- LLM em tempo de execução existe em protótipos e artigos (Latent Space, SpellForger, Infinite Craft), mas todos limitam a IA a escolher parâmetros dentro de um esquema fixo; o efeito real sempre vive no código.
- Para um dev solo, a gramática determinística (Elemento + Forma + Modificador) com custo calculado por fórmula é viável; LLM só como extra opcional e offline-first (nomes e descrições).
- A ideia do dono (aprender componentes no mundo, "descobrir" feitiços) é a parte inovadora: a descoberta vira progressão, em vez de nível ou ficha de magia fixa.

## Tabela comparativa

| Jogo/projeto | Como cria magia | O que funciona | Problema |
|---|---|---|---|
| Magicka 1/2 | Fila de até 5 elementos (8 no 1, com elementos combinados no 2); a combinação define tipo (projétil, feixe, área) e efeito; elementos opostos se cancelam. Existem "Magicks" fixas por receita. | Expressivo e cômico; improvisação em tempo real; sinergias com ambiente (molhado + raio). | Entrada de comandos complicada; "controles complicados atrasam o sistema criativo" (PC Gamer, preview de Magicka 2). Poucas combinações dominam. |
| Noita | Varinha com slots em ordem; cartas de projétil, modificadores e multicast; funciona como deck de cartas (Divide By copia a próxima). | Profundidade enorme; combinações emergentes e quebradas viram a graça. | GameSpot: explica mal o sistema, aprendizado lento. Comunidade criou simulador externo porque o jogo dá pouco feedback. Sem postmortem de balanceamento achado (não confirmado). |
| Two Worlds II | Cartas de efeito + portadora (carrier: Altar, Enchant, Ricochet, Spray...) + modificadores, montadas num amuleto. Habilidades limitam quantas cartas de cada tipo. | Recompensa de colecionar cartas; limite por habilidade amarra a criação à build. Guinness cita 993.654 combinações. | Muitas cartas para pouco uso real; modificadores empilhados explodem o custo de mana. Número do Guinness não é análise de balanceamento. |
| Arx Fatalis | Desenhar runas com o mouse em sequência. | Imersão e ritual físico. | Não encontrei fonte na pesquisa (não confirmado); risco de ser trabalhoso em combate. |
| Morrowind/Oblivion spellmaking | Escolher efeitos de uma lista, magnitude, duração, área; custo calculado por fórmula. | Fórmula de custo transparente; o jogador cria builds. | Combinações quebradas bem conhecidas (não confirmado nas fontes desta pesquisa; conhecimento geral). Oblivion simplificou a criação. |
| Magicraft | Varinha com slots; magias e modificadores disparam da esquerda para a direita. | Rápido de entender; build a cada partida. | Roguelike curto, difícil transpor para RPG com progressão longa. |
| Spellmasons / Magecraft | Turno a turno; combinar magias ou refinar cartas de magia. | Descoberta por combinação; leitura clara. | Fora do gênero de ação (não avaliado em profundidade). |
| Ars Nouveau (mod Minecraft) | Glifos encadeados: forma + efeito + aprimoramento. | Gramática clara de "forma, efeito, aumentador" (conhecimento geral, não confirmado em fonte desta pesquisa). | Custo de mana cresce rápido; busca não retornou fonte. |
| Spellbreak, Wizard of Legend, Lichdom, Divinity/Dragon Age | Não retornaram fontes na pesquisa. Wizard of Legend e Spellbreak usam magias pré-prontas e combinação de elementos; Lichdom permitia compor magias com "slots" (tudo não confirmado). | - | - |
| Zelda BotW/TotK (Ultrahand, Fuse) | Física e regras sistêmicas; o jogador combina objetos. Não é magia, mas é "criação" por sistema. | Nintendo: "em vez de criar algo divertido, crie um sistema que faça coisas divertidas acontecerem". | Takayama (GDC 2024): objetos sem física, combinados com alta liberdade, causavam problemas diários; a equipe se apoiou na experiência de BotW (design "multiplicativo": elementos que afetam elementos). Custo de QA altíssimo. |
| Infinite Craft (Neal Agarwal, 2024) | Combina dois elementos e um LLM (Llama 2, hospedado na Together AI) gera o resultado; resultado cacheado e consistente para todos; rótulo "First Discovery". | Descoberta viciante; zero conteúdo escrito à mão. | Não é infinito de fato; carga enorme (cerca de 1.000 itens/s); filtro de conteúdo necessário; resultados incoerentes às vezes. Itens não têm efeito mecânico. |
| Latent Space / "Real-Time World Crafting" (EMNLP 2025) | Jogador descreve o feitiço em texto; o LLM traduz para uma DSL restrita que configura um ECS em tempo de execução. | Sandbox do LLM: a saída é só dados dentro de um esquema; modelos maiores captam melhor a intenção; few-shot necessário para scripts complexos. | Não determinismo dentro de motor determinístico; custo/latência do modelo (não confirmado em números). |
| SpellForger (SBGames 2025, Unity) | Modelo BERT supervisionado mapeia a descrição do jogador para prefabs e parâmetros. | Balanceamento por clamp: saída limitada a faixas pré-definidas com interpolação linear; designer mantém o controle. BERT escolhido pela velocidade. | Escopo limitado a protótipo acadêmico. |
| Xu et al., PCG Workshop 2026 | Arranjo espacial de células vira dados de habilidade via modelo local aberto atuando como "compilador semântico", com esquema de 11 tipos de ação. | Modelo local, sem custo por chamada. | Só li o resumo da busca (não confirmado nos detalhes). |
| AI Spellcraft (MONO, ago/2025) | Monta feitiços de 4 kanjis; IA avalia dano e efeito. | Usa vocabulário finito (kanji) como gramática. | Detalhes de balanceamento não confirmados. |
| Wizard Cats | Feitiços criados por runas; desenvolvedor diz que IA gera o código dos feitiços; dependeria de servidor (relato de fórum). | Mostra o caminho "runas + IA gera código". | Dependência de servidor; fonte fraca (não confirmado). |

## IA/LLM em tempo de execução: viabilidade para dev solo

O que a literatura e os projetos mostram:

- **O LLM não cria efeitos novos, ele escolhe e parametriza efeitos que já existem.** Latent Space e SpellForger fazem exatamente isso: DSL ou prefab fixo + parâmetros. Isso é o oposto de "criar uma magia que não existe no código".
- **Balanceamento** é feito por restrição, não por julgamento do modelo: esquema fechado, clamp de faixas, interpolação linear (SpellForger) e, em alguns trabalhos, um LLM como juiz (não confirmado em detalhe). Nenhuma fonte tratou balanceamento como problema resolvido.
- **Consistência e cache:** Infinite Craft guarda o resultado de cada par, para todos os jogadores. Em single player, isso vira um arquivo de save com o dicionário de combinações já descobertas.
- **Custo e latência:** API em nuvem custa por jogador e exige internet; modelo local exige GPU decente (City of Spells avisa disso). Para um jogo single player no Unity 6, inferência local de um modelo pequeno é possível, mas aumenta tamanho do build e requisitos (não confirmado em números).
- **Risco de conteúdo:** filtros de ofensividade (Infinite Craft) e controvérsia de uso de IA em jogos na Steam (PC Gamer reportou reação negativa a "um toque de IA"); a Steam exige declaração de IA generativa.
- **Vibe coding:** não achei projeto relevante de "vibe coding" que gere magias em runtime com resultados documentados (não confirmado). O uso realista de IA para dev solo é em tempo de desenvolvimento: gerar variações de dados, nomes, descrições, ícones e testes, revisados por humano.

Veredito: LLM em runtime para criar efeitos novos não é viável nem desejável para o escopo solo. Viável: (a) nome e descrição do feitiço descoberto gerados offline por tabela (templates) ou, opcionalmente, por modelo pequeno; (b) ferramenta de editor com IA para propor combinações a revisar.

## Padrões de design que funcionam

1. **Gramática pequena e legível:** 3 a 4 slots de tipos diferentes (elemento, forma, modificador) são melhores que uma fila livre. Magicka e Ars Nouveau seguem esse espírito.
2. **Tipos de cartão com papéis claros** (Two Worlds II: efeito, portadora, modificador) evitam combinações sem sentido.
3. **Limites ligados à progressão:** Two Worlds II limita cartas por habilidade; aqui, o limite viria da maestria do elemento e do grimório.
4. **Fórmula de custo transparente** (Morrowind/Oblivion), para o jogador entender o preço de cada escolha.
5. **Resultado consistente e cacheado** (Infinite Craft): mesma entrada, mesmo feitiço.
6. **Interações com o mundo** (Magicka, BotW): elemento reage ao ambiente (molhado + raio), o que dá profundidade sem aumentar o número de componentes.
7. **Descoberta nomeada** ("First Discovery" no Infinite Craft): celebrar o momento de descobrir.
8. **Feedback no jogo:** Noita mostra que, sem simulador/preview, a comunidade constrói o próprio. Incluir pré-visualização do feitiço e estimativa de dano/custo.
9. **Sistema, não conteúdo:** "crie um sistema que faça coisas divertidas acontecerem" (Dohta, Nintendo).

## Armadilhas

- **Combinações inúteis:** se N elementos x M formas x K modificadores, a maioria é lixo ou clones. Reduzir por regras de compatibilidade e pré-definir "receitas boas".
- **Combinações quebradas:** um ciclo de custo zero com dano alto domina o jogo (padrão dos spellmakers antigos, conhecimento geral). Teto de dano por mana e limite de multiplicadores.
- **Explosão de QA:** cada nova combinação multiplica interações (TotK: "caos" no desenvolvimento). Manter componentes poucos e testar automaticamente todos os pares.
- **Custo de produção de VFX/SFX/animação:** 6 elementos x 5 formas = 30 efeitos visuais distintos. Reaproveitar formas com troca de material/cor/partícula por elemento.
- **Entrada complicada em ação:** Magicka mostra que montar em tempo real é difícil. Em um RPG de ação de combate fluido (referência Sekiro/Phantom Blade Zero), a montagem deve ser FORA de combate, e em combate se usa slots já salvos.
- **Aprendizado confuso:** GameSpot sobre Noita. Tutorial progressivo e preview de custo/dano.
- **Descoberta aleatória frustrante:** "tentativa e erro cego" sem pistas cansa; dar dicas por observação, grimórios e NPCs.
- **Dependência de serviço externo:** quebra o single player e o prazo de manutenção do solo.

## Proposta de gramática: Elemento + Forma + Modificador

### Listas iniciais

**Elementos (6 base, mais reações):** Fogo, Gelo, Raio, Terra, Vento, Sombra.
Opcionais depois: Luz, Água, Veneno. Reações entre elementos (não são novos componentes, são regras): Água + Raio = choque em área; Fogo + Vento = chama espalhada; Gelo + Terra = estilhaço.

**Formas (5 iniciais):**

| Forma | Efeito | Multiplicador de custo (F) |
|---|---|---|
| Projétil | Disparo único em linha | 1,0 |
| Rajada | Feixe contínuo curto | 1,3 |
| Área | Explosão no ponto ou no próprio corpo | 1,6 |
| Zona | Área persistente no chão | 1,8 |
| Invocação | Entidade temporária feita do elemento | 2,2 |

**Modificadores (8 iniciais, máximo 2 por feitiço no início):**

| Modificador | Efeito | Custo (M) |
|---|---|---|
| Potente | +30% dano | x1,3 |
| Rápido | -30% tempo de conjuração | x1,2 |
| Persistente | +50% duração/zona | x1,2 |
| Perfurante | atravessa alvos | x1,3 |
| Múltiplo | 3 cópias em leque, dano total x1,5 | x1,8 |
| Teleguiado | segue o alvo | x1,3 |
| Gravidade | puxa alvos ao ponto de impacto (fenômeno observado) | x1,4 |
| Eco | repete o efeito após 1 s com 50% de dano | x1,5 |

### Como os componentes são aprendidos no mundo

Cada componente é um "conhecimento" com estados: Desconhecido, Entrevisto, Compreendido, Dominado.

| Fonte | O que ensina | Observação |
|---|---|---|
| Observar inimigo conjurando | Entrevê elemento ou forma usada; precisa de 2 a 3 observações e um teste (conjurar a versão básica) para compreender | Inspirado no relato do dono sobre Crimson Desert (não confirmado em fonte) |
| Fenômenos do mundo | Modificadores (ex.: gravidade perto de uma anomalia gravitacional, eco em cavernas ressonantes) | O "observar a gravidade" do dono; exige ponto de observação marcado no mapa |
| Grimórios e tomos | Ensinam componente raro direto, ou revelam uma receita completa | Controla raridade |
| Mestres/NPCs | Treino de componente (com tarefa) | Mantém o mundo vivo |
| Experimentação (reação) | Combinar dois elementos na bancada revela uma reação nova | Gera "descoberta" |
| Árvore de perks | Acelera observação (menos observações), amplia slots, reduz custo de aprendizado | Liga a árvore fixa ao aprendizado do mundo |

Mago foca em elemento/forma; classes não mágicas aprendem "técnicas" pelo mesmo sistema (observar golpe, parry), com gramática própria (não definida aqui).

### Como uma combinação vira "feitiço descoberto"

1. Na bancada do grimório (fora de combate), o jogador monta Elemento + Forma + até 2 Modificadores, todos já compreendidos.
2. Lança de teste no campo de treino (ou 1ª vez em combate). O jogo valida: compatibilidade (tabela), custo dentro do limite da maestria.
3. Se a combinação nunca foi feita no save, surge a mensagem "Feitiço descoberto": nome gerado por template (por ex.: "[Elemento] + [Forma]" em tabela de nomes por par, tipo "Lança de Gelo", "Tempestade Voraz"), ícone composto por layers (elemento + forma), e entrada no grimório.
4. Receitas especiais pré-definidas ("Magicks" fixas) dão nome único, bônus pequeno e mensagem especial; o resto usa nome por template.
5. O jogador guarda o feitiço em slots da barra de ação (4 a 6) e pode reconfigurar fora de combate.
6. Um dicionário no save guarda as combinações descobertas (consistência, estilo Infinite Craft).
7. Descoberta tem bônus de XP de maestria na primeira vez, para estimular a experimentação.

### Fórmula simples de custo

```
custo_mana = base_elemento × F(forma) × Π M(modificadores) × (1 + 0,15 × (nº_modificadores − 1))
dano       = dano_base(elemento) × nivel_maestria_fator × mult_dano(modificadores)
```

- `base_elemento`: Fogo 10, Gelo 10, Raio 12, Terra 12, Vento 8, Sombra 14 (valores iniciais para ajuste).
- Regra de balanceamento: dano por mana alvo `D/C ≈ 1,0` para Projétil; as outras formas pagam pelo extra pelo multiplicador F.
- Limite duro: custo mínimo = 50% de `base_elemento` (impede feitiço barato demais) e dano máximo por conjuração = teto do nível de maestria.
- Todos os números ficam em dados externos (ScriptableObject/JSON), conforme o padrão do projeto. Teste automático: gerar todos os pares válidos e checar `D/C` dentro de ±25% da meta.
- Tabela de compatibilidade: marcar combinações "sem sentido" (ex.: Invocação + Perfurante) como inválidas, em vez de permitir lixo.

### Escopo inicial sugerido

6 elementos x 5 formas = 30 pares-base, 8 modificadores. VFX por forma com variação de cor/partícula por elemento (cerca de 5 sistemas de partículas parametrizados, não 30 efeitos). Começar com 3 elementos, 3 formas e 4 modificadores num protótipo.

## Riscos específicos e decisões em aberto

- Decidir se observar um inimigo ensina automaticamente ou se exige teste (propõe-se teste).
- Decidir quanto da experimentação é livre e quanto é guiada por pistas.
- Verificar em um protótipo se montagem na bancada, com preview, evita a confusão de Noita (hipótese, não confirmado).
- Pesquisar mais: Arx Fatalis, Lichdom, Wizard of Legend, Spellbreak, Crimson Desert (a busca não trouxe fontes), e projetos de vibe coding de magias (nada achado).

## Fontes

- Noita, guia de varinhas: https://noita.wiki.gg/wiki/Guide:_Wand_Mechanics
- Noita, guia avançado (deck de cartas): https://noita.wiki.gg/wiki/Expert_Guide:_Draw
- Noita, simulador: https://noita.wiki.gg/wiki/Tool:_Noita_Wand_Simulator
- Noita, review GameSpot: https://www.gamespot.com/reviews/noita-review/1900-6417589/
- Magicka (Wikipedia): https://en.wikipedia.org/wiki/Magicka
- Magicka 2, guia de combinações: https://www.gameskinny.com/tips/complete-magicka-2-master-spell-combination-guide/
- Magicka, elementos (StrategyWiki): https://strategywiki.org/wiki/Magicka/Elements
- Magicka 2 preview (PC Gamer): https://www.pcgamer.com/au/magicka-2-preview-its-still-fun-but-hard-to-control-a-wizard
- Two Worlds II, magia: https://www.gamepressure.com/twoworldsii/magic/z227e4
- Two Worlds II, cartas: https://www.gamepressure.com/twoworldsii/cards/z427e6
- Two Worlds II, combinações: https://www.gamepressure.com/twoworldsii/spell-combinations/z527e7
- Guinness, sistema de criação de magias: https://www.guinnessworldrecords.com/world-records/most-advanced-spell-creation-system-in-a-videogame
- Magicraft (Wikipedia): https://en.wikipedia.org/wiki/Magicraft
- Magicraft (PC Gamer): https://www.pcgamer.com/games/roguelike/magicraft-is-like-brotato-mixed-with-hades-where-you-make-up-all-your-guns-as-you-go-along
- Spellmasons (Steam): https://store.steampowered.com/app/1618380/Spellmasons
- Rift Wizard (Steam): https://store.steampowered.com/app/1271280/Rift_Wizard/
- TotK, GDC 2024 (Shacknews): https://shacknews.com/article/139210/zelda-totk-gdc-2024-panel-recap
- TotK, física (Digital Trends): https://digitaltrends.com/computing/how-nintendo-designed-tears-of-the-kingdom-physics
- TotK, GDC (TechSpot): https://www.techspot.com/news/102483-nintendo-explains-philosophy-behind-zelda-physics-gdc.html
- Infinite Craft (Wikipedia): https://en.wikipedia.org/wiki/Infinite_Craft
- Infinite Craft (PC Gamer): https://www.pcgamer.com/this-browser-based-endless-crafting-game-starts-you-off-with-fire-and-water-but-it-quickly-escalates-to-god-the-big-bang-and-yin-yoda
- Real-Time World Crafting (EMNLP 2025): https://arxiv.org/html/2510.16952v1
- SpellForger (SBGames 2025): https://arxiv.org/html/2511.16018v1
- Xu et al., PCG Workshop 2026: https://www.pcgworkshop.com/archive/xu2026infinite.pdf
- Feitiços de D&D gerados por LLM (ACL 2024): https://aclanthology.org/2024.games-1.7.pdf
- AI Spellcraft (Deku Deals): https://www.dekudeals.com/items/ai-spelcraft
- City of Spells (Steam): https://store.steampowered.com/app/3887490
- Reação a IA em indies (PC Gamer): https://www.pcgamer.com/gaming-industry/steam-week-in-review-a-touch-of-ai-is-all-it-takes-to-trigger-backlash-as-a-promising-new-indie-falls-afoul-of-slop-skeptics/
