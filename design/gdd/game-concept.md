# Game Concept: Realm of Steel and Sorcery

*Criado: 2026-12-21*
*Status: Aprovado no /brainstorm (pilares revisados após CD-PILLARS; escopo ajustado após TD-FEASIBILITY e PR-SCOPE). Restrição indie acrescentada em 2026-12-24; gate Concept → Systems Design: CONCERNS aceitos em 2026-12-24.*

Fontes: `design/brainstorm-sessao.md` (registro completo das decisões deste brainstorm), `design/decisoes-pre-brainstorm.md` (8 frentes decididas antes), `design/pesquisa-aprendizado-skills.md`, `design/pesquisa-criacao-de-magias.md`, `design/pesquisa-animacao-video.md`, `design/analise-skyrim/`.

---

## Restrição indie (Victor, 2026-12-24)

Projeto indie de dois desenvolvedores: Victor e Igris, com os agentes do estúdio. Sem orçamento além das ferramentas de IA. Ferramentas: **Unity, Blender, Meshy** (modelos, texturas, rig, animação) e **Higgsfield** (imagens e música por IA), mais o pipeline de animação local (Kimodo + Blender).

**Critério de corte:** sai só o que depende de recurso que o time não tem (estúdio, atores, orquestra, captura profissional) ou de tecnologia avançada demais para dois desenvolvedores. O que é só mais conteúdo (classes, raças, origens, skills, magias, itens) fica e entra por fase, conforme os Scope Tiers.

Fora do jogo:
- **Cinemáticas** e cenas roteirizadas elaboradas. A história é contada em **texto** e pelo ambiente (art bible 6.4).
- **Dublagem** e diálogos com voz.
- **Música de estúdio:** a trilha é gerada por IA.
- **Escalada em monstros** e outras mecânicas de física avançada no estilo de grandes produções.
- **Compra de pacotes de animação:** a animação vem de Kimodo, Blender e da biblioteca do Meshy.
- **Mundo contínuo com streaming:** o mundo é feito de **zonas conectadas com carregamento** (decisão de 2026-12-24).

---

## Elevator Pitch

> **Na Strada ocupada, todo chefe é um troféu e todo poder tem uma história.**
>
> É um RPG de ação em mundo aberto, em terceira pessoa, no qual o jogador domina um combate frenético e com peso, toma para si as armas, técnicas e almas dos chefes que derrota, inventa as próprias magias e liberta a região fortaleza por fortaleza, enquanto generais caídos voltam corrompidos atrás de vingança.

---

## Core Identity

| Aspecto | Detalhe |
| ---- | ---- |
| **Gênero** | RPG de ação em mundo aberto, fantasia medieval sombria com esperança; combate hack and slash de compromisso (estilo BDO/Crimson Desert) com parry e postura (estilo Sekiro) |
| **Plataforma** | PC (Steam) |
| **Público-alvo** | Realizadores (maestria) e criadores (build/magia); ver Perfil do Jogador |
| **Jogadores** | Single player |
| **Duração da sessão** | 30–120 minutos |
| **Monetização** | Nenhuma por ora (projeto pessoal, `project.goal: hobby`) |
| **Escopo estimado** | Grande (vários anos, Victor + Igris e agentes de IA; sem prazo: as fases são ordem de construção, não datas (Victor, 2026-12-24)) |
| **Títulos comparáveis** | Crimson Desert, Black Desert Online (combate), Sekiro, Elden Ring, Skyrim, Dragon's Dogma 2. Vendas: não pesquisado |

---

## Core Fantasy

Você é quem devolve a Strada ao seu povo, e cada vitória deixa uma marca em você. O general que caiu deixa a lâmina que empunhava; o monstro deixa a alma que vira a sua arma; o golpe que quase o matou vira o seu golpe. Você monta uma build absurdamente forte, mas forte porque **aprendeu**: dominou o combate, descobriu a sinergia certa e conquistou cada peça. E o mundo lembra: a vila que você libertou renasce, e o inimigo que você derrotou volta, mais corrompido, para acertar as contas.

As quatro fantasias que Victor escolheu, todas presentes:
1. **Roubar a técnica do chefe:** aprender lutando e observando.
2. **Criar a própria magia:** combinar componentes e nomear o feitiço descoberto.
3. **Build OP conquistada:** poder sem teto, desde que conquistado.
4. **Libertar e transformar:** retomar lugares e vê-los renascer.

---

## Unique Hook

**É como Crimson Desert, e também todo poder do personagem vem de alguém ou de algum lugar da Strada:** o equipamento que o chefe veste, a alma do monstro forjada em arma, a técnica vista na luta, a região da árvore aberta por um feito, o feitiço inventado com componentes aprendidos. E o mundo reage: as vilas evoluem quando libertadas e os generais derrotados voltam como Nêmesis.

O gancho conecta combate (pilar 2), progressão (pilar 1), build (pilar 3) e mundo (pilar 4) num só laço: lutar bem → conquistar o poder de alguém → mudar o mundo → enfrentar quem volta.

---

## Player Experience Analysis (MDA Framework)

### Target Aesthetics

| Estética | Prioridade | Como entregamos |
| ---- | ---- | ---- |
| **Challenge** (maestria) | 1 | Combate de compromisso com parry, postura, contramágica e golpes telegrafados; chefes com pontos fracos e fases; revanche dos chefes |
| **Expression** (build, criação) | 2 | 9 estilos com híbridos, criação de magia por gramática, lâmina arcana, armas transformáveis, conjuntos, forja de alma; poder conquistado sem teto |
| **Fantasy** (papel, poder) | 3 | Libertador da Strada; origens; equipamento que se lê pela silhueta |
| **Discovery** (exploração) | 4 | Totens que revelam o mapa, eventos únicos, chefes errantes, mestres de duelo escondidos, bestiário por observação |
| **Narrative** (drama) | 5 | História principal que destrava o mundo (estilo Crimson Desert); Nêmesis com história; masmorras com história própria |
| **Sensation** (prazer sensorial) | 6 | Hit-stop, peso de animação, VFX de elemento com forma própria, cor que volta com a libertação |
| **Submission** | N/A | Sem loops relaxantes nem grind |
| **Fellowship** | N/A | Single player, sem companheiros |

### Key Dynamics (comportamentos que queremos ver)
- O jogador **estuda o inimigo** antes de atacar: lê o telegrafo, testa parry e procura o ponto fraco.
- O jogador **persegue chefes específicos** porque quer a arma, a alma ou a técnica deles ("vejo a armadura, quero a armadura").
- O jogador **experimenta combinações** de magia, imbuição e conjunto até achar uma sinergia absurda, e tem orgulho dela.
- O jogador **escolhe a próxima fortaleza** para libertar pelo que ela vai mudar no mundo (forja nova, mestre, serviço).
- O jogador **se prepara para o Nêmesis** que voltou, porque ele lembra do golpe favorito.

### Core Mechanics
1. **Combate de compromisso:** animação com root motion, janelas de cancelamento desenhadas, sequências fraco/forte por arma (inclusive o cajado), esquiva com invencibilidade, parry e barra de postura, contramágica com tecla própria, slots de magia nas teclas numéricas, hit-stop, super armor e golpes perigosos que não aceitam parry.
2. **Progressão pelo mundo:** experiência de todo inimigo; árvore de habilidades com regiões abertas por feitos; maestria das skills pelo uso; aprendizado por observação (barra de compreensão); grimórios, tomos e mestres; armas com memória.
3. **Build e itens desenhados à mão:** o que o NPC veste é o que ele deixa cair; lendários únicos com skill própria; forja de alma do chefe; troféus de caça; conjuntos; lâmina arcana; armas transformáveis; criação de magia por gramática (elemento + forma + modificadores).
4. **Mundo que lembra:** libertação de vilas, postos e fortalezas com evolução visível e escolhida; Nêmesis com generais escritos à mão; chefes errantes; eventos únicos; história principal que destrava regiões.
5. **Magia sistêmica:** reações de elemento no ambiente (sistema de tags: molhado, oleoso, em chamas, eletrificado), runas e armadilhas, invocações temporárias, conjuração canalizada, magia proibida com custo.

---

## Player Motivation Profile

### Primary Psychological Needs Served

| Necessidade | Como o jogo satisfaz | Força |
| ---- | ---- | ---- |
| **Autonomia** | Classe inicial + híbrido; ordem livre de libertações; pausar a história principal e fazer missões secundárias; escolher a evolução da vila; inventar magias | Core |
| **Competência** | Dominar parry, postura e contramágica; derrubar chefes difíceis; a maestria vira poder visível (equipamento, skills) | Core |
| **Conexão** | Vilas e NPCs que lembram do jogador; Nêmesis como rival pessoal; origens com fio próprio (sem companheiros) | Supporting |

### Player Type Appeal (Bartle Taxonomy)

- [x] **Achievers:** chefes, lendários únicos, maestria das skills, revanche dos chefes, conjuntos completos.
- [x] **Explorers:** totens, eventos únicos, chefes errantes, mestres escondidos, bestiário, descobrir combinações de magia e sinergias.
- [ ] **Socializers:** fora do escopo (single player, sem companheiros).
- [ ] **Killers/Competitors:** sem PvP; a "competição" é contra o Nêmesis e contra a revanche dos chefes.

### Flow State Design

- **Primeiros 10 minutos:** prólogo da origem ensina ataque fraco/forte, esquiva e parry contra um inimigo humano; termina pegando o equipamento dele, o que ensina a lei "o que veste é o que deixa cair".
- **Crescimento da dificuldade:** sem escalonamento de nível; o perigo está no equipamento visível dos inimigos de cada lugar. O jogador escolhe a luta pelo que consegue ler.
- **Clareza do retorno:** hit-stop, quebra de postura, barras de compreensão, marcos de maestria, equipamento novo que muda a silhueta, vila que muda de cor.
- **Recuperação da falha:** tentar de novo rápido; a falha ensina (o bestiário registra o golpe que o derrubou; a barra de compreensão guarda progresso).

---

## Core Loop

### Moment-to-Moment (30 segundos)
Combate dinâmico estilo BDO: movimentação livre, sequências fraco/forte (ex.: fraco-fraco-forte solta uma skill, fraco-fraco-fraco outra), slots de magia nas teclas numéricas, esquiva, parry, contramágica, quebra de postura, agarrões. **A animação manda:** ninguém ataca andando de lado; todo golpe e toda conjuração têm compromisso, e a fluidez vem dos cancelamentos desenhados. O inimigo também se compromete e telegrafa. Inimigos comuns servem de treino, ensinam técnicas básicas e rendem cada vez menos se repetidos; grupos de inimigos fracos deixam o hack and slash brilhar.

### Short-Term (5–30 minutos)
Ver no horizonte uma fonte de poder (posto ocupado, masmorra, chefe errante, ruína com grimório) → ir até lá → lutar e aprender → vencer o chefe único → pegar o equipamento dele (humano) ou a alma (monstro) → o lugar muda.

### Session-Level (30–120 minutos)
Missão principal (destrava regiões e partes do mundo) ou um punhado de missões secundárias (também evoluem o mundo) → libertar uma fortaleza ou vila → voltar e ver a vila evoluída (forja nova, NPC único, mestre de duelo) → montar a build com o que aprendeu e forjou → um Nêmesis aparece: o gancho da próxima sessão.

### Long-Term Progression
Nível e atributos; regiões da árvore abertas por feitos; maestria das skills; mais slots de magia; componentes de magia (Desconhecido → Entrevisto → Compreendido → Dominado); conjuntos e armas com memória; libertação total da Strada; o chefe da região abre a próxima. O jogo cresce região por região.

### Retention Hooks
- **Curiosidade:** névoa do mapa, eventos únicos, chefes errantes, combinações de magia não descobertas, armas com memória adormecidas.
- **Investimento:** a build montada, as vilas evoluídas, o grimório de feitiços nomeados.
- **Social:** N/A.
- **Maestria:** revanche dos chefes, mestres de duelo, contramágica aprimorada (redirecionar magias de nível alto).

---

## Game Pillars

Hierarquia quando duas ideias brigarem: **1. maestria = domínio do combate > 2. build > 3. libertação.** **Poder de graça** = poder que dispensa **escolha ou execução**.

### Pillar 1: O mundo é a fonte do poder
Todo poder novo tem um lugar, uma pessoa ou uma história na Strada. Todo inimigo dá experiência; alguns chefes e inimigos únicos dão equipamento e magias; observar e aprender lutando é uma fonte entre várias (grimórios, tomos, mestres, armas com memória). **Regra da árvore:** toda região da árvore abre por um feito no mundo; dentro dela, os pontos de nível compram os nós.

*Teste de design:* entre um desbloqueio só por nível e um desbloqueio ligado a um feito no mundo, vence o feito. Um nó liberado só por nível, sem feito, quebra o pilar.

### Pillar 2: Golpe com peso
Cada ataque e cada feitiço tem animação, compromisso e consequência. A fluidez vem de cancelamentos desenhados. O inimigo também se compromete e telegrafa (leitura justa). A build amplifica a consequência, nunca apaga o compromisso.

*Teste de design:* entre responder na hora e respeitar a animação, vence a animação, com uma janela de cancelamento bem escolhida.

### Pillar 3: Poder conquistado não tem teto
A build que o jogador descobriu e executa pode ficar absurda. Corta-se só poder de graça (loops sem escolha, truque básico que vence tudo sem execução).

*Teste de design:* sinergia forte demais → o mundo oferece desafios **locais e opcionais** (Nêmesis, revanches, errantes, masmorras de desafio) feitos de **arquétipos reutilizáveis** (resistências, contramágica, super armor), sem enfraquecer a sinergia e sem mudança global no mundo; loop sem escolha → corta.

### Pillar 4: A Strada lembra
As ações do jogador mudam o mapa, as vilas, os NPCs e os inimigos que lembram dele (Nêmesis). **Unidade mínima:** toda libertação muda pelo menos 3 coisas visíveis e 1 sistêmica.

*Teste de design:* entre mais conteúdo genérico e menos conteúdo que reage, vence o que reage.

### Anti-Pillars (o que este jogo NÃO é)

- **NÃO tem nível de mundo nem escalonamento:** mataria a sensação de poder conquistado (pilar 3).
- **NÃO tem loot aleatório nem afixos:** cada item é desenhado à mão e é uma conquista com identidade (pilares 1 e 3).
- **NÃO impõe restrições ao jogador** (votos, desafios forçados). A revanche dos chefes é opcional, então não conflita.
- **NÃO deixa atacar andando de lado sem animação:** quebra o pilar 2.
- **NÃO tem crafting em loop de poder:** forja de almas e troféus de caça são receitas fixas, desenhadas à mão, uma por fonte, sem farm de atributos.
- **NÃO tem companheiros:** invocações temporárias do sistema de magia não são companheiros (sem diálogo, sem vínculo, sem IA persistente).
- **NÃO tem cinemáticas nem dublagem:** a história é texto e ambiente (restrição indie).
- **NÃO tem grind:** inimigos comuns em quantidade moderada, sem farm obrigatório; o combate frenético não cansa porque não se repete por horas.
- **NÃO tem durabilidade nem limite de peso.**

---

## Inspiration and References

| Referência | O que levamos | O que fazemos diferente | Por que importa |
| ---- | ---- | ---- | ---- |
| Crimson Desert / Black Desert Online | Combate dinâmico, animação com compromisso, cancelamentos, agarrões; história que destrava o mundo | Comandos simplificados (fraco/forte + direção + slots + contramágica), resposta à crítica de comandos demais | Valida o combate frenético que Victor joga e gosta |
| Sekiro / Phantom Blade Zero | Parry, postura, golpes perigosos telegrafados, ritmo de combos rápidos | Parry também para o mago (contramágica) e o arqueiro | Base da maestria (estética 1) |
| Skyrim | Mundo aberto, skills que sobem com o uso, mãos/estilos livres, marcadores | Sem escalonamento, sem crafting em loop, combate com peso, poder vindo do mundo | Referência de liberdade e de onde não errar |
| Elden Ring | Mundo aberto, chefes errantes, totens de viagem, refazer a build | Loot desenhado com identidade e mundo que reage | Valida exploração com perigo legível |
| Shadow of Mordor | Nêmesis | Generais escritos à mão com variação, ligados à libertação | Inimigos que lembram (pilar 4) |
| Ghost of Tsushima | Libertação de postos | A vila evolui por escolha do jogador | Laço de libertação |
| Demon's Souls / Monster Hunter | Alma do chefe vira arma; troféus de caça | Receitas fixas, uma por fonte | Poder com história (pilar 1) |
| NieR / Nioh / Bloodborne / Dragon's Dogma | Armas com memória; conjuntos; armas transformáveis; lâmina arcana e conjuração canalizada | Tudo desenhado à mão, sem afixos | Profundidade de build (pilar 3) |
| Divinity: Original Sin 2 / Zelda BotW | Magia que reage ao ambiente | Sistema de tags com tabela de regras | Magia sistêmica |
| Dragon Age: Inquisition | Combos de cajado | Sequências fraco/forte gerando skills | O mago também combate |

**Inspirações fora dos jogos:** spolia (fortificação sobre ruína) e Frank Frazetta, fechadas no art bible (Seções 9.5 e 9.6).

---

## Target Player Profile

| Atributo | Detalhe |
| ---- | ---- |
| **Faixa etária** | 18–40 |
| **Experiência** | Hardcore / mid-core de ação |
| **Tempo disponível** | Sessões de 30–120 minutos |
| **Plataforma** | PC |
| **Jogos atuais** | Crimson Desert, Elden Ring, Sekiro, Black Desert |
| **O que procura** | Combate frenético com peso + build profunda + mundo aberto que reage, sem grind |
| **O que afasta** | Escalonamento de nível, loot aleatório, combate sem peso, grind de MMO |

O primeiro jogador é o próprio Victor: o jogo é feito do jeito que ele gosta de jogar.

---

## Technical Considerations

| Consideração | Avaliação |
| ---- | ---- |
| **Engine** | Unity 6 (6000.7.1f1), preferência de Victor; C# é acessível para quem vem do Python. URP (não HDRP). Registrar em ADR |
| **Desafios técnicos** | Animação de combate (bloqueio principal); mundo em zonas conectadas com carregamento (cenas por zona, Addressables, LOD; sem streaming contínuo, decisão de 2026-12-24); save com estado do mundo desde o dia 1 (IDs estáveis, estado separado das cenas, versão de formato); ferramenta de frame data (hitbox, cancelamento, invencibilidade, super armor, hit-stop); IA de inimigos/chefes por dados + coordenador de agressão; câmera e lock-on |
| **Estilo de arte** | 3D estilizado pintado à mão, malha média (revisto em 2026-12-24; ver `design/art/art-bible.md`, Seção 6.2). Nada de fotorrealismo |
| **Complexidade do pipeline de arte** | Alta (3D próprio), mitigada por Meshy + Blender MCP, kit modular retexturizado, trim sheets e prompt de estilo travado. Imagens de conceito e música pelo Higgsfield |
| **Áudio** | Moderado (impacto e telegrafo são parte do combate). Música gerada por IA; efeitos por IA ou bibliotecas gratuitas |
| **Rede** | Nenhuma |
| **Volume de conteúdo** | Nível 1A: 1 vila, 1 masmorra, 3 inimigos comuns + 1 elite, 1+ chefe, 2 classes. Strada completa: a reestimar |
| **Sistemas procedurais** | Poucos: eventos únicos sorteados de um baralho por região; traços do Nêmesis sorteados de lista curta. Nada de loot procedural |
| **Orçamento de performance** | 60 fps em 1080p na RTX 4050 Laptop; VRAM ≤ ~4,5 GB; texturas ≤ 2K com atlas e compressão |

---

## Visual Identity Anchor

**Direção: híbrido "Veias da Strada" + "Ferro que se Vê", com o placar de cor de "Glória Corrompida"** (parecer do diretor de arte: CONCEPTS; escolha de Victor). **Tom: sombrio com esperança.**

**Regra visual (uma linha):** *Todo poder tem uma fonte visível de longe, e toda força se lê pela silhueta antes da cor.*

**Princípios de apoio:**
1. **Fontes de poder no horizonte (mundo).** Mundo orgânico em tons terrosos de saturação média; fontes de poder (santuários, arenas de chefe, ruínas com grimório) são geométricas, verticais e brilham em âmbar-dourado, cor reservada a elas. *Teste:* se um ponto de interesse com poder não é visível do horizonte, falha.
2. **A silhueta conta a força (personagens e combate).** Escala de equipamento pano → couro → cota → placa → lendário (mais volume, altura e contraste de material; o lendário tem uma forma impossível). Raridade pelo acabamento: fosco → polido → gravado → emissivo. Elites e generais angulares e mais altos. *Teste:* um soldado a 50 m tem que ser classificável só pela sombra.
3. **A cor é o placar da Strada (pilar 4).** Região ocupada dessaturada (cinza-ferro com vermelho-ferrugem); região libertada em cor plena e quente; o Nêmesis carrega visualmente cada derrota. *Teste:* o jogador vê no horizonte quanto da Strada já devolveu.

**Filosofia de cor:** paleta fechada; cores reservadas ao combate: **vermelho = golpe imbloqueável**, **branco-frio = janela de parry**, **amarelo-quente = ponto fraco**, sempre com ícone, forma e som (daltonismo). Cada elemento mágico tem cor **e** forma de partícula própria. Fogo em laranja, para não colidir com o vermelho do perigo (fechado no art bible, Seção 4.2).

**Restrição de produção:** estilizado pintado à mão, malha média (art bible 6.2), trim sheets compartilhados e o mesmo prompt de estilo em todos os assets, para que a arte gerada por IA fique consistente.

---

## Risks and Open Questions

### Design Risks
- O pilar 3 (build sem teto) pode trivializar o desafio (estética 1). Mitigação: poder de graça definido como "sem escolha ou execução"; desafios locais e opcionais.
- 9 estilos com sequências próprias podem diluir a identidade de cada um. Mitigação: 2 classes no 1A; as demais derivadas (duelista do guerreiro, cavaleiro arcano do guerreiro + lâmina arcana).
- A gramática de magia pode gerar combinações sem graça ou quebradas. Mitigação: determinística, testada aos poucos (2 elementos × 2 formas no 1B).
- Sequências fraco/forte podem ficar confusas no teclado. Mitigação: protótipo e playtest no Nível 0.

### Technical Risks
- **Animação (HIGH, diretor técnico):** milhares de clipes de qualidade sem animador. Mitigação (sem compra de pacotes, 2026-12-24): Kimodo + Blender + biblioteca de animação do Meshy, redirecionamento Humanoid; pipeline de vídeo → animação (MoCapAnything/DeepMotion → limpeza no Blender MCP) a testar; agente animador; pipeline validado (testes STEP e KIMODO PASS); o peso do golpe em jogo se prova no Nível 0. Pesquisa: `design/pesquisa-animacao-video.md`.
- **Mundo aberto + persistência + Nêmesis (HIGH quando juntos):** Strada com ~2×2 km densos; Nêmesis escrito à mão com variação.
- Carregamento por zona e estado do mundo entre cenas no Unity 6; API do 6000.7 a conferir em `docs/engine-reference/` antes dos ADRs.
- Consistência dos assets do Meshy (topologia e rig precisam de conferência no Blender).
- Volume de frame data (hitbox, janelas): ferramenta de edição no editor entre os primeiros sistemas.

### Market Risks
- Não pesquisado. O projeto é pessoal (hobby), sem meta comercial definida.

### Scope Risks
- Conteúdo (missões, NPCs, diálogos, vilas em vários estágios) é o gargalo real, não o código.
- Ideias novas entrando sem nada sair. Mitigação: fechar o escopo de conteúdo por fase.
- Ritmo depende do tempo de Victor nas sessões (playtest de sensação e revisão de conteúdo).

### Open Questions
- **A animação disponível (gerada ou capturada por vídeo) dá peso real ao golpe?** → pipeline validado (STEP/KIMODO PASS); o peso em jogo se prova no protótipo do Nível 0.
- **O combate fraco/forte + slots + contramágica é divertido e legível?** → Nível 0.
- **Animancer ou Playables API vs. Mecanim puro?** → ADR antes da arquitetura de combate.
- **Facções com exclusividade parcial?** Não discutido; segue a proposta da frente 7 até o GDD de narrativa.
- ~~Quais pacotes de animação comprar?~~ Resolvido em 2026-12-24: nenhum (restrição indie).

---

## MVP Definition

**Hipótese central:** o combate de compromisso (fraco/forte, parry, postura, contramágica, slots) é divertido o bastante para carregar o jogo, e conquistar o equipamento ou a alma de um chefe dá vontade de enfrentar o próximo.

**Obrigatório para o MVP (Nível 0, protótipo de combate):**
1. Uma arena, 1 classe jogável (guerreiro ou mago de cajado) com sequências fraco/forte e cancelamentos desenhados.
2. Esquiva com invencibilidade, parry, barra de postura, hit-stop; contramágica se a classe for o mago.
3. 1 inimigo comum e 1 chefe com ponto fraco e golpe perigoso telegrafado; o chefe deixa o equipamento.
4. Ferramenta mínima de frame data e animações vindas do teste de animação.

**Fora do MVP (fica para depois):**
- Mundo aberto, vilas, libertação, Nêmesis, chefes errantes, eventos.
- Criação de magia, forja, árvore, conjuntos, raças, origens.
- Classes além da primeira.

### Scope Tiers

| Nível | Conteúdo | Features | Estado |
| ---- | ---- | ---- | ---- |
| **Teste de animação** | Um combo fraco/forte | Pipeline de animação validado na Unity | Feito (STEP/KIMODO PASS) |
| **MVP (Nível 0)** | Arena | Combate núcleo, 1 classe, 1 inimigo, 1 chefe | Próximo, depois dos GDDs do MVP |
| **Vertical Slice (Nível 1A)** | 1 vila libertada, 1 masmorra com chefe, 3 inimigos comuns + 1 elite | Guerreiro e mago de cajado, árvore pequena com 1 região por feito, forja básica, save com estado do mundo, missão principal curta, magias prontas | Depois do PROCEED do Nível 0 |
| **Nível 1B** | Posto com chefe humano, chefe errante | Arqueiro, Nêmesis escrito à mão, criação de magia (2 elementos × 2 formas), missões secundárias | Depois do 1A |
| **Alpha (Nível 2, Strada completa)** | Cidade-hub, várias masmorras, chefes e postos | 5 classes, gramática de magia completa, 3 origens, raças (mecânica), eventos, totens, bestiário, mestres | Depois do 1B |
| **Visão completa (Nível 3)** | Novas regiões | Os 9 estilos, modelos de raça, tudo polido | Projeto vivo |

Se o projeto parar, cada nível a partir do 1A é jogável do começo ao fim.

**Pareceres dos diretores:** CD-PILLARS: CONCERNS → resolvido (ajustes 1–4 aplicados). AD-CONCEPT-VISUAL: CONCEPTS → híbrido escolhido. TD-FEASIBILITY: HIGH RISK → escopo revisto (2 classes no 1A, pipeline de animação, Strada contida, Nêmesis roteirizado, ADRs iniciais). PR-SCOPE: OPTIMISTIC → Nível 1 dividido em 1A/1B. Em 2026-12-24 Victor tirou os prazos: as fases são ordem, não datas.

---

## Next Steps

Caminho **protótipo primeiro** (a mecânica central ainda não foi provada), com engine definida (Unity):

- [ ] **Agente animador** (sessão separada, pedido de Victor): criar `.claude/agents/` com o pipeline de `design/pesquisa-animacao-video.md`; instalar MoCapAnything só com confirmação.
- [x] `/setup-engine unity`: versão fixada (6000.7.1f1) e referência gerada; projeto Unity em `realm-of-steel-and-sorcery/` (código em `Assets/`), Git LFS e `.gitignore`/`.gitattributes` de Unity.
- [x] Teste de animação: pipeline validado (STEP/KIMODO PASS).
- [x] `/art-bible` (2026-12-24) e `/map-systems` (58 sistemas, 2026-12-24); gate Concept → Systems Design: CONCERNS aceitos.
- [ ] GDDs do MVP (`/design-system`, ordem do índice) com os ADRs críticos de acerto e animação.
- [ ] `/prototype` do combate núcleo (Nível 0), na Unity, com REPORT.md e o teste do fluxo Meshy → armadura modular.
- [ ] PROCEED → `/design-system` dos sistemas do Vertical Slice → `/create-architecture` → `/architecture-decision` (streaming, save, frame data, URP/orçamentos, animação) → `/architecture-review` → `/gate-check`.
- [ ] PIVOT → `/brainstorm` de novo com o que o protótipo ensinou.
- [ ] Depois do design e da arquitetura: `/vertical-slice` (Nível 1A) antes das sprints.
