# Input e controlador do jogador

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "cada ataque tem animação, compromisso e consequência" (o Input não pula o compromisso: só pede)
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; o Input não decide combate, o que protege o Pilar 2; risco "fraco/forte confuso no teclado" endereçado com gestos em dados e playtest no Nível 0)

## Summary

Tradutor entre o dispositivo e o jogo. Lê teclado e mouse ou controle pelo Input System e produz três coisas: a **intenção de movimento** do jogador em coordenadas do mundo, relativa ao giro da câmera, para a Locomoção (3); **pedidos de ação voluntários** (fraco, forte, esquiva, defesa, slots, interação) para o buffer do Frame data (5); e os **sinais crus de câmera** (eixos de órbita, tecla de trava) para a Câmera (2). Não decide nada de combate e não sabe se um pedido foi aceito. Reconhece gestos (toque, segurar, soltar) por limiares em dados.

> **Quick reference** — Layer: `Core` · Priority: `MVP` · Key deps: `Câmera (2); Frame data (5); Bootstrap (59)`

## Overview

O Input e controlador do jogador é a ponte entre a mão de Victor e o corpo do guerreiro. Ele usa o **Input System** da Unity (core package no 6.7) com um asset de ações e dois esquemas de controle, **teclado e mouse** e **controle**, com troca automática pelo último dispositivo usado. Cada quadro, ele faz três coisas:

1. **Movimento.** Lê WASD ou o analógico esquerdo, aplica zona morta e transforma a direção da tela em direção no mundo, usando o giro horizontal que a Câmera (2) publica. O resultado é a **intenção de movimento** (direção e intensidade de 0 a 1), consumida pela Locomoção (3). A mesma forma de intenção vem da IA (20) para os inimigos: é por isso que o corpo é o mesmo para os dois.
2. **Ações.** Reconhece **gestos** nos botões (toque, segurar, soltar) e os converte em **pedidos voluntários** pela tabela "gesto → pedido" que vem de dados. Os pedidos vão para o buffer do Frame data (5), que é quem decide se viram ação.
3. **Câmera.** Repassa à Câmera (2) os eixos de órbita e a tecla de trava, sem tratamento. Sensibilidade, inversão e o gesto de troca de alvo são da câmera.

O Input não sabe em que fase do golpe o guerreiro está, não guarda pedidos e não ignora botões "porque não pode agora". Essa separação é o que mantém o princípio "a animação manda" num lugar só (Frame data, 5). O Input também não decide quando ligar ou desligar: o mapa de ações ativo é escolhido pelo Bootstrap (59) conforme o estado de jogo e a pausa.

## Player Fantasy

O jogador nunca pensa no controle. Ele aperta e o guerreiro responde; quando não responde, é porque o golpe ainda está pesando, e ele **vê** isso no corpo do personagem, não sente o botão "morto". No teclado, os golpes saem nas mãos de quem joga ação com mouse; no controle, nas de quem joga com gatilhos e botões frontais. Trocar de um para o outro no meio da luta não pede menu.

O momento de referência é o primeiro combo: fraco, fraco, forte. Victor aperta o terceiro um pouco cedo, durante a recuperação do segundo, e o forte sai no quadro certo. O mérito é do buffer do Frame data, mas a condição é deste sistema: o aperto chegou como pedido no mesmo passo em que a mão o fez, sem atraso e sem ser comido.

Serve o **Pilar 2 (Golpe com peso)**: "Cada ataque e cada feitiço tem animação, compromisso e consequência." Um input que cancelasse por conta própria, ou que engolisse apertos, quebraria esse compromisso de um dos dois lados.

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Camera/input/controls da tabela de roteamento:
- *game-designer:* o Input é burro de propósito. Toda regra de "pode ou não pode" fica no Frame data (5). O mapeamento de gestos para ações fica em dados, porque o risco "fraco/forte confuso no teclado" do conceito só se resolve testando.
- *ux-designer:* esquemas padrão que já são convenção do gênero, troca automática de dispositivo, remapeamento total (tela no VS, Configurações 53), opção de alternar em vez de segurar e nenhum gesto que exija dois botões ao mesmo tempo no teclado.
- *gameplay-programmer:* leitura em `Update`, antes da arbitragem; pedidos com carimbo do quadro; nenhum estado estático (Play Mode sem domain reload); nada de API legada `Input.*`.
- *Tensões decididas (delegadas a Igris):* (1) **Defesa num botão só, com gesto**: aperto = parry, segurar = bloqueio (revisto em 2026-12-24 pelo GDD da Defesa 13; antes, toque = parry na soltura). A tabela é dos dados do GDD da Defesa (13); o Input só reconhece o gesto. (2) **Correr segurando**, sem stamina: correr não custa nada; a Locomoção (3) decide a velocidade e quando a corrida vale. (3) **Sem pulo no MVP** (não está no conceito nem no combate núcleo; pergunta aberta). (4) **Slots no controle por acorde** (segurar o modificador + botão frontal), porque o controle não tem teclas numéricas; no teclado, 1–4 diretos.

### Core Rules

1. **Input System obrigatório.** Toda leitura passa por um asset de ações do Input System (core package no 6.7). A classe legada `Input.*` é proibida no código do jogo.
2. **Mapas de ação.** Quatro mapas: **gameplay** (movimento, ações, câmera), **ui** (navegar, confirmar, voltar, fechar, abas; ligado só com tela no topo da pilha), **sistema** (pausa e abrir inventário; ligado em Jogando, fora do buffer de gameplay) e **debug** (só em build de desenvolvimento, Debug 56). Pausa e inventário chegam à UI pelo `IUiCommandSource` (ADR-003 §5, ADR-013), não como pedido de ação. *(alinhado em 2026-12-25 às decisões do lote pós-stories)* Quem liga e desliga mapas é o Bootstrap (59, regra 11), por estado de jogo e pausa. O Input nunca liga um mapa por conta própria.
3. **Esquemas e troca automática.** Dois esquemas: **Teclado+Mouse** e **Controle** (layout de Xbox como referência; outros controles pelo Input System). O **esquema ativo** é o do último dispositivo que passou de `limiar_atividade` (eixo) ou teve um botão apertado. O esquema ativo só muda ícones e textos (HUD 50) e a forma de leitura do movimento; os dois esquemas sempre funcionam ao mesmo tempo.
4. **Intenção de movimento.** A cada quadro, o Input publica para o ator jogador uma intenção `(direção_mundo, intensidade)`:
   - analógico: zona morta radial e reescala (F1);
   - teclado: soma de WASD, normalizada; intensidade 1, ou `intensidade_andar` com a tecla de andar alternada (F4);
   - conversão para o mundo pelo giro horizontal publicado pela Câmera (2) (F2).
   A Locomoção (3) consome a intenção. O Frame data (5) decide se ela vale durante uma ação (janela `mobilidade`) e a usa como direção de giro sem trava (regra 11 do 5).
5. **Correr.** Um botão de **correr** (segurar; alternar como opção de acessibilidade) acompanha a intenção como uma marca `correndo`. Sem stamina. Velocidades e regras são da Locomoção (3).
6. **Gestos.** Cada botão de ação tem um reconhecedor de gesto, medido em **tempo real de interface** (é a mão do jogador, não o mundo):
   - `aperto`: emitido no instante do aperto, sempre (mesmo com `segurar` mapeado no botão);
   - `toque`: apertou e soltou antes de `t_segurar`; o pedido é emitido **no aperto**, não na soltura (sem atraso), salvo se o botão tiver também um gesto `segurar` mapeado (então sai na soltura ou vira `segurar`, F3). Botões que precisam de resposta imediata e de segurar usam `aperto` em vez de `toque`;
   - `segurar`: continua apertado ao chegar em `t_segurar`;
   - `soltar`: soltou depois de um `segurar`.
7. **Tabela gesto → pedido.** O que cada gesto pede vem de dados (definição `controle.guerreiro` no Banco de dados 6, dono do conteúdo: GDD do sistema que dá a ação). Padrão do MVP (guerreiro):

   | Ação de input | Teclado+Mouse | Controle | Gesto → pedido | Dono do conteúdo |
   |---|---|---|---|---|
   | Mover | WASD | Analógico esquerdo | intenção (regra 4) | 3 |
   | Andar (alternar) | Ctrl esquerdo | — (o analógico já tem intensidade) | intensidade_andar | 3 |
   | Correr | Shift esquerdo (segurar) | L3 (clique, alterna até parar) | marca `correndo` | 3 |
   | Golpe fraco | Botão esquerdo | X (oeste) | toque → `fraco` | 12 |
   | Golpe forte | Botão direito | Y (norte) | toque → `forte` | 12 |
   | Esquiva | Espaço | B (leste) | toque → `esquiva` (direção = intenção) | 13 |
   | Defesa | Q | RB | aperto → `parry`; segurar → `bloqueio`; soltar → `fim_bloqueio` | 13 |
   | Contramágica | R | RT | toque → `contramagica` (mago, a partir do VS; reservado) | 23 |
   | Slots 1–4 | 1, 2, 3, 4 | LB + X/Y/B/A | toque → `slot_n` | 12/22 |
   | Interagir / pegar | E | A (sul) | toque → `interagir`; segurar → `pegar_e_equipar` | 27/37 |
   | Trava (lock-on) | Botão do meio | R3 | repassado cru à Câmera | 2 |
   | Órbita | Mouse | Analógico direito | repassado cru à Câmera | 2 |
   | Inventário | Tab / I | View | mapa `sistema` → `IUiCommandSource` (abre a tela; pausa "menu de jogo") | 35/51 |
   | Pausa | Esc | Menu | mapa `sistema` → `IUiCommandSource` (abre a tela; pausa "menu de pausa") | 59 |

8. **Pedidos voluntários.** Um pedido (`ActionRequest`, ADR-009) carrega `Category`, `Specific` (ação específica ou nenhuma) e `Source` (`input`); o ator vai como argumento de `Request`, e a direção da intenção é lida do instantâneo de entrada do passo. *(alinhado em 2026-12-25 às decisões do lote pós-stories)* O Input entrega o pedido ao Frame data (5) **no mesmo passo** em que o gesto foi reconhecido, antes da arbitragem (ordem do passo, regra 14 do 5). O Input não espera resposta.
9. **Ordem no mesmo passo.** Se dois gestos são reconhecidos no mesmo passo, o Input entrega os pedidos na ordem do **carimbo de tempo do evento** do Input System. Empate exato: entregar da menor para a maior prioridade, segundo a hierarquia `esquiva > defesa > forte > fraco > slots > interagir`. Como o buffer do 5 guarda só o último pedido, o último entregue vence.
10. **Aperto fresco.** Quando um mapa de gameplay é (re)ligado (fim da pausa, fim do carregamento, volta da Derrota), botões que já estavam apertados **não** geram gesto até serem soltos e apertados de novo. A intenção de movimento, que é contínua, vale na hora.
11. **Sinais de câmera.** Eixos de órbita (mouse delta e analógico direito) e a tecla de trava vão crus à Câmera (2), por esquema. Sensibilidade, inversão, gesto de troca de alvo e modo da trava (segurar ou alternar) são da câmera.
12. **Controle desconectado.** Se o controle do esquema ativo desconecta em Jogando, o Input faz um pedido de pausa ao Bootstrap com motivo **"controle"**. O pedido é retirado quando qualquer dispositivo é usado de novo; o menu de pausa fica aberto (o jogador fecha).
13. **Vibração.** O Input oferece um serviço de vibração do controle: pedidos (intensidade 0–1, duração) vindos do Impacto (18) e de outros sistemas, multiplicados por `escala_vibracao` (Configurações 53; 0 desliga) e limitados a `vibracao_max`. Não há vibração com o esquema Teclado+Mouse ativo, nem com o tempo de jogo parado. *(Emenda de 2026-12-25, aceite do ADR-015)* Origem do pedido: quem pede (o Impacto, 18) enfileira na fila de apresentação (`IPresentationQueue.RequestRumble`, ADR-006), e o despachante de apresentação entrega ao Input uma intensidade por quadro; o Input não recebe pedidos direto dos sistemas de jogo. Cada pedido tem a duração limitada a `duracao_max_vibracao`. Pedidos simultâneos combinam pelo **máximo**, nunca pela soma. A duração corre no tempo de jogo do jogador: no hit-stop a contagem quase para e o motor segura o nível, terminando depois do congelamento; a lentidão global do golpe final também a alonga.
14. **Remapeamento.** Todas as ações de gameplay são remapeáveis pela API de rebinding do Input System. As sobrescritas são guardadas e carregadas pelas Configurações (53, VS). No MVP, os padrões da regra 7 valem fixos. Conflito de tecla é decidido na tela de remapeamento (53), nunca em jogo.
15. **Sem estado estático.** Leitor, reconhecedores e serviço de vibração são instâncias criadas pelo Bootstrap (ordem: Banco de dados → Input → …), recebidas por injeção. Nada estático: o Play Mode do 6.6+ não recarrega o domínio.

### States and Transitions

O Input não tem estados de jogo próprios: segue o mapa ativo escolhido pelo Bootstrap (59). *(Tabela alinhada em 2026-12-25 às decisões do lote pós-stories: mapas gameplay, ui, sistema e debug.)*

| Situação (Bootstrap) | Mapa ativo | Intenção de movimento | Pedidos de ação | Vibração |
|---|---|---|---|---|
| Jogando, sem pausa | gameplay + sistema | Publicada | Emitidos | Ativa |
| Jogando, com pausa | ui | Zero | Nenhum | Parada e zerada |
| Carregando | nenhum | Zero | Nenhum | Parada |
| Derrota | ui (continuar) | Zero | Nenhum | Parada |
| Menu principal (VS) | ui | Zero | Nenhum | Parada |

Por botão, o reconhecedor de gesto tem os estados **Solto → Apertado (aguardando t_segurar) → Segurando → Solto**. A transição de religar o mapa leva todo botão ainda apertado ao estado **Bloqueado até soltar** (regra 10).

### Interactions with Other Systems

| Sistema | Entra no Input | Sai do Input | Dono da interface |
|---|---|---|---|
| Bootstrap (59) | Mapa ativo por estado; ordem de inicialização | Pedidos de pausa (menu de pausa, inventário, controle desconectado) | 59 |
| Câmera (2) | Giro horizontal publicado | Eixos de órbita e tecla de trava, crus | 2 (giro); 1 (sinais crus) |
| Frame data (5) | — (o Input não recebe resposta) | Pedidos voluntários com carimbo de quadro | 5 (formato do pedido e buffer) |
| Locomoção (3) | — | Intenção de movimento e marca `correndo` | 1 (formato da intenção, o mesmo da IA) |
| IA de inimigos (20) | — | — (a IA produz a mesma forma de intenção e pedido) | 1 e 5 (formatos) |
| Banco de dados (6) | Tabela gesto → pedido (`controle.<classe>`), limiares | — | 6 (formato); 12/13/22 (conteúdo) |
| Impacto (18) | Pedidos de vibração (via fila de apresentação; o despachante entrega a intensidade do quadro ao Input) *(Emenda de 2026-12-25, aceite do ADR-015)* | — | 1 (serviço) |
| HUD (50) | — | Esquema ativo (para ícones e textos de botão) | 1 |
| Configurações (53, VS) | Sobrescritas de teclas, escala_vibracao, alternar/segurar | — | 53 guarda; 1 aplica |
| Debug (56) | Mapa de debug; injeção de input gravado (testes) | Último gesto, pedidos emitidos, intenção | 56 |

## Formulas

### F1. Zona morta radial do analógico

The intensidade_analogico formula is defined as:

`m = clamp( (|v| − zona_morta) / (1 − zona_morta − zona_externa), 0, 1 )` e `direção_tela = v / |v|` (se `m > 0`)

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| vetor do analógico | v | vetor 2D | \|v\| em 0–1 | Leitura crua do analógico esquerdo |
| zona_morta | zm | float | 0.05–0.3 | Raio interno ignorado. Padrão 0.15 |
| zona_externa | ze | float | 0–0.15 | Folga externa que já conta como 1. Padrão 0.05 |
| intensidade | m | float | 0–1 | Intensidade de movimento publicada |

**Output Range:** 0 a 1. **Example:** |v| = 0.5 → m = (0.5 − 0.15) / 0.8 = **0.4375**. |v| = 0.97 → m = 1.

### F2. Direção no mundo relativa à câmera

The direcao_mundo formula is defined as:

`direção_mundo = ( d.x·cos ψ + d.y·sin ψ , 0 , −d.x·sin ψ + d.y·cos ψ )`

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| direção na tela | d | vetor 2D unitário | — | x = direita, y = frente (F1 ou F4) |
| giro da câmera | ψ | graus | 0–360 | Giro horizontal publicado pela Câmera (2), 0 = +Z do mundo |
| direção no mundo | — | vetor 3D unitário | plano XZ | Entregue à Locomoção (3) com a intensidade |

**Output Range:** vetor unitário no plano XZ. **Example:** ψ = 90°, d = (0, 1) ("para a frente") → (sin 90°, 0, cos 90°) = **(1, 0, 0)** = +X. É o critério 15 do GDD da Câmera (entre sistemas, 2 → 1).

### F3. Reconhecimento de gesto

The gesto formula is defined as:

`gesto = toque` se `t_solto − t_apertado < t_segurar`; `segurar` no instante `t_apertado + t_segurar` se ainda apertado; `soltar` na soltura depois de `segurar`.
`instante_do_pedido(aperto) = t_apertado`, sempre. `instante_do_pedido(toque) = t_apertado` se o botão **não** tem `segurar` mapeado; senão `t_solto`.

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| t_segurar | — | segundos (tempo real) | 0.15–0.5 | Limiar entre toque e segurar. Padrão 0.25 |
| t_apertado, t_solto | — | segundos (tempo real) | — | Carimbos do evento do Input System |

**Output Range:** um gesto por evento. **Example:** Defesa (usa `aperto` e `segurar`): apertou em 10.00 s → `aperto` em 10.00 s → pedido `parry` sem atraso; ainda apertada em 10.25 s → `segurar` → pedido `bloqueio`; soltou em 10.60 s → `fim_bloqueio`. Fraco (sem `segurar`): apertou em 10.00 s → `toque` → pedido `fraco` em 10.00 s, sem atraso.

### F4. Movimento pelo teclado

The intencao_teclado formula is defined as:

`d = normalizar( (D − A), (W − S) )`; `m = (d ≠ 0) ? (andar ? intensidade_andar : 1) : 0`

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| W, A, S, D | — | 0 ou 1 | — | Teclas apertadas |
| intensidade_andar | — | float | 0.3–0.7 | Intensidade com "andar" alternado. Padrão 0.5 |

**Output Range:** d unitário ou nulo; m ∈ {0, intensidade_andar, 1}. **Example:** W + D → d = (0.707, 0.707), m = 1 (diagonal não é mais rápida). W + S → d nulo, m = 0.

### F5. Latência do input

The latencia_input formula is defined as:

`latência_máx = 1 / taxa_quadros` (do evento do dispositivo até o pedido entrar no buffer do 5)

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| taxa_quadros | — | Hz | 30–144 | Taxa de quadros renderizados |

**Output Range:** ≤ 1 quadro. **Example:** a 60 fps, ≤ 16.7 ms. Somada à latência de defesa do Frame data (F5 do 5: 33 ms em fase Livre), o pior caso do aperto até a ação em Livre é ~50 ms a 60 fps. Custo de CPU do Input: ≤ 0.1 ms por quadro.

## Edge Cases

- **Se WASD e o analógico estão ativos no mesmo quadro**: vence a leitura de maior intensidade; empate, o teclado. Não há soma (evita andar mais rápido).
- **Se o esquema muda no meio de um gesto `segurar`** (soltou Q e apertou RB): cada botão tem o seu reconhecedor; o `segurar` de Q termina com `soltar` normal, e RB começa um gesto novo.
- **Se o botão de Defesa é apertado e a pausa entra antes de `t_segurar`**: o mapa de gameplay é desligado; o gesto é descartado sem pedido. Ao despausar, Defesa ainda apertada fica Bloqueada até soltar (regra 10).
- **Se o bloqueio está segurado quando a pausa entra**: o Input guarda que Defesa estava segurada. Na retomada, se ela não estiver mais segurada, emite uma borda de soltura com o tempo da retomada, consumida na etapa 6 do primeiro passo, fora do buffer da arbitragem (ADR-003 §5; GDD 5, regra 15.6). Se ainda estiver segurada, o bloqueio continua. Evita bloqueio "preso". *(alinhado em 2026-12-25 às decisões do lote pós-stories)*
- **Se a câmera ainda não publicou o giro** (primeiro quadro de Jogando): o Input usa o giro do ponto de nascimento do jogador. A câmera começa posicionada atrás dele (regra 15 do GDD 2), então os dois coincidem.
- **Se dois botões são apertados no mesmo passo** (fraco + esquiva): os dois pedidos são entregues na ordem dos carimbos; empate, a ordem fixa da regra 9. O buffer do 5 fica com o último.
- **Se a janela perde o foco com um botão apertado**: o Bootstrap pausa (motivo "foco"); ao voltar, regra 10. O Windows pode não mandar o evento de soltura: o Input zera os botões ao perder o foco.
- **Se o controle desconecta fora de Jogando** (menu, carregando, Derrota): nada de pausa; o esquema ativo passa ao teclado.
- **Se um pedido de `slot_n` chega sem conteúdo no slot**: o Input entrega igual; o 5 descarta (ação inexistente) e o HUD (50) pode avisar. O Input não sabe o que tem no slot.
- **Se a tabela gesto → pedido mapeia `segurar` em um botão de golpe** (forte carregado, futuro): o toque passa a sair na soltura (F3). A validação do banco avisa, porque isso atrasa o golpe.
- **Se duas ações de input têm a mesma tecla** (sobrescrita corrompida): o Input carrega os padrões e registra um aviso; nunca dispara duas ações por um aperto.
- **Se a vibração é pedida com o tempo de jogo parado** (Derrota, pausa): descartada. Vibração em curso para ao pausar.

## Dependencies

**Upstream (este sistema depende de):**
- *Obrigatória:* Câmera e lock-on (2): giro horizontal publicado (F2).
- *Obrigatória:* Bootstrap (59): mapa ativo por estado, ordem de inicialização, pedidos de pausa.
- *Obrigatória:* Frame data (5): formato do pedido e buffer que recebe os pedidos. O 5 não lê o Input; o Input escreve nele.
- *Suave:* Banco de dados (6): tabela gesto → pedido e limiares. No MVP pode ser um asset referenciado direto.
- *Suave (VS):* Configurações (53): sobrescritas de teclas, alternar/segurar, escala de vibração.

**Downstream (dependem deste):**
| Sistema | Tipo | O que usa |
|---|---|---|
| Locomoção (3) | Obrigatória | Intenção de movimento, marca `correndo` |
| Frame data (5) | Obrigatória | Pedidos voluntários do jogador; intenção como direção de giro sem trava |
| Câmera (2) | Obrigatória | Sinais crus de órbita e trava |
| Ataque (12), Defesa (13) | Obrigatória | Gestos mapeados para as suas ações (conteúdo da tabela) |
| HUD (50) | Suave | Esquema ativo para ícones |
| Interação e coleta (27, VS), Loot (37) | Obrigatória | Gesto `interagir` / `pegar_e_equipar` |
| Configurações e acessibilidade (53, VS) | Obrigatória | Remapeamento e opções |
| Debug (56) | Suave | Mapa de debug e injeção de input |

**Bidirecionalidade:** o índice lista para o 1 só "Câmera"; devem entrar Bootstrap e Frame data. O GDD da Câmera já cita o Input (contrato "1 entrega sinais crus, 2 entrega o giro"). O GDD do Frame data já cita o Input como origem voluntária. O GDD do Bootstrap já cita o Input (mapas por estado e ordem de inicialização). Locomoção (3), 12, 13, 27, 37, 50 e 53 devem citar o 1 nos seus GDDs.

## Tuning Knobs

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| zona_morta | 0.15 | 0.05–0.3 | Pequenos movimentos ignorados | Drift do analógico anda sozinho | F1 |
| zona_externa | 0.05 | 0–0.15 | Corrida cheia cedo demais | Analógico gasto nunca chega a 1 | F1 |
| intensidade_andar | 0.5 | 0.3–0.7 | Andar quase igual a correr | Andar lento demais | F4; Locomoção (3) |
| t_segurar ★ | 0.25 s | 0.15–0.5 | Bloqueio atrasado | Bloqueio sem querer ao tentar parry | F3; Defesa (13) |
| limiar_atividade | 0.3 | 0.1–0.5 | Troca de esquema não acontece | Drift troca o esquema sozinho | Regra 3 |
| escala_vibracao ★ | 1.0 | 0–1 | — | 0 = desligada (acessibilidade) | Regra 13 |
| vibracao_max | 0.8 | 0.3–1 | Desconfortável | Impacto sem retorno tátil | Impacto (18) |
| duracao_max_vibracao *(Emenda de 2026-12-25, aceite do ADR-015)* | 0.5 s (provisório) | 0.1–1 s | Vibração longa demais com hit-stop congelado | Corta a vibração de golpes pesados | Regra 13; hit-stop do Impacto (18) |
| alternar_correr ★ | não (segurar) | sim/não | — | — | Acessibilidade |

★ = exposto ao jogador nas Configurações (53, VS). Tabela gesto → pedido: dados do Banco (6), conteúdo dos GDDs 12, 13 e 22.

## Visual/Audio Requirements

Nenhum visual próprio. Os ícones de botão mostrados no HUD (50) seguem o esquema ativo, com um conjunto de ícones para teclado e mouse e outro para controle, no estilo da art bible (seção de UI). Nenhum som próprio: o retorno do aperto é a animação (Pilar 2).

## Game Feel

- **Zero atraso próprio:** um golpe sai no aperto (F3), dentro de 1 quadro (F5).
- **Defesa num botão só, sem atraso:** o parry sai no `aperto`; segurar o botão leva ao bloqueio pela janela de cancelamento do parry, aberta a partir do quadro 6 (GDD da Defesa 13). Resolvido em 2026-12-24; o risco original (parry na soltura, ~100 ms de atraso) não existe mais. Ainda é um teste do Nível 0: se o jogador apertar para bloquear e aparar sem querer, a tabela em dados permite separar em dois botões.
- **Diagonal sem vantagem** (F4) e **analógico com gradação** (F1): o guerreiro anda devagar quando o polegar pede devagar.
- **Troca de dispositivo invisível:** pegar o controle no meio da luta não pede menu; só os ícones mudam.

## UI Requirements

O Input não desenha interface. Fornece ao HUD (50) o esquema ativo e o nome da tecla atual de cada ação (com sobrescritas), para prompts como "[E] Pegar". A tela de remapeamento é das Configurações (53, VS). **Debug (56):** painel com o esquema ativo, a intenção (seta), o estado de cada reconhecedor de gesto e os últimos pedidos emitidos com carimbo de quadro.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Giro publicado, sinais crus, sensibilidade é da câmera | Câmera (2) | Regras 4 e 11; F2 | Designed (2026-12-24) |
| Buffer, formato do pedido, ordem do passo, mobilidade e giro | Frame data (5) | Regras 4, 8 e 9 | Designed (2026-12-24) |
| Mapas por estado, pausa por motivo, foco | Bootstrap (59) | Regras 2, 10 e 12 | Designed (2026-12-24); motivo "controle" é novo e deve entrar na lista de motivos do 59 |
| Definição de conteúdo `controle.<classe>` | Banco de dados (6) | Regra 7 | Designed (2026-12-24); tipo novo a registrar no 6 |
| Input System, legado proibido | `docs/engine-reference/unity/modules/input.md` (escrito para 6.3) | Regra 1 | 6.7 torna o Input System core package (VERSION.md); API de rebinding não reverificada no 6.7 |
| Parry e bloqueio | Defesa (13) | Tensão (1); Game Feel | Designed (2026-12-24): aperto → parry, segurar → bloqueio |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = teste de unidade com dispositivo virtual do Input System (eventos injetados); **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** analógico com |v| = 0.5, **THEN** intensidade = 0.4375 ± 0.001. **GIVEN** |v| = 0.1, **THEN** intensidade 0.
2. **[Auto]** (F2) **GIVEN** giro da câmera 90° e analógico para a frente, **THEN** direção no mundo = (1, 0, 0) ± 0.001.
3. **[Auto]** (F4) **GIVEN** W + D, **THEN** direção (0.707, 0, 0.707) no mundo com giro 0° e intensidade 1. **GIVEN** W + S, **THEN** intensidade 0.
4. **[Auto]** (F3) **GIVEN** o botão de fraco sem `segurar` mapeado, **WHEN** apertado no quadro 100, **THEN** o pedido `fraco` entra no buffer do 5 no quadro 100.
5. **[Auto]** (F3) **GIVEN** Defesa com t_segurar 0.25 s, **WHEN** apertada e solta após 0.12 s, **THEN** sai um pedido `parry` no aperto e nada mais. **WHEN** segurada 0.3 s, **THEN** sai `parry` no aperto, `bloqueio` em 0.25 s e `fim_bloqueio` na soltura.
6. **[Auto]** (regra 9) **GIVEN** fraco e esquiva com o mesmo carimbo, **THEN** os pedidos são entregues como fraco e depois esquiva, e o buffer fica com `esquiva`.
7. **[Auto]** (regra 10) **GIVEN** fraco segurado durante a pausa, **WHEN** a pausa termina, **THEN** nenhum pedido sai até soltar e apertar de novo; a intenção de movimento de W segurado vale no primeiro quadro.
8. **[Auto]** **GIVEN** o bloqueio segurado, **WHEN** a pausa entra e Defesa é solta durante a pausa, **THEN** nada é entregue na pausa e, na retomada, sai uma borda de soltura com o tempo da retomada, consumida na etapa 6 do primeiro passo, fora do buffer (ADR-003 §5; GDD 5, regra 15.6). **WHEN** Defesa continua segurada na retomada, **THEN** nenhuma soltura sai. *(alinhado em 2026-12-25 às decisões do lote pós-stories)*
9. **[Auto]** (regra 2) **GIVEN** o Bootstrap em Carregando, **WHEN** qualquer tecla de gameplay é apertada, **THEN** nenhum pedido e intenção zero.
10. **[Auto]** (regra 3) **GIVEN** esquema Teclado+Mouse, **WHEN** o analógico do controle passa de 0.3, **THEN** o esquema ativo vira Controle e o HUD recebe o aviso no mesmo quadro. **WHEN** passa só de 0.2, **THEN** nada muda.
11. **[Auto]** (regra 12) **GIVEN** Jogando com esquema Controle, **WHEN** o controle desconecta, **THEN** o Bootstrap recebe pedido de pausa com motivo "controle". **WHEN** uma tecla é apertada, **THEN** o pedido é retirado.
12. **[Auto]** (regra 13) **GIVEN** escala_vibracao 0.5 e um pedido de intensidade 1.0, **THEN** o motor recebe 0.5. **GIVEN** escala 1.0 e pedido 1.0, **THEN** recebe 0.8 (vibracao_max). **GIVEN** pausa, **THEN** 0.
13. **[Auto]** **GIVEN** WASD (intensidade 1) e analógico a 0.4 no mesmo quadro, **THEN** a intenção usa o teclado; não há soma.
14. **[Auto]** (regra 15) **GIVEN** dois Play Mode seguidos sem domain reload, **THEN** nenhum reconhecedor mantém estado do primeiro (teste de estado limpo).
15. **[Auto]** **GIVEN** uma busca no código do jogo, **THEN** zero usos de `UnityEngine.Input.` (classe legada).
16. **[Auto]** (F5) **GIVEN** 1000 quadros com eventos injetados, **THEN** o custo médio do Input ≤ 0.1 ms por quadro no perfilador.
17. **[Play]** Nível 0: Victor joga 10 minutos no teclado e 10 no controle e consegue fazer fraco-fraco-forte, esquiva e parry em cada um sem consultar a tabela depois de 2 minutos. Registrar parries involuntários ao tentar bloquear e o tempo entre o aperto e a entrada efetiva em bloqueio em cada dispositivo.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| ~~Parry e bloqueio no mesmo botão?~~ Resolvido no GDD da Defesa (13): aperto → parry, segurar → bloqueio. Confirmar no playtest. | Playtest | Nível 0 |
| Pulo existe? Não está no conceito nem no combate núcleo. | game-designer (Locomoção 3) | GDD da Locomoção |
| Forte carregado (segurar) para alguma arma? Atrasaria o forte (F3). | GDD do Ataque (12) | Ao escrever o 12 |
| Mira de magia (cajado) com mouse: precisa de um modo de mira? | GDD de Magia (22, VS) | VS |
| Rebinding no 6.7: API e formato das sobrescritas não reverificados. | unity-specialist | Antes do GDD das Configurações (53) |
