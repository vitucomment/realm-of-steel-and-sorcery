# Notas pré-brainstorm: Realm of Steel and Sorcery

Anotações da conversa de 2026-12-21, ponto de partida para o `/brainstorm`. Não é o documento de conceito: ele sai do brainstorm, em `design/gdd/game-concept.md`.

## O que Victor disse (nas palavras dele)

- RPG de ação e aventura de fantasia medieval, **single player** (não é MMO).
- **Terceira pessoa** (primeira pessoa também serve).
- Referência principal: **Skyrim**, também Crimson Desert. "Seguir como se fosse um Skyrim."
- Aba de magias, aba de itens, skills para evoluir, barras de **HP, estamina e magia**.
- **Evoluir a skill ou a árvore de habilidade usando ela.**
- Liberdade de build: **guerreiro, arqueiro, mago, feiticeiro**. Armas e magia em pé de igualdade, "o jogador escolhe a build e o jogo que quer jogar".
- Inimigos pequenos e grandes, evolução de nível, troca de equipamentos.
- Gostou das três ideias: **magia por combinação de elementos**, **poucas regiões densas** em vez de mapa gigante vazio, **chefes grandes com pontos fracos** como quebra-cabeça.

## O Skyrim por dentro (análise de design)

### A fantasia central
"Seja quem quiser, vá aonde quiser." Não há escolha de classe no início: **você vira aquilo que pratica**. Quem bloqueia muito vira tanque; quem se esgueira vira ladrão. A build nasce do jeito de jogar.

### Os loops
- **30 segundos:** combate em tempo real: atacar, bloquear, lançar magia, esquivar, administrar estamina e magia.
- **5 a 30 minutos:** ver algo no horizonte → ir até lá → explorar uma masmorra (inimigos, armadilhas, quebra-cabeça leve, chefe, baú) → saquear → voltar à cidade para vender, forjar e encantar.
- **Sessão:** pegar missões (história, facções, missões geradas), visitar cidades, subir skills.
- **Longo prazo:** nível do personagem, árvores de vantagens (perks), equipamento lendário, casas, seguidores.

### Atributos
Três barras: **Vida, Magia e Estamina**. A cada nível, o jogador escolhe +10 em uma delas. A estamina paga ataques fortes, corrida e bloqueio; a magia paga feitiços.

### Skills (o coração do sistema)
- 18 skills em três grupos:
  - **Guerreiro:** uma mão, duas mãos, arco, bloqueio, armadura pesada, forja.
  - **Ladrão:** armadura leve, furtividade, arrombamento, punga, persuasão, alquimia.
  - **Mago:** destruição, restauração, conjuração, ilusão, alteração, encantamento.
- **Sobe usando:** cada golpe de espada treina "uma mão", cada cura treina "restauração".
- **Nível do personagem = soma do progresso das skills.** Cada nível dá 1 ponto de vantagem.
- **Árvores de vantagens:** cada skill tem uma árvore. Um nó exige um nível mínimo naquela skill e o nó anterior. Ex.: "espadas causam sangramento".

### Combate
- Cada mão equipa algo independente: arma, escudo ou feitiço. Duas armas, espada e magia, magia nas duas mãos (o mesmo feitiço nas duas fica mais forte).
- Ataque forte gasta estamina; bloqueio e empurrão com escudo; ataque furtivo com multiplicador de dano; arco com tempo de tensão.
- Visão em primeira ou terceira pessoa, alternável.

### Magia
- Escolas de magia (destruição, cura, invocação, ilusão, alteração).
- Feitiço equipado na mão, alguns com carga; a magia regenera com o tempo.

### Criação (crafting)
- **Forja:** minério → lingote → arma ou armadura; melhorar equipamento.
- **Encantamento:** desfazer um item mágico ensina o encantamento; pedras de alma dão a energia.
- **Alquimia:** cada ingrediente tem 4 efeitos escondidos, descobertos ao comer ou misturar.
- As três se alimentam umas das outras.

### Itens e inventário
Limite de **peso**, espaços de armadura (cabeça, peito, mãos, pés, anel, colar), menu de favoritos para trocar rápido, menu que pausa o jogo.

### Mundo
- Mundo aberto feito à mão: poucas cidades grandes, centenas de pontos de interesse e masmorras, cada uma com chefe e baú no fim.
- **Facções** com histórias próprias (guerreiros, magos, ladrões, assassinos); a história principal é opcional.
- NPCs com rotina, seguidores, casas.
- Inimigos acompanham o nível do jogador, com um mínimo por região.

### A marca registrada
Os gritos de dragão são o diferencial do Skyrim, e são dele. **Precisamos do nosso:** a candidata é a magia por combinação de elementos.

### Os pontos fracos do Skyrim (oportunidades para nós)
- **Combate raso:** golpes sem peso, sem reação do inimigo. Crimson Desert e os soulslike fazem melhor.
- **Arqueiro furtivo domina tudo:** uma build ganha de todas as outras.
- **Magia de destruição fica fraca** no fim do jogo; guerreiro e ladrão escalam melhor.
- **Crafting quebra o balanço:** o ciclo alquimia → encantamento → forja cria itens absurdos.
- **Missões geradas repetitivas** ("vá matar o bandido X").
- **Escalonamento de nível:** o mundo cresce junto com você, e a sensação de ficar mais forte some.
- **Chefes genéricos:** a maioria é um inimigo comum com mais vida.

## O que levamos e o que não copiamos

| Levamos (mecânica de gênero) | Não copiamos (do Skyrim) |
|---|---|
| Skills que sobem com o uso, árvores de vantagens | Nomes, lugares, raças, deuses, história |
| Vida, Magia e Estamina | Dragões e gritos como mecânica central |
| Mãos independentes (arma, escudo, feitiço) | Interface, ícones, visual, música |
| Forja, encantamento, alquimia | Facções e missões com a mesma estrutura narrativa |
| Mundo aberto feito à mão, masmorras com chefe | |
| Primeira e terceira pessoa | |

## Realidade de escopo

O Skyrim levou cerca de 100 pessoas e anos de trabalho. Para um projeto de hobby, o MVP precisa ser uma **fatia**: uma região densa, uma cidade, 3 ou 4 masmorras, um chefe grande, 4 a 6 skills com árvores pequenas, os quatro estilos jogáveis (guerreiro, arqueiro, mago, feiticeiro) e uma criação simples (forja). O resto entra depois que o núcleo for divertido.

## Perguntas em aberto para o brainstorm

1. Câmera: terceira pessoa fixa, ou alternável como no Skyrim?
2. Combate: mais Skyrim (simples, acessível) ou mais Crimson Desert/soulslike (esquiva, peso, reação)?
3. Classe livre como no Skyrim (vira o que pratica), ou escolha inicial com liberdade depois?
4. Qual é a diferença entre "mago" e "feiticeiro" no nosso jogo?
5. Escalonamento: mundo que cresce com o jogador, ou regiões com nível fixo (sensação de ficar forte)?
6. Qual a nossa marca registrada: a magia por combinação de elementos? Outra?
7. Tom do mundo: sombrio, épico heroico, ou com humor?
8. Quanto peso tem a história: principal forte, ou exploração livre em primeiro lugar?
