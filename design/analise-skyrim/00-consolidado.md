# Análise do Skyrim: consolidado

Síntese das 8 análises desta pasta (2026-12-21), feitas por agentes especialistas em paralelo. É estudo do Skyrim como referência, não design do nosso jogo: o design sai do `/brainstorm`. Os números do Skyrim nas análises vêm de memória e estão marcados com `~` quando aproximados; confira antes de usar em balanceamento.

| # | Frente | Arquivo |
|---|---|---|
| 1 | Progressão e skills | `01-progressao.md` |
| 2 | Combate físico | `02-combate.md` |
| 3 | Magia | `03-magia.md` |
| 4 | Inimigos, IA e chefes | `04-inimigos-ia.md` |
| 5 | Itens, crafting e economia | `05-itens-crafting-economia.md` |
| 6 | Mundo e masmorras | `06-mundo-masmorras.md` |
| 7 | Narrativa e protagonista | `07-narrativa-protagonista.md` |
| 8 | Interface e controles | `08-interface-controles.md` |

## A essência do Skyrim em 5 linhas

1. **Você vira o que pratica:** sem classe; skills sobem com o uso, o nível é a soma delas, cada nível dá um perk.
2. **Vejo, vou:** quase tudo no horizonte é acessível, e a curiosidade é o motor do jogo.
3. **Masmorra como unidade de conteúdo:** entrada → combate crescente → armadilha → puzzle → chefe → baú → atalho de volta.
4. **Mãos independentes + três barras:** arma, escudo ou feitiço em cada mão; Vida, Magia e Estamina pagam tudo.
5. **Sistemas que se cruzam:** forja, encantamento e alquimia se alimentam, assim como furtividade e arco.

## O padrão que todas as frentes encontraram

O Skyrim é **largo e raso**. Ele oferece muita coisa, mas quase tudo para no primeiro nível de profundidade, e os sistemas sem teto se multiplicam até quebrar:

| Problema | Onde aparece | Frentes |
|---|---|---|
| Combate "mole": sem esquiva, parry, peso nem reação | Corpo a corpo, chefes, interface | 2, 4, 8 |
| Multiplicadores sem teto quebram o balanço | Furtividade x15+, teto de armadura de 80%, loop alquimia → encantamento → forja | 2, 5 |
| Magia de destruição não escala | Dano de feitiço quase fixo enquanto armas sobem com crafting | 3 |
| Escalonamento achata a sensação de poder | Leveled lists, mundo que cresce junto com o jogador | 1, 4 |
| Nível sobe por skills que não lutam | Alquimia e forja dão nível, criando a "armadilha de nível" | 1 |
| Chefes e masmorras genéricos | Chefe = inimigo comum com mais vida; masmorras repetidas | 4, 6 |
| Ouro perde valor em 5 a 10 horas | Entrada cresce, saídas poucas e finitas | 5 |
| Escolhas sem consequência e "escolhido" ignorado | Líder de todas as facções, missões radiantes repetitivas | 7 |
| Interface de controle portada ao PC | Inventário em lista, favoritos que pausam o jogo | 8 |

**Conclusão:** a oportunidade não é fazer um Skyrim maior. É fazer **um Skyrim menor e mais fundo**, que cabe no escopo de um dev solo e acerta exatamente onde o original falha.

## Onde as frentes convergem (recomendação conjunta)

1. **Manter o núcleo:** subida por uso, sem classe, três barras, mãos independentes, árvores de perks, masmorra com chefe e baú, "vejo e vou".
2. **Combate com peso:** esquiva, parry com janela de tempo, hit-stop, lock-on opcional, **barra de postura** nos inimigos (frentes 2, 4, 8).
3. **Chefes com partes:** pontos fracos condicionais, partes com vida própria, fases e telegrafia (estilo Monster Hunter e Shadow of the Colossus). O ponto fraco multiplica o dano de postura (2, 4).
4. **Elementos como fio que costura tudo:** 5 elementos (fogo, gelo, raio, vento, terra) e 10 fusões em tabela simétrica, um elemento por mão. Tags de status (Molhado, Queimando, Congelado), slots de runa nas armas, chefes com fraqueza elemental, masmorras com uma regra ligada a um elemento (3, 4, 5, 6). Interface: "segura, compõe, solta" (8).
5. **Mago e feiticeiro:** mago = erudito, grimório, feitiços preparados, custo estável. Feiticeiro = instintivo, afinidade de linhagem, fusões livres e mais fortes, barra de Sobrecarga com risco. Mesma tabela de fusões, custo extra baixo (3).
6. **Tetos e retorno decrescente** em tudo que multiplica: furtividade x3 ou x4, armadura `rating/(rating+K)`, bônus de crafting somados e com teto (2, 5).
7. **Magia escala com equipamento** (foco/grimório) para empatar com a arma no fim do jogo (3).
8. **Regiões com nível fixo**, não mundo que cresce junto com o jogador (1, 4).
9. **Escopo enxuto:** 10 a 12 skills, 60 a 100 perks que mudam comportamento, 15 a 25 feitiços, 4 tipos de arma mais magia, 4 tiers de material, 3 estações de crafting (1, 2, 3, 5).
10. **Narrativa barata e com peso:** protagonista com motivação e voz escrita fixas (sem dublagem) e aparência e build livres; 5 a 8 decisões de peso por flags; facções com exclusividade parcial (7).

## O MVP que as frentes desenham

- **1 região densa:** 1 cidade-hub, 3 ou 4 masmorras (cada uma com uma regra elemental), **1 chefe grande** com partes e ponto fraco, 6 a 10 pontos de interesse médios, 15 a 25 pequenos, 3 marcos verticais.
- **Os quatro estilos jogáveis:** guerreiro, arqueiro, mago, feiticeiro.
- **Combate:** espada de uma mão, duas mãos, arco, escudo, magia de fusão, esquiva, parry, postura.
- **Progressão:** 10 a 12 skills por uso, perks, três barras.
- **Crafting:** forja e runas elementais; alquimia simples com 6 a 8 poções fixas.
- **Interface:** HUD que some quando as barras estão cheias, bússola, roda radial em câmera lenta, inventário com filtros.
- **Cortar do MVP:** montaria, kill cams, primeira pessoa, combate direcional, missões radiantes.
- **Técnico (Unity 6):** dados em ScriptableObject, IA em máquina de estados hierárquica (HFSM), chefe com BossController (partes, fases), NavMesh por tamanho, masmorras em kit modular.

## Decisões para o senhor no brainstorm

As 40 perguntas das 8 frentes, reduzidas às que mudam o jogo:

1. **Combate:** reativo com peso (esquiva, parry, postura), estilo Crimson Desert e soulslike leve, ou simples como no Skyrim?
2. **Lock-on:** sim, opcional ou não?
3. **Câmera:** só terceira pessoa no MVP, ou primeira pessoa também?
4. **Progressão:** o que dá nível, só combate e magia ou todas as skills? Nível máximo fixo, ou sistema depois do teto?
5. **Escalonamento:** regiões com nível fixo, ou mundo que cresce junto com o jogador?
6. **Magia:** aceita os 5 elementos com 10 fusões? Fusão por mão, por roda ou por combo de teclas? Barra de magia ou recarga por tempo?
7. **Mago e feiticeiro:** aceita a distinção erudito × instintivo?
8. **Chefes:** o ponto fraco se descobre observando, ou o jogo indica? A escalada em monstros é central ou ocasional?
9. **Furtividade:** build completa ou só uma abertura de combate?
10. **Crafting:** com skill própria ou só por materiais e receitas? Durabilidade e reparo?
11. **Loot:** aleatório ou desenhado à mão (artefatos com história)?
12. **Protagonista:** tela em branco, ou com motivação e voz própria? Premissa: Forjador de Ruínas, Mensageiro sem Selo ou Dívida da Brasa (ver `07`), ou outra?
13. **Exploração:** quanto de marcador no mapa? Viagem rápida livre, só entre locais visitados, ou nenhuma?
