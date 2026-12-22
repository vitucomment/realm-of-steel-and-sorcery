# Análise 08 — Interface, HUD, Menus, Câmera e Controles

Frente: como o Skyrim comunica informação e recebe input, e o que isso significa para *Realm of Steel and Sorcery* (RPG de ação em terceira pessoa, PC, Unity 6, dev solo). Copiamos mecânicas de gênero, nunca a identidade visual do Skyrim.

---

## 1. Como funciona

**HUD minimalista**
- Bússola no topo da tela com marcadores de local, missão e inimigos próximos (pontos vermelhos).
- Três barras (vida, magia, estamina) nas bordas/base. Elas só aparecem quando não estão cheias e somem sozinhas ao recuperar. Com a arma sacada, a barra de inimigo mira aparece no topo.
- Indicador de furtividade: um olho acima do retículo (oculto, detectado, em alerta) e o texto "Oculto/Detectado".
- Retículo de mira só aparece com arco, magia ou em modo furtivo. Há dicas contextuais ("Abrir", "Pegar", "Roubar") no centro da tela, ao olhar para o objeto.
- Notificações no canto superior esquerdo (item adquirido, missão atualizada, skill subiu).

**Menu radial / de pausa**
- O Tab (ou Start) abre um menu de pausa com quatro "quadrantes": Itens, Magia, Mapa, Habilidades. Navegação por setas, estilo cruz direcional, com o mundo congelado ao fundo.
- Itens: lista com categorias (armas, armaduras, poções, comida, ingredientes, livros, diversos), peso, valor e comparação de dano/armadura.
- Magia: abas por escola (Destruição, Restauração etc.), poderes e gritos.
- Habilidades: 18 skills como constelações no céu. Cada skill é uma constelação em que cada estrela é um perk. Subir de nível dá pontos de perk para gastar.
- Mapa: um modelo 3D do mundo, rotacionável e com zoom, com viagem rápida ao clicar num local já descoberto.
- Diário: missões ativas/concluídas, com marcação de qual rastrear na bússola e no mapa.

**Favoritos e atalhos**
- O jogador marca itens/magias como favoritos (tecla Q). O menu de favoritos é uma lista rápida que pausa o jogo.
- Teclas 1-8 (PC) ou direcional do controle equipam direto da lista de favoritos (hotkeys). Atalhos extras: "Equipar mão direita/esquerda" a partir do menu.

**Câmera**
- Primeira e terceira pessoa, alternadas com a tecla F (ou segurando-se a rolagem do mouse). Cavalgando, a terceira pessoa é mais usada.
- Terceira pessoa: câmera ao ombro, sem lock-on real; a mira é dirigida pelo centro da tela. Colisão de câmera com paredes é fraca.

**Controles**
- Teclado/mouse: WASD, clique esquerdo = mão direita, clique direito = mão esquerda (bloquear/magia), E = interagir, Shift = correr, Espaço = pular, Ctrl = esgueirar.
- Controle: RT = mão direita, LT = mão esquerda; ambos os gatilhos podem segurar ou atacar com magia/arma/escudo/tocha. Isso dá a ideia de "duas mãos independentes", base do dual casting.
- Segurar o ataque dá ataque poderoso; correr + atacar dá ataque de corrida.

**Feedback de combate**
- Números de dano não existem. O feedback é vermelho na barra do inimigo, câmera lenta nas mortes (kill cam), tremor, sons de impacto e sangue.
- Estados do jogador: bordas da tela avermelham em dano baixo, o coração acelera (áudio), a barra de estamina pisca quando esgota.

**Acessibilidade**
- Praticamente ausente no lançamento: legendas existem mas sem tamanho ajustável; sem modo daltônico; remapeamento de teclas básico. Dificuldade ajustável a qualquer hora, o que é a principal "acessibilidade" real.

---

## 2. Por que funciona (intenção de design)

- **Imersão acima de informação.** Esconder barras cheias deixa a tela limpa e faz o mundo ser o foco. O jogador sabe que "tudo certo" é quando não há nada na tela.
- **Menu como pausa narrativa.** Quando o menu pausa o mundo, o jogador gerencia sem pressão e a tomada de decisão fica confortável. A pausa é a "segurança" que sustenta a liberdade de build.
- **Skills em constelações.** Metáfora fácil de lembrar, boa estética e uma pista de progresso visual (a constelação se acende). Dá sensação de "mapa do meu personagem", não de planilha.
- **Bússola em vez de mini-mapa.** Obriga a olhar o mundo e a descobrir. Reforça a exploração com pontos de interesse que "chamam" sem puxar a atenção para um canto da tela.
- **Duas mãos nos gatilhos.** Mapeamento direto e físico: cada mão do personagem é uma mão do jogador. Cria expressividade (espada + escudo, magia + magia, espada + magia) sem nenhum menu em combate.
- **Favoritos/hotkeys.** Compromisso entre liberdade (centenas de itens) e fluidez (poucas ações em combate). Lei de Hick: reduz as opções visíveis a um conjunto curado pelo jogador.
- **Retículo contextual e dicas no olhar.** Afforance diegética: o mundo "pergunta" o que fazer quando você olha para o objeto, sem poluir.
- **Dificuldade ajustável sempre.** Remove frustração sem o jogo julgar o jogador.

---

## 3. Problemas conhecidos

**Inventário e menus (a crítica mais famosa)**
- O menu original foi pensado para controle: listas longas e pequenas, sem ordenação por coluna, sem busca, sem comparação clara de valor/peso. No PC, o mouse mal funciona.
- Muito espaço vazio e fonte grande, mostrando poucos itens por tela. Não dá para ver peso, valor e razão valor/peso lado a lado.
- Não há ordenação por categoria personalizada, e o jogador vive vendendo "lixo" por ordem alfabética.
- **SkyUI** (mod mais baixado) corrige: colunas ordenáveis, busca, filtros, mais itens por tela, ícones de categoria, menu de favoritos melhor, MCM (menu de configuração de mods). Virou quase obrigatório; a lição é que o menu base falhou no PC.
- Outros mods populares: *Better Dialogue Controls*, *moreHUD* (mostra info de inimigos/objetos), *Dear Diary*, *Wheeler* (menu radial de favoritos), *Immersive HUD* (esconde mais elementos), *A Quality World Map* (mapa mais legível).

**Favoritos**
- Lista de favoritos única, sem categorias, ordenada por inserção. Fica enorme e lenta de usar em combate; as hotkeys 1-8 são limitadas e precisam ser reatribuídas à mão.
- O menu de favoritos *pausa* o jogo, o que quebra o ritmo de combate para quem tem muitos feitiços.

**Mapa e diário**
- O mapa 3D é bonito, mas difícil de ler em relevo (montanhas escondem locais) e sem marcadores personalizados. O diário mistura missões antigas e novas, e o rastreio de várias missões é confuso.

**Câmera**
- Terceira pessoa sem lock-on exige mirar manualmente com a câmera, o que pesa em combate corpo a corpo. A câmera atravessa paredes em lugares apertados e a transição 1ª/3ª pessoa é abrupta. Sem ajuste fino de FOV no menu (só por console).

**Feedback de combate**
- Pouco legível: sem números de dano, a diferença entre uma espada boa e uma ruim é difícil de sentir. Hit-stop e animações de reação inconsistentes tornam difícil saber se o golpe "pegou". Inimigos podem não reagir ao golpe leve.
- Poucos telegrafamentos dos ataques inimigos (animações que não avisam bem); Elden Ring resolve isso com *wind-up* claro.

**Acessibilidade**
- Sem opção de tamanho de fonte/legenda no lançamento, sem modo daltônico, sem alternância de segurar/apertar, remapeamento limitado no controle. Elementos de texto pequenos em TVs.

---

## 4. Lições para Realm of Steel and Sorcery

### Comparação rápida

| Jogo | HUD | Controles/câmera | O que levar |
|---|---|---|---|
| Elden Ring | Barras fixas, discretas, números de dano opcionais, indicador de arma/magia na base | Lock-on, esquiva, atalho de itens em cruz direcional | Telegrafamento claro, lock-on opcional, slots rápidos |
| The Witcher 3 | HUD completo com mini-mapa, toxicidade, sinais em roda | Roda de sinais (segurar para escolher), câmera de terceira pessoa com lock-on suave | Roda radial *em câmera lenta* para escolher habilidades |
| Crimson Desert | HUD mais rico de ação e cenas de combate encadeado | Ação rápida com combos e interação contextual | Combos e contexto — dados públicos limitados, tratar com cautela |

(Crimson Desert: informação pública sobre a interface final é limitada; use só como referência de ritmo de ação.)

### Manter
- **HUD que some quando cheio**, com três barras (vida, estamina, magia). Condiz com o pedido do dono.
- **Bússola** no topo com marcadores de missão, em vez de mini-mapa.
- **Duas mãos independentes** (direita/esquerda) como núcleo do esquema de combate.
- **Dicas contextuais** ao olhar para o objeto.
- **Pausa no menu** para gerenciar inventário, magia, mapa e skills.
- **Dificuldade ajustável a qualquer momento.**

### Melhorar
- **Inventário usável desde o dia 1**: colunas ordenáveis, busca, filtros, comparação de equipamento e razão valor/peso (a lição do SkyUI). Planeje isso na primeira versão, não como mod.
- **Árvore de skills** em constelação ou algo equivalente, mas com *zoom/busca*, e descrição do perk visível sem sair da tela.
- **Favoritos como roda radial** (Wheeler, Witcher 3) com *câmera lenta* em vez de pausa total, e com *páginas* (ex.: Armas, Magias, Itens).
- **Lock-on opcional** na terceira pessoa, com troca de alvo e mira livre para arco/magia.
- **Feedback de combate legível**: hit-stop curto, números de dano *opcionais*, barra de poise/stagger, telegrafamento dos inimigos.
- **Mapa 2D estilizado** com opção de camada de relevo, marcadores personalizados e filtros.
- **Diário** com abas (principal, secundárias, concluídas) e rastreio claro.

### Evitar
- Menus pensados só para controle e portados ao PC (lista longa e fonte grande).
- Favoritos em lista única sem categorias.
- Câmera sem colisão decente ou sem ajuste de FOV.
- Acessibilidade como "depois". Em Unity 6 com UI Toolkit, escala e fontes são baratas de fazer cedo e caras de consertar depois.
- Depender de cor para informação (vida/magia/estamina diferenciadas só por cor).

### Esboço de HUD (tela 16:9)

```
+--------------------------------------------------------------+
|                 [ N ---- bússola ---- ]                      |
|  [notificações]            [barra do inimigo mirado]         |
|                                                              |
|                                                              |
|                         ( retículo )                         |
|                         [olho: furtivo]                      |
|                                                              |
|  [Vida ======]                          [mão E] [mão D]      |
|  [Estam =====]                          [slot de elemento]   |
|  [Magia =====]                          [item rápido]        |
+--------------------------------------------------------------+
```

- Barras no canto inferior esquerdo, que somem quando cheias; a estamina e a magia mostram um ícone distinto (forma + cor) para não depender só de cor.
- Canto inferior direito: ícones das duas mãos (arma/magia equipada) e o "slot de elemento" que mostra a combinação atual.
- O mini-painel de elementos só aparece quando o jogador está compondo uma magia.

### Esquema de controles proposto

**Teclado e mouse**

| Ação | Tecla |
|---|---|
| Mover / Correr / Esgueirar | WASD / Shift / Ctrl |
| Mão direita (ataque) | Clique esquerdo (segurar = ataque forte) |
| Mão esquerda (escudo/magia) | Clique direito |
| Esquiva | Espaço (ou Alt) |
| Interagir | E |
| Lock-on / trocar alvo | Botão do meio do mouse / rolagem |
| Roda de favoritos | Segurar Q (câmera lenta) |
| Elementos | Teclas 1, 2, 3, 4 (um elemento por tecla) |
| Menu (itens/magia/mapa/skills) | Tab |
| Alternar câmera | V (opcional; o padrão é terceira pessoa) |

**Controle**

| Ação | Botão |
|---|---|
| Mão direita / esquerda | RT / LT (RB/LB para ataque forte/bloqueio) |
| Esquiva | B |
| Interagir | X |
| Lock-on | R3 |
| Roda de favoritos | Segurar Y (câmera lenta) |
| Elementos | Direcional (4 elementos); ou X/Y/B/A com LB segurado |
| Menu | Start |

### Como combinar elementos em combate

Proposta (a decidir pelo dono): **"compor segurando, soltar para lançar".**
1. O jogador segura o botão da mão esquerda (magia) e aperta 1 a 2 teclas de elemento em sequência (ex.: Fogo + Terra).
2. O slot de elemento mostra a combinação ao vivo (ícones + nome da magia resultante).
3. Soltar o botão da mão esquerda lança a magia composta; a combinação vira *atalho recente* (últimas 3 combinações ficam numa mini-lista para repetir com um toque).
4. Combinações usadas muito podem ser *favoritadas* na roda de favoritos para evitar recompor.

Isso mantém a ação rápida (poucos toques), é legível (o painel mostra o resultado) e reaproveita as mãos como no Skyrim. Falta definir quantos elementos há e se a ordem importa (ver perguntas).

---

## 5. Perguntas de design para o dono decidir

1. **Combinação de elementos: direta ou em duas etapas?** Opção A: segurar o botão e apertar elementos (rápido, tipo "combo"). Opção B: usar uma roda radial em câmera lenta para escolher a combinação (mais legível, mais lento). Recomendação: A para combate, B para organizar favoritos. Qual prefere?
2. **Lock-on obrigatório, opcional ou ausente?** Skyrim não tem; Elden Ring e Witcher 3 têm. Para um jogo de terceira pessoa com arqueiro e mago, recomendo lock-on opcional com mira livre.
3. **O jogo pausa ao abrir o menu de favoritos, ou usa câmera lenta?** Pausa total é mais acessível; câmera lenta mantém tensão. Recomendação: câmera lenta configurável, com pausa como opção.
4. **Primeira pessoa entra no escopo?** Terceira pessoa apenas simplifica câmera, animação e HUD para um dev solo. Primeira pessoa dobra o trabalho de animação e colisão. Recomendação: só terceira pessoa na primeira versão.
5. **Qual nível de acessibilidade queremos desde o início?** Mínimo (remapeamento, escala de UI, legendas, daltonismo, alternar segurar/apertar) é barato em Unity 6 se planejado cedo. Quer fechar esse mínimo agora como requisito?
