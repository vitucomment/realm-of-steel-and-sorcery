# Análise Skyrim 05: Itens, Equipamento, Crafting e Economia

> Frente: itens, equipamento, crafting e economia de The Elder Scrolls V: Skyrim.
> Objetivo: extrair mecânicas de gênero para "Realm of Steel and Sorcery". Nada do mundo ou IP (nomes de materiais, lore) será reutilizado.
> Os números abaixo vêm de conhecimento de memória do jogo base (versão 1.9 / Special Edition) e podem variar levemente entre versões. Itens marcados com (~) são aproximados.

---

## 1. Como funciona

### 1.1 Armas e armaduras

- **Armas**: espada, machado de guerra, maça, adaga (1 mão); montante, machado grande, martelo de guerra (2 mãos); arco e besta (à distância). Cada categoria cai em uma skill (Uma Mão, Duas Mãos, Arqueria).
- **Armaduras**: pesada e leve, cada uma com sua skill. Slots: elmo, peitoral, luvas, botas, escudo, mais amuleto e dois anéis. Total: 5 peças físicas + 3 joias.
- **Tiers de material (armas)**, dano base de espada de uma mão (~): ferro 7, aço 8, anão 9, élfico 10, orcish 11, vidro 12, ébano 13, daédrico 15. Cada tier exige perk de Forja para melhorar, e o jogador só chega a ele com nível de skill + perk.
- **Armadura**: o que importa é a soma da Classificação de Armadura (AR). O teto de dano evitado é 80% (AR ~567 efetivo). Pesada tem AR maior e peso alto; leve tem AR menor e peso baixo; o perk de conjunto completo dá bônus.
- **Qualidade**: item comum, fino, superior, épico, lendário, via melhoria na forja ou tempero na bancada. Melhoria máxima depende do nível de Forja, não do material.

### 1.2 Loot

- **Listas de nível (leveled lists)**: o item que um baú, inimigo ou loja pode entregar depende do nível do jogador no momento em que a célula é gerada. Em nível 1 o baú dá ferro; em nível 30+ dá vidro. Há um piso e um teto por lista (o "multiplicador de dificuldade" mexe nisso).
- **Baús de chefe e masmorra**: tem um baú final com uma lista especial (item encantado aleatório + ouro + poção). É o motivador de limpar masmorras.
- **Itens únicos/artefatos**: cerca de duas dezenas de artefatos com nome, efeito próprio e quest dedicada (ex.: uma maça que invoca, uma máscara que muda efeito conforme você progride). São o loot "memorável" e raramente são os mais fortes em número bruto.
- **Encantados aleatórios**: o jogo cria itens com um encanto escolhido de uma lista e valor ligado ao nível. Muito loot é lixo vendável.

### 1.3 Forja

- **Cadeia**: minério (veia de mineração, pick) -> lingote (fundição) -> item (forja) -> melhoria (esmeril/bancada).
- **Materiais**: ferro, aço (ferro + carvão), prata, ouro, anão, élfico, vidro etc. Cada um exige uma fonte ou compra.
- **Melhoria**: usa 1 lingote por melhoria (quantidade escala por peça). O ganho de dano/AR cresce em degraus ligados ao nível de Forja. Skill de Forja sobe ao criar e melhorar.
- **Armadilha**: criar itens de ferro/couro dá muita experiência de skill barata. Subir Forja a 100 antes do nível 20 era trivial, o que quebra o pacing.

### 1.4 Encantamento

- **Desfazer para aprender**: desencantar um item na bancada ensina o efeito de forma permanente (só um efeito por item). Isso gera um catálogo próprio que o jogador usa para encantar qualquer outro.
- **Pedras de alma**: pequena, média, grande, magnífica, "negra" (para alma humana). A pedra define a magnitude máxima do encanto: pedra maior, efeito mais forte. Arma encantada gasta carga ao acertar; recarrega com outra pedra.
- **Armadura/joias**: encantos de efeito constante, sem carga. É aí que o jogo quebra (ver 1.6).
- **Limites**: 2 encantos por item (com perk) e cada um escala com a skill Encantamento (cap de 100% + 20% de poções etc. no modo "sem limite").

### 1.5 Alquimia

- **Estrutura**: cada ingrediente tem 4 efeitos. Misturar 2 a 3 ingredientes que compartilham um efeito cria a poção/veneno.
- **Descoberta**: o jogador só vê o primeiro efeito de cada ingrediente ao comer, o resto exige experimentar combinações ou comer mais vezes. Há perks e livros para acelerar. Isso é o "puzzle de descoberta" do jogo.
- **Coleta**: ingredientes crescem em plantas/animais espalhados pelo mundo. Receber ingrediente de graça por exploração é parte do loop de caça.
- **Forças**: restaurar saúde/mana/estamina em quantidade alta, venenos, e "ressaltar" poções de fortalecimento (Fortify) que viram combustível do loop quebrado.

### 1.6 O loop quebrado (alquimia -> encantamento -> forja)

- Poção de **Fortificar Forja** (alquimia) melhora a bancada; com ela, você cria itens melhores; com itens melhores encanta-se **Fortificar Alquimia**; com isso fazem-se poções que fortalecem mais Forja. O ciclo cresce sem teto prático.
- Resultado: equipamento (armas e armaduras) com dano e AR muito além do resto do jogo. Os níveis efetivos de monstro não acompanham e o combate vira trivial.
- **Qualidade de vida não prevista**: a Bethesda deixou o ciclo assim e a comunidade o chama de "exploit canônico". Dentre tantos jogos, este é o exemplo mais famoso de **feedback positivo não limitado** em design de economia.

### 1.7 Ouro, comerciantes, peso, casas

- **Ouro**: única moeda. Valor de venda de um item depende do valor base, da skill de Oratória e perks, e do ouro disponível do comerciante.
- **Comerciantes com ouro limitado**: cada lojista tem cerca de 500 a 1000+ de ouro (~) que reabastece a cada 2 dias de jogo. Não compra além disso; é um sumidouro/limitador natural da faucet de vendas.
- **Peso e carga**: carga padrão 300 (+ stamina e perks). Passou do limite, o jogador fica sem correr (sobrecarregado). Armaduras pesadas e minérios gordos ocupam muito espaço.
- **Casas e armazenamento**: comprar casa (5.000 a 25.000 ouro ~) dá baús, manequins, bancadas, estantes. É o principal sumidouro de ouro de médio prazo.
- **Companheiros** carregam itens: mais um truque de gestão de peso.

### 1.8 Faucets e sinks de ouro

| Faucet (entrada) | Sink (saída) |
|---|---|
| Loot de masmorras | Casas e mobília (grande, mas finito, uma vez só) |
| Venda de itens (limitada pelo ouro do comerciante) | Compra de armas/armaduras/poções (opcional) |
| Quests e recompensas (cresce com nível) | Treinar skills (custo cresce, mas tem limite de 5 por nível) |
| Roubo, pickpocket, recompensa de bandidos | Multas de crime, subornos, serviços (cavalo, carruagem, espadachim contratado) |

- **Por que o ouro perde valor**: a faucet cresce com o nível (listas de nível, contratos), enquanto os sinks são poucos, **finitos** (casa comprada uma vez, skill treinada com limite) e opcionais. Com 5 a 10 horas o jogador tem tudo que quer comprar. Depois disso é acúmulo de ouro sem uso: inflação por falta de sumidouro.

---

## 2. Por que funciona (intenção de design)

- **Loot por nível**: garante que todo baú tenha algo adequado e que o jogador sinta progresso visível. É recompensa de razão variável (variable ratio), a mais viciante, aplicada a cada baú.
- **Artefatos com quest**: o item vira história. Dão memória e motivo para ir a lugares específicos, sem exigir poder bruto.
- **Forja/encantamento/alquimia como skills de uso**: aprendem-se fazendo e o jogador "investe" em um ofício como em uma classe. Atende à fantasia de "artesão" e permite builds não-combatentes.
- **Desfazer para aprender**: transforma loot em conhecimento. Todo item encantado tem dupla função (usar, vender, ou estudar). Evita que loot raro seja só lixo vendável.
- **Alquimia com efeitos escondidos**: cria curiosidade e descoberta. Experimentar misturas dá sensação de pesquisa; o jogador mesmo descobre o jogo.
- **Peso**: gera decisões de mochila (o que deixar para trás) e um ritmo natural de volta à cidade, que alimenta a venda de itens.
- **Comerciante com ouro limitado**: impede o jogador de converter 100% do loot em ouro em uma única visita; segura a faucet de curto prazo.
- **Casas**: dão meta de longo prazo e sensação de pertencimento. Funcionam como sink aspiracional.
- **Liberdade de build**: itens de todas as categorias servem a qualquer estilo, e o equipamento define o estilo visual do personagem (fantasia de poder visível).

---

## 3. Problemas conhecidos

1. **Loop quebrado alquimia/encantamento/forja** (1.6): maior crítica. Mods populares: *Skyrim Revamped / Requiem* (reescreve perks e limita o loop), *Ordinator* (rebalanceia árvores), *Cutting Room Floor/Unofficial Patch* (corrige parte), mods "sem Fortify Restoration loop" que impõem teto em % de fortalecimento.
2. **Ouro sem sentido no meio/fim do jogo**: sinks insuficientes. Mods: *Gold Sink*, *Bethesda-like Hearthfire extras*, *Better Merchants*, *Economy Overhaul* (preços dinâmicos, impostos, upkeep de casas).
3. **Loot lixo**: baús entregam dezenas de adagas de ferro e pratos. O jogador passa horas vendendo lixo. Mods: *Loot and Degradation*, *Immersive Loot*, filtros de qualidade e *Better Loot*; listas de nível reescritas em *Requiem* e *Skyrim Immersive Creatures* ajudam.
4. **Escalonamento de nível torna os tiers irrelevantes**: o tier "daédrico" aparece no nível 40 como baú comum, e o salto de dano entre tiers é pequeno comparado ao ganho da Forja. Escolher o material fica quase decorativo.
5. **Poucas armaduras/armas realmente únicas em mecânica**: o "efeito" quase sempre é número maior. Armas especiais (artefatos) raramente mudam como se joga.
6. **Peso mal calibrado**: ou irrelevante (com truques) ou irritante. Mods: *Skyrim Realistic Carry Weight*, "sem peso" e "peso por categoria".
7. **Desfazer para aprender pouco útil**: uma vez aprendido o catálogo, o resto do loot encantado fica sem uso. Quebra de interesse em encantados aleatórios.
8. **Alquimia pouco recompensadora**: apenas a descoberta é interessante; depois de aprender tudo, vira planilha. Mods exibem receita e dão interface melhor (*Alchemy Plus*).
9. **Armazenamento por baú**: milhares de itens, UI lenta, ordenação fraca. Mods: *SkyUI* e sistemas de "stash" central, muito pedidos.
10. **Companheiro como mula** vira exploit leve, sem custo.

---

## 4. Lições para Realm of Steel and Sorcery

### 4.1 Manter

- **Loot com razão variável** em baús e inimigos, ligado ao nível/região.
- **Artefatos com origem narrativa** (boss, masmorra, quest), em número pequeno (10 a 15).
- **Desfazer para aprender** (ou variação): transforma loot em conhecimento permanente.
- **Peso/carga leve** como limitador de ritmo, mas barato de implementar.
- **Ouro de comerciante limitado** com reposição periódica.
- **Casa/base** como meta de longo prazo.

### 4.2 Melhorar

- **Tiers de material**: em vez de 8 materiais lineares, usar **4 tiers** (ex.: ferro, aço, liga rara, metal de chefe), onde cada salto muda o gameplay (novo slot de runa, resistência elemental, peso diferente), não só um número.
- **Integração com magia elemental**: armas/armaduras com **slots de elemento** que combinam com o sistema de combinação de elementos (ex.: arma de aço com cristal de fogo, magia de gelo reage). Ponto de ligação natural com a ideia já aprovada.
- **Armas com pontos fracos de chefe**: chefes grandes pedem tipos de arma/dano específicos (corte, perfuração, impacto, elemento). Isso dá razão real para trocar equipamento e para ter um arsenal.
- **Teto duro de poder**: todo multiplicador de fortalecimento tem soma limitada e aditiva (não multiplicativa) para impedir o loop.

### 4.3 Evitar

- Loops de feedback entre crafts (poção que melhora o craft que melhora a poção).
- Loot lixo em massa: usar poucos itens, mas relevantes.
- Oito materiais lineares só trocando números.
- Ouro sem destino após 5 horas.

### 4.4 Crafting enxuto viável para dev solo

Apenas **3 estações**, tudo por UI única (ScriptableObjects no Unity):

1. **Forja**: receita = materiais de região + pedaço de chefe -> arma/armadura base. Melhorar = 3 níveis por item (consumo de material crescente). Sem skill de Forja: o limite é o **material** disponível, não a skill. Menos um sistema para balancear.
2. **Runas/Encantamento**: encaixes (1 a 2 por item) que recebem **runas elementais** (fogo, gelo, raio, terra etc.). Runas obtidas por desmontar loot (a versão enxuta do "desfazer para aprender") e de chefes. Runa instalada pode ser trocada com custo pequeno; não há cargas nem pedras de alma.
3. **Poções simples**: 6 a 8 receitas fixas (vida, mana, estamina, resistência elemental), ingredientes de 6 a 8 plantas por região, **sem efeito oculto**. A descoberta pode ficar em "receitas encontradas no mundo". Limitar uso: **máx. 3 poções ativas** e recarga entre usos.

Regra de ouro: **sem skill de crafting separada**. O progresso vem de itens e materiais encontrados, não de grind. Mantém a liberdade de build e tira o risco de level-up exploit.

### 4.5 Economia com sumidouros reais

Faucets: ouro de inimigos (leve), venda de loot, recompensas de quest, chefes (alto, único).
Sinks propostos (todos **recorrentes** ou com **escala**, não só pontuais):

| Sumidouro | Descrição | Tipo |
|---|---|---|
| Reparo de equipamento | Durabilidade leve; consertar custa ouro e escala com tier | Recorrente |
| Melhorar/encaixar runas | Ouro + material, custo cresce por nível de melhoria | Escalado |
| Reagrupar/reforjar | Trocar runa ou refazer um item custa ouro | Recorrente |
| Casa e upgrades da base | 4 a 5 níveis com custo crescente (armazém, bancada, manequim) | Finito, mas longo |
| Viagem rápida | Taxa pequena por viagem a regiões distantes | Recorrente |
| Treinadores/mestres de arma | Ensinam golpes e magias com preço crescente | Escalado |
| Impostos/multas | Morte ou crime com perda parcial de ouro (ex.: 10%) | Recorrente |

- **Regra de controle**: a faucet total por região deve ser ~**70 a 80%** da soma dos sinks "razoáveis" daquela região, para sempre existir algo para comprar.
- **Comerciante com ouro limitado** + **preço de compra do comerciante = 40% do valor** e **preço de venda = 100%+**; spread grande segura inflação.
- **Teto de carga leve + armazenamento central** na base (baú único compartilhado, para não sofrer com UI de dezenas de baús).
- **Métrica para acompanhar**: ouro acumulado versus ouro gasto por hora; se o stock passa de ~3x o preço do próximo upgrade, falta sumidouro.

### 4.6 Escopo

- Estimativa: 4 tiers x 6 tipos de arma + 4 conjuntos de armadura + 10 artefatos + 8 runas + 8 poções. Cabe em dados (ScriptableObject) e reaproveita modelos com variações de cor/emissivo.
- Entregar em ordem: loot e equipar -> forja -> runas -> poções -> economia/sinks.

---

## 5. Perguntas de design para o dono decidir

1. **Skill de crafting ou sem skill?** Mantemos Forja/Encantamento como skills que sobem com uso (fiel ao estilo Skyrim, mais sistema), ou crafting sem skill, limitado só por materiais e receitas (mais simples e à prova de exploit)? Recomendação: sem skill.
2. **Durabilidade e reparo?** Equipamento quebra e exige reparo (sumidouro recorrente, mas pode irritar) ou apenas melhora/troca, sem desgaste?
3. **Peso e carga?** Limite de peso com sobrecarga, limite por número de slots, ou sem limite e confiar no armazenamento? Cada opção muda o ritmo de ir e voltar à cidade.
4. **Loot aleatório vs. fixo?** Equipamento com encantos aleatórios por nível (fábrica de loot, razão variável) ou itens desenhados à mão por região/chefe (menos horas de jogo, mais identidade)? A escolha afeta muito o trabalho do dev solo.
5. **Quanto de poder vem do equipamento vs. da progressão do personagem?** Se o equipamento dominar, o jogo vira corrida por loot; se for pouco, trocar peça perde sentido. Qual proporção queremos (ex.: 50/50)?
