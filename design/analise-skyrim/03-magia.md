# Análise Skyrim 03 — Magia

Frente de estudo: sistema de magia de The Elder Scrolls V: Skyrim (mecânicas de gênero, nunca mundo/IP). Referências cruzadas: Magicka, Divinity: Original Sin 2, Dragon's Dogma, Avowed.

## 1. Como funciona

**As cinco escolas** (cada uma é uma habilidade que sobe de 15 a 100 com o uso):
- **Destruição**: dano direto. Fogo (dano + queima contínua, mais dano contra gelo/criaturas de gelo), Gelo (dano de vida + dano de vigor, desacelera/paralisa em níveis altos), Choque (dano de vida + dano de magia, ignora pouca coisa de resistência, bom contra magos). Inclui Runas, Muralhas e Feitiços de Cajado.
- **Restauração**: cura, proteção (Ward, Cura em área), afastar mortos-vivos, Guardião do Coração. É o "tanque mágico" do jogo.
- **Conjuração**: invocar criaturas e armas daédricas, reanimar cadáveres, aprisionar almas. Invocações duram ~60 s e consomem magia na hora, não por segundo.
- **Ilusão**: calma, fúria, medo, invisibilidade, silêncio, paralisia. Feitiços de efeito mental têm teto de nível do alvo (ex.: "afeta criaturas até nível X"), o que os torna obsoletos sem perks.
- **Alteração**: armaduras mágicas (Pele de Pedra, Pele de Ferro), telecinese, paralisia, detectar vida, transmutar, luz. Utilitária.

**Aprendizado**: tomos de feitiço (livros achados em masmorras, comprados de mercadores/instrutores ou dados por missões). Ler o livro ensina o feitiço na hora. Não existe "pesquisa" ou criação; há só colecionar. Treinadores vendem aulas (até 5 por nível de personagem) e sobem a escola.

**Níveis de feitiço**: Novato (Faísca, Cura Menor), Aprendiz, Adepto, Perito, Mestre. Cada nível exige a escola no valor mínimo para o perk correspondente reduzir custo ao usar. Sem o perk, o feitiço de nível alto custa muito e é ineficaz. O custo sobe de ~20 (Novato) a mais de 400+ (Mestre, ex.: Fúria do Dragão, Tempestade de Fogo).

**Tipos de conjuração** (cada feitiço tem um):
- **Concentração**: raio contínuo enquanto segura o botão, custo por segundo (Chama, Gelo Fino, Faísca). Bom para dano constante, ruim contra alvos que se movem rápido.
- **Disparo/projétil**: uma carga rápida ou de ~0,5 s (Bola de Fogo, Relâmpago em cadeia). Dano alto por custo.
- **Runa**: armadilha colocada no chão, detona ao alguém se aproximar.
- **Área/Muralha**: Muralha de Fogo/Gelo/Choque cria barreira persistente.
- **Auto (self)**: aplica em você (armaduras, invisibilidade, cura).

**Dual-casting**: segurar os dois botões (mãos) com o mesmo feitiço. Só com perk de cada escola (nível ~30–50 dependendo da escola). Efeito: ~2,8x de magnitude por 2x de custo, ou duração maior. O perk Impacto desordena o alvo (stagger) em feitiços de Destruição.

**Magia e regeneração**: barra de Magicka (base 100, sobe só com level-up/poções/itens). Regenera ~3% por segundo (sem combate), mais devagar em combate (cerca de metade). Perks de Restauração e anéis/amuletos ajudam, mas sem regeneração ou poções, o mago fica "seco" rápido. Poções de magicka e restauradores são o recurso essencial.

**Encantamentos vs feitiços**: o encantamento é o oposto da magia ativa: vira passivo ou carga. Armas encantadas gastam cargas (recarregadas com gemas de alma). Armaduras/joias encantadas dão buffs permanentes (reduzir custo de escola, aumentar dano, resistências). O jogador pode combinar um feitiço de efeito com um item (ex.: "Absorver Vida" na espada). É um fluxo de economia paralelo, onde o jogador troca ouro/almas por poder permanente.

**Elementos e efeitos secundários**: fogo queima (dano contínuo), gelo desacelera e esgota vigor, choque esgota magicka (anti-mago). Cada elemento tem alvo fraco: fogo vs mortos-vivos e criaturas de gelo; gelo vs criaturas de fogo; choque vs magos e Dwemer. As resistências de armadura e raça criam dinâmica mínima, mas na prática poucos inimigos fazem a leitura do elemento valer a troca.

**Escalonamento tardio (por que Destruição fica fraca)**: o dano de feitiço é fixo por nível de feitiço (ex.: Bola de Fogo ~ 40 dano), só sobe com perk (+25% por perk, tetos de +100% empilhando). Já inimigos escalam com o nível do jogador (leveled lists + dificuldade). Armas escalam via forja + poções de forja + encantos + perks, a ponto de ~10x. Sem acesso a esse "fator multiplicador", a magia fica para trás. A dificuldade Lendário agrava ainda mais.

**Gritos (Thu'um)**: sistema paralelo, não gasta magicka. Usam palavras de poder (3 por Grito), ganhas com almas de dragão e exploração de paredes. Recarga em tempo (~30–60 s), não energia. Papel: ferramenta de utilidade e burst (Fus Ro Dah, Fogo, Tempo Lento), disponível a todos, independentemente da build. Serve para garantir que um guerreiro tenha um "botão mágico", mas é limitado por cooldown.

## 2. Por que funciona

- **Liberdade de arquétipo**: o jogador escolhe, usa e evolui a escola por uso; não há classe. Isso incentiva experimentação e dá identidade à build.
- **Escolas legíveis**: cinco nomes, cinco papéis. O jogador entende em segundos o que é "Destruição" (dano) e "Restauração" (cura).
- **Mão esquerda/direita**: duas mãos independentes dão expressividade e combos simples (fogo na esquerda, cura na direita, ou espada + escudo mágico).
- **Pacing por tomos**: cada tomo é um item de recompensa pequeno, tangível, que o jogador "compra" ou descobre. Reforça exploração.
- **Concentração vs disparo**: dois ritmos (raio contínuo vs projétil) dão variedade táctil sem sistemas novos.
- **Dual-casting como pico de poder**: dá clímax a cada luta e recompensa perks.
- **Gritos**: dão a todos um "momento heroico", sem forçar quem não quer ser mago.

## 3. Problemas conhecidos

- **Destruição fraca no fim**: dano plano, perks lineares e inimigos que escalam. Mods populares: *Ordinator*, *Apocalypse – Magic of Skyrim*, *Mysticism*, *Adamant*, *Vokrii* (reformulam perks para escalar dano de magia, adicionam efeitos).
- **Custo alto, regeneração lenta**: o jogador vira "caixa de poção". *Magicka Regeneration* e perks de custo reduzido corrigem.
- **Poucos feitiços interessantes**: cerca de metade da lista é inútil ou repetitiva. *Apocalypse* adiciona 150+ feitiços novos com efeitos distintos.
- **Ilusão e Alteração com teto de nível**: dependem de nível do alvo; viram obsoletas. Mods removem o teto.
- **Sem combinação de elementos**: fogo e gelo não interagem (só fogo derrete gelo em ponto de design isolado). *Elemental Destruction* e *Mysticism* adicionam reação.
- **Sinergia com armas é fraca**: invocar arma é cosmético; mestre mágico não tem papel melee.
- **Encantamento quebrado**: encantar + forjar + poção cria loop de build que supera qualquer feitiço (famoso exploit de "forja infinita").
- **Pouco feedback visual**: muitos efeitos têm impacto fraco e pouca leitura de status no inimigo.
- **Conjuração sem controle**: o invocado age sozinho, sem comandos. Mods adicionam comandos.

## 4. Lições para Realm of Steel and Sorcery

### 4.1 Comparação com outros jogos de magia combinável

| Jogo | O que faz | O que aprendemos |
|---|---|---|
| **Magicka** | Até 5 elementos na mesma fila, combinados na hora. Fogo+Água = Vapor; Vida+Raio = ... Fogo-amigo punitivo. | Combinação por entrada, caos divertido; difícil de dominar sem fricção. |
| **Divinity: Original Sin 2** | Estados no terreno: óleo + fogo = incêndio, água + raio = eletrocutar. | Terreno e superfícies são o "sistema" que gera reação, não o feitiço. Muito lido, muito sistêmico. |
| **Dragon's Dogma** | Encantamento em arma (fogo/gelo/choque) + feitiços de grupo com o mago a cargo. | A magia é papel tático; encantar a arma conecta mago e guerreiro. |
| **Avowed** | Grimório como arma no slot (mão), com feitiços ligados a pontos de investimento; magia e arma ao mesmo tempo. | Magia e arma em pé de igualdade vale: o grimório ocupa uma mão e dá identidade ao estilo. |

### 4.2 Manter
- Cinco escolas legíveis, adaptadas ao nosso tema (ver abaixo).
- Evolução por uso (a magia sobe usando).
- Duas mãos independentes (mão da arma e mão da magia).
- Tomos como itens de recompensa e exploração.
- Tipos de conjuração (concentração, projétil, runa, área): dão variedade barata de implementar.
- Elementos com papel claro (fogo = dano contínuo, gelo = controle, choque = anti-armadura/anti-mago).

### 4.3 Melhorar
- Escalonamento: dano de magia deve escalar com nível da escola e atributos, e ser competitivo com arma no fim do jogo (ver pergunta 1).
- Dual-cast: dar um benefício claro (carga maior, área maior) sem custo linear.
- Reação elemental visível: o jogador vê o resultado (vapor, tempestade), não só número.
- Regeneração: dar ritmo (regenera mais em pausa, menos em combate), com ações que recarregam (golpe de arma, parry, kill) para integrar magia e arma.
- Poder de arma e magia no mesmo ritmo: o grimório/foco deve ser tão relevante quanto uma espada.

### 4.4 Evitar
- Teto de nível em feitiços de controle (use duração decrescente contra chefes, não imunidade).
- Loop de encantamento + poção + forja exploitável.
- Lista de 100 feitiços repetidos. Para um dev solo, 15 a 25 feitiços bem feitos bastam.
- Magia sem leitura: cada efeito precisa de VFX, SFX e estado visível no alvo.

### 4.5 Esboço: sistema de combinação de elementos (viável para dev solo)

**Elementos base (4 a 5)**: Fogo, Gelo, Raio, Vento, Terra (opcionais: Luz/Sombra como meta-elementos de cura/ilusão).

**Mecânica**: o jogador equipa um **núcleo elemental** em cada mão (ou no grimório). Segurar o botão carrega o elemento; segurar **dois elementos diferentes ao mesmo tempo** (um em cada mão) dispara uma **fusão** em vez de dois feitiços separados.

**Tabela de fusões (10 pares, uma tabela de dados)**:
- Fogo + Vento = **Tempestade de Chamas** (cone/área de fogo que se espalha).
- Fogo + Gelo = **Vapor** (nuvem que cega e reduz precisão).
- Fogo + Terra = **Magma** (poça no chão com dano contínuo).
- Fogo + Raio = **Plasma** (feixe perfurante, dano alto).
- Gelo + Vento = **Nevasca** (área de lentidão/congelamento).
- Gelo + Terra = **Estilhaço** (espinhos que causam sangramento).
- Gelo + Raio = **Supercondutor** (cadeia que salta entre alvos molhados/congelados).
- Raio + Vento = **Tempestade Elétrica** (múltiplos raios em área).
- Raio + Terra = **Pulso Sísmico** (atordoa e derruba).
- Vento + Terra = **Tormenta de Areia** (cega e causa dano em área).

**Implementação enxuta**: cada fusão é um ScriptableObject (prefab de VFX, dano, área, custo, tag de status). A lógica é uma tabela 5x5 simétrica lida em tempo de execução. Reação com o terreno/estado do inimigo (molhado, queimando, congelado) usa **tags de status** simples (Molhado, Queimando, Congelado, Atordoado) com regras do tipo "Molhado + Raio = dano x1,5 e cadeia". Isso dá a sensação de sistema D:OS2 sem simular superfícies.

**Pontos fracos de chefes**: cada chefe tem um elemento/fusão fraco e tags (ex.: casca de pedra quebra com Pulso Sísmico, núcleo de gelo derrete com Magma). Ligar magia à luta deliberada.

### 4.6 Distinção mago x feiticeiro

- **Mago (erudito, preparado)**: usa **grimório e tomos**. Aprende feitiços fixos, de escola, com **preparo**: escolhe uma "mão" de 4 a 6 feitiços antes de sair (rápido de trocar em acampamentos). Forte em fusões deliberadas, precisão e controle; mais custo e cooldown, dano alto e confiável. Evolui por escola e pesquisa de tomos (colecionar). Fraqueza: sem o grimório equipado, perde acesso.
- **Feiticeiro (instintivo, de sangue)**: magia vem do **corpo** (linhagem/pacto). Sem tomos, ganha **afinidade elemental** que muda com o uso. Lança de forma livre e improvisada, com fusões "espontâneas" mais fortes mas **instáveis** (risco de sobrecarga: dano a si mesmo ou ao ambiente, barra de Sobrecarga que enche com uso). Evolui por **uso e risco**, não por livros. Fraqueza: menos controle, menos feitiços de utilidade, mas combos mais rápidos e mais dano em explosões.

**Por que é barato**: os dois usam a mesma tabela de fusões. A diferença é a interface de acesso (mago = mão de feitiços preparados com custo estável; feiticeiro = elementos livres com barra de Sobrecarga). Uma única variável (estabilidade) distingue os dois, sem duplicar conteúdo.

### 4.7 Integração arma + magia
- Encantar arma com um elemento (estilo Dragon's Dogma): aplica tag de status ao golpe, preparando fusão.
- Golpes bem-sucedidos e parries recarregam magia (ex.: +5% por golpe).
- Foco/cajado/grimório como "arma" na mão com seu próprio set de golpes.

## 5. Perguntas de design para o dono decidir

1. **Escalonamento**: a magia deve ter dano próprio por nível da escola (como Skyrim) ou depender do equipamento (foco/grimório, como armas)? Qual é o alvo: igualdade exata com espada no fim do jogo, ou cada estilo ter vantagens situacionais?
2. **Fusão por entrada**: combinar elementos exige dois botões (um elemento por mão, simples), um menu/roda de elementos, ou combos de teclas estilo Magicka (mais caos, mais fricção)?
3. **Mago x feiticeiro**: aceitar a proposta (preparo com tomos vs instinto com sobrecarga), ou preferir que sejam a mesma classe com diferentes árvores de perks?
4. **Sistema de magia vs vigor/mana**: usar uma barra única de magicka com regeneração, ou ciclo de cooldown/carga (estilo Gritos) para evitar a "caixa de poção"?
5. **Quantas escolas e quantos feitiços** entram no lançamento (sugestão para dev solo: 4 elementos + 10 fusões + 10 a 15 feitiços utilitários/cura/invocação), e se invocação/ilusão ficam para depois.
