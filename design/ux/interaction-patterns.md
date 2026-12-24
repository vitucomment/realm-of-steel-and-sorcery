# Biblioteca de padrões de interação

> Orientação de autoria: `.claude/docs/templates/guidance/interaction-pattern-library-guide.md` (carregar por seção).

> **Status**: Draft (autoria autônoma por delegação, aguardando validação do dono)
> **Author**: Victor + ux-designer (autoria delegada)
> **Last Updated**: 2026-12-24
> **Version**: 0.1
> **Engine**: Unity 6.7 LTS (6000.7.1f1)
> **UI Framework**: Unity UI Toolkit de runtime (HUD e menus; ADR-013 pendente) + Input System com remapeamento (ADR-015 pendente)
> **Related Documents**:
> - `design/art/art-bible.md` — paleta de UI (4.6), formas da UI (3.4), direção de UI/HUD (7)
> - `design/accessibility-requirements.md` — compromissos de acessibilidade (nível Basic (decisão de 2026-12-24)); **toda regra de acessibilidade daqui deriva de lá**
> - `design/gdd/hud-de-combate.md` (50), `design/gdd/inventario.md` (35), `design/gdd/input-e-controlador-do-jogador.md` (1), `design/gdd/bootstrap-e-estados-de-jogo.md` (59), `design/gdd/vfx-e-particulas.md` (10), `design/gdd/audio.md` (52)
> - `design/ux/[tela].md` — specs de tela que citam estes padrões (ainda não existem: `hud.md` e a tela do inventário são as primeiras)
>
> **Template**: Interaction Pattern Library

> **Por que este documento existe**: toda spec de tela deve poder dizer "usa o padrão Botão (Primário)" em vez de reespecificar foco, pressão, teclado e áudio. Esta biblioteca é a fonte única. Quando um comportamento muda, muda aqui e vale para todas as telas.
>
> **Status dos padrões**: **Draft** (especificado, não implementado), **Stable** (implementado e validado em pelo menos uma tela), **Deprecated** (não usar em telas novas).

---

## Overview

Esta biblioteca cobre a UI de um RPG de ação em PC com teclado e mouse como entrada principal, controle parcial no MVP (completo até o gate do VS, ver acessibilidade) e sem toque. Três regras de projeto moldam todos os padrões:

1. **Peso, não elástico** (art bible 7.A): painéis entram como placa pesada, em no máximo 150 ms, **sem quique e sem escala acima de 1,0**. Por isso a tabela de animação do template foi ajustada (empurrar tela de 250 ms → 150 ms; sem "escala 1,03" no hover; sem retorno "bouncy" no clique).
2. **HUD sem interação** (HUD 50, regra 9): nada no HUD é clicável ou focável. Os padrões de HUD aqui são de **exibição**; os de menu são de **interação**.
3. **Menus de jogo pausam** (Bootstrap 59): inventário, equipamento e configurações pedem pausa; o mapa de interface do Input fica ativo e o de gameplay desligado. Nenhum padrão de menu precisa lidar com o mundo rodando por trás. A exceção prevista é a **roda de troca rápida** (decisão pré-brainstorm 8.3, art bible 7.B), que roda com o tempo desacelerado: está em Gaps.

**Mapa de entrada de interface (decisão desta biblioteca).** Aplica-se a toda tela de menu.

| Ação de UI | Teclado | Mouse | Controle |
|---|---|---|---|
| Mover foco | Setas ou WASD (espacial) | Hover move o foco | D-pad ou analógico esquerdo (espacial) |
| Confirmar | Enter ou Espaço | Clique esquerdo (na soltura) | A (sul) |
| Voltar / cancelar | Esc | Clique direito *não* volta (evita acidente) | B (leste) |
| Aba anterior / próxima | Q / E | Clique na aba | LB / RB |
| Ação secundária da tela (ex.: equipar) | F | Botão na tela | X (oeste) |
| Ação terciária da tela (ex.: desequipar) | R | Botão na tela | Y |
| Fechar o inventário | Tab ou I (mesmo gesto que abre, Inventário UI Requirements); Esc / B (padrão Voltar) | — | View; Esc / B (padrão Voltar) |
| Fechar o menu de pausa | Esc | — | Menu ou B |

*Por que não Tab para ciclar foco:* Tab abre e fecha o inventário (Input regra 7) e o inventário fecha "no mesmo gesto". Usar Tab também para foco daria dois significados à tecla na mesma tela. A navegação é espacial por setas/WASD, como em jogos de PC com suporte a controle. *Alternativa considerada:* Tab cicla foco em telas que não são o inventário — rejeitada por inconsistência entre telas. Todas as teclas acima são remapeáveis (acessibilidade, Motor), com uma proteção: **o mouse sempre navega e o clique sempre confirma**, para que um remapeamento errado nunca tranque o jogador.

*Q/E em menus:* no gameplay, Q é Defesa e E é Interagir; em menu o mapa de gameplay está desligado (Bootstrap), então não há conflito. O Edge Case "aperto fresco" do Input (regra 10) garante que Q/E apertados ao fechar o menu não viram parry ou interação.

### How to Use This Library

**Ao desenhar uma tela**: procure no índice antes de inventar. Cite o padrão pelo nome ("o botão Equipar usa Botão (Secundário)"). Se nenhum servir, proponha um padrão novo aqui antes ou junto da spec.

**Ao implementar**: a seção "Implementation Notes" traz orientação de UI Toolkit; a de "Accessibility" é inegociável. Nomes de API marcados **(a verificar)** não foram confirmados contra a documentação do 6.7.

**Ao revisar uma spec**: todo elemento interativo cita um padrão daqui ou traz a própria especificação completa. "Botão padrão" não é referência válida.

**Ao mudar um padrão Stable**: auditar os usos (buscar o nome nas specs), aprovar com o ux-designer e atualizar este documento antes ou junto da implementação.

---

## Pattern Catalog

### Pattern Catalog Index

| Pattern Name | Category | Description | Used In (Screens) | Status |
|-------------|----------|-------------|------------------|--------|
| Botão (Primário) | Input | Ação principal da tela. No máximo um visível. | Derrota (continuar), Erro (tentar de novo), Menu principal (VS), Configurações | Draft |
| Botão (Secundário) | Input | Alternativa ou cancelar. | Diálogos modais, Inventário (equipar), Configurações | Draft |
| Botão (Destrutivo) | Input | Ação irreversível; sempre abre confirmação. | Restaurar padrões, Sair do jogo, Apagar save (VS) | Draft |
| Alternador (Toggle) | Input | Liga/desliga com estado visível. | Configurações de acessibilidade, áudio, câmera | Draft |
| Controle deslizante (Slider) | Input | Valor contínuo ou em passos. | Volumes, escala de texto/UI, tremor, sensibilidade, FOV | Draft |
| Seletor (Dropdown / Select) | Input | Escolha em lista discreta. | Predefinição de cor, resolução, assistência de defesa, idioma | Draft |
| Item de lista | Layout / Input | Linha selecionável em lista vertical. | Inventário (MVP), lista de opções, Ajuda | Draft |
| Item de grade | Layout / Input | Célula em grade 2D. | **Não usado no MVP** (inventário é lista, Inventário 35) | Draft |
| Diálogo modal | Feedback / Layout | Sobreposição que exige decisão. | Confirmações, aviso de fotossensibilidade, erro | Draft |
| Diálogo de confirmação | Feedback / Layout | Modal para ação destrutiva. | Restaurar padrões, Sair, conflito de tecla | Draft |
| Aviso (Toast) | Feedback | Mensagem curta que não bloqueia. | HUD bloco Contexto ("Pegou", "Equipado") | Draft |
| Painel de detalhe (no lugar de Tooltip) | Feedback | Informação do item focado, sempre visível, sem hover. | Inventário, Configurações (descrição da opção) | Draft |
| Barra de progresso | Feedback / Layout | Progresso linear com fim definido. | Tela de carregamento | Draft |
| Captura de tecla (variante de Input Field) | Input | Campo que espera a nova tecla de uma ação. | Remapeamento (53, VS) | Draft |
| Barra de abas | Navigation | Seções de uma mesma tela. | Inventário (categorias), Configurações | Draft |
| Contêiner de rolagem | Layout | Conteúdo maior que a área visível. | Inventário, Ajuda, textos longos | Draft |
| Entrada de inventário | Game-Specific | Item da lista do inventário com estados (novo, equipado). | Inventário (35) | Draft |
| Ícone de slot de técnica | Game-Specific | Slot com recarga e tecla atual. | HUD bloco Slots | Draft |
| Barra de recurso | Game-Specific | Vida, postura (jogador, alvo, chefe) com barra de perda. | HUD blocos Jogador, Alvo, Chefe | Draft |
| Barra do chefe | Game-Specific | Nome em placa gravada, vida com marca de fase, postura. | HUD bloco Chefe | Draft |
| Marcador de trava | Game-Specific | Anel partido sobre o ponto de trava. | HUD bloco Alvo | Draft |
| Prompt de ação contextual | Game-Specific | "[E] Pegar — Couraça", com "[segurar E] Pegar e equipar" e comparação ▲/▼. | HUD bloco Contexto | Draft |
| Indicador de sinal fora da tela | Game-Specific | Forma do sinal na borda da tela, na direção do inimigo. Opcional (Basic). | HUD (VS) | Draft |
| Número de dano (opcional) | Game-Specific | Número flutuante, desligado por padrão. | Combate (VS) | Draft |
| Caixa de diálogo | Game-Specific | Fala com nome de quem fala; também é a legenda. | Diálogo (47, VS) | Draft |
| Tela de evento | Game-Specific | Placa de ≈ 2–3 s ("Chefe derrotado"), sem interação. | Fim de chefe, libertação (VS) | Draft |
| Empurrar / Voltar / Substituir tela | Navigation | Entrada e saída da pilha de telas. | Todos os menus | Draft |
| Gestão de foco | Navigation | Onde o foco vai ao abrir, fechar e mudar. | Todas as telas | Draft |
| Voltar / Cancelar | Navigation | Comportamento universal de voltar. | Todas as telas | Draft |
| Estado de carregamento | Feedback | Como cargas aparecem. | Carregando (Bootstrap 59) | Draft |
| Estado vazio | Feedback | Listas e abas vazias. | Abas do inventário | Draft |
| Estado de erro | Feedback | Como erros aparecem. | Erro (Bootstrap 59), falha de save (VS), tecla inválida | Draft |
| Confirmação de sucesso | Feedback | Como ações concluídas se confirmam. | Equipar, salvar configurações | Draft |

Removidos do índice do template por não se aplicarem: **Minimapa** (o jogo não tem; bússola fora de combate no VS, ver Gaps), **Rastreador de missão** (VS, Gaps), **Ícone de efeito de estado** (VS, Gaps), **Banner de notificação** (coberto por Aviso e Tela de evento), **UI otimista** (sem recursos online).

---

## Patterns

### Standard Control Patterns

> Referência completa: `.claude/docs/templates/guidance/interaction-pattern-library-guide-standard-controls.md`. Valores de tempo seguem as Animation Standards abaixo (já ajustadas à art bible).

**Linha de base de acessibilidade para todo controle de menu** (de `design/accessibility-requirements.md`), não repetida em cada padrão:

*Obrigatório (Basic ou GDD):*
- Operável por teclado, por mouse e por controle; foco **sempre visível** (borda mais grossa em pergaminho brilhante #F2EAD6, nunca branco-frio; art bible 4.6).
- Texto ≥ 24 px no HUD e em rótulos de controle / ≥ 20 px em texto corrido, em 1080p a 100%; escala de texto 100–150% sem cortar.
- Contraste ≥ 4,5:1 para texto e ≥ 3:1 para barras (fronteira preenchido/vazio).
- Estado nunca só por cor (forma, texto ou ícone junto).

*Opcional (acima do Basic):*
- Com **movimento reduzido**: sem deslize nem escala; só fade ≤ 100 ms ou corte.
- Alvo de clique ≥ 44 × 44 px em 1080p (não há toque, mas ajuda tremor e baixa precisão).
- Nome acessível = rótulo visível (prepara leitor de tela futuro, fora do escopo).

---

#### Botão (Primário)

**Category**: Input
**Status**: Draft
**When to Use**: a ação mais provável da tela: "Continuar" na derrota, "Tentar de novo" no erro, "Novo jogo" (VS).
**When NOT to Use**: ações alternativas, destrutivas ou que não são a intenção principal.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Default | Placa preenchida em ferro gravado #4A4D52, rótulo pergaminho #E6DCC6, borda 2 px | — | — | — | — |
| Hovered | Rótulo e borda em #F2EAD6, sem escala | Mouse sobre o botão | Foco vai para o botão (hover = foco) | 80 ms ease-out | UI Foco |
| Focused | Igual a Hovered + borda 4 px | Setas / D-pad | — | 80 ms ease-out | UI Foco |
| Pressed | Placa 10% mais escura, deslocada 1 px para baixo (peso, não escala) | Enter, Espaço, A, clique | Ação dispara **na soltura**; soltar fora cancela | 60 ms ease-in | UI Confirmar (Primário) |
| Disabled | 40% de opacidade **e** rótulo com ícone de cadeado ou texto explicativo no Painel de detalhe | — | Não foca pelo D-pad; o mouse mostra o motivo | — | — |
| Loading | Rótulo vira "…" estático (sem spinner girando com movimento reduzido) | — | Impede clique duplo | Duração da operação | — |

**Accessibility**: linha de base. Foco inicial no Primário ao abrir a tela, salvo regra da tela (ex.: confirmações focam Cancelar). Primário se distingue do Secundário por **preenchimento** (placa cheia × contorno), não só cor.

**Implementation Notes**: elemento `Button` do UI Toolkit com classes USS por estado (`:hover`, `:focus`, `:active`, `:disabled` são pseudo-classes do USS **(a verificar no 6.7)**). Transições por `transition-duration` em USS **(a verificar)**. Confirmação pelo evento de submissão de navegação do UI Toolkit (`NavigationSubmitEvent`, **a verificar**), não por leitura direta de tecla, para respeitar o remapeamento.

---

#### Botão (Secundário)

**Category**: Input
**Status**: Draft
**When to Use**: alternativa ou cancelar; "Equipar" no inventário; "Cancelar" em diálogos.
**When NOT to Use**: ação destrutiva; ação principal.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Default | Só contorno 2 px #4A4D52, fundo transparente sobre o painel, rótulo #E6DCC6 | — | — | — | — |
| Hovered / Focused | Contorno e rótulo #F2EAD6; contorno 4 px no foco | Mouse / setas / D-pad | — | 80 ms ease-out | UI Foco |
| Pressed | Fundo #1C1E22 mais escuro, 1 px para baixo | Enter, Espaço, A, clique, ou atalho da tela (F / X) | Dispara na soltura | 60 ms ease-in | UI Cancelar (se for cancelar) ou UI Confirmar (Secundário) |
| Disabled | 40% de opacidade + motivo no Painel de detalhe | — | — | — | — |

**Accessibility**: linha de base. Em diálogos, Esc/B aciona o botão "Cancelar" mesmo sem foco nele.

**Implementation Notes**: mesmo componente do Primário com classe USS `secundario`. **Posição fixa:** em pares, Primário à direita e Secundário à esquerda, em todas as telas.

---

#### Botão (Destrutivo)

**Category**: Input
**Status**: Draft
**When to Use**: "Restaurar padrões" (teclas, configurações), "Sair do jogo" sem salvar, "Apagar save" (VS).
**When NOT to Use**: ações reversíveis. Descartar item **não** é destrutivo para itens `unico` (vão ao baú, Inventário tensão 3).

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Default | Contorno 2 px com ícone de aviso (triângulo **sem** vermelho-perigo: o vermelho saturado é reservado ao combate, art bible 4.2) | — | — | — | — |
| Hovered / Focused | Contorno #F2EAD6 + ícone | — | — | 80 ms | UI Foco |
| Pressed | Como Secundário | Confirmar | **Abre o Diálogo de confirmação**; nunca executa | 60 ms | UI Aviso |

> **Regra crítica**: o Botão (Destrutivo) NUNCA executa a ação direto. Sempre abre um Diálogo de confirmação. Sem exceções.

**Accessibility**: linha de base. O caráter destrutivo é dito pelo ícone **e** pelo rótulo ("Restaurar padrões das teclas"), não pela cor.

**Implementation Notes**: a cor de alerta da UI precisa ser definida pelo art-director fora das faixas reservadas (Open Questions).

---

#### Alternador (Toggle)

**Category**: Input
**Status**: Draft
**When to Use**: opções binárias: reduzir flashes, movimento reduzido, áudio mono, correr alternado, indicador de sinal fora da tela, números de dano, reduzir sangue.
**When NOT to Use**: mais de dois estados (usar Seletor); ações de um disparo.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Desligado | Trilho vazio, pino à esquerda, **texto "Desligado"** ao lado | — | — | — | — |
| Ligado | Trilho preenchido #E6DCC6, pino à direita, **texto "Ligado"** | — | — | — | — |
| Focused | Linha inteira com borda de foco | Setas / D-pad | — | 80 ms | UI Foco |
| Alternando | Pino desliza (ou troca seca com movimento reduzido) | Enter, Espaço, A, clique; ←/→ também alternam | Aplica **na hora** (pré-visualização viva quando possível, ex.: tremor) | 100 ms ease-out | UI Alternar Liga / Desliga |

**Accessibility**: linha de base. Estado sempre em texto. A linha inteira (rótulo + controle) é o alvo de clique.

**Implementation Notes**: `Toggle` do UI Toolkit **(a verificar)** com classe USS. Valor gravado pelas Configurações (53) ao sair da tela, não a cada clique.

---

#### Controle deslizante (Slider)

**Category**: Input
**Status**: Draft
**When to Use**: volumes (0–100%), escala de texto (100–150%), escala de UI (80–150%), escala dos glifos (1–2), tremor (0–100%), sensibilidade (0,1–5), FOV (45–75°), opacidade da placa de legenda (50–100%), `t_segurar` (0,15–0,5 s).
**When NOT to Use**: poucas opções discretas sem ordem (Seletor); valor exato digitado.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Default | Trilho, marcador e **valor numérico com unidade** à direita ("120%", "0,25 s") | — | — | — | — |
| Focused | Borda de foco na linha | Setas / D-pad | — | 80 ms | UI Foco |
| Ajustando (passo) | Marcador anda um passo | ←/→, D-pad ←/→ | Um passo definido por opção (volume 5%, escala 10%, glifo 0,25, tremor 10%, FOV 1°) | Imediato | UI Slider (um clique por passo) |
| Ajustando (passo grande) | — | Page Up/Down; LB/RB **não** (são abas) | 4 passos | Imediato | UI Slider |
| Mín / Máx | — | Home / End | Vai ao extremo | Imediato | UI Slider |
| Arrastando | Marcador segue o mouse | Clique e arrasto no trilho | Pré-visualização viva (volume toca amostra no barramento; escala atualiza a tela) | Contínuo | UI Slider (contínuo, baixo) |

**Accessibility**: linha de base. Valor sempre em número. O slider de escala de texto **não desce de 100%** (acessibilidade, Visual). Mudar escala de texto ou UI mantém o foco no próprio slider depois do novo layout.

**Implementation Notes**: `Slider` / `SliderInt` do UI Toolkit **(a verificar)**. Pré-visualização de volume pede um evento `som.ui.amostra_<barramento>` ao Áudio (52); não tocar o mixer direto.

---

#### Seletor (Dropdown / Select)

**Category**: Input
**Status**: Draft
**When to Use**: lista discreta de 3–15: predefinição de cor dos sinais (Padrão, Protan, Deutan, Tritan), assistência de tempo de defesa (Padrão, Ampliada, Máxima), resolução, idioma, modo da trava (Alternar, Segurar).
**When NOT to Use**: duas opções (Alternador); mais de 15.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Fechado | Valor atual + setas ‹ › nas laterais | — | — | — | — |
| Focused | Borda de foco | — | — | 80 ms | UI Foco |
| Trocar sem abrir | Valor muda | ←/→, D-pad ←/→, clique nas setas | Cicla os valores (com volta) | Imediato | UI Selecionar |
| Aberto | Lista abaixo (ou acima, se faltar espaço), item atual com marca ✓ | Enter, A, clique no valor | Foco vai para o item atual; foco preso na lista | 100 ms fade | UI Expandir |
| Escolher | Lista fecha | Enter, A, clique | Aplica; foco volta ao seletor | 80 ms | UI Selecionar |
| Cancelar | Lista fecha | Esc, B, clique fora | Sem mudança; foco volta | 80 ms | UI Cancelar |

**Accessibility**: linha de base. O modo "‹ valor ›" com ←/→ é o principal no controle (menos passos). Para a predefinição de cor, o Painel de detalhe mostra uma **amostra dos três glifos** com a predefinição em foco.

**Implementation Notes**: `DropdownField` do UI Toolkit **(a verificar)** ou componente próprio "seletor em linha"; preferir o próprio para garantir o ciclo ←/→ no controle.

---

#### Item de lista

**Category**: Layout / Input
**Status**: Draft
**When to Use**: linhas da lista do inventário (ver Entrada de inventário), lista de opções das Configurações, entradas da Ajuda.
**When NOT to Use**: grades 2D; texto não selecionável.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Default | Linha com altura ≥ 48 px em 1080p a 100% | — | — | — | — |
| Hovered / Focused | Fundo um tom acima + borda de foco à esquerda (barra de 4 px) | Mouse, ↑/↓, D-pad | Painel de detalhe atualiza | 80 ms | UI Foco (silencioso em navegação rápida: no máximo 1 som a cada 60 ms) |
| Activated | Breve escurecimento | Enter, A, clique duplo (clique simples só foca) | Ação principal da linha (ex.: inventário → nada; equipar é ação secundária explícita) | 60 ms | UI Confirmar |
| Fim da lista | — | ↓ no último | **Não volta ao topo** (sem wrap) | — | — |

**Accessibility**: linha de base. Posição na lista visível ("12 / 40") no rodapé da aba.

**Implementation Notes**: `ListView` do UI Toolkit com virtualização **(a verificar)** — o inventário não tem teto (Inventário regra 7), então a lista precisa virtualizar. Rolagem segue o foco (ver Contêiner de rolagem).

---

#### Item de grade

**Category**: Layout / Input
**Status**: Draft (não usado no MVP)
**When to Use**: reservado para telas futuras com grade 2D (ex.: árvore de habilidades, roda de troca rápida não é grade).
**When NOT to Use**: inventário (é lista por categoria, decisão do Inventário 35: "não por grade").

Especificação a completar quando a primeira tela em grade for desenhada. Regras fixas desde já: navegação espacial por D-pad/setas, sem wrap entre linhas, posição "linha x, coluna y" exibida, conteúdo de detalhe acessível sem hover.

---

#### Diálogo modal

**Category**: Feedback / Layout
**Status**: Draft
**When to Use**: aviso de fotossensibilidade (primeira abertura), erro de carga, conflito de tecla, qualquer decisão que bloqueia.
**When NOT to Use**: confirmações de coleta (Aviso); informação que pode esperar.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Abrindo | Fundo escurece a 60%; placa entra por fade + deslize curto de 8 px para baixo (sem escala) | — | Foco vai ao botão padrão definido pela spec | 150 ms ease-out | UI Modal Abrir |
| Ativo | Placa com título, corpo e 1–2 botões | — | Foco preso no modal | — | — |
| Fechando (confirmado) | Fade | Botão confirmar | Ação executa; foco volta ao gatilho | 120 ms ease-in | UI Confirmar |
| Fechando (cancelado) | Fade | Esc, B, botão cancelar | Sem ação; foco volta ao gatilho | 120 ms ease-in | UI Modal Fechar |
| Não dispensável | Esc/B fazem a placa "assentar" 2 px (sem tremor) | Esc, B | Nada (ex.: aviso de fotossensibilidade exige confirmar) | 80 ms | UI Erro (suave) |

> **Regra de foco preso**: com um modal aberto, a navegação circula só dentro dele, e o foco volta ao elemento que o abriu ao fechar.

**Accessibility**: linha de base. Título obrigatório. Nunca some sozinho. Com movimento reduzido: só fade de 100 ms.

**Implementation Notes**: modal como `VisualElement` de camada superior no mesmo painel; bloquear eventos de navegação fora dele **(mecanismo de foco preso a verificar no UI Toolkit 6.7)**.

---

#### Diálogo de confirmação

**Category**: Feedback / Layout
**Status**: Draft
**When to Use**: sempre aberto por Botão (Destrutivo); também para conflito de tecla no remapeamento.
**When NOT to Use**: confirmações não destrutivas; mais de duas ações (exceção: conflito de tecla, abaixo).

> **Regra do rótulo**: o botão de confirmar diz a ação ("Restaurar padrões"), nunca "OK" ou "Sim".

**Structure**:
- Título: curto, descreve a ação ("Restaurar teclas padrão?")
- Corpo: uma frase com a consequência ("Todas as teclas remapeadas voltam ao padrão.")
- Confirmar: Botão (Primário) com o nome da ação
- Cancelar: Botão (Secundário) "Cancelar"
- Foco padrão: **Cancelar**

**Variante — conflito de tecla** (Input regra 14: conflito decidido só na tela): título "Tecla já usada", corpo "[Q] já está em Defesa.", três botões: **Trocar** (as duas ações trocam de tecla), **Usar mesmo assim** (desvincula a outra ação e a marca como "sem tecla", com aviso na lista), **Cancelar** (foco padrão).

**Audio**: quando aberto por Botão (Destrutivo), o botão de confirmar toca `som.ui.confirmar_destrutivo` (não o confirmar do Primário).

**Accessibility**: herda o Diálogo modal. Foco padrão em Cancelar é obrigatório.

**Implementation Notes**: mesmo componente do modal com template UXML próprio.

---

#### Aviso (Toast / Notification)

**Category**: Feedback
**Status**: Draft
**When to Use**: confirmações curtas do HUD: "Pegou: Couraça", "Equipado: Couraça", item novo (HUD regra 7).
**When NOT to Use**: decisões, erros que pedem ação, informação que o jogador não pode perder.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Entrando | Placa no bloco Contexto (inferior direito), fade + deslize de 8 px vindo da direita | — | — | 150 ms ease-out | Do evento de origem (ex.: "item pego", Áudio 52); o aviso não tem som próprio |
| Exibido | Ícone + texto | — | — | 2,5 s (★ 1–5 s, ver acessibilidade) | — |
| Saindo | Fade | Tempo | — | 150 ms ease-in | — |
| Fila cheia | O mais antigo sai | 4º aviso | Fila de 3 (HUD regra 7) | — | — |

**Accessibility**: nunca é o único canal de informação que pede ação (o item continua no inventário com a marca `novo`). Não rouba foco. Com movimento reduzido, só fade. Duração exposta dentro da faixa do HUD (pergunta aberta na acessibilidade).

**Implementation Notes**: no HUD (UI Toolkit, um documento por bloco, HUD 50); sem alocação por quadro (pool de 3 placas).

---

#### Painel de detalhe (substitui Tooltip)

**Category**: Feedback
**Status**: Draft
**When to Use**: descrição do item focado no inventário (nome, origem "tomada do Capitão da Arena", atributo principal e comparação com o equipado); descrição da opção focada nas Configurações (o que faz, e para a predefinição de cor, amostra dos glifos).
**When NOT to Use**: informação indispensável para a ação (vai no rótulo).

*Por que não tooltip:* tooltip depende de hover, que o controle não tem, e aparece com atraso. Um painel fixo ao lado da lista mostra o detalhe do item **focado**, igual para mouse, teclado e controle. *Alternativa considerada:* tooltip que também aparece no foco — rejeitada porque cobre a lista e atrasa a leitura.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Vazio | Texto "Escolha um item" | — | — | — | — |
| Atualizando | Conteúdo troca por fade curto | Mudança de foco | — | 80 ms (corte com movimento reduzido) | — |

**Accessibility**: linha de base; texto corrido ≥ 20 px, ≤ ~70 caracteres por linha (art bible 7.B). Comparação de atributo com seta ▲/▼ **e** sinal +/− em texto, nunca só cor.

**Implementation Notes**: painel ligado ao view model do item focado.

---

#### Barra de progresso

**Category**: Feedback / Layout
**Status**: Draft
**When to Use**: tela de carregamento (Bootstrap regra 12, quando a carga passa do limiar F2).
**When NOT to Use**: barras de HUD (usar Barra de recurso).

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Determinado | Preenchimento + percentual em texto | — | Interpola ao novo valor | 300 ms ease-out | — |
| Indeterminado | Faixa que se move **ou**, com movimento reduzido, texto "Carregando…" estático | — | — | Contínuo | — |
| Completo | 100% | — | Fade de entrada da cena (Bootstrap) | — | — |

**Accessibility**: percentual em texto sempre. Sem loop de animação com movimento reduzido.

**Implementation Notes**: se o progresso real da carga por Addressables não for confiável, usar o modo indeterminado (não mentir progresso).

---

#### Captura de tecla (variante de Input Field)

**Category**: Input
**Status**: Draft
**When to Use**: cada linha da tela de remapeamento (Configurações 53, VS): "Defesa — [Q]".
**When NOT to Use**: entrada de texto livre (não há no MVP nem no VS previsto).

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Default | Nome da ação + ícone/nome da tecla atual do esquema ativo | — | — | — | — |
| Focused | Borda de foco | ↑/↓, D-pad | — | 80 ms | UI Foco |
| Esperando tecla | Texto "Aperte a nova tecla… (Esc ou B cancela)" | Enter, A, clique | Abre a captura (só do dispositivo do esquema da coluna) | — | UI Confirmar |
| Capturado | Tecla nova mostrada | Qualquer tecla/botão válido | Valida; se conflito, abre Diálogo de confirmação (variante conflito) | — | UI Sucesso |
| Cancelado | Volta à tecla anterior | Esc / B (toque) / 5 s sem entrada | Sem mudança | — | UI Cancelar |
| Tecla reservada | Mensagem em linha "Esta tecla não pode ser usada" | Teclas reservadas (a definir: tecla Windows, as do debug só existem em dev) | Continua esperando | — | UI Erro |
| Sem tecla | Texto "— sem tecla —" com ícone de aviso | Resultado de "Usar mesmo assim" | Lista mostra aviso até resolver | — | — |

**Accessibility**: **Regra fixa: Esc e B (toque) cancelam e não são capturáveis; não existe segurar B por 1 s.** Toda outra tecla ou botão é capturável dentro da captura, inclusive Tab e I. Esc e B são a saída garantida da captura e o "voltar" universal, por isso não entram no remapeamento por esta tela. Duas colunas, teclado/mouse e controle, remapeadas separadamente (acessibilidade, Motor).

**Implementation Notes**: rebinding interativo do Input System (`PerformInteractiveRebinding`, **a verificar no 6.7**), com exclusão de controles e cancelamento configurados; sobrescritas salvas como JSON pelas Configurações (53). Detalhe no ADR-015.

---

#### Barra de abas

**Category**: Navigation
**Status**: Draft
**When to Use**: categorias do inventário (armas, armaduras, acessórios, consumíveis, materiais, missão — 6 abas, o máximo deste padrão); seções das Configurações (Jogo, Controles, Câmera, Vídeo, Áudio, Acessibilidade).
**When NOT to Use**: mais de 6 seções; navegação entre telas.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Inativa | Ícone + rótulo em #A89F8C | — | — | — | — |
| Ativa | Ícone + rótulo em #E6DCC6, **sublinhado grosso de 4 px** e placa | — | — | — | — |
| Trocar por atalho | — | Q/E, LB/RB (com volta nas pontas) | Troca o conteúdo; foco vai ao primeiro item (ou ao último focado nessa aba) | 120 ms fade | UI Aba |
| Clique | — | Clique | Igual | 120 ms | UI Aba |
| Aba com novidade | Selo de forma (ponto) na aba | — | — | — | — |

**Accessibility**: aba ativa marcada por sublinhado e placa, não só cor. Atalhos de aba mostrados nas pontas da barra com o ícone da tecla atual (Q ‹ … › E / LB ‹ … › RB). A barra de abas não entra na navegação espacial do conteúdo (região separada).

**Implementation Notes**: componente próprio (UI Toolkit não tem tab view garantido no runtime do 6.7, **a verificar** `TabView`).

---

#### Contêiner de rolagem

**Category**: Layout
**Status**: Draft
**When to Use**: lista do inventário, Ajuda, textos longos.
**When NOT to Use**: conteúdo que cabe.

**Interaction Specification**:

| State | Visual | Input | Response | Duration | Audio |
|-------|--------|-------|----------|----------|-------|
| Cabe | Sem barra | — | — | — | — |
| Rolável | Barra visível à direita | — | — | — | — |
| Foco segue | — | Mover foco para fora da área | Rola o mínimo para mostrar o item inteiro + meio item de folga | 100 ms ease-out (corte com movimento reduzido) | — |
| Roda do mouse / analógico direito | — | Roda, analógico direito | Rola sem mover o foco | Contínuo | — |
| Texto longo sem itens focáveis | — | ↑/↓, D-pad | Rola por linha | — | — |

**Accessibility**: barra de rolagem sempre visível quando há mais conteúdo (indicador obrigatório). O foco nunca fica fora da área visível.

**Implementation Notes**: `ScrollView` do UI Toolkit; "rolar até o elemento" no evento de foco (`ScrollTo`, **a verificar**).

---

### Game-Specific UI Patterns

> Referência: `.claude/docs/templates/guidance/interaction-pattern-library-guide-game-specific.md`. Padrões de HUD são só de exibição (HUD regra 9).

---

#### Entrada de inventário (adaptação de Inventory Slot)

**Category**: Game-Specific
**Status**: Draft
**When to Use**: cada linha da lista do inventário do MVP (Inventário regra 11). Usa Item de lista como base.
**When NOT to Use**: listas que não são de itens do jogador (opções de configuração, escolhas de diálogo): usar Item de lista puro.

**States**:

| State | Visual | Notes |
|-------|--------|-------|
| Populado | Ícone 64 px (silhueta legível, Inventário Visual), nome, quantidade "×12" se empilhável, linha curta de origem | Ordem "mais recente primeiro" (Inventário, lente UX) |
| Novo | **Selo em forma de ponto + texto "novo"** à direita do nome | Some na primeira exibição (Inventário regra 8); nunca só cor |
| Equipado | Ícone de "equipado" (escudo pequeno) à esquerda + texto "Equipado" no Painel de detalhe | Marca `equipada` |
| Troca pendente | Ampulheta estática no lugar do ícone de equipado + texto "Será equipado ao fim da ação" no Painel de detalhe | Sem animação (vale com ou sem movimento reduzido) |
| Focado | Item de lista focado | Painel de detalhe com comparação |
| Item de missão | Ícone de selo; ação descartar ausente | Não descartável (tensão 2) |
| Raridade (VS) | Moldura do ícone diferente por nível (fosco, polido, gravado, emissivo) + nome do nível no painel | Nunca só cor (acessibilidade, auditoria de cor) |

**Ações**: Equipar = ação secundária (F / X / botão "Equipar" no painel); disponível só em armas e armaduras; em itens não equipáveis o botão fica Disabled com o motivo.

**Accessibility**: linha de base; quantidade em texto; marca de novo e de equipado com forma e texto.

**Implementation Notes**: view model do inventário por eventos (Inventário regra 9); a lista não aloca por quadro.

---

#### Ícone de slot de técnica (Ability / Skill Icon)

**Category**: Game-Specific
**Status**: Draft
**When to Use**: bloco Slots do HUD (até 4; um no MVP).
**When NOT to Use**: itens consumíveis ou equipamento sem recarga; esses não ocupam slot de técnica no HUD.

**States**:

| State | Visual | Notes |
|-------|--------|-------|
| Pronto | Ícone gravado monocromático + tecla atual ("1" / "LB+X") abaixo | Tecla segue o esquema ativo e as sobrescritas (Input UI Requirements) |
| Em recarga | Ícone escurecido + preenchimento radial proporcional (HUD critério 5) | Proporção é a informação, não a cor |
| Ficou pronto | **Um** pulso curto | ≤ 150 ms; com redução de flashes ou movimento reduzido: borda acende fixa por 0,5 s, sem pulso |
| Bloqueado / vazio | Moldura vazia | — |

**Accessibility**: recarga por forma (preenchimento). Número de segundos restantes: não no MVP (HUD mínimo); avaliar como opção junto dos números de dano (Gaps).

**Implementation Notes**: preenchimento radial por shader simples ou elemento UI Toolkit (HUD, lente technical-artist).

---

#### Barra de recurso (Health / Resource Bar)

**Category**: Game-Specific
**Status**: Draft
**When to Use**: vida e postura do jogador (bloco Jogador), barras finas do alvo comum travado, vida e postura do chefe.
**When NOT to Use**: progresso de carga ou de tarefa com fim definido (usar Barra de progresso); recarga de técnica (usar o preenchimento radial do Ícone de slot).

**States and behaviors**:

| Event | Visual | Audio | Duration |
|-------|--------|-------|---------|
| Perda de vida | Barra principal desce quase na hora (`tau_barra` 0,06 s); **barra de perda** atrás espera 0,5 s e desce (`tau_perda` 0,25 s) — HUD F1 | Do impacto (Áudio 52) | F1 |
| Ganho (VS) | Barra sobe; barra de perda mostra só a perda líquida (HUD Edge Cases) | Som de cura (VS) | F1 |
| Postura abaixo de 25% | **Pisca ≤ 2 Hz e muda o contorno**; com redução de flashes, só o contorno (HUD regra 3 e 11) | Aviso sutil opcional | Contínuo |
| Postura quebrada | Barra vazia com contorno de alerta; volta cheia ao fim da quebra | — | Postura 16 |
| Zero de vida | Derrota assume (HUD some) | — | — |

**Sem flash de dano na barra** (diferente do guia): a barra de perda já mostra o tamanho do golpe e evita mais um flash na tela (art bible 7.B).

**Accessibility**: vida e postura se distinguem por posição fixa, espessura e ícone de rótulo, não só cor (acessibilidade, auditoria de cor). Valor numérico: não no HUD mínimo; disponível no menu de status (VS) — limitação aceita do padrão. Nenhuma barra usa as cores reservadas (HUD Visual). Fronteira preenchido/vazio ≥ 3:1 (WCAG 1.4.11, HUD regra 11); vida com trilho #A89F8C e contorno 1 px #E6DCC6; barras claras (postura #D8CBB0) com trilho escuro #1C1E22, porque #A89F8C dá só ≈ 1,6:1.

**Implementation Notes**: duas camadas (principal e perda), interpolação em tempo real de interface (anda em câmera lenta, HUD F1); leitura por view model.

---

#### Barra do chefe

**Category**: Game-Specific
**Status**: Draft
**When to Use**: bloco Chefe (topo central).
**When NOT to Use**: inimigos comuns ou de elite sem luta de chefe declarada; esses usam as barras finas do alvo travado.

| Event | Visual | Audio | Duration |
|-------|--------|-------|---------|
| Combate ativo | Placa gravada com o nome + barra de vida com marca de fase em 50% + barra de postura entram deslizando | Gongo curto | ≤ 150 ms (fade com movimento reduzido) |
| Fase | Marca de fase em forma de entalhe (não cor) | — | — |
| Chefe morre | Some após o golpe final; Tela de evento "chefe derrotado" | — | ≈ 2,5 s |

**Accessibility**: nome em fonte de título (decorativa permitida, art bible 7.C) com tamanho ≥ 32 px em 1080p, contraste ≥ 3:1 por ser título grande.

**Implementation Notes**: reaproveita o componente da Barra de recurso para vida e postura; a marca de fase é um elemento fixo na posição 50% do trilho, lida do dado do chefe (Chefes 21), não calculada na UI.

---

#### Marcador de trava

**Category**: Game-Specific
**Status**: Draft
**When to Use**: sobre o ponto de trava do alvo (HUD regra 4).
**When NOT to Use**: para indicar alvo de interação (item, porta) ou mira de projétil; o marcador é exclusivo da trava de combate.

**States**: Sem trava (oculto); Travado (anel partido, cor neutra #E6DCC6 com contorno escuro); Troca de alvo (some no antigo e aparece no novo no mesmo quadro); Alvo morre (some no mesmo quadro).

**Accessibility**: forma (anel partido, art bible 3.4), nunca branco-frio. Contorno escuro garante leitura sobre céu claro. Escala acompanha a `escala_ui`.

**Implementation Notes**: posição projetada do ponto de trava do alvo (Câmera 2) para a tela a cada quadro, no `LateUpdate` depois da câmera, para não tremer um quadro atrasado.

---

#### Prompt de ação contextual

**Category**: Game-Specific
**Status**: Draft
**When to Use**: bloco Contexto, item em foco: "[E] Pegar — Couraça" e "[segurar E] Pegar e equipar".
**When NOT to Use**: avisos que não pedem ação (usar Aviso) ou ações de combate (golpes e defesa não têm prompt; o tutorial ensina).

**States**:

| State | Visual | Notes |
|-------|--------|-------|
| Aparecendo | Fade 100 ms | Ao entrar no foco do Loot (37) |
| Ocioso | Ícone da tecla atual do esquema ativo + verbo + nome do item | Ícone troca no mesmo quadro ao mudar de esquema (HUD critério 9) |
| Segurando | Anel de progresso em volta do ícone da tecla, enche em `t_segurar` | Mostra que segurar faz outra coisa; respeita o `t_segurar` ★ |
| Não pode | Verbo em #A89F8C + motivo curto em texto | Ex.: "Equipado" |
| Comparação | ▲/▼ + sinal e número em texto do atributo principal contra a peça equipada, ao lado do nome | Só para arma e armadura (Loot 37, UI Requirements); nunca só cor |
| Sumindo | Fade 100 ms | Saiu do foco |

**Accessibility**: sempre texto + ícone; nunca cobre os blocos Jogador ou Slots (HUD Edge Cases: Contexto sobe acima de Slots em escala alta). Pegar com toque e equipar pelo inventário é a alternativa a segurar (acessibilidade, Motor).

**Implementation Notes**: nome da tecla vem do Input (1) com sobrescritas.

---

#### Indicador de sinal fora da tela

**Category**: Game-Specific
**Status**: Draft (VS). **Opcional (Basic); dono proposto: HUD (hud.md E11).** Desligado ou não implementado, vale o GDD 50 regra 8 (só som).
**When to Use**: inimigo engajado com o jogador, dentro do raio de lock-on, inicia um sinal de combate fora do quadro (acessibilidade, Auditory). Padrão ligado ★.
**When NOT to Use**: ameaças sem sinal de combate (passos, aproximação) nem inimigos fora do raio de lock-on ou não engajados.

**States**:

| State | Visual | Notes |
|-------|--------|-------|
| Ativo | Na borda da tela, na direção do inimigo: a **forma do sinal** (triângulo/estrela, anel de 4 pontas, losango) com uma seta curta apontando para fora | Aparece no mesmo passo do evento de sinal; some no fim da janela |
| Vários | Um indicador por inimigo, no máximo 3; prioridade imbloqueável > parry > ponto fraco | Evita poluir a borda |
| Inimigo entra no quadro | Indicador some e o glifo do mundo assume | Sem duplicar |

**Accessibility**: usa a mesma predefinição de cor e a mesma escala dos glifos; com redução de flashes, sem flash; forma sempre.

**Implementation Notes**: ouve o mesmo evento de sinal da `IPresentationQueue.RequestSignal` (ADR-006) que o VFX e o Áudio. Dono proposto: HUD (hud.md E11); falta confirmação do lead-programmer e do art-director.

---

#### Número de dano

**Category**: Game-Specific
**Status**: Draft (VS, opcional, desligado por padrão — Dano 15, HUD tensão 3)
**When to Use**: só com a opção ligada.
**When NOT to Use**: como único retorno de dano; com a opção desligada, a barra de perda e o hit-stop bastam.

**Variants**: Normal (número tabular #E6DCC6 com contorno escuro); Ponto fraco / crítico (número maior **com ícone de losango**, não só cor); Aparado (texto "Aparado"); Bloqueado (número menor + ícone de escudo).

**Behavior**: sobe 0,4 m e some em 0,6 s; no máximo 6 simultâneos; desloca para não se sobrepor; congela com o hit-stop do alvo.

**Accessibility**: só complemento; o jogo é plenamente jogável sem eles.

**Implementation Notes**: pool fixo de 6 elementos (sem alocação por quadro), disparado pelo evento de dano aplicado (Dano 15) e posicionado por projeção do ponto de impacto, como o Marcador de trava.

---

#### Caixa de diálogo

**Category**: Game-Specific
**Status**: Draft (VS, Diálogo 47)
**When to Use**: toda fala com quem fala; é também a legenda.
**When NOT to Use**: dicas de tutorial e textos de sistema sem falante (usar Aviso ou Painel de detalhe).

**Structure**: nome de quem fala (sempre em texto), corpo, indicador "continuar" com a tecla atual, seta de direção se quem fala está fora da tela.

| State | Visual | Input | Response | Duration |
|-------|--------|-------|----------|---------|
| Linha entrando | Placa com opacidade ★ (padrão 85%) | — | — | 120 ms fade |
| Revelando | Texto aparece por caractere | Confirmar | Completa a linha na hora | 30 ms/caractere; ★ velocidade, incluindo "instantâneo" |
| Linha completa | Indicador "continuar" | Confirmar | Próxima linha | — |
| Escolhas | Lista de Item de lista com posição "2 / 3" | ↑/↓, confirmar | Escolhe | Sem tempo limite |
| Fechando | Fade | — | — | 120 ms |

**Accessibility**: **nunca avança sozinha**; contraste ≥ 7:1 com placa padrão; escala de texto se aplica; escolhas sem cronômetro. Pausável (acessibilidade, Cognitive).

**Implementation Notes**: a revelação por caractere usa tempo de interface sem escala (não para em câmera lenta) e o texto completo já é diagramado no início da linha, para a caixa não mudar de altura durante a revelação.

---

#### Tela de evento

**Category**: Game-Specific
**Status**: Draft
**When to Use**: "Chefe derrotado" (HUD regra 5), libertação, magia nova nomeada (VS).
**When NOT to Use**: itens comuns pegos ou equipados (usar Aviso); nada que peça decisão do jogador.

**Behavior**: placa central com gravação "sendo forjada" em âmbar, ≈ 2–3 s, sem interação, sem bloquear pausa. Não carrega informação que exija ação (o que foi ganho também aparece no inventário/árvore).

**Accessibility**: com redução de flashes, sem clarão; com movimento reduzido, a gravação aparece por fade. Texto como título (≥ 32 px).

**Implementation Notes**: uma placa única reaproveitada; um segundo evento durante a exibição entra numa fila e aparece depois, nunca sobreposto.

---

### Navigation Patterns

> Referência: `.claude/docs/templates/guidance/interaction-pattern-library-guide-navigation-feedback.md`.

---

#### Empurrar / Voltar / Substituir tela

**Category**: Navigation
**Status**: Draft

| Pattern | Trigger | Animation | Stack Behavior | Focus Behavior |
|---------|---------|-----------|---------------|----------------|
| Empurrar | Abrir submenu (Pausa → Configurações → Controles) | Nova placa entra deslizando 24 px da direita com fade; anterior escurece | Anterior fica na pilha | Primeiro elemento lógico da nova tela, ou o último focado se já visitada |
| Voltar | Esc, B, botão "Voltar" | Placa sai para a direita com fade | Removida da pilha | Volta ao elemento que abriu |
| Substituir | Tela de mesmo nível ou carregamento | Fade de saída e de entrada | Atual removida | Primeiro elemento da nova |

**Animation durations**: Empurrar/Voltar 150 ms ease-out (art bible: ≤ 150 ms, sem quique). Substituir: 120 ms + 120 ms. Transições de cena são do Bootstrap (fade de saída 0,35 s, entrada 0,5 s), não deste padrão.

**Motion reduction**: deslizes viram fade de 100 ms.

**Implementation Notes**: um gerenciador de pilha de telas instanciado pelo Bootstrap (sem estático, como todo sistema do projeto); guarda a referência do elemento de retorno ao empurrar. Abrir o primeiro menu pede pausa ao Bootstrap; fechar a pilha inteira retira o pedido.

---

#### Gestão de foco

**Category**: Navigation
**Status**: Draft

> A falha de acessibilidade mais comum em UI de jogo. Estas regras valem em toda tela.

| Rule | Description |
|------|-------------|
| Tela abre | Foco no elemento mais lógico (Primário, primeira aba/primeiro item, ou o último focado). Inventário: primeira aba (Inventário UI Requirements), primeiro item da lista. Nunca em elemento não interativo. |
| Tela fecha | Foco volta ao gatilho; se ele não existe mais, ao elemento interativo anterior mais próximo. |
| Modal abre / fecha | Foco preso no modal; volta ao gatilho ao fechar. |
| Elemento desabilitado | Se o focado fica desabilitado, o foco vai ao próximo disponível. |
| Elemento destruído | Ex.: item removido da lista: foco vai ao item seguinte, ou ao anterior se era o último; lista vazia → Estado vazio, foco na barra de abas. |
| Hover do mouse | Hover move o foco (um único foco na tela, sem "foco do teclado" e "hover do mouse" divergentes). Mouse parado não rouba foco quando o teclado/controle navega. |
| Navegação espacial | Setas/WASD e D-pad/analógico movem na direção apertada. Regiões separadas (abas, lista, painel de botões) não se misturam; a passagem entre regiões é explícita (ex.: → da lista vai aos botões do painel). |
| Sem wrap | Listas não voltam do fim ao começo; abas sim (Q/E, LB/RB). |
| Troca de esquema | Mudar de teclado para controle mantém o foco onde está e troca os ícones no mesmo quadro. |
| Mudança de escala | Ao mudar escala de texto/UI, o foco continua no mesmo elemento após o novo layout. |
| Foco sempre visível | Borda grossa de foco sempre visível com teclado ou controle; nunca suprimir. |
| Repetição | Segurar uma direção repete após 400 ms, a cada 80 ms. |

---

#### Voltar / Cancelar

**Category**: Navigation
**Status**: Draft

| Platform | Input | Behavior |
|----------|-------|---------|
| PC (teclado) | Esc | Fecha o modal do topo / volta uma tela / no menu de pausa, fecha a pausa / no menu principal (VS), abre "Sair do jogo?" |
| PC (controle) | B | Igual a Esc. Menu também fecha a pausa. |
| PC (mouse) | Botão "Voltar" visível em toda tela empilhada | Igual a Esc. Clique direito não volta. |

**Rules**: nunca sobrescrever "voltar" com outra função. Telas sem saída (aviso de fotossensibilidade, Erro) mostram a placa "assentando" e não navegam. Na **Derrota**, Esc/B não fazem nada (a única ação é continuar, Bootstrap regra 14). Durante a captura de tecla, Esc/B (toque) cancelam a captura, não a tela, e não são capturáveis (Captura de tecla). Cada spec de tela declara seu comportamento de Esc.

---

### Feedback and Loading Patterns

---

#### Estado de carregamento

**Category**: Feedback
**Status**: Draft

| Scope | Pattern | Notes |
|-------|---------|-------|
| Tela cheia (inicial) | Fade do Bootstrap; sem tela se a carga for curta | Bootstrap F2 decide o limiar |
| Tela cheia (transição) | Tela de carregamento com Barra de progresso, mínimo `t_min_tela` | Pode mostrar dicas da Ajuda (texto ≥ 20 px, sem sumir antes de 5 s se houver texto longo) |
| Componente | Não previsto | Menus não carregam conteúdo assíncrono no MVP |
| Segundo plano (save, VS) | Ícone estático de "salvando" no canto + texto | Sem spinner com movimento reduzido |

**Accessibility**: Carregando não aceita pausa (Bootstrap) e não exige entrada; nada importante aparece só ali.

---

#### Estado vazio

**Category**: Feedback
**Status**: Draft

| Location | Empty State Content | Notes |
|----------|--------------------|----|
| Aba do inventário sem itens | Ícone da categoria + "Nenhum [acessório] ainda" + "O que o inimigo veste, ele deixa cair." | Ensina a lei do loot (conceito) |
| Aba de missão sem itens | Ícone + "Nenhum item de missão" | — |
| Ajuda sem entradas vistas (VS) | Ícone + "As dicas aparecem aqui depois de vistas" | — |

**Rule**: todo estado vazio tem ícone, mensagem e sub-mensagem ou ação.

---

#### Estado de erro

**Category**: Feedback
**Status**: Draft

| Error Type | Pattern | Tone |
|-----------|---------|------|
| Validação em linha | Mensagem curta sob o campo, com ícone (ex.: tecla reservada) | Neutro: diz o que fazer |
| Operação falhou | Diálogo modal com o que aconteceu e "Tentar de novo" (ex.: equipar falhou por troca adiada, Equipamento 36) | Calmo |
| Erro de sistema | Estado Erro do Bootstrap: tela com mensagem e Botão (Primário) "Tentar de novo" | Sem culpar o jogador |
| Erro leve | Som UI Erro (baque surdo) + motivo no Painel de detalhe (ex.: "Itens de missão não podem ser descartados") | Discreto |

**Principle**: a mensagem nunca culpa o jogador; diz o que aconteceu e o que fazer. Nunca só por som ou cor: sempre texto.

---

#### Confirmação de sucesso

**Category**: Feedback
**Status**: Draft

Ação concluída em menu (equipar, salvar configurações) confirma no próprio elemento: a Entrada de inventário ganha o ícone "Equipado" no mesmo quadro (Inventário, Game Feel) + som UI Sucesso. Sem modal de "sucesso". Na volta ao jogo, o Aviso "Equipado" do HUD repete a confirmação.

---

## Animation Standards

Ajustadas à art bible 7.A: **peso, não elástico; ≤ 150 ms em painéis; sem quique; sem escala acima de 1,0.**

| Animation Type | Duration (ms) | Easing Function | Notes |
|---------------|--------------|----------------|-------|
| Foco / hover entra | 80 | ease-out | Cor e espessura de borda; sem escala |
| Foco / hover sai | 60 | ease-in | — |
| Pressão (descer 1 px, escurecer) | 60 | ease-in | No lugar da escala 0,97 |
| Soltura | 60 | ease-out | Sem retorno elástico |
| Empurrar tela | 150 | ease-out | Deslize de 24 px + fade |
| Voltar tela | 150 | ease-out | Inverso |
| Substituir tela | 120 + 120 | linear | Fade |
| Modal abre | 150 | ease-out | Fade + 8 px, sem escala |
| Modal fecha | 120 | ease-in | — |
| Aviso entra / sai | 150 / 150 | ease-out / ease-in | — |
| Troca de aba | 120 | ease-out | Fade do conteúdo |
| Painel de detalhe atualiza | 80 | linear | Fade |
| Barra de progresso (carga) | 300 | ease-out | — |
| Barras do HUD | HUD F1 (`tau_barra` 0,06 s; perda: atraso 0,5 s, `tau_perda` 0,25 s) | exponencial | Tempo real de interface |
| Entrada da barra do chefe | ≤ 150 | ease-out | HUD regra 5 |
| Pulso de slot pronto | ≤ 150, uma vez | ease-out | HUD regra 6 |
| Piscar de postura baixa | ≤ 2 Hz | — | HUD regra 3 |
| Revelação de texto do diálogo | 30 ms/caractere | linear | ★ velocidade, inclui instantâneo |
| Tela de evento | ≈ 2000–3000 total | — | Art bible 7.A |

**Limite de flashes**: nenhum elemento de UI pisca mais de 3 vezes por segundo (acessibilidade, Visual).

**Motion reduction overrides**: com movimento reduzido, todo deslize vira fade de no máximo 100 ms; nenhuma escala animada; pulsos e piscadas viram estados estáticos (borda acesa); faixas indeterminadas viram texto estático. **Reduzir flashes** é uma opção separada: troca piscar por contorno fixo, mesmo sem movimento reduzido.

---

## Sound Standards

Sons de UI tocam no barramento **UI** do Áudio (52), que continua ativo na pausa. IDs provisórios no formato `som.ui.*` do Banco (6); assets e assinaturas definitivas ficam com o audio-director. Identidade "ferro e couro": cliques metálicos curtos, sem bipes eletrônicos.

| Interaction Event | Sound Category | Notes |
|------------------|---------------|-------|
| Foco / hover | UI Foco (`som.ui.foco`) | Muito curto (< 60 ms), baixo; no máximo 1 a cada 60 ms em navegação rápida |
| Confirmar (Primário) | UI Confirmar — Primário (`som.ui.confirmar`) | Placa de ferro assentando |
| Confirmar (Secundário) | UI Confirmar — Secundário (`som.ui.confirmar_leve`) | Mais leve |
| Voltar / cancelar | UI Cancelar (`som.ui.voltar`) | Tom descendente |
| Botão destrutivo abre confirmação | UI Aviso (`som.ui.aviso`) | Distinto do confirmar |
| Confirmar destrutivo | UI Confirmar — Destrutivo (`som.ui.confirmar_destrutivo`) | Pesado, final |
| Alternador liga / desliga | UI Alternar (`som.ui.liga` / `som.ui.desliga`) | Mesma família, desliga mais seco |
| Slider (passo) | UI Slider (`som.ui.passo`) | Um clique por passo; contínuo e baixo no arrasto |
| Seletor abre / escolhe | UI Expandir / UI Selecionar | — |
| Troca de aba | UI Aba (`som.ui.aba`) | Sensação horizontal |
| Modal abre / fecha | UI Modal Abrir / Fechar | Mais presente que navegação |
| Erro | UI Erro (`som.ui.erro`) | Baque surdo, nunca buzina (referência: falha discreta dos soulslike) |
| Sucesso | UI Sucesso (`som.ui.sucesso`) | Limpo |
| Avanço de diálogo | UI Diálogo (`som.ui.dialogo`) | Sutil |
| Item pego | Gameplay — "item pego" (Inventário Visual/Audio), variante `unico` | Do Loot/Inventário, não do Aviso |
| Slot pronto | Clique metálico (HUD Visual/Audio) | Barramento de jogo, não UI |
| Entrada da barra do chefe | Gongo curto (HUD Visual/Audio) | Barramento de jogo |
| Sinais de combate | Assinaturas do Áudio (52) | Nunca usados na UI: nenhum som de UI pode lembrar uma assinatura de sinal |

**Regra de acessibilidade**: nenhum som de UI é o único canal de uma informação; todo evento acima tem par visual.

---

## Gaps & Patterns Needed

| Padrão necessário | Por quê | Quando |
|---|---|---|
| **Roda de troca rápida** (radial, tempo desacelerado) | Decisão pré-brainstorm 8.3 e art bible 7.B (troca no meio da luta sem pausar, sem painel > 150 ms). Não é menu de pausa: precisa de regras próprias de seleção por analógico/mouse, alternativa por teclas numéricas e alternativa a segurar | VS (com Magia 22 / Classes 33) |
| **Bússola e marcador de objetivo** (HUD fora de combate) | Art bible 7.A, HUD contextual; HUD Open Questions | VS |
| **Rastreador de missão** | Clareza de objetivo em ≤ 2 apertos (acessibilidade) | VS (Missões 46) |
| **Ícone de efeito de estado** | Efeitos de estado (17) e HUD a partir do 1A | VS |
| **Prioridade de glifos em grupo** | Art bible 7.B/7.C (travado e atacando em tamanho cheio; demais menores); é do VFX, mas afeta leitura do HUD | 1A |
| **Tela de primeira abertura** | Aviso de fotossensibilidade + oferta das opções principais (legendas, flashes, cor, tamanho de texto) | VS, depende de `design/player-journey.md` |
| **Tela de derrota** | Interação mínima hoje (continuar); no VS mostra o golpe que derrubou (art bible 7.B) | VS (GDD 26) |
| **Mapa como objeto do mundo** | Navegação, legenda, hachura × cor | Alpha (48) |
| **Segundos de recarga em número** (opção) | Alternativa numérica ao preenchimento radial | Avaliar com as opções de números de dano (VS) |

---

## Open Questions

| Question | Owner | Deadline | Resolution |
|----------|-------|----------|-----------|
| Nomes de API do UI Toolkit e do Input System citados aqui (pseudo-classes USS, `transition-duration`, `NavigationSubmitEvent`, `ListView` virtualizada, `ScrollTo`, `TabView`, `DropdownField`, `PerformInteractiveRebinding`) precisam ser confirmados contra a documentação do 6.7. | ui-programmer + engine-programmer | ADR-013 (HUD/UI Toolkit) e ADR-015 (Input/remapeamento) | Unresolved |
| Como prender o foco num modal no UI Toolkit de runtime 6.7 (mecanismo nativo ou filtro próprio de eventos de navegação)? | ui-programmer | Antes da primeira tela com modal | Unresolved |
| Cor de alerta para o Botão (Destrutivo) e mensagens de erro, fora das faixas reservadas do combate (art bible 4.2). | art-director | Antes da tela de Configurações | Unresolved |
| Q/E como atalhos de aba e F/X como ação secundária em menus: confirmar no playtest que não geram parry/interação ao fechar o menu (Input regra 10, aperto fresco). | qa-tester | Primeira tela de inventário | Unresolved |
| O inventário fecha com Tab/I; com o foco numa captura de tecla (VS), Tab deve ser capturável? Proposta: dentro da captura, toda tecla é capturável exceto Esc. | ux-designer | GDD das Configurações (53) | Resolved (2026-12-24): dentro da captura, toda tecla é capturável (inclusive Tab e I) exceto Esc e B (toque), que cancelam; não existe segurar B por 1 s (Captura de tecla) |
| Dono do Indicador de sinal fora da tela (HUD 50 ou VFX 10) e confirmação do padrão ligado com a direção de arte (ver `design/accessibility-requirements.md`). Opcional (Basic). | ux-designer + art-director + lead-programmer | `/ux-design hud` | Proposto: HUD desenha (hud.md E11); falta confirmação do lead-programmer e do art-director |
| Velocidade de repetição de navegação (400 ms / 80 ms) e limite de som de foco (1 a cada 60 ms): validar no playtest. | ux-designer | Primeiro playtest de menus | Unresolved |
| Fontes e licenças (art bible 7.A, NOT DECIDED) afetam as medições de tamanho e contraste de todos os padrões. | art-director | Antes do VS | Unresolved |
| **Lacuna:** não existe `design/player-journey.md`; a tela de primeira abertura e a ordem de apresentação dos padrões ao jogador dependem dele. Autorar a partir de `.claude/docs/templates/player-journey.md`. | ux-designer + game-designer | Pre-Production | Unresolved |
