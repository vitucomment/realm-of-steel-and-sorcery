# Inventário

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 1 (O mundo é a fonte do poder): "alguns chefes e inimigos únicos dão equipamento e magias"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; sem peso, sem durabilidade e sem limite de espaço, como mandam os anti-pilares; cada item é um troféu com origem registrada)

## Summary

Guarda o que o jogador possui. Cada entrada é uma **instância** de um item definido à mão no Banco de dados (6), com quantidade (para itens empilháveis) e um estado próprio opcional (memória da arma, forja, a partir do VS). Sem peso, sem durabilidade e sem limite de espaço. Registra de onde cada item veio (o chefe que o deixou cair). Oferece adicionar, remover, consultar e avisar mudanças; o Equipamento (36) equipa a partir dele. No MVP: lista simples, aberta com pausa.

> **Quick reference** — Layer: `Core` · Priority: `MVP` · Key deps: `Banco de dados (6)`

## Overview

O Inventário é a mochila do jogador, sem os limites que transformam a mochila em tarefa. O conceito proíbe peso e durabilidade, e o Pilar 1 faz de cada item uma conquista desenhada à mão; um teto de espaço só obrigaria a jogar troféus fora. Por isso o inventário do jogo é ilimitado e organizado por **categoria** (armas, armaduras, acessórios, consumíveis, materiais, itens de missão), não por grade. *(Emenda de 2026-12-24, lacuna apontada por design/ux/inventario.md:)* a categoria acessórios fica **reservada para o Nível 2**: nenhum sistema do MVP, do VS ou do Nível 1B tem acessório, e o Equipamento (36) não tem espaço para ele (regra 3).

Cada coisa guardada é uma **instância de item**: um ID de instância único, o ID da definição no Banco de dados (6), uma quantidade (só para empilháveis, como consumíveis e materiais) e um **estado de instância** opcional. O estado existe porque algumas armas mudam com o uso: a arma com memória (40) e a forja de alma (38) guardam progresso numa instância específica. Duas espadas iguais são duas instâncias. A instância também guarda a **origem**: o ator ou o evento que a deu e quando. É o que permite ao inventário dizer "Espada do Capitão, tomada do Capitão da Arena".

O inventário não equipa nada sozinho: o Equipamento modular (36) mantém os espaços de equipamento e referencia instâncias deste inventário. Ele também não decide o que cai: o Loot (37) entrega o item, e o inventário guarda. No MVP, a tela é uma lista simples por categoria, aberta por Tab ou I, que pausa o jogo (Bootstrap 59). A tela completa com comparação de atributos chega com os Menus (51, VS).

## Player Fantasy

A mochila é a parede de troféus de um caçador. Cada item ali tem nome, dono anterior e história curta: "tomada do Capitão da Arena". O jogador nunca abre o inventário para decidir o que jogar fora, só para decidir o que vestir.

O momento de referência: depois de derrotar o chefe do Nível 0, Victor pega a armadura dele com "segurar E" (pegar e equipar, Loot 37). A peça vai direto para o corpo. A peça antiga não some: está no inventário, na categoria armaduras, com a origem "equipamento inicial".

Serve o **Pilar 1 (O mundo é a fonte do poder)**: "alguns chefes e inimigos únicos dão equipamento e magias". O inventário guarda a origem para que esse poder continue tendo lugar e história.

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Economy/loot/crafting, mais a lente Foundation:
- *economy-designer:* sem moeda e sem venda no MVP; nada a balancear em fluxo. A partir do VS, consumíveis e materiais têm fontes e drenos (forja, comerciantes), definidos nos GDDs deles. O inventário só conta.
- *systems-designer:* instâncias com ID estável desde o MVP (o save do VS depende disso); empilhamento só para definições marcadas `empilhavel`.
- *ux-designer:* sem grade e sem gerenciamento de espaço. Ordenação padrão "mais recente primeiro" dentro da categoria; o item novo é marcado até ser visto.
- *Tensões decididas (delegadas a Igris):* (1) **Sem limite de espaço** (anti-pilar "sem limite de peso", estendido a espaço). (2) **Itens de missão não podem ser descartados.** (3) **Descartar existe, mas sem destruir troféus únicos**: itens com a marca `unico` vão para um baú de guarda no santuário (VS) em vez de sumirem. No MVP não há descarte.

### Core Rules

1. **Um inventário por jogador.** Inimigos não têm inventário: o que vestem é definido pelo Equipamento (36) e o que deixam cair pelo Loot (37).
2. **Instância de item.** Cada entrada tem: `id_instancia` (único e estável na campanha, nunca reaproveitado), `id_definicao` (ID `item.*` do Banco 6), `quantidade` (≥ 1), `estado` (dados opcionais, com esquema do sistema dono) e `origem` (ID do ator ou evento, momento de jogo).
3. **Definição de item (campos donos do 35).** O esquema base do tipo `item` no Banco (6) tem: `categoria` (arma, armadura, acessorio, consumivel, material, missao), `empilhavel` (sim/não), `pilha_max` (padrão 999 para empilháveis), `unico` (sim/não), `nome_chave`, `descricao_chave`, `icone`. Os campos de equipamento (espaço, malha, modificadores) são do Equipamento (36).
   - *(Emenda de 2026-12-24, lacuna apontada por design/ux/inventario.md.)* **`acessorio` é valor reservado até o Nível 2.** A faixa de `categoria` que este GDD declara ao Banco (6, regra 7: "valor fora da faixa que o GDD dono declarou" é erro) é, até o Nível 2, `arma, armadura, consumivel, material, missao`. Uma definição com `categoria = acessorio` reprova na validação e bloqueia o build, então o Loot (37), o Debug (56) e o inventário inicial nunca entregam acessório. O valor continua no esquema para não mudar o formato da definição nem do save quando o Nível 2 o liberar, junto com o espaço no Equipamento (36). Motivo: nenhum GDD do MVP ao Nível 1B usa acessório; criar um espaço agora custaria malha, máscara, comparação e conteúdo sem nenhum item para ocupá-lo.
4. **Adicionar.** `adicionar(id_definicao, quantidade, origem, estado?)`:
   - empilhável: soma à pilha existente da mesma definição sem estado, até `pilha_max`; o excesso abre nova pilha;
   - não empilhável: cria uma instância por unidade;
   - publica "item adicionado" com as instâncias criadas ou alteradas.
5. **Remover.** `remover(id_instancia, quantidade)` tira a quantidade; a instância some quando chega a 0. Instâncias equipadas (36) não podem ser removidas: o pedido falha e informa o motivo. Itens de categoria `missao` só saem por ordem do sistema de missões (VS).
6. **Consultar.** Por instância, por definição (quantidade total), por categoria e por tag. Leituras não alocam além da lista pedida.
7. **Sem limites de capacidade.** Nenhum teto de peso, espaço ou quantidade total. O único limite é `pilha_max` por pilha.
8. **Item novo.** Instâncias adicionadas ganham a marca `novo` até aparecerem na tela do inventário. O HUD (50) mostra um aviso curto ao pegar.
   - *(Emenda de 2026-12-24, lacuna apontada por design/ux/inventario.md.)* **Operação `marcar_vistas(ids)`.** Recebe uma lista de `id_instancia` e põe `novo = falso` em cada uma. É a única operação que limpa `novo`.
   - **Quem chama e quando:** a tela do inventário (Presentation), **na primeira vez que a entrada aparece na área visível da lista** durante uma abertura da tela (seguindo a spec de UX, estado "Item novo"). Receber foco não é a condição, aparecer na tela é: uma entrada exibida e nunca focada também foi vista. A tela junta as entradas que apareceram e faz **no máximo uma chamada por quadro**. Rolar ou trocar de aba que traz entradas novas à vista gera nova chamada só com elas. Entrada fora da área visível (abaixo da rolagem, ou em aba não aberta) continua `novo`.
   - **Regras:** a operação é idempotente: um ID que já não é novo não muda nada. Um ID inexistente (instância removida) é ignorado sem erro e o log de desenvolvimento registra o ID. A operação não mexe em `equipada`, `quantidade`, `estado` nem na ordem "mais recente primeiro". **Não publica evento**: `novo` é marca de apresentação, e a tela, que chamou, já sabe o que mudou. É o que permite à spec de UX manter o selo "● novo" visível até a tela fechar, a partir da cópia local do view model. Na próxima abertura, a consulta já devolve `novo = falso`.
   - **Fora da tela:** pegar e equipar (Loot 37), o aviso do HUD e o Debug (56) nunca chamam `marcar_vistas`.
9. **Eventos.** "Item adicionado", "item removido" e "estado de instância mudou", com o ID da instância. A UI lê por view model.
10. **Abrir a tela.** O gesto "inventário" (Input 1) pede pausa ao Bootstrap (59), motivo "menu de jogo", e abre a tela. Fechar retira o pedido.
11. **Tela do MVP.** Lista por categoria (abas), com ícone, nome, quantidade, marca de novo e origem; ação "equipar" em armas e armaduras (envia ao Equipamento 36); comparação simples do atributo principal (dano ou vida) entre o item selecionado e o equipado (lido dos Atributos 58 e da definição). A tela completa é dos Menus (51, VS).
12. **Inventário inicial.** A definição `atributos.jogador.<classe>` aponta para uma lista `inventario_inicial` de definições, adicionadas com origem "equipamento inicial" ao nascer.
13. **Persistência (VS).** O inventário registra no Save/load (9) uma seção própria com versão de formato (nota TD B1): lista de instâncias com todos os campos da regra 2. IDs de definição aposentados são resolvidos pelos apelidos do Banco (6) ao carregar.
14. **Sem estado estático.** Instância criada pelo Bootstrap; nada estático.

### States and Transitions

Uma instância existe de sua adição até sua remoção. Duas marcas independentes descrevem seu uso. `novo` começa verdadeiro e só a primeira exibição da entrada na tela do inventário limpa essa marca (pela operação `marcar_vistas` da regra 8, emenda de 2026-12-24, lacuna apontada por design/ux/inventario.md). `equipada` começa falso, fica verdadeiro ao ocupar um espaço e volta a falso na retirada ou substituição. Pegar e equipar diretamente pode deixar as duas marcas verdadeiras. Um pedido pendente não altera nenhuma delas. Remover exige `equipada = falso` (regra 5).

### Interactions with Other Systems

| Sistema | Entra no 35 | Sai do 35 | Dono da interface |
|---|---|---|---|
| Banco de dados (6) | Definições `item.*`; esquema base do tipo `item` | — | 6 (regras); 35 (campos base) |
| Loot (37) | `adicionar` com origem (ator do chefe) | Instâncias criadas (para pegar e equipar) | 35 (API) |
| Equipamento (36) | Marca "equipada" por instância | Instâncias de arma e armadura | 35 (API); 36 (espaços) |
| Input (1) / Bootstrap (59) | Gesto "inventário"; pausa | Pedido de pausa "menu de jogo" | 59 |
| Atributos (58) | — | — (a tela lê valores do 58 para comparar) | 58 |
| HUD (50) | — | Evento "item adicionado" (aviso) | 35 |
| Menus (51, VS) | Ações da tela completa | Listas por view model | 35 |
| Tela do inventário do MVP (Presentation) | `marcar_vistas(ids)` (regra 8; emenda de 2026-12-24, lacuna apontada por design/ux/inventario.md) | Listas por categoria com `novo` e `equipada` | 35 |
| Save/load (9, VS) | Seção carregada | Seção salva | 9 (contrato); 35 (conteúdo) |
| Forja (38), Armas com memória (40) (VS+) | `estado` da instância | — | sistema dono do estado |
| Debug (56) | Dar item por ID | Painel do inventário | 56 |

## Formulas

### F1. Distribuição em pilhas

The pilhas formula is defined as:

`pilhas_novas = ceil( max(0, q − espaço_livre) / pilha_max )`, com `espaço_livre = pilha_max − quantidade da pilha existente sem estado` (0 se não houver)

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| q | — | inteiro | ≥ 1 | Quantidade adicionada |
| pilha_max | — | inteiro | 1–9999 | Da definição. Padrão 999 |

**Output Range:** ≥ 0 pilhas novas. **Example:** pilha existente de 990 poções, pilha_max 999, adiciona 25 → 9 completam a pilha (999) e **1** pilha nova com 16.

### F2. Custo de operações

The custo_inventario formula is defined as:

`adicionar/remover = O(k)` em média, com índices por instância e definição e k instâncias criadas, alteradas ou removidas. Para uma operação unitária, k = 1. A consulta por categoria é `O(n_categoria)`. Meta com 2000 instâncias de partida, uma alteração unitária ou uma consulta que devolva 300 entradas por vez, ≤ 0,05 ms por operação.

**Example:** 2000 instâncias, consulta "armaduras" com 300 → lista de 300 em ≤ 0,05 ms.

*(Emenda de 2026-12-24, lacuna apontada por design/ux/inventario.md.)* `marcar_vistas(ids) = O(k)`, com k = número de IDs da chamada (busca pelo índice de instância), sem alocação. Meta: k ≤ 20 (as entradas que cabem na área visível da lista) em ≤ 0,05 ms, dentro do orçamento da mesma tela. **Example:** abrir a aba Armaduras com 12 entradas visíveis → uma chamada com 12 IDs, ≤ 0,05 ms.

## Edge Cases

- **Se o Loot entrega uma definição inexistente**: o Banco (6) resolve apelidos; se continuar inexistente, o item não é adicionado e o Debug registra erro com o ID. O build já bloqueia isso na validação.
- **Se pedirem para remover uma instância equipada**: falha com o motivo "equipada"; a UI mostra "desequipe antes".
- **Se adicionar um empilhável com estado** (ex.: material marcado, futuro): abre instância própria; não mistura com a pilha sem estado.
- **Se uma definição muda de `empilhavel` entre versões** (VS, save antigo): ao carregar, pilhas de um item que deixou de ser empilhável viram instâncias separadas; o inverso junta instâncias sem estado. Registrado no log de migração do 9.
- **Se a quantidade passaria de `pilha_max`**: F1 abre novas pilhas; nunca perde unidades.
- **Se o jogador abre o inventário durante a Derrota ou o carregamento**: o gesto não existe nesses mapas (Bootstrap 59); nada acontece.
- **Se o jogador abre o inventário no meio de um golpe**: o pedido de pausa congela o mundo no mesmo quadro (59); o golpe continua ao fechar. Equipar uma arma com o jogo pausado no meio de uma ação: o Equipamento (36) adia a troca visual e de modificadores até o ator voltar ao estado Livre (regra do 36).
- **Se a origem do item é um ator que não existe mais**: a origem guarda o ID e o nome-chave no momento da coleta; não depende do ator vivo.
- **Se o inventário inicial lista um item duplicado**: adicionado duas vezes (duas instâncias, ou pilha somada); aviso de validação.
- *(Emenda de 2026-12-24, lacuna apontada por design/ux/inventario.md.)* **Se um item novo chega com a tela aberta** (no MVP só pelo Debug 56, porque o mundo está pausado): a entrada entra com `novo = verdadeiro`, no topo da aba (mais recente primeiro), e o foco não se move. Se a entrada aparece na área visível, a tela a inclui na chamada de `marcar_vistas` do quadro seguinte; o selo continua visível até fechar. Se cai fora da área visível ou numa aba que não está aberta, continua `novo` e a aba mostra "Aba com novidade".
- *(Emenda de 2026-12-24.)* **Se uma pilha empilhável já vista recebe mais unidades**: a soma não reabre `novo` na pilha existente; só pilhas novas abertas por F1 nascem `novo`. O aviso do HUD (50) ao pegar continua acontecendo.
- *(Emenda de 2026-12-24.)* **Se `marcar_vistas` recebe um ID removido no mesmo quadro**: ignorado sem erro (regra 8); as demais entradas da chamada são marcadas.
- *(Emenda de 2026-12-24.)* **Se uma definição de categoria `acessorio` chega ao catálogo** (validação pulada no Editor): a validação do Banco (6) já reprova no build. Em tempo de jogo, `adicionar` com essa definição falha, o item não entra e o log registra o ID, como na definição inexistente.

## Dependencies

**Upstream:**
- *Obrigatória:* Banco de dados (6): definições e esquema do tipo `item`.
- *Suave:* Bootstrap (59): pausa ao abrir a tela. Input (1): gesto "inventário". Atributos (58): comparação na tela.

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| Equipamento modular (36) | Obrigatória | Instâncias e marca "equipada" |
| Loot (37) | Obrigatória | `adicionar` com origem |
| HUD (50) | Suave | Aviso de item novo |
| Menus (51, VS), Save/load (9, VS), Forja (38), Armas com memória (40), Missões | Obrigatória | API, seção salvável, estado de instância |
| Debug (56) | Suave | Dar item por ID |

*(Emenda de 2026-12-24, lacuna apontada por design/ux/inventario.md.)* A tela do inventário do MVP (`design/ux/inventario.md`) é a única chamadora de `marcar_vistas`. O Banco (6) aplica a faixa de `categoria` da regra 3, que reprova `acessorio` até o Nível 2. Nenhuma mudança é pedida ao 6: a regra 7 dele já valida "valor fora da faixa que o GDD dono declarou".

**Bidirecionalidade:** o índice lista 36 e 51 dependendo do 35. O GDD do Banco (6) já cita o 35 como dono do esquema `item`. O Input (1) já mapeia o gesto "inventário". O Bootstrap (59) já pausa nos menus de jogo. 37, 50 e 56 devem citar o 35.

## Tuning Knobs

| Knob | Padrão | Faixa segura | Efeito | Interage com |
|---|---|---|---|---|
| pilha_max (padrão do tipo) | 999 | 99–9999 | Só organização; sem efeito de jogo | F1 |
| Duração do aviso de item novo no HUD | 2,5 s | 1–5 s | Legibilidade do pegar | HUD (50) |
| Ordenação padrão | mais recente primeiro | — | Achar o drop do chefe | UI |

Este sistema quase não tem números de jogo por design: o valor dos itens vem do Equipamento (36) e dos Atributos (58).

*(Emenda de 2026-12-24, lacuna apontada por design/ux/inventario.md.)* A emenda não cria knob: o momento de limpar `novo` ("primeira aparição na área visível") é regra, não ajuste. A reserva de `acessorio` muda no Nível 2 por emenda deste GDD e do 36, não por knob.

## Visual/Audio Requirements

Ícones de item no estilo da art bible (UI: ícones pintados, silhueta legível em 64 px; a raridade lida pelo acabamento: fosco → polido → gravado → emissivo, art bible princípio 2). Som curto ao pegar (evento genérico "item pego" ao Áudio 52), com variante para itens `unico`.

## Game Feel

- **Pegar é imediato:** o item aparece na lista no mesmo quadro em que o Loot entrega.
- **Nunca "inventário cheio".**
- **A origem é parte da recompensa:** o nome do chefe aparece junto do item.

## UI Requirements

Tela do MVP (regra 11): lista por abas de categoria, navegação por teclado e controle (foco inicial na primeira aba), ícone, nome, quantidade, marca de novo, origem, ação "equipar" e comparação do atributo principal. Textos com folga de +30% para localização. Abrir e fechar no mesmo gesto. **Debug (56):** dar item por ID, listar instâncias com origem e estado.

> 📌 **UX Flag — Inventário**: este sistema tem requisitos de UI. Na fase de Pre-Production, rodar `/ux-design` para a tela do inventário do MVP antes das histórias de implementação.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Tipo `item`, apelidos | Banco de dados (6) | Regras 3, 13 | Designed (2026-12-24) |
| Pausa por menu de jogo | Bootstrap (59) | Regra 10 | Designed (2026-12-24) |
| Gesto "inventário" | Input (1) | Regra 10 | Designed (2026-12-24) |
| Comparação de atributos | Atributos (58) | Regra 11 | Designed (2026-12-24) |
| Espaços de equipamento, troca adiada | Equipamento (36) | Regras 5, 11; Edge Cases | Designed (2026-12-24) |
| Pegar e equipar, origem | Loot (37) | Regra 4; Player Fantasy | Designed (2026-12-24) |
| Sem peso, sem durabilidade | Game concept (anti-pilares) | Regra 7 | Aprovado |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = EditMode com catálogo de teste; **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** pilha de 990 com pilha_max 999, **WHEN** adiciona 25, **THEN** pilhas de 999 e 16.
2. **[Auto]** (regra 4) **GIVEN** duas espadas iguais adicionadas, **THEN** duas instâncias com `id_instancia` diferentes.
3. **[Auto]** (regra 2) **GIVEN** um item adicionado pelo Loot com origem `ator.chefe_arena`, **THEN** a instância guarda a origem e o nome-chave do chefe.
4. **[Auto]** (regra 5) **GIVEN** uma instância equipada, **WHEN** `remover`, **THEN** falha com motivo "equipada" e o inventário não muda.
5. **[Auto]** (regra 7) **GIVEN** 5000 instâncias adicionadas, **THEN** nenhuma falha por capacidade.
6. **[Auto]** (regra 9) **GIVEN** um view model assinando o inventário, **WHEN** um item é adicionado, **THEN** exatamente um evento com as instâncias novas.
7. **[Auto]** (regra 12) **GIVEN** o guerreiro nascendo, **THEN** o inventário tem os itens de `inventario_inicial` com origem "equipamento inicial".
8. **[Auto]** (regra 10) **WHEN** o gesto "inventário" é recebido em Jogando, **THEN** o Bootstrap recebe pedido de pausa "menu de jogo"; ao fechar, o pedido é retirado.
9. **[Auto]** (F2) **GIVEN** 2000 instâncias antes de cada teste, **THEN** adicionar uma instância, remover uma instância e consultar uma categoria de 300 entradas custam ≤ 0,05 ms cada, medidos separadamente.
10. **[Auto]** (regra 14) **GIVEN** dois Play Mode seguidos sem domain reload, **THEN** o segundo começa só com o inventário inicial.
11. **[Play]** Nível 0: Victor derrota o chefe, pega a armadura, abre o inventário e acha a peça antiga com a origem "equipamento inicial" e a nova com o nome do chefe, sem ajuda.
12. **[Auto]** **GIVEN** jogador Livre, **WHEN** segura E sobre a couraça sem abrir o inventário, **THEN** `novo` e `equipada` são verdadeiros e remover falha. Exibir a entrada limpa apenas `novo`. Desequipar limpa apenas `equipada` e permite remover.

*(Critérios 13 a 16: emenda de 2026-12-24, lacuna apontada por design/ux/inventario.md.)*

13. **[Auto]** (regra 8, `marcar_vistas`) **GIVEN** três instâncias A, B e C com `novo = verdadeiro`, **WHEN** `marcar_vistas([A, B])`, **THEN** A e B ficam `novo = falso`, C continua verdadeiro, `equipada`, `quantidade` e a ordem não mudam e nenhum evento do inventário é publicado. **WHEN** `marcar_vistas([A, id_removido])` logo depois, **THEN** nada muda, não há erro e o log de desenvolvimento registra `id_removido`.
14. **[Auto]** (regra 8, momento da chamada) **GIVEN** a aba Armaduras com 30 entradas novas e 12 cabendo na área visível, **WHEN** a tela abre nessa aba e fica parada um quadro, **THEN** há exatamente uma chamada de `marcar_vistas` com os 12 IDs visíveis e as outras 18 continuam `novo`. **WHEN** o testador rola até o fim, **THEN** as 18 restantes são marcadas, no máximo uma chamada por quadro, e, ao fechar e reabrir, nenhuma das 30 mostra o selo.
15. **[Auto]** (Edge Case, item novo com a tela aberta) **GIVEN** a tela aberta na aba Armas, **WHEN** o Debug adiciona uma arma, **THEN** ela aparece no topo com `novo = verdadeiro`, o foco não se move e, no quadro seguinte, ela é marcada como vista. **WHEN** o Debug adiciona uma armadura, **THEN** a armadura continua `novo` até a aba Armaduras ser aberta.
16. **[Build]** (regra 3, reserva de `acessorio`) **GIVEN** uma definição `item.*` com `categoria = acessorio`, **WHEN** a validação do Banco (6) roda, **THEN** erro "valor fora da faixa" com o caminho da definição e o build bloqueado. **GIVEN** `categoria = armadura`, **THEN** passa.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Baú de guarda para itens `unico` descartados (santuário). | GDD de Interação e coleta (27) / Santuários | VS |
| Moeda existe? Comerciantes? | economy-designer | VS (vila libertada) |
| Consumíveis no combate (poção): atalho próprio ou slot? | GDD do Ataque (12) / Input (1) | Ao escrever o 12 |
