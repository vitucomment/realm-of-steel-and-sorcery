# Locomoção com root motion

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "ninguém ataca andando de lado; todo golpe tem compromisso"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; movimento livre responsivo fora das ações, root motion dentro delas; guarda lateral só sem atacar, coerente com o anti-pilar)

## Summary

Move o corpo de qualquer ator (jogador, inimigos, chefes) com colisão. Fora das ações (fase Livre), converte a **intenção de movimento** (do Input 1 ou da IA 20) em velocidade com aceleração, giro e guarda lateral no lock-on. Dentro das ações, aplica o **root motion** entregue pelo Controlador de animação (4), mais o movimento permitido nas janelas de mobilidade e os empurrões do Impacto (18). Publica ao 4 a velocidade local para a mistura de locomoção. Genérico por ator, sem stamina.

> **Quick reference** — Layer: `Core` · Priority: `MVP` · Key deps: `Controlador de animação (4); Frame data (5); Input (1) / IA (20)`

## Overview

A Locomoção é quem desloca o corpo no mundo. Cada ator tem uma **cápsula cinemática** (CharacterController da Unity) e um componente de locomoção igual para todos: o jogador e o goblin andam pelo mesmo código. O que muda é quem fornece a **intenção de movimento**: o Input (1) para o jogador, a IA (20) para os inimigos. A intenção tem sempre a mesma forma: direção no mundo, intensidade de 0 a 1 e a marca `correndo`.

O sistema trabalha em dois regimes, decididos pelo Frame data (5):

- **Livre.** Sem ação em curso, a intenção vira velocidade por código, com aceleração e desaceleração curtas e giro rápido do corpo na direção da intenção. É o regime responsivo: o jogador anda, corre, contorna. Com um alvo travado pela Câmera (2), o ator entra em **guarda**: encara o alvo e anda de lado ou de costas em volta dele, mais devagar.
- **Em ação.** Durante um golpe, uma esquiva ou uma reação, a intenção é ignorada e quem move o corpo é o **root motion** do clipe, entregue pelo Controlador de animação (4) como delta por passo. A intenção só volta a valer dentro de uma janela `mobilidade` da ficha. O giro do corpo durante a ação é permitido e limitado pelo Frame data (5); a Locomoção só o aplica.

Em ambos os regimes, a Locomoção resolve colisão com o cenário e com outros atores, a gravidade e os empurrões externos (recuo de um golpe, vindo do Impacto 18). Ela publica ao Controlador de animação a velocidade e a direção locais, para a mistura de locomoção (parado, andar, trote, corrida, guarda em 4 direções).

## Player Fantasy

O guerreiro tem peso, mas não é lento. Solto, ele corre e muda de direção com a agilidade de quem treinou a vida toda; com o inimigo travado, ele baixa a guarda e circula em passos curtos, sempre de frente para a ameaça. Quando ataca, o corpo vai junto com a lâmina: o passo do golpe é o passo da animação, nem um centímetro a mais. Bater num escudo encostado na parede faz o guerreiro golpear no lugar, não deslizar.

O momento de referência: Victor circula o chefe em guarda, vê a preparação do golpe largo, solta a trava por um instante para correr para o lado e volta a travar já fora do alcance. O movimento é dele; o golpe, quando vem, é da animação.

Serve o **Pilar 2 (Golpe com peso)**: "A animação manda: ninguém ataca andando de lado; todo golpe e toda conjuração têm compromisso." A guarda lateral existe para **ler e posicionar**, nunca para atacar enquanto anda.

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Animation/character movement da tabela de roteamento:
- *game-designer:* dois regimes nítidos. Livre é responsivo (velocidade por código), ação é compromisso (root motion). Misturar os dois, como root motion também na corrida, deixa a exploração pesada e o controle mole.
- *art-director:* sem deslize de pé. A velocidade por código precisa casar com os clipes: a taxa da mistura acompanha a velocidade real. A guarda é uma pose própria, a âncora visual do combate (art bible 5.3).
- *technical-artist:* clipes de locomoção em loop com a velocidade de referência gravada nos dados; guarda em 4 direções (frente, trás, esquerda, direita) com mistura 2D. Partida e parada curtas.
- *gameplay-programmer:* um componente genérico por ator; CharacterController (cápsula cinemática) em vez de Rigidbody, para que nada empurre o ator por física sem passar pelas regras; aplicação na ordem fixa do passo do Frame data (depois do avanço da animação, antes dos testes de acerto).
- *Tensões decididas (delegadas a Igris):* (1) **Guarda lateral no MVP**: o lock-on contra o chefe precisa de circular; a regra "não atacar andando de lado" é preservada porque todo golpe sai do regime de ação (root motion). (2) **Correr quebra a guarda**: com a marca `correndo`, o ator corre livre na direção da intenção mesmo travado, e volta a encarar o alvo ao soltar. (3) **Atores não se empurram**: cápsulas se bloqueiam; só uma separação suave impede que fiquem sobrepostos. (4) **Sem pulo e sem queda no MVP** (arena plana e fechada).

### Core Rules

1. **Componente genérico.** Todo ator que anda tem o mesmo componente de locomoção e uma cápsula cinemática (CharacterController). Dados por ator vêm da definição `locomocao.<arquetipo>` no Banco de dados (6): velocidades, acelerações, giro, raio e altura da cápsula.
2. **Intenção de movimento.** Entrada do sistema: `(direção_mundo unitária no plano XZ, intensidade 0–1, correndo)`. Fonte: Input (1) para o jogador, IA (20) para inimigos. A Locomoção não sabe quem enviou.
3. **Regime.** O Frame data (5) informa a cada passo se o ator está **Livre** ou **Em ação**, e, em ação, se há janela `mobilidade` (com a sua velocidade máxima) e o giro permitido.
4. **Livre — velocidade alvo.** A intenção vira velocidade alvo pelas faixas de F1 (andar, trote, corrida), multiplicada pelo multiplicador de velocidade do ator (Atributos 58), limitado a `mult_vel_min`–`mult_vel_max`.
5. **Livre — aceleração.** A velocidade atual se aproxima da alvo com `aceleracao` e `desaceleracao` (F2). A velocidade alvo segue a intenção imediatamente. O corpo gira em direção à intenção a até `vel_giro_livre` (F3).
6. **Guarda.** Se a Câmera (2) publica um alvo travado para este ator (jogador) ou a IA (20) define um alvo de guarda (inimigos), e a marca `correndo` está desligada, o ator entra em **guarda**: o corpo encara o alvo (giro até `vel_giro_guarda`) e a velocidade alvo é a intenção × `vel_guarda`, em qualquer direção (F4). O Controlador de animação (4) toca a mistura de guarda em 4 direções.
7. **Correr.** Com `correndo` e intensidade > 0, a velocidade alvo é `vel_corrida`, sempre em regime de movimento livre (sem guarda). Não há custo nem limite de tempo (sem stamina, decisão de 2026-12-24).
8. **Em ação — root motion.** Durante uma ação, o deslocamento do passo é o delta de root motion do Controlador (4) (XZ e giro em Y), já escalado. A intenção é ignorada, salvo na janela `mobilidade`, que soma a intenção × `vel_mobilidade` da janela (F5). A velocidade livre acumulada é zerada ao entrar em ação, para que nenhum embalo da corrida carregue o golpe.
9. **Em ação — giro.** O giro do corpo durante a ação é o que o Frame data (5) permitir (janela `giro`, F3 do 5), na direção do alvo travado ou da intenção. A Locomoção aplica o giro e soma o giro do root motion.
10. **Empurrões externos.** O Impacto (18) pode aplicar a um ator um empurrão (vetor de velocidade inicial), que decai exponencialmente (F5) e é somado ao deslocamento em qualquer regime. Um novo empurrão substitui o anterior.
11. **Colisão com o cenário.** O deslocamento é aplicado pela cápsula com colisão: degraus até `altura_degrau`, rampas até `inclinacao_max`. Se uma parede bloqueia, o ator para naquela direção e a animação continua (GDD do 4, regra 9). Não há deslize lateral automático no MVP. (Leitura do ADR-010: o ator mantém só a componente tangencial do deslocamento que ele mesmo pediu; não há impulso lateral extra nem desvio automático em quinas.)
12. **Colisão entre atores.** Cápsulas de atores se bloqueiam (nenhum empurra o outro). Se duas cápsulas ficam sobrepostas (nascimento, root motion de duas ações ao mesmo tempo), uma **separação suave** afasta as duas a até `vel_separacao`, dividida pela razão de `massa_separacao` (chefes quase não se movem).
13. **Chão e gravidade.** O ator fica no chão por gravidade (`gravidade`). Sem pulo no MVP. Se o chão some (não deve acontecer na arena), o ator cai; ao sair da área jogável, o Debug (56) registra um erro e o ator volta ao último ponto no chão.
14. **Saída para a animação.** A cada passo, a Locomoção publica ao Controlador (4): velocidade local (frente e lado, m/s), velocidade de referência normalizada para a taxa da mistura, regime (livre/guarda/ação) e "no chão". O 4 ajusta a taxa dos clipes em loop pela velocidade real (F6), para não deslizar o pé.
15. **Ordem no passo.** A Locomoção roda no passo do Frame data (regra 14 do 5) depois do avanço da animação (que entrega o root motion) e antes dos testes de acerto (12/22). Usa o tempo de jogo do Bootstrap (59): pausa e Derrota congelam o movimento; hit-stop por ator congela o root motion pela velocidade local do 4. Um ator **Livre** em hit-stop (o super armor absorveu a reação e ele não está em ação) também é escalado: velocidade livre, Δroot e empurrão são multiplicados pela velocidade local do ator *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.
16. **Sem estado estático.** Instâncias por ator; parâmetros por dados; nada estático (Play Mode sem domain reload).

### States and Transitions

| Regime | Entra quando | Sai para | Movimento | Giro do corpo |
|---|---|---|---|---|
| **Livre** | Frame data informa Livre e sem alvo de guarda, ou `correndo` | Guarda; Em ação | Intenção → velocidade (F1, F2) | Para o movimento, `vel_giro_livre` |
| **Guarda** | Livre, com alvo travado/guarda e sem `correndo` | Livre (soltou trava ou correu); Em ação | Intenção × `vel_guarda`, qualquer direção (F4) | Para o alvo, `vel_giro_guarda` |
| **Em ação** | Frame data informa ação aceita | Livre ou Guarda (fim da ação) | Root motion + mobilidade + empurrão (F5) | Só o permitido pelo 5 + giro do root motion |

Ao sair de **Em ação**, a velocidade livre começa em zero e acelera de novo (F2): o fim de um golpe não "devolve" a corrida.

### Interactions with Other Systems

| Sistema | Entra na Locomoção | Sai da Locomoção | Dono da interface |
|---|---|---|---|
| Input (1) | Intenção de movimento do jogador | — | 1 (formato da intenção) |
| IA (20) | Intenção dos inimigos; alvo de guarda | Posição e velocidade do ator | 1 (formato); 20 (decisão) |
| Frame data (5) | Regime; janela de mobilidade e a sua velocidade; giro permitido | — | 5 decide; 3 aplica |
| Controlador de animação (4) | Delta de root motion por passo | Velocidade local, regime, no chão | 4 (delta); 3 (velocidade publicada) |
| Câmera (2) | Alvo travado (para a guarda do jogador) | — (a câmera segue o Transform do ator) | 2 |
| Atributos (58) | Multiplicador de velocidade | — | 58 |
| Impacto (18) | Empurrão (vetor de velocidade inicial) | — | 18 decide; 3 aplica |
| Banco de dados (6) | `locomocao.<arquetipo>` | — | 6 (formato); 3 (campos) |
| Bootstrap (59) | Tempo de jogo | — | 59 |
| Ataque (12), Dano (15) | — | Posição atualizada antes dos testes de acerto | 5 (ordem do passo) |
| Debug (56) | Teleporte de teste | Velocidade, regime, colisões | 56 |

## Formulas

### F1. Velocidade alvo no regime Livre

The velocidade_alvo formula is defined as:

```
se correndo e m > 0:      v_alvo = vel_corrida
senão se m ≤ limiar_andar: v_alvo = vel_andar × (m / limiar_andar)
senão:                     v_alvo = vel_andar + (vel_trote − vel_andar) × (m − limiar_andar) / (1 − limiar_andar)
v_alvo = v_alvo × clamp(mult_vel, mult_vel_min, mult_vel_max)
```

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| intensidade | m | float | 0–1 | Da intenção (F1/F4 do Input) |
| limiar_andar | — | float | 0.3–0.7 | Intensidade que corresponde a andar. Padrão 0.5 (igual a `intensidade_andar` do Input) |
| vel_andar | — | m/s | 1.2–2.0 | Padrão 1.6 |
| vel_trote | — | m/s | 3.0–4.5 | Padrão 3.8 |
| vel_corrida | — | m/s | 4.5–7.0 | Padrão 5.8 |
| mult_vel | — | float | — | Dos Atributos (58); 1 sem modificadores |
| mult_vel_min / max | — | float | 0.5 / 1.3 | Limites do multiplicador |

**Output Range:** 0 a 7.5 m/s (5.8 × 1.3). **Example:** analógico a m = 0.75, sem correr → 1.6 + 2.2 × 0.5 = **2.7 m/s**. Teclado com "andar" (m = 0.5) → **1.6 m/s**.

### F2. Aceleração

The aceleracao formula is defined as:

`v_nova = v + limitar( v_alvo_vetor − v , taxa × dt )`, com `taxa = aceleracao` se |v_alvo| ≥ |v|, senão `desaceleracao`. Se o produto escalar de v com a velocidade alvo for negativo, primeiro frear até zero por min(dt, |v| / desaceleracao), sem inverter o vetor durante a frenagem. Usar o tempo restante do passo para acelerar a partir do repouso na direção nova.

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| v, v_alvo_vetor | — | vetor m/s | — | Velocidade atual e alvo (direção da intenção × v_alvo) |
| aceleracao | — | m/s² | 8–30 | Padrão 16 |
| desaceleracao | — | m/s² | 10–40 | Padrão 24 |
| dt | — | s (tempo de jogo) | — | Duração do passo |

**Output Range:** |v_nova| ≤ max(|v|, |v_alvo_vetor|). **Example:** parado, trote (3.8 m/s) → chega em 3.8/16 = **0.24 s**. Parada do trote: 3.8/24 = **0.16 s**. Inversão de 180° no trote: passa por zero em 0.16 s e chega ao trote oposto em mais 0.24 s.

### F3. Giro do corpo no regime Livre

The giro_livre formula is defined as:

`Δψ = clamp( ângulo(frente_corpo, direção_intenção), −vel_giro_livre × dt, +vel_giro_livre × dt )` Se a intenção for nula, manter o giro atual.

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| vel_giro_livre | — | °/s | 360–1080 | Padrão 720 |
| vel_giro_guarda | — | °/s | 180–720 | Padrão 360 (para o alvo, regra 6) |

**Output Range:** |Δψ| ≤ vel × dt. **Example:** a 60 fps, 720°/s gira 12° por quadro; uma virada de 180° leva **0.25 s**, enquanto o movimento já vai na direção nova (F2).

### F4. Guarda

The guarda formula is defined as:

`v_alvo_vetor = direção_intenção × m × vel_guarda × clamp(mult_vel, …)`; `direção_local = rotacionar(direção_intenção, −ψ_corpo)` (para a mistura 2D de guarda)

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| vel_guarda | — | m/s | 1.5–3.0 | Padrão 2.2 |
| direção_local | — | vetor 2D | unitário | (x lado, y frente) relativo ao corpo, entregue ao 4 |

**Output Range:** 0 a 2.9 m/s. **Example:** travado num chefe a norte, intenção para leste (m = 1) → corpo virado ao norte, desloca a 2.2 m/s para leste, direção local (1, 0) = passo lateral à direita.

### F5. Deslocamento em ação e empurrão

The deslocamento_acao formula is defined as:

`Δp = Δroot + direção_intenção × m × vel_mobilidade × dt × [em mobilidade] + v_emp(t) × tau_empurrao × (1 − exp(−dt_local / tau_empurrao))`
`v_emp(t) = v_emp0 × e^(−t / tau_empurrao)` com t e dt_local em segundos de jogo escalados pela velocidade local do ator. Somar essa integral também nos regimes livre e guarda.

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| Δroot | — | vetor m | — | Delta de root motion do passo (GDD do 4, F5), já com `escala_root` |
| vel_mobilidade | — | m/s | 0–3 | Da janela `mobilidade` da ficha (Frame data 5). 0 = só giro |
| v_emp0 | — | vetor m/s | 0–10 | Empurrão inicial do Impacto (18) |
| tau_empurrao | — | s | 0.05–0.4 | Constante de decaimento. Padrão 0.15 |

**Output Range:** depende do clipe. Distância total de um empurrão = v_emp0 × tau (integral). **Example:** empurrão de 4 m/s, tau 0.15 → recuo total **0.6 m**, 95% dele nos primeiros 0.45 s.

### F6. Taxa dos clipes de locomoção (anti-deslize)

The taxa_clipe formula is defined as:

`taxa = clamp( |v_real| / vel_referencia_clipe, taxa_min, taxa_max )`

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| v_real | — | m/s | — | Velocidade efetiva depois da colisão |
| vel_referencia_clipe | — | m/s | — | Velocidade em que o clipe foi gravado (dados do clipe, medida no pipeline) |
| taxa_min / taxa_max | — | float | 0.7 / 1.3 | Fora disso, a mistura muda de clipe (andar ↔ trote) em vez de esticar |

**Output Range:** 0.7–1.3. **Example:** clipe de trote gravado a 3.6 m/s, ator a 3.8 m/s → taxa **1.06**. Esta regra é da Locomoção (o que publicar); quem aplica a taxa é o Controlador (4). Velocidade de ação (F1 do 4, 0.8–1.25) é outro limite, e não se aplica à locomoção em loop.

## Edge Cases

- **Se a intenção chega com intensidade > 0 e direção nula** (erro de quem enviou): tratada como intensidade 0 e registrada no Debug.
- **Se o ator entra em ação correndo a 5.8 m/s**: a velocidade livre é zerada (regra 8); só o root motion move. O golpe não "voa" com o embalo.
- **Se o root motion empurra contra outro ator**: bloqueado (regra 12); o ator golpeia no lugar. O alcance do golpe é da hitbox (12), não do deslocamento, então o golpe ainda acerta se estiver no alcance.
- **Se dois atores nascem sobrepostos**: separação suave (regra 12) a até `vel_separacao`; o chefe (massa alta) praticamente não se move.
- **Se o alvo travado morre durante a guarda**: a Câmera troca ou solta a trava (GDD do 2, regra 9); a Locomoção segue o que for publicado no passo seguinte (guarda no novo alvo ou Livre).
- **Se o jogador solta `correndo` enquanto travado**: volta à guarda e gira para o alvo a `vel_giro_guarda`; a velocidade desce para `vel_guarda` pela desaceleração (F2).
- **Se o mult_vel dos Atributos é 0** (atordoado, futuro status): limitado a `mult_vel_min` (0.5). Imobilidade total é uma ação (reação/atordoamento) do Frame data, não um multiplicador.
- **Se um empurrão chega durante uma esquiva com invencibilidade**: não chega, porque o 15 não passa o acerto adiante (invencibilidade é o 1º estágio). Empurrões de ambiente (futuro) seriam aplicados.
- **Se uma queda de quadros entrega um Δroot grande num passo só**: a cápsula aplica o deslocamento com varredura de colisão (`Move` do CharacterController), sem atravessar paredes.
- **Se o ator sai da área jogável**: erro registrado e volta ao último ponto no chão (regra 13). Não deve ocorrer na arena fechada.
- **Se o hit-stop congela o ator** (velocidade local 0 no 4): Δroot = 0; o empurrão também pausa (o relógio do empurrão é o tempo local do ator) e continua depois. Vale também para o ator em regime Livre ou Guarda (super armor absorveu a reação): a velocidade livre, o Δroot e o empurrão são escalados pela velocidade local *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.
- **Se a IA manda intenção e alvo de guarda ao mesmo tempo que uma ação**: a ação vence (regime vem do 5).

## Dependencies

**Upstream:**
- *Obrigatória:* Controlador de animação (4): delta de root motion; recebe a velocidade publicada.
- *Obrigatória:* Frame data (5): regime, janela de mobilidade, giro permitido.
- *Obrigatória:* Input (1) e IA (20): intenção de movimento (o 3 não depende de quem a envia; formato definido pelo 1).
- *Obrigatória:* Bootstrap (59): tempo de jogo.
- *Suave:* Câmera (2): alvo travado para a guarda. Banco de dados (6): `locomocao.<arquetipo>`. Atributos (58): multiplicador de velocidade. Impacto (18): empurrões.

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| Controlador de animação (4) | Obrigatória | Velocidade local e regime para a mistura |
| Ataque (12) | Obrigatória | Posição e orientação antes dos testes de acerto |
| IA (20) | Obrigatória | Mesmo corpo; posição e velocidade para decidir |
| Câmera (2) | Suave | Segue o Transform do ator (sem ler a Locomoção) |
| Debug (56) | Suave | Teleporte e painel |

**Bidirecionalidade:** o índice lista para o 3 só "Controlador de animação"; devem entrar Frame data, Input e Bootstrap. O GDD do 4 já cita o 3 (root motion, intenção). O do 5 já cita o 3 (mobilidade e giro). O do 2 já cita o 3 (alvo travado para a guarda). O do 1 já cita o 3 (intenção). 12, 18, 20 e 58 devem citar o 3.

## Tuning Knobs

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| vel_andar | 1.6 m/s | 1.2–2.0 | Andar parece trote | Arrastado | F1; clipes |
| vel_trote | 3.8 m/s | 3.0–4.5 | Corrida dispensável | Exploração lenta | F1 |
| vel_corrida ★ | 5.8 m/s | 4.5–7.0 | Foge de tudo sem leitura | Correr não muda nada | F1; IA (alcance) |
| vel_guarda | 2.2 m/s | 1.5–3.0 | Esquiva fica dispensável | Circular o chefe é lento demais | F4; Defesa (13) |
| aceleracao / desaceleracao | 16 / 24 m/s² | 8–30 / 10–40 | Personagem "elétrico" | Personagem patina | F2 |
| vel_giro_livre / guarda | 720 / 360 °/s | 360–1080 / 180–720 | Giro sem peso | Virar demora, controle mole | F3 |
| tau_empurrao | 0.15 s | 0.05–0.4 | Recuo longo, deslizante | Recuo seco demais | F5; Impacto (18) |
| vel_separacao | 1.0 m/s | 0.3–2.0 | Atores se repelem visivelmente | Atores presos sobrepostos | Regra 12 |
| altura_degrau / inclinacao_max | 0.3 m / 45° | 0.2–0.5 / 30–55° | — | — | Cenário |
| mult_vel_min / max | 0.5 / 1.3 | — | Build quebra o ritmo | Lentidão imobiliza | F1; Atributos (58) |

★ = valor de design sensível ao playtest do Nível 0. Valores por arquétipo vêm de `locomocao.<arquetipo>`; chefes grandes têm velocidades e massa próprias (GDD 21).

## Visual/Audio Requirements

Clipes do MVP (pedido ao `/asset-spec` do 4): parado em guarda e solto, andar, trote, corrida, partida e parada curtas, guarda em 4 direções. Cada clipe em loop guarda a sua `vel_referencia_clipe` medida no pipeline (Blender), para F6. Pés plantados sem deslize (≤ 1 cm, critério do 4). Sons de passo vêm dos eventos de contato do pé no clipe (Controlador 4 → Áudio 52), não deste sistema.

## Game Feel

- **Partida e parada em menos de 0.25 s** (F2): responsivo sem ser elétrico.
- **Giro de 180° em 0.25 s** (F3) com o movimento já na direção nova: o controle obedece, o corpo acompanha.
- **Guarda mais lenta que o trote** (2.2 contra 3.8 m/s): circular é para ler, não para fugir; fugir é esquiva ou corrida.
- **Golpe sem embalo:** entrar em ação zera a corrida (regra 8). O golpe pesa igual parado ou correndo.
- *Playtest do Nível 0:* ajustar primeiro vel_guarda, aceleracao e vel_giro_livre.

## UI Requirements

Nenhuma interface para o jogador. **Debug (56):** seta de velocidade e de intenção sobre o ator, regime atual, cápsula e colisões em gizmo, botão de teleporte.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Root motion, taxa dos clipes, sem deslize | Controlador de animação (4) | Regras 8, 14; F5, F6 | Designed (2026-12-24) |
| Regime, mobilidade, giro na ação, ordem do passo | Frame data (5) | Regras 3, 8, 9, 15 | Designed (2026-12-24) |
| Formato da intenção | Input (1) | Regra 2; F1 | Designed (2026-12-24); `limiar_andar` = `intensidade_andar` |
| Alvo travado | Câmera (2) | Regra 6 | Designed (2026-12-24); responde à pergunta aberta "guarda lateral" do 2 e do 4 |
| Tempo de jogo | Bootstrap (59) | Regra 15 | Designed (2026-12-24) |
| Multiplicador de velocidade | Atributos (58) | F1 | Designed (2026-12-24); chave `mult_vel_movimento` |
| Empurrão | Impacto (18) | Regra 10; F5 | Designed (2026-12-24); empurrão só a partir do VS |
| Intenção e alvo de guarda dos inimigos | IA (20) | Regras 2 e 6 | Designed (2026-12-24) |
| CharacterController | engine-reference `modules/physics.md` (escrito para 6.3) | Regra 1 | Não reverificado no 6.7 (6.7 traz um Character Controller como pacote core do Entities; este GDD usa o CharacterController clássico de GameObjects) |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = teste em PlayMode com ator de teste em cena plana e passo fixo; **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** intensidade 0.75 sem correr e mult_vel 1, **THEN** v_alvo = 2.7 m/s. **GIVEN** intensidade 0.5, **THEN** 1.6. **GIVEN** `correndo`, **THEN** 5.8.
2. **[Auto]** (F1) **GIVEN** mult_vel 2.0, **THEN** v_alvo de trote = 3.8 × 1.3 = 4.94 m/s.
3. **[Auto]** (F2) **GIVEN** ator parado e intenção de trote, **THEN** alcança 3.8 m/s em 0.24 s ± 1 passo. **WHEN** a intenção zera, **THEN** para em 0.16 s ± 1 passo. Na inversão de +3,8 para −3,8 m/s, cruzar zero em 0,16 s e chegar ao trote oposto em 0,40 s desde o comando, tolerância de um passo.
4. **[Auto]** (F3) **GIVEN** ator virado a norte e intenção para sul, **THEN** o corpo completa 180° em 0.25 s ± 1 passo e o movimento já aponta para sul quando a velocidade volta a subir.
5. **[Auto]** (F4) **GIVEN** alvo travado a norte e intenção para leste, **THEN** o corpo permanece virado ao alvo (± 2°) e a velocidade é 2.2 m/s para leste; a direção local enviada ao 4 é (1, 0).
6. **[Auto]** (regra 7) **GIVEN** alvo travado e `correndo`, **THEN** o regime é Livre, a velocidade é 5.8 m/s e o corpo gira para a direção do movimento.
7. **[Auto]** (regra 8) **GIVEN** ator a 5.8 m/s, **WHEN** uma ação com root motion de 0.5 m começa, **THEN** o deslocamento total da ação é 0.5 m ± 0.01 (sem embalo).
8. **[Auto]** (F5) **GIVEN** uma ação com janela `mobilidade` de 1.0 m/s por 0.5 s e intenção cheia, **THEN** o deslocamento extra nesse trecho é 0.5 m ± 0.02. **GIVEN** fora da janela, **THEN** a intenção não move o ator.
9. **[Auto]** (F5) **GIVEN** empurrão de 4 m/s com tau 0.15, **THEN** o recuo total é 0.6 m ± 0.03. Repetir a 30 e 60 Hz sem obstáculos e comparar o deslocamento em 0,5 s com 0,6 × (1 − exp(−0,5/0,15)) m, tolerância de 1 mm.
10. **[Auto]** (regra 11) **GIVEN** um golpe com root motion de 1 m contra uma parede a 0.3 m, **THEN** o ator para a 0 m da parede, sem atravessar, e a animação termina no tempo normal.
11. **[Auto]** (regra 12) **GIVEN** jogador e chefe (massa 10×) nascidos sobrepostos, **THEN** em ≤ 1 s não estão mais sobrepostos e o chefe moveu ≤ 10% da separação.
12. **[Auto]** (regra 15) **GIVEN** pausa ativa, **THEN** nenhum ator se move. **GIVEN** hit-stop no ator, **THEN** Δroot e empurrão param e retomam depois.
13. **[Auto]** (regra 1, B4) **GIVEN** um inimigo de teste com a mesma definição e a mesma intenção do jogador, **THEN** as trajetórias são idênticas.
14. **[Auto]** (F6) **GIVEN** clipe de trote com referência 3.6 m/s e ator a 3.8 m/s, **THEN** a taxa publicada é 1.06 ± 0.01.
15. **[Auto]** **GIVEN** 20 atores andando, **THEN** o custo total da Locomoção ≤ 1.0 ms por quadro na RTX 4050 Laptop (build de desenvolvimento).
16. **[Play]** Nível 0: Victor circula o chefe em guarda, corre para fora do alcance e volta a travar, e descreve o controle como "responsivo e com peso". Nenhum pé deslizando visível em andar, trote, corrida e guarda (registro em vídeo/captura).

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Pulo ou passo de escalada existem? | game-designer | Antes do VS (cenário com desníveis) |
| Virada no lugar e virada de 180° com clipe próprio (hoje só giro rápido). | Locomoção + animation-specialist | Playtest do Nível 0 |
| Deslize lateral automático ao golpear contra parede. | Locomoção | Playtest do Nível 0 |
| ~~Peso de equipamento afeta velocidade?~~ Resolvido em 2026-12-24 no GDD dos Atributos (58): não há peso (anti-pilar); só `mult_vel_movimento`. | — | — |
| ~~Character Controller do Entities (core no 6.7) vs CharacterController clássico.~~ **Resolvida:** clássico (ADR-010, 2026-12-24). | technical-director (ADR) | ADR da arquitetura de atores |
