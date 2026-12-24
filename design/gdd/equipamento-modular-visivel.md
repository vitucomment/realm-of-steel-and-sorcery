# Equipamento modular visível

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 1 (O mundo é a fonte do poder) e Visual Identity Anchor: "toda força se lê pela silhueta antes da cor"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; "o que está equipado aparece no modelo" e "o que o NPC veste é o que ele deixa cair" viram regra para jogador e inimigos com o mesmo sistema)

## Summary

Veste os atores. Cada humano (jogador e inimigos) tem **espaços de equipamento** (arma, elmo, peito, luvas, calças, botas) e o que está num espaço **aparece no modelo 3D** na hora, sobre um corpo-base único com o esqueleto Humanoid do pipeline de animação, escondendo a região do corpo por baixo. Equipar aplica os modificadores da peça nos Atributos (58) e, no caso da arma, troca o conjunto de golpes (Ataque 12). Inimigos vestem itens reais do catálogo, e o Loot (37) lê o que vestem. MVP: arma e peito visíveis; os cinco espaços de armadura no VS.

> **Quick reference** — Layer: `Feature` · Priority: `MVP` · Key deps: `Controlador de animação (4); Banco de dados (6); Inventário (35); Atributos (58)`

## Overview

O Equipamento modular visível é o sistema que transforma conquistas em silhueta. A art bible define a regra (Seção 5.1): o que está equipado aparece no modelo, para o jogador e para todo humano do jogo. Este GDD transforma a regra em mecânica.

Cada ator humano tem um **corpo-base** (malha única, esqueleto Humanoid do pipeline de animação, linhas de corte fixas em pescoço, ombro, punho, cintura, joelho e tornozelo; art bible 8.A) e seis **espaços**: arma, elmo, peito, luvas, calças e botas. Cada item equipável tem, na sua definição, o espaço que ocupa, a malha (ou o prefab, para armas), a **máscara de região** do corpo que ele esconde e a lista de **modificadores** que aplica nos Atributos (58). A arma também traz o seu **conjunto de golpes** (definido pelo Ataque 12) e as hitboxes.

Equipar uma peça faz quatro coisas no mesmo passo em que é permitido:
1. troca a malha visível do espaço, com os ossos ligados ao esqueleto do ator;
2. esconde a região do corpo-base coberta pela peça;
3. tira os modificadores da peça anterior e aplica os da nova (fonte = instância da peça);
4. se for arma, informa o Ataque (12) do novo conjunto de golpes.

O jogador equipa pelo Inventário (35) ou pelo gesto "pegar e equipar" do Loot (37). Os inimigos nascem já vestidos, pela lista `equipamento_inicial` do seu arquétipo, com itens do mesmo catálogo. Por isso o Loot pode cumprir a lei do conceito: o que o inimigo veste é o que ele deixa cair.

O sistema **expõe o equipamento atual** de qualquer ator como contrato público (nota TD B3): Loot, HUD, IA e, no futuro, Nêmesis e Conjuntos leem dali. No MVP, por decisão de escopo (nota PR-SCOPE), só a **arma** e o **peito** trocam visualmente; os outros quatro espaços existem nos dados e aplicam modificadores, mas a malha visível entra no VS, depois do teste do fluxo Meshy → armadura modular.

## Player Fantasy

O jogador é um libertador que veste o que tomou (art bible 5.1). Começa de pano e couro; cada vitória muda o corpo. Depois do chefe do Nível 0, Victor segura E sobre a couraça caída e, no mesmo instante, o guerreiro está com o peito do chefe, o brasão raspado ainda visível. A silhueta mudou, a vida subiu, e quem olhar de longe vê.

Do outro lado, o jogador **lê** os inimigos pela roupa: um soldado de placa é perigoso antes de levantar a espada, e a espada que ele carrega é a que pode ser tomada.

Serve o **Pilar 1 (O mundo é a fonte do poder)**: "alguns chefes e inimigos únicos dão equipamento" e a regra visual: "toda força se lê pela silhueta antes da cor".

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Economy/loot (equipamento) mais Character systems e Animation (malha e esqueleto):
- *game-designer:* qualquer classe veste qualquer peça (art bible 5.1); a arma define o conjunto de golpes. Trocar no meio da luta só fora de ações, para não cancelar compromisso.
- *art-director:* corpo-base com máscaras por região; a peça mais alta da escala domina a silhueta; marca da fonte preservada na peça.
- *technical-artist:* malhas com os mesmos nomes de osso do esqueleto de referência; validação no import; orçamento de triângulos por espaço (art bible 8.A, item 4); malhas do conjunto carregadas antes da arena (sem engasgo na troca).
- *systems-designer:* modificadores por fonte = instância; trocar arma não pode deixar modificadores órfãos.
- *Tensões decididas (delegadas a Igris):* (1) **Troca adiada durante ação**: um pedido de equipar durante uma ação (ou com o jogo pausado no meio dela) é guardado e aplicado quando o ator volta a Livre. (2) **Sem animação de troca no MVP**: a peça aparece na hora (a art bible pede "na hora e em jogo"). (3) **Arma inicial e "mãos vazias"**: sem arma, o ator usa o conjunto de golpes desarmado da classe (definido pelo 12), nunca fica sem ações.

### Core Rules

1. **Espaços.** Seis espaços: `arma`, `elmo`, `peito`, `luvas`, `calcas`, `botas`. Cada espaço guarda no máximo uma instância. Espaço vazio é válido (o corpo aparece; inimigos podem ter espaços vazios, art bible 8.A).
2. **Campos de item equipável** (no tipo `item` do Banco 6; donos deste GDD): `espaco`, `malha` (referência Addressable; prefab com pontos de fixação para arma), `mascara_corpo` (regiões do corpo-base escondidas), `modificadores` (lista no formato dos Atributos 58), `camada_material` (pano, couro, cota, placa, lendário — art bible), `conjunto_golpes` (só arma: ID do conjunto do Ataque 12), `marca_fonte` (texto curto para a UI). Arma também referencia hitboxes (12).
3. **Equipar.** `equipar(ator, id_instancia)`:
   - valida F1;
   - se o ator está **Livre** (Frame data 5), aplica no mesmo passo; senão, guarda como **troca pendente** (uma por espaço; a mais recente substitui) e aplica no primeiro passo Livre;
   - imediatamente antes de aplicar, inclusive após espera por malha, revalida F1 pela instância atual do inventário. Se falhar, descarta o pedido e avisa a UI do motivo. Preserva peça, máscara, golpes e atributos, sem emitir “equipamento mudou”;
   - aplica em uma transação por espaço. Substitui as fontes antiga e nova nos Atributos (58) em lote, recalculando máximos e proporções uma única vez entre os valores inicial e final (F4 do 58). Atualiza malha, máscara e marcas do inventário, avisa o Ataque (12) se for arma e só então publica “equipamento mudou (ator, espaço, antes, depois)”.
4. **Desequipar.** `desequipar(ator, espaco)` segue a mesma regra de tempo. O espaço fica vazio e a região do corpo reaparece. Ao retirar a arma, ativar o conjunto desarmado e a base física da classe (58) no mesmo lote. Ao armar, retirar essa base.
5. **Instâncias do jogador.** O equipamento do jogador referencia instâncias do Inventário (35), marcadas como "equipadas" enquanto estiverem num espaço. A peça trocada volta a ser só uma instância no inventário.
6. **Inimigos.** Inimigos não têm inventário. O arquétipo traz `equipamento_inicial` (ID de item por espaço); o ator nasce vestido. O equipamento do inimigo é a fonte que o Loot (37) lê no momento da morte.
7. **Esqueleto e malhas.** Toda malha de peça usa ossos com os nomes do **esqueleto de referência** (o Humanoid do pipeline de animação). Ao equipar, a malha é ligada aos ossos do ator (mesma hierarquia). Pontos de fixação de arma: `mao_direita`, `mao_esquerda`, `costas` (guardada; VS).
8. **Máscara de corpo.** O corpo-base é dividido nas regiões das linhas de corte (cabeça, tronco, braços, mãos, coxas, canelas, pés). A união das máscaras das peças equipadas define as regiões escondidas.
9. **Validação no import (Editor).** Uma ferramenta do Editor valida cada malha de peça: ossos ⊆ esqueleto de referência; bordas nas linhas de corte (tolerância `tol_corte`); triângulos dentro da faixa do espaço (art bible 8.A); sem atravessamento nas poses do combo de teste. Peça que reprova não entra no catálogo (erro de build no Banco 6).
10. **Pré-carga.** As malhas de todos os itens que podem aparecer numa cena (equipamento dos inimigos, drops, inventário do jogador) são carregadas antes de a cena entrar em Jogando (orçamento de carga do Bootstrap 59). Trocar não carrega nada do disco.
11. **Contrato público.** `equipamento_atual(ator)` devolve as instâncias (ou IDs, para inimigos) por espaço, e o evento "equipamento mudou". Loot (37), HUD (50), IA (20) e futuros Conjuntos (40) e Nêmesis (45) leem por aqui.
12. **Escopo do MVP.** Visuais: `arma` e `peito`. Os outros quatro espaços são dados com modificadores, sem troca de malha visível até o VS (depois do teste do fluxo Meshy → armadura modular, art bible 8.A). Inimigos do MVP vestem peito e arma.
13. **Sem estado estático.** Componente por ator; nada estático.

### States and Transitions

Cada espaço de cada ator: **Vazio** ↔ **Ocupado**, com um sub-estado **Troca pendente** (o ator está em ação; a troca espera o próximo Livre).

| De | Para | Gatilho | Efeito |
|---|---|---|---|
| Vazio / Ocupado | Ocupado (nova peça) | `equipar` com ator Livre | Malha, máscara, modificadores, golpes (arma) |
| Vazio / Ocupado | Troca pendente | `equipar` com ator Em ação | Nada visível ainda |
| Troca pendente | Ocupado | Ator volta a Livre | Aplica a troca guardada |
| Ocupado | Vazio | `desequipar` | Corpo reaparece; arma → conjunto desarmado |

### Interactions with Other Systems

| Sistema | Entra no 36 | Sai do 36 | Dono da interface |
|---|---|---|---|
| Banco de dados (6) | Definições de item equipável; arquétipos com `equipamento_inicial` | — | 6 (regras); 36 (campos) |
| Inventário (35) | Instâncias do jogador; ação "equipar" da tela | Marca "equipada" | 35 (API) |
| Atributos (58) | — | Modificadores com fonte = instância | 58 (API) |
| Ataque (12) | — | Conjunto de golpes da arma; hitboxes | 12 (conjunto); 36 (aviso de troca) |
| Frame data (5) | Estado Livre / Em ação | — | 5 |
| Controlador de animação (4) | Esqueleto do ator | Malhas ligadas aos ossos | 4 (esqueleto); 36 (malhas) |
| Loot (37) | "Pegar e equipar" | `equipamento_atual` do inimigo morto | 36 (contrato) |
| HUD (50), IA (20) | — | `equipamento_atual`, "equipamento mudou" | 36 |
| Bootstrap (59) | Fase de carga da cena | Lista de malhas a pré-carregar | 59 |
| Debug (56) | `dar` + equipar | Painel do equipamento | 56 |

## Formulas

### F1. Validade de equipar

The pode_equipar formula is defined as:

`pode = (item.espaco definido) ∧ (ator é humano) ∧ (instância permanece no inventário do jogador se o ator é jogador, ou definição consta no equipamento do inimigo se o ator é inimigo) ∧ (item.espaco = arma ⇒ conjunto_golpes existe para o esqueleto do ator)`

**Example:** guerreiro equipa `item.couraca_capitao` (espaço peito) → pode. Tentar equipar uma poção → `espaco` ausente → falha com motivo "não equipável".

### F2. Orçamento de triângulos por ator

The triangulos_ator formula is defined as:

`tri_total = tri_corpo_visivel + Σ tri_peça(espaço)`, com `tri_total ≤ teto_tri(tipo)` — jogador 15 000; humano comum 10 000; chefe/general 25 000 (art bible 8.A)

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| tri_corpo_visivel | — | inteiro | 2 000–3 000 | Corpo-base menos as regiões escondidas |
| tri_peça | — | inteiro | por espaço | Faixas da art bible 8.A item 4 (peito 3–4 mil, elmo 1–2 mil…) |

**Output Range:** ≤ teto. **Example:** jogador com corpo 2 500 + peito 3 500 + calças 2 000 + botas 1 000 + luvas 1 000 + elmo 1 500 + arma 1 000 = **12 500** ≤ 15 000. A validação (regra 9) checa cada peça na sua faixa; a soma é conferida no relatório de desempenho.

### F3. Ganho de um item de chefe (meta de design)

The ganho_item formula is defined as:

`ganho = dano_final(arma_nova) / dano_final(arma_atual) − 1` (pelo F1 do Dano 15, contra o alvo de referência)

**Meta:** a arma do chefe do Nível 0 dá **≥ +30%** de dano contra o inimigo comum em relação à arma inicial (Game Feel dos Atributos 58). **Example:** espada inicial `dano_fisico` 20 → fraco 18 no comum (F2 do 15); espada do chefe 28 → 28 × 1,12 − 4 = 27,4 → 27 → ganho **+50%**. Peças de armadura do chefe: meta de ≥ +25% de vida ou equivalente em defesa.

### F4. Custo de uma troca

The custo_troca formula is defined as:

`custo_troca ≤ 1,0 ms` (malha já pré-carregada: ligar ossos, máscara, 2 listas de modificadores) e **zero** leitura de disco.

**Example:** "pegar e equipar" a couraça no meio da arena: sem engasgo visível (quadro ≤ 16,7 ms mantido).

## Edge Cases

- **Se o jogador equipa durante um golpe** (inventário aberto pausa no meio da ação): troca pendente; aplicada quando o golpe termina. A UI mostra "será equipado ao fim da ação".
- **Se chegam duas trocas pendentes no mesmo espaço**: vale a mais recente; a anterior é descartada sem efeito.
- **Se a arma é trocada no meio de um combo**: impossível no mesmo passo (pendente até Livre); o combo termina com a arma antiga, e o próximo usa o conjunto novo.
- **Se o ator morre com troca pendente**: descartada.
- **Se uma peça tem ossos fora do esqueleto de referência**: reprovada no import (regra 9); nunca chega ao jogo.
- **Se a máscara de duas peças se sobrepõe** (peito com gola alta e elmo): união das máscaras; nada aparece duas vezes.
- **Se o inimigo tem espaço vazio**: corpo aparece; o Loot não dropa nada daquele espaço.
- **Se a malha de uma peça não foi pré-carregada** (bug de lista de carga): a troca acontece só quando a malha carrega, sem travar o quadro; o Debug registra erro "malha não pré-carregada".
- **Se desequipar a arma com o jogador no meio de um golpe**: pendente; ao voltar a Livre, conjunto desarmado.
- **Se uma peça do MVP está num espaço sem visual ainda** (luvas no MVP): modificadores aplicados, malha não trocada (regra 12); a UI mostra a peça normalmente.

## Dependencies

**Upstream:**
- *Obrigatória:* Controlador de animação (4): esqueleto do ator. Banco de dados (6): definições. Inventário (35): instâncias do jogador. Atributos (58): modificadores. Frame data (5): estado Livre.
- *Suave:* Bootstrap (59): fase de carga. Ataque (12): conjunto de golpes (o 36 só avisa).

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| Ataque (12) | Obrigatória | Arma equipada e conjunto de golpes |
| Loot (37) | Obrigatória | Equipamento atual do inimigo; pegar e equipar |
| HUD (50), IA (20) | Suave | Contrato público |
| Conjuntos (40), Nêmesis (45), Forja (38) (VS+) | Obrigatória | Contrato público; peças |

**Bidirecionalidade:** o índice lista para o 36: Controlador, Banco, Inventário; devem entrar Atributos e Frame data. Já citam o 36: Inventário (35), Atributos (58). 12 e 37 devem citar o 36.

## Tuning Knobs

| Knob | Padrão | Faixa | Efeito | Interage com |
|---|---|---|---|---|
| Meta de ganho da arma do chefe | ≥ +30% | +20–80% | Sensação de conquista | F3; Dano (15) |
| Meta de ganho da armadura do chefe | ≥ +25% vida | +15–50% | Idem | Atributos (58) |
| teto_tri (jogador / comum / chefe) | 15k / 10k / 25k | art bible 8.A | Desempenho vs. silhueta | F2 |
| tol_corte | 1 cm | 0,5–2 cm | Rigor do encaixe na linha de corte | Regra 9 |
| Espaços visuais no MVP | arma, peito | — | Escopo (PR-SCOPE) | Regra 12 |

## Visual/Audio Requirements

Segue a art bible 5.1 e 8.A: gramática de material pano → couro → cota → placa → lendário; peça mais alta domina a silhueta; marca da fonte preservada (brasão raspado, veios da família da criatura); raridade pelo acabamento (fosco → polido → gravado → emissivo). Sem animação de troca no MVP (a peça aparece na hora). Som de equipar por camada de material (pano, couro, metal), evento genérico ao Áudio (52).

📌 **Asset Spec** — rodar `/asset-spec system:equipamento-modular-visivel` para listar o corpo-base, a arma e o peito iniciais, a arma e o peito do chefe e os do inimigo comum, com o fluxo Meshy → armadura modular (art bible 8.A).

## Game Feel

- **Troca instantânea** (F4), sem tela de carregamento, sem engasgo.
- **A silhueta conta**: de 15 m, o jogador distingue o inimigo de couro do de placa.
- **Conquista no corpo**: o peito do chefe muda a silhueta do jogador de forma visível a 10 m.

## UI Requirements

Na tela do Inventário (35): espaços com a peça atual, ação equipar/desequipar, comparação, aviso de troca pendente. No HUD (50): aviso curto "Equipado: Couraça do Capitão" somente quando “equipamento mudou” confirmar a instância coletada. **Debug (56):** painel por ator com as peças, máscaras e triângulos.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| O que está equipado aparece; 5 espaços; fluxo Meshy | Art bible 5.1, 8.A | Regras 1, 7–9, 12 | Aprovado (fluxo = hipótese a validar) |
| Esqueleto Humanoid do pipeline | Controlador de animação (4) | Regra 7 | Designed (2026-12-24) |
| Tipo `item` | Banco de dados (6), Inventário (35) | Regra 2 | Designed (2026-12-24) |
| Modificadores por fonte | Atributos (58) | Regra 3 | Designed (2026-12-24) |
| Estado Livre | Frame data (5) | Regra 3 | Designed (2026-12-24) |
| Dano para F3 | Dano (15) | F3 | Designed (2026-12-24) |
| Conjunto de golpes, desarmado | Ataque (12) | Regras 2, 4 | Designed (2026-12-24) |
| Drop do que veste | Loot (37) | Regras 6, 11 | Designed (2026-12-24) |
| Contrato de equipamento (nota TD B3) | Índice de sistemas | Regra 11 | Aprovado |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = PlayMode com itens de teste; **[Build]** = validação de import; **[Play]** = playtest.

1. **[Auto]** (regra 3) **GIVEN** o jogador Livre, **WHEN** equipa a couraça do chefe, **THEN** no mesmo passo: malha do peito trocada, região do tronco escondida, modificadores da peça antiga removidos e os da nova aplicados, evento "equipamento mudou" publicado.
2. **[Auto]** (regra 3) **GIVEN** o jogador no quadro 10 de um golpe, **WHEN** equipa uma arma, **THEN** nada muda até o golpe terminar; no primeiro passo Livre a arma troca e o Ataque recebe o conjunto novo.
3. **[Auto]** **GIVEN** duas trocas pendentes no peito, **THEN** só a última é aplicada.
4. **[Auto]** (regra 4) **GIVEN** desequipar a arma, **THEN** o conjunto desarmado fica ativo e o fraco com multiplicador 1,0 do guerreiro de Força 14 causa 9 de dano (8 × 1,12 arredondado) contra alvo sem defesa, resistência ou bônus situacionais. Reequipar espada 20 restaura base 20.
5. **[Auto]** (regra 6) **GIVEN** um inimigo com `equipamento_inicial` de peito e arma, **THEN** nasce com as duas malhas e os modificadores aplicados; `equipamento_atual` devolve os dois IDs.
6. **[Auto]** (regra 5) **GIVEN** uma peça equipada, **THEN** a instância está marcada "equipada" no Inventário; ao trocar, a antiga perde a marca.
7. **[Build]** (regra 9) **GIVEN** uma malha com um osso fora do esqueleto de referência, **THEN** erro de build. **GIVEN** uma peça de peito com 5 000 triângulos, **THEN** erro (faixa 3–4 mil).
8. **[Auto]** (F4) **GIVEN** a cena carregada, **WHEN** 10 trocas seguidas, **THEN** cada uma ≤ 1,0 ms e zero leituras de disco (perfilador).
9. **[Auto]** (F3) **GIVEN** as definições do MVP, **THEN** o ganho de dano da arma do chefe contra o inimigo comum é ≥ +30%.
10. **[Auto]** (regra 13) **GIVEN** dois Play Mode seguidos sem domain reload, **THEN** o jogador começa com o equipamento inicial.
11. **[Play]** Nível 0: depois de "pegar e equipar" a couraça, Victor vê a silhueta mudar e distingue, a 15 m, o inimigo comum vestido do jogador. Registro em captura de tela.
12. **[Auto]** **GIVEN** troca pendente, **WHEN** a instância solicitada é removida antes de Livre, **THEN** a peça antiga, seus atributos e a malha permanecem intactos, a pendência some e nenhum evento de troca é publicado.
13. **[Auto]** **GIVEN** vida 1/180 e máximo base 100, **WHEN** troca uma couraça de +80 por outra de +80, **THEN** a vida permanece 1/180 sem máximo intermediário de 100.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| O fluxo Meshy → armadura modular passa no teste de um personagem? | technical-artist + Victor | Antes de produzir os 5 espaços (VS); risco maior da art bible |
| Juntar malhas de inimigos comuns numa só (menos draw calls)? | technical-artist / performance-analyst | Se o perfilador do Nível 0 pedir |
| Arma guardada nas costas fora de combate? | art-director | VS |
| Tingir peças (cor da facção libertada) no VS? | art-director | VS (pilar 4) |
