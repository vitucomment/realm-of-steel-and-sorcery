# Análise Skyrim 02 — Combate Físico

Escopo: corpo a corpo, mãos independentes, bloqueio, arco, furtividade, armaduras, câmera, feedback e dificuldade. Magia e progressão têm análises próprias. Números abaixo vêm do jogo base (versão Special Edition, sem mods); valores aproximados estão marcados com "~".

---

## 1. Como funciona

### 1.1 Estrutura de mãos independentes
- Cada mão (esquerda e direita) é um slot de equipamento próprio. O botão esquerdo do mouse/gatilho esquerdo age na mão esquerda; o direito, na direita.
- Combinações possíveis: arma de uma mão + escudo; arma + arma (dual-wield); arma + feitiço; feitiço + feitiço; arma de duas mãos (ocupa as duas); arco/besta (duas mãos); mãos vazias (punhos).
- Equipar é feito por menu de favoritos (pausa o jogo), o que cria um ritmo de "troca fora do fluxo de ação".

### 1.2 Ataques corpo a corpo
- **Ataque normal:** clique rápido. Cada arma tem velocidade (adaga rápida, espada média, machado/martelo lento) e alcance (lança/alabarda mais longo).
- **Ataque forte (power attack):** segurar o botão. Dano ~2x o normal (varia por arma/perk), custa bastante mais estamina e tem animação mais longa. Existem variações por direção do movimento (frente, lateral, trás, parado) — cada uma com animação diferente e efeito diferente: o forte parado costuma ter golpe mais pesado; o lateral atinge em arco e acerta vários inimigos (com perk).
- **Combo:** ataques normais encadeiam em sequência fixa de animações; não há sistema real de combos, apenas cadência.
- **Estamina:** ataques normais custam pouco; ataques fortes custam muito (algo como 2 a 3 vezes mais, dependendo do peso da arma). Estamina zerada impede o ataque forte e a corrida, mas não o ataque normal (o normal continua disponível, só mais lento em alguns casos). Estamina regenera sozinha quando parado, mais devagar ao correr, e não regenera durante o bloqueio sustentado.
- **Dano da arma:** dano base da arma × multiplicador de skill (a skill sobe o dano em até 2x com os perks e 100 pontos) × perks × bônus de encantamento/forja. Dano de armas de duas mãos é bem maior por golpe, mas muito mais lento. Dual-wield: dano por golpe ~ menor, ataque mais rápido, e o ataque forte duplo (perk) é o ponto alto.
- **Golpes finais (kill moves/kill cams):** com chance (~poucos por cento na base, mais com perks de crítico), o último golpe dispara uma câmera cinematográfica; é puramente visual e não altera o resultado. Usa câmera em terceira pessoa temporariamente.
- **Críticos:** vindos de perks/encantamento; adicionam dano extra fixo ou percentual, sem animação especial própria além dos kill moves.

### 1.3 Bloqueio, parry e empurrão
- **Bloqueio:** segurar o botão da mão esquerda (ou da mão com escudo) reduz o dano recebido. Com escudo, a redução base é alta (~50% antes de perks) e sobe com a skill de Bloqueio e o tipo de escudo (leve/pesado, via armadura). Sem escudo, a arma bloqueia, com eficiência menor.
- O bloqueio consome estamina proporcional ao dano absorvido; sem estamina o jogador "quebra a guarda" e sofre o golpe com stagger.
- **Bloqueio com tempo certo (timed block):** não existe janela de parry real de ação. Um perk da árvore de Bloqueio faz o bloqueio no início do golpe atordoar o atacante (~ "deflexão"), mas é consequência de perk, não de habilidade do jogador.
- **Empurrão (bash):** apertar o ataque com a mão esquerda enquanto bloqueia. Causa stagger no inimigo (e pouco dano, com perks mais). Custa estamina; é a principal ferramenta de "abertura" para o jogador. Um bash forte (segurar) derruba o inimigo com perk.
- Inimigos grandes (gigantes, dragões) não sofrem stagger com bash comum; o stagger é por categoria de inimigo, não por barra de postura.

### 1.4 Arco e flecha
- Puxar a corda: segurar o botão. A tensão leva ~1s para o máximo (varia com a skill e o tipo de arco; arcos longos/élficos mais rápidos de puxar dependendo do perk).
- Dano depende da tensão: tiro curto causa uma fração do dano, tiro total causa 100% do dano de arma + flecha. Há queda por distância (arco perde precisão pouco, o dano não decai); flechas têm trajetória balística (queda real), que o jogador compensa mirando.
- **Zoom:** perk "Olhar de águia" aproxima a visão e abre um slow motion curto (~o tempo desacelera para ~50%). O zoom é útil para atingir alvos distantes e facilita a mira.
- Flechas são consumíveis (carcaça com limite de peso). Recuperáveis de alvos mortos (muitas vezes se quebram). Tipos: ferro, aço, élfica, vidro, dracônica, etc. — cada uma com dano maior.
- Besta (Dawnguard): menos dano que arco longo em teoria, mas ignora parte da armadura do alvo com perk e carrega mais devagar; tiro quase imediato após recarga.
- Ataques à distância são efetivos no jogo todo porque o alvo reage lentamente (IA simples), mas dragões e inimigos que se aproximam rápido forçam troca para a arma de corpo a corpo.

### 1.5 Furtividade
- **Sneak:** agachar ativa um indicador (olho) que mostra três estados: escondido, detectado, procurando. Cada NPC tem cone de visão e raio de audição; calor/escuridão/luz da tocha influenciam; peso da armadura (pesada) e o ato de correr aumentam o ruído.
- **Detecção:** fórmula interna de Detecção = f(distância, ângulo, luz, movimento, armadura, perks); o resultado vira um tempo até o NPC "notar" (alertar). Há estados claros (Alerta → Procurando → Combate) com animação e fala em cada transição, o que dá ao jogador feedback textual de que foi visto.
- **Ataque furtivo (sneak attack):** ataque enquanto escondido causa multiplicador de dano:
  - Armas de uma mão: x2 base (x3 com Furtividade perk), adagas x3 → x15 com Assassinato (perk de adaga), conforme as versões.
  - Arco: x2 base → x3 com perk (Pontaria silenciosa) em alguns cálculos.
  - Mãos nuas/outras: x2.
  - Com perks acumulados o dano pode chegar a x10–x30 (adaga/dano furtivo máximo), e matar quase qualquer inimigo humano em um golpe.
- **Roubo de bolso e abertura de fechaduras** compartilham a mesma skill de furtividade (Pickpocket, Lockpicking), fora do escopo desta análise.
- Furtividade quebra quando o jogador é detectado; ao fugir, o NPC procura por um tempo e volta ao estado normal.

### 1.6 Armaduras e cálculo de dano
- Duas categorias: **leve** (couro, élfica, vidro) e **pesada** (ferro, aço, ébano, daédrico). Cada peça tem valor de Armadura (rating): elmo, peitoral, luvas, botas, escudo.
- **Fórmula da redução:** `Rating_total = Σ(valor de cada peça) × (1 + bônus de skill/perks) + bônus de encantamento`. Cada ponto de armadura reduz 1% do dano físico recebido, com **teto de 80%** (armor cap = 567 pontos na versão base, devido a um ajuste interno de 0,12 por ponto × Armor Rating, limitado por 80% no máximo). Escudos e perks contam no mesmo número.
- Skill (Armadura Leve/Pesada) aumenta o valor de cada peça (+0,x% por ponto) e perks adicionam multiplicadores; combinar todas as peças do conjunto dá bônus extra (Conjunto Completo).
- Peso: pesada reduz regeneração de estamina? Não — no jogo base o peso afeta apenas limite de carga e ruído (furtividade); o jogador sobrecarregado perde corrida e velocidade.
- O dano físico recebido é a conta `dano_final = dano_ataque × (1 − min(0,80; rating × 0,12 ÷ 100))`, e dano mágico é tratado por resistências separadas (Resistência a Magia, a Fogo, etc.).

### 1.7 Câmera e perspectiva
- Primeira pessoa (padrão): mira precisa, melhor para arco e magia, imersão. Terceira pessoa: campo de visão maior, animações do personagem visíveis (esquiva, golpe), mas a mira e a leitura do combate são piores — o jogo é desenhado em primeira pessoa e a terceira "funciona".
- Hitbox: o jogo usa colisão de arma (raycast/ball) contra a malha do inimigo, com ajuste de alcance; o jogador tem "ímã de alvo" fraco (nenhum sistema de lock-on nativo).

### 1.8 Feedback e dificuldade
- **Hit reaction:** inimigos têm animações de recuo, tropeço, queda e morte física (ragdoll). O jogador tem tela vermelha e câmera tremida. O som de impacto varia por material (carne, metal, escudo).
- **Stagger:** golpes fortes, bash e certas armas (martelos) empurram e atordoam o alvo; o jogador também sofre stagger, mas apenas de golpes muito pesados (gigantes, dragões).
- **Dificuldade:** seis níveis (Novato a Lendário) que multiplicam apenas o dano dado/recebido: Novato (jogador causa x2, recebe x0,5), Mestre (jogador x0,5, recebe x2 em alguns cálculos), Lendário (recebe x3 ou mais, dá x0,25). A IA é a mesma em todos; só os números mudam.

---

## 2. Por que funciona

- **Mãos independentes = identidade de build.** O jogador sente que o personagem é o que ele escolhe levar nas mãos. "Espada e fogo" ou "dois machados" são decisões imediatas que não exigem um menu de classes.
- **Simplicidade legível.** Dois botões (um por mão) são aprendidos em 30 segundos. Os perks adicionam profundidade sem trocar a interface de combate.
- **Estamina como ritmo.** Ataque forte e bloqueio disputam o mesmo recurso, então o jogador alterna ataque, defesa e recuperação sem precisar de combos complexos.
- **Fantasia de poder crescente.** Escalonamento de multiplicadores (furtividade x15, críticos, armadura até 80%) faz o jogador sentir que "ficou forte" em horas, e a dificuldade ajusta a pressão.
- **Furtividade com feedback claro.** O ícone de visão, os três estados e as falas dos guardas informam o jogador sobre o risco sem ele precisar entender fórmulas.
- **Arco é a ferramenta de escolha à distância.** Ele combina tensão (risco/benefício), zoom lento (satisfação) e munição escassa (decisão). Torna a exploração tensa.
- **Combate sem lock-on = liberdade de posicionamento.** Em um mundo aberto cheio de inimigos variados, o jogador luta em qualquer terreno, o que combina com exploração.

---

## 3. Problemas conhecidos

- **Combate "mole" (floaty).** Animações sem peso, impacto sem inércia, sem janelas de esquiva real. Mods: *Mortal Enemies*, *Wildcat — Combat of Skyrim*, *Valhalla Combat*, *Precision* (hitbox real por colisão de arma), *True Directional Movement* (movimento 360°, câmera com lock-on), *MCO/Elden Moveset* (combos e estilos de ataque).
- **Dano e dificuldade só aritméticos.** Lendário só aumenta o número de vida; a IA continua previsível. Mods: *Requiem*, *Ordinator + Vokrii*, *Enemy Ai Overhaul*, *Enai*.
- **Sem parry/ripostas de habilidade.** O bloqueio é passivo; não existe janela para o jogador "ganhar" pela precisão. Mods: *Valhalla Combat* (timed block e parry com janela).
- **Escalonamento desequilibrado.** Furtividade com adaga e arco dominam; mago e guerreiro de duas mãos ficam atrás em certos níveis. Armadura pesada chega ao teto de 80% e o jogador vira "imortal" no meio do jogo.
- **Lock-on ausente / ímã fraco.** Em terceira pessoa o jogador erra golpes por centímetros. Mods: *True Directional Movement*, *Smooth Combat*.
- **Inimigos sem postura/limite.** Stagger fixo; chefes (dragões) se tornam "saco de pancada" com buffs. Poucos pontos fracos. Mods: *Dragon Combat Overhaul*, *Wildcat* (adiciona postura).
- **Kill cams repetitivas.** São animações genéricas e quebram o fluxo; muitos jogadores desligam por mod (*Dismember*, *Simple Killmove Disabler*).
- **Detecção opaca.** Sem fórmulas exibidas, o jogador não sabe por que foi visto. Mods: *Better Stealth AI*, *Detection Meter*.
- **IA de combate simples:** inimigos correm direto, bloqueiam aleatoriamente, não flanqueiam. Mods: *Combat Gameplay Overhaul*, *Enemy AI Overhaul*.

---

## 4. Lições para Realm of Steel and Sorcery

### Comparação rápida
| Jogo | O que faz bem | O que falta ao Skyrim |
|---|---|---|
| Dark Souls / Elden Ring | Esquiva com i-frames, postura/poise, lock-on, leitura de padrões, chefes com ataques telegrafados | Janelas de esquiva, peso real, inimigos com padrões |
| Crimson Desert | Combate de ação fluido, combos, ambiente destrutível, golpes de contexto, chefes com fases | Combos, interação com cenário, fluidez |
| Kingdom Come: Deliverance | Combate direcional (5 zonas), esgrima baseada em habilidade e armadura realista | Direcionalidade e consequência da armadura (camadas) |

### Manter
- **Mãos independentes** (esquerda/direita, arma/escudo/feitiço). É a base do "guerreiro, arqueiro, mago em pé de igualdade". Em Unity, isso é um sistema simples: dois slots + dois botões + máquina de estados por mão.
- **Estamina como recurso de ritmo** (ataque forte, bloqueio, esquiva). Baixo custo de implementação, alto valor de design.
- **Arco com tensão e queda de projétil.** Simples e satisfatório; basta uma curva de dano por tensão e física balística de um `Rigidbody`.
- **Furtividade com três estados** e ícone de detecção. Barato de fazer com cone de visão + raio de audição + luz opcional.
- **Armadura como porcentagem com teto.** Fórmula previsível, fácil de balancear em planilha.

### Melhorar
- **Esquiva/rolamento com janela de invencibilidade curta** (~0,25 s) e custo de estamina. Resolve o "combate mole" com pouco código e dá resposta ativa ao jogador.
- **Parry/bloqueio com janela de tempo** (~0,2 s) que gera stagger e abre o inimigo. Torna a defesa uma habilidade, não só um número.
- **Postura (poise) por inimigo e por chefe.** Cada golpe enche uma barra; ao encher, o inimigo fica atordoado. Casa com a ideia aprovada de "chefes grandes com pontos fracos": o ponto fraco multiplica o dano de postura.
- **Lock-on opcional em terceira pessoa** com troca de alvo. Necessário no escopo de terceira pessoa; sem ele, o combate frustra.
- **Feedback de impacto barato:** hit-stop (pausa de 2–4 frames), tremor de câmera curto, partículas e som por material. É o maior ganho de "peso" por custo de implementação.
- **Ataque forte direcional (2–3 variações)** em vez das 5 do Skyrim, para limitar animações.
- **Dificuldade que altera comportamento**, não só números: nos níveis altos, inimigos agressivos, mais telegrafados, menos tempo de reação. Pelo menos um parâmetro de IA por nível.
- **Furtividade com sinais claros:** indicador de detecção, silêncio por tipo de piso/armadura, e ataque furtivo com multiplicador limitado (x2–x4, não x15) para evitar o "assassino quebrado".

### Evitar
- **Kill cams** com câmera própria (muito custo de animação; pouco ganho). Se quiser golpe final, faça um slow motion curto sem cinemática.
- **Direcionalidade de 5 zonas à la Kingdom Come.** É muito custo de animação e IA para um dev solo.
- **Armor cap que cria imortalidade.** Use retorno decrescente (rating/(rating+K)), sem teto duro.
- **Dual-wield com animações separadas para cada combinação.** Reaproveite uma animação de "mão esquerda" por tipo (curta/longa/escudo).
- **Escalonamento por multiplicadores acumulados** (x30). Limite por design: sneak x3 a x4, crítico x2.
- **Lançar muitos tipos de arma no início.** Comece com 4 tipos (espada de uma mão, arma de duas mãos, arco, escudo) + magia, e adicione depois.

### Escopo sugerido para dev solo (Unity 6)
- Animações: usar um pacote de animações de combate comprado/CC0 e *Animation Rigging*; combinar camadas (Animator Layers) para as duas mãos.
- Colisão de arma: `Physics.OverlapSphere`/`CapsuleCast` por janela de animação (eventos), não hitbox contínua.
- Dados: armas, escudos, flechas e armaduras em `ScriptableObject`, para balancear sem recompilar.

---

## 5. Perguntas de design para o dono decidir

1. **Combate reativo ou "estilo Skyrim"?** Você quer um combate de esquiva/parry com janelas (mais Dark Souls) ou manter bloqueio/ataque simples e lento do Skyrim? A primeira exige mais animação e IA; a segunda é mais fácil, mas parece "mole" em terceira pessoa.
2. **Lock-on sim ou não?** Terceira pessoa com lock-on facilita corpo a corpo e chefes grandes, mas atrapalha arco e magia. Prefere lock-on opcional, câmera livre ou os dois com um botão de alternância?
3. **Chefes e postura:** os pontos fracos dos chefes grandes devem ser (a) alvos físicos mirados por arco/magia, (b) janelas de abertura depois de quebrar a postura, ou (c) os dois? Isso muda o design de armas, flechas e feitiços.
4. **Furtividade como build completo ou como bônus?** Quer que "ladino furtivo" seja uma árvore de skill de primeira classe (com multiplicadores altos), ou só um bônus para todos os builds? O primeiro exige IA de detecção mais cuidadosa.
5. **Armadura:** leve/pesada com três ou quatro conjuntos e fórmula simples, ou algo mais profundo (camadas, tipos de dano, peso que afeta a esquiva)? Mais profundidade ajuda a diferenciar builds, mas aumenta balanceamento e conteúdo.
