# IA de inimigos, navegação, percepção e arquétipos reutilizáveis

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "O inimigo também se compromete e telegrafa (leitura justa)"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; a IA usa o mesmo corpo, os mesmos golpes e as mesmas regras do jogador, reage com tempo humano e nunca lê o botão, só a animação; arquétipos reutilizáveis servem as válvulas do Pilar 3)

## Summary

O cérebro dos inimigos. Cada inimigo percebe o jogador (visão e audição), escolhe um estado (ocioso, aproximar, guarda, atacar, defender, recuar) e produz exatamente o que o jogador produz: **intenção de movimento** para a Locomoção (3) e **pedidos de ação** por categoria para o Ataque (12) e a Defesa (13). Não toca animação, não aplica dano e não tem regras próprias de combate. Reage ao que **vê** (a ação do jogador começando), com um tempo de reação humano, nunca ao botão. Navega por NavMesh só para achar o caminho. Os inimigos são definidos por **arquétipos** em dados (valores, golpes, pesos de decisão), reutilizáveis entre criaturas. MVP: máquina de estados simples e o inimigo comum; o coordenador de agressão entra no 1A.

> **Quick reference** — Layer: `Feature` · Priority: `MVP` · Key deps: `Locomoção (3); Controlador de animação (4); Frame data (5); Ataque (12); Defesa (13)`

## Overview

A IA de inimigos é o adversário do outro lado do mesmo tabuleiro. Ela não tem atalhos: o inimigo tem o mesmo corpo (Locomoção 3, Controlador 4), as mesmas fichas e o mesmo juiz (Frame data 5), os mesmos golpes (Ataque 12) e as mesmas defesas (Defesa 13) que o jogador. Tudo o que a IA faz é **pedir**: "quero andar para cá", "quero um fraco", "quero aparar". Se o Frame data não aceita, o inimigo não faz. É isso que torna a leitura justa: o inimigo se compromete e telegrafa porque está preso às mesmas regras.

Cada inimigo roda uma **máquina de estados** curta:
- **Ocioso** até perceber o jogador (visão em cone com linha de visão, ou audição de combate perto);
- **Aproximar** pelo caminho do NavMesh até a distância de combate;
- **Guarda** circulando o jogador em guarda lateral (Locomoção 3), esperando a hora de atacar;
- **Atacar** quando o jogador está no alcance de um golpe e o intervalo entre ataques passou, escolhendo o golpe por pesos;
- **Defender** quando vê o jogador começar um golpe ao alcance, com uma chance e um tempo de reação do arquétipo;
- **Recuar** quando a própria postura está baixa, para recuperá-la.

Reagindo, Quebrado e Morto não são decisões da IA: vêm do Frame data, e a IA só espera.

A **percepção** só usa o que um humano veria: posição, linha de visão e a **fase da ação** do jogador (preparação visível). A IA não lê o input. O **tempo de reação** (padrão 0,25 s) atrasa toda resposta defensiva, para que o jogador sempre possa enganar o inimigo com o ritmo.

Os **arquétipos** (`arquetipo.<nome>` no Banco 6) juntam: atributos base (vida, dano, postura, resistências, super armor, nos Atributos 58), equipamento inicial (36), conjunto de golpes (12), pesos de decisão (agressividade, chance de defender, preferência entre bloqueio, parry e esquiva), percepção e distâncias. Um arquétipo é reutilizável: "soldado de escudo" vale para humanos e para mortos-vivos armados, mudando só malha e equipamento. É a ferramenta das válvulas do Pilar 3 (resistências, super armor, contramágica inimiga no VS).

## Player Fantasy

O soldado parece alguém que sabe lutar. Ele espera, circula, mede a distância. Quando ataca, se compromete, e o jogador vê vir. Quando o jogador ataca, às vezes ele bloqueia, às vezes apara, mas não sempre, e nunca antes de o golpe começar. Se o jogador finge (aproxima, para, ataca depois), o soldado pode morder a isca. Se a guarda dele está quase quebrada, ele recua para respirar.

O momento de referência: Victor circula o soldado, o soldado entra com o forte, Victor esquiva e responde com o contra-golpe; no segundo encontro, Victor espera o soldado errar o parry e o pune na recuperação. O soldado é previsível o bastante para ser lido e variado o bastante para não ser decorado.

Serve o **Pilar 2 (Golpe com peso)**: "O inimigo também se compromete e telegrafa (leitura justa)."

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha AI/pathfinding/behavior:
- *game-designer:* comportamento legível acima de inteligente. Estados poucos e visíveis; pesos em dados para dar personalidade a cada arquétipo.
- *ai-programmer:* máquina de estados hierárquica simples no MVP (sem árvore de comportamento); decisão a 10 Hz, não por quadro; NavMesh só para o caminho, nunca para mover o corpo (o NavMeshAgent não controla a posição); aleatoriedade com semente por ator para os testes serem determinísticos.
- *systems-designer:* agressividade como intervalo entre ataques; chance de defender por tipo de golpe do jogador; tempo de reação mínimo travado.
- *Tensões decididas (delegadas a Igris):* (1) **A IA nunca lê o input**: reage ao início visível da ação (fase de preparação) depois do tempo de reação. (2) **Sem coordenador de agressão no MVP** (nota PR-SCOPE): o MVP tem um inimigo comum por vez; o coordenador (quem ataca no grupo) entra no 1A com regra de fichas. (3) **Aleatoriedade com semente**: a IA usa pesos, mas a sequência é reproduzível com a mesma semente (testes, replays de bug).

### Core Rules

1. **Mesmas saídas que o jogador.** A IA produz só: intenção de movimento `(direção, intensidade, correndo)` para a Locomoção (3), alvo de guarda, e pedidos por categoria (`fraco`, `forte`, `slot_n`, `parry`, `bloqueio`, `fim_bloqueio`, `esquiva`) para o Ataque (12) e a Defesa (13), que viram pedidos ao Frame data (5). Nos padrões do 21, anexar à categoria ofensiva o ID `acao_prevista` escolhido pelo padrão. Aguardar aceite do 12/5 antes de avançar o índice.
2. **Ciclo de decisão.** A decisão roda a `taxa_decisao` (10 Hz) por inimigo, em tempo de jogo, com fase escalonada entre inimigos (não todos no mesmo quadro). Entre decisões, a última intenção continua valendo.
3. **Percepção.**
   - **Visão:** jogador a até `raio_visao` e dentro de `cone_visao`, com linha de visão (raio contra o cenário) → percebido.
   - **Audição:** acerto, golpe ou corrida do jogador a até `raio_audicao` → percebido, mesmo sem visão.
   - **Memória:** sem perceber por `t_memoria`, volta a Ocioso (no MVP, a arena é fechada: depois de perceber, não esquece).
4. **Leitura do jogador.** A IA consulta o Frame data (5) sobre a ação **pública** do jogador: categoria, fase (preparação, ativa, recuperação), quadros até o golpe, velocidade de reprodução observada, instante da amostra e flags. Ela vê o estado `t_reacao` atrasado: decide sobre o que o jogador fazia `t_reacao` segundos atrás (buffer de observação). Nunca consulta o Input (1).
5. **Estados e transições.** Ver tabela em States and Transitions. Reagindo, Quebrado e Morto (do Frame data) suspendem a decisão.
6. **Aproximar.** Pede ao NavMesh um caminho até um ponto a `dist_combate` do jogador; segue o caminho produzindo intenção na direção do próximo canto (intensidade 1, `correndo` se a distância > `dist_correr`). Recalcula o caminho a cada `t_recalculo` ou quando o jogador se move mais que `delta_recalculo`.
7. **Guarda.** A `dist_combate` ± `folga_dist`, define o jogador como alvo de guarda (Locomoção 3) e circula: intenção lateral, trocando de lado a cada `t_troca_lado` (sorteado em faixa), ajustando a distância para dentro da faixa.
8. **Atacar.** Se o jogador está dentro do alcance de algum golpe disponível (F4 do Ataque 12) e `t_desde_ultimo_ataque ≥ intervalo_ataque` (F1), escolhe o golpe por pesos (F2) e pede a categoria. Pode encadear o próximo nó da sequência com `chance_continuar_combo` em cada ligação.
9. **Defender.** Se a leitura atrasada (regra 4) mostra o jogador em **preparação** de um golpe e o jogador está a até alcance + `folga_defesa`, a IA rola `chance_defesa` (F3). Sucesso: escolhe a resposta por pesos (`peso_bloqueio`, `peso_parry`, `peso_esquiva`), respeitando o golpe: imbloqueável → só esquiva. Parry é pedido mirando a janela: quando os quadros estimados até o contato ≤ `alvo_parry_quadros` (com erro sorteado ± `erro_parry_quadros`). Sortear uma vez por execução observada. Agendar o pedido no passo de simulação indicado por F3, mesmo entre decisões de 10 Hz. Descartar se o defensor entrar em reação, quebra ou morte.
10. **Recuar.** Se `postura atual < limiar_recuo × postura_max`, recua (intenção para longe, em guarda) até a postura voltar acima de `limiar_retorno` ou o jogador encostar; não ataca enquanto recua, mas defende.
11. **Punição.** Se a leitura mostra o jogador em **recuperação** de um golpe e ao alcance, o intervalo de ataque é ignorado uma vez (`punir`), para que errar perto do inimigo tenha custo.
12. **Arquétipos.** Definição `arquetipo.<nome>`: referência a `atributos.<arquetipo>` (58), `equipamento_inicial` (36), conjunto de golpes (12), pesos e tempos desta regra, percepção, `faccao` (15). Valores do **inimigo comum do MVP** (`arquetipo.soldado_couro`):

    | Campo | Valor | Fonte / meta |
    |---|---|---|
    | vida_max / defesa_fisica / postura_max | 100 / 4 / 60 | Dano F2 (6 fracos); Postura F3 |
    | dano_fisico | 28 | Jogador aguenta ~5 golpes (Dano F2) |
    | super armor base | 0 | Impacto (18) |
    | Equipamento | espada curta, gibão de couro | Equipamento (36) |
    | Golpes | `fraco_1` → `fraco_2`; `forte` (fichas próprias, mais lentas que as do jogador: +6 quadros de preparação) | Ataque (12) |
    | intervalo_ataque | 1,8–3,0 s | F1 |
    | chance_defesa | 0,35 | F3 |
    | pesos bloqueio / parry / esquiva | 0,6 / 0,15 / 0,25 | Regra 9 |
    | t_reacao | 0,25 s | Regra 4 |
    | raio_visao / cone / audição | 15 m / 120° / 8 m | Regra 3 |
    | dist_combate | 2,5 m | Regra 7 |

13. **Navegação.** NavMesh da arena no MVP (assado no Editor). O componente de caminho só calcula o caminho; a posição é sempre da Locomoção (3). A partir do 1A, NavMesh por zona (nota TD B4).
14. **Aleatoriedade.** Cada inimigo tem um gerador com semente (ID do ator + semente da cena). Mesma semente, mesmas escolhas, dados os mesmos estímulos.
15. **Genérico.** Nada nesta IA é específico de humanos: criaturas usam o mesmo sistema com outros arquétipos e conjuntos de golpes. Chefes (21) estendem com fases e padrões.
16. **Sem estado estático.**

### States and Transitions

| Estado | Entra quando | Sai para | Gatilho | Saída produzida |
|---|---|---|---|---|
| **Ocioso** | Nascimento; perdeu o jogador (VS) | Aproximar | Percebeu (regra 3) | Intenção zero (ou patrulha, VS) |
| **Aproximar** | Percebeu; jogador fora de `dist_combate + folga` | Guarda | Dentro da faixa | Intenção pelo caminho |
| **Guarda** | Na faixa de distância | Atacar; Defender; Recuar; Aproximar | Regras 8, 9, 10; jogador se afastou | Intenção lateral, alvo de guarda |
| **Atacar** | Regra 8 ou 11 | Guarda | Fim da ação (Frame data Livre) | Pedidos de golpe |
| **Defender** | Regra 9 | Guarda | Fim da defesa | Pedidos de defesa |
| **Recuar** | Regra 10 | Guarda | Postura recuperada | Intenção para longe, guarda |
| **Suspenso** | Frame data em Reagindo / Quebrado | Estado anterior → Guarda | Volta a Livre | Nada |
| **Morto** | Morte (15) | — | — | Nada |

### Interactions with Other Systems

| Sistema | Entra na IA | Sai da IA | Dono da interface |
|---|---|---|---|
| Frame data (5) | Ação pública do jogador (fase, quadros, flags); estado do próprio ator | — (pede pelo 12/13) | 5 (leitura pública) |
| Ataque (12) | Golpes disponíveis e alcance (F4); recargas | Pedidos `fraco`, `forte`, `slot_n` | 12 |
| Defesa (13) | — | Pedidos de defesa | 13 |
| Locomoção (3) | Posição, velocidade, regime | Intenção, alvo de guarda | 1 (formato da intenção) |
| Atributos (58), Postura (16) | Postura e vida próprias | — | 58 |
| Dano (15) | "Acerto resolvido" (aprender e reagir: foi aparado?) | — | 15 |
| Equipamento (36) | — | Equipamento inicial do arquétipo | 36 |
| Banco de dados (6) | `arquetipo.*` | — | 6; 20 (campos) |
| Chefes (21) | — | Base de estados reutilizada | 21 estende |
| Loot (37) | — | — (o 37 lê o 36 na morte) | — |
| Debug (56) | Congelar IA; criar | Estado atual, percepção, pesos | 56 |

## Formulas

### F1. Intervalo entre ataques

The intervalo_ataque formula is defined as:

`intervalo = sortear(int_min, int_max) × (1 − agressividade_extra)`, sorteado de novo após cada ataque; `punir` (regra 11) ignora uma vez

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| int_min, int_max | — | s | 0,5–6 | Do arquétipo. Comum: 1,8–3,0 |
| agressividade_extra | — | fração | 0–0,5 | Modificadores futuros (fase do chefe, Nêmesis). 0 no MVP |

**Example:** comum sorteia 2,4 s → ataca no máximo a cada 2,4 s + duração do golpe, se estiver no alcance.

### F2. Escolha do golpe

The escolha_golpe formula is defined as:

`P(golpe g) = peso_g × [g no alcance] × [g disponível] / Σ`; desempate determinístico pelo gerador com semente Se a soma for zero, não sortear nem emitir ataque. Voltar à guarda na faixa de combate ou aproximar fora dela.

**Example:** comum a 1,4 m: `fraco_1` (alcance 1,5, peso 0,7) e `forte` (alcance 1,8, peso 0,3) → 70% fraco, 30% forte. A 1,7 m: só o forte no alcance → 100% forte.

### F3. Defesa

The defesa_ia formula is defined as:

```
se velocidade_observada ≤ 0 ou contato estimado já passou, aguardar nova amostra antes de sortear
tenta = sortear() < chance_defesa × mult_tipo_golpe
resposta = sortear_por_pesos(bloqueio, parry, esquiva) com imbloqueavel ⇒ esquiva
restantes = quadros_da_amostra − 60 × idade_da_amostra_em_segundos_de_jogo × velocidade_observada
espera_em_segundos = max(0, restantes / velocidade_observada − alvo_parry_quadros + erro_sorteado) / 60
```

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| chance_defesa | — | fração | 0–1 | Comum 0,35 |
| mult_tipo_golpe | — | número | 0,5–1,5 | Forte do jogador 1,2 (mais visível), fraco 0,8 |
| alvo_parry_quadros | — | quadros | 2–8 | Padrão 5 (meio da janela [1, 10]) |
| erro_parry_quadros | — | quadros | 0–8 | Comum 4 (parry falha ~30% das tentativas) |

**Example:** forte de 22 quadros a 1× observado no início. Com amostra de 0,25 s, restam 7 quadros. A chance é 0,35 × 1,2 = 42%. Se escolher parry (15%), o erro uniforme inteiro em [−4,4] dá espera de 0 a 6 quadros. Se a decisão só chegar em 0,30 s usando a mesma amostra, restam 4. Usar a idade efetiva desde o registro observado. Com velocidade observada zero ou contato já passado, aguardar nova observação sem sortear. O pedido sai no primeiro passo em que a espera termina.

### F4. Custo da IA

The custo_ia formula is defined as:

`custo_quadro ≈ (n_inimigos / (60 / taxa_decisao)) × custo_decisao + n_inimigos × custo_intencao`; orçamento **≤ 1,0 ms** por quadro com 20 inimigos (incluindo raios de visão e caminhos).

**Example:** 20 inimigos a 10 Hz → ~3,3 decisões por quadro a 60 fps; caminho recalculado a cada 0,5 s escalonado.

## Edge Cases

- **Se o jogador sai do NavMesh** (encostado num ponto inalcançável): a IA vai ao ponto alcançável mais próximo e fica em guarda; não trava.
- **Se o jogador está atrás de uma parede, perto**: audição percebe; Aproximar contorna pelo caminho.
- **Se a IA está em Atacar e o jogador esquiva para fora do alcance**: o golpe continua (compromisso); a IA volta a Guarda depois.
- **Se a leitura atrasada mostra um golpe que já foi cancelado pelo jogador** (finta): a IA defende "à toa"; é a finta funcionando, intencional.
- **Se dois inimigos querem o mesmo ponto de guarda** (VS, grupos): no MVP não acontece; no 1A, o coordenador distribui ângulos.
- **Se o inimigo está em Recuar e encostado numa parede**: defende e, se o jogador encostar, volta a Guarda (pode atacar).
- **Se o jogador morre**: os inimigos voltam a Ocioso (a Derrota congela o mundo; a recarga recria tudo).
- **Se o pedido da IA é recusado pelo Frame data**: nada; a próxima decisão tenta de novo. A IA não "força".
- **Se o parry da IA acerta**: o jogador recebe `aparado` (Defesa 13), e a IA ganha `punir` (regra 11) para o passo seguinte.

## Dependencies

**Upstream:**
- *Obrigatória:* Locomoção (3), Controlador de animação (4), Frame data (5), Ataque (12), Defesa (13).
- *Suave:* Atributos (58), Postura (16), Dano (15), Equipamento (36), Banco de dados (6).

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| Chefes (21) | Obrigatória | Estados base, percepção, arquétipo |
| Loot (37) | Suave | Inimigo morto com equipamento |
| HUD (50) | Suave | Alvo travado (vida e postura) |
| Debug (56) | Suave | Congelar, painel |

**Bidirecionalidade:** o índice lista para o 20: Locomoção, Controlador, Frame data, Ataque, Defesa (+ Carregamento de zonas no 1A). Já citam o 20: 1, 3, 5, 12, 13, 15, 16, 18, 36, 56. 21 e 37 devem citar o 20.

## Tuning Knobs

| Knob | Padrão (comum) | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| t_reacao ★ | 0,25 s | 0,2–0,6 | IA lerda, sem ameaça | IA "lê a mente" (injusta) | Regra 4 |
| chance_defesa ★ | 0,35 | 0–0,8 | Frustração (tudo bloqueado) | Saco de pancada | F3 |
| intervalo_ataque | 1,8–3,0 s | 0,8–6 | Inimigo passivo | Pressão sem pausa | F1 |
| erro_parry_quadros | 4 | 0–8 | Parry inútil | Parry perfeito (injusto) | F3 |
| pesos dos golpes | 0,7 / 0,3 | — | — | — | F2 |
| limiar_recuo / retorno | 0,25 / 0,6 | — | Recua demais | Quebra sem reagir | Regra 10 |
| taxa_decisao | 10 Hz | 5–20 | Custo | IA lenta para trocar de estado | F4 |
| Valores do arquétipo | regra 12 | — | — | — | GDDs 15, 16, 58 |

**Mínimo travado:** `t_reacao` nunca abaixo de 0,2 s em nenhum arquétipo (validação do Banco 6), para que nenhuma IA reaja mais rápido que um humano atento.

## Visual/Audio Requirements

A IA não tem visual próprio. Requisito: todo golpe do inimigo tem preparação legível (mais longa que a do jogador, +6 quadros no comum) e sinal quando for imbloqueável ou aparável (Frame data 5, VFX 10). Grito de alerta ao perceber (evento ao Áudio 52), para o jogador saber que foi visto. **Clipes do comum no MVP:** locomoção e guarda (3), golpes (12), defesas (13), reações (18), quebra (16), morte.

## Game Feel

- **Justo:** o inimigo nunca responde ao botão, só à animação, e sempre com ≥ 0,2 s.
- **Legível:** estados visíveis (circular = vai esperar; aproximar correndo = vai atacar).
- **Variado sem ser caótico:** pesos e intervalos sorteados, mas no mesmo arquétipo o "jeito" é reconhecível.
- **Erro custa:** o jogador que erra perto é punido (regra 11).
- *Playtest do Nível 0:* t_reacao, chance_defesa e intervalo_ataque primeiro.

## UI Requirements

Nenhuma. **Debug (56):** estado atual sobre a cabeça, cone de visão, caminho, última leitura do jogador, intervalo de ataque restante e próximas escolhas sorteadas.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Intenção, guarda, posição | Locomoção (3), Input (1) | Regras 1, 6, 7 | Designed (2026-12-24) |
| Pedidos, leitura pública da ação | Frame data (5) | Regras 1, 4 | Designed (2026-12-24); "leitura pública" é requisito novo do 5 (já previsto na consulta "quadros até poder esquivar", critério 17) |
| Golpes e alcance | Ataque (12) | Regra 8; F2 | Designed (2026-12-24) |
| Defesas, janela de parry | Defesa (13) | Regra 9; F3 | Designed (2026-12-24) |
| Metas de dano e postura | Dano (15), Postura (16) | Regra 12 | Designed (2026-12-24) |
| Equipamento inicial | Equipamento (36) | Regra 12 | Designed (2026-12-24) |
| Coordenador de agressão, NavMesh por zona | Índice (notas PR-SCOPE, TD B4) | Tensão (2); regra 13 | Aprovado; coordenador no 1A |
| Fases e padrões | Chefes (21) | Regra 15 | Designed (2026-12-24) |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = PlayMode com semente fixa e jogador de teste roteirizado; **[Play]** = playtest.

1. **[Auto]** (regra 3) **GIVEN** jogador a 14 m dentro do cone e com linha de visão, **THEN** percebido na próxima decisão. **GIVEN** atrás de uma parede, a 14 m, **THEN** não percebido; a 7 m dando um golpe, **THEN** percebido (audição).
2. **[Auto]** (regra 4) **GIVEN** o jogador iniciando um forte no tempo T, **THEN** nenhum pedido defensivo da IA antes de T + 0,25 s.
3. **[Auto]** (regra 4) **GIVEN** o Input do jogador recebendo um aperto que o Frame data recusa (sem ação iniciada), **THEN** a IA não reage.
4. **[Auto]** (F2) **GIVEN** semente fixa e 1000 decisões de ataque a 1,4 m, **THEN** a proporção fraco/forte fica em 70/30 ± 3%. Com soma de pesos elegíveis zero e jogador na faixa de combate, exigir guarda e nenhum pedido de ataque.
5. **[Auto]** (F3) **GIVEN** golpe imbloqueável do jogador e defesa sorteada, **THEN** a resposta é sempre esquiva. Com forte de 22 quadros a 1×, amostra inicial de idade 0,30 s e erro zero, exigir 4 quadros restantes e pedido imediato se sorteado parry. Com idade 0,25 s, exigir pedido 2 quadros depois sem esperar nova decisão.
6. **[Auto]** (regra 10) **GIVEN** postura do inimigo abaixo de 25%, **THEN** entra em Recuar e não pede ataques até passar de 60%.
7. **[Auto]** (regra 11) **GIVEN** o jogador em recuperação a 1,4 m, **THEN** a IA ataca mesmo com o intervalo não cumprido (uma vez).
8. **[Auto]** (regra 14) **GIVEN** a mesma semente e o mesmo roteiro do jogador, **THEN** duas execuções produzem a mesma sequência de pedidos.
9. **[Auto]** (regra 1) **GIVEN** qualquer execução, **THEN** a IA nunca chama o Controlador (4), o Dano (15) ou move o Transform diretamente (verificação por interface/injeção).
10. **[Auto]** (regra 13) **GIVEN** o jogador num ponto fora do NavMesh, **THEN** a IA para no ponto alcançável mais próximo em guarda, sem erro.
11. **[Auto]** (F4) **GIVEN** 20 inimigos em Guarda e Atacar, **THEN** custo ≤ 1,0 ms por quadro.
12. **[Build]** **GIVEN** um arquétipo com `t_reacao` 0,1, **THEN** erro de validação.
13. **[Play]** Nível 0: Victor descreve o soldado como "justo" e "previsível o bastante"; em 10 lutas, vence pelo menos 7 sem usar o modo deus, e perde pelo menos 1 vez nas primeiras 3 (há ameaça).

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Coordenador de agressão (fichas de ataque em grupo). | ai-programmer | 1A |
| Patrulha e esquecimento fora da arena. | ai-programmer + level-designer | 1A |
| Árvore de comportamento ou máquina de estados hierárquica para criaturas complexas? | ai-programmer (ADR) | 1A |
| IA aprende com o jogador (Nêmesis lembra o golpe favorito). | GDD do Nêmesis (45) | Nível 1B |
