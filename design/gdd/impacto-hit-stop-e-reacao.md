# Impacto: hit-stop e reação ao golpe

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "Cada ataque e cada feitiço tem animação, compromisso e consequência"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; o peso do golpe se sente no congelamento local, na reação proporcional e no tremor curto; super armor por níveis dá aos chefes presença sem anular a leitura)

## Summary

A consequência física de um acerto. É o estágio 6 do pipeline do Dano (15): decide o **hit-stop** (congelamento local de atacante e alvo pela velocidade local do Controlador 4), a **reação** do alvo pelo **nível de impacto** do golpe contra o **super armor** dele (leve, média, pesada; ou só um tranco aditivo), a reação `aparado` do atacante num parry, o tremor de câmera, a vibração do controle e os pedidos de VFX e áudio por material. Câmera lenta global só no golpe que mata um chefe. Genérico por ator.

> **Quick reference** — Layer: `Feature` · Priority: `MVP` · Key deps: `Frame data (5); Dano (15); Controlador de animação (4)`

## Overview

O Impacto é o que faz um golpe parecer um golpe. Ele recebe do Dano (15), no estágio 6 do pipeline, o pacote de acerto e o resultado dos estágios anteriores (defesa, dano, postura) e decide cinco coisas no mesmo passo:

1. **Hit-stop.** Atacante e alvo congelam por alguns centésimos de segundo, pela **velocidade local** do Controlador de animação (4). O mundo continua: só os dois envolvidos param. A duração cresce com o nível de impacto, e o parry tem o hit-stop mais longo.
2. **Reação.** O alvo reage conforme o **nível de impacto** do golpe (0 a 3, da ficha) comparado ao **nível de super armor** dele (da janela `super_armor` da ação atual, Frame data 5, ou do arquétipo, Atributos 58). Se o impacto supera o super armor, o Frame data recebe um pedido forçado de reação (leve, média ou pesada, na direção do golpe). Se não supera, o alvo só toca um **tranco aditivo** por cima da ação, sem interromper.
3. **Reações especiais.** Parry: o atacante toca `aparado`. Bloqueio: o defensor toca `bloqueio_impacto` (Defesa 13). Execução: o alvo toca `executado`. Morte: o Dano (15) substitui a reação pelo pedido Morte.
4. **Câmera e controle.** Pede tremor à Câmera (2) e vibração pela fila de apresentação (`IPresentationQueue.RequestRumble`, ADR-015), que chega ao Input (1), proporcionais ao nível, só quando o jogador está envolvido.
5. **Efeitos.** Pede ao VFX (10) o efeito de impacto pelo material atingido (carne, metal, madeira, osso) e ao Áudio (52) o som correspondente, com variantes para ponto fraco, bloqueio, parry e imune.

O hit-stop é **local**, nunca global: congelar o mundo inteiro a cada golpe estragaria o combate em grupo. A única câmera lenta global é o **golpe final num chefe**, um pedido de lentidão ao Bootstrap (59) que marca o momento da vitória.

## Player Fantasy

O golpe encosta e o tempo segura por um instante: a lâmina parada na carne, o inimigo dobrando. Um fraco dá um tranco curto; um forte faz o soldado recuar dois passos; o golpe de ombro joga o goblin no chão. O chefe, de super armor, nem recua com um fraco, só treme. Mas um forte no momento certo, ou um parry, faz até o chefe cambalear.

O momento de referência: o último golpe no chefe do Nível 0. O hit-stop é mais longo, o mundo desacelera por meio segundo, a câmera treme, e o chefe cai. Victor solta o controle por um segundo.

Serve o **Pilar 2 (Golpe com peso)**: "Cada ataque e cada feitiço tem animação, compromisso e consequência."

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Combat/damage/health com apoio de art e technical-artist:
- *game-designer:* quatro níveis de impacto bem distintos; super armor como número comparável, não como imunidade total.
- *art-director:* reações legíveis de longe e na direção do golpe; tremor curto, nunca escondendo o telégrafo seguinte (art bible); flash de parry com o valor mais alto da cena.
- *technical-artist:* efeitos por material escolhidos pelo VFX (10) a partir do pacote; hit-stop pela velocidade local, nunca pela escala de tempo global.
- *ux-designer:* tremor e vibração com escala nas Configurações (53), indo a zero.
- *Tensões decididas (delegadas a Igris):* (1) **Hit-stop só local**, resolvendo a pergunta aberta do Bootstrap (59); lentidão global só no golpe final de chefe. (2) **Empurrão (knockback) por código no MVP: não** (nota PR-SCOPE); o recuo vem do root motion do clipe de reação. A API de empurrão da Locomoção (3) fica pronta para o VS. (3) **Sem "tech" no MVP** (sair da reação com esquiva), respondendo à pergunta aberta da Defesa (13): a reação pesada é uma punição completa.

### Core Rules

1. **Estágio 6.** Recebe pacote + resultado (defesa, dano final, postura, morte prevista). Roda sempre que o estágio é alcançado (não roda em `invencivel`).
2. **Níveis de impacto.** 0 = nenhum (só tranco), 1 = leve, 2 = médio, 3 = pesado. O golpe traz `nivel_impacto` na ficha (Ataque 12).
3. **Nível efetivo.** F1: o nível do golpe, ajustado pela situação (parry, execução).
4. **Super armor.** O nível de super armor do alvo no passo é o **maior** entre a janela `super_armor` da ação atual (Frame data 5) e `nivel_super_armor_base` (Atributos 58). Fora de janela e sem base: 0.
5. **Reação ou tranco.** Se `nivel_efetivo > super_armor`: pedido forçado de reação ao Frame data (5): `reacao_leve`, `reacao_media` ou `reacao_pesada` (nível 1, 2, 3), na direção do golpe (F4). Senão: tranco aditivo na camada de reação do Controlador (4), com intensidade pelo nível; a ação do alvo continua.
6. **Fichas das reações** (Frame data 5; valores do MVP):

   | Ação | Duração | Cancelamento de defesa | Notas |
   |---|---|---|---|
   | `reacao_leve_<dir>` | 28 | [20, 28] | recuo pelo clipe ~0,2 m |
   | `reacao_media_<dir>` | 40 | [32, 40] | recuo ~0,6 m |
   | `reacao_pesada` (derrubada) | 70 | [62, 70] | cai e levanta; invencibilidade [40, 62] ao levantar |
   | `aparado` | 36 | [28, 36] | atacante aparado (Defesa 13) |
   | `executado` | trecho restante após o contato | — | sincronizada com a `execucao` (Ataque 12) |

   `reacao_leve` de 28 quadros é o valor usado no exemplo de combo antecipado garantido do Frame data (F4 do 5: vantagem +6).
7. **Reações especiais.** Resultado `parry`: o **atacante** recebe `aparado` (sempre, se o super armor dele for < 3; chefes com super armor 3 tocam um tranco forte em vez de `aparado`, mas ainda perdem postura, Postura 16). Resultado `bloqueio`: o defensor toca `bloqueio_impacto` (Defesa 13), não uma reação. Execução: o alvo recebe `executado`. Demais golpes em alvo quebrado (Postura 16): só tranco (a quebra vence reações).
8. **Morte.** Se o acerto vai matar (Dano 15 informa), o Impacto ainda faz hit-stop, tremor e efeitos, mas não pede reação (o 15 pede Morte).
9. **Hit-stop.** Pede ao Controlador (4) velocidade local `vel_hitstop` para atacante e alvo, com duração F2 em tempo de jogo. Em acertos múltiplos do mesmo golpe no mesmo passo (giro em grupo), o atacante recebe **um** hit-stop com a maior duração entre os alvos, não a soma.
10. **Lentidão global.** Só quando o acerto mata um ator marcado `chefe` (21): pedido de lentidão ao Bootstrap (59) com `valor_lentidao_final` e `dur_lentidao_final`.
11. **Tremor e vibração.** Se o jogador é atacante ou alvo: pedido de tremor à Câmera (2) com amplitude F3 e pedido de vibração com a mesma intensidade normalizada. *(Emenda de 2026-12-25, aceite do ADR-015)* O pedido de vibração vai pela fila de apresentação (`IPresentationQueue.RequestRumble`, com o jogador como dono do relógio), e não direto ao Input: o despachante de apresentação entrega a intensidade do quadro ao Input (1), que é quem escreve no controle. O efeito para o jogador é o mesmo. Acertos entre inimigos (não existem no MVP) e acertos do jogador em alvos distantes sem trava usam metade da amplitude.
12. **Efeitos.** Pede ao VFX (10) o efeito `impacto.<material>.<variante>` no ponto de contato com a normal, e ao Áudio (52) o evento correspondente. Variantes: `normal`, `ponto_fraco`, `bloqueio`, `parry`, `imune`, `final`.
13. **Empurrão (VS).** O pacote pode trazer `empurrao` (vetor); no MVP é ignorado. A partir do VS, é aplicado pela Locomoção (3) (F5 do 3).
14. **Genérico por ator.** Mesmas regras; arquétipos diferem por super armor e fichas de reação.
15. **Sem estado estático.**

### States and Transitions

Sem estados próprios: as reações são ações do Frame data (5). Por ator, o Impacto mantém apenas o hit-stop pendente (duração restante, via Controlador 4).

### Interactions with Other Systems

| Sistema | Entra no 18 | Sai do 18 | Dono da interface |
|---|---|---|---|
| Dano (15) | Pacote + resultado (estágio 6) | — | 15 (contrato) |
| Frame data (5) | Janela `super_armor` do alvo | Pedidos forçados de reação; fichas das reações | 5 |
| Atributos (58) | `nivel_super_armor_base` | — | 58 |
| Controlador de animação (4) | — | Velocidade local (hit-stop); tranco aditivo | 4 |
| Câmera (2) | — | Pedido de tremor | 2 |
| Input (1) | — | Pedido de vibração, pela fila de apresentação (`RequestRumble`); o despachante entrega a intensidade ao Input *(Emenda de 2026-12-25, aceite do ADR-015)* | 1 |
| VFX (10), Áudio (52) | — | Pedidos por material e variante | 10, 52 |
| Bootstrap (59) | — | Pedido de lentidão (golpe final em chefe) | 59 |
| Defesa (13), Postura (16), Ataque (12) | Resultados (parry, bloqueio, quebra, execução) | `aparado`, `executado`, tranco na quebra | 18 |
| Locomoção (3) | — | Empurrão (VS) | 3 |

## Formulas

### F1. Nível efetivo e decisão de reação

The reacao formula is defined as:

```
nivel_efetivo = min(3, nivel_impacto_golpe + (parry ? 1 : 0))      (no parry, aplicado ao atacante)
super_armor   = max(janela_super_armor_do_alvo, nivel_super_armor_base_do_alvo)
reage         = nivel_efetivo > super_armor    (golpe comum apenas. No parry, a regra 7 prevalece e usa a armadura do atacante.)
```

**Example:** chefe com super armor base 1 recebe um fraco (impacto 1) → 1 > 1? não → **tranco**. Recebe um forte (impacto 2) → 2 > 1 → **reação média**. O chefe ataca com super armor 2 na janela e recebe um forte → **tranco**, o golpe do chefe continua. O jogador apara um forte do chefe (impacto 2 + 1 = 3) e o chefe tem super armor 2 → 3 > 2 → **aparado**.

### F2. Duração do hit-stop

The hitstop formula is defined as:

`dur = base_hitstop[nivel_efetivo] × (ponto_fraco ? 1,3 : 1) × (bloqueio ? 0,5 : 1) + (parry ? extra_parry : 0) + (mata ? extra_final : 0)`

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| base_hitstop[0..3] | — | s | — | 0,03 / 0,05 / 0,08 / 0,12 |
| extra_parry | — | s | 0–0,2 | Padrão 0,10 |
| extra_final | — | s | 0–0,2 | Padrão 0,08 |
| vel_hitstop | — | float | 0–0,2 | Velocidade local durante o hit-stop. Padrão 0,1 (GDD do 4, exemplo F1) |

**Output Range:** 0,015 a ~0,4 s. **Example:** forte (2) no ponto fraco → 0,08 × 1,3 = **0,104 s**. Parry de forte (efetivo 3) → 0,12 + 0,10 = **0,22 s**. Fraco bloqueado → 0,05 × 0,5 = **0,025 s**.

### F3. Amplitude do tremor

The tremor formula is defined as:

`amp = amp_nivel[nivel_efetivo] × (jogador_envolvido_de_perto ? 1 : 0,5)`; a Câmera aplica `min(amp, amp_max) × config_tremor` (F6 do 2, `amp_max` 0,6)

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| amp_nivel[0..3] | — | unidade de impulso da Câmera | — | 0 / 0,1 / 0,25 / 0,45 |
| dur_tremor | — | s | 0,1–0,3 | Padrão 0,15 (0,25 no golpe final) |

**Example:** jogador recebe um golpe pesado → 0,45 (abaixo do teto 0,6). Golpe final no chefe → 0,45 + o tremor do 21, limitado a 0,6.

### F4. Direção da reação

The direcao_reacao formula is defined as:

`setor = arred( ângulo(frente_alvo, direção_do_golpe_invertida) / 90° ) mod 4` → frente, direita, trás, esquerda; `reacao_pesada` não tem direção no MVP

**Example:** golpe vindo da esquerda do alvo → o alvo reage para a direita (`reacao_media_direita`, recuando para longe do golpe).

## Edge Cases

- **Se o mesmo golpe acerta 3 alvos no mesmo passo**: cada alvo tem o seu hit-stop; o atacante tem um só, o maior (regra 9).
- **Se um alvo recebe dois acertos no mesmo passo**: dois hit-stops pedidos → vale o menor valor de velocidade e a maior duração restante (regra de velocidade local do 4: vale o menor).
- **Se o alvo está em `reacao_pesada` (no chão) e é acertado**: na invencibilidade de levantar, nada; antes dela, só tranco (não reinicia a derrubada; evita prender no chão).
- **Se o alvo está em reação leve e recebe outra leve**: a reação reinicia (pedido forçado novo vence a ação atual de mesma prioridade). Combos garantidos dependem disso (F4 do 5).
- **Se o acerto é `imune`** (Dano 15): hit-stop e reação normais (a imunidade é do dano), efeito e som da variante `imune`.
- **Se o jogador mata um chefe durante uma pausa**: impossível (passo não roda).
- **Se a lentidão final se soma a outra lentidão**: o Bootstrap usa a menor (F1 do 59).
- **Se `config_tremor` é 0**: sem tremor; o resto do impacto igual.
- **Se o golpe tem `nivel_impacto` 0**: só tranco e efeitos; nunca reação.
- **Se o alvo em hit-stop está Livre** (o super armor absorveu a reação e ele não está em ação): a Locomoção (3) escala a velocidade livre, o Δroot e o empurrão pela velocidade local do ator, como em ação *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.
- **Se o atacante está em super armor e é aparado** com nível efetivo ≤ super armor: tranco; continua o golpe, mas perde a postura do parry (16).

## Dependencies

**Upstream:**
- *Obrigatória:* Dano (15) (contrato do estágio), Frame data (5), Controlador de animação (4).
- *Suave:* Atributos (58), Câmera (2), Input (1), VFX (10), Áudio (52), Bootstrap (59), Locomoção (3, VS).

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| Defesa (13), Postura (16), Ataque (12) | Obrigatória | `aparado`, `executado`, regra da quebra |
| IA (20), Chefes (21) | Obrigatória | Reações dos inimigos; super armor por arquétipo e fase |
| VFX (10), Áudio (52) | Obrigatória | Pedidos por material |

**Bidirecionalidade:** o índice lista para o 18: Frame data, Dano; devem entrar Controlador de animação e Atributos. Já citam o 18: 4, 5, 2, 10, 15, 13, 16, 3, 58, 59, 1. 20, 21 e 52 devem citar o 18.

## Tuning Knobs

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| base_hitstop[1..3] ★ | 0,05 / 0,08 / 0,12 s | 0,02–0,2 | Combate travado, ritmo lento | Golpe sem peso | F2 |
| extra_parry | 0,10 s | 0–0,2 | — | Parry sem destaque | F2 |
| vel_hitstop | 0,1 | 0–0,2 | Hit-stop imperceptível | — | Controlador (4) |
| Durações das reações | 28 / 40 / 70 | ±30% | Combos garantidos longos demais | Sem punição | F4 do 5 |
| amp_nivel[1..3] | 0,1 / 0,25 / 0,45 | ≤ amp_max | Tremor esconde o telégrafo | Sem ênfase | F3; Câmera (2) |
| valor / dur lentidão final | 0,3 / 0,6 s | 0,1–0,6 / 0,3–1,5 | Perde o ritmo | Vitória sem marco | Bootstrap (59) |
| Super armor por arquétipo | comum 0, chefe 1 (base) | 0–3 | Chefe inabalável | Chefe sem presença | F1; GDDs 20, 21 |

## Visual/Audio Requirements

- Efeitos de impacto por material (carne, metal, madeira, osso) e variantes (normal, ponto fraco em amarelo-quente com forma, bloqueio, parry em branco-frio, imune, final), classe Impacto do VFX (10). Sangue conforme o grau de macabro explícito da art bible, sem borrar a silhueta.
- Sons por material e variante (Áudio 52); o som do parry é o mais agudo e limpo.
- **Clipes do MVP:** `reacao_leve` e `reacao_media` em 4 direções, `reacao_pesada`, `aparado`, `executado`, para o jogador, o inimigo comum e o chefe (o chefe pode ter só a média e o aparado no MVP).

## Game Feel

- **Hit-stop curto e crescente:** 50, 80, 120 ms. O golpe pesa sem travar o combate.
- **O parry congela mais (220 ms):** o momento de maior recompensa tem o maior destaque.
- **Super armor legível:** o chefe treme com o fraco e cambaleia com o forte; o jogador aprende qual golpe abre o chefe.
- **Vitória marcada:** lentidão de 0,6 s só no golpe final do chefe.
- *Playtest do Nível 0:* base_hitstop, durações das reações e super armor do chefe primeiro.

## UI Requirements

Nenhuma interface. **Debug (56):** no log de acertos, nível efetivo, super armor, reação escolhida e duração do hit-stop.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Velocidade local, camada aditiva | Controlador de animação (4) | Regras 5, 9 | Designed (2026-12-24) |
| Super armor por janela, prioridade das reações, F4 de combo | Frame data (5) | Regras 4–6 | Designed (2026-12-24); tabela de níveis definida aqui |
| Estágio 6, morte | Dano (15) | Regras 1, 8 | Designed (2026-12-24) |
| Tremor, `amp_max` | Câmera (2) | F3 | Designed (2026-12-24) |
| Lentidão global | Bootstrap (59) | Regra 10 | Designed (2026-12-24); responde a pergunta aberta: hit-stop é local |
| `aparado`, `bloqueio_impacto` | Defesa (13) | Regra 7 | Designed (2026-12-24); "tech" não existe no MVP |
| Quebra e execução | Postura (16), Ataque (12) | Regra 7 | Designed (2026-12-24) |
| Super armor base | Atributos (58) | Regra 4 | Designed (2026-12-24) |
| Empurrão | Locomoção (3) | Regra 13 | Designed (2026-12-24); usado a partir do VS |
| Efeitos por material | VFX (10) | Regra 12 | Designed (2026-12-24) |
| Super armor e reações dos inimigos | IA (20), Chefes (21) | Tuning | Designed (2026-12-24) |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = PlayMode com atores de teste; **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** chefe com super armor base 1, **WHEN** recebe um fraco (impacto 1), **THEN** tranco e nenhuma reação. **WHEN** recebe um forte (2), **THEN** `reacao_media`.
2. **[Auto]** (F1) **GIVEN** um inimigo atacando com janela super armor 2, **WHEN** recebe um forte, **THEN** tranco e a ação continua.
3. **[Auto]** (regra 7) **GIVEN** parry de um forte (efetivo 3) contra um atacante com super armor 2, **THEN** o atacante toca `aparado`. **GIVEN** super armor 3, **THEN** tranco. Repetir com fraco aparado (efetivo 2) e super armor 2, esperando `aparado`.
4. **[Auto]** (F2) **GIVEN** um forte no ponto fraco, **THEN** hit-stop de 0,104 s ± 1 passo em atacante e alvo; os demais atores continuam se movendo.
5. **[Auto]** (regra 9) **GIVEN** um giro acertando 3 alvos, **THEN** o atacante recebe um único hit-stop com a maior duração.
6. **[Auto]** (regra 10) **GIVEN** o acerto final num chefe, **THEN** o Bootstrap recebe lentidão 0,3 por 0,6 s. **GIVEN** a morte de um inimigo comum, **THEN** nenhum pedido de lentidão.
7. **[Auto]** (F4) **GIVEN** um golpe vindo da esquerda do alvo, **THEN** a reação é para a direita.
8. **[Auto]** (regra 8) **GIVEN** um acerto que mata, **THEN** hit-stop e efeitos acontecem e nenhum pedido de reação é feito.
9. **[Auto]** (Edge Cases) **GIVEN** um alvo em `reacao_pesada` antes da invencibilidade, **WHEN** acertado, **THEN** só tranco; a derrubada não reinicia.
10. **[Auto]** (Frame data F4) **GIVEN** contato no 12, velocidades iguais e reação leve de 28 com defesa em 20, **THEN** ligação em 16 acerta no 26 antes da defesa em 32. Ligação em 26 encontra no 36 a invencibilidade da esquiva iniciada em 32.
11. **[Auto]** (regra 12) **GIVEN** um acerto em metal no ponto fraco, **THEN** o VFX recebe `impacto.metal.ponto_fraco` no ponto de contato com a normal.
12. **[Auto]** (F3) **GIVEN** `config_tremor` 0, **THEN** a Câmera não treme e o resto do impacto acontece.
13. **[Play]** Nível 0: Victor descreve o golpe como "pesado" e identifica, sem explicação, que o forte faz o chefe cambalear e o fraco não.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Empurrão por código (knockback) para golpes de área e chefes. | Impacto + Locomoção | VS |
| "Tech" (sair da reação com esquiva). Hoje não. | game-designer | Playtest do Nível 0 |
| Reação pesada com direção (cair para frente ou para trás). | animation-specialist | VS |
| Desmembramento (macabro explícito) ligado ao impacto pesado? | art-director | VS |
