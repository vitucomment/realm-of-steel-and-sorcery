# Defesa: esquiva, parry e bloqueio

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "O inimigo também se compromete e telegrafa (leitura justa)"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; três respostas com custo e recompensa diferentes; sem stamina, o limite é a recuperação; parry é a maior recompensa de leitura, coerente com maestria > build)

## Summary

As três respostas ao golpe inimigo. **Esquiva:** ação com invencibilidade em 4 direções, que gasta o golpe inimigo e abre um contra-golpe. **Parry:** ação curta no aperto do botão de defesa; se um golpe aparável chega na janela e na frente, o defensor não sofre dano e o atacante leva postura e fica aberto. **Bloqueio:** segurar o botão depois do parry mantém a guarda; reduz o dano dos golpes frontais e custa postura. Golpes imbloqueáveis (vermelho) só se esquivam. Este sistema é o estágio 2 do pipeline de acerto e define as fichas das ações de defesa. Genérico por ator.

> **Quick reference** — Layer: `Feature` · Priority: `MVP` · Key deps: `Frame data (5); Ataque (12); Dano (15); Postura (16); Input (1)`

## Overview

A Defesa é como o guerreiro responde ao que leu. O jogo dá três respostas, cada uma com um custo e uma recompensa:

- **Esquiva** (Espaço / B). Uma ação de deslocamento curta com **invencibilidade** no começo, na direção da intenção de movimento (frente, trás, esquerda ou direita em relação ao corpo; sem intenção, para trás). Funciona contra qualquer golpe, inclusive os imbloqueáveis. Custo: a recuperação, em que o guerreiro está vulnerável e não pode atacar com força. Recompensa: o golpe esquivado não acerta mais, e um fraco logo depois vira o **contra-golpe de esquiva** (Ataque 12).
- **Parry** (aperto de Q / RB). Uma ação curta com uma **janela de parry** nos primeiros quadros. Se um golpe aparável encosta no defensor dentro da janela e pela frente, o acerto é anulado: o defensor não sofre dano, o atacante leva dano de postura pesado (Postura 16) e uma reação de "aparado" (Impacto 18), e o defensor pode agir na hora. Custo: errar o tempo deixa o defensor parado na recuperação do parry.
- **Bloqueio** (segurar Q / RB). Se o botão continua apertado, o parry passa para a guarda sustentada. Golpes frontais bloqueáveis causam só uma fração do dano, mas o dano de postura do golpe cai no bloqueador. Custo: postura (bloquear sem parar quebra a guarda) e mobilidade reduzida.

Esse desenho coloca o parry no **aperto** do botão, e não na soltura. O GDD do Input (1) tinha apontado o risco de um parry atrasado por ~100 ms quando parry e bloqueio dividem um botão. A solução é o Input emitir o gesto `aperto` imediatamente e o `segurar` depois, que vira bloqueio sem passar pela recuperação do parry. Assim, o parry é instantâneo e segurar o botão é a forma segura de defender.

A Defesa é o **estágio 2** do pipeline de acerto do Dano (15): quando um acerto chega a um ator, o Dano pergunta à Defesa "este golpe foi aparado, bloqueado ou nada?". A esquiva não passa por aqui: a invencibilidade é o estágio 1, respondido pelo Frame data (5).

## Player Fantasy

O guerreiro lê e responde. Diante do golpe de cima do soldado, Victor segura a guarda e sente o impacto no escudo. Diante do golpe largo do chefe, com o brilho branco-frio da janela de parry na lâmina, ele arrisca o aperto no tempo certo, a lâmina do chefe ricocheteia e o chefe cambaleia. Diante do golpe vermelho, não há guarda: só sair do caminho. Cada resposta é uma decisão em meio segundo.

O momento de referência: o chefe encadeia três golpes; Victor apara o primeiro, bloqueia o segundo segurando o botão e esquiva o terceiro, imbloqueável, para o lado, entrando com o contra-golpe nas costas.

Serve o **Pilar 2 (Golpe com peso)**: "O inimigo também se compromete e telegrafa (leitura justa)." E a hierarquia: **maestria = domínio do combate** vem primeiro.

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Combat/damage/health mais Camera/input:
- *game-designer:* três respostas, três perfis de risco. Parry é a mais forte e a mais arriscada; bloqueio é a segura e custa postura; esquiva é universal e custa posição e tempo.
- *systems-designer:* janela de parry em quadros de referência, avaliada por intervalo (regra 15 do 5); bloqueio com arco frontal; nenhum número de defesa depende da taxa de quadros.
- *ux-designer:* parry no aperto, sem atraso (corrige o risco do Input); sinal do golpe aparável em branco-frio e do imbloqueável em vermelho, sempre com forma e som (art bible 4.2).
- *ai-programmer:* inimigos usam as mesmas ações; a IA decide quando defender. O defensor aparando a IA precisa de uma reação de "aparado" legível.
- *art-director:* flash de parry é o valor mais alto da cena (art bible: nada passa do valor do flash de parry); guarda com espaço negativo dos braços.
- *Tensões decididas (delegadas a Igris):* (1) **Parry no aperto, bloqueio no segurar** (Input atualizado). (2) **Esquiva em 4 direções** no MVP (8 no VS se o playtest pedir). (3) **Sem parry "perfeito" separado**: uma janela só, mais fácil de aprender e de ler. (4) **Esquiva encadeada permitida** a partir do fim da recuperação útil (janela de cancelamento de defesa da própria esquiva), sem limite de quantidade: o limite é o tempo.

### Core Rules

1. **Ações de defesa.** Fichas no Frame data (5), definidas aqui (valores do MVP, provisórios até o Nível 0):

   | Ação | Duração | Invencibilidade | Janela especial | Cancelamento de defesa | Cancelamento de combo | Root motion |
   |---|---|---|---|---|---|---|
   | `esquiva_<dir>` (frente, trás, esquerda, direita) | 36 | [2, 18] | — | [28, 36] | [19, 31] (só contra-golpe de esquiva, Ataque 12) | 3,0 m (trás 2,4 m) |
   | `parry` | 30 | — | `janela_parry` [1, 10] | [10, 30] (para bloqueio e esquiva) | — | 0 |
   | `parry_sucesso` | 24 | [0, 6] | — | [6, 24] | [6, 24] | 0 |
   | `bloqueio` (loop) | contínua | — | `guarda` | sempre (esquiva, parry), saída após contatos | — | mobilidade 1,2 m/s |
   | `bloqueio_impacto` | 14 | — | `guarda` | [8, 14] | — | recuo 0,3 m |
   | `fim_bloqueio` | 6 | — | — | — | — | 0 |

2. **Pedidos.** O Input (1) emite: aperto de Defesa → `parry`; segurar (em `t_segurar`) → `bloqueio`; soltar → `fim_bloqueio`. Espaço/B → `esquiva` (direção = intenção). A IA (20) emite os mesmos pedidos. `fim_bloqueio` cancela a entrada pendente em guarda sem ocupar o buffer. O 5 processa a saída após os contatos da regra 15. Se houver impacto de bloqueio, concluir o clipe de 14 quadros sem renovar a guarda e sair para `fim_bloqueio`. Morte e quebra prevalecem.
3. **Direção da esquiva.** A direção da intenção, relativa à frente do corpo, é quantizada em 4 setores de 90° (F3). Sem intenção: `esquiva_tras`. Com alvo travado, a frente é a direção do alvo (guarda, Locomoção 3).
4. **Esquiva gasta o golpe.** Um golpe que encontra o alvo invencível tem o seu `golpe_id` marcado para aquele alvo (Ataque 12): não acerta mais tarde, mesmo com a hitbox ainda ativa.
5. **Parry — sucesso.** No estágio 2 do pipeline, o acerto é **aparado** se (F1): o defensor está na janela `janela_parry` no intervalo do acerto; o golpe é `parryavel`; o atacante está dentro do arco frontal `arco_parry`; e não é `imbloqueavel`. Resultado: `parry`. O Dano (15) zera o dano ao defensor; a Postura (16) aplica postura ao **atacante**; o Impacto (18) aplica ao atacante a reação `aparado` se super armor < 3, senão tranco (nível de impacto do golpe + 1, até 3); o Frame data (5) recebe um pedido forçado `parry_sucesso` para o defensor, com cancelamentos de defesa e combo nos quadros [6, 24].
6. **Parry — tempo ruim.** Fora da janela, o `parry` é só uma ação com recuperação. Se o botão continua apertado, o pedido `bloqueio` entra pela janela de cancelamento de defesa do `parry` ([10, 30]) e a guarda começa sem esperar o fim da recuperação.
7. **Bloqueio — sucesso.** No estágio 2, o acerto é **bloqueado** se (F2): o defensor está em `bloqueio` ou `bloqueio_impacto` com guarda ativa no início dos contatos; o atacante está dentro de `arco_bloqueio`; e o golpe não é `imbloqueavel`. Resultado: `bloqueio(fator_bloqueio)`. O Dano (15) multiplica o dano por `fator_bloqueio`; a Postura (16) aplica o dano de postura do golpe **ao bloqueador**, multiplicado por `mult_postura_bloqueio`; o Impacto (18) faz o bloqueador tocar `bloqueio_impacto` (não uma reação); se a postura do bloqueador zerar, a Postura (16) pede a quebra (guarda quebrada).
8. **Imbloqueável.** Golpes `imbloqueavel` pulam o estágio 2 (Dano 15, regra 5): nem parry nem bloqueio. Só a esquiva (invencibilidade, estágio 1) evita.
9. **Golpe pelas costas.** Fora de `arco_bloqueio` ou `arco_parry`, a defesa não vale: resultado `nenhuma`.
10. **Mobilidade na guarda.** Em `bloqueio`, a janela `mobilidade` vale com `vel_mobilidade` 1,2 m/s (Locomoção 3, F5), e o corpo encara o alvo travado. Sem trava, encara a direção em que estava.
11. **Contramágica (VS).** A Contramágica (23) é o parry do mago contra magias; usa o mesmo estágio 2 e o mesmo formato de resultado (`contramagica`). Fora do MVP.
12. **Genérico por ator.** Inimigos usam as mesmas ações e regras; arquétipos podem ter só parte delas (ex.: goblin sem parry).
13. **Sem estado estático.** Avaliador do estágio 2 é um serviço; nada estático.

### States and Transitions

A Defesa não tem estados próprios além das ações no Frame data (5). Fluxo típico do botão de defesa:

`Livre --aperto--> parry --(t_segurar, ainda apertado)--> bloqueio --(acerto bloqueado)--> bloqueio_impacto --> bloqueio --(soltar)--> fim_bloqueio --> Livre`

`parry --(acerto aparado na janela)--> parry_sucesso --(quadros 6–24)--> defesa ou combo`

### Interactions with Other Systems

| Sistema | Entra no 13 | Sai do 13 | Dono da interface |
|---|---|---|---|
| Dano (15) | Pacote de acerto (estágio 2) | Resultado: `nenhuma`, `bloqueio(fator)`, `parry` | 15 (contrato); 13 (decisão) |
| Frame data (5) | Ação e quadro atual do defensor; intervalo do passo | Fichas das ações de defesa; pedido forçado `parry_sucesso` | 5 |
| Input (1), IA (20) | Pedidos `parry`, `bloqueio`, `fim_bloqueio`, `esquiva` | — | 1 (gestos `aperto`, `segurar`, `soltar`) |
| Ataque (12) | Flags do golpe; `golpe_id` | Fim da invencibilidade (para o contra-golpe) | 12 |
| Postura (16) | — | Resultado da defesa (decide quem leva postura) | 16 |
| Impacto (18) | — | Resultado (reação `aparado` do atacante; `bloqueio_impacto` do defensor) | 18 |
| Locomoção (3) | Intenção (direção da esquiva) | — | 3 |
| Câmera (2) | Alvo travado (frente da esquiva e da guarda) | — | 2 |
| VFX (10), Áudio (52) | — | Via "acerto resolvido" (15/18): flash de parry, faísca de bloqueio | 18 pede |

## Formulas

### F1. Sucesso do parry

The parry_ok formula is defined as:

`parry_ok = janela_parry ∩ (q_ant, q_atual] ≠ ∅  ∧  parryavel  ∧  ¬imbloqueavel  ∧  |ângulo(frente_defensor, direção_ao_atacante)| ≤ arco_parry / 2`

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| janela_parry | — | intervalo de quadros | — | [1, 10] na ação `parry` |
| q_ant, q_atual | — | quadro de referência | — | Intervalo do passo (regra 15 do 5) |
| arco_parry | — | graus | 90–240 | Padrão 180 |

**Output Range:** verdadeiro/falso. **Example:** o jogador aperta Defesa; o golpe do chefe encosta quando o `parry` está no quadro 7 e o chefe está a 30° da frente → **aparado**. Se o golpe encostasse no quadro 12 → não aparado; o botão ainda apertado em `t_segurar` (quadro 15) leva ao bloqueio.

**Tempo da janela:** 10 quadros = **167 ms** a partir do quadro 1 (o quadro 0 é o da ordem). Somada à latência do Input (≤ 1 quadro, F5 do 1) e à do Frame data em Livre (33 ms), o jogador precisa apertar entre ~200 ms e ~33 ms antes do contato.

### F2. Sucesso do bloqueio

The bloqueio_ok formula is defined as:

`bloqueio_ok = guarda_ativa_no_início_dos_contatos ∧ ação ∈ {bloqueio, bloqueio_impacto}  ∧  ¬imbloqueavel  ∧  |ângulo(frente_defensor, direção_ao_atacante)| ≤ arco_bloqueio / 2`
`dano_bloqueado = dano_apos_resistencia × fator_bloqueio`; `postura_ao_bloqueador = dano_postura_golpe × mult_dano_postura_atacante × mult_postura_bloqueio`

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| arco_bloqueio | — | graus | 90–200 | Padrão 150 |
| fator_bloqueio | — | fração | 0–0,5 | Padrão 0,2 (Dano 15) |
| mult_postura_bloqueio | — | número | 0,5–2 | Padrão 1,0 |

**Output Range:** dano ≥ 0. **Example:** golpe sintético (dano 36 sem bloqueio, postura 30) bloqueado pelo jogador → dano arred(36 × 0,2) = **7**, postura **30** no jogador (124 de máximo → 5 bloqueios de forte quebram a guarda, antes da recuperação da Postura 16).

### F3. Direção da esquiva

The direcao_esquiva formula is defined as:

`setor = arred( ângulo(frente, direção_intenção) / 90° ) mod 4` → 0 frente, 1 direita, 2 trás, 3 esquerda; sem intenção → trás

**Example:** alvo travado ao norte, intenção para leste (90°) → setor 1 → `esquiva_direita`. Intenção a 40° → setor 0 → `esquiva_frente`.

### F4. Taxa de cobertura da esquiva (ferramenta de balanceamento)

The cobertura_esquiva formula is defined as:

`cobertura = dur_invencibilidade / dur_esquiva`; `abertura = max(0, inicio_cancelamento_defesa − fim_invencibilidade − 1)` (quadros vulneráveis sem poder cancelar em defesa até o início do cancelamento)

**Example:** invencibilidade [2, 18] (17 quadros) em 36 → cobertura **47%**; vulnerável de 19 a 27 (9 quadros, **150 ms**) antes de poder esquivar de novo (28). Um inimigo que ataca exatamente 9 quadros após o fim da invencibilidade pune quem esquiva sem pensar: é a válvula contra o "spam" sem stamina.

## Edge Cases

- **Se o golpe encosta no quadro 0 do `parry`** (a ordem acabou de sair): fora da janela (começa no 1); não aparado. O quadro 0 é a transição (blend ≤ 1/3 da antecipação, GDD do 4).
- **Se dois golpes aparáveis chegam na mesma janela** (dois inimigos): os dois são aparados (o pipeline resolve em ordem, regra 9 do 15). O primeiro coloca o defensor em `parry_sucesso`, que tem invencibilidade [0, 6]: o segundo, se cair nesse intervalo, é tratado pelo estágio 1 (invencível), sem postura ao segundo atacante. Decisão: aparar dois de uma vez só acontece no mesmo passo.
- **Se um golpe aparável vem pelas costas durante o parry**: fora do arco → `nenhuma` → dano total.
- **Se o bloqueador perde toda a postura num bloqueio**: a Postura (16) pede quebra; a quebra vence o `bloqueio_impacto` (prioridade do 5); o golpe seguinte pega o defensor quebrado (× `mult_quebra` do 15).
- **Soltura e contato no mesmo passo:** aplicar o bloqueio nesse contato. A partir do passo seguinte, mesmo em `bloqueio_impacto`, a guarda solta não protege. Pausa registra a soltura antes de congelar e preserva a saída até retomar.
- **Se a esquiva atravessa o atacante** (root motion pela frente): bloqueada pela cápsula (Locomoção 3, regra 12); o jogador para encostado e a invencibilidade continua valendo.
- **Se a esquiva começa encostada numa parede**: o deslocamento é bloqueado; a invencibilidade é a mesma. A esquiva continua útil como invencibilidade.
- **Se o inimigo apara o jogador**: simétrico; o jogador recebe `aparado` e postura (regra 12).
- **Se o golpe é aparado no mesmo passo em que o defensor recebe outro acerto não aparável**: cada acerto resolve separadamente, em ordem (15).
- **Se a recarga de uma técnica do defensor está em curso**: irrelevante; `parry_sucesso` abre cancelamentos, não zera recargas.

## Dependencies

**Upstream:**
- *Obrigatória:* Frame data (5): fichas, quadro atual, intervalo, pedidos forçados.
- *Obrigatória:* Ataque (12): flags dos golpes e `golpe_id`.
- *Obrigatória:* Dano (15): contrato do estágio 2.
- *Obrigatória:* Input (1): gestos `aperto`, `segurar`, `soltar`.
- *Suave:* Locomoção (3) (direção, mobilidade), Câmera (2) (frente na trava).

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| Postura (16) | Obrigatória | Resultado da defesa; quem leva postura |
| Impacto (18) | Obrigatória | Reação `aparado`; `bloqueio_impacto` |
| IA (20) | Obrigatória | Ações de defesa para inimigos |
| Ataque (12) | Obrigatória | Fim da invencibilidade → contra-golpe |
| Contramágica (23, VS) | Obrigatória | Mesmo estágio 2 |

**Bidirecionalidade:** o índice lista para o 13: Frame data e Ataque. Devem entrar Dano e Input. Já citam o 13: Frame data (5), Input (1), Ataque (12), Dano (15). 16, 18 e 20 devem citar o 13.

## Tuning Knobs

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| janela_parry ★ | [1, 10] (167 ms) | 6–14 quadros | Parry trivial, bloqueio inútil | Parry só para especialistas | F1 |
| Recuperação do `parry` (fim) | 30 | 20–40 | Errar o parry é morte | Parry spam sem risco | Regra 6 |
| Invencibilidade da esquiva | [2, 18] | 10–20 quadros | Esquiva atravessa tudo | Esquiva inútil | F4 |
| Distância da esquiva | 3,0 m | 2,0–4,0 | Foge do alcance de tudo | Não sai da área do golpe | Alcance do 12 (F4) |
| Início do cancelamento da esquiva | 28 | 22–34 | Esquiva lenta | Spam sem risco | F4 |
| arco_bloqueio / arco_parry | 150° / 180° | 90–200 / 90–240 | Defesa sem posicionamento | Frustrante em grupo | F1, F2 |
| fator_bloqueio | 0,2 | 0–0,5 | Bloquear dói | Bloqueio substitui parry | Dano (15) |
| mult_postura_bloqueio | 1,0 | 0,5–2 | Guarda quebra rápido | Bloqueio infinito | Postura (16) |
| Postura ao atacante no parry | ver Postura (16) | — | — | — | 16 |

★ = primeiro knob do playtest do Nível 0.

## Visual/Audio Requirements

- **Flash de parry:** branco-frio, o valor mais alto da cena, com forma (anel que se expande) e som metálico próprio (art bible 4.2, regra da zona do parry). Pedido pelo Impacto (18) no resultado `parry`.
- **Faísca de bloqueio:** menor, quente, com som de impacto abafado no escudo ou na lâmina.
- **Sinal de golpe aparável:** branco-frio na arma do inimigo durante a janela `sinal` do golpe (Frame data 5, VFX 10). **Sinal de imbloqueável:** vermelho com forma própria (VFX 10).
- **Clipes do MVP:** 4 esquivas, parry, parry_sucesso, bloqueio (loop + 4 direções de passo), bloqueio_impacto, fim_bloqueio, reação `aparado` (para inimigos).

## Game Feel

- **Parry instantâneo** (no aperto): a janela começa em 1 quadro.
- **Segurar é sempre seguro:** quem segura o botão entra na guarda mesmo se errar o parry.
- **Esquiva com abertura de 150 ms** (F4): suficiente para punir o "spam", curta o bastante para não frustrar.
- **Aparar é a maior recompensa:** sem dano, atacante aberto, defensor livre para agir.
- *Playtest do Nível 0:* janela_parry e início do cancelamento da esquiva primeiro.

## UI Requirements

Sem interface própria. O HUD (50) mostra a postura do jogador (o custo do bloqueio). **Debug (56):** janelas de parry e invencibilidade na linha do tempo, arcos de parry e bloqueio desenhados no chão.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Estágio 2, fator de bloqueio, imbloqueável | Dano (15) | Regras 5–8 | Designed (2026-12-24) |
| Fichas, intervalo, prioridade | Frame data (5) | Regra 1; F1 | Designed (2026-12-24); exemplo de esquiva [2, 18] de 36 confirmado |
| Gesto `aperto` novo; parry no aperto | Input (1) | Regra 2 | Designed (2026-12-24); **atualizado neste dia**: Defesa usa `aperto` → parry, `segurar` → bloqueio |
| Contra-golpe de esquiva, `golpe_id` | Ataque (12) | Regras 4, 1 | Designed (2026-12-24) |
| Mobilidade na guarda | Locomoção (3) | Regra 10 | Designed (2026-12-24) |
| Cores reservadas e flash de parry | Art bible 4.2 | Visual | Aprovado |
| Postura do bloqueador e do atacante aparado | Postura (16) | Regras 5, 7 | Designed (2026-12-24); `mult_parry` 2,5 |
| Reação `aparado`, `bloqueio_impacto` | Impacto (18) | Regras 5, 7 | Designed (2026-12-24) |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = PlayMode com atacante de teste e passo fixo; **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** `parry` iniciado e um golpe aparável frontal encostando no quadro 7, **THEN** resultado `parry`: dano 0 no defensor, postura aplicada ao atacante, atacante em `aparado`, defensor em `parry_sucesso`. Testar pedidos de esquiva nos quadros 0, 5 e 6 em ensaios separados. Os dois primeiros aguardam no buffer e todos saem no 6. Em F4, conferir 28 − 18 − 1 = 9.
2. **[Auto]** (F1) **GIVEN** o mesmo golpe no quadro 12, **THEN** resultado `nenhuma` e dano total.
3. **[Auto]** (F1) **GIVEN** contato no quadro 10 com o passo indo do 9 ao 11 (queda de quadros), **THEN** aparado (intervalo).
4. **[Auto]** (regra 6) **GIVEN** Defesa apertada e mantida, **THEN** `parry` no quadro do aperto e `bloqueio` aceito no quadro 15 (t_segurar 0,25 s), sem esperar o quadro 30.
5. **[Auto]** (F2) **GIVEN** bloqueio e um forte frontal de dano 36 / postura 30, **THEN** dano 7 e postura 30 no bloqueador; o bloqueador toca `bloqueio_impacto`. Soltar no contato e repetir com novo golpe no passo seguinte, verificando dano integral. Repetir soltando durante o impacto e pausando. Ao fim do clipe, sair sem reativar guarda.
6. **[Auto]** (regra 8) **GIVEN** bloqueio ou parry e um golpe `imbloqueavel`, **THEN** dano total.
7. **[Auto]** (regra 9) **GIVEN** bloqueio e um golpe vindo a 120° da frente, **THEN** `nenhuma` (fora do arco de 150°).
8. **[Auto]** (regra 4) **GIVEN** uma esquiva com invencibilidade [2, 18] e um golpe cuja hitbox fica ativa até o quadro 25 da esquiva, **THEN** nenhum dano.
9. **[Auto]** (F3) **GIVEN** alvo ao norte e intenção a 90°, **THEN** `esquiva_direita`; **GIVEN** sem intenção, **THEN** `esquiva_tras`.
10. **[Auto]** (F4) **GIVEN** esquiva seguida de pedido de esquiva no quadro 20, **THEN** a segunda sai no quadro 28.
11. **[Auto]** (regra 12) **GIVEN** um inimigo de teste aparando um golpe do jogador, **THEN** o jogador recebe `aparado` e a postura.
12. **[Auto]** (Edge Cases) **GIVEN** bloqueio com postura 20 e um golpe de postura 30, **THEN** a Postura pede quebra e o defensor entra em Quebrado, não em `bloqueio_impacto`.
13. **[Play]** Nível 0: em 10 minutos, Victor apara o golpe sinalizado em branco-frio do chefe pelo menos 5 vezes e nunca tenta bloquear o vermelho depois da primeira vez. Ele descreve o parry como "na hora".

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Esquiva em 8 direções? | game-designer + animation-specialist | Playtest do Nível 0 |
| Escudo como item (espaço de mão esquerda) muda arco e fator de bloqueio? | Equipamento (36) | VS |
| "Tech" (esquiva para sair de uma reação). | Impacto (18) + Defesa | Ao escrever o 18 |
| Parry de projéteis e magias (sem contramágica). | Magia (22) / Contramágica (23) | VS |
