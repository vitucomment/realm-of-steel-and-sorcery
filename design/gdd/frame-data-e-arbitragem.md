# Frame data e arbitragem de ações

> **Status**: Approved (revalidado 2026-12-24)
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; fantasia ↔ regras 9–11 coerentes com o Pilar 2; sem stamina mantido)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "A fluidez vem de cancelamentos desenhados"

## Summary

Juiz do combate: cada ação tem uma ficha de quadros (fases e janelas de golpe, cancelamento, invencibilidade, super armor, giro e sinal) e este sistema decide, a cada passo, qual pedido de ação vira ordem ao Controlador de animação. Dono do buffer de entrada (10 quadros), da prioridade entre ações forçadas e voluntárias e da consulta "invencível?" que abre o pipeline de acerto. Genérico por ator: jogador e inimigos seguem as mesmas regras.

> **Quick reference** — Layer: `Core` · Priority: `MVP` · Key deps: `Controlador de animação (4); Banco de dados (6); Bootstrap (59)`

## Overview

O Frame data e arbitragem de ações é o juiz do combate. Toda ação jogável (golpe fraco, golpe forte, esquiva, parry, reação a um golpe, morte) tem uma **ficha de quadros** na definição `acao` do Banco de dados (6). A ficha marca, em quadros de referência de 60 Hz, as **fases** (preparação, ativa, recuperação) e as **janelas**:
- quando o golpe pode acertar;
- quando dá para cancelar em outro golpe ou numa esquiva;
- quando o ator está invencível ou com super armor;
- quando o corpo pode girar;
- quando o sinal de perigo aparece.

Este sistema lê essas janelas a cada passo, pelo tempo da ação que o Controlador de animação (4) informa, e responde às perguntas de todos os outros sistemas: "este ator está invencível agora?", "este golpe está ativo?", "posso cancelar?".

A outra metade é a **arbitragem**. Jogador (pelo Input, 1) e inimigos (pela IA, 20) não tocam animações. Eles **pedem** ações: "quero o próximo fraco", "quero esquivar". Reações e quebras de postura chegam como pedidos forçados do Impacto (18) e da Postura (16). A cada passo, a arbitragem decide qual pedido vence, se ele é permitido naquele quadro (fase livre ou janela de cancelamento compatível) e manda o Controlador tocar a ação vencedora. É aqui que o teste do Pilar 2 vira regra: "entre responder na hora e respeitar a animação, vence a animação, com uma janela de cancelamento bem escolhida".

O sistema é genérico por ator: o chefe usa a mesma arbitragem do jogador. Ele não calcula dano nem detecta colisão. Quem gera o acerto é o sistema do golpe (12, 22), e quem resolve o acerto é o Dano (15), que consulta este sistema no primeiro estágio do pipeline (invencibilidade). No MVP, as fichas são editadas no Inspector, com ferramenta própria só se o 1A pedir (nota PR-SCOPE); a ferramenta vai para um assembly só do Editor (nota TD A5).

## Player Fantasy

**Direta: o combate é justo e eu sei exatamente o que meu corpo pode fazer.**

O momento-âncora é o combo do guerreiro contra o chefe. O jogador encaixa fraco, fraco e, no meio da recuperação do segundo golpe, vê o chefe começar a erguer o machado. Ele aperta esquiva e o personagem sai na hora, porque aquele trecho da recuperação tem uma janela de cancelamento por defesa. Se tivesse apertado um quadro antes, ainda dentro da fase ativa do golpe, a esquiva teria esperado no buffer e saído no primeiro quadro permitido. Ele não foi punido por apertar cedo nem salvo por apertar tarde demais: foi tratado pela regra que ele aprende jogando. Isso cumpre o **Pilar 2 (Golpe com peso)**: "Cada ataque e cada feitiço tem animação, compromisso e consequência. A fluidez vem de cancelamentos desenhados."

O segundo momento é o outro lado: o chefe também se compromete. Ele ergue o machado e, uma vez começado, o golpe vai até o fim. Não há virada no meio da descida, porque a janela de giro do golpe dele fecha no início da fase ativa. O jogador que esquivou para o lado vê o machado cair no vazio e ganha a abertura que mereceu. "O inimigo também se compromete e telegrafa (leitura justa)." Sem stamina, esse vaivém de compromisso, janela e abertura é o ritmo da luta.

O que essa fantasia exige do resto do design: fases e janelas explícitas e validadas (Core Rules 2 a 4), a mesma regra para jogador e inimigo (regra 1), prioridade fixa entre pedidos (regra 8), janelas de giro que fecham (regra 11) e a vantagem de quadros calculável no balanceamento (F4).

*Alternativas consideradas e descartadas:* "animation canceling livre" (qualquer input cancela qualquer coisa) foi descartada porque contraria o Pilar 2. "Stamina como limitador do ritmo" foi descartada em 2026-12-24 (índice de sistemas): o ritmo vem de postura, recuperação e parry.

## Detailed Design

### Core Rules

**Visão das lentes (aplicadas por Igris, sem agentes).** A categoria é Core, mas o sistema é Foundation e combate ao mesmo tempo, então usei a união das duas linhas da tabela de roteamento:
- *game-designer:* cada janela é uma decisão de design com efeito no jogador. Cancelar cedo demais apaga o compromisso; cancelar tarde demais deixa o jogo travado. A janela de cancelamento por defesa é diferente da de combo: o jogador pode fugir de um golpe antes de poder emendar outro.
- *systems-designer:* estados de combate explícitos e prioridade total entre pedidos. Dois pedidos no mesmo passo nunca podem empatar. A ordem do passo (input → arbitragem → animação → acertos) precisa ser fixa, senão o mesmo aperto dá resultados diferentes conforme a taxa de quadros.
- *gameplay-programmer:* buffer de pedidos com validade curta, senão o personagem "faz sozinho" algo apertado meio segundo antes. Avaliação pelo quadro de referência do 4, nunca por tempo real. Pedidos durante hit-stop esperam.
- *ai-programmer:* a IA precisa perguntar "esse golpe meu está liberado agora?" sem tentar, e saber quantos quadros faltam para a próxima janela, para planejar combos e esquivas. O mesmo buffer do jogador vale para a IA: ela pede um pouco antes e a arbitragem decide.
- *engine-programmer:* as fichas são dados da definição `acao` (6), editadas no Inspector no MVP. A validação roda no Editor e no build. Nada de evento de animação da engine para janela: tudo pelo quadro de referência.
- *art-director:* as janelas de sinal (imbloqueável, parry) começam na **preparação** do golpe, que é a pose que a art bible manda ler (1.2 B). O sinal confirma a pose; nunca a substitui.
- *Tensões decididas (delegadas a Igris):* (1) **o buffer de pedidos é deste sistema e genérico por ator**, não do Input (1). O Input só traduz teclas em pedidos, e a IA usa o mesmo buffer. Isso corrige o GDD do Bootstrap (59), que chamava o buffer de "sistema 1". (2) **Reação vence ataque no mesmo passo**, salvo super armor: quem foi acertado primeiro reage.

**Regras:**

1. **Genérico por ator.** A mesma arbitragem, as mesmas fichas e as mesmas regras valem para jogador, inimigos e chefes (nota TD B4). Nada sabe se o ator é o jogador.
2. **Ficha de quadros.** Cada definição `acao` tem uma ficha com, em quadros de referência de 60 Hz (constante `taxa_referencia`, GDD do 4):
   - **Fases:** `preparacao` [0, inicio_ativa−1], `ativa` [inicio_ativa, fim_ativa], `recuperacao` [fim_ativa+1, fim_acao]. Ações sem golpe (esquiva, reação) têm só preparação e recuperação, ou uma fase única.
   - **Janelas** (cada uma com início e fim, inclusivos):
     - `golpe` (com o ID da forma de acerto, dono 12/22);
     - `cancelamento_combo` (com as categorias aceitas e as ligações de combo);
     - `cancelamento_defesa`;
     - `invencibilidade`;
     - `super_armor` (com o nível);
     - `giro` (com a velocidade máxima);
     - `mobilidade` (o input de movimento vale);
     - `sinal` (tipo: imbloqueável ou parry).
   - **Atributos da ação:** `categoria` (ataque_fraco, ataque_forte, skill, magia, esquiva, defesa, reacao, morte, interacao); `prioridade_forcada` (para reações); `imbloqueavel` (bool); `parryavel` (bool).
3. **Validação das fichas.** Na validação do banco (6), qualquer janela fora de [0, fim_acao], fases que não cobrem a ação inteira, `inicio_ativa > fim_ativa`, ligação de combo para um ID inexistente ou ação `imbloqueavel` sem janela de `sinal` do tipo imbloqueável → **erro**, build bloqueado. Janela de sinal que começa depois do início da fase ativa → **aviso** (o telégrafo chega tarde).
4. **Leitura pelo quadro de referência.** O estado de todas as janelas de um ator é avaliado pelo `quadro_ref` atual que o Controlador de animação (4) informa. Uma janela está ativa se `inicio ≤ quadro_ref ≤ fim` (F1). Como o tempo da ação para no hit-stop e na pausa, as janelas param junto.
5. **Pedidos.** Um pedido é (ator, ação desejada ou categoria, origem, quadro de criação). Origens: **voluntário** (Input 1, IA 20) ou **forçado** (Impacto 18, Postura 16, Dano 15). Pedidos voluntários entram no **buffer** do ator.
6. **Buffer.** Cada ator guarda **um** pedido voluntário pendente: o mais recente substitui o anterior. O pedido vale por `janela_buffer` quadros de referência, contados em **tempo da ação do ator** (não correm no hit-stop nem na pausa). Se expira sem ser aceito, é descartado sem efeito.
7. **Aceitação.** A cada passo, a arbitragem avalia o pedido do buffer contra o estado atual (F2). Ele é aceito se o ator está em **Livre** ou se existe uma janela de cancelamento ativa que aceita a categoria do pedido: `cancelamento_combo` para ataques e skills listados, `cancelamento_defesa` para esquiva e defesa. Aceito, a arbitragem resolve a ação concreta e manda o Controlador (4) tocar, informando se é cancelamento. Pela **ligação de combo**, "fraco" durante a janela do fraco_1 vira `acao.guerreiro.fraco_2`.
8. **Prioridade no mesmo passo**, da maior para a menor:
   1. Morte (15);
   2. Quebra de postura (16);
   3. Reação a golpe (18), se o ator não tem super armor de nível suficiente;
   4. Pedido voluntário do buffer.

   Os forçados não passam pelo buffer e não precisam de janela: interrompem a ação atual a partir do passo seguinte ao que chegam (regra 15.6, ADR-009, 2026-12-24), respeitando só a super armor (regra 10). Assim o jogador nunca "escapa" de um golpe que já o acertou apertando esquiva no mesmo quadro.
9. **Invencibilidade.** Durante a janela `invencibilidade`, o ator ignora acertos: o Dano (15) pergunta no primeiro estágio do pipeline e, se a resposta for sim, o acerto termina ali, sem dano, postura, efeito nem reação. É o que dá a esquiva com invencibilidade do conceito.
10. **Super armor.** Durante a janela `super_armor` de nível N, reações a golpes de nível de impacto ≤ N são rebaixadas a um tranco aditivo (camada de reação do 4), sem interromper a ação. Com janelas `super_armor` sobrepostas no mesmo passo, vale o **maior** nível. O 5 só responde `GetSuperArmorLevel`; a **decisão de rebaixar** é do Impacto (18), antes de pedir a reação, e uma reação absorvida nem chega ao 5 (ADR-009 §4) *(alinhado em 2026-12-25 às decisões do lote pós-stories)*. O dano e a postura **continuam valendo** (super armor não é invencibilidade). Os níveis de impacto e a tabela de comparação são do Impacto (18). A quebra de postura **ignora** a super armor.
11. **Giro.** Fora de uma janela `giro`, o ator não gira durante uma ação. Dentro dela, gira em direção ao alvo travado (câmera 2) ou, sem trava, à direção do input (jogador) ou do alvo da IA, até `vel_giro` graus por segundo de tempo da ação (F3). Por padrão, golpes têm `giro` na preparação e **fecha no início da fase ativa**: compromisso.
12. **Mobilidade.** Fora de uma janela `mobilidade`, o input de movimento é ignorado durante uma ação, e o corpo se move só pelo root motion (GDD do 4). Na fase Livre, a mobilidade é total (Locomoção 3).
13. **Sinal.** Quando uma janela `sinal` começa, este sistema pede ao VFX (10) o sinal do tipo com fim igual ao fim da janela, e emite o evento de sinal para o Áudio (52). Ações `imbloqueavel` sempre têm sinal de imbloqueável. O sinal de parry marca o trecho em que um parry do defensor daria certo, então ele termina no início da fase ativa do atacante.
14. **Consultas.** A qualquer momento, outros sistemas podem perguntar, por ator: estado de combate, ação e quadro atuais, janelas ativas, "o pedido X seria aceito agora?" e "quantos quadros faltam para a próxima janela que aceita X?". A IA (20) e o Debug (56) usam isso.
15. **Ordem do passo**, fixa a cada atualização de jogo:
    1. Input (1) e IA (20) criam pedidos;
    2. a arbitragem resolve forçados e buffer e manda ordens ao 4;
    3. o Controlador (4) avança o tempo, dispara eventos e entrega root motion;
    4. os sistemas de golpe (12, 22) testam a forma de acerto nas janelas `golpe` ativas e emitem acertos;
    5. o Dano (15) roda o pipeline;
    6. após os contatos, consumir a soltura de guarda (13) fora do buffer e iniciar `fim_bloqueio` se ainda no loop e sem impacto pendente. Durante impacto, marcar saída ao fim do clipe. Na pausa, registrar a soltura sem avançar o relógio. Os pedidos forçados gerados por esses acertos entram na arbitragem do **próximo** passo.

    Essa última regra evita que um acerto e a sua reação aconteçam no mesmo passo de forma dependente da ordem dos atores.

### States and Transitions

Estados de **combate** por ator (os estados de reprodução são do 4):

| Estado | Entra quando | Sai para | Gatilho | Aceita |
|---|---|---|---|---|
| **Livre** | Fim de ação sem nova ordem; nascimento | Em ação | Pedido voluntário aceito | Qualquer pedido voluntário; locomoção total |
| | | Reagindo / Postura quebrada / Morto | Pedido forçado | |
| **Em ação** (preparação, ativa, recuperação) | Ação voluntária começou | Em ação (outra) | Pedido aceito numa janela de cancelamento | Só o que as janelas de cancelamento ativas permitem |
| | | Livre | Fim da ação | |
| | | Reagindo | Reação sem super armor suficiente | |
| | | Postura quebrada / Morto | Forçado | |
| **Reagindo** | Reação a golpe (18) | Livre | Fim da reação | Só o que as janelas da reação permitem (ex.: esquiva de recuperação no fim, se o 18 desenhar) |
| | | Reagindo (nova) | Novo golpe | |
| | | Postura quebrada / Morto | Forçado | |
| **Postura quebrada** | Quebra de postura (16) | Livre | Fim da ação de quebra | Nada voluntário |
| | | Morto | Morte | |
| **Morto** | Morte (15) | — | — | Nada |

A fase dentro de "Em ação" (preparação, ativa, recuperação) é derivada da ficha e do quadro, não é um estado separado.

### Interactions with Other Systems

| Sistema | O que entra no 5 | O que sai do 5 | Dono da interface |
|---|---|---|---|
| Controlador de animação (4) | `quadro_ref`, "ação terminou" | Ordem "toque X" (com flag de cancelamento) | 4 (tempo); 5 (ordens) |
| Banco de dados (6) | Fichas (campos de janela de `acao`) | — | 5 (esquema da ficha); 6 (validação) |
| Bootstrap (59) | — (o tempo chega pelo 4) | — | — |
| Input (1) | Pedidos voluntários do jogador | Nada (o Input não precisa saber se foi aceito) | 1 traduz; 5 bufferiza |
| IA de inimigos (20) | Pedidos voluntários dos inimigos | Respostas de consulta (regra 14) | 5 |
| Câmera (2) | Alvo travado (para o giro) | — | 2 publica |
| Locomoção (3) | — | Se o ator está em mobilidade (regra 12) e o giro permitido (regra 11) | 5 decide; 3 aplica |
| Ataque (12), Magia (22, VS) | Conteúdo: fichas e ligações de combo | Janela `golpe` ativa e ID da forma de acerto | 12/22 (conteúdo e detecção); 5 (janelas) |
| Defesa (13) | Fichas de esquiva, parry e bloqueio | Janelas de invencibilidade e de defesa | 13 (conteúdo); 5 (janelas) |
| Dano (15) | Morte (forçado) | Resposta "invencível?" (1º estágio do pipeline) | 15 pergunta; 5 responde |
| Postura (16) | Quebra (forçado) | — | 16 |
| Impacto (18) | Reação (forçado) com nível de impacto, já filtrada pela super armor | Resposta "super armor de nível N?" (maior nível entre janelas sobrepostas) | 18 (níveis e decisão de rebaixar); 5 (janelas) *(alinhado em 2026-12-25 às decisões do lote pós-stories)* |
| VFX (10), Áudio (52) | — | Pedido de sinal (início e fim); evento de sinal | 5 pede; 10/52 desenham e tocam |
| Chefes (21) | Fichas dos golpes e janelas de ponto fraco | Sinal de ponto fraco (via regra 13) | 21 (conteúdo) |
| Debug (56) | — | Sobreposição de janelas e estado; consultas | 5 |

## Formulas

### F1. Janela ativa

`ativa(j) ⇔ j.inicio ≤ quadro_ref ≤ j.fim`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| quadro_ref | int | 0–fim_acao | calculated (Controlador 4, F2 do 4) | Quadro de referência atual da ação |
| j.inicio, j.fim | int | 0–fim_acao | data file (ficha) | Limites inclusivos da janela |

**Output Range:** booleano. **Example:** invencibilidade [2, 18] da esquiva; quadro 18 → **ativa**; quadro 19 → inativa. Uma janela [5, 5] dura exatamente 1 quadro de referência (16.7 ms).

### F2. Aceitação de um pedido voluntário

`aceita(p) ⇔ valido(p) ∧ ( estado = Livre ∨ ∃ j ∈ cancelamentos_ativos : categoria(p) ∈ j.categorias )`, com `valido(p) ⇔ (idade_acao(p) ≤ janela_buffer) ∧ estado ∉ {Postura quebrada, Morto}`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| idade_acao(p) | int (quadros de referência) | 0–∞ | calculated | Idade do pedido em tempo da ação do ator (para no hit-stop e na pausa) |
| janela_buffer | int (quadros de referência) | 4–20 | data file | Validade do pedido. Padrão 10 (≈ 167 ms) |
| cancelamentos_ativos | conjunto | — | calculated (F1) | Janelas de cancelamento de combo e de defesa ativas agora |
| categoria(p) | enum | — | data file / pedido | Categoria pedida (ataque_fraco, esquiva...) |

**Output Range:** booleano. **Por que 10 quadros:** o bastante para o jogador apertar um pouco antes da janela abrir e ser atendido (≈ 1/6 s), curto o bastante para o personagem não fazer sozinho algo apertado muito antes. Fica no meio da faixa comum do gênero.
**Example:** o jogador aperta esquiva no quadro 12 do fraco_2, cujo `cancelamento_defesa` é [16, 30]. Nos quadros 12 a 15, o pedido espera (idade 0 a 3). No quadro 16 → aceito, com idade 4 ≤ 10. Se o cancelamento começasse no 24 → idade 12 > 10 → o pedido expira no quadro 23, e a esquiva não sai.

### F3. Giro máximo por passo

The giro_max formula is defined as:

`giro_passo = clamp(angulo_ate_alvo, −vel_giro × delta_t_acao, +vel_giro × delta_t_acao)` dentro de uma janela `giro`; 0 fora dela

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| angulo_ate_alvo | float (°) | −180–180 | calculated | Diferença entre a frente do ator e a direção desejada |
| vel_giro | float (°/s) | 0–1080 | data file (janela `giro`) | Velocidade máxima. Padrões: golpe 540, magia 360, esquiva 0 (a direção é escolhida no quadro 0) |
| delta_t_acao | float (s) | 0–~0.02 | calculated (F1 do 4) | Passo do tempo da ação |

**Output Range:** −18° a +18° por passo a 60 fps com 1080°/s. **Example:** golpe com vel_giro 540°/s, alvo a 40° e passo de 1/60 s → limite 9° → gira **9°** neste passo. Uma preparação de 10 quadros cobre até 90°, então um alvo que passa para as costas do atacante durante a preparação escapa. Isso é intencional: é a abertura que o jogador ganha esquivando para o lado.

### F4. Vantagem de quadros no acerto (ferramenta de balanceamento)

The vantagem_acerto formula is defined as:

`vantagem = duracao_reacao_alvo − (fim_acao_atacante − quadro_contato)`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| duracao_reacao_alvo | int (quadros de referência) | 0–120 | data file (ação de reação, escolhida pelo 18) | Quanto o alvo fica em Reagindo |
| fim_acao_atacante | int | — | data file (ficha) | Último quadro do golpe |
| quadro_contato | int | — | calculated | Quadro do golpe em que o acerto aconteceu |
| hit_stop | — | — | — | Não entra na conta: congela os dois atores igualmente |

**Output Range:** vantagem positiva indica fim da ação antes do fim da reação completa. Para garantir combo, comparar o contato seguinte ao primeiro instante em que o alvo pode iniciar defesa, inclusive por cancelamento. Converter os tempos dos dois atores à mesma linha de tempo com suas velocidades e hit-stop. Classificar como garantido apenas o contato estritamente anterior com alcance confirmado. No empate, a arbitragem da defesa precede a varredura e a proteção depende da ficha.
**Example:** em velocidades iguais, contato no 12 e fim no 34 contra reação leve de 28 dão +6. A defesa abre em 12 + 20 = 32. O segundo fraco entra 10 quadros após a ligação. Ligando em 16, acerta em 26. Ligando em 26, acerta em 36, quando a esquiva iniciada em 32 já protege.
**Boundaries checados:** reação 0 (super armor) → vantagem negativa grande: correto, golpe absorvido deixa o atacante exposto.

### F5. Latência de defesa

`latencia_defesa = (inicio_janela_defensiva − 0) / taxa_referencia + atraso_buffer`, com `atraso_buffer = max(0, inicio_cancelamento_defesa − quadro_aperto) / taxa_referencia`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| inicio_janela_defensiva | int | 0–10 | data file (ficha da esquiva ou do parry, dono 13) | Primeiro quadro de invencibilidade ou de parry |
| quadro_aperto | int | — | calculated | Quadro da ação atual em que o jogador apertou |
| inicio_cancelamento_defesa | int | — | data file | Primeiro quadro em que a defesa é aceita na ação atual |

**Output Range:** de 0 s (Livre e defesa com janela no quadro 0) a ~0.3 s (preso numa preparação). **Example:** Livre, esquiva com invencibilidade no quadro 2 → 2/60 = **33 ms**. No meio da fase ativa de um golpe forte, com `cancelamento_defesa` 9 quadros à frente → 33 + 150 = **183 ms**: o preço do compromisso, visível e aprendível.

*Lente systems-designer aplicada:* nenhum laço de realimentação. A única fonte de abuso (buffer longo virando "piloto automático") é limitada pela validade de F2. F4 não é regra de execução, é ferramenta de desenho e de IA.

## Edge Cases

**Pedidos e buffer**
- **Se o jogador aperta fraco duas vezes antes da janela de combo abrir**: só um pedido fica no buffer (o mais recente) e sai um fraco_2, não dois golpes. Um pedido por janela.
- **Se o jogador aperta fraco e depois esquiva antes da janela**: vale a esquiva (o pedido mais recente substitui). A última intenção do jogador vence.
- **Se o pedido está no buffer quando o hit-stop congela o ator**: a idade do pedido para (tempo da ação) e ele continua válido ao descongelar. Apertar durante o hit-stop é seguro.
- **Se chega um pedido durante Postura quebrada ou Morto**: é descartado na hora, sem ir para o buffer.
- **Se a ação atual termina no mesmo passo em que o pedido chega**: o ator está Livre nesse passo e o pedido é aceito na hora.

**Forçados**
- **Se chegam uma reação e uma quebra de postura no mesmo passo**: vale a quebra (regra 8). A reação é descartada.
- **Se chega uma reação com super armor de nível igual ao impacto**: o golpe é absorvido (≤ N, regra 10). Nível acima → reação normal.
- **Se dois atores se acertam no mesmo passo (troca)**: os dois pipelines rodam no passo 5. As duas reações entram na arbitragem do passo seguinte (regra 15, item 6), e os dois reagem, salvo super armor. Nenhum dos dois "ganha" pela ordem dos atores.
- **Se o ator recebe uma reação durante a própria janela de invencibilidade**: impossível, porque o 15 encerra o acerto no primeiro estágio e nenhuma reação é pedida.
- **Se o ator morre durante a janela `golpe` de um golpe**: a morte (prioridade 1) interrompe e a janela fecha no mesmo passo. Os acertos do mesmo passo que já foram emitidos continuam valendo, porque aconteceram antes da morte na ordem do passo.

**Fichas e dados**
- **Se a ligação de combo aponta para uma ação que não existe**: erro de validação (regra 3), build bloqueado. Em tempo de jogo, se mesmo assim acontecer, o pedido é descartado e o log registra.
- **Se uma ação tem `cancelamento_defesa` antes da fase ativa**: permitido (é a "finta" de um golpe), mas a validação emite aviso para o designer confirmar.
- **Se uma janela de cancelamento cobre o quadro do fim da ação**: o cancelamento e o "terminou" coincidem, e o pedido aceito tem prioridade sobre voltar a Livre, sem quadro neutro no meio.
- **Se não há alvo travado nem input durante uma janela de giro**: o ator não gira.

**Tempo**
- **Se a velocidade da ação muda (build 1.25×)**: as janelas são em tempo da ação e ficam 20% mais curtas em tempo real, proporcionalmente, e o buffer também (F2 conta em tempo da ação). O ritmo inteiro escala junto.
- **Se a taxa de quadros cai para 20 fps**: o quadro de referência pula de 3 em 3. As janelas continuam avaliadas por quadro de referência, e uma janela de 1 quadro que fique entre dois passos é considerada ativa nesse intervalo. **Regra:** janelas de defesa e de invencibilidade são avaliadas pelo intervalo (quadro anterior, quadro atual], como os eventos do 4. Uma esquiva nunca perde a invencibilidade por queda de quadros.

## Dependencies

**Upstream (este sistema depende de):**

| Sistema | Tipo | Interface |
|---|---|---|
| Controlador de animação (4) | Obrigatória | Quadro de referência, fim da ação, execução das ordens |
| Banco de dados (6) | Obrigatória | Fichas na definição `acao` e validação |
| Câmera (2) | Suave | Alvo travado para o giro |

**Downstream (dependem deste sistema):**

| Sistema | Tipo | Interface |
|---|---|---|
| Input (1) | Obrigatória | Entrega pedidos ao buffer deste sistema |
| Locomoção (3) | Obrigatória | Mobilidade e giro permitidos |
| Ataque (12), Magia (22, VS) | Obrigatória | Janelas `golpe`, ligações de combo |
| Defesa (13) | Obrigatória | Janelas de invencibilidade e de defesa |
| Dano (15) | Obrigatória | Pergunta de invencibilidade; pedido de morte |
| Postura (16) | Obrigatória | Pedido de quebra |
| Impacto (18) | Obrigatória | Pedido de reação; pergunta de super armor |
| IA (20), Chefes (21) | Obrigatória | Pedidos e consultas |
| VFX (10), Áudio (52) | Obrigatória | Pedidos e eventos de sinal |
| Debug (56) | Obrigatória | Sobreposição e consultas |
| Agarrões (57, Full Vision) | Obrigatória | Ações em par |

**Bidirecionalidade:** o índice já lista o Frame data em "Depends On" para 56, 15, 12, 13, 18, 20, 22 e 57. Faltam 1, 3, 16, 21, 10 e 52, que devem citá-lo. Os GDDs do 4 e do 10 já citam o 5. **Correção feita no GDD do Bootstrap (59):** o buffer de pedidos é deste sistema (5), não do Input (1).

## Tuning Knobs

Globais no asset de configuração; por ação na ficha (definição `acao`). Os valores concretos de cada golpe, esquiva e reação são dos GDDs donos (12, 13, 18, 21). Os exemplos abaixo são de referência para começar o Nível 0.

| Knob | Onde | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|---|
| janela_buffer | global | 10 quadros | 4–20 | Personagem "faz sozinho" | Jogador sente que o jogo engoliu o aperto | F2; cancelamentos |
| vel_giro (golpe / magia) | por janela | 540 / 360 °/s | 0–1080 | Golpe "persegue" o alvo, sem compromisso | Golpe não acompanha nem a trava | F3; trava (2) |
| fim da janela `giro` | por ação | início da fase ativa | preparação inteira até o início da ativa | Golpe vira no meio da descida (quebra o Pilar 2) | Sem correção de mira nenhuma | Regra 11 |
| `cancelamento_combo` | por ação | ex.: fraco [16, 26] de 34 | após a fase ativa | Combos sem peso | Combos travados | F4 (combo garantido) |
| `cancelamento_defesa` | por ação | ex.: fraco [20, 34]; forte [32, 52] de 52 | qualquer trecho | Golpe sem risco | Jogador preso no golpe, frustração | F5 |
| `invencibilidade` (esquiva) | por ação (dono 13) | ex.: [2, 18] de 36 | 6–20 quadros | Esquiva atravessa tudo, sem leitura | Esquiva inútil | Regra 9 |
| `super_armor` | por ação | nível 0–3 | — | Inimigo inquebrável | — | Níveis de impacto (18) |
| `sinal` | por ação | ex.: imbloqueável a partir do quadro 0 da preparação | início ≤ início da ativa | — | Telégrafo tarde (aviso de validação) | VFX (10) |

## Visual/Audio Requirements

Categoria Core sem visual próprio além dos sinais, que são pedidos ao VFX (10) com forma, cor e movimento da art bible (4.2, 4.7), e ao Áudio (52) com assinatura própria. Regra de design: **toda janela `sinal` começa na preparação**, a pose que a art bible manda ler (1.2 B). O sinal confirma o corpo, nunca o substitui.

## Game Feel

- **Responsivo sem ser solto:** de um aperto em Livre até a ordem ao 4, 0 quadros de atraso próprio. O que o jogador sente como "demora" é sempre uma preparação ou uma recuperação desenhada.
- **Buffer generoso e curto:** ~167 ms. Apertar um pouco cedo funciona; apertar muito cedo não.
- **Compromisso visível:** o golpe que começou vai até a fase ativa sem virar, e a recuperação tem uma janela de defesa clara. O jogador aprende o "quando dá para sair" de cada golpe.
- *Playtest do Nível 0:* primeiros knobs a ajustar: janela_buffer, início do `cancelamento_defesa` dos golpes fortes e duração da invencibilidade da esquiva.

## UI Requirements

Nenhuma interface para o jogador. **Ferramenta de debug (56):** linha do tempo por ator com as fases e as janelas coloridas, o quadro atual, o pedido no buffer (com idade) e o último pedido aceito ou descartado. É a ferramenta principal para ajustar o combate no Nível 0. **Edição:** Inspector da definição `acao` no MVP; editor visual de linha do tempo só se o 1A pedir (nota PR-SCOPE), num assembly só do Editor (nota TD A5).

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Quadro de referência, ordem de tocar, eventos | Controlador de animação (4) | Regras 4, 7 e 15 | Designed (2026-12-24) |
| Definição `acao`, validação | Banco de dados (6) | Regras 2 e 3 | Designed (2026-12-24) |
| Tempo de jogo, pausa | Bootstrap (59) | Buffer em tempo da ação | Designed (2026-12-24); corrigido para citar o 5 como dono do buffer |
| Alvo travado | Câmera (2) | Regra 11 | Designed (2026-12-24) |
| Sinais | VFX (10) | Regra 13 | Designed (2026-12-24) |
| Pipeline de acerto, invencibilidade como 1º estágio | Dano (15); índice de sistemas | Regra 9 | Designed (2026-12-24) |
| Níveis de impacto, reações | Impacto (18) | Regra 10 | Designed (2026-12-24); tabela de super armor 0–3 |
| Quebra de postura | Postura (16) | Regra 8 | Designed (2026-12-24) |
| Conteúdo das fichas | Ataque (12), Defesa (13), Chefes (21) | Fichas e combos | Designed (2026-12-24); Chefes acrescenta a janela `ponto_fraco` |
| Sem stamina; ritmo por postura, recuperação e parry | Índice de sistemas (2026-12-24) | Fantasia | Aprovado |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = teste automatizado com ações de teste e avanço por quadros fixos; **[Build]** = validação do banco; **[Play]** = playtest.

**Janelas e fichas (regras 2–4; F1)**
1. **[Auto]** (F1) **GIVEN** uma esquiva com invencibilidade [2, 18], **WHEN** avançada quadro a quadro, **THEN** "invencível?" responde não no 1, sim do 2 ao 18 e não no 19.
2. **[Build]** **GIVEN** uma janela [30, 40] numa ação de 36 quadros, **THEN** erro de validação. **GIVEN** uma ação `imbloqueavel` sem janela de sinal, **THEN** erro. **GIVEN** um sinal que começa depois do início da ativa, **THEN** aviso.
3. **[Auto]** **GIVEN** um hit-stop de 0.1 s no quadro 10 de uma janela [8, 14], **THEN** a janela continua ativa durante todo o hit-stop e termina no quadro 14 do tempo da ação.

**Buffer e aceitação (regras 5–7; F2)**
4. **[Auto]** (F2) **GIVEN** o fraco_2 com `cancelamento_defesa` [16, 30], **WHEN** esquiva é pedida no quadro 12, **THEN** ela é aceita no quadro 16. **GIVEN** o cancelamento em [24, 30], **THEN** o pedido expira no 23 e a esquiva não sai.
5. **[Auto]** **GIVEN** fraco e depois esquiva pedidos antes da janela, **THEN** só a esquiva sai. **GIVEN** fraco pedido duas vezes, **THEN** sai um único fraco_2.
6. **[Auto]** **GIVEN** um pedido no buffer com idade 5, **WHEN** um hit-stop de 0.2 s congela o ator, **THEN** a idade continua 5 ao descongelar.
7. **[Auto]** **GIVEN** a ligação de combo fraco_1 → fraco_2 em [16, 26], **WHEN** fraco é pedido no quadro 18, **THEN** o 4 recebe a ordem `acao.guerreiro.fraco_2` com flag de cancelamento.

**Prioridade e forçados (regras 8–10)**
8. **[Auto]** **GIVEN** no mesmo passo uma reação forçada e uma esquiva aceitável no buffer, **THEN** vence a reação. **GIVEN** uma reação e uma quebra de postura, **THEN** vence a quebra.
9. **[Auto]** **GIVEN** super armor nível 2, **WHEN** chega uma reação de impacto 2, **THEN** a ação continua e o 4 recebe só o tranco aditivo. **WHEN** chega impacto 3, **THEN** reação normal. **WHEN** chega quebra de postura, **THEN** quebra, mesmo com super armor.
10. **[Auto]** **GIVEN** um acerto durante a invencibilidade, **WHEN** o 15 consulta, **THEN** a resposta é "invencível" e nenhum pedido de reação chega (entre sistemas, 15 → 5).
11. **[Auto]** **GIVEN** dois atores que se acertam no mesmo passo, **THEN** os dois entram em Reagindo no passo seguinte, independente da ordem em que foram processados (rodar com as duas ordens).

**Giro, mobilidade e sinal (regras 11–13; F3)**
12. **[Auto]** (F3) **GIVEN** um golpe com vel_giro 540°/s e alvo a 40°, **WHEN** avança 1/60 s na preparação, **THEN** gira 9°. **WHEN** na fase ativa, **THEN** gira 0°.
13. **[Auto]** **GIVEN** uma ação sem janela de mobilidade, **WHEN** o input de movimento está pressionado, **THEN** o ator se move só pelo root motion.
14. **[Auto]** **GIVEN** uma ação imbloqueável com sinal [0, 20], **THEN** o VFX recebe o pedido de sinal no quadro 0 com fim no 20 e o Áudio recebe o evento no mesmo passo.

**Queda de quadros, consultas e genérico (regras 1, 14, 15)**
15. **[Auto]** **GIVEN** uma invencibilidade [5, 5] (1 quadro), **WHEN** a taxa cai e o passo pula do quadro 4 para o 7, **THEN** um acerto avaliado nesse passo é tratado como invencível (avaliação por intervalo).
16. **[Auto]** **GIVEN** um inimigo e o jogador com as mesmas fichas e os mesmos pedidos, **THEN** as decisões da arbitragem são idênticas.
17. **[Auto]** **GIVEN** a IA perguntando "quantos quadros até poder esquivar?" no quadro 10 de uma ação com `cancelamento_defesa` em 20, **THEN** a resposta é 10.
18. **[Auto]** (F4) **GIVEN** fraco_1 (fim 34, contato 12) e reação leve de 28, **THEN** a ferramenta de balanceamento calcula vantagem +6 e com velocidades iguais e alcance confirmado marca ligação em 16 como garantida, em 22 (empate) e 26 como não garantidas.
19. **[Play]** Playtest do Nível 0: Victor descreve, depois de 10 minutos, quando consegue esquivar no meio de um combo, sem explicação prévia. O compromisso é legível.

*Lacunas apontadas pela lente QA:* os números das fichas são dos donos (12, 13, 18) e são provisórios até o Nível 0 (risco aceito no gate de 2026-12-24); os critérios testam o mecanismo, não o balanceamento.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Esquiva de recuperação especial | Impacto (18) | Resolvido, ausente no MVP |
| Super armor 0–3 | Impacto (18) | Resolvido pela F1 e regra 7 |
| Editor visual de linha do tempo para as fichas. | tools-programmer | Vertical Slice, se o Inspector ficar lento |
| Técnicas e slots | Ataque (12) | Resolvido, técnicas no 12 e magias no 22 |
| Pipeline de acerto e este sistema como 1º estágio precisam do ADR crítico do pipeline (nota TD A3). | `/architecture-decision` | Após os GDDs de Fundação e Núcleo |
