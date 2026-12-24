# Postura

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): o ritmo vem de postura, recuperação e parry (sem stamina, decisão de 2026-12-24)
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; postura é o ritmo do combate no lugar da stamina; a quebra é o momento de recompensa da leitura e vale para o jogador e para o chefe)

## Summary

A barra de equilíbrio de cada ator. Começa cheia e **esvazia** com golpes recebidos, golpes bloqueados (no bloqueador) e golpes aparados (no atacante). Volta a encher sozinha depois de um tempo sem pressão. Ao zerar, o ator entra em **Quebrado**: fica aberto por um tempo, recebe dano extra (Dano 15) e pode ser executado (Ataque 12). A quebra ignora super armor. É o estágio 4 do pipeline de acerto e o substituto da stamina: o ritmo do combate. Genérico por ator; o máximo vem dos Atributos (58).

> **Quick reference** — Layer: `Feature` · Priority: `MVP` · Key deps: `Atributos (58); Dano (15); Defesa (13); Frame data (5)`

## Overview

A Postura mede o quanto um ator ainda aguenta antes de abrir a guarda. É um recurso nos Atributos (58), com máximo `postura_max`, que começa cheio. Este sistema decide quanto ele desce, quando sobe e o que acontece quando zera.

**Desce** no estágio 4 do pipeline de acerto do Dano (15), conforme o resultado da Defesa (13):
- golpe que entra (sem defesa): o alvo perde o dano de postura do golpe;
- golpe bloqueado: o **bloqueador** perde o dano de postura do golpe (bloquear protege a vida, não a postura);
- golpe aparado: o **atacante** perde o dano de postura do próprio golpe multiplicado por `mult_parry`, e o defensor não perde nada.

**Sobe** sozinha depois de `atraso_regen` segundos sem perder postura, a uma taxa proporcional ao máximo. Pressão constante impede a recuperação: é o que faz o jogador e o inimigo quererem manter a ofensiva.

**Zera** e o ator **quebra**: o Frame data (5) recebe o pedido forçado de quebra, que vence qualquer reação e ignora super armor. O ator toca a ação `quebrado` (atordoado, guarda aberta) por um tempo que depende do tipo (jogador curto, inimigo médio, chefe mais longo). Durante a quebra, o Dano (15) aplica `mult_quebra` e o Ataque (12) libera a **execução**. Ao sair da quebra, a postura volta cheia.

Não há stamina no jogo (decisão de 2026-12-24). A Postura é o que impede bloquear para sempre, atacar sem parar contra um parry e trocar golpes sem consequência.

## Player Fantasy

O combate é uma conversa de equilíbrio. O jogador sente a guarda do inimigo cedendo: cada golpe bloqueado, cada parry bem feito empurra o soldado para trás. Quando a guarda quebra, o soldado cambaleia, e há um instante para a execução. E o mesmo vale para o jogador: bloquear tudo sem responder é perder a guarda.

O momento de referência: Victor apara três golpes seguidos do chefe; a barra de postura do chefe, quase vazia, já não se recupera porque Victor mantém a pressão com fracos; o quarto parry quebra o chefe, que cai de joelhos, e Victor entra com a execução no ponto fraco.

Serve o **Pilar 2 (Golpe com peso)**: o ritmo do combate vem de postura, recuperação e parry.

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Combat/damage/health:
- *game-designer:* a postura recompensa pressão e parry, pune o bloqueio passivo e dá o momento-chave (quebra) sem matar na hora.
- *systems-designer:* dano de postura definido por golpe (ficha), multiplicadores do atacante, recuperação proporcional ao máximo para escalar com chefes.
- *ai-programmer:* a IA lê a própria postura para recuar ou defender; inimigo quebrado é um estado claro para o grupo (o coordenador de agressão, 1A, pode recuar os outros).
- *art-director:* quebra com pose de cambaleio legível de longe; a barra de postura nunca usa o amarelo-quente (reservado ao ponto fraco): usa a cor neutra quente da UI e pisca quando prestes a quebrar.
- *Tensões decididas (delegadas a Igris):* (1) **Barra que esvazia** (não "enche até quebrar"): coerente com o recurso dos Atributos e com a leitura "guarda cedendo". (2) **Postura volta cheia após a quebra**: evita quebras em cadeia (o chefe não fica preso). (3) **Golpes que entram também tiram postura**: a ofensiva constante quebra mesmo sem parry, mais devagar.

### Core Rules

1. **Recurso.** A postura é o recurso `postura` dos Atributos (58): atual entre 0 e `postura_max`. Este sistema altera o atual só pela API dos Atributos.
2. **Estágio 4.** Recebe do Dano (15) o pacote e o resultado da Defesa (13) e aplica F1:
   - `nenhuma`: o alvo perde `postura_golpe`;
   - `bloqueio`: o bloqueador (alvo) perde `postura_golpe × mult_postura_bloqueio`;
   - `parry`: o **atacante** perde `postura_golpe × mult_parry`; o alvo, nada;
   - `invencivel`: estágio não chamado.
3. **Multiplicadores.** `postura_golpe = dano_postura_golpe (ficha) × mult_dano_postura (de quem causa, 58) × mult_situacao_postura`, com `mult_situacao_postura` = `mult_contra_postura` se o alvo estava em preparação ou ativa de um ataque (F3 do Dano 15). No parry, "quem causa" é o defensor.
4. **Recuperação.** Depois de `atraso_regen` segundos de tempo de jogo sem perder postura, o atual sobe `taxa_regen × postura_max × mult_regen_postura` por segundo (F2). Perder postura zera o contador. A recuperação não acontece em `quebrado` nem em `bloqueio_impacto`.
5. **Quebra.** Quando uma perda leva o atual a 0, a Postura envia ao Frame data (5) o pedido forçado **Quebra de postura** (prioridade logo abaixo de Morte; ignora super armor, regra 8 do 5). O ator toca `quebrado_<tipo>` com duração `dur_quebra(tipo)`.
6. **Durante a quebra.** O Dano (15) aplica `mult_quebra` aos acertos no ator. O Ataque (12) libera a execução a até `alcance_execucao`. Novas perdas de postura não fazem nada (já está em 0). Um acerto durante a quebra não interrompe a ação `quebrado` com reação (a quebra vence reações; o Impacto 18 só faz o tranco aditivo). A reserva de execução (12, regra 5) mantém a quebra até a resolução do contato ou liberação sem acerto.
7. **Fim da quebra.** Ao terminar `quebrado` (ou ser interrompido por Morte), a postura volta a `postura_max`. Se o ator foi executado, a execução já terminou a quebra (a ação de execução força no alvo a reação `executado`, definida pelo 18).
8. **Morte vence quebra.** Se o mesmo acerto zera vida e postura, só a Morte vale (prioridade do 5).
9. **Jogador.** O jogador quebra igual (guarda quebrada), com `dur_quebra(jogador)` mais curta. No MVP, inimigos não executam o jogador: atacam o jogador quebrado com golpes normais (com `mult_quebra`).
10. **Genérico por ator.** Mesmas regras; tipos diferem só por `dur_quebra` e pelos valores de máximo (58) e de fichas.
11. **Sem estado estático.** Contadores por ator; nada estático.

### States and Transitions

| Estado | Entra quando | Sai para | Recuperação | Efeitos |
|---|---|---|---|---|
| **Estável** | Nascimento; fim da quebra | Pressionado | — (cheia) | — |
| **Pressionado** | Perdeu postura | Recuperando (após atraso) ; Quebrado (zerou) | Parada | — |
| **Recuperando** | `atraso_regen` sem perdas | Estável (cheia); Pressionado (perdeu) | F2 | — |
| **Quebrado** | Postura zerou | Estável (fim da ação; postura cheia) | Nenhuma | `mult_quebra`; execução liberada |

### Interactions with Other Systems

| Sistema | Entra no 16 | Sai do 16 | Dono da interface |
|---|---|---|---|
| Dano (15) | Pacote + resultado da defesa (estágio 4) | — | 15 (contrato) |
| Defesa (13) | Resultado (`nenhuma`, `bloqueio`, `parry`) | — | 13 |
| Atributos (58) | `postura_max`, `mult_dano_postura`, `mult_regen_postura`; "postura zerou" | `alterar(postura, …)` | 58 |
| Frame data (5) | Fase do alvo (contra) | Pedido forçado Quebra | 5 |
| Ataque (12) | — | Alvo quebrado (execução) | 16 |
| Impacto (18) | — | Reação `executado`; tranco aditivo durante a quebra | 18 |
| IA (20) | — | Postura própria e do jogador (para decidir) | 16 |
| HUD (50) | — | Barras de postura (jogador, alvo travado, chefe) | 16 |
| Chefes (21) | `dur_quebra(chefe)` por fase | — | 21 |

## Formulas

### F1. Perda de postura

The perda_postura formula is defined as:

```
postura_golpe = dano_postura_golpe × mult_dano_postura_causador × (contra ? mult_contra_postura : 1)
perda = postura_golpe × { 1 (nenhuma) | mult_postura_bloqueio (bloqueio) | mult_parry (parry, no atacante) }
```

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| dano_postura_golpe | — | número | 0–100 | Da ficha (Ataque 12; ex.: fraco 10, forte 30, golpe de ombro 45) |
| mult_dano_postura_causador | — | número | ≥ 0 | Dos Atributos (58); guerreiro +8% → 1,08 |
| mult_contra_postura | — | número | 1–2 | Padrão 1,25 |
| mult_postura_bloqueio | — | número | 0,5–2 | Padrão 1,0 (Defesa 13) |
| mult_parry | — | número | 1–5 | Padrão 2,5 |

**Output Range:** ≥ 0. **Example:** forte do soldado (postura 30) aparado pelo guerreiro → 30 × 1,08 × 2,5 = **81** calculados pelo multiplicador do defensor. Com 60 atuais o soldado perde 60 e quebra. No bloqueio vale o multiplicador 1,0 do soldado e o jogador perde 30.

### F2. Recuperação

The regen_postura formula is defined as:

`Δpostura/s = taxa_regen × postura_max × mult_regen_postura`, a partir de `atraso_regen` s sem perdas

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| atraso_regen | — | s | 0,5–4 | Padrão 1,5 |
| taxa_regen | — | fração do máximo por s | 0,05–0,5 | Padrão 0,2 |
| mult_regen_postura | — | número | ≥ 0 | Atributos (58) |

**Output Range:** ≥ 0. **Example:** jogador com 124 de máximo, em 50: depois de 1,5 s sem perdas, sobe 24,8/s → cheio em **3,0 s** (total 4,5 s desde a última perda).

### F3. Pressão para quebrar (ferramenta de balanceamento)

The golpes_para_quebrar formula is defined as:

`n = ceil( postura_max_alvo / perda_media )`, válido se o intervalo entre perdas < `atraso_regen` (senão a recuperação entra na conta)

**Metas do MVP:**
| Alvo | postura_max | Meta |
|---|---|---|
| Inimigo comum | 60 | 1 parry de forte, ou 2 parries de fraco, ou ~6 fracos seguidos sem pausa |
| Chefe do Nível 0 | 400 | 3–5 parries de golpes fortes, intercalados com golpes; nunca só com fracos sem parry em menos de 30 s |
| Jogador (guerreiro) | 124 | 5 bloqueios de forte do soldado seguidos |

**Example:** guerreiro contra comum, fracos (10 × 1,08 = 10,8) → ceil(60 / 10,8) = **6** fracos.

## Edge Cases

- **Se o mesmo passo traz perda de postura e recuperação**: a perda vence e zera o contador (a recuperação só roda em passos sem perda).
- **Se a vida e a postura zeram no mesmo acerto**: Morte (regra 8); sem quebra.
- **Se o chefe com `imortal_ate_fase` quebra no limiar de fase**: a quebra acontece normalmente; a transição de fase é decisão do 21 (pode esperar o fim da quebra).
- **Se um ator com super armor nível 3 é aparado**: a quebra (se zerar) ignora o super armor; a reação `aparado` não (decisão do 18 sobre super armor vs `aparado`).
- **Se o bloqueador tem 20 de postura e bloqueia um golpe de 30**: zera e quebra; o `bloqueio_impacto` não toca (a quebra vence, Defesa 13).
- **Se o ator morre durante a quebra**: Morte; a postura não importa mais.
- **Se o `mult_dano_postura` do causador é 0**: perda 0; o golpe ainda causa dano e impacto.
- **Se `postura_max` muda durante a quebra** (efeito de estado, VS): o 58 mantém a proporção (0 continua 0); ao fim da quebra, volta ao novo máximo.

## Dependencies

**Upstream:**
- *Obrigatória:* Atributos (58), Dano (15), Defesa (13), Frame data (5).

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| Ataque (12) | Obrigatória | Alvo quebrado → execução |
| Impacto (18) | Obrigatória | Reação `executado`; regra da quebra vs reações |
| IA (20), Chefes (21) | Obrigatória | Postura para decidir; duração da quebra |
| HUD (50) | Obrigatória | Barras |

**Bidirecionalidade:** o índice lista 50 dependendo do 16. Já citam o 16: Frame data (5), Atributos (58), Dano (15), Ataque (12), Defesa (13). 18, 20 e 21 devem citar o 16.

## Tuning Knobs

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| mult_parry ★ | 2,5 | 1,5–4 | Parry quebra tudo de uma vez | Parry sem recompensa de postura | F1; Defesa (13) |
| atraso_regen | 1,5 s | 0,5–4 | Pressão leve já quebra | Precisa de pressão constante demais | F2 |
| taxa_regen | 0,2 /s | 0,05–0,5 | Postura nunca cai | Recuperar demora; jogador quebra fácil | F2 |
| dur_quebra (jogador / comum / chefe) | 1,0 / 2,0 / 3,0 s | 0,5–2 / 1–3 / 2–5 | Execução garantida demais | Quebra sem janela | Regra 5 |
| postura_max (comum / chefe) | 60 / 400 | ver F3 | Quebra rara | Quebra a toda hora | F3; GDDs 20, 21 |
| mult_contra_postura | 1,25 | 1–2 | — | — | F1 |

## Visual/Audio Requirements

- **Quebra:** pose de cambaleio ou joelho no chão, legível a 15 m; som grave de "guarda partida" (evento ao Áudio 52); efeito curto de impacto (VFX 10, classe Impacto). Sem amarelo (reservado ao ponto fraco) e sem vermelho (imbloqueável).
- **Clipes do MVP:** `quebrado_jogador`, `quebrado_comum`, `quebrado_chefe`, reação `executado` (inimigo comum e chefe).

## Game Feel

- **Pressão compensa:** manter a ofensiva impede a recuperação (1,5 s).
- **O parry pesa na postura:** um parry de forte quebra um inimigo comum.
- **A quebra é um momento:** 2 s abertos no comum, 3 s no chefe; tempo para uma execução, não para um combo infinito.
- **Bloquear tudo perde:** 5 bloqueios de forte seguidos quebram o jogador.

## UI Requirements

O HUD (50) mostra a postura do jogador (barra sob a vida), a do alvo travado (fina, sob a vida dele) e a do chefe (barra do chefe). A barra pisca quando abaixo de 25% (prestes a quebrar). Sem números. **Debug (56):** valor exato, estado (Estável/Pressionado/Recuperando/Quebrado), contador de atraso.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Recurso postura, multiplicadores | Atributos (58) | Regras 1, 3 | Designed (2026-12-24) |
| Estágio 4, `mult_quebra`, contra | Dano (15) | Regras 2, 3, 6 | Designed (2026-12-24) |
| Resultados da defesa, postura do bloqueador | Defesa (13) | Regra 2 | Designed (2026-12-24) |
| Quebra ignora super armor; prioridade | Frame data (5) | Regra 5 | Designed (2026-12-24) |
| Execução | Ataque (12) | Regra 6 | Designed (2026-12-24) |
| Reação `executado`, tranco na quebra | Impacto (18) | Regras 6, 7 | Designed (2026-12-24) |
| Duração da quebra por fase | Chefes (21) | Tuning | Designed (2026-12-24) |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = EditMode/PlayMode com fichas de teste; **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** um forte de postura 30 do soldado aparado pelo jogador, **THEN** perda calculada 81 (guerreiro 1,08), o soldado com postura cheia perde 60 e o jogador 0.
2. **[Auto]** (F1) **GIVEN** o mesmo forte bloqueado, **THEN** o jogador perde 30. Sem recuperação a partir de 124, restam 4 após quatro bloqueios e o quinto quebra.
3. **[Auto]** (F1) **GIVEN** um fraco do guerreiro (postura 10, mult 1,08) entrando num alvo em preparação de ataque, **THEN** perda 13,5.
4. **[Auto]** (F2) **GIVEN** postura 50/124, **WHEN** 1,5 s sem perdas, **THEN** começa a subir a 24,8/s e fica cheia em 4,5 s ± 1 passo desde a última perda.
5. **[Auto]** (regra 4) **GIVEN** recuperando, **WHEN** perde postura, **THEN** a recuperação para e o contador zera.
6. **[Auto]** (regra 5) **GIVEN** postura zerada por um acerto, **THEN** o Frame data recebe Quebra; com super armor nível 3, a quebra acontece mesmo assim.
7. **[Auto]** (regra 7) **GIVEN** fim de `quebrado`, **THEN** a postura volta ao máximo.
8. **[Auto]** (regra 8) **GIVEN** vida e postura zeradas no mesmo acerto, **THEN** só Morte.
9. **[Auto]** (regra 6) **GIVEN** um alvo quebrado, **THEN** o Dano aplica `mult_quebra` e o Ataque aceita a execução a 2 m.
10. **[Auto]** (F3) **GIVEN** as fichas do MVP, **THEN** o inimigo comum quebra com 1 parry de forte e com 6 fracos seguidos sem pausa > 1,5 s.
11. **[Auto]** (regra 10) **GIVEN** jogador e inimigo com os mesmos valores, **THEN** perdas e recuperação idênticas.
12. **[Play]** Nível 0: Victor quebra o chefe pelo menos uma vez em cada luta vitoriosa e descreve a quebra como recompensa do parry; ele percebe quando a própria guarda está para quebrar (barra piscando) em ≥ 1 situação.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Inimigos executam o jogador quebrado? (hoje não) | game-designer | VS (elites) |
| Recuperação de postura mais lenta com vida baixa? | systems-designer | Playtest do Nível 0 |
| Itens ou técnicas que restauram postura. | GDD da Árvore (29) / Consumíveis | VS |
