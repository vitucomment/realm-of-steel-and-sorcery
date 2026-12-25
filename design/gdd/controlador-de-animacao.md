# Controlador de animação e estados de ação

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "a animação manda"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (aplicado por Igris na própria sessão; Pilar 2 cumprido por regras: tempo da ação vem da animação, eventos não pulam, teto de 1,25× de velocidade, mistura ≤ 1/3 da antecipação)

## Summary

O Controlador de animação toca o corpo de cada ator (jogador, inimigos e chefes, com o mesmo componente) a partir de ordens do Frame data, avança o tempo da ação no relógio de jogo e entrega tempo em quadros de referência de 60 Hz, eventos de quadro que nunca pulam e o root motion para a Locomoção aplicar. Ele não decide nada: é o lugar onde "a animação manda" (Pilar 2) vira regra, porque toda lógica de combate lê o tempo da animação em vez de contar o próprio. Velocidades de build ficam limitadas a 0,8–1,25×, para que nada apague o compromisso do golpe.

> **Quick reference** — Layer: `Foundation` · Priority: `MVP` · Key deps: `Bootstrap (59, relógio de jogo); Banco de dados (6, definições de ação)`

## Overview

O Controlador de animação é o sistema que **toca** o corpo de cada ator: jogador, inimigos e chefes, com o mesmo componente para todos. Ele recebe ordens no formato "toque a ação `acao.guerreiro.fraco_1`", mistura a animação nova com a anterior, avança o tempo da ação no relógio de jogo do Bootstrap (59) e entrega três coisas aos outros sistemas. A primeira é o **tempo da ação**, em quadros de referência, para o Frame data (5) saber em que janela o golpe está. A segunda são os **eventos de quadro**: contato do pé, início do golpe, ponto de som e de efeito. A terceira é o **root motion**, o deslocamento que o próprio clipe produz, para a Locomoção (3) aplicar com colisão.

Ele **não decide nada**, e essa fronteira é o coração do sistema. Se um golpe pode ser cancelado, se o inimigo foi atingido ou se a esquiva tem invencibilidade é o Frame data (5) e o Dano (15) que dizem. O controlador só garante que o que foi pedido aconteça exatamente no quadro certo, com a mistura certa e sem pular nenhum evento. Essa separação existe para servir o princípio "a animação manda" do Pilar 2. A animação é a fonte da verdade do tempo, e a lógica lê esse tempo em vez de cada sistema contar o próprio relógio e se desencontrar da imagem.

O jogador sente o controlador quando o golpe tem peso: a preparação é lenta, o impacto é seco, a recuperação é honesta e o personagem avança junto com o passo do golpe, porque o root motion vem da animação aprovada no pipeline Kimodo + Blender. Sente também quando nada desliza, nenhum golpe começa no meio e nenhum som de passo sai com o pé no ar. A escolha da tecnologia (Animator/Mecanim, Playables próprios ou plugin) → **ADR crítico**, previsto logo após os GDDs de Fundação e Núcleo.

## Player Fantasy

**Direta no efeito, indireta no sistema: cada golpe tem corpo.**

O momento-âncora é o golpe forte do guerreiro. O jogador aperta o forte e o personagem gira o quadril, puxa a espada para trás e dá um passo largo com o pé esquerdo. A lâmina desce e para no impacto, e o corpo recolhe para a guarda 60 cm à frente de onde começou. Ninguém deslizou: o passo é do clipe e o pé ficou plantado enquanto o peso passava por ele. É o que o pipeline já provou no teste STEP (raiz avançando 0,600 m contra 0,600 m do quadril no Blender, deriva dos pés plantados de 0,03 mm). Isso cumpre o **Pilar 2 (Golpe com peso)**: "Cada ataque e cada feitiço tem animação, compromisso e consequência. A fluidez vem de cancelamentos desenhados."

O segundo momento é a leitura do inimigo. O chefe da arena ergue o machado. O jogador vê a preparação, reconhece o golpe e esquiva no tempo certo, porque a janela de perigo que o Frame data usa é exatamente a mesma imagem que ele está vendo. "O inimigo também se compromete e telegrafa (leitura justa)." Se o tempo lógico e a imagem se desencontrassem por um quadro que fosse, a leitura deixaria de ser justa.

O que essa fantasia exige do resto do design: o tempo da ação vem da animação, não de um timer paralelo (Core Rules 3); eventos nunca pulam, mesmo com queda de quadros (regra 7); root motion aplicado pela Locomoção sem deslizar (regra 9); e misturas curtas nos cancelamentos, para que fluidez não vire golpe pela metade (F3).

*Alternativas consideradas e descartadas:* "responsividade total" (todo input interrompe a animação na hora) foi descartada porque contraria o teste de design do Pilar 2: "entre responder na hora e respeitar a animação, vence a animação". "Animação procedural física" (corpo inteiro por física ativa) foi descartada porque o custo e o risco não cabem num time indie. A física fica para a reação e a morte (sistema 19, Vertical Slice).

## Detailed Design

### Core Rules

**Visão das lentes (aplicadas por Igris, sem agentes).** A categoria é Core, mas o sistema é de animação e movimento de personagem, então usei a união das linhas Foundation e Animation da tabela de roteamento:
- *game-designer:* o controlador é onde o Pilar 2 vira regra ou morre. Nenhum caminho pode deixar a lógica de combate avançar sem a animação: se a animação congela (hit-stop), a janela de dano congela junto.
- *systems-designer:* estados de reprodução separados dos estados de combate (esses são do 5). Toda ordem tem resposta definida em qualquer estado, inclusive "toque uma ação" durante uma mistura.
- *art-director:* as misturas não podem esconder a antecipação. Um golpe que entra misturado por 0,2 s perde a preparação, que é exatamente o telégrafo. Misturas de entrada curtas em golpes, longas só em locomoção. A pose de guarda é a âncora visual de todas as transições (art bible 5.3: proporções e silhuetas legíveis).
- *technical-artist:* todos os humanoides compartilham um esqueleto Humanoid, o mesmo do equipamento modular (36, art bible 8.A, cortes fixos). Criaturas usam esqueleto Generic próprio. Camadas aditivas custam pouco e IK em tempo de jogo custa mais: no MVP, IK só nos pés e desligável. O orçamento por ator precisa caber em 60 fps com uns 10 atores na arena.
- *gameplay-programmer:* o tempo da ação precisa ser independente da taxa de quadros. Queda de quadros não pode pular evento. O root motion é entregue como delta por passo, e quem move o corpo com colisão é a Locomoção (3).
- *engine-programmer:* a animação de gameplay não pode depender do culling de renderização. Fora da tela os ossos podem parar, mas o tempo da ação e os eventos continuam. → ADR (Mecanim, Playables ou plugin; o Playables Delay foi removido no 6.7).
- *Tensões decididas (delegadas a Igris):* (1) **eventos de quadro nos dados da ação**, não como eventos dentro do clipe: ajusta-se sem reimportar e o disparo é determinístico. (2) **Tempo em quadros de referência de 60 Hz**, com clipes feitos a 30 fps (pipeline atual): cada quadro do clipe vale 2 quadros de referência, e as janelas de parry ganham a precisão de 1/60 s.

**Regras:**

1. **Genérico por ator.** O mesmo controlador serve jogador, inimigos e chefes (nota TD B4). Nada nele sabe se o ator é o jogador.
2. **Ação.** Toda animação jogável é uma **ação**, uma definição do Banco de dados (6) do tipo `acao`. O controlador lê dela:
   - `clipe`: referência ao clipe;
   - `mistura_entrada`: segundos de mistura ao entrar;
   - `loop`: se repete;
   - `root_motion`: se usa o deslocamento do clipe, e com que `escala_root`;
   - `camada`: corpo inteiro ou aditiva;
   - `eventos_quadro`: lista de (quadro de referência, ID de evento);
   - `velocidade_base`.

   As janelas (dano, cancelamento, invencibilidade) também moram na definição da ação, mas pertencem ao esquema do Frame data (5). O controlador não as interpreta.
3. **O tempo da ação vem da animação.** O controlador mantém, para cada ator, o tempo da ação atual em segundos (`t_acao`) e em quadros de referência (`quadro_ref`, F2). O Frame data (5), o Áudio (52) e o VFX (10) leem esse tempo. Nenhum deles conta o próprio timer para a mesma ação.
4. **Relógio.** O tempo da ação avança com o **tempo de jogo** do Bootstrap (59). Pausa e câmera lenta global valem para todos os atores automaticamente. A velocidade de cada ator ainda é multiplicada pela **velocidade local** e pela velocidade da ação (F1).
5. **Velocidade local.** Qualquer sistema autorizado pode pedir uma velocidade local para um ator, com duração. É assim que o hit-stop local do Impacto (18) congela atacante e alvo sem parar o mundo. Vários pedidos ao mesmo tempo → vale o menor. A duração conta em tempo de jogo.
6. **Ordem de tocar.** O Frame data (5), depois de arbitrar, manda "toque a ação X". O controlador começa X no quadro 0 e mistura a partir da pose atual com a `mistura_entrada` de X, ou com a mistura de cancelamento, se o 5 informar que é um cancelamento (F3). O controlador nunca recusa uma ordem: a arbitragem já foi feita.
7. **Eventos nunca pulam.** A cada passo, o controlador dispara, em ordem de quadro, **todos** os eventos de quadro com quadro no intervalo (quadro anterior, quadro atual] (F4). Uma queda de quadros que pula do quadro 10 para o 14 dispara os eventos 11, 12, 13 e 14, nessa ordem. Eventos de uma ação interrompida que ainda não chegaram não disparam. Em loop, usar o intervalo absoluto de F4, incluindo as viradas de ciclo, e emitir cada evento com o quadro local *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.
8. **Fim da ação.** Uma ação sem loop termina quando o tempo chega ao fim do clipe. Então o controlador avisa "ação terminou" e volta à **pose neutra** do ator: locomoção ou guarda parada. O Frame data (5) pode encadear outra ação antes disso, nas janelas de cancelamento.
9. **Root motion.** Se a ação usa root motion, o controlador extrai a cada passo o deslocamento horizontal (XZ) e o giro em Y do clipe, multiplica por `escala_root` e entrega à Locomoção (3) como delta. **A altura não vem do clipe** (assada, como no pipeline STEP). A Locomoção aplica o delta com colisão. Se uma parede bloqueia, o corpo para e a animação continua: ela não acelera nem trava para compensar.
10. **Locomoção é uma ação contínua.** Na pose neutra, o controlador toca a mistura de locomoção a partir da **intenção de movimento** que a Locomoção (3) publica: velocidade e direção relativas ao ator (nota TD A4). No MVP: parado, andar, correr, partida e parada. Viradas no lugar e passos laterais de guarda entram quando o GDD do 3 pedir.
11. **Camadas.** A camada base é o corpo inteiro: locomoção e todas as ações de combate. Por cima dela, uma **camada aditiva de reação** toca pequenos trancos que não interrompem a ação, como um golpe absorvido por super armor (decisão do 5/18). **IK de pés** (MVP, desligável) ajusta os pés ao chão na locomoção e é desligado durante as ações de combate, para não mexer no que o pipeline assou. Não existe camada de "parte de cima" para atacar andando: o anti-pilar proíbe atacar andando de lado.
12. **Esqueleto compartilhado.** Todos os humanoides usam o mesmo esqueleto Humanoid e as mesmas ações, quando o GDD dono permite. O Equipamento modular (36) prende as peças nesse esqueleto. Criaturas e chefes não humanos têm esqueleto Generic próprio e ações próprias.
13. **Fora da tela.** Atores fora da câmera podem parar de atualizar os ossos para economizar, mas **o tempo da ação, os eventos de quadro e o root motion continuam calculados**. Um golpe de um inimigo fora da tela acerta no mesmo quadro em que acertaria visível.
14. **Morte.** Uma ação de morte termina **congelada no último quadro**, sem voltar à pose neutra, até o ator ser removido ou o ragdoll (19, VS) assumir.

### States and Transitions

Estados de **reprodução** por ator (não são estados de combate; esses são do Frame data 5):

| Estado | Entra quando | Sai para | Gatilho | O que entrega |
|---|---|---|---|---|
| **Neutro** | Fim de ação sem loop; nascimento do ator | Misturando | Ordem "toque a ação X" | Mistura de locomoção pela intenção de movimento; root motion da locomoção, se houver |
| **Misturando** | Ordem de tocar com mistura > 0 | Executando | Fim da mistura | Tempo da ação **já correndo desde o quadro 0**; eventos disparam normalmente durante a mistura |
| | | Misturando (nova) | Nova ordem durante a mistura | — |
| **Executando** | Fim da mistura, ou ordem com mistura 0 | Neutro | Fim do clipe (sem loop) | Tempo da ação, eventos, root motion |
| | | Misturando | Nova ordem (cancelamento ou interrupção) | |
| | | Morto | Ordem de ação de morte, ao terminar | |
| **Congelado** (modificador) | Velocidade efetiva = 0 (pausa, hit-stop local) | Estado anterior | Velocidade efetiva > 0 | Nada avança: tempo, eventos e root motion parados |
| **Morto** | Fim da ação de morte | Inativo | Ator removido, ou o ragdoll assume (19, VS) | Último quadro mantido |
| **Inativo** | Ator removido ou desativado | — | — | Nada |

Ponto decidido: **o tempo da ação começa no quadro 0 no momento da ordem**, mesmo durante a mistura. Assim o quadro 6 de um golpe chega 0,10 s de jogo após a ordem a 1× ou 0,08 s a 1,25×, sem congelamento, misturado ou não, e o Frame data nunca precisa descontar a mistura.

### Interactions with Other Systems

| Sistema | O que entra no controlador | O que sai do controlador | Dono da interface |
|---|---|---|---|
| Bootstrap (59) | Tempo de jogo (já com pausa e escala global) | — | 59 |
| Banco de dados (6) | Definições `acao` (clipe, mistura, eventos, root motion) | — | 6 (regras); 4 (campos de reprodução); 5 (campos de janela) |
| Frame data e arbitragem (5) | Ordem "toque a ação X" e aviso de cancelamento | `t_acao`, `quadro_ref`, "ação terminou", eventos de quadro | 4 (tempo e eventos); 5 (ordens) |
| Locomoção (3) | Intenção de movimento (velocidade e direção) | Delta de root motion por passo | 4 (delta); 3 (aplicação com colisão) |
| Impacto e hit-stop (18) | Pedido de velocidade local (hit-stop) e de reação aditiva | — | 4 |
| Ataque (12), Defesa (13), IA (20), Chefes (21), Magia (22, VS) | Nada direto: pedem ações pelo 5 | Leem estado e tempo pelo 5 | 5 |
| Equipamento modular (36) | Peças presas ao esqueleto compartilhado | Padrão de esqueleto (nota TD B3) | 36 registra; 4 respeita |
| Áudio (52), VFX (10) | — | Eventos de quadro com ID de som ou efeito e a posição do osso | 4 emite; 52 e 10 tocam |
| Câmera (2) | — | Nada direto (a câmera segue o Transform alvo, nota TD A4) | — |
| Física de reação e morte (19, VS) | Assume o corpo na morte | Pose final congelada | 19 |
| Debug (56) | Pedido de mostrar o tempo e os eventos por ator | Sobreposição com quadro atual, ação e eventos | 4 |

## Formulas

### F1. Avanço do tempo da ação

The delta_t_acao formula is defined as:

`delta_t_acao = delta_t_jogo × vel_local × vel_acao`, com `vel_acao = clamp(velocidade_base × mod_velocidade, vel_min_acao, vel_max_acao)` Aplicar ainda o teto de velocidade da preparação quando definido na ficha (1× para golpe perigoso, Chefes 21).

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| delta_t_jogo | float (s) | 0–~0.1 | calculated | Passo do tempo de jogo do Bootstrap (59), já com pausa e escala global (F1 do 59) |
| vel_local | float | 0–1 | calculated | Menor pedido de velocidade local ativo para o ator (hit-stop local do 18); 1 sem pedidos |
| velocidade_base | float | 0.8–1.25 | data file (definição da ação) | Velocidade autoral da ação. 1 é o tempo aprovado no pipeline |
| mod_velocidade | float | 0.5–2 | calculated (Atributos, 58) | Modificador de build ou de efeito (lentidão, pressa) |
| vel_min_acao | float | 0.8 | data file | Piso: mais lento que isso descaracteriza o golpe |
| vel_max_acao | float | 1.25 | data file | Teto: mais rápido que isso apaga o compromisso (Pilar 2) |

**Output Range:** 0 (pausa ou hit-stop) até 1.25 × delta_t_jogo. As janelas do Frame data são contadas em tempo **da ação**, então uma ação a 1.25× tem todas as janelas 20% mais curtas em tempo real, proporcionalmente. Isso é intencional: o golpe fica mais rápido sem mudar a sua forma.
**Example:** quadro a 60 fps (delta_t_jogo = 1/60 s), sem hit-stop, ação com velocidade_base 1 e build com mod 1.4 → vel_acao = clamp(1.4, 0.8, 1.25) = 1.25 → delta_t_acao = 0.0167 × 1 × 1.25 = **0.0208 s**. Com hit-stop local de 0.1 → **0.0021 s**.
**Boundaries checados:** mod_velocidade 0 → clamp em 0.8, nunca para o golpe (parar é papel da velocidade local). vel_local 0 → delta 0 = Congelado. delta_t_jogo 0 (pausa) → 0. Por que um teto de 1.25: acima disso, a preparação de 12 quadros de referência de um golpe forte cairia abaixo de 10 quadros reais, e a antecipação deixaria de ser legível.

### F2. Quadro de referência

The quadro_ref formula is defined as:

`quadro_ref = floor(t_acao × taxa_referencia + epsilon)` e `quadro_clipe = floor(t_acao × fps_clipe + epsilon)`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| t_acao | float (s) | 0–duracao_clipe | calculated | Tempo da ação desde a ordem de tocar (F1 acumulado) |
| taxa_referencia | int (Hz) | 60 | constant | Unidade de tempo de todo o combate (quadros de referência) |
| fps_clipe | int | 30 | data file (importação) | Taxa em que o clipe foi feito; o pipeline atual usa 30 |
| epsilon | float | 1e-4 | constant | Folga contra erro de ponto flutuante na borda do quadro |

**Output Range:** 0 até `duracao_clipe × 60`. **Example:** t_acao = 0.25 s → quadro_ref = floor(15.0001) = **15**; quadro_clipe = floor(7.5001) = **7**. Um clipe de 30 fps com 24 quadros (0.8 s) dura **48 quadros de referência**.

### F3. Mistura efetiva

The mistura_efetiva formula is defined as:

`mistura_efetiva = cancelamento ? min(mistura_entrada, mistura_cancelamento) : mistura_entrada`, validada por `mistura_entrada ≤ t_antecipacao / 3`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| mistura_entrada | float (s) | 0–0.3 | data file (definição da ação) | Padrões: golpe 0.08, esquiva 0.05, reação 0.03, locomoção 0.2 |
| mistura_cancelamento | float (s) | 0–0.1 | data file | Mistura quando o 5 informa cancelamento. Padrão 0.05 |
| cancelamento | bool | — | calculated (Frame data, 5) | Se a ordem veio de uma janela de cancelamento |
| t_antecipacao | float (s) | — | data file (definição da ação, campo do 5) | Duração da preparação do golpe até o primeiro quadro ativo |

**Output Range:** 0 a 0.3 s. A regra de validação (mistura até 1/3 da antecipação) é a lente do art-director: com mais que isso, a mistura come o telégrafo. Uma ação que viola a regra gera **aviso** de validação do Banco de dados (6), não erro, porque às vezes é desejado.
**Example:** cancelamento do fraco_1 para o fraco_2 (mistura_entrada 0.08) → min(0.08, 0.05) = **0.05 s**. Golpe forte com antecipação de 0.4 s e mistura 0.08 → 0.08 ≤ 0.133 ✔.

### F4. Disparo de eventos de quadro

`dispara(e) ⇔ quadro_anterior < quadro(e) ≤ quadro_atual`, em ordem crescente de quadro e, no mesmo quadro, na ordem da lista

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| quadro_anterior | int | −1–N | calculated | quadro_ref do passo anterior; −1 no início da ação, para o evento do quadro 0 disparar |
| quadro_atual | int | 0–N | calculated | quadro_ref deste passo (F2) |
| quadro(e) | int | 0–N | data file (eventos_quadro da ação) | Quadro de referência do evento |

**Output Range:** de 0 a todos os eventos restantes num passo. **Example:** queda de quadros de 10 → 14 com eventos em 12 (som de corte) e 14 (contato do pé) → disparam **12, depois 14**, no mesmo passo. Em loop de N quadros, aceitar eventos e em [0,N) e emitir cada ocorrência k × N + e dentro do intervalo absoluto (anterior, atual], com k inteiro ≥ 0. Preservar a ordem mesmo em vários ciclos e acumular o root motion dos trechos atravessados. Exemplo com N = 48 e avanço de 46 até 50, os eventos locais 47, 0 e 2 ocorrem em 47, 48 e 50. O intervalo absoluto serve só para detectar e ordenar: cada evento de loop é **emitido com o quadro local** (47, 0 e 2), não com o absoluto *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.

### F5. Root motion entregue

`delta_root = delta_clipe_XZ(t_acao_anterior → t_acao_atual) × escala_root`; `giro_root = delta_clipe_Y(...)`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| delta_clipe_XZ | vetor (m) | — | calculated (amostrado do clipe) | Deslocamento horizontal da raiz entre os dois tempos da ação |
| delta_clipe_Y | float (°) | — | calculated | Giro da raiz no eixo vertical |
| escala_root | float | 0.8–1.2 | data file (definição da ação) | Ajuste de alcance sem refazer o clipe |

**Output Range:** por ação, o deslocamento total do clipe × escala. **Example:** golpe forte do teste STEP (0.600 m) com escala 1.1 → **0.66 m** de avanço. Como o delta é amostrado entre dois tempos da ação, e não multiplicado pelo delta de tempo, uma queda de quadros não muda o deslocamento total.

### F6. Orçamento de animação por quadro

The custo_animacao formula is defined as:

`custo_animacao = n_visiveis × c_visivel + n_ocultos × c_oculto ≤ teto_animacao`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| n_visiveis | int | 0–20 | calculated | Atores animados na tela |
| n_ocultos | int | 0–40 | calculated | Atores ativos fora da tela (só tempo, eventos e root motion) |
| c_visivel | float (ms) | 0.05–0.3 | calculated (medido no Profiler) | Custo de um ator visível com IK de pés |
| c_oculto | float (ms) | 0.005–0.05 | calculated (medido) | Custo de um ator fora da tela |
| teto_animacao | float (ms) | 2.0 | data file | Fatia da animação nos 16.7 ms do quadro a 60 fps |

**Output Range:** MVP (jogador + chefe + 4 comuns visíveis): 6 × 0.15 = **0.9 ms**. Luta em grupo do Vertical Slice (12 visíveis, 10 ocultos): 1.8 + 0.2 = **2.0 ms**, no limite. Por isso o Vertical Slice limita lutas a ~12 atores animados ao mesmo tempo, ou desliga o IK de pés dos inimigos distantes.
**Example:** 8 visíveis × 0.15 + 6 ocultos × 0.02 = 1.2 + 0.12 = **1.32 ms** ≤ 2.0.

*Lente systems-designer aplicada:* nenhum laço de realimentação. O único ponto perigoso (velocidade de build sem teto) ficou fechado pelo clamp de F1. Não há divisão nem valor ilimitado.

## Edge Cases

**Ordens e misturas**
- **Se chega uma ordem nova durante uma mistura**: a mistura atual é abandonada e uma nova mistura começa da **pose atual já misturada**, nunca da pose da ação antiga pura. Assim não há salto visual.
- **Se a mesma ação é pedida de novo enquanto toca** (por exemplo, o fraco_1 repetido por um cancelamento desenhado pelo 5): ela recomeça no quadro 0 com a mistura de cancelamento. Os eventos já disparados disparam de novo, porque é outra execução.
- **Se chegam duas ordens de tocar no mesmo passo para o mesmo ator**: vale a última, e a primeira nunca começa nem dispara eventos. O Frame data (5) é quem garante uma ordem por passo; se chegarem duas, há um aviso no log de desenvolvimento.
- **Se uma ação tem mistura de entrada maior que a própria duração**: a mistura é cortada na duração da ação, e a validação do banco já tinha emitido aviso.

**Tempo e eventos**
- **Se uma queda de quadros pula vários quadros de referência**: todos os eventos cruzados disparam no mesmo passo, em ordem (F4). O root motion do trecho é entregue inteiro (F5), e a Locomoção aplica com colisão de uma vez.
- **Se um evento está no último quadro da ação**: ele dispara antes do aviso "ação terminou", no mesmo passo.
- **Se a ação é interrompida no mesmo passo em que cruzaria um evento**: os eventos até o quadro atual da ação antiga disparam primeiro, e só depois a ação nova começa. O que já aconteceu na imagem nunca fica sem o evento.
- **Se a velocidade efetiva vai a 0 no meio de uma mistura** (hit-stop ou pausa): a mistura congela junto e retoma com o tempo que faltava. Nada avança em segundo plano.
- **Se dois pedidos de velocidade local se sobrepõem** (hit-stop do ataque e um efeito de lentidão): vale o menor, cada um com a sua duração. Ao expirar o menor, passa a valer o próximo.
- **Se o ator fica fora da tela no meio de um golpe**: os ossos podem parar de atualizar, mas o tempo, os eventos e o root motion continuam (regra 13). Ao voltar à tela, a pose aparece no quadro certo, sem recomeçar.

**Root motion**
- **Se o root motion empurra o ator contra uma parede ou outro ator**: a Locomoção bloqueia o deslocamento e a animação continua no tempo normal. O ator fica "golpeando no lugar". Não há deslize lateral automático no MVP; se o playtest pedir, a regra vai para o GDD do 3.
- **Se o root motion levaria o ator para fora de uma borda**: decisão da Locomoção (3), que é dona da colisão e da queda. A arena do MVP é plana e fechada.
- **Se uma ação com root motion recebe escala_root fora de 0.8–1.2**: erro de validação no Banco de dados, build bloqueado.

**Dados ausentes e morte**
- **Se a ação pedida não existe no banco**: o controlador não toca nada e devolve `UnknownAction` à ordem; o log registra o ID (regra de consulta segura do 6). O estado do ator não muda e **não** é emitido "ação terminou" (`ActionFinished`); quem pediu trata o resultado síncrono (ADR-002) *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.
- **Se o clipe referenciado não carregou**: igual ao caso anterior. No build de desenvolvimento, o Debug mostra o ID na tela.
- **Se o ator morre no meio de uma ação**: o 5 manda a ação de morte com mistura de reação (0.03 s), os eventos restantes da ação interrompida não disparam e a morte termina congelada (regra 14).
- **Se um ator morto recebe ordem de tocar**: a ordem é ignorada, com log. Só o ragdoll (19) ou a remoção tiram um ator de Morto.
- **Se o jogador pausa no último quadro da ação de morte**: nada muda, e o Bootstrap (59) já está em Derrota, onde a pausa nem é aceita.

## Dependencies

**Upstream (este sistema depende de):**

| Sistema | Tipo | Interface |
|---|---|---|
| Bootstrap (59) | Obrigatória | Tempo de jogo com pausa e escala global |
| Banco de dados (6) | Obrigatória | Definições `acao` (campos de reprodução) |

O índice lista o 4 sem dependências. Os dois acima são dependências da Fundação, e o índice deve ser atualizado na Phase 5.

**Downstream (dependem deste sistema):**

| Sistema | Tipo | Interface |
|---|---|---|
| Frame data e arbitragem (5) | Obrigatória | Manda ordens; lê tempo, quadro e eventos |
| Locomoção (3) | Obrigatória | Publica intenção; recebe delta de root motion |
| Equipamento modular (36) | Obrigatória | Esqueleto compartilhado |
| Ataque (12), IA (20) | Obrigatória | Indiretamente, pelo 5; ações próprias no banco |
| Áudio (52) | Obrigatória | Eventos de quadro com ID de som |
| Impacto e hit-stop (18) | Obrigatória | Velocidade local; camada aditiva de reação |
| VFX (10) | Obrigatória | Eventos de quadro com ID de efeito e osso |
| Debug (56) | Suave | Sobreposição de tempo e eventos |
| Magia de combate (22, VS) | Obrigatória | Ações de conjuração |
| Física de reação e morte (19, VS) | Obrigatória | Assume o corpo na morte |
| Agarrões (57, Full Vision) | Obrigatória | Ações em par sincronizadas (fora do escopo desta versão) |

**Bidirecionalidade:** o índice já lista o 4 em "Depends On" para 5, 3, 36, 12, 20, 52 e 22. Faltam 18, 10, 56 e 19, que devem citá-lo nos seus GDDs. Os GDDs do 59 e do 6 não citam o 4 como dependente; o 59 já lista "Animação (4)" entre os usuários do tempo de jogo, e o 6 lista o tipo `acao` com o 5, 12 e 13 como donos, mas deve incluir o 4 como dono dos campos de reprodução (atualizar o 6).

## Tuning Knobs

Knobs globais no asset de configuração do controlador; knobs por ação na definição `acao` do Banco de dados (6).

| Knob | Onde | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|---|
| vel_min_acao | global | 0.8 | 0.7–1.0 | Lentidões de build quase sem efeito | Golpe lento demais, descaracterizado | mod_velocidade (58) |
| vel_max_acao | global | 1.25 | 1.0–1.4 | Apaga o compromisso (Pilar 2) | Builds de velocidade inúteis | mod_velocidade (58); janelas do 5 |
| mistura_cancelamento | global | 0.05 s | 0.0–0.1 | Cancelamentos moles, "nadando" | Corte seco visível | mistura_entrada |
| teto_animacao | global | 2.0 ms | 1.0–3.0 | Esconde atores demais por quadro | Força desligar o IK cedo demais | F6, número de atores por luta |
| ik_pes_ativo | global | ligado | ligado/desligado | — | Pés atravessando degraus | Custo F6 |
| velocidade_base | por ação | 1.0 | 0.8–1.25 | Ação apressada | Ação arrastada | Janelas do 5 escalam junto |
| mistura_entrada | por ação | golpe 0.08, esquiva 0.05, reação 0.03, locomoção 0.2 | 0–0.3 | Come a antecipação (F3) | Salto visual na entrada | t_antecipacao (aviso de validação) |
| escala_root | por ação | 1.0 | 0.8–1.2 | Patina, o pé desliza | Alcance curto, o golpe não chega | Alcance do golpe (12) |
| eventos_quadro | por ação | — | quadro 0–fim | — | — | Som (52), efeito (10), dano (5/15) |

`taxa_referencia` (60 Hz) é constante: mudar quebraria todas as janelas já autorizadas em quadros.

## Visual/Audio Requirements

Categoria Core com retorno visual direto. Lente art-director aplicada a partir da art bible (Seções 5 e 8).
- **Antecipação legível:** a mistura nunca passa de 1/3 da preparação do golpe (F3). A pose de preparação é a leitura do inimigo, e o pipeline deve marcar a preparação de cada golpe de inimigo para o Frame data.
- **Peso e pose (art bible 9.6, Frazetta):** o controlador preserva os quadros-chave de impacto e de pose. Nada de suavização automática por curva sobre as ações de combate; as curvas aprovadas no Blender vão como estão.
- **Pés plantados:** deriva dos pés dentro das janelas de contato abaixo de 1 cm em jogo, o mesmo critério do pipeline STEP.
- **Silhueta com equipamento (art bible 8.A):** as peças modulares acompanham o esqueleto compartilhado, sem atravessar o corpo nas poses extremas dos golpes. Isso é testado com um personagem antes da produção em série.
- **Áudio:** os eventos de quadro carregam os IDs de som (passos, corte de ar, impacto do golpe). O que cada um soa é do 52. O controlador garante só o quadro exato.
- **VFX:** os rastros de arma e as faíscas saem dos eventos de quadro com o osso de origem, como a ponta da lâmina. O visual é do 10.

📌 **Asset Spec** — os requisitos de animação estão definidos. Depois da art bible aprovada, rodar `/asset-spec system:controlador-de-animacao` para listar os clipes do MVP (locomoção, combo fraco/forte, esquiva, defesa, reações, morte, pegar item) com os parâmetros do pipeline.

## Game Feel

- **Latência de entrada:** da ordem do Frame data até a primeira pose nova visível, no máximo 1 quadro (16.7 ms a 60 fps), mais a mistura da ação. O controlador não acrescenta atraso próprio.
- **Peso sem lentidão:** o peso vem da antecipação e do hit-stop local (18), não de uma resposta lenta. A sensação-alvo é "aperto e o corpo responde já, mas o golpe precisa do tempo dele".
- **Cancelamentos fluidos:** a mistura de cancelamento de 0.05 s faz um combo parecer uma frase contínua, sem picotes.
- **Sem deslize:** pé plantado não desliza (≤ 1 cm) e personagem parado não "patina" na troca de locomoção para ação.
- *Playtest do Nível 0:* o peso visual do golpe em jogo é a questão que o pipeline ainda não validou (pipeline.md: "Ainda não validado: peso visual em gameplay"). Primeiro knob a mexer: mistura_entrada dos golpes. Depois, o hit-stop no GDD do 18.

## UI Requirements

Nenhuma interface para o jogador. **Ferramenta de debug (56, build de desenvolvimento):** sobreposição por ator com a ação atual, o quadro de referência, o estado de reprodução, a velocidade efetiva e os últimos eventos disparados. Serve para conferir janelas quadro a quadro.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Tempo de jogo, pausa, escala global | Bootstrap (59) | F1 do 59; regra 9 | Designed (2026-12-24) |
| Definições `acao`, consulta segura, validação | Banco de dados (6) | Regras 1, 7, 10 | Designed (2026-12-24); precisa listar o 4 como dono dos campos de reprodução |
| Janelas, arbitragem, cancelamento | Frame data (5) | Ordens e campos de janela | Designed (2026-12-24) |
| Intenção de movimento e colisão | Locomoção (3) | Root motion | Designed (2026-12-24); taxa anti-deslize (F6 do 3) e guarda em 4 direções no MVP |
| Hit-stop local e reação aditiva | Impacto (18) | Velocidade local | Designed (2026-12-24); vel_hitstop 0,1 |
| Esqueleto compartilhado, cortes fixos | Equipamento modular (36); art bible 8.A e 8.C-4 | Padrão de esqueleto | Art bible aprovada; 36 não escrito |
| Resultados do pipeline (STEP, TwoHand) | `design/animation/pipeline.md` | Root motion XZ pelo centro de massa, 30 fps, IK assado | Validado em 2026-12-22 |
| Pose e peso | Art bible 5.3 e 9.6 | Leitura e foco | Aprovada |
| "A animação manda"; anti-pilar de atacar andando de lado | Conceito, Core Loop, Pilar 2 e Anti-Pillars | Princípio do sistema | Aprovado |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = teste automatizado (PlayMode com PlayableGraph ou Animator avançado por deltas fixos, como no StepCheck); **[Tela]** = captura retida; **[Play]** = playtest.

**Tempo e eventos (regras 3, 4, 7; F1, F2, F4)**
1. **[Auto]** **GIVEN** uma ação de 24 quadros de clipe a 30 fps, **WHEN** tocada a velocidade 1 até o fim, **THEN** o aviso "ação terminou" chega em t_acao = 0.8 s (± 1/60 s) e o último quadro_ref reportado é 48 (F2).
2. **[Auto]** **GIVEN** eventos nos quadros 0, 12 e 14, **WHEN** a ação é avançada com passos que vão de 10 direto para 14, **THEN** disparam 0 (no início), depois 12 e 14 no mesmo passo, nessa ordem (F4). Em loop de 48 quadros, congelar em 46 e avançar até 50 após retomar. Exigir silêncio durante a pausa e eventos 47, 0 e 2 uma vez cada, nessa ordem.
3. **[Auto]** (F1) **GIVEN** velocidade_base 1 e mod_velocidade 1.4, **THEN** vel_acao = 1.25. **GIVEN** mod 0, **THEN** vel_acao = 0.8. **GIVEN** um pedido de velocidade local 0 por 0.1 s, **THEN** t_acao não avança por 0.1 s de tempo de jogo e depois retoma. A 1,25× sem teto adicional ou pausa, o quadro 6 chega em 0,08 s de jogo (± um passo).
4. **[Auto]** **GIVEN** o Bootstrap com pausa ativa por 5 s no quadro 20 de uma ação, **WHEN** despausa, **THEN** a ação continua do quadro 20 e nenhum evento disparou durante a pausa.
5. **[Auto]** **GIVEN** uma ação interrompida no quadro 30 que tinha um evento no quadro 40, **WHEN** a nova ação começa, **THEN** o evento 40 nunca dispara.

**Misturas e ordens (regras 6, 8; F3)**
6. **[Auto]** **GIVEN** uma ordem de tocar com mistura de 0.08 s, **WHEN** a mistura está na metade, **THEN** o quadro_ref já é ≥ 2 (o tempo começa no quadro 0 da ordem, não no fim da mistura).
7. **[Auto]** (F3) **GIVEN** um cancelamento de uma ação com mistura_entrada 0.08, **THEN** a mistura efetiva é 0.05. **GIVEN** uma ação com antecipação 0.15 s e mistura 0.08, **THEN** a validação do banco emite aviso (0.08 > 0.05).
8. **[Auto]** **GIVEN** uma ordem nova no meio de uma mistura, **WHEN** a pose é amostrada no passo da troca, **THEN** a diferença máxima de posição de qualquer osso entre o passo anterior e o atual é ≤ 2 cm (sem salto).
9. **[Auto]** **GIVEN** uma ação sem loop que termina, **WHEN** nenhuma ordem nova chega, **THEN** o ator volta ao Neutro e toca a locomoção.

**Root motion (regra 9; F5)**
10. **[Auto]** **GIVEN** o clipe do teste STEP importado no projeto do jogo, **WHEN** tocado inteiro com escala_root 1 e sem obstáculo, **THEN** o ator avança 0.600 m (± 3 cm) e os pés plantados derivam < 1 cm dentro das janelas de contato (critério do pipeline).
11. **[Auto]** (F5) **GIVEN** a mesma ação tocada a 60 fps e com quedas para 20 fps, **WHEN** comparada, **THEN** o deslocamento total difere < 1 cm.
12. **[Auto]** **GIVEN** uma parede a 0.3 m à frente, **WHEN** o golpe com 0.6 m de root motion é tocado, **THEN** o ator para na parede, a ação termina no tempo normal e nenhum evento é pulado.

**Genérico, fora da tela e morte (regras 1, 13, 14)**
13. **[Auto]** **GIVEN** um inimigo e o jogador com a mesma ação, **WHEN** tocados, **THEN** quadros e eventos coincidem (mesmo componente, nenhuma regra de jogador).
14. **[Auto]** **GIVEN** um inimigo fora da câmera no meio de um golpe, **WHEN** o golpe chega ao evento de contato, **THEN** o evento dispara no mesmo quadro_ref que dispararia visível.
15. **[Auto]** **GIVEN** a ação de morte, **WHEN** termina, **THEN** a pose fica no último quadro e uma ordem de tocar posterior é ignorada com log.
16. **[Auto]** **GIVEN** uma ação cujo ID não existe, **WHEN** pedida, **THEN** nada toca, o ator fica em Neutro, o log registra o ID e o jogo não lança exceção.

**Orçamento e visual (F6)**
17. **[Auto]** (F6) **GIVEN** a arena do MVP com 6 atores visíveis na RTX 4050 Laptop, **WHEN** medido no Profiler por 60 s de luta, **THEN** o custo médio da animação ≤ 2.0 ms por quadro (meta 0.9 ms).
18. **[Tela]** Capturas frontal e lateral do golpe forte do guerreiro em jogo, no quadro de impacto, retidas em `production/qa/evidence/`, com o pé de apoio plantado e o equipamento sem atravessar o corpo.
19. **[Play]** Playtest do Nível 0: Victor julga se o golpe tem peso em jogo (a validação que o pipeline deixou em aberto). O resultado vai para o REPORT.md do protótipo.

*Lacunas apontadas pela lente QA:* a camada aditiva de reação e o hit-stop local só são testáveis com o 18; a intenção de movimento, com o 3. O critério 19 é subjetivo de propósito e fica como playtest.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Tecnologia: Animator/Mecanim com estados, Playables próprios (como nos testes do pipeline) ou um plugin de animação? Critérios: tempo por quadro exato, ordens por código, eventos determinísticos, custo zero de licença ou compatível com o orçamento indie. | `/architecture-decision` (ADR crítico de animação) | Logo após os GDDs de Fundação e Núcleo, antes do código do MVP |
| A referência `modules/animation.md` foi escrita para o 6.3 e não revalidada no 6.7. O Playables Delay foi removido no 6.7. | technical-director | No ADR de animação |
| Passos laterais e virada no lugar na guarda (lock-on): entram no MVP ou no 1A? | GDD da Locomoção (3) e da Câmera (2) | Ao escrever o 3 |
| Malha deformável real (personagem do Meshy riggado) ainda não passou pelo pipeline: só manequins de peças rígidas. | Victor + Igris (teste do fluxo Meshy → armadura modular) | Protótipo do Nível 0 |
| Deslize lateral automático ao golpear contra parede. | GDD da Locomoção (3) | Depois do playtest do Nível 0 |
