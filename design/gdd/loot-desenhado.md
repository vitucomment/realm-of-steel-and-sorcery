# Loot desenhado ("o que veste deixa cair")

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 1 (O mundo é a fonte do poder) e anti-pilar "sem loot aleatório nem afixos"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; drop determinístico do que o inimigo veste; chefe deixa a lista fixa; nada de sorteio de item; sem repetição de drops de inimigos comuns, o que serve o anti-pilar "sem grind")

## Summary

Decide o que cai quando um inimigo morre e como o jogador pega. Regra central: **só cai o que o inimigo estava vestindo**, de forma determinística. O chefe deixa a sua lista fixa (no MVP, a espada e a couraça do Capitão). O inimigo comum deixa uma peça que veste **só se o jogador ainda não a tem** (sem duplicatas, sem farm). O item cai no chão como o próprio objeto, e o jogador pega com "E" ou **pega e equipa** segurando "E". No MVP, este sistema também cuida da coleta mínima (a Interação e coleta, 27, chega no VS).

> **Quick reference** — Layer: `Feature` · Priority: `MVP` · Key deps: `IA de inimigos (20); Equipamento modular (36); Inventário (35); Dano (15)`

## Overview

O Loot desenhado é a lei do conceito transformada em regra: "o que o NPC veste é o que ele deixa cair". Não existe tabela de sorteio de itens nem item gerado. Quando o Dano (15) publica "ator morreu", o Loot lê o **equipamento atual** do inimigo (Equipamento 36) e a definição dele e decide o drop:

- **Chefe:** cai a lista `drop_fixo` da definição (itens que ele vestia, desenhados à mão), sempre, todos.
- **Inimigo comum:** cai **uma** peça do que ele vestia, escolhida pela ordem de prioridade do arquétipo, **apenas se o jogador ainda não possui nenhuma instância daquela definição** (Inventário 35). Se já tem tudo o que aquele inimigo vestia, não cai nada de equipamento. Assim, o primeiro soldado de couro deixa a espada curta e o segundo deixa o gibão quando a espada já foi coletada; o décimo não deixa nada. O mundo não vira fazenda de itens (anti-pilar "sem grind").

O item cai como o **objeto real** no chão, perto do corpo, com um brilho discreto e o nome flutuando quando o jogador chega perto. Perto do item, aparece o prompt: **[E] Pegar** e **[segurar E] Pegar e equipar** (Input 1). Pegar adiciona ao Inventário (35) com a **origem** (o inimigo que o vestia). Pegar e equipar adiciona e pede a troca ao Equipamento (36). Só a aplicação da troca exibe no HUD (50) "Equipado: Couraça do Capitão". É metade da hipótese central do MVP: pegar e vestir o drop do chefe.

## Player Fantasy

O jogador tira do inimigo o que viu nele. A espada que o Capitão girava está no chão, e é aquela espada, com o mesmo brasão. Segurar E e ver o guerreiro já empunhando é o fim da luta.

O jogador também confia no mundo: nada de "matar 40 soldados para o item cair". Se ele viu um soldado de cota, matar aquele soldado dá a cota, se ele ainda não a tiver.

Serve o **Pilar 1 (O mundo é a fonte do poder)**: "alguns chefes e inimigos únicos dão equipamento". E o anti-pilar: "NÃO tem loot aleatório nem afixos: cada item é desenhado à mão e é uma conquista com identidade".

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Economy/loot:
- *economy-designer:* fonte de itens determinística e finita: cada definição comum cai no máximo uma vez por tentativa no MVP, enquanto mantida no chão ou no inventário; não há fluxo infinito para balancear. Materiais e moeda (VS) terão fontes próprias.
- *game-designer:* o drop é legível pela roupa do inimigo (Visual Identity Anchor: a silhueta conta a força).
- *ux-designer:* prompt único com dois gestos (toque e segurar), item mais próximo no centro da tela; nada de janela de saque.
- *art-director:* o item no chão é a malha real; o realce não usa âmbar (reservado às fontes de poder) nem as cores do combate: brilho neutro claro que pulsa; lendários usam a própria emissão.
- *Tensões decididas (delegadas a Igris):* (1) **Comum só dropa o que o jogador não tem** (sem duplicatas). (2) **Item no chão não some** enquanto a cena existir (no MVP, até a arena recarregar). (3) **Pegar e equipar no meio da luta é permitido**; a troca segue a regra do 36 (adiada se o jogador estiver em ação).

### Core Rules

1. **Gatilho.** Ao receber "ator morreu" (Dano 15) de um ator com equipamento ou `drop_fixo`, o Loot calcula o drop (F1) no mesmo passo, a partir do **equipamento atual** do ator (Equipamento 36) no momento da morte.
2. **Chefe.** Cai cada item de `drop_fixo` da definição do chefe (21). O `drop_fixo` só pode conter itens que o chefe veste em algum momento (validação no build) ou itens únicos ligados à sua história (alma, troféu, VS).
3. **Comum.** Dos itens que o inimigo vestia, na ordem `prioridade_drop` do arquétipo (padrão: arma, peito, calças, botas, luvas, elmo), cai o **primeiro** cuja definição o jogador **não possui** (nenhuma instância no Inventário 35, equipada ou não, nem já caída no chão não pega). No máximo um item por inimigo comum. Nenhum → nada cai.
4. **Itens que nunca caem.** Itens com a marca `nao_dropavel` (ex.: o elmo descartado do Capitão na fase 2, peças "inimigas" sem versão para o jogador) são ignorados.
5. **Objeto no chão.** Cada drop vira um **objeto de coleta** com a malha do item, posto no chão perto do corpo (espalhados em até `raio_drop`, sem atravessar paredes), com realce neutro e nome visível a até `dist_nome`.
6. **Coleta (MVP).** A até `alcance_coleta` do jogador e dentro do `cone_coleta` à frente (ou o mais próximo, se nenhum no cone), o item alvo mostra o prompt. Gestos (Input 1): `interagir` (toque E) → **pegar**; `pegar_e_equipar` (segurar E) → **pegar e equipar**.
7. **Pegar.** `Inventário.adicionar(definição, 1, origem = ator que vestia)`; o objeto some; aviso no HUD (50) "Pegou: …".
8. **Pegar e equipar.** Pegar (regra 7) e pedir `Equipamento.equipar(jogador, instância)` se o item for equipável. Livre aplica no mesmo passo. Em guarda a troca pode esperar Livre. O HUD só confirma “Equipado” mediante “equipamento mudou” para aquela instância no jogador. Se a troca for imediata, consolidar os avisos em “Equipado”. Se ficar pendente, mostrar apenas “Pegou” até a confirmação. Morte, substituição ou invalidação do pedido cancelam a confirmação correspondente.
9. **Sem ação de pegar em combate pesado.** Pegar não é uma ação com animação no MVP (instantâneo); o gesto só é aceito com o jogador Livre ou em guarda (Frame data 5), para não virar cancelamento.
10. **Persistência do drop.** O objeto fica no chão até ser pego ou a cena ser descarregada. No VS, drops não pegos de chefes viram estado do mundo (8) e reaparecem; drops de comuns se perdem ao sair da zona.
11. **Itens de chefe são únicos.** Itens de `drop_fixo` de chefe têm a marca `unico` (Inventário 35).
12. **Genérico.** A mesma regra vale para qualquer humano; criaturas (VS) deixam partes/troféus por `drop_fixo` (materiais), nunca sorteio.
13. **Sem estado estático.**

### States and Transitions

Objeto de coleta: **No chão** → (jogador no alcance) **Em foco** (prompt) → **Pego** (some) | **Descartado** (cena descarregada). Em foco volta a No chão se o jogador se afasta.

### Interactions with Other Systems

| Sistema | Entra no 37 | Sai do 37 | Dono da interface |
|---|---|---|---|
| Dano (15) | "Ator morreu" | — | 15 |
| Equipamento (36) | `equipamento_atual` do morto | `equipar` (pegar e equipar) | 36 |
| Inventário (35) | Posse por definição | `adicionar` com origem | 35 |
| IA (20), Chefes (21) | Arquétipo (`prioridade_drop`), `drop_fixo` | — | 20/21 (dados); 37 (campos de drop) |
| Input (1) | Gestos `interagir`, `pegar_e_equipar` | — | 1 |
| Frame data (5) | Estado Livre/guarda | — | 5 |
| HUD (50) | — | Prompt e avisos | 50 desenha |
| Banco de dados (6) | Definições, marcas `nao_dropavel`, `unico` | — | 6 |
| Áudio (52), VFX (10) | — | Som de pegar; realce | 52, 10 |

## Formulas

### F1. Drop de um inimigo

The drop formula is defined as:

```
se ator.chefe:  drop = { i ∈ drop_fixo }
senão:          drop = primeiro i em ordenar(equipamento_atual, prioridade_drop)
                       tal que ¬nao_dropavel(i) ∧ posse_jogador(def(i)) = 0 ∧ ¬no_chao(def(i))
                       (ou ∅)
```

**Example:** primeiro soldado de couro morre vestindo espada curta e gibão; o jogador tem só a espada inicial → cai a **espada curta**. O segundo soldado → a espada curta já foi pega → cai o **gibão**. O terceiro → **nada**. O Capitão → **espada longa do capitão + couraça do capitão**.

### F2. Item em foco

The foco_coleta formula is defined as:

`foco = argmin_i dist(i)` entre os itens a até `alcance_coleta` e dentro de `cone_coleta`; se nenhum no cone, o mais próximo a até `alcance_coleta × 0,6`

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| alcance_coleta | — | m | 1–3 | Padrão 2,0 |
| cone_coleta | — | graus | 60–180 | Padrão 120 |

**Example:** espada a 1,2 m à frente e couraça a 0,9 m atrás → foco na **espada** (no cone). Virando, foco na couraça.

### F3. Limite de drops comuns por tentativa do MVP (ferramenta)

The drops_max formula is defined as:

`drops_comuns ≤ |definições distintas vestidas por inimigos comuns|` enquanto cada item gerado permanecer no chão ou no inventário. O limite reinicia ao recarregar a arena. Não vale para uma campanha com descarte ou perda dos drops ao sair da zona.

**Example (MVP):** o soldado de couro veste 2 definições → no máximo **2** drops de comuns na arena, por mais soldados que morram.

## Edge Cases

- **Se dois inimigos do mesmo tipo morrem no mesmo passo**: resolvidos em ordem (Dano 15, regra 9); o primeiro deixa a espada (marcada "no chão"), o segundo, o gibão.
- **Se o jogador pega e depois descarta** (VS): a posse volta a 0; o próximo inimigo pode deixar de novo. (No MVP não há descarte.)
- **Se o item cairia dentro de uma parede ou fora do NavMesh**: reposicionado no ponto válido mais próximo do corpo.
- **Se o jogador segura E sobre um item não equipável**: só pega.
- **Se o jogador segura E durante um golpe**: o gesto não é aceito (regra 9); nada acontece até ele estar Livre.
- **Se o chefe morre no mesmo passo que o jogador**: Derrota (Dano 15); o drop não acontece (a arena recarrega).
- **Se a definição de um item do `drop_fixo` não existe**: erro de build (validação do Banco 6).
- **Se o jogador já possui o item do chefe** (revanche, 1B): o `drop_fixo` da revanche é outro (definição própria), nunca duplicata.
- **Se vários itens se sobrepõem no chão**: `raio_drop` espalha; F2 escolhe o mais próximo no cone.

## Dependencies

**Upstream:**
- *Obrigatória:* IA de inimigos (20), Equipamento modular (36), Inventário (35), Dano (15).
- *Suave:* Chefes (21), Input (1), Frame data (5), Banco de dados (6), HUD (50).

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| HUD (50) | Obrigatória | Prompt e avisos |
| Interação e coleta (27, VS) | Obrigatória | Assume a coleta genérica, reaproveitando a regra 6 |
| Estado do mundo (8, VS) | Suave | Drops de chefe não pegos |

**Bidirecionalidade:** o índice lista para o 37: IA, Equipamento; devem entrar Inventário e Dano. Já citam o 37: 1, 15, 21, 35, 36. 27 e 50 devem citar o 37.

## Tuning Knobs

| Knob | Padrão | Faixa | Efeito | Interage com |
|---|---|---|---|---|
| alcance_coleta | 2,0 m | 1–3 | Facilidade de pegar | F2 |
| cone_coleta | 120° | 60–180 | Precisão do foco | F2 |
| raio_drop | 1,0 m | 0,5–2 | Itens espalhados | Regra 5 |
| dist_nome | 6 m | 3–12 | Ler o drop de longe | Regra 5 |
| prioridade_drop (padrão) | arma, peito, calças, botas, luvas, elmo | — | O que cai primeiro | F1 |

Sem números de economia: a fonte é finita por design (F3).

## Visual/Audio Requirements

O item no chão é a malha do item (36) com realce neutro claro pulsante (nunca âmbar, vermelho, branco-frio ou amarelo-quente; art bible 4.2); lendários (VS) usam a própria emissão. Nome em pergaminho sobre ferro (art bible UI) a até 6 m. Som de pegar por camada de material (Áudio 52). Sem animação de pegar no MVP.

## Game Feel

- **Pegar é imediato** e sem menu.
- **Pegar e equipar** num gesto: a conquista vira silhueta no primeiro passo Livre.
- **Confiança:** o que se vê no inimigo é o que se ganha; nada de sorte.

## UI Requirements

Prompt contextual "[E] Pegar · [segurar E] Pegar e equipar" com o nome do item e o ícone do botão do esquema ativo (Input 1); avisos curtos "Pegou" e "Equipado" (HUD 50). Comparação rápida (seta para cima/baixo do atributo principal) ao focar uma arma ou armadura.

> 📌 **UX Flag — Loot**: incluir o prompt de coleta e os avisos no `/ux-design` do HUD do MVP.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| "Ator morreu", ordem no passo | Dano (15) | Regras 1; Edge Cases | Designed (2026-12-24) |
| `equipamento_atual`, troca adiada | Equipamento (36) | Regras 1, 8 | Designed (2026-12-24) |
| Origem, `unico`, posse | Inventário (35) | Regras 3, 7, 11 | Designed (2026-12-24) |
| `drop_fixo`, elmo descartado | Chefes (21) | Regras 2, 4 | Designed (2026-12-24) |
| Arquétipo do soldado | IA (20) | Regra 3; F1 | Designed (2026-12-24) |
| Gestos de coleta | Input (1) | Regra 6 | Designed (2026-12-24) |
| Sem loot aleatório; o que veste deixa cair | Game concept | Toda a regra | Aprovado |
| Coleta genérica | Interação e coleta (27) | Downstream | VS, não escrito |

## Acceptance Criteria

**[Auto]** = PlayMode com inimigos e jogador de teste; **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** o jogador só com a espada inicial, **WHEN** o primeiro soldado de couro morre, **THEN** cai a espada curta; o segundo, o gibão; o terceiro, nada.
2. **[Auto]** (F1) **GIVEN** o Capitão morto, **THEN** caem a espada longa e a couraça do capitão, e não o elmo.
3. **[Auto]** (regra 7) **WHEN** o jogador toca E sobre a couraça, **THEN** ela entra no inventário com origem `chefe.capitao_arena` e marca `unico`, e o objeto some.
4. **[Auto]** (regra 8) **WHEN** o jogador segura E sobre a couraça estando Livre, **THEN** no mesmo passo ela está equipada (malha do peito trocada) e o HUD recebe "Equipado".
5. **[Auto]** (regra 9) **GIVEN** o jogador no meio de um golpe, **WHEN** segura E, **THEN** nada acontece.
6. **[Auto]** (F2) **GIVEN** um item a 1,2 m à frente e outro a 0,9 m atrás, **THEN** o foco é o da frente.
7. **[Auto]** (Edge Cases) **GIVEN** dois soldados morrendo no mesmo passo, **THEN** caem a espada e o gibão (um de cada), não duas espadas.
8. **[Build]** **GIVEN** um `drop_fixo` com definição inexistente, **THEN** erro de build.
9. **[Play]** Nível 0: Victor derrota o Capitão, segura E sobre a couraça e a espada sem instrução e comenta a mudança de silhueta.
10. **[Auto]** **GIVEN** coleta em guarda com troca pendente, **THEN** aparece “Pegou”. Ao voltar a Livre, “Equipado” aparece uma vez para a instância aplicada. Repetir com morte ou substituição antes de Livre e verificar zero confirmações para o pedido cancelado.
11. **[Auto, VS]** **GIVEN** espada comum no chão, **WHEN** o jogador sai da zona sem coletar e volta, **THEN** outro soldado pode soltar a mesma definição.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Materiais e partes de criaturas (troféus, almas) como drop. | GDD da Forja (38) | VS |
| Animação curta de pegar (agachar) fora de combate. | animation-specialist | VS |
| Drops de chefe não pegos persistem no mundo. | GDD do Estado do mundo (8) | VS |
