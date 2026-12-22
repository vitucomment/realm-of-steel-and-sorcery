# 07 — Narrativa, Missões, Facções e Protagonista (análise de Skyrim)

> Frente de análise 07 de 8. Objetivo: entender a estrutura narrativa de The Elder Scrolls V: Skyrim para copiar **mecânicas e estruturas de gênero**, nunca o mundo, os nomes, as raças, os deuses, a história ou o "Dragonborn".
> Comparativos: The Witcher 3, Fallout: New Vegas, Baldur's Gate 3, Kingdom Come: Deliverance.
> Projeto: "Realm of Steel and Sorcery" — single player, terceira pessoa, Unity 6, dev solo, sem dublagem extensa.

---

## 1. Como funciona

### 1.1 Protagonista como tela em branco
- **Criação de personagem**: o jogador escolhe raça (com bônus passivos e um poder ativo), sexo, aparência e nome. Não há classe fixa: a build nasce do uso (ver frente de skills).
- **Raças com bônus**: pequenos ganhos iniciais de habilidades e uma resistência ou poder. Na prática são sabor mecânico, pois qualquer raça pode ser qualquer build.
- **Protagonista mudo e sem passado**: o herói começa como prisioneiro sem história pessoal. Não tem voz própria; as falas do jogador são linhas curtas escolhidas num menu (o "silêncio" é preenchido pela imaginação do jogador).
- **"O escolhido" vs liberdade**: o jogo afirma que você é o herói profetizado, mas permite ignorar isso por dezenas de horas. A profecia vive na quest principal; o resto do mundo reage pouco a ela.

### 1.2 História principal
- Estrutura clássica em atos curtos: prólogo de fuga (tutorial disfarçado) → descoberta do "poder especial" → aprender com mentores → confrontos escalonados → batalha final.
- A questline principal é **curta** (cerca de 10 a 15 horas de um jogo de 100+), linear, com poucas escolhas reais. Funciona como "espinha dorsal opcional": o jogo não força você a segui-la.
- Existe uma guerra civil (duas lados políticos) como segundo eixo de conflito. O jogador escolhe um lado; a escolha altera quem controla as cidades e algumas falas de NPCs.

### 1.3 Facções
- Quatro facções principais, cada uma com identidade de gameplay: **guerreiros** (combate), **magos** (magia/lore), **ladrões** (furtividade/economia), **assassinos** (furtividade/moralidade sombria). Mais facções menores (bardos, caçadores, etc.).
- Cada uma tem uma questline própria de 5 a 15 missões, com mini-história, vilão interno e final. Têm sede/hub, ranks e recompensa mecânica (itens, serviços, bônus).
- **Problema do líder de tudo**: o jogador sobe a líder de todas as facções, inclusive as moralmente incompatíveis (herói da guilda dos magos e assassino da irmandade sombria ao mesmo tempo). Ninguém no mundo reage a isso. Não há exclusividade, conflito entre facções nem custo social.

### 1.4 Missões
- **Manuais (escritas à mão)**: as questlines de facção, a principal e muitas missões de lugar (masmorras com mini-história, nota achada num corpo).
- **Radiant (procedurais/geradas)**: o sistema escolhe um local, um inimigo ou item, um NPC doador e monta uma missão-molde ("vá a tal masmorra e mate/pegue X"). Preenche o tempo entre missões escritas e dá progressão infinita, mas é repetitiva e sem personagem.
- Mistura típica: **objetivo, bússola/marcador, diário de missões**. O marcador sempre diz onde ir, o que reduz exploração (ver frente de mundo/exploração).

### 1.5 Diálogo e escolhas
- Diálogo em **menu de tópicos** (lista de assuntos + respostas fixas), câmera em close no NPC, voz dublada.
- Verificações por **habilidade de fala** (persuadir, intimidar, subornar), muito simples: uma chance ou um custo em dinheiro, quase sempre com resultado trivial.
- Escolhas dramáticas existem (matar ou poupar, escolher lado), mas raramente mudam o estado do mundo de forma visível.

### 1.6 NPCs
- **Rotinas**: NPCs dormem, comem, trabalham, vão à taverna. Dá vida ao mundo e é vendido como "mundo vivo", mas é raso e quebra fácil (NPCs que não reagem a eventos).
- **Seguidores**: companheiros que lutam com você, carregam itens e seguem ordens simples. Têm pouca história e quase nenhuma reação às escolhas.
- **Casamento**: sistema opcional (item + missão simples) que gera um cônjuge, uma casa e um bônus passivo. É mais "mecânica de benefício" do que relacionamento.

### 1.7 Tom do mundo e lore de fundo
- Tom: fantasia nórdica sombria e melancólica, com humor seco. Mundo "usado", com muita história enterrada.
- **Livros**: centenas de livros no mundo contam lore, mitos e histórias curtas. É narrativa ambiental barata e opcional; o jogador descobre o mundo lendo e explorando, sem exposição forçada.
- Narrativa ambiental em masmorras (cenas montadas com esqueletos, notas, objetos) conta histórias sem uma linha de texto falado.

### 1.8 Consequências
- Consequências são **leves e locais**: diálogos que mudam um pouco, uma loja, uma recompensa. Raramente algo some do mundo ou muda de verdade.
- Quase tudo pode ser "desfeito" ou ignorado; o mundo se reinicia ao redor do jogador.

---

## 2. Por que funciona (intenção de design)

- **Tela em branco = projeção.** O herói mudo e sem passado deixa o jogador se imaginar no papel. Alinha com o pilar de "ser quem você quiser": o personagem não contradiz a build escolhida nem o roleplay.
- **Narrativa opcional respeita o jogador.** A história principal é um convite, não uma trilha. Isso sustenta a sensação de liberdade que define a franquia: você pode ser ferreiro, ladrão ou assassino sem "quebrar" a trama.
- **Facções como tutoriais de build.** Cada facção ensina e recompensa um estilo de jogo (combate, magia, furtividade). A narrativa serve de guia de progressão.
- **Narrativa pelo ambiente.** Livros, notas e cenas em masmorras custam pouco e recompensam curiosidade. Casa com o loop de exploração.
- **Missões geradas mantêm o ciclo vivo.** Sempre há algo a fazer, o que sustenta centenas de horas com um time pequeno.
- **Escopo de produção.** Escolhas sem consequência pesada são baratas de escrever, testar e dublar. É uma decisão de custo tanto quanto de design.

---

## 3. Problemas conhecidos

### 3.1 Críticas recorrentes
| Problema | Efeito |
|---|---|
| Protagonista sem personalidade, mudo | Cenas dramáticas sem peso emocional; o jogador não é "alguém" |
| "O escolhido" que ninguém reconhece | Dissonância ludonarrativa: você é a lenda, NPCs te tratam como qualquer um |
| Líder de todas as facções sem conflito | Fim das facções como identidade; sensação de "colecionar guildas" |
| Missões Radiant repetitivas | Conteúdo vazio, sem personagem nem história |
| Escolhas com pouca consequência | Decisão vira escolha cosmética; baixa rejogabilidade narrativa |
| Diálogos em menu raso, NPCs com poucas falas | Mundo "vivo" na aparência, vazio na conversa |
| Seguidores sem personalidade | Companheiros funcionais, sem laço |
| Casamento como mecânica | Relacionamento reduzido a bônus |
| Marcador de missão sempre ativo | Leitura de texto vira opcional; exploração vira "siga a seta" |
| Final da trama principal anticlimático | Chefe final e desfecho com baixo impacto emocional |

### 3.2 Por que as consequências são fracas
1. **Custo de produção**: cada ramificação multiplica dublagem, animação, testes e bugs.
2. **Mundo reiniciável e "à prova de falhas"**: NPCs importantes são protegidos (imortais) para evitar quebrar missões.
3. **Estado do mundo pouco rastreado**: poucas variáveis globais lidas pelos NPCs.
4. **Protagonista sem identidade**: sem identidade para reconhecer, o mundo não tem o que reagir.

### 3.3 Mods populares que corrigem (categorias, sem depender de nomes exatos)
- **Mods de seguidores com personalidade e diálogo próprio** (companheiros com história, opinião e reação a escolhas).
- **Mods de reação do mundo à fama/ações** (guardas e NPCs comentando suas conquistas, reputação com facções).
- **Mods de facções exclusivas ou com conflito** (impedem ou penalizam ser membro de todas).
- **Mods de missões escritas à mão que substituem Radiant** e de "reescrita" de questlines.
- **Mods de remoção do marcador / navegação por direções** (volta a exploração por leitura).
- **Mods de protagonista com voz, passado e diálogos completos**.
- Lição geral: a comunidade vem corrigindo exatamente **reação, exclusividade e personalidade**, o que aponta onde o desenho original é fraco.

### 3.4 Comparação com outros jogos
| Jogo | Protagonista | Escolhas e consequência | O que ensina |
|---|---|---|---|
| **The Witcher 3** | Definido (Geralt, voz, passado, laços) | Escolhas moralmente cinzas com efeito visível, muitas vezes tardio | Missões secundárias escritas como mini-histórias valem mais que quantidade |
| **Fallout: New Vegas** | Semidefinido (mensageiro com objetivo próprio), build forte | Reputação por facção, **exclusividade real**, finais por facção | Facções que se opõem criam identidade e rejogabilidade |
| **Baldur's Gate 3** | Origem (personagem próprio ou customizado) + companheiros fortes | Quase todo ato registra flags; reativo em cenas e dados | Reatividade por *flags* simples, bem aproveitadas, parece enorme |
| **Kingdom Come: Deliverance** | Definido (Henry), limitado e humilde | Consequências sociais, saves limitados, reputação local | Protagonista com arco e limitações cria investimento; menos poder = mais história |

Resumo: Skyrim vence em **liberdade e volume**; perde em **peso, reação e personalidade**. Os quatro comparados trocam liberdade por identidade e reatividade.

---

## 4. Lições para Realm of Steel and Sorcery

### 4.1 Manter
- **Facções ligadas a estilos de build** (guerreiro, arqueiro, mago, feiticeiro), cada uma com hub, ranks e questline curta.
- **Narrativa opcional e não linear**: a trama principal como convite; liberdade de build não deve ser punida pela história.
- **Narrativa ambiental e livros/notas**: o melhor custo-benefício para dev solo, texto sem voz.
- **Rotinas simples de NPC** em poucas regiões densas (poucos NPCs, bem feitos).

### 4.2 Melhorar
- **Protagonista com identidade mínima, não vazio**: um passado, um objetivo pessoal e uma "voz" em texto (falas escritas, sem dublagem). A build continua livre; o personagem tem *motivação*, não classe.
- **Facções com conflito e exclusividade parcial**: poder entrar em duas, não em todas; subir numa fecha ou altera outra. Isso é barato: são variáveis e algumas linhas de texto.
- **Consequências por flags simples**: poucas decisões importantes (5 a 8 no jogo inteiro), cada uma mudando algo **visível** (um NPC some, uma loja muda, um final varia). Menos escolhas, mais peso.
- **Missões 100% escritas à mão, poucas e densas**. Sem geradas, ou no máximo "contratos" (caçadas de chefe com ponto fraco ligados ao tema do jogo).
- **Companheiros** em número reduzido (1 a 3), com opinião e reação a escolhas, no estilo BG3/Witcher em escala miniatura.
- **Marcador opcional ou por pista**: bússola dá direção geral, diário descreve o caminho; reforça o foco em poucas regiões densas.

### 4.3 Evitar
- "O escolhido" profetizado que o mundo ignora (dissonância ludonarrativa).
- Líder automático de todas as facções.
- Missões geradas vazias como preenchimento.
- Casamento/relacionamento como pura mecânica de bônus.
- Dublagem como dependência: escrever para texto, com voz opcional futura (barulhos/vocalizações curtas bastam).
- Excesso de ramificação: cada ramo custa escrita e teste.

### 4.4 Direções de premissa e protagonista (originais)
Todas compatíveis com liberdade de build e escopo pequeno.

**Direção A — O Forjador de Ruínas**
Você é um(a) sobrevivente que acorda num reino devastado por uma guerra mágica e herda uma forja-fortaleza em ruínas; reconstruí-la atrai facções que querem seu poder. Build livre: o "ofício" é reconstruir, o combate é sua ferramenta.

**Direção B — O Mensageiro sem Selo**
Um(a) ex-mensageiro(a) de uma ordem dissolvida carrega uma carta lacrada que ninguém deve abrir; cada facção quer o conteúdo e cada região testa sua lealdade. Build livre: o que muda é *quem você serve* e o que revela.

**Direção C — A Dívida da Brasa**
Você deve uma dívida de sangue a um espírito ligado aos elementos (base da magia por combinação); pagá-la exige enfrentar chefes antigos com pontos fracos. Build livre: cada elemento domado muda como o espírito te trata, ligando narrativa à mecânica principal.

**Recomendação**: **C** conecta melhor narrativa e mecânica (magia por combinação de elementos, chefes com pontos fracos) com menor custo de escrita. **B** é a mais barata em escopo e a que mais favorece facções com conflito. **A** é a mais "cozy" e gera menos conflito dramático.

---

## 5. Perguntas de design para o dono decidir

1. **Protagonista**: mudo e vazio (como Skyrim), com passado e voz escrita (estilo BG3/Witcher em texto), ou intermediário (nome e motivação fixos, aparência e build livres)?
2. **Facções**: o jogador pode ser membro de todas, de apenas uma, ou de duas com conflito e custo? E quantas facções cabem no escopo (2, 3 ou 4)?
3. **Consequências**: quantas decisões de peso (por exemplo 5 a 8) e quais mudanças visíveis valem o custo (NPC some, região muda, final varia)? Aceita-se um final único com variações, ou vários finais?
4. **Missões**: apenas escritas à mão (poucas e densas), ou também um sistema de contratos repetíveis de caça a chefes? Se sim, o que impede a repetição vazia?
5. **Companheiros e NPCs**: haverá seguidores com personalidade (1 a 3), ou só aliados temporários? Casamento/relacionamento fica fora do escopo?

*(Pergunta bônus: qual das direções A, B ou C, ou uma mistura, deve ir para o brainstorm de premissa?)*
