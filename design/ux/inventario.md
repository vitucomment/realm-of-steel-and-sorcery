# UX Spec: Inventário (tela do MVP)

> **Status**: Draft (autoria autônoma por delegação, aguardando validação do dono)
> **Author**: Victor + ux-designer (autoria delegada; decisões tomadas pela sessão orquestradora em nome do dono)
> **Last Updated**: 2026-12-24
> **Journey Phase(s)**: Nível 0 (MVP), logo depois de pegar o equipamento do chefe; uso recorrente sempre que o jogador pega uma peça. **Lacuna:** não existe `design/player-journey.md` (ver Open Questions).
> **Platform Target**: PC (Windows). Teclado e mouse como entrada principal; controle (layout Xbox) com todas as ações desta tela mapeadas desde o MVP (o projeto aceita controle parcial no MVP, mas esta tela não usa essa folga). Sem toque.
> **Template**: UX Spec
> **Densidade**: thorough
> **Escopo e prioridade**: Inventário (35), Equipamento (36) e Loot (37) são **MVP** no `design/gdd/systems-index.md` (Nível 0: "1 chefe que deixa equipamento que o jogador pega e veste"). A arquitetura-mestre (`docs/architecture/architecture.md`, linha de corte) deixa **Equipamento, Loot e Inventário fora do primeiro corte jogável**: esta tela só entra em implementação depois desse corte, ainda dentro do MVP. A tela completa (atributos detalhados, árvore, grimório) é dos Menus (51, Vertical Slice) e não está aqui.
> **Arquitetura**: UI Toolkit de runtime (**ADR-013 pendente**); eventos de inventário, de atributos e de equipamento entregues pelos canais de passo `IStepEventSink<T>` (ADR-008), com flush no `LateUpdate` quando o jogo está pausado. Todo nome de API da Unity aqui está marcado **a verificar (ADR-013)**.
>
> **Fontes (aprovadas; esta spec não as contradiz, conflitos vão para Open Questions)**: `design/gdd/inventario.md` (35, fonte principal), `design/gdd/equipamento-modular-visivel.md` (36), `design/gdd/loot-desenhado.md` (37), `design/gdd/atributos-modificadores-e-recursos.md` (58), `design/gdd/bootstrap-e-estados-de-jogo.md` (59), `design/gdd/input-e-controlador-do-jogador.md` (1), `design/accessibility-requirements.md` (nível do projeto: Basic (decisão de 2026-12-24); esta tela supera o Basic em escala de texto e movimento reduzido), `design/ux/interaction-patterns.md` (padrões citados pelo nome), `design/art/art-bible.md` (3.4, 4.6, 7).

---

## Purpose & Player Need

**O jogador chega a esta tela querendo ver o que tomou e decidir o que vestir.**

A tela serve três objetivos, em ordem de importância:

1. **Vestir a peça nova** e ver, antes de confirmar, se ela é melhor que a atual no atributo que importa (dano para arma, vida para armadura). Inventário regra 11; Loot UI Requirements ("comparação rápida").
2. **Reconhecer o troféu**: cada item mostra de onde veio ("Origem: Capitão da Arena"). A origem é parte da recompensa (Inventário, Game Feel) e serve o Pilar 1 (O mundo é a fonte do poder).
3. **Achar a peça antiga**, que não some ao trocar (Inventário, Player Fantasy): o jogador precisa confiar que pode voltar atrás.

O que dá errado sem esta tela ou com ela difícil: o "segurar E" do Loot equipa direto, mas quem só tocou E (pegar sem equipar, que é também a alternativa de acessibilidade a segurar, `design/accessibility-requirements.md`, Motor) fica sem forma de vestir a peça. Sem comparação, o jogador veste às cegas, contra a regra dos Atributos (58, Game Feel): "o jogador nunca investe num número que não muda nada sem saber".

O que a tela **não** é: não é gerenciamento de espaço (sem peso, sem limite, sem grade; anti-pilares), não tem descarte no MVP (Inventário, tensão 3) e não tem uso de consumível (Open Questions do 35).

---

## Player Context on Arrival

| Pergunta | Resposta |
|---|---|
| Primeiro contato | Nível 0, durante a luta contra o inimigo comum ou logo depois do chefe. O jogador pode abrir o inventário a qualquer momento em Jogando (o inventário inicial já tem a espada e o peito iniciais, Inventário regra 12). |
| O que fazia antes | Na maioria das vezes: acabou de matar alguém e pegou um item com toque em E (aviso "Pegou: …" no HUD). Às vezes: está no meio da luta e abre para ler ou trocar de arma; o mundo congela no mesmo quadro (Bootstrap regra 8). |
| Estado emocional | Pós-vitória, curioso e com pressa boa ("o que eu ganhei?"). Em combate, tenso, mas sem pressão de tempo: a pausa é total. A tela pode assumir leitura calma, sem cronômetro. |
| Voluntário ou enviado | Sempre voluntário. O jogo nunca abre o inventário sozinho. |
| Frequência | Curta e repetida: abrir, olhar a peça nova, equipar ou não, fechar. Meta de 3 ações para o caso principal (abrir, equipar, fechar). |

**Mapeamento de jornada:** sem `design/player-journey.md`, a fase foi inferida do GDD 35 (momento de referência) e do escopo do Nível 0 no índice de sistemas.

---

## Navigation Position

Esta tela fica em: **Jogando (gameplay) → Inventário**, aberta pelo gesto "inventário" (Tab ou I / View). É um destino de primeiro nível dentro de Jogando, sempre alcançável enquanto o estado for Jogando, e não alcançável em Carregando, Derrota ou Erro (o gesto não existe nesses mapas, Inventário Edge Cases).

No MVP há uma única entrada. Não abre a partir do menu de pausa (o mapa de gameplay está desligado ali, então Tab não chega; ver Open Questions sobre a pilha de menus). Nos Menus (51, VS) ela vira uma aba da tela completa e esta spec será revisada.

Na pilha de telas (padrão **Empurrar / Voltar / Substituir tela**), o Inventário é a primeira tela empurrada sobre o jogo; pode empurrar no máximo um Diálogo modal por cima (no MVP, nenhum modal é aberto por esta tela; ver States).

---

## Entry & Exit Points

**Entradas**

| Entry Source | Trigger | Player carries this context |
|---|---|---|
| Gameplay (Jogando, sem pausa ativa) | Gesto "inventário": Tab ou I (teclado) / View (controle), Input regra 7 | Estado de ação do jogador (Livre ou Em ação, Frame data 5); itens com marca `novo`; esquema de entrada ativo |
| Gameplay com pausa por perda de foco ou controle desconectado | Não abre: o menu de pausa ou o mapa de interface já está ativo e Tab não chega ao mapa de gameplay | — |
| Carregando / Derrota / Erro | Não abre (gesto inexistente nesses estados) | — |

**Saídas**

| Exit Destination | Trigger | Notes |
|---|---|---|
| Gameplay | Tab ou I / View (mesmo gesto que abre, Inventário UI Requirements) | Retira o pedido de pausa "menu de jogo"; o mundo volta do mesmo quadro em que parou. Trocas pendentes aplicam-se no primeiro passo Livre (36 regra 3). |
| Gameplay | Esc / B (padrão **Voltar / Cancelar**: fecha a tela do topo) | Igual ao anterior. **Esc não abre o menu de pausa** a partir do inventário: fecha só o inventário. Um segundo Esc, já no jogo, abre a pausa (o Edge Case "aperto fresco" do Input regra 10 impede que o mesmo aperto faça as duas coisas). |
| Gameplay | Botão "Fechar" visível no cabeçalho (mouse) | Igual. |
| Erro / Encerrando | Transição forçada do Bootstrap (prioridade da regra 7 do 59) | Todos os pedidos de pausa são retirados ao sair de Jogando (59, Modificador Pausado); a tela é destruída sem animação. |

**Mudanças irreversíveis**: nenhuma. Equipar e desequipar são reversíveis dentro da mesma tela. Não há descarte no MVP.

---

## Layout Specification

### Information Hierarchy

Ordem decidida a partir do GDD 35 (regra 11, Player Fantasy) e do 36 (UI Requirements):

| Prioridade | Informação | Onde | Por quê |
|---|---|---|---|
| 1 | Item focado: nome, ícone grande, **comparação do atributo principal** com o equipado no mesmo espaço | Painel de detalhe (direita) | É a decisão da tela ("vestir ou não") |
| 2 | Lista da categoria ativa: ícone, nome, quantidade, marca **novo**, marca **equipado** | Lista (esquerda) | Achar a peça nova e a antiga |
| 3 | Origem do item ("Origem: Capitão da Arena") | Linha curta na entrada e completa no painel | Troféu (Pilar 1) |
| 4 | Ação disponível e tecla atual ([F] Equipar, [R] Desequipar, com o ícone do esquema ativo) | Rodapé do painel de detalhe | Affordance explícita, sem menu escondido |
| 5 | O que está equipado agora, por espaço | Faixa "Equipado agora" no topo do painel | Contexto da comparação; atende 36 UI Requirements ("espaços com a peça atual") |
| 6 | Categoria ativa e categorias com novidade | Barra de abas (topo) | Orientação |
| 7 | Descrição do item e demais modificadores | Painel, abaixo da comparação | Descoberta, não decisão |
| 8 | Posição na lista ("3 / 12"), dicas de tecla de aba e de fechar | Rodapé da lista, pontas da barra de abas, cabeçalho | Orientação secundária |

### Layout Zones

**Arranjos considerados:**

- **(A) Duas colunas em tela cheia** (lista à esquerda, painel à direita, fundo opaco). Simples, máximo espaço para texto. Esconde o personagem: a troca de silhueta (36, Game Feel "conquista no corpo") só é vista depois de fechar.
- **(B) Duas colunas com janela central (escolhido).** Lista à esquerda (~38% da largura), painel de detalhe à direita (~32%), faixa central (~30%) **sem painel**, mostrando a cena congelada escurecida a 40% (contra 60% atrás dos painéis). Como equipar com o jogo pausado aplica a troca fora do passo (ADR-008, "equipamento trocado pelo menu") e a malha já está pré-carregada (36 regra 10), o jogador pode ver o próprio personagem mudar de peito ou de arma sem fechar a tela, quando a câmera o enquadra. Custo: nenhuma câmera ou render extra; só layout.
- **(C) Lista única com detalhe em modal.** Rejeitada: o detalhe deixaria de ser fixo, contra o padrão **Painel de detalhe (substitui Tooltip)**, e somaria uma ação a cada comparação.

**Por que (B):** mantém o painel fixo do padrão, serve o Pilar 1 no momento de maior recompensa (a peça do chefe mudando o corpo) e não custa nada técnico. **Regra de colapso:** quando a largura disponível não comporta lista ≥ 560 px e painel ≥ 480 px (em pixels de 1080p) mais 240 px de janela, por resolução (1280×720) ou por escala de texto ≥ 130%, a janela central encolhe até zero e o layout vira (A). Nada de texto cede espaço à janela: a janela é o que sobra.

**Zonas (1920×1080, escala 100%):**

| Zona | Posição | Conteúdo | Interativa |
|---|---|---|---|
| Z1 Cabeçalho | Topo, largura total, ~72 px | Título "Inventário" (fonte de título, art bible 7.A), dica "[Tab] Fechar" e botão "Fechar" | Só o botão Fechar (mouse); não entra na navegação espacial |
| Z2 Barra de abas | Abaixo do cabeçalho, largura total, ~64 px | 6 abas de categoria + dicas Q ‹ › E / LB ‹ › RB nas pontas | Sim (região própria, troca por atalho ou clique) |
| Z3 Lista | Esquerda, ~38% | Entradas da categoria ativa, rolagem, posição "n / total" no rodapé | Sim (região principal) |
| Z4 Janela central | Centro, ~30% | Cena congelada (sem UI) | Não |
| Z5 Painel de detalhe | Direita, ~32% | Faixa "Equipado agora", detalhe do item focado, comparação, botões de ação | Só os botões de ação (região própria) |

Margem de segurança de 5% nas bordas, como o HUD (HUD 50 regra 1). Âncoras relativas; resoluções suportadas de 1280×720 a 2560×1440, 16:9 e 16:10 (art bible 7.B).

### Component Inventory

| Zona | Componente | Conteúdo | Interativo | Padrão |
|---|---|---|---|---|
| Z1 | Título | "Inventário" | Não | — (tipografia de título, art bible 7.A) |
| Z1 | Botão Fechar | "Fechar" + ícone da tecla atual (Tab / View) | Sim (mouse; teclado e controle usam o gesto) | **Botão (Secundário)** |
| Z2 | Barra de categorias | Armas, Armaduras, Acessórios, Consumíveis, Materiais, Missão | Sim | **Barra de abas** (6 abas, o máximo do padrão) com o selo "Aba com novidade" |
| Z3 | Lista | Entradas da categoria, ordem "mais recente primeiro" (Inventário, Tuning Knobs) | Sim | **Contêiner de rolagem** + **Item de lista** |
| Z3 | Entrada | Ícone 64 px, nome, "×12" se empilhável, selo "novo", ícone de equipado, linha "Origem: …" | Sim | **Entrada de inventário** (estados Populado, Novo, Equipado, Focado, Item de missão) + estado novo **Troca pendente** (ver abaixo) |
| Z3 | Posição | "3 / 12" | Não | Exigência do **Item de lista** (Accessibility) |
| Z3 | Estado vazio | Ícone da categoria + mensagem + sub-mensagem | Não | **Estado vazio** (textos já definidos no padrão) |
| Z5 | Faixa "Equipado agora" | Seis linhas curtas: Arma, Elmo, Peito, Luvas, Calças, Botas → nome da peça ou "— vazio" | Não (somente leitura no MVP) | — (componente de exibição; sem padrão novo) |
| Z5 | Detalhe | Ícone 128 px, nome completo, "Categoria · Espaço", "Origem: …", comparação, outros modificadores, descrição, motivo de ação indisponível | Não | **Painel de detalhe (substitui Tooltip)** |
| Z5 | Botão Equipar | "Equipar" + ícone da tecla (F / X) | Sim | **Botão (Secundário)** (já listado no catálogo para "Inventário (equipar)") |
| Z5 | Botão Desequipar | "Desequipar" + ícone da tecla (R / Y) | Sim | **Botão (Secundário)**; o atalho R / Y é um mapeamento novo (ver Open Questions) |
| Z5 | Linha de estado da ação | "Será equipado ao fim da ação", "Já equipado", "Este item não se equipa" etc. | Não | **Estado de erro** (linha "Erro leve") e **Confirmação de sucesso** |

**Extensões propostas à biblioteca de padrões** (não redefinidas aqui; a adicionar em `design/ux/interaction-patterns.md` pela próxima revisão da biblioteca):
- **Entrada de inventário, estado "Troca pendente"**: ícone de ampulheta à esquerda do nome, no lugar do ícone de equipado, e texto "Será equipado ao fim da ação" no painel. Nunca só cor.
- **Mapa de interface, "ação terciária da tela"**: R / Y / botão na tela. Usada aqui para Desequipar.

### ASCII Wireframe

1920×1080, escala de texto 100%, esquema Teclado+Mouse, foco na primeira entrada da aba Armaduras, jogador Livre.

```
┌──────────────────────────────────────────────────────────────────────────────────────────┐
│ INVENTÁRIO                                                        [Tab] Fechar   (Fechar)│ Z1
├──────────────────────────────────────────────────────────────────────────────────────────┤
│ [Q] ‹  Armas │ Armaduras ● │ Acessórios │ Consumíveis │ Materiais │ Missão  › [E]        │ Z2
│              ═══════════                                                                  │
├────────────────────────────────────┬─────────────────────┬───────────────────────────────┤
│▌[ícone] Couraça do Capitão  ● novo │                     │ EQUIPADO AGORA                │
│▌        Origem: Capitão da Arena   │                     │ Arma    Espada curta          │
│ [ícone] ⛨ Gibão de couro           │   (cena congelada,  │ Peito   Gibão de couro        │
│         Origem: Equipamento inicial│    personagem       │ Elmo    — vazio               │
│                                    │    visível quando   │ Luvas   — vazio  (…)          │
│                                    │    enquadrado)      ├───────────────────────────────┤
│                                    │                     │ [ícone 128]                   │
│                                    │                     │ Couraça do Capitão            │
│                                    │                     │ Armadura · Peito              │
│                                    │                     │ Origem: Capitão da Arena      │
│                                    │                     │                               │
│                                    │                     │ Vida máx.   +80               │
│                                    │                     │ ▲ +50 em relação a            │
│                                    │                     │   Gibão de couro (+30)        │
│                                    │                     │                               │
│                                    │                     │ Brasão raspado no peito. …    │
│                                    │                     │                               │
│ 1 / 2                              │                     │ ( [F] Equipar )               │
└────────────────────────────────────┴─────────────────────┴───────────────────────────────┘
  Z3 lista                             Z4 janela central     Z5 painel de detalhe
```

Legenda: `▌` barra de foco de 4 px (Item de lista focado); `●` selo de novidade (forma + texto "novo"); `═══` sublinhado de 4 px da aba ativa; `⛨` ícone de equipado. Com o foco no Gibão (equipado), o painel mostra "Equipado" em texto, o botão Equipar desabilitado com "Já equipado" e o botão "( [R] Desequipar )".

---

## States & Variants

| State / Variant | Trigger | What Changes |
|---|---|---|
| **Default** | Abrir com itens na aba Armas | Foco na aba Armas e na primeira entrada (padrão **Gestão de foco**, linha "Tela abre": inventário abre na primeira aba e no primeiro item; Inventário UI Requirements). Painel mostra o item focado. |
| **Aba vazia** | Categoria sem itens (comum no MVP: Acessórios, Consumíveis, Materiais, Missão) | Lista mostra o **Estado vazio** do padrão ("Nenhum [acessório] ainda" + "O que o inimigo veste, ele deixa cair."; Missão: "Nenhum item de missão"). Foco fica na barra de abas (Gestão de foco, "Elemento destruído / lista vazia"). Painel: estado "Vazio" do **Painel de detalhe** ("Escolha um item"); botões de ação ocultos. Rodapé "0 / 0" omitido. |
| **Inventário inteiro vazio** | Só por debug (o inventário inicial nunca é vazio, regra 12) | Igual a Aba vazia em todas as abas. Sem erro. |
| **Item novo** | Entrada com marca `novo` | Selo "● novo" (forma + texto). A marca é limpa **nos dados** na primeira exibição da entrada na área visível da lista (Inventário regra 8 e AC 12), mas o selo **continua visível até a tela fechar**, para que o jogador o veja. Na próxima abertura, não aparece mais. A aba que contém entradas ainda não exibidas mostra o selo "Aba com novidade". |
| **Item equipado focado** | Entrada com `equipada = verdadeiro` | Painel mostra "Equipado" em texto e a parcela da peça na ficha ("Sua vida máx.: 180 · desta peça: +80", Atributos UI Requirements). Equipar desabilitado com o motivo "Já equipado"; Desequipar disponível. Sem linha de comparação. |
| **Item equipável focado, espaço ocupado** | Arma ou armadura não equipada | Comparação do atributo principal com a peça do mesmo espaço (ver Interaction Map, regra de comparação). Equipar disponível. Desequipar oculto. |
| **Item equipável focado, espaço vazio** | Ex.: elmo com o espaço Elmo vazio | Comparação contra 0: "▲ +12 (espaço vazio)". Equipar disponível. |
| **Item não equipável focado** | Consumível, material, missão; **acessório** (sem espaço no 36, ver Open Questions) | Sem comparação. Equipar visível e desabilitado com o motivo "Este item não se equipa" (padrão **Entrada de inventário**, Ações). |
| **Item de missão focado** | Categoria `missao` | Ícone de selo (padrão **Entrada de inventário**). Sem ações. |
| **Troca pendente** | Equipar ou desequipar com o jogador Em ação (inventário aberto no meio de um golpe; 36 regra 3) | Entrada pedida ganha o ícone de ampulheta; painel mostra "Será equipado ao fim da ação" (36 Edge Cases) ou "Será retirado ao fim da ação". A peça antiga mantém o ícone de equipado até a troca se aplicar. Pedir outra peça para o mesmo espaço substitui a pendência (a mais recente vale, 36). |
| **Equipar falhou** | O 36 descarta o pedido na revalidação (F1) | Linha de estado no painel: "Não foi possível equipar: [motivo]" + som UI Erro (padrão **Estado de erro**, linha "Erro leve"). Nenhum ícone muda. Não abre modal (o motivo nunca exige decisão no MVP). |
| **Equipar confirmado** | "equipamento mudou" do 36 para a instância pedida | Ícone de equipado passa à entrada nova e sai da antiga no mesmo quadro + som UI Sucesso (padrão **Confirmação de sucesso**). Faixa "Equipado agora" atualiza. Na volta ao jogo, o HUD repete o Aviso "Equipado: …". |
| **Lista longa** | Mais entradas do que cabem | Barra de rolagem visível; foco puxa a rolagem (padrão **Contêiner de rolagem**). Sem teto de itens (Inventário regra 7). |
| **Item adicionado com a tela aberta** | Só por debug no MVP (o mundo está pausado) | A entrada aparece no topo da aba (mais recente primeiro) com o selo novo; o foco **não** se move. |
| **Esquema Controle** | Último dispositivo usado foi o controle (Input regra 3) | Ícones de tecla trocam para LB/RB, X, Y, View no mesmo quadro; o foco não se move (Gestão de foco, "Troca de esquema"). |
| **Escala de texto 130–150%** | Opção de escala (VS; o layout já suporta desde o MVP) | Janela central colapsa (regra de colapso); nomes longos na lista quebram em até 2 linhas e depois cortam com reticências; o painel sempre mostra o nome completo. Linhas da faixa "Equipado agora" quebram em 2 linhas se preciso. |
| **720p** | Resolução 1280×720 | Layout (A) sem janela central; abas mostram ícone + rótulo só na aba ativa se os 6 rótulos não couberem (ver Localization). |
| **Movimento reduzido** | Opção de acessibilidade | Ver Transitions: tudo por fade ≤ 100 ms ou corte. |
| **Carregando** | Não existe | Os dados já estão em memória (inventário e definições); a tela não carrega nada assíncrono (padrão **Estado de carregamento**, linha "Componente: não previsto"). Se um ícone não estiver carregado, mostra a silhueta genérica da categoria (ver Open Questions sobre o ícone ausente). |
| **Controle desconecta com a tela aberta** | Input regra 12 | A tela continua aberta; o esquema passa ao teclado e os ícones trocam. O pedido de pausa "controle" se soma ao "menu de jogo"; ao fechar o inventário, o jogo continua pausado se o pedido "controle" ainda estiver ativo (Bootstrap regra 8). Interação com o menu de pausa: Open Questions. |
| **Janela perde o foco** | Bootstrap regra 16 | Nada muda na tela; o pedido "foco" se soma ao "menu de jogo". |

**Ações destrutivas:** nenhuma no MVP. O padrão **Diálogo de confirmação** fica reservado para o descarte do VS (itens `unico` vão para o baú de guarda do santuário, Inventário tensão 3).

---

## Interaction Map

Mapeando interações para: **teclado, mouse e controle** (Platform Target). O mapa de interface base é o da biblioteca (Overview, "Mapa de entrada de interface"); esta seção só lista o que esta tela faz com ele.

**Regiões de navegação** (padrão **Gestão de foco**, "Navegação espacial"): Barra de abas (só por atalho e clique), Lista, Botões de ação do painel. → da Lista vai aos botões; ← dos botões volta à entrada que estava focada. A faixa "Equipado agora", o detalhe e a janela central não recebem foco.

| Componente | Ação | Teclado | Mouse | Controle | Feedback imediato | Resultado |
|---|---|---|---|---|---|---|
| Tela | Abrir | Tab ou I | — | View | Mundo congela no mesmo quadro (59); placa entra (Transitions) | Pedido de pausa "menu de jogo" ao Bootstrap; mapa de interface ativo |
| Tela | Fechar | Tab, I ou Esc | Botão "Fechar" | View ou B | Placa sai; som UI Cancelar (`som.ui.voltar`) | Retira o pedido de pausa; trocas pendentes seguem para o próximo Livre |
| Barra de abas | Aba anterior / próxima | Q / E (com volta nas pontas) | Clique na aba | LB / RB | Fade do conteúdo 120 ms; som UI Aba | Troca a categoria; foco vai à primeira entrada da aba (ou à última focada nesta abertura); aba vazia → foco fica na barra |
| Lista | Mover foco | ↑/↓ ou W/S (repetição 400/80 ms; sem volta do fim ao começo) | Hover move o foco | D-pad ↑/↓ ou analógico esquerdo | Barra de foco 4 px em 80 ms; som UI Foco (máx. 1 a cada 60 ms) | Painel de detalhe atualiza (fade 80 ms) |
| Lista | Rolar sem mover foco | — | Roda do mouse | Analógico direito | Barra de rolagem se move | Nenhum |
| Lista | Passar aos botões | → ou D | — (clique direto no botão) | D-pad → | Foco no primeiro botão habilitado | — |
| Entrada | Ativar | Enter ou Espaço | Clique duplo (clique simples só foca) | A | Escurecimento 60 ms; som UI Foco (ativar não executa ação) | **Nenhuma ação de jogo** (regra do padrão **Item de lista**: no inventário, equipar é ação secundária explícita) |
| Entrada / Botão Equipar | Equipar | F (de qualquer região) | Clique no botão "Equipar" | X (de qualquer região) | Pressão 60 ms; som UI Confirmar — Secundário; depois UI Sucesso na confirmação ou UI Erro na falha | Pedido `equipar(jogador, id_instancia)` ao 36. Livre: aplicado na hora (fora do passo, ADR-008). Em ação: Troca pendente |
| Entrada / Botão Desequipar | Desequipar | R (de qualquer região) | Clique no botão "Desequipar" | Y (de qualquer região) | Igual a Equipar | Pedido `desequipar(jogador, espaco)` ao 36. Arma: o painel avisa antes, em texto fixo sob o botão, "Sem arma, você luta desarmado." (sem modal: é reversível) |
| Botões de ação | Mover entre botões | ←/→ ou A/D | Hover | D-pad ←/→ | Foco | ← no primeiro botão volta à lista |
| Botões de ação | Acionar | Enter ou Espaço | Clique (na soltura) | A | Igual a Equipar/Desequipar | Igual |
| Qualquer | Clique direito | — | Sem efeito | — | Nenhum | Nenhum (biblioteca: clique direito não volta) |
| Qualquer | Botão Menu do controle | — | — | Menu | Nenhum | Sem efeito nesta tela (ver Open Questions) |
| Ação indisponível | F/X ou R/Y quando a ação não se aplica | F, R | Botão desabilitado não reage ao clique | X, Y | Som UI Erro (suave); motivo já visível no painel | Nenhum pedido enviado |

**Por que Equipar não é a ativação da linha:** o padrão **Item de lista** decide que Enter/A na entrada do inventário não executa ação; equipar fica numa tecla própria e sempre rotulada no painel. Isso evita equipar por engano ao navegar com A (o mesmo botão que confirma tudo) e mantém a tecla visível como affordance. *Custo aceito:* um aperto de tecla diferente para quem esperava Enter.

**Por que Desequipar tem tecla própria (R / Y) em vez de alternar com F:** com um único botão que alterna Equipar ↔ Desequipar, um aperto duplo em F equiparia e logo retiraria a peça. Teclas separadas tornam o erro impossível. *Alternativa considerada:* segurar F para desequipar, rejeitada por somar um gesto de segurar (acessibilidade, Motor: alternativas a segurar).

**Regra de comparação (painel de detalhe):**

1. **Atributo principal** por categoria: arma → `dano_fisico`; armadura → `vida_max` (Inventário regra 11: "dano ou vida"). Se a peça não modifica a chave principal, compara o **primeiro modificador** da sua definição (ver Open Questions sobre um campo de dados próprio).
2. **Referência**: a peça equipada no **mesmo espaço** (36 regra 1); espaço vazio = 0.
3. **Valor comparado**: o valor do modificador na definição de cada peça (não o valor final da ficha). Formato: "Vida máx. +80" e, na linha abaixo, "▲ +50 em relação a Gibão de couro (+30)". Igual: "= sem diferença". Pior: "▼ −10 …". **Sempre seta e sinal em texto, nunca só cor** (padrão **Painel de detalhe**, Accessibility).
4. **Peça equipada focada**: mostra o valor final atual da ficha e a parcela da peça (Atributos UI Requirements e AC 16 do 58: "o detalhamento mostra a parcela da espada").
5. Os demais modificadores da peça aparecem listados como texto, sem comparação, no MVP.
6. Marcas "no limite" e "excedente" dos Atributos (58 Edge Cases) aparecem ao lado do valor final quando existirem; no MVP nenhuma chave comparada tem limite alcançável (`dano_fisico` e `vida_max` só têm mínimo).

---

## Data Requirements

A tela é **somente leitura** sobre os dados de jogo; as únicas escritas são **pedidos** a sistemas donos. A UI nunca guarda estado de jogo: guarda só o view model (última cópia recebida por evento, ADR-008) e o estado local de tela (aba ativa, entrada focada, rolagem).

| Data | Source System | Read / Write | Notes |
|---|---|---|---|
| Lista de instâncias por categoria (`id_instancia`, `id_definicao`, `quantidade`, `novo`, `equipada`, `origem`) | Inventário (35), consulta por categoria (regra 6) | Read | Consulta na abertura e na troca de aba; atualizações por evento `ItemChanged` (ADR-008). Consulta de 300 entradas ≤ 0,05 ms (35 F2). |
| Ordem "mais recente primeiro" | Inventário (35), momento da `origem` | Read | Ordenação feita na Presentation sobre a lista recebida (ou pelo 35; ver Open Questions de API) |
| Definição: `nome_chave`, `descricao_chave`, `icone`, `categoria`, `empilhavel`, `unico` | Banco de dados (6), campos base do 35 | Read | Textos localizados pela chave |
| Definição de equipável: `espaco`, `modificadores`, `marca_fonte` | Banco de dados (6), campos do 36 | Read | `marca_fonte` pode compor a descrição |
| Origem: nome-chave do ator ou evento | Inventário (35), regra 2 e Edge Case "ator que não existe mais" | Read | Guardado na coleta; não depende do ator vivo |
| Equipamento atual do jogador por espaço | Equipamento (36), `equipamento_atual` (regra 11) | Read | Faixa "Equipado agora" e referência da comparação; atualiza pelo evento "equipamento mudou" |
| Troca pendente por espaço | Equipamento (36) | Read | **Lacuna de contrato:** o 36 não expõe hoje a pendência como leitura nem devolve o resultado do pedido (aplicado / pendente / descartado com motivo). Ver Open Questions. |
| Valor final de `dano_fisico` e `vida_max` e parcelas por fonte | Atributos (58), view model (UI Requirements do 58) | Read | Só para a peça equipada focada; atualiza por `AttributeChanged` |
| Marcas "no limite" / "excedente" | Atributos (58) | Read | Exibidas se presentes |
| Esquema de entrada ativo e tecla atual de cada ação | Input (1), UI Requirements do 1 | Read | Ícones de tecla e dicas; troca no mesmo quadro |
| Escala de texto, movimento reduzido | Configurações (53, VS); valores padrão no MVP | Read | Padrão 100% e desligado no MVP |
| Pedido de pausa "menu de jogo" | Bootstrap (59) | Write (pedido) | Feito ao abrir, retirado ao fechar, pelo mesmo dono (59 regra 8) |
| Pedido equipar / desequipar | Equipamento (36) | Write (pedido) | O 36 valida (F1) e decide o momento (regra 3) |
| Marcar entradas como vistas (limpar `novo`) | Inventário (35) | Write | **Lacuna de API:** a regra 8 do 35 manda limpar `novo` na primeira exibição, mas a API listada (adicionar, remover, consultar) não tem a operação. Ver Open Questions. |

**Tempo real:** nenhum dado desta tela muda sozinho enquanto ela está aberta (o mundo está pausado). Os eventos chegam pelo flush do `LateUpdate` (ADR-008, "Fora do passo"), então equipar com o jogo pausado atualiza a tela e a faixa no mesmo quadro.

**Preocupação de arquitetura sinalizada:** nenhuma regra aqui faz a UI decidir regra de jogo. Validade de equipar, momento da troca e limpeza de `novo` são dos donos (36 e 35).

---

## Events Fired

Sem sistema de analytics no MVP: **nenhum evento de analytics é disparado, de propósito** (ver Open Questions para o analytics-engineer). Todos os eventos abaixo são pedidos a sistemas de jogo ou consumo de eventos.

**Disparados pela tela**

| Player Action | Event / Request | Payload | Receiver System | Notes |
|---|---|---|---|---|
| Abrir a tela | Pedido de pausa | motivo "menu de jogo", dono = tela do inventário | Bootstrap (59) | Congela no mesmo quadro; desliga o mapa de gameplay e liga o de interface (59 regra 11) |
| Fechar a tela | Retirar pedido de pausa | mesmo dono e motivo | Bootstrap (59) | Retirado no início da animação de saída (ver Transitions) |
| Equipar | Pedido `equipar` | ator = jogador, `id_instancia` | Equipamento (36) | **Muda estado persistente** (modificadores na ficha; seção salvável no VS, Save/load 9). O 36 publica "equipamento mudou" se aplicar; a tela só mostra "Equipado" ao receber esse evento. |
| Desequipar | Pedido `desequipar` | ator = jogador, `espaco` | Equipamento (36) | **Muda estado persistente.** Arma → conjunto desarmado (36 regra 4). |
| Entrada exibida pela primeira vez | Marcar vistas | lista de `id_instancia` exibidas neste quadro | Inventário (35) | **Muda estado persistente** (`novo`, salvo no VS). Lote por quadro, não um pedido por entrada. API a definir. |
| Trocar de aba, mover foco, rolar | Nenhum | — | — | Estado local de tela |

**Consumidos pela tela**

| Event | Owner | Effect on Screen |
|---|---|---|
| `ItemChanged` (item adicionado / removido / estado de instância mudou) | Inventário (35), canal de passo (ADR-008) | Atualiza a entrada ou insere/remove; foco segue a regra "Elemento destruído" da Gestão de foco |
| "equipamento mudou (ator, espaço, antes, depois)" | Equipamento (36) | Move o ícone de equipado, atualiza a faixa, toca UI Sucesso se foi pedido desta tela |
| Pedido descartado com motivo | Equipamento (36), mecanismo a definir | Linha de estado "Não foi possível equipar: …" + UI Erro |
| `AttributeChanged` | Atributos (58) | Atualiza valor final e parcela no painel |
| Esquema ativo mudou | Input (1) | Troca os ícones de tecla no mesmo quadro |

---

## Transitions & Animations

Todas as durações vêm das **Animation Standards** da biblioteca (peso, não elástico; ≤ 150 ms; sem quique; sem escala acima de 1,0).

| Transição | Animação | Duração | Movimento reduzido |
|---|---|---|---|
| Abrir | O mundo congela **no mesmo quadro** do aperto (59, "Pausa no mesmo quadro"). Fundo escurece (60% atrás dos painéis, 40% na janela central); lista e painel entram como placa pesada: fade + deslize de 24 px (padrão **Empurrar tela**) | 150 ms ease-out | Fade ≤ 100 ms, sem deslize |
| Fechar | Placa sai com fade + deslize de 24 px. O pedido de pausa é retirado e o mapa de gameplay religado **no início** da saída: o jogador recupera o controle sem esperar a animação; durante os 150 ms a placa não aceita entrada | 150 ms ease-out | Corte (0 ms) |
| Troca de aba | Fade do conteúdo da lista | 120 ms ease-out | Corte |
| Painel atualiza (mudança de foco) | Fade | 80 ms linear | Corte |
| Foco entra / sai | Borda e fundo (sem escala) | 80 / 60 ms | Igual (não é movimento) |
| Equipar confirmado | O ícone de equipado aparece na entrada nova no mesmo quadro do evento, sem animação de voo; a faixa troca o nome por fade | Fade 80 ms | Corte |
| Troca pendente | Ampulheta estática (sem girar) | — | Igual |
| Rolagem seguindo o foco | Padrão **Contêiner de rolagem** | 100 ms ease-out | Corte |
| Selo "novo" | Estático (sem pulso) | — | Igual |

**Risco de enjoo:** baixo. Nenhum movimento de câmera ou zoom; o único deslize é de 24 px. Nenhum elemento pisca (limite de 3 flashes por segundo, acessibilidade Visual).

**Áudio** (padrão **Sound Standards**, barramento UI, ativo na pausa): abrir sem som próprio no MVP (o congelamento já marca); UI Aba, UI Foco, UI Confirmar — Secundário, UI Sucesso, UI Erro, UI Cancelar ao fechar. O som de equipar por camada de material (36 Visual/Audio) é evento de jogo; com o jogo pausado, depende do barramento (ver Open Questions). Todo som tem par visual.

---

## Input Method Completeness Checklist

Itens do template (seção 11 de `.claude/docs/templates/ux-spec.md`). Marcado só o que o Interaction Map acima já especifica. **Touch: não suportado** (PC sem toque); bloco omitido de propósito.

**Teclado**
- [x] Todos os elementos interativos alcançáveis só pelo teclado. *Adaptação do projeto:* a navegação é **espacial por setas/WASD**, não por Tab, porque Tab abre e fecha o inventário (biblioteca, Overview, "Por que não Tab para ciclar foco"). Abas por Q/E; ações por F/R de qualquer região.
- [x] Ordem de navegação segue a leitura visual (abas → lista de cima para baixo → botões à direita).
- [x] Toda ação do mouse tem equivalente de teclado (Fechar = Tab/I/Esc; clique em aba = Q/E; clique em botão = F/R ou Enter no botão).
- [x] Foco sempre visível (borda de foco do padrão; nunca suprimida).
- [ ] Foco preso em modal: esta tela não abre modal no MVP; o mecanismo de foco preso do UI Toolkit 6.7 está em aberto na biblioteca. **Não marcado** até existir um modal aqui (VS, descarte).
- [x] Esc fecha a tela e não sai do jogo nem abre a pausa.

**Controle**
- [x] Todos os elementos alcançáveis por D-pad e analógico esquerdo.
- [x] Botões de face documentados e coerentes com a convenção (A confirma, B volta, X ação secundária, Y ação terciária, View fecha).
- [x] Nenhuma ação exige precisão de analógico (tudo discreto).
- [x] Atalhos de bumper documentados (LB/RB para abas).
- [x] Desconexão do controle com a tela aberta tratada (States). **Parcial:** a interação com o menu de pausa ao fechar depende da spec do menu de pausa (Open Questions).

**Mouse**
- [x] Hover definido para todos os interativos (hover move o foco único).
- [x] Alvos ≥ 44 × 44 px em 1080p (entradas ≥ 72 px de altura por causa do ícone de 64 px; botões pela linha de base da biblioteca).
- [x] Clique direito definido: sem efeito.
- [x] Roda do mouse definida na lista (rola sem mover o foco). O painel de detalhe não rola no MVP (ver Localization: o texto deve caber); se uma descrição não couber a 150%, o painel vira **Contêiner de rolagem** e a roda rola o painel sob o cursor.

---

## Accessibility

Nível do projeto: **Basic (decisão de 2026-12-24)** (`design/accessibility-requirements.md`); esta tela supera o Basic em escala de texto e movimento reduzido. A linha de base de todo controle de menu da biblioteca vale aqui sem repetição; abaixo, o que é específico desta tela.

| Requisito | Como esta tela cumpre | Fonte |
|---|---|---|
| Só teclado | Interaction Map completo por teclado; mouse opcional | Acessibilidade, Motor ("Jogo completo só com teclado e mouse", MVP) |
| Só controle | Toda ação mapeada no controle já no MVP | Motor ("só com controle", meta VS; esta tela cumpre antes) |
| Texto mínimo | Nomes de item e rótulos ≥ 24 px; origem, descrição e comparação ≥ 20 px em 1080p a 100%; linhas ≤ ~70 caracteres no painel | Visual, "Tamanho mínimo de texto — menus", fase MVP (inventário) |
| Escala de texto 100–150% | Layout suporta 150% desde o MVP com a regra de colapso e quebra de nomes; nenhum controle focável escondido | Visual, "Escala de texto" (exposta no VS) |
| Contraste | Texto principal #E6DCC6 e secundário #A89F8C sobre #1C1E22 (art bible 4.6). Fundo dos painéis **opaco**; o texto nunca fica sobre a cena. O par #A89F8C/#1C1E22 dá ≈ 6,4:1 sobre #1C1E22 pelos hex; confirmar nas cores finais | Visual, "Contraste — texto de UI" |
| Nada só por cor | Novo = selo de ponto + texto "novo"; equipado = ícone de escudo + texto "Equipado" no painel; pendente = ampulheta + texto; aba ativa = sublinhado + placa; comparação = seta + sinal + número; raridade (VS) = moldura + nome do nível | Auditoria de cor (linhas "Marca de item novo", "Item equipado na lista", "Raridade") — esta spec fecha as duas linhas "(a definir)" do MVP |
| Flashes | Nenhum elemento pisca; selo e ampulheta estáticos | Visual, "Limite de flashes" |
| Movimento reduzido (opcional, Basic; não bloqueante) | Deslizes viram fade ≤ 100 ms ou corte (Transitions) | Visual, "Modo de movimento reduzido" |
| Alternativa a segurar | A tela é a alternativa: pegar com toque (Loot) + Equipar aqui substitui o "segurar E" | Motor, "Alternativas a segurar" |
| Tempo de leitura | Nada na tela some sozinho; a tela não tem tempo limite; o mundo está pausado | Cognitivo, "Tempo de leitura" |
| Remapeamento | Ícones e dicas mostram a tecla **atual** (Input UI Requirements). No MVP as teclas são fixas (Input regra 14); a proteção "o mouse sempre navega e o clique sempre confirma" já vale | Motor, "Remapeamento total" |
| Leitor de tela | Fora do escopo (Basic); nome acessível de cada controle = rótulo visível (Equipar, Desequipar, nome do item, nome da aba) | Known Intentional Limitations |
| Carga cognitiva | Uma decisão por vez (o item focado), comparação já calculada, sem menus aninhados, sem contexto escondido | Cognitivo |

**Lacuna de nível:** nenhuma. O nível Basic está definido.

---

## Localization Considerations

Folga de layout: **+30%** para todo texto (Inventário UI Requirements). O guia de UX recomenda considerar +40% para idiomas como alemão e francês; os idiomas-alvo do projeto não estão definidos (Open Questions).

| Elemento | Máximo em pt-BR (100%) | Comportamento ao estourar | Prioridade |
|---|---|---|---|
| Rótulos das 6 abas ("Consumíveis" é o mais longo, 11 caracteres) | 12 caracteres cada, numa linha | Abas passam a ícone + rótulo **só na aba ativa**; o rótulo completo das inativas aparece no nome acessível | **ALTA** (6 rótulos numa linha é o elemento mais frágil, sobretudo em 720p e a 150%) |
| Nome do item na lista | 32 caracteres numa linha | Quebra em 2 linhas; depois reticências. Nome completo sempre no painel | **ALTA** (nomes de item de chefe são longos: "Couraça do Capitão da Arena") |
| Linha de origem na lista | "Origem: " + 28 caracteres | Reticências; completa no painel | Média |
| Botões "Equipar" / "Desequipar" | 12 caracteres + ícone da tecla | Botão cresce na horizontal; os dois botões empilham se não couberem lado a lado | **ALTA** (botões não podem cortar texto) |
| Linha de estado ("Será equipado ao fim da ação") | 40 caracteres | Quebra em até 2 linhas | Média |
| Comparação ("▲ +50 em relação a Gibão de couro (+30)") | 2 linhas | O nome da peça de referência pode ir para uma terceira linha | Média |
| Faixa "Equipado agora" (rótulo do espaço + nome) | 8 + 24 caracteres | Nome quebra em 2 linhas | Média |
| Descrição | ≤ 280 caracteres em pt-BR | Contêiner de rolagem no painel (caso de exceção) | Baixa |

**Textos com concordância:** a origem usa o formato neutro "Origem: [nome]" em vez de "Tomada do/da [nome]", para não depender do gênero do nome em pt-BR nem de outras línguas (o GDD 35 usa "tomada do Capitão da Arena" como texto de fantasia, não como formato fixo; ver Open Questions).

**Números:** quantidades inteiras com "×" ("×12"); valores de atributo inteiros com sinal explícito (+, −); separador decimal e de milhar pela cultura ativa se algum valor fracionário aparecer (nenhum no MVP).

**Ícones de tecla:** vêm do Input (nome da tecla atual); o texto da tecla também precisa de localização para teclados não QWERTY (nome físico vs. nome do layout; ver Open Questions).

---

## Acceptance Criteria

Verificáveis por um testador sem ler outro documento. Evidência de UI: captura retida em `production/qa/evidence/` de cada estado marcado **[Tela]** (padrão do projeto para histórias de UI). **[Auto]** = teste automático; **[Manual]** = verificação manual; **[Play]** = playtest.

**Desempenho**
- [ ] **[Auto]** GIVEN Jogando a 60 fps com 2000 instâncias no inventário e 300 na aba Armas, WHEN o jogador aperta Tab, THEN o tempo de jogo para no mesmo quadro do aperto e o primeiro quadro com a tela visível ocorre no máximo 1 quadro depois (≤ 33 ms do aperto); nenhum quadro passa de 16,7 ms durante a abertura (perfilador).
- [ ] **[Auto]** GIVEN a tela aberta com 2000 instâncias, WHEN o testador segura ↓ por 5 s na lista, THEN nenhum quadro passa de 16,7 ms e não há alocação de memória por quadro na navegação (perfilador).

**Navegação, entrada e saída**
- [ ] **[Manual]** Tab, I e View abrem a tela em Jogando; Tab, I, View, Esc, B e o botão Fechar fecham. Esc fecha o inventário e **não** abre o menu de pausa; um segundo Esc já no jogo abre a pausa.
- [ ] **[Manual]** Na Derrota, em Carregando e com o menu de pausa aberto, Tab e I não abrem a tela.
- [ ] **[Manual]** Ao abrir, o foco está na aba Armas e na primeira entrada da lista; a borda de foco está visível.
- [ ] **[Manual]** Q/E e LB/RB trocam de aba com volta nas pontas (Missão → E → Armas); ↓ na última entrada não volta ao topo.
- [ ] **[Manual]** Ao fechar no meio de um golpe e soltar todas as teclas, nenhum Q, E, F ou X apertado no menu vira parry, interação ou golpe no jogo (aperto fresco).

**Propósito central (equipar e comparar)**
- [ ] **[Tela]** GIVEN o guerreiro com o peito inicial de +30 de vida, WHEN foca a Couraça do Capitão (+80), THEN o painel mostra "Vida máx. +80" e "▲ +50 em relação a [peito inicial] (+30)", com seta e sinal visíveis.
- [ ] **[Manual]** GIVEN o jogador Livre, WHEN aperta F com a couraça focada, THEN no mesmo quadro: o ícone de equipado passa à couraça e sai do peito antigo, a faixa "Equipado agora" mostra a couraça e toca o som de sucesso; o peito antigo continua na lista com "Origem: Equipamento inicial".
- [ ] **[Manual]** GIVEN o mesmo cenário, com a câmera enquadrando o personagem em 1920×1080 a 100%, THEN a troca de peito é visível na janela central sem fechar a tela.
- [ ] **[Manual]** GIVEN o inventário aberto no meio de um golpe, WHEN equipa uma arma, THEN a entrada mostra a ampulheta e o painel "Será equipado ao fim da ação"; ao fechar, a arma troca quando o golpe termina e o HUD mostra "Equipado".
- [ ] **[Manual]** Apertar F duas vezes rápido sobre uma peça não equipada deixa a peça equipada (o segundo F toca o som de erro e não desequipa).
- [ ] **[Manual]** Com uma arma equipada focada, R desequipa; o painel mostrava antes "Sem arma, você luta desarmado."; a faixa mostra "Arma — vazio".
- [ ] **[Manual]** Com um consumível, material, item de missão ou acessório focado, o botão Equipar aparece desabilitado com o motivo em texto e F não envia pedido.
- [ ] **[Play]** Nível 0: Victor derrota o chefe, pega a armadura com toque em E, abre o inventário, equipa a peça e acha a peça antiga com a origem "Equipamento inicial", sem ajuda e em no máximo 3 ações depois de abrir (cobre o AC 11 do Inventário 35).

**Estados vazio e novo**
- [ ] **[Tela]** A aba Acessórios sem itens mostra ícone, "Nenhum acessório ainda" e "O que o inimigo veste, ele deixa cair."; o foco fica na barra de abas e o painel mostra "Escolha um item".
- [ ] **[Manual]** Um item pego e ainda não visto mostra "● novo" na entrada e o selo na aba; depois de exibido, o selo permanece até fechar a tela e não aparece na próxima abertura.

**Acessibilidade**
- [ ] **[Tela]** Em 1080p a 100%, nomes e rótulos medem ≥ 24 px de corpo e origem/descrição ≥ 20 px; nenhuma linha do painel passa de 75 caracteres.
- [ ] **[Tela]** Em 1280×720 e em 1920×1080 com escala de texto 150%, nenhum texto corta ou se sobrepõe, nenhum controle focável fica escondido e a janela central colapsa.
- [ ] **[Manual]** Toda a tela é operável só com teclado e, separadamente, só com controle.
- [ ] **[Tela]** Em escala de cinza, "novo", "equipado", "pendente", aba ativa e direção da comparação continuam distinguíveis (forma e texto).
- [ ] **[Manual]** (opcional, Basic; não bloqueia o gate) Com movimento reduzido, nenhuma transição desta tela tem deslize; só fade ≤ 100 ms ou corte (revisão em vídeo).
- [ ] **[Manual]** Medição de contraste: texto principal e secundário sobre o fundo do painel ≥ 4,5:1 nas cores finais.

---

## Open Questions

| # | Pergunta | Dono | Resolver até | Status |
|---|---|---|---|---|
| 1 | **Lacuna:** não existe `design/player-journey.md`. A fase de jornada e o estado emocional desta tela foram inferidos do GDD 35 e do escopo do Nível 0. Autorar a partir de `.claude/docs/templates/player-journey.md` e revisar as seções Player Context e Navigation Position. | ux-designer + game-designer | Pre-Production | Aberta |
| 2 | **Escopo e sequência:** o índice de sistemas põe 35, 36 e 37 no MVP; a arquitetura-mestre os deixa fora do primeiro corte jogável. Confirmar com o producer que esta tela entra depois desse corte e antes do playtest do Nível 0 (AC 11 do 35 depende dela). | producer | Planejamento do sprint pós-corte | Aberta |
| 3 | **APIs a verificar (ADR-013):** `ListView` virtualizada, `ScrollTo` (rolar até o foco), `TabView` ou barra própria, eventos de navegação e foco único (hover = foco), troca de ícones por esquema, e o layout com regra de colapso por largura em USS. | ui-programmer | ADR-013 | Aberta |
| 4 | **API do 35 para limpar `novo`:** a regra 8 manda limpar a marca na primeira exibição, mas a API do 35 lista só adicionar, remover e consultar. Proposta: `marcar_vistas(ids)` em lote, chamada pela Presentation. Precisa de emenda no GDD 35. | economy-designer (dono do 35) + lead-programmer | Antes da história da tela | Aberta |
| 5 | **Resultado do pedido de equipar:** o 36 diz que "avisa a UI do motivo" ao descartar um pedido e não expõe a troca pendente como leitura. A tela precisa de (a) resultado síncrono ou evento "aplicado / pendente / descartado(motivo)" e (b) consulta "pendente por espaço". Definir o contrato (ADR do Equipamento ou emenda ao 36). | game-designer (36) + lead-programmer | Antes da história da tela | Aberta |
| 6 | **Acessórios sem espaço:** o 35 tem a categoria `acessorio`, mas o 36 define só seis espaços (arma, elmo, peito, luvas, calças, botas). Esta spec trata acessório como não equipável no MVP. Acessórios ganham espaço no VS ou a categoria sai? | game-designer | VS (Menus 51) | Aberta |
| 7 | **Atributo principal por item:** esta spec usa `dano_fisico` para arma e `vida_max` para armadura, com o primeiro modificador como reserva. O 36 F3 admite peça de armadura que dá "equivalente em defesa". Criar campo de dados `atributo_principal` na definição do item? | systems-designer + game-designer | Antes do conteúdo do Nível 0 | Aberta |
| 8 | **Mapeamento novo:** "ação terciária da tela" (R / Y / botão) para Desequipar e o estado "Troca pendente" da Entrada de inventário não existem na biblioteca. Adicionar a `design/ux/interaction-patterns.md`. Conferir também que R (Contramágica) e Y (golpe forte) apertados ao fechar não disparam no jogo (aperto fresco). | ux-designer + qa-tester | Próxima revisão da biblioteca | Aberta |
| 9 | **Foco inicial:** o GDD 35 e a biblioteca mandam abrir na primeira aba (Armas). A fantasia de referência (pegar a armadura do chefe e abrir para achá-la) sugere abrir na aba do item novo mais recente. Medir no playtest do AC 11 do 35; se o jogador demorar a achar a peça, propor emenda. | ux-designer | Primeiro playtest do Nível 0 | Aberta |
| 10 | **Som de equipar com o jogo pausado:** o som por camada de material (36) é evento de jogo; o barramento de jogo está ativo na pausa? Se não, tocar a variante no barramento UI ao equipar pelo menu. | audio-director | Antes da história da tela | Aberta |
| 11 | **Pilha de menus:** controle desconectado com o inventário aberto (pedido "controle" ativo ao fechar), botão Menu dentro do inventário (hoje sem efeito) e abrir o inventário a partir do menu de pausa dependem da spec do menu de pausa, que ainda não existe. | ux-designer | `/ux-design` do menu de pausa | Aberta |
| 12 | **Prévia do valor final:** comparar o valor final da ficha "se equipar" (e não só o modificador) pede um cálculo hipotético nos Atributos (58). Fica para a tela completa dos Menus (51)? | systems-designer | VS | Aberta |
| 13 | **Contraste e fontes:** o par #A89F8C sobre #1C1E22 dá ≈ 6,4:1 pelos hex; confirmar nas cores finais; as fontes e licenças estão NOT DECIDED (art bible 7.A), o que afeta todas as medições de tamanho e as larguras de Localization. | art-director | Antes do VS (contraste antes da história da tela) | Aberta |
| 14 | **Idiomas-alvo e folga:** o GDD 35 fixa +30%; o guia de UX sugere +40% para alemão e francês. Definir idiomas e, se preciso, subir a folga. Nome da tecla em teclados não QWERTY. | localization-lead + producer | Antes do VS | Aberta |
| 15 | **Janela central e câmera:** o personagem só aparece na janela central se a câmera o enquadrar (com trava, pode estar fora do centro). Aceitar "mostra o que estiver" ou pedir à Câmera (2) um enquadramento ao abrir o inventário? | ux-designer + game-designer (2) | Primeiro playtest do Nível 0 | Aberta |
| 16 | **Formato da origem:** "Origem: [nome]" foi escolhido por neutralidade de gênero e localização. Revisão de tom pelo narrative-director (o GDD usa "tomada do Capitão da Arena" como texto de fantasia). | narrative-director | Antes do conteúdo do Nível 0 | Aberta |
| 17 | **Retomar o jogo no início da saída:** o controle volta no início da animação de saída (150 ms). Validar no playtest que o mundo se mexendo sob a placa que sai não incomoda. | ux-designer | Primeiro playtest do Nível 0 | Aberta |
| 18 | **Analytics:** nenhum evento de analytics no MVP. O analytics-engineer quer métricas desta tela (tempo aberto, equipar por menu vs. "segurar E")? | analytics-engineer | VS | Aberta |
| 19 | **Ícone ausente:** se um ícone de item não estiver carregado, a tela usa a silhueta genérica da categoria. Confirmar que os ícones entram na pré-carga da cena (36 regra 10 cobre malhas, não ícones). | technical-artist + lead-programmer | Antes da história da tela | Aberta |
