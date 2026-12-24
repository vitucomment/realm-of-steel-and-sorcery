# Ataque corpo a corpo

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "A fluidez vem de cancelamentos desenhados. A build amplifica a consequência, nunca apaga o compromisso"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; sequências fraco/forte por arma no estilo do conceito; técnicas de arma com dono único (12), resolvendo a nota do CD-SYSTEMS; todo golpe é uma ação com ficha)

## Summary

Os golpes de arma. Cada arma traz um **conjunto de golpes**: uma árvore de sequências fraco/forte (ex.: fraco-fraco-forte solta uma técnica), golpes especiais de contexto (em corrida, depois de esquiva) e **técnicas** nos slots, com recarga. Cada golpe é uma ação com ficha no Frame data (5); este sistema decide **qual** ação um pedido "fraco" ou "forte" vira e detecta o contato com **hitboxes varridas** entre quadros, emitindo o pacote de acerto ao Dano (15). Dono único das técnicas de arma (as magias são da Magia 22). Genérico por ator.

> **Quick reference** — Layer: `Feature` · Priority: `MVP` · Key deps: `Frame data (5); Dano (15); Equipamento (36); Controlador de animação (4); Locomoção (3); Banco de dados (6)`

## Overview

O Ataque corpo a corpo é o que dá forma aos golpes. A arma equipada (Equipamento 36) aponta para um **conjunto de golpes** no Banco de dados (6). O conjunto é uma pequena árvore: a partir do estado Livre, "fraco" inicia a sequência de fracos e "forte" inicia o golpe forte; dentro de uma sequência, cada nó diz o que "fraco" e "forte" fazem em seguida. É assim que nasce o estilo do conceito: fraco-fraco-fraco é um combo, fraco-fraco-forte termina numa **técnica** de arma.

O Input (1) e a IA (20) pedem só categorias: "fraco", "forte", "slot 1". O Ataque traduz a categoria na ação concreta pelo nó atual da sequência e entrega ao Frame data (5) como pedido. O Frame data continua sendo o juiz: a ligação só sai se a janela `cancelamento_combo` da ação atual estiver aberta (ou o ator estiver Livre). Quando a sequência é interrompida (o golpe termina sem ligação, o ator é atingido, esquiva), ela volta ao início.

Durante a janela `golpe` da ação, o Ataque liga as **hitboxes** da arma (volumes presos aos ossos da arma ou do corpo) e as **varre** do quadro anterior ao atual, para que um golpe rápido nunca atravesse o alvo sem acertar. Encostar numa **hurtbox** de outro ator gera um pacote de acerto (Dano 15) com o multiplicador do golpe, o dano de postura, o nível de impacto e as flags da ficha. Cada ativação da janela tem um `golpe_id`, e cada alvo só é acertado uma vez por golpe.

Além dos combos, há **golpes de contexto** (fraco em corrida vira investida; fraco logo depois de uma esquiva vira contra-golpe de esquiva) e **técnicas** nos slots 1–4: golpes especiais de arma com **recarga** em segundos de tempo de jogo, sem stamina e sem mana. No MVP, o guerreiro tem uma técnica.

## Player Fantasy

O guerreiro tem um repertório que se aprende com a mão. Os três fracos fluem; o forte no fim da sequência sai com uma técnica que ele **escolheu** soltar, e o inimigo voa. Errar o ritmo custa: um forte fora de hora deixa o guerreiro aberto por meio segundo. Nada sai sozinho e nada atravessa o inimigo sem acertar.

O momento de referência: Victor faz fraco, fraco e, no último quadro da janela, forte. O guerreiro gira no corte giratório, acerta os três goblins em volta e o hit-stop congela o golpe por um instante. Ele sabe que foi ele.

Serve o **Pilar 2 (Golpe com peso)**: "A fluidez vem de cancelamentos desenhados. A build amplifica a consequência, nunca apaga o compromisso."

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Combat/damage/health mais Animation:
- *game-designer:* árvore curta e legível por arma (máx. 4 golpes por sequência); toda técnica é uma escolha com custo (recarga ou compromisso longo). O forte fora de sequência é a ferramenta de punição, lenta e pesada.
- *systems-designer:* combos garantidos medidos pela F4 do Frame data; as metas de dano vêm da F2 do Dano (15).
- *ai-programmer:* a IA pede as mesmas categorias; o conjunto de golpes do inimigo é dado, e a IA escolhe por alcance e janela.
- *art-director:* preparação legível em todo golpe (art bible 1.2 B: a pose de preparação é o telégrafo); técnicas com pose de assinatura.
- *technical-artist:* hitboxes como cápsulas nos ossos da arma; ponto de contato e normal no pacote para o VFX (10) escolher o efeito por material.
- *gameplay-programmer:* varredura por passo com subpassos quando o deslocamento angular é grande (F2); nada de colisão por física de Rigidbody.
- *Tensões decididas (delegadas a Igris):* (1) **Dono das técnicas de arma = 12** (nota CD-SYSTEMS): técnicas por sequência e por slot são deste sistema; a Magia (22) é dona das magias, que usam os mesmos slots. (2) **Recarga em vez de recurso** para técnicas do guerreiro. (3) **Golpe acerta vários alvos** se a hitbox encostar em vários (sem limite artificial no MVP).

### Core Rules

1. **Conjunto de golpes.** Definição `golpes.<arma>` no Banco (6): nós de sequência, golpes de contexto, técnica de slot padrão e conjunto desarmado da classe. A arma equipada (36) aponta para um conjunto; sem arma, vale o desarmado.
2. **Nós de sequência.** Cada nó é uma ação (`acao.*`, com ficha no Frame data 5) e duas saídas: `prox_fraco` e `prox_forte` (ou nenhuma). A raiz tem `fraco` → primeiro fraco e `forte` → forte de abertura. Máximo de 4 golpes por sequência.
3. **Tradução de pedido.** Ao receber uma categoria (`fraco`, `forte`, `slot_n`) de um ator, o Ataque escolhe a ação (F1) e a entrega ao buffer do Frame data (5) como pedido voluntário com a ação concreta. O Frame data aceita ou não (cancelamento de combo ou Livre). Para um chefe, a categoria pode trazer `acao_prevista` do padrão (21). Nesse caso substituir a escolha de F1 pela ação declarada somente se pertencer ao conjunto e à fase, com ligação válida desde o nó atual. Revalidar no aceite. Rejeição ou expiração encerra o padrão sem substituição automática.
4. **Avanço e reinício da sequência.** O nó atual avança quando o Frame data **aceita** uma ação da sequência. A sequência reinicia (volta à raiz) quando: a ação termina sem ligação (ator volta a Livre); o ator entra em Reagindo, Quebrado ou Morto; uma ação fora da sequência é aceita (esquiva, defesa).
5. **Golpes de contexto.** Têm prioridade sobre a raiz quando a condição vale no momento do pedido:
   - `fraco` com Locomoção em corrida (regime Livre com `correndo` e velocidade ≥ 80% de `vel_corrida`) → **investida**;
   - `fraco` até `janela_pos_esquiva` quadros depois do fim da invencibilidade de uma esquiva → **contra-golpe de esquiva** (aceito na janela de cancelamento da esquiva, ficha do 13);
   - `forte` com o alvo em postura quebrada a até `alcance_execucao` → **execução** (ação longa com invencibilidade; dano com `mult_quebra`, Dano 15). No aceite, reservar exclusivamente o alvo e manter a quebra e seu bônus até resolver o primeiro contato [40, 44]. Só esse alvo recebe o golpe. Após o dano, encerrar a quebra e sincronizar a reação com o trecho restante (18). Se o executor for interrompido, o alvo morrer ou a janela fechar sem contato, liberar a reserva sem dano adicional e concluir a quebra se já expirou.
6. **Técnicas.** Uma técnica é uma ação com ficha e **recarga** (segundos de tempo de jogo, F3). Fontes: o último nó de uma sequência (ex.: fraco-fraco-forte → corte giratório) e os slots 1–4 (técnicas equipadas). A técnica por sequência não tem recarga (o custo é o compromisso da sequência); a de slot tem. Pedido de slot em recarga é descartado aqui (não chega ao 5) e o HUD (50) mostra o tempo restante.
7. **Hitboxes.** Cada ação de golpe lista volumes (cápsula ou esfera) presos a ossos da arma ou do corpo, com o intervalo da janela `golpe` em que ficam ativos. Fora da janela, inexistentes.
8. **Hurtboxes.** Cada ator de combate tem hurtboxes (cápsulas nos ossos principais: tronco, cabeça, membros) e, nos chefes, hurtboxes marcadas `ponto_fraco` (Chefes 21), que podem ser ligadas e desligadas por fase.
9. **Varredura.** A cada passo com janela `golpe` ativa, cada hitbox é varrida da pose do passo anterior para a atual, com subpassos (F2). Hitboxes que já estavam ativas no passo anterior varrem; as que acabaram de ligar testam só a pose atual. Na primeira avaliação, o intervalo de janela é avaliado como `(anterior, atual]` (regra 15 do 5).
10. **Pacote de acerto.** Ao encostar numa hurtbox de um ator de outra facção, emite ao Dano (15) o pacote: `golpe_id` (atribuído quando a janela abre), `mult_golpe`, `dano_postura_golpe`, `nivel_impacto`, `tipo_dano` e flags da ficha, ponto de contato, normal, material da hurtbox, `parte_atingida` (`ponto_fraco` se a hurtbox for marcada; vale a melhor parte se houver várias no mesmo passo).
11. **Um golpe por alvo.** Cada alvo é acertado no máximo uma vez por `golpe_id`. Golpes com várias janelas `golpe` na mesma ação (ex.: giro duplo) têm um `golpe_id` por janela.
12. **Ordem no passo.** A varredura roda depois da Locomoção (posições atualizadas) e antes do pipeline do Dano (regra 15 do 5).
13. **Genérico por ator.** Jogador e inimigos usam o mesmo sistema; o inimigo pede categorias pela IA (20) e o seu conjunto vem do arquétipo ou da arma equipada.
14. **Conteúdo do guerreiro no MVP.** Espada de uma mão (`golpes.espada`):

    | Nó | Ação | Duração (quadros) | Golpe | Ligações | mult_golpe | Postura | Impacto |
    |---|---|---|---|---|---|---|---|
    | raiz → fraco | `fraco_1` | 34 | [10, 13] | fraco → `fraco_2`; forte → `forte_a` | 1,0 | 10 | 1 |
    | `fraco_1` → fraco | `fraco_2` | 34 | [10, 13] | fraco → `fraco_3`; forte → `corte_giratorio` | 1,0 | 10 | 1 |
    | `fraco_2` → fraco | `fraco_3` | 44 | [14, 18] | — | 1,3 | 18 | 2 |
    | raiz → forte | `forte` | 52 | [22, 26] | — | 1,8 | 30 | 2 |
    | `fraco_1` → forte | `forte_a` (estocada) | 46 | [18, 21] | — | 1,6 | 25 | 2 |
    | `fraco_2` → forte | `corte_giratorio` (técnica) | 60 | [20, 30] | — | 1,4 (área) | 20 | 2 |
    | contexto | `investida` | 40 | [12, 18] | — | 1,4 | 20 | 2 |
    | contexto | `contra_esquiva` | 30 | [8, 11] | fraco → `fraco_2` | 1,2 | 12 | 1 |
    | contexto | `execucao` | 90 | [40, 44] | — | 3,0 | 0 | 3 |
    | slot 1 | `golpe_de_ombro` (técnica) | 40 | [12, 16] | — | 0,6 | 45 | 2 |

    Janelas de cancelamento seguem os exemplos do Frame data (5): `fraco_1` combo [16, 26], defesa [20, 34]; `forte` defesa [32, 52]. Recarga do `golpe_de_ombro`: 8 s. Valores provisórios até o Nível 0.

15. **Sem estado estático.** Componente por ator; nada estático.

### States and Transitions

Por ator, o Ataque guarda o **nó atual** da sequência (raiz ou um nó) e a recarga de cada técnica de slot.

| Estado da sequência | Entra quando | Sai para | Gatilho |
|---|---|---|---|
| Raiz | Nascimento; reinício (regra 4) | Nó N | Ação da sequência aceita |
| Nó N | Ação do nó aceita | Nó N+1 | Ligação aceita na janela de combo |
| Nó N | — | Raiz | Fim sem ligação; reação; quebra; morte; ação de fora da sequência |

### Interactions with Other Systems

| Sistema | Entra no 12 | Sai do 12 | Dono da interface |
|---|---|---|---|
| Input (1), IA (20) | Categorias `fraco`, `forte`, `slot_n` | — | 1 (gesto → categoria) |
| Frame data (5) | Aceite de ação; janela `golpe`; fase do ator | Pedido com ação concreta | 5 (buffer e juiz) |
| Equipamento (36) | Arma equipada → conjunto de golpes | — | 36 avisa; 12 troca o conjunto |
| Controlador de animação (4) | Posição lógica dos ossos de combate, pela trilha pré-assada da ação (`ICombatSkeleton`, ADR-002), para hitboxes e hurtboxes | — | 4 |
| Locomoção (3) | Regime e velocidade (golpe em corrida) | — | 3 |
| Dano (15) | — | Pacotes de acerto | 15 (formato) |
| Defesa (13) | Fim da invencibilidade da esquiva (contra-golpe) | — | 13 |
| Postura (16) | Alvo em postura quebrada (execução) | — | 16 |
| Chefes (21) | Hurtboxes `ponto_fraco` por fase | — | 21 |
| Banco de dados (6) | `golpes.<arma>`, fichas `acao.*` | — | 6 (formato); 12 (campos de golpe) |
| HUD (50) | — | Recarga das técnicas de slot | 12 |
| Debug (56) | — | Hitboxes e hurtboxes desenhadas | 56 |

## Formulas

### F1. Escolha da ação para um pedido

The acao_escolhida formula is defined as:

```
se contexto válido (regra 5) para a categoria: ação de contexto
senão se nó atual ≠ raiz e nó.prox_<categoria> existe: nó.prox_<categoria>
senão: raiz.<categoria>
slot_n: técnica do slot n, se não estiver em recarga; senão nenhuma
```

**Example:** nó atual `fraco_2`, pedido `forte` → `corte_giratorio`. Nó atual `fraco_3` (sem saídas), pedido `fraco` → raiz → `fraco_1` (o Frame data só aceita quando `fraco_3` permitir cancelar ou terminar).

### F2. Subpassos da varredura

The subpassos formula is defined as:

`n_sub = clamp( ceil( max_d / (raio_hitbox × fator_sub) ), 1, n_sub_max )`, com `max_d` = maior deslocamento de uma ponta da hitbox entre o passo anterior e o atual

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| max_d | — | m | — | Deslocamento da ponta da cápsula no passo |
| raio_hitbox | — | m | 0,03–0,5 | Raio da cápsula |
| fator_sub | — | float | 0,5–2 | Padrão 1,0 |
| n_sub_max | — | inteiro | 1–16 | Padrão 8 |

**Output Range:** 1 a 8. **Example:** ponta da espada percorre 0,9 m num passo (giro rápido), raio 0,08 → ceil(0,9/0,08) = 12 → limitado a **8** subpassos. A 30 fps, o deslocamento dobra e o limite garante custo previsível.

### F3. Recarga de técnica

The recarga formula is defined as:

`pronta_em = t_jogo_uso + recarga_base × (1 − redução_recarga)`, com `redução_recarga` dos Atributos (58, chave futura; 0 no MVP), limitada a 0,5

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| t_jogo_uso | — | s (tempo de jogo) | — | Quando a técnica foi **aceita** pelo Frame data |
| recarga_base | — | s | 2–60 | Da definição da técnica. `golpe_de_ombro`: 8 |

**Output Range:** ≥ 50% da base. **Example:** `golpe_de_ombro` aceito em t = 30 s → pronto em **38 s**. Pausa e Derrota não contam (tempo de jogo).

### F4. Alcance efetivo de um golpe (ferramenta para a IA e o balanceamento)

The alcance formula is defined as:

`alcance = deslocamento_root_até_fim_golpe + comprimento_hitbox_max_a_partir_do_centro`

**Example:** `fraco_1`: root motion 0,4 m até o quadro 13 + espada 1,1 m a partir do centro do ator → **1,5 m**. `investida`: 2,2 + 1,1 = **3,3 m**. A IA (20) usa esse valor para escolher golpes; ele é calculado pela ferramenta da ficha, não à mão.

## Edge Cases

- **Se a hitbox encosta em duas hurtboxes do mesmo alvo no mesmo passo** (tronco e ponto fraco): um pacote, com `parte_atingida = ponto_fraco` (regra 10).
- **Se a hitbox atravessa o alvo entre dois passos** (queda para 20 fps): a varredura com subpassos (F2) encontra o contato.
- **Se o alvo esquiva com invencibilidade**: o pacote é emitido e o Dano (15) encerra no estágio 1. O `golpe_id` fica marcado para aquele alvo: o mesmo golpe não acerta depois que a invencibilidade acaba. (Decisão: uma esquiva bem feita "gasta" o golpe, como o jogador espera.)
- **Se o pedido `fraco` chega com o nó em `fraco_3`** e o 3 ainda não pode ser cancelado: o 5 guarda no buffer; quando a sequência termina, a raiz é usada (`fraco_1`).
- **Se um inimigo pede `slot_1` sem técnica**: nada acontece (descartado aqui).
- **Se a arma é trocada com recarga em curso**: a recarga pertence à técnica, não à arma; continua contando.
- **Se a execução é pedida e o alvo sai da postura quebrada antes do aceite**: no aceite, a condição é reavaliada; se falhar, vira o `forte` da raiz.
- **Se dois atores da mesma facção se cruzam com hitbox ativa**: sem acerto (facção, regra 10 e Dano 15).
- **Se a hitbox encosta no cenário**: sem pacote no MVP. (Faísca em parede é desejável: VS, evento ao VFX.)
- **Se o golpe acerta durante o hit-stop do atacante**: o hit-stop para as poses (velocidade local 0 no 4); a varredura não avança e não acerta mais ninguém até o hit-stop terminar.

## Dependencies

**Upstream:**
- *Obrigatória:* Frame data (5), Dano (15), Equipamento (36), Controlador de animação (4), Banco de dados (6), Locomoção (3).
- *Suave:* Defesa (13) (contra-golpe de esquiva), Postura (16) (execução), Chefes (21) (pontos fracos), Atributos (58) (redução de recarga, VS).

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| IA (20) | Obrigatória | Conjuntos de golpes dos inimigos; alcance (F4) |
| Defesa (13) | Obrigatória | Golpes a bloquear e aparar (flags) |
| Chefes (21) | Obrigatória | Mesmo sistema para os golpes do chefe |
| HUD (50) | Suave | Recarga das técnicas |
| Magia (22, VS) | Suave | Divide os slots com as técnicas |

**Bidirecionalidade:** o índice lista para o 12: Locomoção, Controlador, Frame data, Banco, Dano, Equipamento — todos citam o 12 ou o seu conteúdo. 13, 20 e 21 devem citar o 12.

## Tuning Knobs

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| Durações e janelas das fichas | regra 14 | — | Combate lento | Sem compromisso | Frame data (5) |
| mult_golpe por nó | regra 14 | 0,5–3 | Um golpe domina | Golpe inútil | Dano (15) |
| Postura por golpe | regra 14 | 5–60 | Quebra rápida demais | Postura irrelevante | Postura (16) |
| recarga `golpe_de_ombro` | 8 s | 4–20 | Técnica esquecida | Repetição sem escolha | F3 |
| janela_pos_esquiva | 12 quadros | 6–20 | Contra-golpe sem leitura | Inalcançável | Regra 5 |
| alcance_execucao | 2,0 m | 1,2–3,0 | Execução de longe | Difícil executar | Regra 5 |
| fator_sub / n_sub_max | 1,0 / 8 | 0,5–2 / 4–16 | Custo | Atravessar alvos | F2 |

## Visual/Audio Requirements

Clipes do MVP (pedido ao `/asset-spec` do 4): os 10 golpes da regra 14, com preparação legível (art bible 1.2 B) e pose de assinatura nas técnicas. Rastro da lâmina (VFX 10, classe Ação) durante a janela `golpe`. Som de corte no ar (evento de quadro no clipe) separado do som de impacto (18). As hitboxes ficam invisíveis em jogo (só no Debug).

## Game Feel

- **Ritmo de três batidas** no combo fraco (34-34-44 quadros), com o terceiro mais pesado.
- **Forte é punição**: lento (52), poderoso (1,8×), com janela de defesa tardia (32): usado fora de hora, custa.
- **A técnica no fim da sequência é escolha**: o jogador decide no segundo fraco se vai para o giro.
- **Nada atravessa**: subpassos garantem o acerto em quedas de quadro.
- *Playtest do Nível 0:* ajustar primeiro janelas de combo, mult do forte e recarga do golpe de ombro.

## UI Requirements

O HUD (50) mostra o slot da técnica com o tempo de recarga (ícone que preenche). Sem indicação de combo na tela (a leitura é pelo corpo). **Debug (56):** hitboxes, hurtboxes, nó atual da sequência e `golpe_id`s.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Buffer, janelas, aceite, ordem do passo, F4 de combo | Frame data (5) | Regras 3, 4, 9, 12 | Designed (2026-12-24); fichas do 5 usadas como exemplo agora são conteúdo do 12 |
| Pacote de acerto, metas de golpes para matar | Dano (15) | Regra 10; tabela da regra 14 | Designed (2026-12-24) |
| Arma → conjunto de golpes | Equipamento (36) | Regra 1 | Designed (2026-12-24) |
| Corrida | Locomoção (3) | Regra 5 | Designed (2026-12-24) |
| Gesto → categoria | Input (1) | Regra 3 | Designed (2026-12-24) |
| Dono da "skill ativa" | Índice (nota CD-SYSTEMS) | Tensão (1) | Resolvido: técnicas de arma = 12; magias = 22 |
| Esquiva e janela de contra-golpe | Defesa (13) | Regra 5 | Designed (2026-12-24); cancelamento [19, 31] da esquiva |
| Pontos fracos por fase | Chefes (21) | Regra 8 | Designed (2026-12-24) |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = PlayMode com ator e alvo de teste, passo fixo; **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** nó `fraco_2`, **WHEN** pedido `forte`, **THEN** o Frame data recebe `corte_giratorio`. **GIVEN** raiz, **WHEN** `forte`, **THEN** `forte`.
2. **[Auto]** (regra 4) **GIVEN** `fraco_1` terminando sem ligação, **THEN** o nó volta à raiz e o próximo `fraco` é `fraco_1`.
3. **[Auto]** (regra 4) **GIVEN** nó `fraco_2`, **WHEN** o ator recebe uma reação, **THEN** o nó volta à raiz.
4. **[Auto]** (regra 5) **GIVEN** o jogador correndo a 5,8 m/s, **WHEN** `fraco`, **THEN** `investida`. **GIVEN** a 3 m/s, **THEN** `fraco_1`.
5. **[Auto]** (regra 6, F3) **GIVEN** `golpe_de_ombro` aceito em t = 30 s, **WHEN** `slot_1` em t = 35 s, **THEN** o pedido é descartado; **WHEN** em t = 38 s, **THEN** aceito.
6. **[Auto]** (regra 9, F2) **GIVEN** um alvo fino (raio 0,1 m) e um golpe que passa por ele entre dois passos a 20 fps, **THEN** o acerto é detectado.
7. **[Auto]** (regra 11) **GIVEN** a hitbox encostando no mesmo alvo por 4 passos, **THEN** exatamente um pacote. **GIVEN** uma ação com duas janelas `golpe`, **THEN** até dois pacotes por alvo.
8. **[Auto]** (regra 10) **GIVEN** contato simultâneo com tronco e ponto fraco, **THEN** um pacote com `parte_atingida = ponto_fraco`.
9. **[Auto]** **GIVEN** `corte_giratorio` com três alvos dentro do arco, **THEN** três pacotes com o mesmo `golpe_id`.
10. **[Auto]** (Edge Cases) **GIVEN** o alvo invencível no contato, **WHEN** a invencibilidade termina com a hitbox ainda ativa, **THEN** nenhum novo pacote para aquele alvo.
11. **[Auto]** (regra 13) **GIVEN** um inimigo de teste com o conjunto `golpes.espada` e os mesmos pedidos do jogador, **THEN** a mesma sequência de ações e os mesmos pacotes.
12. **[Auto]** (Dano F2) **GIVEN** o conteúdo da regra 14 e o inimigo comum do MVP, **THEN** o comum cai com 4–6 golpes fracos do guerreiro inicial.
13. **[Auto]** (desempenho) **GIVEN** 10 atores com hitbox ativa e 20 hurtboxes, **THEN** varredura ≤ 0,5 ms por passo.
14. **[Play]** Nível 0: Victor executa fraco-fraco-forte (corte giratório) e fraco-forte (estocada) por escolha, sem saída acidental, em 9 de 10 tentativas depois de 5 minutos de prática.
15. **[Auto]** **GIVEN** 5 quadros restantes de quebra, **WHEN** execução aceita a 2 m e contato no quadro 40, **THEN** aplicar o bônus de quebra uma vez e liberar a reserva. Sem contato até o fim de 44, liberar sem dano.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Forte carregado (segurar) para armas pesadas? Atrasa o forte (F3 do Input). | game-designer | Arma pesada (VS) |
| Faísca e recuo ao bater em parede. | Ataque + VFX (10) | VS |
| Quantas técnicas de slot o guerreiro tem no 1A e como se ganham (árvore 29, mestres). | GDD da Árvore (29) | VS |
| Sequências diferentes por arma (espada, machado, lança) no 1A. | game-designer + animation-specialist | VS |
