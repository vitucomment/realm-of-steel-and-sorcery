# Atributos, modificadores e recursos

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 3 (Poder conquistado não tem teto): "A build que o jogador descobriu e executa pode ficar absurda"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; sem teto nos valores de poder, limites só onde protegem o Pilar 2 (velocidade de ação) ou o desafio opcional (resistência do jogador); hierarquia maestria > build respeitada)

## Summary

Ficha de números de cada ator. Guarda os **atributos primários** do jogador (Força, Vitalidade, Destreza, Intelecto), os **atributos derivados** de todos os atores (vida máxima, dano físico, resistências, multiplicadores de velocidade), os **modificadores** que equipamento, classe, conjuntos, efeitos e skills escrevem neles, e os **recursos** com valor atual (vida, mana, postura). É o único lugar onde outros sistemas escrevem valores de poder; o Dano, a Postura, a Locomoção e o HUD só leem daqui. Genérico por ator; recalcula só quando algo muda.

> **Quick reference** — Layer: `Core` · Priority: `MVP` · Key deps: `Banco de dados (6)`

## Overview

Atributos, modificadores e recursos é a contabilidade do poder. Cada ator tem uma **ficha** com três camadas:

1. **Base.** Os valores do ator sem nada equipado. Para inimigos e chefes, vêm direto da definição `atributos.<arquetipo>` no Banco de dados (6), já em atributos derivados (vida, dano, resistências). Para o jogador, vêm de quatro **atributos primários** (Força, Vitalidade, Destreza, Intelecto), que viram derivados por fórmulas em dados. Os pontos que sobem os primários são do sistema de Experiência e nível (28, VS); no MVP o guerreiro tem valores fixos.
2. **Modificadores.** Qualquer sistema que muda poder escreve um **modificador**: "+12 de dano físico, da espada `item.espada_do_capitao`". Equipamento (36), classe, conjuntos (40), efeitos de estado (17), skills e o Debug (56) usam o mesmo formato. Cada modificador tem uma fonte, e remover a fonte remove todos os modificadores dela. Nenhum sistema escreve o valor final diretamente.
3. **Recursos.** Valores que sobem e descem em jogo: **vida**, **mana** e **postura**. Cada recurso tem um valor atual e um máximo, que é um atributo derivado. Quem muda o atual são os donos das regras: o Dano (15) tira vida, a Postura (16) enche e esvazia a postura, a Magia (22) gasta mana. Este sistema só guarda, limita entre 0 e o máximo e avisa quando muda ou chega a zero.

O valor final de cada atributo é calculado numa ordem fixa (base, somas, porcentagens, multiplicadores, limite) e guardado em cache: ler é instantâneo, e o recálculo só acontece quando um modificador entra ou sai. Os limites existem só onde protegem uma regra de design: a velocidade de ação fica entre 0,8 e 1,25× para não apagar o compromisso do golpe (Pilar 2), e a resistência do jogador para em 75% para que os desafios opcionais continuem possíveis. Dano, vida e postura não têm teto: o poder conquistado pode ficar absurdo (Pilar 3).

## Player Fantasy

O jogador sente o próprio crescimento em números que fazem sentido. Vestiu a armadura do capitão: a vida subiu, e ele **vê** por quê, na tela de inventário, com cada parcela atribuída à peça que a deu. Montou uma combinação absurda de conjunto e lâmina arcana: o dano explode, e o jogo deixa explodir. O único lugar onde o jogo diz "não" é onde o número apagaria a luta: nenhuma build faz o golpe sair sem preparação.

O momento de referência: Victor pega a espada do chefe do Nível 0 e o primeiro golpe fraco no inimigo comum tira um pedaço visivelmente maior da vida. Não há nível de mundo para "corrigir" isso (anti-pilar).

Serve o **Pilar 3 (Poder conquistado não tem teto)** e protege o **Pilar 2 (Golpe com peso)**: "A build amplifica a consequência, nunca apaga o compromisso."

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Character systems da tabela de roteamento, mais a lente Foundation:
- *game-designer:* poucos primários, cada um com um papel claro no combate; nenhum primário "obrigatório para todos". Sem teto nos valores de poder.
- *systems-designer:* ordem de cálculo fixa e documentada (base → plano → porcentagem aditiva → multiplicadores → limite); somas de porcentagens são aditivas entre si para que a escala seja previsível; multiplicadores separados ficam reservados a efeitos raros e fortes, para a explosão ser escolha de design, não acidente.
- *art-director:* atributos não têm visual próprio; a força se lê pela silhueta do equipamento (art bible: a silhueta conta a força). O HUD mostra números só no inventário, não sobre a cabeça.
- *narrative-director:* nomes dos atributos em português, sem jargão de MMO.
- *Tensões decididas (delegadas a Igris):* (1) **Inimigos sem primários**: arquétipos definem derivados direto; isso torna o balanceamento de inimigos uma tabela legível. (2) **Recursos genéricos com dono das regras**: 58 guarda vida, mana e postura atuais, mas cada regra (dano, regeneração de postura, custo de mana) é do sistema dono. (3) **Mudança do máximo mantém a proporção** (F4). (4) **Sem peso de equipamento** (anti-pilar "sem durabilidade nem limite de peso"); a Locomoção só lê `mult_vel_movimento`.

### Core Rules

1. **Ficha por ator.** Todo ator de combate tem uma ficha, criada ao nascer a partir da sua definição (`atributos.<arquetipo>` para inimigos; `atributos.jogador.<classe>` para o jogador).
2. **Catálogo de atributos.** As chaves de atributo são dados (definição `atributo.<nome>` no Banco 6), cada uma com: tipo (número inteiro ou fração), valor padrão, limite mínimo e máximo opcionais (por tipo de ator), e se é exibida ao jogador. Catálogo do MVP:

   | Chave | O que é | Padrão | Limite | Quem lê |
   |---|---|---|---|---|
   | `vida_max` | Máximo do recurso vida | — | ≥ 1 | 15, 50 |
   | `mana_max` | Máximo do recurso mana (mago, VS) | 0 | ≥ 0 | 22, 50 |
   | `postura_max` | Máximo do recurso postura | — | ≥ 1 | 16, 50 |
   | `dano_fisico` | Dano base físico do golpe (arma ou base desarmada da classe, nunca ambas). Guerreiro sem arma usa 8 no MVP, antes de Força | 0 | ≥ 0 | 15 |
   | `dano_magico` | Dano base mágico | 0 | ≥ 0 | 15, 22 |
   | `mult_dano_fisico` / `mult_dano_magico` | Multiplicador de dano por tipo | 1 | ≥ 0 | 15 |
   | `mult_dano_postura` | Multiplicador do dano à postura que este ator causa | 1 | ≥ 0 | 16 |
   | `defesa_fisica` | Redução plana de dano físico recebido | 0 | ≥ 0 | 15 |
   | `resist_<elemento>` | Resistência por elemento (fogo, gelo, raio, veneno, físico) | 0 | jogador ≤ 0,75; inimigo ≤ 1,0; ambos ≥ −1,0 | 15, 17 |
   | `mult_vel_movimento` | Multiplicador de velocidade de locomoção | 1 | 0,5–1,3 | 3 |
   | `mult_vel_acao` | Multiplicador de velocidade das ações | 1 | 0,8–1,25 | 4 (F1 do 4) |
   | `mult_regen_postura` | Multiplicador da recuperação de postura | 1 | ≥ 0 | 16 |
   | `nivel_super_armor_base` | Super armor permanente do arquétipo (0–3) | 0 | 0–3 | 5, 18 |

   Sistemas futuros acrescentam chaves por dados, sem mudar código.
3. **Atributos primários (jogador).** Força, Vitalidade, Destreza e Intelecto, inteiros a partir de 1. Viram contribuições à **base** dos derivados pelas fórmulas da definição `atributos.jogador.<classe>` (F2). Primários não têm teto.
4. **Modificadores.** Um modificador é `(chave, operação, valor, fonte_id)`. Operações: **plano** (soma ao base), **percentual** (soma às porcentagens), **multiplicador** (multiplica o resultado; reservado a efeitos raros, com aviso de validação quando um item comum usa). Um sistema adiciona e remove modificadores **por fonte**: `remover_fonte(fonte_id)` tira todos os modificadores daquela fonte.
5. **Cálculo.** Valor final = F1, nesta ordem: base → + planos → × (1 + Σ percentuais) → × Π multiplicadores → limite da chave para o tipo de ator.
6. **Cache e recálculo.** O valor final fica em cache. Adicionar ou remover um modificador marca só as chaves afetadas como sujas; elas são recalculadas na próxima leitura. Ler um atributo não aloca memória nem percorre modificadores.
7. **Evento de mudança.** Quando o valor final de uma chave exibida muda, a ficha publica "atributo mudou (ator, chave, antes, depois)". O HUD (50) e o inventário (35/51) leem por view models que assinam esse evento.
8. **Recursos.** Vida, mana e postura são recursos: `(atual, chave do máximo)`. A API é `alterar(recurso, delta, fonte, motivo)`. O atual fica limitado entre 0 e o máximo. Publica **um único** evento `ResourceChanged` ("recurso mudou") por (ator, recurso) no lote, com o campo `Zeroed` verdadeiro só quando uma alteração fez a **transição** para zero; um recurso que já estava em 0 e recebe outra alteração negativa dá `Zeroed` falso. Não há evento separado de "zerou" nem de "saiu do zero": `LeftZero` existe só no resultado síncrono que `alterar` devolve *(alinhado em 2026-12-25 às decisões do lote pós-stories)*. Este sistema **não** decide morte, quebra de postura ou falta de mana: o Dano (15), a Postura (16) e a Magia (22) decidem pelo resultado que a própria alteração devolve (antes, depois, zerou), dentro do lote do passo; os demais sistemas (HUD, Loot, Chefes) observam pelos eventos, entregues uma vez por passo (ADR-008, 2026-12-24).
9. **Máximo muda.** Quando o máximo de um recurso muda, o atual mantém a proporção (F4). Um atual acima de zero nunca vira zero se o novo máximo for positivo. Mana com máximo zero fica em zero e permanece vazia ao recuperar capacidade.
10. **Nascimento e retorno.** Ao nascer, os recursos começam cheios (vida e postura no máximo; mana no máximo). Recarregar a arena (Bootstrap 59) recria as fichas.
11. **Genérico por ator.** Jogador e inimigos usam a mesma ficha e a mesma API. A diferença é só a origem da base (primários ou arquétipo).
12. **Leitura por outros sistemas.** O Dano (15) lê os atributos do atacante e do alvo **no instante do acerto**; nenhum sistema guarda cópia de um valor final entre quadros.
13. **Persistência (VS).** Os primários do jogador são salvos pelo sistema de Experiência e nível (28). Os modificadores **não** são salvos: são reconstruídos pelas fontes (equipamento, conjuntos, efeitos) ao carregar. Os recursos atuais do jogador são salvos numa seção própria no Save/load (9), com versão (nota TD B1).
14. **Sem estado estático.** Fichas são instâncias; o catálogo vem do Banco (6) injetado; nada estático.

### States and Transitions

A ficha não tem estados de jogo. Cada chave tem dois estados internos: **Limpa** (cache válido) e **Suja** (um modificador entrou ou saiu desde o último cálculo). Leitura de uma chave Suja recalcula e volta a Limpa.

Cada recurso tem três faixas observáveis: **Cheio** (atual = máximo), **Parcial** e **Zerado** (atual = 0). Toda mudança gera o mesmo evento "recurso mudou" (`ResourceChanged`); a transição para Zerado aparece nele como `Zeroed` verdadeiro, e a saída de Zerado aparece só como `LeftZero` no resultado síncrono de `alterar`, sem evento próprio *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.

### Interactions with Other Systems

| Sistema | Entra no 58 | Sai do 58 | Dono da interface |
|---|---|---|---|
| Banco de dados (6) | Catálogo de chaves; `atributos.<arquetipo>`; fórmulas dos primários | — | 6 (formato); 58 (campos) |
| Equipamento modular (36) | Modificadores por peça (fonte = item equipado) | — | 58 (API) |
| Dano (15) | `alterar(vida, −dano)` | Atributos de atacante e alvo; "vida zerou" | 58 (API); 15 decide morte |
| Postura (16) | `alterar(postura, …)` | `postura_max`, `mult_dano_postura`, `mult_regen_postura`; "postura zerou" | 58 (API); 16 decide quebra |
| Locomoção (3) | — | `mult_vel_movimento` | 58 |
| Controlador de animação (4) | — | `mult_vel_acao` (já limitado) | 58 |
| Frame data (5), Impacto (18) | — | `nivel_super_armor_base` | 58 |
| Efeitos de estado (17, VS) | Modificadores temporários (fonte = instância do efeito) | Resistências | 58 |
| Magia (22, VS) | `alterar(mana, −custo)` | `mana_max`, `dano_magico` | 58 |
| Experiência e nível (28, VS) | Primários | — | 28 |
| HUD (50), Inventário (35) | — | Eventos de atributo e recurso, por view models | 58 |
| Debug (56) | Modificadores de teste (fonte "debug"); modo deus | Painel da ficha | 56 |

## Formulas

### F1. Valor final de um atributo

The valor_final formula is defined as:

`final = limitar( (base + Σ planos) × (1 + Σ percentuais) × Π multiplicadores , mín, máx )`

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| base | — | número | ≥ 0 | Do arquétipo, ou do jogador via F2 |
| planos | — | número | qualquer | Modificadores de operação plano |
| percentuais | — | fração | qualquer | Ex.: +0,15 = +15%. Somados entre si |
| multiplicadores | — | número | > 0 | Raros (efeitos fortes); multiplicam entre si |
| mín, máx | — | número | por chave e tipo de ator | Só onde a regra 2 define |

**Output Range:** sem teto, salvo as chaves limitadas. **Example:** espada 30 + anel 5 = 35 em `dano_fisico`. Força +12% e conjunto +20% entram apenas em `mult_dano_fisico` de base 1 → 1,32. O Dano (15) combina as duas chaves uma única vez, produzindo 46,2 antes dos demais fatores.

### F2. Primários → base dos derivados (jogador)

The base_jogador formula is defined as:

```
vida_max_base     = vida_classe + 10 × Vitalidade
postura_max_base  = postura_classe + 3 × Vitalidade + 2 × Força
mana_max_base     = mana_classe + 8 × Intelecto
pct_dano_fisico   = 0,03 × (Força − 10)         (entra como percentual em mult_dano_fisico)
pct_dano_magico   = 0,03 × (Intelecto − 10)     (idem, mult_dano_magico)
pct_dano_postura  = 0,02 × (Força − 10)         (idem, mult_dano_postura)
pct_vel_acao      = 0,01 × (Destreza − 10)      (idem, mult_vel_acao; o limite 0,8–1,25 vale no fim)
pct_regen_postura = 0,02 × (Destreza − 10)
```

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| Força, Vitalidade, Destreza, Intelecto | — | inteiro | ≥ 1, sem teto | Primários |
| vida_classe, postura_classe, mana_classe | — | inteiro | — | Da definição da classe. Guerreiro: 80, 60, 0 |
| coeficientes | — | número | — | Em dados; valores acima são o padrão |

**Output Range:** linear nos primários (sem retorno decrescente, Pilar 3). Contribuições percentuais podem ser negativas abaixo de 10. **Example (guerreiro do MVP):** F 14, V 12, D 10, I 6 → vida 80 + 120 = **200**; postura 60 + 36 + 28 = **124**; mana 0 + 48 = 48 (sem uso no guerreiro); dano físico +12%; dano de postura +8%; vel. de ação +0%.

### F3. Resistência → multiplicador de dano recebido

The mult_resistencia formula is defined as:

`mult_recebido = 1 − limitar(resist_elemento, −1,0, teto_resist)`, com `teto_resist = 0,75` (jogador) ou `1,0` (inimigo)

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| resist_elemento | — | fração | −1 a 1 | Atributo final (F1) |
| teto_resist | — | fração | 0,75 / 1,0 | Por tipo de ator |

**Output Range:** 0 a 2 (−100% de resistência = dano dobrado). **Example:** jogador com 90% de resistência a fogo (somando peças) → limitado a 75% → recebe **25%** do dano. Inimigo imune (arquétipo "elemental de fogo", 1,0) → recebe 0: é o "arquétipo reutilizável" do Pilar 3 para desafios opcionais. Este sistema entrega o multiplicador; a aplicação é do Dano (15).

### F4. Proporção ao mudar o máximo de um recurso

The atual_novo formula is defined as:

`atual_novo = (atual > 0 e max_antigo > 0 e max_novo > 0) ? max(1, arred(atual × max_novo / max_antigo)) : 0`

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| atual, max_antigo, max_novo | — | número | ≥ 0 | Do recurso |

**Output Range:** 0 a max_novo. **Example:** vida 150/200, veste peça de +50 → 150 × 250/200 = **187,5 → 188**/250. Tira a peça → 188 × 200/250 = 150,4 → **150**/200 (sem exploração: trocar de peça não cura).

### F5. Custo de leitura e recálculo

The custo_ficha formula is defined as:

`custo_recalculo = O(modificadores da chave)`; `custo_leitura = O(1)`; orçamento `≤ 0,2 ms` por quadro para todas as fichas juntas no pior caso do MVP (20 atores, 10 trocas de modificador no mesmo quadro).

**Example:** troca de arma do jogador (4 modificadores saem, 4 entram, 3 chaves sujas) → 3 recálculos de ~10 modificadores cada: desprezível. O orçamento protege efeitos de estado em área no VS (muitos modificadores entrando no mesmo quadro).

## Edge Cases

- **Se um modificador chega para uma chave que não existe no catálogo**: rejeitado com erro de validação no build (o Banco 6 valida as definições de item e efeito); em tempo de jogo, ignorado e registrado no Debug.
- **Se a mesma fonte adiciona duas vezes o mesmo modificador** (equipar duas vezes por bug): a segunda adição substitui a primeira (chave + fonte + operação é único). Não acumula.
- **Se `vida_max` cai abaixo do atual por remoção de peça**: F4 mantém a proporção; nunca mata.
- **Se `vida_max` final fica ≤ 0** (modificadores negativos extremos): limitado a 1 (regra 2) e aviso no Debug.
- **Se dois sistemas alteram a vida no mesmo passo** (dano e cura): aplicados em ordem de chegada; o limite 0–máximo vale após cada um. "Vida zerou" só é publicado se o valor fica em 0 no fim de uma alteração; uma cura posterior no mesmo passo não desfaz o evento (o Dano 15 já decidiu a morte; regra de ordem do pipeline).
- **Se a vida chega a 0 com modo deus do Debug**: o Debug aplica um modificador que impede o atual de descer abaixo de 1 (operação especial só para a fonte "debug"); o evento não é publicado.
- **Se `mult_vel_acao` final passa de 1,25** (build de Destreza alta + itens): limitado a 1,25; o HUD do inventário mostra o valor "no limite" para que o jogador não invista às cegas.
- **Se a resistência do jogador soma 120%**: limitada a 75%. O excedente é mostrado como "excedente" no inventário (sem efeito). Resistência negativa abaixo de −100% fica em −100%.
- **Se uma fonte é removida durante o recálculo de outra** (evento dentro de evento): a remoção marca as chaves como sujas de novo; não há recálculo reentrante. O próximo leitor recalcula.
- **Se o ator morre**: a ficha continua existindo até o ator ser destruído, para que o HUD e o Loot leiam valores finais. Recursos não mudam mais (o Dano 15 ignora alvos mortos).
- **Se a arena recarrega**: fichas recriadas do zero (regra 10); nenhum modificador sobrevive.

## Dependencies

**Upstream:**
- *Obrigatória:* Banco de dados (6): catálogo de chaves, arquétipos, fórmulas dos primários.

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| Dano (15) | Obrigatória | Atributos no acerto; recurso vida; F3 |
| Postura (16) | Obrigatória | Recurso postura; multiplicadores de postura |
| Equipamento (36) | Obrigatória | API de modificadores |
| Locomoção (3) | Suave | `mult_vel_movimento` |
| Controlador de animação (4) | Suave | `mult_vel_acao` |
| Frame data (5), Impacto (18) | Suave | `nivel_super_armor_base` |
| HUD (50), Inventário (35) | Obrigatória | Eventos por view models |
| Efeitos de estado (17), Magia (22), Experiência (28), Conjuntos (40) (VS+) | Obrigatória | API de modificadores e recursos |
| Debug (56) | Suave | Fonte "debug", modo deus |

**Bidirecionalidade:** o índice lista 15, 17, 22, 28 e 50 dependendo do 58. O GDD da Locomoção (3) já cita `mult_vel_movimento`; o do Controlador (4) cita a faixa 0,8–1,25 (agora fornecida pelo `mult_vel_acao` deste sistema). 5 e 18 devem citar `nivel_super_armor_base`; 16, 36 e 56 devem citar o 58.

## Tuning Knobs

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| Coeficiente de Vitalidade → vida | 10 | 5–20 | Vitalidade obrigatória | Vitalidade inútil | F2; Dano (15) |
| Coeficiente de Força → dano físico | 0,03 | 0,01–0,06 | Força domina a build | Força inútil | F2; F1 |
| Coeficiente de Destreza → vel. de ação | 0,01 | 0–0,02 | Bate no limite 1,25 cedo | Destreza sem papel | F2; limite do 4 |
| Base do guerreiro (vida/postura) | 80 / 60 | — | Luta sem risco | Morre em 2 golpes | F2; GDDs 15 e 16 |
| Primários iniciais do guerreiro | F14 V12 D10 I6 | 1–20 | — | — | F2 |
| teto_resist (jogador) | 0,75 | 0,5–0,9 | Desafios elementais somem | Investir em resistência frustra | F3; Pilar 3 |
| limites de `mult_vel_acao` | 0,8–1,25 | travado pelo GDD do 4 | Quebra o Pilar 2 | — | F1 do 4 |
| limites de `mult_vel_movimento` | 0,5–1,3 | 0,4–1,5 | Foge de tudo | Imobiliza | F1 do 3 |

Valores de arquétipos (vida, dano, resistências) ficam nos GDDs da IA (20) e dos Chefes (21), em `atributos.<arquetipo>`.

## Visual/Audio Requirements

Nenhum visual ou som próprio. A força do ator se lê pela silhueta do equipamento (art bible, princípio 2), não por números flutuantes.

## Game Feel

- **Ganho legível:** a espada nova deve aumentar o dano de forma visível na barra de vida do inimigo (meta de design para o 36/15: um item de chefe dá ≥ +30% de dano em relação ao inicial).
- **Trocar de peça não cura nem fere** (F4).
- **Limite visível:** quando um atributo bate no limite, o inventário avisa. O jogador nunca investe num número que não muda nada sem saber.

## UI Requirements

O sistema não desenha interface. Fornece por view model: valor final de cada chave exibida, as parcelas por fonte (para o detalhamento "de onde vem esse número" no inventário, 35/51), marca "no limite" e "excedente", e os recursos atuais/máximos para o HUD (50). **Debug (56):** painel da ficha de qualquer ator com base, cada modificador e valor final.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Faixa de velocidade de ação 0,8–1,25 | Controlador de animação (4) | `mult_vel_acao` | Designed (2026-12-24) |
| Multiplicador de velocidade 0,5–1,3 | Locomoção (3) | `mult_vel_movimento` | Designed (2026-12-24) |
| Super armor por nível | Frame data (5) | `nivel_super_armor_base` | Designed (2026-12-24); tabela de níveis no 18 |
| Definições por ID estável | Banco de dados (6) | Regras 1, 2 | Designed (2026-12-24); tipos novos `atributo`, `atributos` |
| Pipeline de acerto e morte | Dano (15) | Regras 8, 12; F3 | Designed (2026-12-24); sem crítico aleatório |
| Quebra de postura | Postura (16) | Regra 8 | Designed (2026-12-24) |
| Sem durabilidade nem peso | Game concept (anti-pilares) | Tensão (4) | Aprovado; responde à pergunta aberta do GDD da Locomoção |
| Sem nível de mundo | Game concept (anti-pilares) | Player Fantasy | Aprovado |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = teste de unidade (EditMode) com catálogo de teste injetado; **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** espada 30, anel 5, Força +12% e conjunto +20%, **THEN** dano físico 35, multiplicador 1,32 e bruto 46,2 num fraco neutro. Só com espada 20 e F14, esperar 20 × 1,12 = 22,4.
2. **[Auto]** (F1) **GIVEN** um multiplicador 1,5 sobre a chave de multiplicador físico além do caso 1, **THEN** bruto 69,3. **GIVEN** o multiplicador removido, **THEN** volta a 46,2.
3. **[Auto]** (F2) **GIVEN** guerreiro F14 V12 D10 I6, **THEN** vida_max 200, postura_max 124, percentual de dano físico +0,12.
4. **[Auto]** (regra 2) **GIVEN** `mult_vel_acao` com percentuais somando +0,6, **THEN** valor final 1,25 e a marca "no limite" ligada.
5. **[Auto]** (F3) **GIVEN** jogador com resist_fogo 0,9, **THEN** mult_recebido 0,25. **GIVEN** inimigo com 1,0, **THEN** 0. **GIVEN** −1,5, **THEN** 2,0.
6. **[Auto]** (F4) **GIVEN** vida 150/200, **WHEN** `vida_max` vai a 250, **THEN** atual 188. **WHEN** volta a 200, **THEN** atual 150. Mana 10/20 → 0/0 → 0/20 ao retirar e devolver capacidade.
7. **[Auto]** (regra 4) **GIVEN** uma fonte com 4 modificadores, **WHEN** `remover_fonte`, **THEN** os 4 saem e as chaves afetadas voltam ao valor sem a fonte.
8. **[Auto]** **GIVEN** a mesma fonte adicionando o mesmo modificador duas vezes, **THEN** o valor conta uma vez.
9. **[Auto]** (regra 8) **GIVEN** vida 10, **WHEN** `alterar(vida, −25)`, **THEN** atual 0 e um único `ResourceChanged` com `Zeroed` verdadeiro; **WHEN** outro `alterar(vida, −5)` com a vida já em 0, **THEN** `Zeroed` falso *(alinhado em 2026-12-25 às decisões do lote pós-stories)*. **WHEN** `alterar(vida, +500)` num ator vivo com máximo 200, **THEN** atual 200.
10. **[Auto]** (regra 6) **GIVEN** 1000 leituras seguidas de uma chave limpa, **THEN** zero alocações (verificado com o perfilador de memória do teste).
11. **[Auto]** (regra 7) **GIVEN** um view model assinando `vida_max`, **WHEN** uma peça muda o valor, **THEN** exatamente um evento com antes e depois corretos.
12. **[Auto]** (regra 11) **GIVEN** um inimigo e o jogador com o mesmo valor base de vida e os mesmos modificadores, **THEN** os valores finais são idênticos.
13. **[Auto]** (F5) **GIVEN** 20 fichas e 10 trocas de modificador no mesmo quadro, **THEN** custo ≤ 0,2 ms.
14. **[Auto]** (regra 14) **GIVEN** dois Play Mode seguidos sem domain reload, **THEN** nenhuma ficha mantém modificadores do anterior.
15. **[Build]** **GIVEN** um item comum com modificador de operação multiplicador, **THEN** aviso de validação. **GIVEN** um modificador para uma chave inexistente, **THEN** erro.
16. **[Play]** Nível 0: depois de equipar a espada do chefe, Victor percebe sem olhar números que o golpe tira mais vida do inimigo comum; no inventário, o detalhamento mostra a parcela da espada.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Quantos pontos de primário por nível e se há redistribuição. | GDD de Experiência e nível (28) | VS |
| Crítico existe? Hoje o multiplicador extra vem do ponto fraco (15/21), não de chance aleatória. Recomendação: sem crítico aleatório (combina com "sem loot aleatório"). | GDD do Dano (15) | Ao escrever o 15 |
| Chaves de elemento finais (fogo, gelo, raio, veneno) dependem da gramática de magia. | GDD da Magia (22) / Criação de magia (42) | VS |
| Mana regenera sozinha ou só por ação? | GDD da Magia (22) | VS |
