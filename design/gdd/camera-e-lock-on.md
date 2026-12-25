# Câmera de terceira pessoa e lock-on

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "O inimigo também se compromete e telegrafa (leitura justa)"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (aplicado por Igris na própria sessão; Pilar 2 cumprido por regras: enquadramento cresce com o alvo, colisão sem parede entre jogador e alvo, lock-on sem mira automática)

## Summary

A câmera de terceira pessoa segue o jogador, desvia de paredes e muda de enquadramento entre exploração, combate livre, trava num inimigo e trava num chefe, que ela enquadra de baixo. O lock-on trava em quem o jogador está olhando (centro da tela pesa 70%), troca por gesto e passa ao próximo inimigo só se ele estiver perto e visível. Ela serve a leitura justa do Pilar 2: o jogador sempre vê a preparação do golpe inimigo. Não decide nada de combate; publica o giro para o Input e o alvo travado para o HUD e o Frame data.

> **Quick reference** — Layer: `Foundation` · Priority: `MVP` · Key deps: `Bootstrap (59, relógio de jogo)`

## Overview

A Câmera de terceira pessoa e lock-on é o olho do jogador. Ela segue um **Transform alvo**, normalmente o jogador (nota TD A4: a câmera não depende da Locomoção). O jogador a orbita com o mouse ou o analógico direito, ela desvia de paredes sem atravessá-las e muda de enquadramento conforme o momento: mais aberta na exploração, mais perto no combate, travada num inimigo no **lock-on** e recuada diante de um chefe grande. Ela publica a sua orientação para o Input (1) converter "para a frente" na direção que o jogador vê. Também publica o **alvo travado**, para o HUD (50) e para o combate, que gira o golpe na direção dele pelas janelas do Frame data (5).

O lock-on é a parte com regras de jogo. Apertar a tecla trava no inimigo mais "óbvio", o que está mais perto do centro da tela e mais perto do jogador, com linha de visão. Um gesto do mouse ou do analógico troca de alvo na direção do gesto. Matar o alvo passa a trava para o próximo só se ele estiver perto e visível; senão, ela solta. A câmera não decide nada de combate: não escolhe para onde o golpe vai nem impede ataques. Ela garante que o jogador **veja** a preparação do inimigo, que é a leitura justa do Pilar 2.

Sem ela, o combate de ação em terceira pessoa não existe: o jogador perderia o inimigo de vista no meio da luta, a câmera entraria nas paredes da masmorra e o chefe gigante sairia do quadro. A escolha da tecnologia (Cinemachine 3 ou câmera própria) → ADR.

## Player Fantasy

**Indireta, com uma camada direta: eu sempre vejo o golpe vindo.**

O momento-âncora é o chefe da arena. O jogador trava nele e a câmera recua e desce, olhando para cima, o bastante para enquadrar o machado erguido acima da cabeça do chefe, recortado contra a arena, e o próprio personagem embaixo, os dois ao mesmo tempo. O jogador vê o ombro do chefe girar, que é a preparação, e esquiva no tempo, porque a câmera não escondeu nada atrás do próprio personagem nem de uma coluna. Isso cumpre o **Pilar 2 (Golpe com peso)**: "O inimigo também se compromete e telegrafa (leitura justa)". Um telégrafo fora do quadro não é telégrafo.

O segundo momento é o grupo de inimigos fracos, onde "o hack and slash brilha" (conceito, Core Loop). O jogador está travado num soldado, mata-o com um combo e a trava pula sozinha para o soldado ao lado, que já vinha atacando. A luta continua sem o jogador apertar nada. Se não houver ninguém perto, a trava solta e a câmera abre, e a pausa entre ondas fica visível.

O que essa fantasia exige do resto do design: um enquadramento que cresce com o tamanho do alvo (F3), a regra de troca automática ao matar com limite de distância (Core Rules 9) e a colisão que nunca põe parede entre o jogador e o alvo travado (regra 12).

*Alternativas consideradas e descartadas:* "câmera cinematográfica" (ângulos dramáticos automáticos nos golpes) foi descartada porque tira o controle e esconde telégrafos; a ênfase do golpe vem do hit-stop e do tremor curto (18). "Câmera fixa por sala" (estilo clássico) foi descartada porque o combate é livre em 360°.

## Detailed Design

### Core Rules

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Camera/input/controls da tabela de roteamento, mais a lente Foundation, aplicada na época em que o sistema era classificado como Fundação; a camada do sistema é **Core** (`Realm.Core.Camera`) *(alinhado em 2026-12-25 às decisões do lote pós-stories)*:
- *game-designer:* o lock-on é uma ferramenta de leitura, não de mira automática. Travar não pode fazer o golpe acertar sozinho; quem gira o golpe para o alvo é o Frame data (5), nas janelas dele. A câmera só mostra.
- *ux-designer:* previsibilidade acima de tudo. A trava pula para onde o jogador espera, a câmera não briga com a mão dele e tudo é configurável: sensibilidade, inversão de eixos, campo de visão, tremor e trava por segurar ou alternar. O tremor de tela precisa de um controle de intensidade que vai a zero, por acessibilidade.
- *gameplay-programmer:* a suavização precisa ser independente da taxa de quadros (F4). A rotação feita pelo jogador não pode ficar mais lenta durante um hit-stop global, senão a câmera "pesa" na mão. Colisão por esfera, não por raio, para não atravessar quinas.
- *systems-designer:* estados de enquadramento explícitos, com mistura entre eles. Regras de quebra da trava sem ambiguidade (distância, linha de visão, alvo que ficou inválido).
- *engine-programmer:* o Cinemachine 3 cobre órbita, enquadramento por grupo, colisão e tremor (impulso). A referência foi escrita para o 6.3 e não foi revalidada no 6.7. → ADR.
- *Tensões decididas (delegadas a Igris):* (1) **Troca automática ao matar só com um candidato perto e visível** (a até `raio_troca_auto` 8 m e na tela). Sem isso, a trava solta. Equilibra a fluidez do grupo com a previsibilidade. (2) **Rotação do jogador em tempo real de interface, seguimento em tempo de jogo:** a câmera responde à mão mesmo em câmera lenta e congela na pausa.

**Regras:**

1. **Alvo de seguimento.** A câmera segue um Transform alvo, por padrão o ponto de câmera do jogador (altura do ombro). Ela não lê a Locomoção nem o Input para isso (nota TD A4). Debug (56) e, no futuro, o Morte e retorno (26) podem trocar o alvo de seguimento.
2. **Órbita.** O jogador gira a câmera com o mouse (eixos X e Y) ou com o analógico direito. A rotação usa o **tempo real de interface** (não cai em câmera lenta) e respeita a sensibilidade e a inversão das Configurações (53). O ângulo vertical fica entre `pitch_min` e `pitch_max`.
3. **Orientação publicada.** A câmera publica a cada quadro o seu giro horizontal (yaw). O Input (1) usa esse giro para transformar o analógico esquerdo e as teclas WASD em direção no mundo. A câmera nunca gira o personagem.
4. **Seguimento suave.** A posição e o ponto de mira da câmera seguem os seus alvos com suavização exponencial no **tempo de jogo** (F4). Com a pausa (tempo de jogo 0), a câmera congela.
5. **Enquadramentos.** A câmera tem enquadramentos (ver States). Cada um define distância, altura, deslocamento lateral do ombro, campo de visão e suavização. A troca entre eles é misturada em `t_mistura_enquadramento`.
6. **Lock-on por candidatos.** Todo ator que pode ser travado se registra como **candidato** com um ou mais **pontos de trava** (peito por padrão; chefes grandes podem ter vários, como cabeça e ponto fraco, definidos pelo 21). Atores mortos, desativados ou marcados como "não travável" pelo dono (ex.: chefe trocando de fase) saem da lista.
7. **Travar.** Ao apertar a tecla de trava, a câmera escolhe o candidato de **maior pontuação** (F1) entre os que estão a até `raio_lockon`, dentro de `ang_max_lockon` do centro da tela e com linha de visão do ponto de câmera. Se não houver candidato, a tecla **recentraliza** a câmera atrás do jogador. O modo da tecla (alternar ou segurar) vem das Configurações. Padrão: alternar.
8. **Trocar de alvo.** Com a trava ativa, um gesto (mouse movido além de `limiar_gesto_mouse` em até 0.15 s, ou analógico direito além de `limiar_gesto_stick`) troca para o candidato visível na tela e com linha de visão mais próximo da **direção do gesto** na tela, dentro de um cone de `cone_troca` (F2). Gesto sem candidato no cone: nada acontece. Um gesto vale uma troca; é preciso soltar e gesticular de novo.
9. **Alvo morre.** A troca de fase do chefe travado tem precedência e solta a trava sem transferência. Nos demais casos, se o alvo travado morre ou fica não travável, a trava passa ao candidato de maior pontuação **a até `raio_troca_auto` do jogador e visível na tela**. Se não houver, a trava solta e a câmera volta ao enquadramento de combate livre.
10. **Quebra da trava.** A trava solta se o alvo passa de `raio_quebra` ou se a linha de visão fica bloqueada por mais de `t_perda_visao` seguido. Apertar a tecla de trava de novo também solta.
11. **Enquadramento travado.** Na trava, a câmera fica atrás do jogador, olhando para um ponto entre o jogador e o ponto de trava (`peso_alvo`). A distância cresce com o tamanho do alvo e com a separação (F3), para os dois caberem no quadro. A órbita horizontal do jogador fica desligada (o giro segue o alvo). A vertical fica limitada.
12. **Colisão.** A câmera faz uma varredura em esfera do ponto de seguimento até a posição desejada e se aproxima se bater em geometria, nunca atravessando paredes. Ela volta à distância desejada com suavização (`tau_retorno_colisao`), mais devagar do que se aproxima, para não pulsar. Abaixo de `dist_fade_jogador`, o modelo do jogador fica semitransparente por dither, para não tapar a visão. **Com trava ativa**, a câmera também testa a linha até o ponto de trava. Se uma parede fica entre a câmera e o alvo, a câmera se aproxima do jogador ao longo da mesma linha, até ver o alvo ou chegar a `dist_min`. Se ainda assim não vê, vale a regra de quebra por `t_perda_visao` (regra 10).
13. **Tremor.** Outros sistemas (Impacto 18, Chefes 21) pedem tremor com intensidade e duração. A câmera aplica `min(intensidade, amp_max) × config_tremor` (F6). `config_tremor` vem das Configurações (53), de 0 a 100%, com padrão de 100%. O tremor nunca move o ponto de seguimento, só a imagem.
14. **Alvo publicado.** A câmera publica o **alvo travado** (ID do ator e ponto de trava, ou nenhum). HUD (50), Frame data (5) e Locomoção (3) leem esse valor.
15. **Estados do jogo.** Em Carregando, a câmera fica parada no último quadro, coberta pelo fade. Ao entrar em Jogando, ela começa já posicionada atrás do jogador, sem mistura inicial. Em Derrota, congela (tempo de jogo parado, Bootstrap 59). Na pausa, congela e não aceita input (mapa de interface).

### States and Transitions

| Enquadramento | Entra quando | Sai para | Gatilho | Características (padrões em Tuning Knobs) |
|---|---|---|---|---|
| **Exploração** | Sem inimigo em combate por `t_sair_combate` | Combate livre | Um inimigo entra em combate com o jogador (aviso da IA 20) | Mais longe e mais alto; órbita livre; suavização calma |
| **Combate livre** | Inimigo em combate e sem trava | Travado | Travar (regra 7) | Mais perto; órbita livre; suavização rápida |
| | | Exploração | `t_sair_combate` sem inimigo em combate | |
| **Travado** | Trava ativa num alvo comum | Combate livre | Trava solta (regras 9 e 10) | Enquadra jogador e alvo (F3); giro horizontal segue o alvo |
| | | Travado (chefe) | O alvo tem a marca "alvo grande" (altura ≥ `altura_chefe`) | |
| **Travado (chefe)** | Trava num alvo grande | Combate livre / Travado | Trava solta / troca para alvo comum | Mais recuado e **mais baixo, olhando para cima** (art bible, Seção 2: "silhueta do chefe contra céu ou arena, enquadrada de baixo"); permite o ponto de trava superior (cabeça) |
| **Congelado** (modificador) | Pausa, Derrota, Carregando | Enquadramento anterior | Volta a Jogando sem pausa | Nada se move |

O tempo em combate vem da IA (20): "este inimigo está engajado com o jogador". A câmera não deduz combate por distância.

### Interactions with Other Systems

| Sistema | O que entra na câmera | O que sai da câmera | Dono da interface |
|---|---|---|---|
| Bootstrap (59) | Tempo de jogo, tempo real de interface, estado de jogo, pausa | — | 59 |
| Input (1) | Eixos de órbita, tecla de trava, gestos de troca | Giro horizontal da câmera (direção relativa à câmera) | 2 (giro); 1 (leitura do input) |
| Locomoção (3) | Nada direto (a câmera segue o Transform alvo) | Alvo travado (para a guarda andar de lado em volta dele, decisão do 3) | 2 |
| Frame data (5), Ataque (12) | — | Alvo travado e ponto de trava, para girar o golpe nas janelas de rotação | 2 publica; 5 decide o uso |
| IA de inimigos (20) | Aviso "engajado com o jogador"; registro de candidato | — | 20 avisa; 2 consome |
| Chefes (21) | Pontos de trava extras, marca "não travável" na troca de fase, pedido de tremor | — | 21 define; 2 respeita |
| Impacto (18) | Pedido de tremor | — | 2 |
| HUD de combate (50) | — | Alvo travado e ponto de trava, para o indicador e a barra do chefe | 2 publica; 50 desenha |
| Configurações (53, VS) | Sensibilidade, inversão, campo de visão, tremor, modo da trava | — | 53 guarda; 2 aplica |
| Debug (56) | Câmera livre, troca de alvo de seguimento | — | 2 |
| Dano (15) | Morte do ator (sai da lista de candidatos) | — | 15 publica |

## Formulas

### F1. Pontuação de candidato ao travar

The pontuacao_lockon formula is defined as:

`pontuacao = w_ang × (1 − ang / ang_max_lockon) + w_dist × (1 − d / raio_lockon)`, só para candidatos com `d ≤ raio_lockon`, `ang ≤ ang_max_lockon` e linha de visão

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| ang | float (°) | 0–ang_max_lockon | calculated | Ângulo entre o centro da tela e o ponto de trava |
| d | float (m) | 0–raio_lockon | calculated | Distância do jogador ao candidato |
| ang_max_lockon | float (°) | 30–90 | data file | Fora disso não trava. Padrão 60° |
| raio_lockon | float (m) | 10–40 | data file | Alcance da trava. Padrão 20 m |
| w_ang | float | 0–1 | data file | Peso do "está no centro". Padrão 0.7 |
| w_dist | float | 0–1 | data file | Peso do "está perto". Padrão 0.3 (w_ang + w_dist = 1) |

**Output Range:** 0 a 1. O centro da tela pesa mais que a distância porque o jogador **aponta a câmera** para quem quer travar. Esse é o gesto intencional, e a distância só desempata.
**Example:** soldado A no centro (ang 5°) a 12 m → 0.7 × (1 − 5/60) + 0.3 × (1 − 12/20) = 0.642 + 0.12 = **0.762**. Soldado B na borda (ang 40°) a 3 m → 0.7 × 0.333 + 0.3 × 0.85 = 0.233 + 0.255 = **0.488**. Trava em A, o que o jogador estava olhando.
**Boundaries checados:** d = 0 (candidato colado) → termo de distância 1, ok. ang = ang_max → termo 0, ainda elegível. Empate exato → vence o de menor d; se ainda empatar, o de menor ID (determinístico).

### F2. Troca por gesto

The candidato_gesto formula is defined as:

`escolhido = argmin_c( angulo_tela(direcao_gesto, direcao_tela(c)) )`, só para pontos na tela com linha de visão e `c ≠ alvo_atual`, `angulo_tela ≤ cone_troca / 2` e `d ≤ raio_lockon`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| direcao_gesto | vetor 2D | unitário | calculated | Direção do gesto do mouse ou do analógico na tela |
| direcao_tela(c) | vetor 2D | unitário | calculated | Do alvo atual até o candidato c, na tela |
| cone_troca | float (°) | 45–120 | data file | Abertura do cone de troca. Padrão 90° (45° para cada lado) |
| limiar_gesto_mouse | float (px de referência a 1080p) | 40–200 | data file | Movimento mínimo do mouse em 0.15 s para contar como gesto. Padrão 80 |
| limiar_gesto_stick | float | 0.5–0.95 | data file | Inclinação mínima do analógico. Padrão 0.8 |

**Output Range:** um candidato ou nenhum. **Example:** gesto para a direita; candidato C a 20° da direita e D a 50° → C dentro do cone (≤ 45°), D fora → troca para **C**. Empate → o mais perto do alvo atual na tela.

### F3. Distância da câmera no enquadramento travado

The dist_travada formula is defined as:

`dist_travada = clamp(dist_base + k_tamanho × altura_alvo + k_sep × separacao, dist_min, dist_max)`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| dist_base | float (m) | 3–6 | data file | Distância de combate. Padrão 4.5 m |
| altura_alvo | float (m) | 0.5–20 | data file (definição do ator, 6) | Altura do alvo travado |
| separacao | float (m) | 0–raio_quebra | calculated | Distância jogador–alvo |
| k_tamanho | float | 0–1 | data file | Quanto a câmera recua por metro de altura do alvo. Padrão 0.6 |
| k_sep | float | 0–0.5 | data file | Quanto recua por metro de separação. Padrão 0.3 |
| dist_min | float (m) | 2–4 | data file | Padrão 3 m |
| dist_max | float (m) | 8–16 | data file | Padrão 12 m |

**Output Range:** 3 a 12 m. **Por que 4.5 m de base:** com campo de visão vertical de 55°, a 4.5 m a altura visível é 2 × 4.5 × tan(27.5°) ≈ 4.68 m. Um personagem de 1.8 m ocupa ~38% da tela, o "cerca de 1/3 da altura" da art bible (5.4).
**Example:** soldado de 1.8 m a 3 m → 4.5 + 1.08 + 0.9 = **6.48 m**. Chefe da arena de 4 m a 5 m → 4.5 + 2.4 + 1.5 = **8.4 m**. Gigante de 12 m a 6 m → 4.5 + 7.2 + 1.8 = 13.5 → clamp → **12 m** (gigantes podem pedir dist_max próprio no GDD do 21).
**Boundaries checados:** altura 20 m sempre bate no clamp; separacao 0 → só base + tamanho; nenhum valor negativo.

### F4. Suavização independente da taxa de quadros

The suavizacao formula is defined as:

`pos_nova = lerp(pos_atual, pos_alvo, 1 − exp(−delta_t_jogo / tau))`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| delta_t_jogo | float (s) | 0–0.1 | calculated (Bootstrap 59) | Passo do tempo de jogo; 0 na pausa |
| tau | float (s) | 0.02–0.5 | data file (por enquadramento) | Constante de tempo: menor = mais colado. Exploração 0.15, combate 0.08, travado 0.06, retorno de colisão 0.3 |

**Output Range:** fração de 0 (pausa) a quase 1. Em tau segundos, a câmera percorre ~63% da distância ao alvo, igual a 30 ou 144 fps.
**Example:** combate (tau 0.08) a 60 fps → 1 − exp(−0.0167/0.08) = **0.188** por quadro. A 30 fps → 1 − exp(−0.0333/0.08) = **0.340** por quadro. A mesma curva no tempo.

### F5. Altura do personagem na tela (verificação da art bible)

`fracao_tela = altura_personagem / (2 × dist × tan(fov_vertical / 2))`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| altura_personagem | float (m) | ~1.8 | data file (ator) | Altura do jogador |
| dist | float (m) | 3–12 | calculated | Distância atual da câmera |
| fov_vertical | float (°) | 45–75 | data file / Configurações | Padrão 55° |

**Output Range:** 0.06 a 0.5. **Example:** combate livre a 4.5 m e 55° → 1.8 / 4.68 = **0.38**. Exploração a 7 m → 1.8 / 7.29 = **0.25**: "muito menos na exploração", como pede a art bible 5.4.

### F6. Amplitude do tremor

`amp_aplicada = min(intensidade_pedida, amp_max) × config_tremor`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| intensidade_pedida | float | 0–1 | calculated (pedido do 18/21) | Força pedida |
| amp_max | float | 0.3–1 | data file | Teto global. Padrão 0.6, para nenhum sistema "chacoalhar" a tela demais |
| config_tremor | float | 0–1 | Configurações (53) | Preferência do jogador; 0 desliga |

**Output Range:** 0 a 0.6. **Example:** golpe pesado pede 1.0 → min(1.0, 0.6) × 1.0 = **0.6**. Jogador com tremor a 50% → **0.3**. Com 0 → **0**.

*Lente systems-designer aplicada:* nenhum laço de realimentação; nenhuma divisão por zero (raio_lockon e ang_max_lockon têm mínimos acima de 0); todos os valores limitados.

## Edge Cases

**Travar e trocar**
- **Se o jogador aperta trava sem nenhum candidato válido**: a câmera recentraliza atrás do jogador em `t_mistura_enquadramento` e nenhuma trava é criada.
- **Se dois candidatos têm a mesma pontuação**: vence o de menor distância; se ainda empatar, o de menor ID (F1). Nunca é aleatório.
- **Se o alvo travado morre e há um candidato a 6 m visível e outro a 3 m atrás do jogador**: só o visível conta (regra 9). A trava passa ao de 6 m.
- **Se o alvo morre no mesmo quadro de um gesto de troca**: a troca automática da regra 9 vale primeiro, e o gesto é descartado. Assim não há troca dupla.
- **Se o chefe fica "não travável" na troca de fase**: a trava solta, a câmera vai para combate livre e, quando o chefe volta a ser travável, a trava **não** volta sozinha. O jogador aperta de novo. Isso evita a câmera puxar no meio de uma cena de fase.
- **Se o jogador gesticula sem candidato no cone**: nada acontece, nem som de erro, e a trava continua.

**Linha de visão e distância**
- **Se uma coluna passa entre o jogador e o alvo por menos de `t_perda_visao`**: a trava continua. É o caso comum de circular uma coluna em luta.
- **Se o alvo foge além de `raio_quebra` (25 m)**: a trava solta no quadro em que passa do limite. A margem entre `raio_lockon` (20 m) e `raio_quebra` (25 m) evita trava que liga e desliga na borda.
- **Se o alvo está acima ou abaixo demais** (inimigo num balcão): a trava continua enquanto houver linha de visão e distância. O pitch fica limitado a `pitch_min`/`pitch_max` travado, e o alvo pode sair parcialmente do quadro. O GDD do nível evita esses arranjos em arenas.

**Colisão**
- **Se, travado, uma parede fica entre a câmera e o alvo, mas não entre o jogador e o alvo**: a câmera se aproxima do jogador até ver o alvo (regra 12). O telégrafo nunca fica atrás da parede por causa da posição da câmera.
- **Se o jogador encosta de costas numa parede**: a câmera se aproxima até `dist_colisao_min` (0.5 m). Abaixo de `dist_fade_jogador` (1.0 m), o jogador fica semitransparente. A câmera nunca atravessa a parede.
- **Se o jogo começa com a posição desejada da câmera dentro de geometria**: a varredura em esfera a põe no primeiro ponto livre no mesmo quadro, sem mistura.
- **Se objetos finos (grade, galhos) cortam a linha da câmera**: no MVP, a câmera se aproxima como em qualquer colisão. Fade de obstáculos finos fica como questão aberta para o Vertical Slice, porque a arena não tem esse problema.

**Tempo e estado**
- **Se a pausa entra durante uma mistura de enquadramento**: a mistura congela (tempo de jogo) e retoma ao despausar.
- **Se há câmera lenta global** (hit-stop global, se o 18 escolher): o seguimento fica mais lento junto, mas a órbita do jogador segue no tempo real (regra 2). A câmera não "pesa" na mão.
- **Se o jogador morre travado**: Derrota congela a câmera onde está, com o alvo no quadro. Ao recarregar, a câmera começa sem trava.
- **Se o mouse e o controle mexem a câmera no mesmo quadro**: os dois deltas são somados, cada um com a sua sensibilidade. Não há troca de dispositivo "ativo" para a câmera.

## Dependencies

**Upstream (este sistema depende de):**

| Sistema | Tipo | Interface |
|---|---|---|
| Bootstrap (59) | Obrigatória | Tempo de jogo, tempo real de interface, estado, pausa |
| Banco de dados (6) | Suave | Altura do ator (`altura_alvo`) e marca de alvo grande, na definição `ator` |

O índice lista o 2 sem dependências. O 59 é dependência da Fundação, e o índice deve ser atualizado na Phase 5. A leitura do input (eixos, tecla de trava) é recebida do Input (1), que depende da câmera; o contrato é: **1 entrega os sinais de input crus da câmera, 2 entrega o giro**. Não há ciclo de dados, porque cada um consome um dado diferente do outro.

**Downstream (dependem deste sistema):**

| Sistema | Tipo | Interface |
|---|---|---|
| Input (1) | Obrigatória | Giro horizontal da câmera |
| HUD de combate (50) | Obrigatória | Alvo travado e ponto de trava |
| Frame data (5), Ataque (12) | Suave | Alvo travado para girar o golpe |
| Locomoção (3) | Suave | Alvo travado para a guarda lateral |
| IA (20) | Obrigatória (inversa) | Registra candidatos e avisa "engajado" |
| Chefes (21) | Suave | Pontos de trava extras, "não travável", tremor |
| Impacto (18) | Suave | Pedido de tremor |
| Configurações (53, VS) | Suave | Preferências aplicadas pela câmera |

**Bidirecionalidade:** o índice já lista a câmera em "Depends On" para 1 e 50. Faltam 3, 5, 12, 18, 20 e 21, que devem citá-la nos seus GDDs.

## Tuning Knobs

Todos no asset de configuração da câmera. As preferências do jogador (marcadas com ★) também aparecem nas Configurações (53) a partir do Vertical Slice.

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| raio_lockon | 20 m | 10–40 | Trava em inimigo que nem está na luta | Precisa chegar perto demais para travar | raio_quebra (deve ser maior) |
| raio_quebra | 25 m | raio_lockon + 3 a + 15 | Trava que nunca solta | Trava pisca na borda | raio_lockon |
| ang_max_lockon | 60° | 30–90 | Trava em quem está quase fora da tela | Precisa mirar com precisão para travar | w_ang |
| w_ang / w_dist | 0.7 / 0.3 | soma 1 | Ignora quem está colado no jogador | Trava no mais perto, não no que o jogador olha | F1 |
| raio_troca_auto | 8 m | 0–15 (0 desliga) | Câmera pula para longe sozinha | Grupo de inimigos sem fluidez | Regra 9 |
| t_perda_visao | 1.5 s | 0.5–3 | Trava presa atrás de parede | Solta ao circular uma coluna | Regra 10 |
| cone_troca | 90° | 45–120 | Troca para quem não estava na direção | Gesto precisa ser exato demais | F2 |
| limiar_gesto_mouse ★ | 80 px | 40–200 | Troca difícil de acionar | Troca sem querer ao mirar | Sensibilidade |
| limiar_gesto_stick | 0.8 | 0.5–0.95 | Troca difícil | Troca sem querer | — |
| dist_base | 4.5 m | 3–6 | Personagem pequeno demais na tela | Personagem tapa o inimigo | F3, F5, fov_vertical |
| k_tamanho / k_sep | 0.6 / 0.3 | 0–1 / 0–0.5 | Câmera longe demais em luta comum | Chefe sai do quadro | F3 |
| dist_min / dist_max | 3 / 12 m | 2–4 / 8–16 | — | — | F3 |
| dist_exploracao | 6.5 m | 5–9 | Personagem minúsculo | Pouca visão do mundo | F5 |
| fov_vertical ★ | 55° | 45–75 | Distorção nas bordas, personagem pequeno | Visão de túnel, enjoo | F3, F5 |
| tau (exploração / combate / travado) | 0.15 / 0.08 / 0.06 s | 0.02–0.5 | Câmera atrasada e mole | Câmera rígida, transmite tremor do passo | F4 |
| tau_retorno_colisao | 0.3 s | 0.1–0.8 | Demora a recuar depois da parede | Câmera pulsa perto de paredes | Regra 12 |
| t_mistura_enquadramento | 0.35 s | 0.1–0.8 | Troca lenta ao travar | Corte seco | — |
| t_sair_combate | 3 s | 1–8 | Câmera fica fechada depois da luta | Abre e fecha entre golpes | IA (20) |
| pitch_min / pitch_max | −35° / 60° | — | — | — | Travado usa −20° / 35° |
| amp_max | 0.6 | 0.3–1 | Tela chacoalha demais | Golpe pesado sem tremor | F6 |
| config_tremor ★ | 100% | 0–100% | — | — | F6 (acessibilidade) |
| sensibilidade X/Y ★, inverter X/Y ★ | 1.0, não | 0.1–5 | — | — | Regra 2 |
| modo_trava ★ | alternar | alternar / segurar | — | — | Regra 7 |
| dist_fade_jogador | 1.0 m | 0.5–1.5 | Jogador some à toa | Jogador tapa a tela | Regra 12 |
| dist_colisao_min | 0.5 m | 0.3–1.0 | Câmera recua cedo e mostra parede | Câmera entra na cabeça do personagem | Regra 12, dist_fade_jogador *(alinhado em 2026-12-25 às decisões do lote pós-stories)* |
| peso_alvo | 0,4 (provisório, decidido pelo Igris em 2026-12-25; ajustar em playtest) | 0–1 (0 = olha o jogador, 1 = olha o ponto de trava) | Jogador sai do quadro | Alvo sai do quadro | Regra 11, F3 *(alinhado em 2026-12-25 às decisões do lote pós-stories)* |
| altura_chefe | 3 m | 2.5–5 | Chefes médios com câmera de comum | Inimigos altos com câmera de chefe | Enquadramento Travado (chefe) |

## Visual/Audio Requirements

Categoria Core com retorno visual direto. Lente art-director aplicada (art bible 5.4 e 2).
- **Enquadramento:** personagem com ~1/3 da altura da tela no combate e 20–30% na exploração (provisório) *(alinhado em 2026-12-25 às decisões do lote pós-stories)* (F5, art bible 5.4). A composição do combate de chefe segue a linha "Combate de chefe" da art bible (Seção 2): "silhueta do chefe contra céu ou arena, enquadrada de baixo". O enquadramento Travado (chefe) baixa a câmera e inclina para cima, e o chefe ocupa a metade de cima do quadro.
- **Fade do jogador:** dither, não alfa, para não quebrar a ordenação de transparência e combinar com o estilo pintado.
- **Indicador de trava:** é do HUD (50). A câmera só publica o ponto de trava.
- **Tremor:** curto e direcional (no sentido do golpe), nunca ondulante. Não há som próprio da câmera; o tremor acompanha o som do impacto do 52.
- **Sem desfoque de movimento por padrão**, para não prejudicar a leitura dos telégrafos. Se entrar algum dia, desligável.

## Game Feel

- **Órbita responsiva:** do movimento do mouse à rotação da imagem, no máximo 1 quadro, sem aceleração imposta. A suavização vale para o seguimento, não para a rotação feita pelo jogador.
- **Trava confiável:** a trava vai para onde o jogador está olhando (F1 pesa o centro em 70%). No playtest, "travou no inimigo errado" deve ser raro.
- **Sem enjoo:** campo de visão configurável, tremor desligável, nenhuma rotação automática enquanto o jogador mexe a câmera fora da trava.
- **Escala do chefe:** ao travar no chefe, a câmera recua e desce, olhando para cima, numa mistura de 0.35 s. O jogador sente o tamanho sem perder o controle.

## UI Requirements

A câmera não desenha interface. Ela **alimenta**:
- o indicador de alvo travado e o ponto de trava, desenhados pelo HUD (50);
- as opções de câmera das Configurações (53, VS): sensibilidade X/Y, inversão X/Y, campo de visão, intensidade do tremor e modo da trava.

📌 **UX Flag — Câmera e lock-on**: as opções de câmera entram no `/ux-design` das Configurações e do HUD na Pre-Production. As stories devem citar `design/ux/[tela].md`.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Tempo de jogo, tempo real de interface, pausa, Derrota | Bootstrap (59) | Regras 2, 4 e 15 | Designed (2026-12-24) |
| Altura do ator e marca de alvo grande | Banco de dados (6), tipo `ator` | F3 | Designed; campos definidos pelo 20/21 |
| Direção relativa à câmera | Input (1) | Giro publicado | Designed (2026-12-24); F2 do Input confere o critério 15 |
| Giro do golpe para o alvo | Frame data (5) | Alvo publicado | Designed (2026-12-24) |
| "Engajado com o jogador"; candidatos | IA de inimigos (20) | Enquadramentos | Designed (2026-12-24); "engajado" = estados Guarda, Atacar, Defender, Recuar |
| Pontos de trava do chefe; "não travável" | Chefes (21) | Regras 6 e 9 | Designed (2026-12-24) |
| Tremor | Impacto (18) | F6 | Designed (2026-12-24); amplitudes 0,1/0,25/0,45 |
| Personagem com 1/3 da tela; chefe "enquadrado de baixo" | Art bible 5.4 e Seção 2 (linha Combate de chefe) | F5; enquadramento Travado (chefe) | Aprovada |
| Câmera segue Transform alvo | Nota TD A4, índice de sistemas | Regra 1 | Aprovada |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = teste automatizado em PlayMode com cena de teste; **[Tela]** = captura retida; **[Play]** = playtest.

**Órbita, seguimento e colisão (regras 1–4, 12; F4)**
1. **[Auto]** **GIVEN** a câmera seguindo o jogador, **WHEN** o eixo X do mouse recebe um delta fixo, **THEN** o giro muda na proporção da sensibilidade no mesmo quadro. Com inversão ligada, muda no sentido oposto.
2. **[Auto]** **GIVEN** pitch no limite de 60°, **WHEN** o mouse continua subindo, **THEN** o pitch fica em 60°.
3. **[Auto]** (F4) **GIVEN** um salto do alvo de seguimento de 1 m com tau 0.08, **WHEN** simulado a 30 e a 144 fps, **THEN** após 0.08 s a câmera percorreu 63% (± 2%) nas duas taxas.
4. **[Auto]** **GIVEN** a pausa ativa, **WHEN** o alvo de seguimento se move (por debug), **THEN** a câmera não se move.
5. **[Auto]** **GIVEN** um hit-stop global de escala 0.1, **WHEN** o mouse gira, **THEN** a rotação da câmera tem a mesma velocidade que sem hit-stop.
6b. **[Auto]** **GIVEN** a trava ativa e uma parede entre a posição desejada da câmera e o alvo (com o jogador vendo o alvo), **WHEN** a câmera converge, **THEN** a linha câmera → ponto de trava fica livre em ≤ 0.3 s.
6. **[Auto]** **GIVEN** o jogador de costas contra uma parede, **WHEN** a câmera procura a distância de combate, **THEN** nenhum quadro tem a câmera dentro da geometria (varredura de verificação) e, abaixo de 1.0 m, o jogador usa o material de dither.

**Lock-on (regras 6–11; F1, F2, F3)**
7. **[Auto]** (F1) **GIVEN** os candidatos A (5°, 12 m) e B (40°, 3 m), **WHEN** a trava é apertada, **THEN** trava em A. **GIVEN** A sem linha de visão, **THEN** trava em B.
8. **[Auto]** **GIVEN** nenhum candidato a até 20 m, **WHEN** a trava é apertada, **THEN** a câmera recentraliza atrás do jogador e o alvo publicado é "nenhum".
9. **[Auto]** (F2) **GIVEN** a trava em A, C a 20° e D a 50° para a direita, **WHEN** há um gesto para a direita acima do limiar, **THEN** a trava vai para C. **WHEN** o gesto fica abaixo do limiar, **THEN** nada muda. **WHEN** C fica atrás de uma parede e E está visível a 30°, **THEN** o gesto escolhe E.
10. **[Auto]** **GIVEN** a trava em A e um candidato visível a 6 m, **WHEN** A morre, **THEN** a trava passa ao candidato no mesmo quadro. **GIVEN** só candidatos a mais de 8 m ou fora da tela, **THEN** a trava solta e o enquadramento vai para combate livre.
11. **[Auto]** **GIVEN** a trava ativa, **WHEN** uma parede bloqueia a visão por 1.0 s e libera, **THEN** a trava continua. **WHEN** bloqueia por 1.6 s, **THEN** a trava solta.
12. **[Auto]** **GIVEN** a trava ativa, **WHEN** o alvo passa de 25 m, **THEN** a trava solta. **WHEN** fica a 22 m, **THEN** continua.
13. **[Auto]** (F3) **GIVEN** um alvo de 4 m a 5 m, **THEN** a distância travada converge para 8.4 m (± 0.1). **GIVEN** um alvo de 12 m a 6 m, **THEN** 12 m.
14. **[Auto]** **GIVEN** o chefe travado e outro candidato visível a 6 m, **WHEN** o chefe em transição fica "não travável" e volta a ser travável, **THEN** a trava solta e não volta sozinha.

**Publicação, tremor e estados (regras 3, 13–15; F5, F6)**
15. **[Auto]** **GIVEN** a câmera com giro de 90°, **WHEN** o Input lê o giro publicado, **THEN** "para a frente" no analógico vira +X no mundo (entre sistemas, 2 → 1).
16. **[Auto]** **GIVEN** um alvo travado, **THEN** o HUD (50) recebe o ID de ator e o ponto de trava no mesmo quadro, e o Frame data (5) lê o mesmo ID de ator pelo instantâneo de entrada do passo, com **1 quadro de atraso** aceito (ADR-005) (entre sistemas) *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.
17. **[Auto]** (F6) **GIVEN** um pedido de tremor 1.0, **THEN** a amplitude aplicada é 0.6. Com config_tremor 0, **THEN** 0, e o ponto de seguimento nunca se move.
18. **[Auto]** **GIVEN** a transição de Carregando para Jogando, **THEN** o primeiro quadro jogável já tem a câmera atrás do jogador, sem mistura vinda da posição anterior.
19. **[Tela]** (F5) Capturas na arena do MVP, retidas em `production/qa/evidence/`: combate livre com o personagem medindo ~1/3 da altura da tela (aceitável de 30 a 42%), travado no chefe com chefe e jogador inteiros no quadro e exploração com o personagem entre 20 e 30% da altura da tela (provisório) *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.
20. **[Play]** Playtest do Nível 0: em 10 travas seguidas num grupo de 3 inimigos, a trava vai para o inimigo que o jogador pretendia em pelo menos 9.

*Lacunas apontadas pela lente QA:* o aviso "engajado" depende da IA (20); os pontos de trava extras, do 21. O critério 20 é de feel e fica como playtest.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Tecnologia: Cinemachine 3 (órbita, colisão e impulso prontos) ou câmera própria. A referência do Cinemachine foi escrita para o 6.3 e não revalidada no 6.7. | `/architecture-decision` (ADR da câmera) | Antes do código do MVP |
| Fade de obstáculos finos (grades, galhos, colunas finas) em vez de aproximar a câmera. | technical-artist | Vertical Slice (masmorra e vila) |
| Gigantes acima de 12 m: dist_max próprio por chefe ou enquadramento especial. | GDD dos Chefes (21) | Ao escrever o 21 |
| Guarda lateral em volta do alvo travado: anda de lado (passos de guarda) ou corre livre? Depende do anti-pilar "não atacar andando de lado". | GDD da Locomoção (3) | Ao escrever o 3 |
| Trocar de alvo pela roda do mouse, como alternativa ao gesto. | ux-designer | `/ux-design` das Configurações |
