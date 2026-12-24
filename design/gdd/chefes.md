# Chefes: fases, ponto fraco e golpe perigoso

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso) e Pilar 1 (O mundo é a fonte do poder): "o jogador persegue chefes específicos porque quer a arma, a alma ou a técnica deles"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; o chefe é a prova do combate de leitura: telegrafa, tem ponto fraco que se ganha com leitura e um golpe perigoso que só se esquiva; o que veste é o que deixa cair)

## Summary

Os chefes são inimigos com **fases**, **padrões** de golpes em dados, um **ponto fraco** que aparece em momentos de leitura (amarelo-quente) e pelo menos um **golpe perigoso** imbloqueável (vermelho). Usam a IA (20) como base, com super armor por fase, transição de fase marcada e enquadramento próprio da câmera. O chefe do MVP, o **Capitão da Arena**, tem duas fases e deixa cair a espada e a couraça que veste. Revanche repetível no Nível 1B.

> **Quick reference** — Layer: `Feature` · Priority: `MVP` · Key deps: `IA de inimigos (20); Postura (16); Dano (15); Ataque (12); Câmera (2)`

## Overview

Um chefe é um inimigo que ensina uma prova. Ele usa tudo o que os outros inimigos usam (corpo, golpes, defesas, juiz, IA), mais quatro coisas:

1. **Fases.** A vida do chefe é dividida em fases por limiares (ex.: 50%). Ao cruzar um limiar, o chefe fica imortal até a transição (`imortal_ate_fase`, Dano 15), toca uma ação de transição (urro, troca de postura) com invencibilidade, e passa a usar outro conjunto de padrões, pesos e super armor. O chefe sinaliza a transição à Câmera (2), que solta a trava e volta ao combate livre. O enquadramento de baixo vale quando o jogador trava o chefe novamente.
2. **Padrões.** Além de golpes soltos escolhidos por pesos (IA 20), o chefe tem **padrões**: sequências curtas e fixas de golpes (ex.: corte, corte, investida) que o jogador aprende. Cada fase lista os padrões e os seus pesos e condições (distância, lado do jogador).
3. **Ponto fraco.** Uma hurtbox marcada `ponto_fraco` (Ataque 12), ligada só em janelas específicas da ficha de certos golpes (normalmente a recuperação do golpe perigoso) e sinalizada em amarelo-quente com forma e som (art bible 4.2). Acertá-la aplica `mult_ponto_fraco` (Dano 15). O ponto fraco é a recompensa de quem esquivou o golpe perigoso e chegou a tempo.
4. **Golpe perigoso.** Pelo menos um golpe `imbloqueavel` por chefe, com sinal vermelho na preparação e tempo de leitura generoso. É o momento de prova da esquiva.

O chefe do MVP é o **Capitão da Arena**: um humano de placa leve, espada longa e couraça, que testa tudo o que o Nível 0 ensina (ler, aparar, bloquear, esquivar, punir) e deixa cair a espada e a couraça (Loot 37), fechando a hipótese central: "conquistar o equipamento do chefe dá vontade de enfrentar o próximo".

## Player Fantasy

O chefe é uma luta que o jogador lembra. Na primeira tentativa, o Capitão parece rápido demais; na terceira, Victor já sabe que depois de dois cortes vem a investida, que o vermelho no golpe giratório é para sair do caminho e que, quando o giro termina, as costas do Capitão brilham amarelo por um instante. Na metade da vida, o Capitão urra, joga o elmo fora e luta mais rápido. Quando cai, a couraça dele está no chão.

Serve o **Pilar 2 (Golpe com peso)**: "O inimigo também se compromete e telegrafa (leitura justa)" e o **Pilar 1**: o poder vem de alguém, e esse alguém tem nome.

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha AI/behavior mais Combat:
- *game-designer:* cada fase tem uma pergunta clara (fase 1: "você sabe aparar e bloquear?"; fase 2: "você sabe esquivar o vermelho e punir?"); padrões legíveis antes de variados.
- *ai-programmer:* chefe = IA (20) + camada de fase e padrões; padrões interrompíveis só por quebra e morte (compromisso do chefe).
- *art-director:* chefe enquadrado de baixo (Câmera 2); silhueta angular e mais alta (art bible 3.x); ponto fraco em amarelo-quente com forma; golpe perigoso em vermelho com forma; troca de fase visível (perde o elmo).
- *systems-designer:* metas de duração e de golpes (Dano F2, Postura F3); limiares de fase em fração da vida.
- *Tensões decididas (delegadas a Igris):* (1) **Fase 2 não cura** o chefe. (2) **Padrões não são cancelados pela IA**: uma vez iniciados, vão até o fim, salvo quebra, reação de nível maior que o super armor, ou morte. (3) **Sem segunda barra de vida**: as fases são marcas na mesma barra do HUD (50).

### Core Rules

1. **Definição.** `chefe.<nome>` no Banco (6): arquétipo base (IA 20), lista de **fases** (limiar de vida, super armor base, padrões, pesos, `int_ataque`, `dur_quebra`), ação de transição, golpe(s) perigoso(s), hurtboxes de ponto fraco, enquadramento (Câmera 2), tremores, drop (Loot 37), flag `chefe` (Impacto 18, golpe final).
2. **Fases.** Chefes (21) guarda a fase por ator, iniciando em 1. Havendo próxima fase, arma no Dano (15) a proteção `imortal_ate_fase` com seu limiar em pontos de vida. Quando o dano levaria a vida ao limiar ou abaixo dele, inclusive em golpe letal, o 15 fixa a vida no limiar + 1, descarta o excesso e publica "limiar de fase" uma única vez. Acertos adicionais durante a espera respeitam esse piso.
3. **Transição.** Ao receber "limiar de fase": quando o chefe estiver Livre ou em reação (não no meio de um padrão: o padrão termina antes, até `t_max_espera_transicao`), pede a ação `transicao_<n>` (forçada, com invencibilidade total e onda de empurrão visual sem dano); a Câmera recebe "não travável" durante a ação; ao fim, avança a fase uma vez, aplica super armor, padrões e pesos e arma o próximo limiar ou remove a proteção na última fase.
4. **Padrões.** Cada passo declara distância, ângulo, categoria e `acao_prevista` (12, regra 3). Validar conjunto, fase e ligação no Banco 6. A IA escolhe golpe solto ou padrão por pesos de fase. Solicita os próximos passos nas janelas de combo sem sortear outro golpe no meio. Só avança após aceite. Rejeição ou expiração encerra a sequência.
5. **Ponto fraco.** Hurtboxes `ponto_fraco` ficam desligadas por padrão e ligadas por janelas `ponto_fraco` nas fichas de certos golpes do chefe (Frame data 5, campo novo da ficha do chefe). Enquanto ligadas, o VFX (10) desenha o sinal amarelo-quente no osso (classe Sinal) e o Áudio (52) toca o aviso.
6. **Golpe perigoso.** Ao menos um golpe `imbloqueavel` por fase a partir da fase 2 (no MVP, também uma versão mais lenta na fase 1 como "aula"). Janela `sinal` vermelha desde o quadro 0 da preparação; preparação ≥ `prep_min_perigoso`. Limitar a velocidade de reprodução a 1× durante a preparação perigosa, mesmo com modificadores de aceleração.
7. **Super armor.** Base por fase (Atributos 58 via modificador da fase) e janelas por golpe (Frame data 5).
8. **Quebra.** A quebra de postura vale para o chefe (Postura 16) com `dur_quebra` da fase; a execução (Ataque 12) é permitida e tira `mult_quebra × 3,0` (ficha da execução). Uma quebra durante a transição não acontece (invencível).
9. **Câmera.** O chefe tem enquadramento "travado (chefe)" (Câmera 2): mais recuado e de baixo; pontos de trava extras se ele for grande (MVP: um só).
10. **Golpe final.** O acerto que mata o chefe dispara a lentidão global (Impacto 18) e o drop (Loot 37).
11. **Revanche (Nível 1B).** O chefe pode ser enfrentado de novo numa versão "revanche" com padrões extras e valores maiores (válvula do Pilar 3); fora do MVP.
12. **Genérico.** Chefes humanos e criaturas usam o mesmo sistema; o que muda são fichas, padrões e hurtboxes.

**Capitão da Arena (MVP):**

| Campo | Fase 1 (100–50%) | Fase 2 (< 50%) |
|---|---|---|
| vida_max / defesa / postura_max | 800 / 8 / 400 | (mesmos; não cura) |
| dano_fisico | 40 | 40 (+10% `mult_dano_fisico`) |
| super armor base | 1 | 1 (2 durante os padrões) |
| intervalo_ataque | 2,0–3,2 s | 1,2–2,2 s |
| t_reacao / chance_defesa | 0,3 s / 0,3 | 0,25 s / 0,4 |
| Golpes | `corte_horizontal` (aparável, sinal branco-frio), `estocada` (aparável), `golpe_de_escudo` (bloqueável, postura alta), `giro_pesado` (imbloqueável, vermelho, preparação 40 quadros, aula) | os da fase 1 + `investida_capitao` + `giro_pesado_duplo` (imbloqueável, preparação 33) |
| Padrões | "corte–corte–estocada" | "corte–estocada–investida"; "giro duplo" |
| Ponto fraco | costas, ligado na recuperação do `giro_pesado` [quadros 20–60 da recuperação] | igual, em ambos os giros |
| dur_quebra | 3,0 s | 2,5 s |
| Transição | — | `transicao_2`: urro, arranca o elmo (malha do elmo some), 2,5 s invencível |
| Equipamento / drop | espada longa do capitão, couraça do capitão (elmo descartado na fase 2, sem drop) | Loot (37) |

Metas (Dano F2, Postura F3): luta de **2–4 minutos** para quem joga bem; 25–40 golpes sem ponto fraco; 3–5 parries de golpes fortes para uma quebra; o jogador (200 de vida) cai com 3 golpes fortes do Capitão (forte 40 × 1,8 = 72) ou 2–3 giros pesados (mult 2,2 → 88).

### States and Transitions

Estados da IA (20) mais a camada de fase:

| Camada de fase | Entra quando | Sai para | Gatilho |
|---|---|---|---|
| **Fase N** | Nascimento (fase 1); fim da transição | Esperando transição | "Limiar de fase" (Dano 15) |
| **Esperando transição** | Limiar alcançado | Transição | Chefe Livre ou em reação, ou `t_max_espera_transicao` |
| **Transição** | Ação `transicao_n` aceita | Fase N+1 | Fim da ação |
| **Derrotado** | Morte | — | — |

### Interactions with Other Systems

| Sistema | Entra no 21 | Sai do 21 | Dono da interface |
|---|---|---|---|
| IA de inimigos (20) | Estados base, percepção, escolha de golpes | Camada de fase e padrões | 20 (base); 21 (extensão) |
| Dano (15) | "Limiar de fase"; morte | `imortal_ate_fase`; flag `chefe` | 15 |
| Postura (16) | Quebra | `dur_quebra` da fase | 16 |
| Ataque (12) | Golpes, hurtboxes | Hurtboxes `ponto_fraco` ligadas por janela | 12 |
| Frame data (5) | — | Fichas com janelas `ponto_fraco`, `sinal`, `super_armor`; ação de transição | 5 |
| Atributos (58) | — | Modificadores de fase | 58 |
| Câmera (2) | — | Enquadramento de chefe; "não travável" na transição; tremores | 2 |
| VFX (10), Áudio (52) | — | Sinais de ponto fraco e perigoso; urro | 10, 52 |
| Equipamento (36) | — | Equipamento do chefe; elmo removido na fase 2 | 36 |
| Loot (37) | — | Drop fixo | 37 |
| HUD (50) | — | Barra do chefe com marcas de fase; nome | 50 |
| Impacto (18) | — | Flag `chefe` (lentidão no golpe final) | 18 |

## Formulas

### F1. Fase ativa

The fase_ativa formula is defined as:

Limiar em pontos = floor(vida_max × fração da próxima fase). A fase permanece N até concluir a transição pendente, quando passa a N + 1. Alterações de vida nunca recalculam a fase.

**Example:** Capitão com limiar da fase 2 em 0,5: vida 420/800 = 0,525 → fase 1. Um golpe de 60 levaria a 360 (0,45) → a vida para em 401 (1 acima de 400), publica "limiar de fase", e o excesso é descartado. Após a transição, a fase é 2 mesmo com 401 de vida.

### F2. Duração estimada da luta (ferramenta de balanceamento)

The duracao_luta formula is defined as:

`t ≈ vida_max / dps_efetivo_jogador`, com `dps_efetivo = dano_médio_por_golpe × golpes_por_minuto_de_abertura × fração_do_tempo_com_abertura`

**Example:** dano médio 23 (mistura de fraco e forte contra defesa 8), ~25 golpes por minuto de abertura, abertura em 40% do tempo → 23 × 25 × 0,4 = 230 por minuto → 800 / 230 ≈ **3,5 min** sem ponto fraco e quebras; com 2 quebras e alguns pontos fracos, ~2,5 min. Dentro da meta de 2–4 minutos.

### F3. Tempo de leitura do golpe perigoso

The leitura_perigoso formula is defined as:

`t_leitura = prep_quadros / 60 − t_reacao_humana_ref`, exigido `≥ t_leitura_min` (0,3 s)

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| prep_quadros | — | quadros | ≥ 33 | Preparação do golpe perigoso. Fase 1: 40; fase 2: 33 |
| t_reacao_humana_ref | — | s | 0,25 | Referência de reação humana |

**Example:** fase 1, 40 quadros = 0,67 s − 0,25 = **0,42 s**. Fase 2, 33 quadros = 0,55 s − 0,25 = **0,30 s** (no limite). Com 30 quadros daria 0,25 s e a validação recusaria; por isso o `giro_pesado_duplo` tem 33. Sem o teto, 33 quadros a 1,25× deixariam só 0,19 s de margem.

## Edge Cases

- **Se o dano letal chega antes do limiar** (golpe de 700 com 600 de vida): a vida para no limiar + 1 (regra 2); a morte só acontece na última fase.
- **Se o chefe está no meio de um padrão ao cruzar o limiar**: termina o padrão (até `t_max_espera_transicao` 3 s) e então transita.
- **Se o chefe está quebrado ao cruzar o limiar**: a transição espera o fim da quebra (até o limite de 3 s; a quebra dura no máximo 3 s).
- **Se o jogador morre durante a transição**: Derrota normal.
- **Se o jogador acerta o ponto fraco com a hurtbox recém-desligada no mesmo passo**: avaliação por intervalo (Ataque 12, regra 9) conta o contato se a janela estava ativa em algum quadro do intervalo.
- **Se o jogador quebra o chefe e o executa na fase 1 com dano que passaria o limiar**: a execução para no limiar + 1; a transição acontece depois.
- **Se o elmo é removido na fase 2 e o jogador matou o chefe**: o elmo não cai (descartado na transição; registrado na definição para não confundir o Loot).
- **Se o chefe fica preso fora do NavMesh** (bug de arena): volta ao centro da arena por teleporte de recuperação (raro, registrado no Debug).

## Dependencies

**Upstream:**
- *Obrigatória:* IA de inimigos (20), Postura (16), Dano (15), Ataque (12), Frame data (5).
- *Suave:* Câmera (2), Atributos (58), Equipamento (36), VFX (10), Áudio (52), Impacto (18).

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| Loot (37) | Obrigatória | Drop do chefe |
| HUD (50) | Obrigatória | Barra do chefe e fases |

**Bidirecionalidade:** o índice do 21 registra Postura, IA, Dano, Ataque e Frame data. Loot (37) e HUD (50) consomem os dados do chefe.

## Tuning Knobs

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| Vida do Capitão ★ | 800 | 500–1200 | Luta arrastada (anti-grind) | Sem prova | F2 |
| Limiar da fase 2 | 0,5 | 0,3–0,7 | — | — | F1 |
| Preparação dos golpes perigosos | 40 / 33 | ≥ F3 | Fácil de ler | Injusto | F3 |
| Janela do ponto fraco | [20, 60] da recuperação do giro | ≥ 20 quadros | Ponto fraco grátis | Inalcançável depois da esquiva | Defesa (13), Ataque (12) |
| intervalo_ataque por fase | 2,0–3,2 / 1,2–2,2 s | — | Passivo | Sem respiro | IA (20) F1 |
| Super armor por fase | 1 / 1 (2 em padrões) | 0–3 | Chefe inabalável | Chefe atordoado por fraco | Impacto (18) |
| t_max_espera_transicao | 3 s | 1–5 | — | — | Regra 3 |

## Visual/Audio Requirements

- Silhueta angular e mais alta que o soldado comum, placa leve com brasão (art bible: elites e generais angulares e mais altos).
- Enquadramento de baixo na trava (Câmera 2).
- Sinais: amarelo-quente no ponto fraco (forma + som), vermelho no golpe perigoso (forma + som), branco-frio nos golpes aparáveis (VFX 10).
- Transição: urro, o elmo arrancado e jogado no chão, tremor de câmera (pedido do 21 à Câmera 2).
- **Clipes do MVP:** locomoção e guarda do chefe, 6 golpes, transição, reações (média, aparado), quebra, execução sofrida, morte.

📌 **Asset Spec** — rodar `/asset-spec system:chefes` para o Capitão da Arena (malha, equipamento, golpes) com o fluxo de armadura modular.

## Game Feel

- **Aprender é vencer:** padrões fixos e sinais claros; a terceira tentativa é muito melhor que a primeira.
- **Duas perguntas:** fase 1 ensina aparar e bloquear; fase 2 cobra esquivar o vermelho e punir no amarelo.
- **Fim marcado:** golpe final com lentidão, couraça no chão.
- *Playtest do Nível 0:* vida, janela do ponto fraco e intervalo da fase 2 primeiro.

## UI Requirements

O HUD (50) mostra a barra do chefe (nome, vida com a marca de 50%, postura) no topo da tela ao entrar em combate. Sem números. **Debug (56):** fase atual, padrão em curso, janelas de ponto fraco.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| `imortal_ate_fase`, limiar, `mult_ponto_fraco` | Dano (15) | Regras 2, 5 | Designed (2026-12-24) |
| Quebra, execução | Postura (16), Ataque (12) | Regra 8 | Designed (2026-12-24) |
| Base de IA, pesos, arquétipo | IA (20) | Regras 1, 4 | Designed (2026-12-24) |
| Enquadramento de chefe, "não travável", tremor | Câmera (2) | Regras 3, 9 | Designed (2026-12-24) |
| Janelas de sinal, super armor; janela `ponto_fraco` nova | Frame data (5) | Regras 5–7 | Designed (2026-12-24); janela `ponto_fraco` é tipo novo de janela |
| Lentidão no golpe final | Impacto (18) | Regra 10 | Designed (2026-12-24) |
| Sinais e cores reservadas | VFX (10), art bible 4.2 | Visual | Designed / Aprovado |
| Drop fixo | Loot (37) | Regra 10 | Designed (2026-12-24) |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = PlayMode com o Capitão e um jogador de teste; **[Play]** = playtest.

1. **[Auto]** (F1, regra 2) **GIVEN** o Capitão com 420/800, **WHEN** recebe 60 de dano, **THEN** a vida fica em 401 e "limiar de fase" é publicado. Repetir com dano 500 e novo acerto na espera. Exigir 401 de vida, um único evento e nenhuma morte.
2. **[Auto]** (regra 3) **GIVEN** limiar alcançado com o Capitão no meio de um padrão, **THEN** a transição começa ao fim do padrão (≤ 3 s), com invencibilidade, e a Câmera recebe "não travável".
3. **[Auto]** (regra 3) **GIVEN** fim da transição, **THEN** fase 2 ativa: intervalo 1,2–2,2 s, padrões novos, elmo removido. Conferir que a fase 2 permanece ativa a 401 de vida e que o próximo golpe letal mata.
4. **[Auto]** (regra 5) **GIVEN** o `giro_pesado` na recuperação [20, 60], **THEN** a hurtbox das costas está ligada e o VFX recebe o sinal amarelo; fora dela, desligada. **[Auto]** Selecionar `giro_pesado_duplo` na fase 2 e confirmar a ação exata. Na fase 1, rejeitar sem executar golpe alternativo.
5. **[Auto]** (regra 6) **GIVEN** o `giro_pesado`, **THEN** a janela `sinal` vermelha começa no quadro 0 da preparação e o golpe tem `imbloqueavel`.
6. **[Auto]** (F3) **GIVEN** as fichas do Capitão, **THEN** todo golpe perigoso tem t_leitura ≥ 0,3 s (validação). Com modificador 1,25×, a preparação de 33 quadros dura no mínimo 0,55 s de jogo.
7. **[Auto]** (regra 4) **GIVEN** um padrão iniciado, **THEN** a IA não pede outra coisa até o fim, salvo quebra, reação ou morte.
8. **[Auto]** (regra 8) **GIVEN** o Capitão quebrado, **THEN** a execução é aceita e o dano respeita o limiar da fase.
9. **[Auto]** (regra 10) **GIVEN** o golpe final, **THEN** lentidão global e o Loot recebe "ator morreu" do chefe.
10. **[Auto]** (F2) **GIVEN** um jogador de teste roteirizado (aparar 50% dos golpes aparáveis, esquivar todos os perigosos, punir aberturas), **THEN** a luta dura entre 2 e 4 minutos de tempo de jogo.
11. **[Play]** Nível 0: Victor perde para o Capitão pelo menos uma vez, vence em até 6 tentativas, descreve a fase 2 como "diferente" e cita espontaneamente o ponto fraco nas costas depois do giro.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Revanche: padrões extras e valores. | game-designer | Nível 1B |
| Chefes grandes com várias hurtboxes e pontos de trava. | game-designer + Câmera (2) | 1A |
| Música de chefe com troca na fase 2. | audio-director | 1A (MVP sem música) |
| Nome final e lore do Capitão. | narrative-director | Antes do VS |
