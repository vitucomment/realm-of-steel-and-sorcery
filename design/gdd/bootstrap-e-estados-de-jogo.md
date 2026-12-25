# Bootstrap e estados de jogo

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso), indiretamente; "Recuperação da falha: tentar de novo rápido" (conceito, Flow State Design)
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (aplicado por Igris na própria sessão; Pilar 2 cumprido por regras: pausa no mesmo quadro, buffer congelado, escala de tempo única)

## Summary

O Bootstrap liga o jogo numa cena persistente, inicializa os serviços globais em ordem fixa e é o único dono do estado de jogo (Inicialização, Menu principal, Carregando, Jogando, Derrota, Encerrando, Erro), da pausa e da escala de tempo. Para o jogador, ele garante pausa no mesmo quadro, troca de cena sem input fantasma e volta à luta em até 5 s depois de morrer, cumprindo "tentar de novo rápido" do conceito. Existe para que nenhum sistema decida sozinho sobre tempo, input ou cena, o que viraria bug sistêmico.

> **Quick reference** — Layer: `Foundation` · Priority: `MVP` · Key deps: `None`

## Overview

O Bootstrap e estados de jogo é a camada que liga o jogo e decide em que modo ele está. Ao abrir o executável, ele sobe uma cena persistente que nunca é descarregada. Nela, inicializa em ordem fixa os serviços dos outros sistemas: banco de dados, input, áudio, save e debug. Depois leva o jogador à primeira cena: a arena no MVP, o menu principal a partir do Vertical Slice. A partir daí, ele é o único dono do **estado de jogo global** (Inicialização, Menu principal, Carregando, Jogando, Derrota, Encerrando e Erro), dos pedidos de **pausa** e da **escala de tempo do jogo**. Toda troca de cena passa por ele, com fade e, quando a carga demora, tela de carregamento.

O jogador não interage com ele diretamente. Sente o efeito quando a pausa congela o mundo no mesmo instante, quando a morte leva de volta à luta em poucos segundos e quando nada trava, pisca ou quebra entre uma cena e outra. Sem ele, cada sistema decidiria sozinho quando pausar, quando aceitar input e como trocar de cena, e os conflitos entre eles virariam bugs sistêmicos: input vazando para o combate durante um menu, inimigo atacando durante o carregamento, hit-stop desfazendo uma pausa.

Fronteira com outros sistemas: o **como** carregar zonas é do Carregamento de zonas (7), a partir do Vertical Slice. O **o que** salvar é do Save/load (9). **Para onde** o jogador volta ao morrer é do Morte e retorno (26). O Bootstrap só fornece a máquina de estados, a transição e os ganchos. Detalhes de implementação (cena persistente aditiva, registro de serviços sem singleton estático, reinício de estado sem recarga de domínio) → viram ADR.

## Player Fantasy

**Indireta: o jogo nunca fica entre você e a luta.**

O momento-âncora é a morte contra o chefe da arena. O golpe pesado acerta, a tela escurece com a mensagem de derrota e, antes que a frustração vire desistência, o jogador já está de novo de pé na entrada da arena, com o padrão de ataque do chefe fresco na memória. O conceito promete exatamente isto em "Recuperação da falha: tentar de novo rápido; a falha ensina". O tempo entre morrer e voltar a ter controle é curto o bastante para a tentativa seguinte ser uma continuação da anterior, e não um recomeço.

O segundo momento é a pausa. O jogador aperta Esc no meio de uma esquiva e o mundo congela naquele quadro exato, com a lâmina do inimigo parada no ar. Ao despausar, tudo continua de onde estava: nenhum golpe se perde e nenhum input fantasma dispara. Isso serve o **Pilar 2 (Golpe com peso)**: "Cada ataque e cada feitiço tem animação, compromisso e consequência." Se a pausa ou a troca de cena comessem quadros de um golpe ou de uma janela de parry, o compromisso perderia o sentido.

O que essa fantasia exige do resto do design: uma meta de tempo de retentativa medida (Formulas, F3), pausa no mesmo quadro (Game Feel) e uma regra que impeça qualquer sistema de mexer no tempo ou no input por fora do Bootstrap (Core Rules).

*Alternativas consideradas e descartadas:* "o mundo é contínuo" (zonas sem tela de carregamento) foi descartada porque contradiz a restrição indie (zonas conectadas, sem streaming contínuo). "Controle total do ritmo" (pausa em qualquer lugar, inclusive no carregamento) foi descartada porque a pausa durante carga não traz nada ao jogador e complica a máquina de estados.

## Detailed Design

### Core Rules

**Visão das lentes (aplicadas por Igris, sem agentes):**
- *systems-designer:* a pausa não pode ser um estado da máquina principal. Se fosse, "pausado durante Derrota" e "menu aberto durante pausa" virariam combinações de estados. Pausa é um **modificador** com contagem de pedidos, por cima de Jogando. Toda transição precisa de prioridade definida quando duas chegam no mesmo quadro.
- *gameplay-programmer:* o buffer de pedidos do combate (Frame data, sistema 5; corrigido em 2026-12-24, antes dizia sistema 1) não pode disparar uma ação guardada de antes da pausa ao despausar, nem receber teclas apertadas durante a pausa. Timers de hit-stop e de efeitos precisam de um relógio que pare na pausa e não acelere depois dela.
- *engine-programmer:* no Unity 6.6+ projetos novos entram no Play Mode sem recarregar o domínio, então nenhum estado estático pode guardar o estado de jogo entre execuções no Editor. A cena persistente nunca descarrega, e as cenas de conteúdo entram e saem de forma aditiva. → ADR.
- *Tensão decidida (delegada a Igris):* menus de jogo (inventário, equipamento, árvore, grimório) **pausam** o jogo. Num jogo single player sem pressão de multiplayer, pausar é mais acessível e não tira nada da maestria. A pausa não vira vantagem tática degenerada, porque o jogador não age enquanto está pausado (ver Edge Cases).

**Regras:**

1. **Cena persistente.** O executável abre sempre na cena de Bootstrap. Ela contém os serviços globais e nunca é descarregada. Toda outra cena (arena, zonas, menu principal) é carregada e descarregada por cima dela.
2. **Inicialização determinística.** Os serviços sobem numa ordem fixa, definida em dados: a ordem da lista no `BootstrapConfig` decide a ordem das chamadas de `Install`. Cada serviço é marcado como **obrigatório** ou **opcional**. Ordem do MVP: Banco de dados (6) → Input (1) → Áudio (52). O Debug (56, só em build de desenvolvimento) **não** está na lista: entra pelos instaladores de dev (`IDevInstaller`), depois do selo do resolvedor do jogo *(alinhado em 2026-12-25 às decisões do lote pós-stories)*. A partir do Vertical Slice entram Configurações (53), Save/load (9) e Carregamento de zonas (7).
3. **Falha de serviço.** Se um serviço obrigatório falha ao inicializar, o jogo vai para o estado Erro com o nome do serviço. Se um opcional falha, o Bootstrap registra um aviso no log e segue sem ele.
4. **Sem acesso global estático.** Os sistemas recebem os serviços de que precisam por injeção no momento em que são criados, nunca por um singleton estático (padrão de código do projeto). Ao entrar no Play Mode no Editor, todo estado do Bootstrap é zerado explicitamente.
5. **Primeira cena por dados.** Depois da inicialização, o Bootstrap carrega a cena definida em `cena_inicial`: no MVP, a arena; a partir do Vertical Slice, o menu principal. Em build de desenvolvimento, o debug (56) pode sobrescrever esse valor.
6. **Dono único do estado global.** Só o Bootstrap muda o estado de jogo. Os outros sistemas fazem **pedidos de transição** (carregar cena, derrota, encerrar) e ouvem o **evento de mudança de estado** (estado anterior, estado novo, motivo).
7. **Fila de transições.** Os pedidos de transição são processados uma vez por quadro, num ponto fixo do ciclo, antes da lógica de jogo. Se vários chegam no mesmo quadro, vence a maior prioridade: **Encerrar > Erro > Derrota > Carregar cena > pedidos de pausa**. Os perdedores são descartados com registro no log, exceto Encerrar, que nunca se perde.
8. **Pausa por pedidos.** Pausar não é uma troca de estado: é um pedido com um **motivo** (menu de pausa, menu de jogo, perda de foco da janela, controle desconectado — Input 1, debug). O jogo fica pausado enquanto houver pelo menos um pedido ativo. Cada pedido é retirado pelo mesmo dono que o fez. A pausa só é aceita no estado Jogando.
9. **Relógio de jogo.** O Bootstrap publica dois relógios. O **tempo de jogo** para na pausa e obedece à escala de tempo (F1). O **tempo real de interface** nunca para. Em desenvolvimento, só o Bootstrap pode conceder um passo manual (Debug 56). Em Jogando com pausa exclusiva de debug, cada solicitação F5 concede 1/60 s a toda a simulação, preservando o bloqueio do input de gameplay e a escala contínua zero. Pedidos incompatíveis com o estado ou motivos de pausa são descartados no próprio quadro. Combate, IA, animação de personagens, física, efeitos de estado e timers de hit-stop usam o tempo de jogo. Menus, fades e telas de transição usam o tempo real de interface.
10. **Dono único da escala de tempo.** Nenhum sistema altera a escala de tempo global da engine diretamente. Quem precisa de câmera lenta global (impacto 18, debug 56) faz um **pedido de lentidão** com valor e duração. O Bootstrap combina os pedidos pela fórmula F1. A duração de um pedido de lentidão conta em tempo de jogo, então não corre durante a pausa.
11. **Input por estado.** Cada estado ativa um conjunto de mapas de ação do Input System, definido em dados. Os mapas são quatro: `gameplay`, `ui`, `sistema` e `debug`. Em Jogando sem pausa: `gameplay` e `sistema` (pausa e abrir inventário, entregues à UI por `IUiCommandSource`). Com tela no topo da pilha (pausa ativa): `ui` *(alinhado em 2026-12-25 às decisões do lote pós-stories)*. Em Carregando: nenhum mapa, exceto o atalho do sistema para fechar a janela. Ao entrar em pausa, o buffer de pedidos do combate (Frame data, 5) fica **congelado** automaticamente, porque a validade dos pedidos conta em tempo da ação, que para com o tempo de jogo. Teclas apertadas durante a pausa vão para o mapa `ui` e nunca viram pedidos. Ao despausar, o buffer retoma com o que já tinha antes da pausa.
12. **Transição de cena.** Todo carregamento segue a mesma sequência: fade de saída → descarregar a cena anterior → carregar a nova → esperar os **participantes de prontidão** → fade de entrada → Jogando (ou Menu principal). Se a carga passa do limiar F2, aparece a tela de carregamento, que fica no mínimo `t_min_tela`.
13. **Prontidão.** Um sistema da cena nova que precisa terminar algo antes do jogador ter controle (gerar inimigos, posicionar o jogador, restaurar estado salvo) se registra como participante de prontidão e avisa quando está pronto. O Bootstrap só sai de Carregando quando todos avisaram ou quando estoura `timeout_carregamento` (vai para Erro e registra quem não respondeu).
14. **Derrota.** Quando o jogador morre (o Dano 15 chama `IGameOutcomeSink.ReportDefeat` ao fechar o lote, ADR-001, 2026-12-24), o Bootstrap entra em Derrota. A tela de derrota aparece e o input de gameplay é desligado. A partir de `t_derrota_min` o jogador pode apertar para continuar, e em `t_derrota_auto` o jogo continua sozinho. **MVP:** continuar recarrega a arena do zero. **A partir do Vertical Slice:** continuar entrega o controle ao Morte e retorno (26), que pede a carga do santuário.
15. **Encerrar.** Fechar a janela ou escolher Sair gera um pedido Encerrar. O Bootstrap avisa os ouvintes de encerramento (o save, a partir do Vertical Slice) e espera até `timeout_encerramento` antes de fechar.
16. **Perda de foco.** Se a janela perde o foco em Jogando e a configuração `pausar_ao_perder_foco` está ligada (padrão: ligada), entra um pedido de pausa com motivo "foco". Ele é retirado quando o foco volta, mas o menu de pausa continua aberto se o jogador o abriu nesse meio-tempo.

### States and Transitions

| Estado | Entra quando | Sai para | Gatilho da saída | Input ativo | Tempo de jogo |
|---|---|---|---|---|---|
| **Inicialização** | Executável aberto | Carregando | Todos os serviços obrigatórios prontos | Nenhum | Parado |
| | | Erro | Falha de serviço obrigatório | | |
| **Menu principal** (VS+) | Carga do menu principal terminou | Carregando | Novo jogo / Continuar (55) | Interface | Parado |
| | | Encerrando | Sair | | |
| **Carregando** | Pedido Carregar cena aceito | Jogando / Menu principal | Todos os participantes prontos e fade de entrada concluído | Nenhum (só fechar janela) | Parado |
| | | Erro | `timeout_carregamento` estourado ou falha de carga | | |
| **Jogando** | Fim de Carregando para uma cena de jogo | Carregando | Pedido Carregar cena (porta de zona, reinício, debug) | Gameplay; Interface com pausa ativa | Corre (para com pausa) |
| | | Derrota | Morte do jogador | | |
| | | Encerrando | Sair (menu de pausa) ou fechar janela | | |
| **Derrota** | Morte do jogador em Jogando | Carregando | Continuar (tecla após `t_derrota_min` ou automático em `t_derrota_auto`) | Só "continuar" | Parado após a dessaturação de ≈ 0,5 s (a pose congela, art bible Seção 2); os timers da tela usam o tempo real de interface |
| | | Encerrando | Fechar janela | | |
| **Encerrando** | Pedido Encerrar | (fim do processo) | Ouvintes concluídos ou `timeout_encerramento` | Nenhum | Parado |
| **Erro** | Falha de serviço obrigatório ou de carga | Carregando | "Tentar de novo" (recarrega a última cena pedida) | Interface | Parado |
| | | Encerrando | "Sair" | | |

**Modificador Pausado** (não é estado): existe só dentro de Jogando, enquanto houver um pedido de pausa ativo. Ao sair de Jogando por qualquer transição, todos os pedidos de pausa são retirados.

Transições inválidas (pedido descartado com registro no log): pausa fora de Jogando; Derrota fora de Jogando; Carregar cena durante Inicialização ou Encerrando. Carregar cena durante Carregando fica numa vaga única de espera (ver Edge Cases).

### Interactions with Other Systems

| Sistema | O que entra no Bootstrap | O que sai do Bootstrap | Dono da interface |
|---|---|---|---|
| Banco de dados (6) | Dados de configuração do Bootstrap (ordem de serviços, cena inicial, mapas de input por estado, tempos) | Inicialização do serviço em primeiro lugar | Bootstrap (contrato de serviço); 6 (formato dos dados) |
| Input (1) | — | Mapa de ação ativo por estado (o buffer de pedidos é do Frame data, 5, e congela pelo tempo de jogo) | Bootstrap |
| Áudio (52) | — | Evento de mudança de estado e de pausa (o áudio aplica o snapshot de pausa e abafa a mixagem) | Bootstrap emite; 52 decide o som |
| Debug (56) | Pedido de cena inicial, de recarga e de lentidão (multiplicador) | Tempo de jogo, estado atual | Bootstrap |
| Dano (15) | Evento de morte do ator jogador | — | 15 publica o evento genérico por ator; Bootstrap filtra o jogador |
| Impacto (18) | Pedido de lentidão global (só no golpe final num chefe; o hit-stop é local, GDD do 18) | Tempo de jogo | Bootstrap |
| Câmera (2), Locomoção (3), IA (20), Animação (4), Frame data (5) | — | Tempo de jogo (param na pausa) | Bootstrap |
| HUD de combate (50) | — | Estado e pausa via view model (o HUD some em Carregando e Derrota) | Bootstrap expõe; 50 desenha |
| Loot (37) | — | Nenhum direto no MVP; no reinício da arena o drop some com a cena | — |
| Carregamento de zonas (7, VS) | Participação de prontidão; pedido Carregar cena das portas | A sequência de transição chama 7 para a carga real | Bootstrap (sequência); 7 (como carregar) |
| Save/load (9, VS) | Ouvinte de encerramento; participante de prontidão ao restaurar | Gancho de Encerrando e de Carregando | Bootstrap (ganchos); 9 (o que salvar) |
| Morte e retorno (26, VS) | Pedido Carregar cena do santuário | Fim de Derrota entrega o controle a 26 | Bootstrap (Derrota); 26 (destino) |
| Menus (51, VS), Configurações (53, VS) | Pedido de pausa (motivo "menu de jogo"); valor de `pausar_ao_perder_foco` | Estado de pausa | Bootstrap |
| Menu principal (55, VS) | Pedidos Carregar cena (novo jogo, continuar) e Encerrar | Estado Menu principal | Bootstrap (estado); 55 (tela) |

## Formulas

### F1. Escala de tempo de jogo

The escala_tempo_jogo formula is defined as:

`escala_tempo_jogo = (pedidos_pausa > 0) ? 0 : clamp( clamp(menor_lentidao, escala_min_lentidao, 1) × mult_debug, 0, escala_max )`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| pedidos_pausa | int | 0–∞ | calculated | Número de pedidos de pausa ativos (regra 8) |
| menor_lentidao | float | 0–1 | calculated | Menor valor entre os pedidos de lentidão ativos; 1 quando não há nenhum |
| escala_min_lentidao | float | 0.05–0.5 | data file | Piso da câmera lenta, para uma lentidão nunca se confundir com pausa |
| mult_debug | float | 0.1–4 | data file (só build de desenvolvimento; 1 em release) | Multiplicador do debug (56) para testar combate em câmera lenta ou acelerada |
| escala_max | float | 4 | constant | Teto absoluto, para a física não explodir |

**Output Range:** 0 (pausado) ou de 0.05 a 1 em jogo normal; até 4 só com debug. Escolher o *menor* pedido de lentidão, e não multiplicar os pedidos, evita que dois hit-stops simultâneos virem 0.1 × 0.1 = 0.01, um congelamento que parece travamento.
**Example:** sem pausa, um hit-stop global pede 0.1 e um efeito de debug pede 0.5 → menor_lentidao = 0.1 → clamp(0.1, 0.05, 1) = 0.1 × mult_debug 1 = **0.1**. O jogador aperta Esc → pedidos_pausa = 1 → **0**.
**Boundaries checados:** menor_lentidao = 0 → 0.05 (piso); mult_debug fora da faixa → recusado na entrada do debug; sem pedidos de lentidão → 1.

### F2. Duração da transição de cena

The t_transicao formula is defined as:

`t_transicao = t_fade_saida + t_espera + t_fade_entrada`, com `t_espera = (t_carga ≤ limiar_tela) ? t_carga : max(t_carga, t_exibicao + t_min_tela)`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| t_fade_saida | float (s) | 0.1–1.0 | data file | Escurecer a tela. Padrão 0.35 s |
| t_fade_entrada | float (s) | 0.1–1.5 | data file | Clarear a tela. Padrão 0.5 s (um pouco mais longo, para o jogador se orientar) |
| t_carga | float (s) | 0–timeout_carregamento | calculated | Descarregar, carregar e esperar a prontidão, medido em tempo real |
| limiar_tela | float (s) | 0.2–1.0 | data file | Até esse limite inclusive, só o fade. Padrão 0.5 s |
| t_exibicao | float (s) | ≥ limiar_tela | medido | Tempo desde o início da carga até o primeiro quadro visível da tela, na mesma origem de t_carga |
| t_min_tela | float (s) | 0.5–2.0 | data file | Tempo mínimo da tela de carregamento quando ela aparece, para não piscar. Padrão 1.0 s |

**Output Range:** com os padrões, de 0.85 s (carga instantânea) até ~31 s (carga no limite do timeout). Acima do limiar, uma carga de 0.51 s espera no mínimo 1.5 s para a tela permanecer visível por 1.0 s.
**Example:** carga de 0.6 s e tela visível a partir de 0.5 s → t_espera = max(0.6, 0.5 + 1.0) = 1.5 s → t_transicao = 0.35 + 1.5 + 0.5 = **2.35 s**. Uma carga de 0.3 s → t_espera = 0.3 s → **1.15 s**, sem tela.

### F3. Tempo de retentativa (morte → controle de volta)

The t_retentativa formula is defined as:

`t_retentativa = t_tela_derrota + t_transicao`, com `t_tela_derrota ∈ [t_derrota_min, t_derrota_auto]`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| t_tela_derrota | float (s) | t_derrota_min–t_derrota_auto | calculated | Quanto a tela de derrota ficou: até o jogador apertar "continuar" ou até o automático |
| t_derrota_min | float (s) | 0.5–3.0 | data file | Antes disso "continuar" é ignorado, para quem está martelando ataque não pular a tela sem querer. Padrão 1.5 s |
| t_derrota_auto | float (s) | t_derrota_min–6.0 | data file | Continua sozinho. Padrão 2.5 s (ler a derrota e respirar) |
| t_transicao | float (s) | F2 | calculated | Da fórmula F2 |
| meta_retentativa | float (s) | 5.0 | constant (meta de design) | Teto do MVP para o caminho automático, derivado de "tentar de novo rápido" |

**Output Range:** de ~2.35 s (o jogador aperta em 1.5 s e a carga é instantânea) até t_derrota_auto + F2.
**Example:** no caso de F2 com carga de 0.6 s, o caminho automático leva 2.5 + 2.35 = **4.85 s**. Apertando em 1.5 s, leva 1.5 + 2.35 = **3.85 s**.
**Consequência para o orçamento:** `t_espera ≤ meta_retentativa − t_derrota_auto − t_fade_saida − t_fade_entrada` = 5.0 − 2.5 − 0.35 − 0.5 = **1.65 s**. A arena do MVP deve carregar em até 1.65 s e, quando houver tela, exibi-la até 0.65 s após iniciar a carga. O automático foi ajustado de 3.0 para 2.5 s para preservar a meta de 5 s com 1 s completo de exibição. A partir do Vertical Slice, a meta da volta ao santuário é do sistema 26.

### F4. Limites de espera

`falha_carga = t_carga > timeout_carregamento` e `fechar_forcado = t_encerrando > timeout_encerramento`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| timeout_carregamento | float (s) | 10–120 | data file | Acima disso a carga vira Erro e o log nomeia o participante que não respondeu. Padrão 30 s, folgado para SSD de notebook |
| timeout_encerramento | float (s) | 1–15 | data file | Tempo máximo esperando os ouvintes de encerramento (o save) antes de fechar. Padrão 5 s |

**Output Range:** booleano. **Example:** um participante de prontidão travado → aos 30 s → Erro "Carregamento não concluído: [participante]".

*Lente systems-designer aplicada:* nenhum laço de realimentação; nenhum valor ilimitado depois dos clamps; nenhuma divisão.

## Edge Cases

**Transições simultâneas e fora de hora**
- **Se dois pedidos de transição chegam no mesmo quadro**: vence a prioridade da regra 7 (Encerrar > Erro > Derrota > Carregar cena > pausa). Os outros são descartados com registro no log, exceto Encerrar, que nunca se perde.
- **Se chega um pedido Carregar cena durante Carregando**: ele ocupa uma vaga única de espera e é executado assim que a carga atual termina. Um segundo pedido nessa situação substitui o primeiro (vale o mais recente). Isso evita cargas em cadeia por pedidos repetidos.
- **Se chega Encerrar durante Carregando**: a carga atual não é abortada no meio. O Encerrar espera o fim da carga ou o `timeout_carregamento`, o que vier primeiro. Abortar no meio deixaria cenas meio carregadas e o save poderia gravar estado incoerente.
- **Se chega um evento de morte do jogador fora de Jogando** (por exemplo, dano de um efeito na transição): é descartado com registro no log. Em Carregando o tempo de jogo está parado, então isso só acontece por bug, e o log serve para achá-lo.
- **Se o jogador morre no mesmo quadro em que aperta pausa**: Derrota vence (prioridade maior) e o pedido de pausa é descartado.

**Pausa**
- **Se chega um evento de morte com a pausa ativa** (algo roteirizado que ignora o tempo de jogo): todos os pedidos de pausa são retirados e o jogo entra em Derrota. A morte nunca fica escondida atrás de um menu.
- **Se a pausa entra durante um hit-stop**: a escala vai a 0 (F1). O pedido de lentidão conta em tempo de jogo, então o hit-stop retoma com a duração que faltava ao despausar. Nada se perde e nada se acelera.
- **Se o jogador aperta e solta ataque durante a pausa**: a tecla vai para o mapa `ui` e nunca entra no buffer de combate (regra 11) *(alinhado em 2026-12-25 às decisões do lote pós-stories)*. Ao despausar, nenhum golpe sai sozinho.
- **Se havia uma esquiva no buffer quando a pausa entrou**: o buffer congela com ela e a esquiva sai normalmente ao despausar, dentro da janela que ainda restava. *Pausar não é exploit:* durante a pausa o jogador vê a cena mas não age, e o tempo da janela não corre. Pausar para ler o telégrafo de um chefe é permitido de propósito (acessibilidade, jogo single player).
- **Se o jogador alterna a pausa em todo quadro**: não há perda nem ganho, porque o tempo de jogo só corre nos quadros despausados. Não há cooldown.
- **Se a janela perde o foco durante Derrota, Carregando ou Menu principal**: nenhum pedido de pausa é feito (regra 8: pausa só em Jogando). Os timers de Derrota usam o tempo real de interface e continuam correndo.
- **Se o foco volta com o menu de pausa aberto**: só o pedido "foco" é retirado e o menu continua aberto (regra 16).

**Inicialização e carga**
- **Se um serviço obrigatório falha ao inicializar**: o jogo entra em Erro com a mensagem "Falha ao iniciar: [serviço]" e as opções Tentar de novo / Sair. Nenhuma cena de jogo é carregada.
- **Se um serviço opcional falha** (por exemplo, o debug em build de desenvolvimento): aviso no log e o jogo segue. Quem depende dele recebe "serviço ausente" e precisa funcionar sem ele.
- **Se um participante de prontidão nunca responde**: aos `timeout_carregamento` → Erro com o nome do participante. "Tentar de novo" recarrega a mesma cena do zero.
- **Se a cena pedida não existe nos dados**: o pedido é recusado na hora, com Erro "Cena desconhecida: [id]". O jogo nunca carrega uma cena em branco.
- **Se o jogador fecha a janela durante a Inicialização**: o processo fecha direto, sem ouvintes de encerramento (ainda não há estado a salvar).
- **Se Play Mode é iniciado no Editor sem recarga de domínio**: todo estado do Bootstrap é zerado antes da inicialização (regra 4). Nenhum pedido de pausa ou de lentidão da sessão anterior sobrevive.

**Derrota**
- **Se o jogador aperta "continuar" antes de `t_derrota_min`**: a tecla é ignorada e não fica guardada.
- **Se o chefe também morre no quadro da morte do jogador**: Derrota vale (a morte do jogador é avaliada primeiro). No MVP a arena recarrega com o chefe vivo. O jogador nunca leva um drop que não pegou.
- **Se a recarga da arena falha durante a Derrota**: → Erro, com "Tentar de novo".

## Dependencies

**Upstream (este sistema depende de):** nenhum, de forma obrigatória. O Bootstrap é a raiz da Fundação.
- *Suave:* Banco de dados de conteúdo (6). Os dados de configuração do Bootstrap (ordem de serviços, cena inicial, tempos, mapas de input por estado) podem vir do banco. No MVP, o Bootstrap lê o próprio asset de configuração por referência direta, para não depender de 6 já estar pronto.

**Downstream (dependem deste sistema):**

| Sistema | Tipo | Interface |
|---|---|---|
| Banco de dados (6) | Obrigatória | Inicializado como primeiro serviço |
| Input (1) | Obrigatória | Recebe o mapa ativo por estado |
| Frame data (5) | Obrigatória | O buffer de pedidos congela pelo tempo de jogo |
| Câmera (2), Locomoção (3), Animação (4), Frame data (5), IA (20) | Obrigatória | Usam o tempo de jogo |
| Dano (15) | Obrigatória | Publica a morte do ator jogador, que dispara Derrota |
| Impacto (18) | Suave | Pedido de lentidão global, se o hit-stop for global |
| HUD de combate (50) | Obrigatória | View model de estado e pausa |
| Áudio (52) | Obrigatória | Eventos de estado e pausa |
| Debug (56) | Obrigatória | Cena inicial, recarga, multiplicador de tempo |
| Carregamento de zonas (7, VS) | Obrigatória | Executa a carga dentro da sequência do Bootstrap; participante de prontidão |
| Save/load (9, VS) | Obrigatória | Ouvinte de encerramento; participante de prontidão ao restaurar |
| Morte e retorno (26, VS) | Obrigatória | Recebe o controle ao fim da Derrota |
| Menus (51, VS) | Obrigatória | Pedido de pausa "menu de jogo" |
| Configurações (53, VS) | Suave | Valor de `pausar_ao_perder_foco` |
| Menu principal (55, VS) | Obrigatória | Estado Menu principal; pedidos de novo jogo, continuar e sair |

**Bidirecionalidade:** no índice de sistemas, só o 55 lista o Bootstrap em "Depends On". Os sistemas 1, 7, 9, 15, 26, 50, 51, 52 e 56 precisam citá-lo nos seus GDDs quando forem escritos, e a coluna do índice precisa ser atualizada (Phase 5).

## Tuning Knobs

Todos ficam no asset de configuração do Bootstrap (dados, nunca no código).

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| escala_min_lentidao | 0.05 | 0.05–0.5 | Câmera lenta fraca demais, o hit-stop global perde o impacto | Abaixo de 0.05 a lentidão parece travamento | Valores de lentidão pedidos pelo 18 |
| mult_debug | 1 | 0.1–4 (só dev) | Física instável acima de 4 | Abaixo de 0.1 parece pausa | escala_max |
| t_fade_saida | 0.35 s | 0.1–1.0 | Retentativa lenta (F3) | Corte seco, desorienta | meta_retentativa |
| t_fade_entrada | 0.5 s | 0.1–1.5 | Retentativa lenta (F3) | O jogador volta sem se orientar | meta_retentativa |
| limiar_tela | 0.5 s | 0.2–1.0 | Fade longo e escuro sem indicação de carga | Tela de carregamento piscando | t_min_tela |
| t_min_tela | 1.0 s | 0.5–2.0 | Espera artificial em toda carga média | Tela pisca | limiar_tela |
| t_derrota_min | 1.5 s | 0.5–3.0 | O jogador sente que o jogo segura ele | Pula a tela sem querer martelando ataque | t_derrota_auto (precisa ser ≤) |
| t_derrota_auto | 2.5 s | t_derrota_min–6.0 | Quebra a meta de 5 s (F3) | Não dá tempo de ler a derrota | Orçamento de carga da arena (F3) |
| timeout_carregamento | 30 s | 10–120 | Travamento longo antes do Erro | Erro falso em disco lento | — |
| timeout_encerramento | 5 s | 1–15 | Janela demora a fechar | Save cortado no meio (VS) | Tempo de gravação do 9 |
| pausar_ao_perder_foco | ligado | ligado/desligado | — | — | Exposto ao jogador nas Configurações (53, VS) |
| cena_inicial | arena (MVP) | id de cena válido | — | — | Debug (56) sobrescreve em dev |
| ordem_servicos | 6 → 1 → 52 → 56 | lista ordenada | — | — | Serviço fora de ordem → falha de dependência na inicialização |

## Visual/Audio Requirements

Categoria Core: seção opcional, preenchida por ter retorno ao jogador. Lente art-director aplicada a partir da art bible (Seções 2 e 4).
- **Fade:** para um escuro neutro, sem efeitos de transição (sem dissolver, sem desfoque), coerente com o estilo pintado contido. A cor exata do fade não está definida na art bible: é questão aberta para o art-director.
- **Tela de carregamento:** fundo escuro com uma ilustração ou o brasão da região e um indicador discreto de progresso (sem barra de porcentagem falsa). No MVP, só o indicador.
- **Tela de derrota:** segue a linha "Morte / derrota" da art bible (Seção 2): dessaturação rápida (≈ 0,5 s) até quase monocromático, vinheta e **sem vermelho** (reservado ao golpe imbloqueável). A pose congela e fica um único ponto quente visível, o âmbar do lugar de retorno. Texto grande e centralizado por cima da cena, sem cortar para preto, para o jogador ver onde caiu. No MVP o lugar de retorno é a entrada da arena.
- **Pausa:** a cena congelada continua visível por trás do menu, com leve escurecimento.
- **Áudio (sistema 52):** na pausa, snapshot que abafa a mixagem de jogo e mantém a música baixa. Na derrota, um som único de queda e a música corta. No fade de saída, a mixagem de jogo desce junto com o fade. O Bootstrap só emite os eventos; o som é do 52.

📌 **Asset Spec** — os requisitos visuais estão definidos. Depois da art bible aprovada, rodar `/asset-spec system:bootstrap-e-estados-de-jogo` para gerar as descrições da tela de carregamento e da tela de derrota.

## Game Feel

- **Pausa no mesmo quadro:** do aperto de Esc até o tempo de jogo parar, no máximo 1 quadro (≤ 16,7 ms a 60 fps). O menu pode aparecer depois, com animação, mas o mundo para antes.
- **Despausa limpa:** o primeiro quadro depois da pausa é idêntico ao último antes dela, sem tranco de física nem salto de animação.
- **Retentativa:** a meta F3 (≤ 5 s no caminho automático, ~3,9 s apertando) é uma meta de *feel*, não só técnica. Se no playtest do Nível 0 a retentativa parecer longa, os primeiros knobs a mexer são t_derrota_auto e t_fade_entrada.
- **Sem input fantasma:** nenhuma ação sai de uma tecla apertada durante pausa, carga ou derrota.

## UI Requirements

- **Menu de pausa (MVP):** Continuar, Reiniciar arena, Sair. A partir do Vertical Slice: Continuar, Configurações, Voltar ao menu principal, Sair.
- **Tela de derrota (MVP):** texto de derrota e a dica "Continuar" depois de `t_derrota_min`.
- **Tela de carregamento (MVP):** indicador de progresso.
- **Tela de erro (MVP):** mensagem com o nome do serviço ou da cena, mais Tentar de novo / Sair. Texto também no log.
- Todas navegáveis por teclado e controle, com o foco inicial definido. Textos com espaço para localização (+30%).

📌 **UX Flag — Bootstrap e estados de jogo**: este sistema tem requisitos de interface. Na Pre-Production, rodar `/ux-design` para o menu de pausa, a tela de derrota, a de carregamento e a de erro **antes** das epics. As stories devem citar `design/ux/[tela].md`, não este GDD.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Morte do ator jogador | Dano e pipeline de acerto (15) | Evento genérico por ator | Designed (2026-12-24): "ator morreu"; morte simultânea com o chefe = Derrota |
| Pedido de lentidão | Impacto e hit-stop (18) | Hit-stop local; lentidão global só no golpe final de chefe (0,3 por 0,6 s) | Designed (2026-12-24) |
| Buffer de pedidos | Frame data e arbitragem (5) | Validade em tempo da ação, congela na pausa | Designed (2026-12-24) |
| Snapshot de pausa | Áudio (52) | Mixagem | Designed (2026-12-24): barramentos de jogo pausam, UI segue |
| Destino após Derrota | Morte e retorno (26, VS) | Santuário | GDD não escrito |
| Sequência de carga | Carregamento de zonas (7, VS) | Como carregar | GDD não escrito |
| Ganchos de encerramento e prontidão | Save/load (9, VS) | O que salvar | GDD não escrito |
| Humor da derrota (dessaturação, vinheta, sem vermelho, ponto âmbar) | Art bible, Seção 2 (linha Morte / derrota) e 4.3 | Paleta | Aprovada |
| "Recuperação da falha: tentar de novo rápido" | Conceito, Flow State Design | Meta de retentativa | Aprovado |

## Acceptance Criteria

Lente qa-lead aplicada: um critério por regra principal e por fórmula, limites testados, pelo menos um critério entre sistemas. **[Auto]** = teste automatizado (EditMode/PlayMode). **[Tela]** = captura retida em `production/qa/evidence/`. **[Play]** = playtest.

**Inicialização**
1. **[Auto]** **GIVEN** a configuração com a ordem 6 → 1 → 52 → 56, **WHEN** o jogo inicia, **THEN** os serviços inicializam exatamente nessa ordem (registrada no log) e o estado vai para Carregando.
2. **[Auto]** **GIVEN** um serviço obrigatório configurado para falhar, **WHEN** o jogo inicia, **THEN** o estado vai para Erro, a mensagem nomeia o serviço e nenhuma cena de jogo é carregada.
3. **[Auto]** **GIVEN** um serviço opcional configurado para falhar, **WHEN** o jogo inicia, **THEN** há um aviso no log e o estado chega a Jogando.
4. **[Auto]** **GIVEN** uma sessão de Play Mode que terminou com a pausa ativa, **WHEN** o Play Mode é iniciado de novo sem recarga de domínio, **THEN** pedidos_pausa = 0 e a escala de tempo = 1.
5. **[Auto]** **GIVEN** `cena_inicial` = arena, **WHEN** a inicialização termina, **THEN** a arena é a cena carregada e o estado é Jogando.

**Transições**
6. **[Auto]** **GIVEN** o estado Jogando, **WHEN** chegam no mesmo quadro um pedido Carregar cena e um evento de morte do jogador, **THEN** o estado vai para Derrota e o pedido de carga é descartado com registro.
7. **[Auto]** **GIVEN** o estado Carregando, **WHEN** chegam dois pedidos Carregar cena (A, depois B), **THEN** ao fim da carga atual só B é carregada.
8. **[Auto]** **GIVEN** o estado Carregando, **WHEN** chega Encerrar, **THEN** a carga termina (ou estoura o timeout) antes de entrar em Encerrando.
9. **[Auto]** **GIVEN** um participante de prontidão que nunca responde e `timeout_carregamento` = 10 s no teste, **WHEN** a carga começa, **THEN** aos 10 s (± 1 quadro) o estado vai para Erro e o log nomeia o participante.
10. **[Auto]** **GIVEN** um pedido para uma cena inexistente, **WHEN** ele é processado, **THEN** o estado vai para Erro "Cena desconhecida" sem carregar nada.

**Pausa e tempo**
11. **[Auto]** **GIVEN** Jogando, **WHEN** o menu de pausa e a perda de foco pedem pausa e depois o foco volta, **THEN** o jogo continua pausado (pedidos_pausa = 1) até o menu ser fechado.
12. **[Auto]** **GIVEN** os estados Carregando, Derrota e Menu principal, **WHEN** chega um pedido de pausa, **THEN** ele é descartado e pedidos_pausa continua 0.
13. **[Auto]** (F1) **GIVEN** pedidos de lentidão 0.1 e 0.5, **WHEN** a escala é calculada, **THEN** = 0.1. **GIVEN** um pedido 0.0, **THEN** = 0.05. **GIVEN** pausa ativa, **THEN** = 0 independentemente dos pedidos.
14. **[Auto]** **GIVEN** um pedido de lentidão de 0.2 s em tempo de jogo, **WHEN** a pausa entra aos 0.1 s e dura 5 s, **THEN** ao despausar a lentidão continua por mais 0.1 s.
15. **[Auto]** **GIVEN** Jogando, **WHEN** o jogador aperta ataque durante a pausa e despausa, **THEN** nenhuma ação de ataque é disparada. **GIVEN** uma esquiva no buffer antes da pausa, **THEN** ela sai ao despausar.
16. **[Play]** **GIVEN** o jogador no meio de uma esquiva, **WHEN** aperta Esc, **THEN** o personagem para no mesmo quadro (verificado quadro a quadro no Profiler ou numa gravação a 60 fps) e, ao despausar, continua sem salto.
17. **[Auto]** **GIVEN** um sistema qualquer, **WHEN** ele tenta mudar a escala de tempo da engine por fora do Bootstrap, **THEN** um teste de varredura do código não encontra nenhuma escrita direta fora do Bootstrap.

**Carga e derrota**
18. **[Auto]** (F2) **GIVEN** cargas de 0, 0.3 e 0.5 s, **THEN** sem tela e transições de 0.85, 1.15 e 1.35 s. **GIVEN** carga de 0.6 s com primeiro quadro visível em 0.5 ou 0.55 s, **THEN** a tela aparece por 1.0 s e a transição dura 2.35 ou 2.40 s, respectivamente (± 1 quadro).
19. **[Auto]** (F3) **GIVEN** a tela de derrota, **WHEN** "continuar" é apertado em 1.0 s, **THEN** é ignorado. **WHEN** é apertado em 1.6 s, **THEN** a recarga começa. **WHEN** ninguém aperta, **THEN** a recarga começa em 2.5 s.
20. **[Play]** (F3, entre sistemas: 15 → 59 → arena) **GIVEN** a arena do MVP na RTX 4050 Laptop, **WHEN** o jogador morre para o chefe e não aperta nada, **THEN** o controle volta em ≤ 5.0 s, e o log registra t_espera ≤ 1.65 s, incluindo a duração mínima da tela quando exibida.
21. **[Auto]** **GIVEN** o jogador e o chefe morrem no mesmo quadro, **WHEN** os eventos são processados, **THEN** o estado vai para Derrota e, após a recarga, o chefe está vivo e não há drop na arena.
22. **[Tela]** Capturas do menu de pausa, da tela de derrota, da de carregamento e da de erro, retidas em `production/qa/evidence/`, mostrando: derrota dessaturada, com vinheta e sem vermelho (art bible, Seção 2), e a cena visível por trás da pausa.

**Encerrar**
23. **[Auto]** **GIVEN** um ouvinte de encerramento que leva 10 s e `timeout_encerramento` = 5 s, **WHEN** chega Encerrar, **THEN** o processo fecha aos 5 s (± 1 quadro).
24. **[Auto]** Em Jogando, pausar apenas por debug. F5 injeta um passo de 1/60 s sem liberar gameplay. Com perda de foco simultânea, F5 não avança nem deixa pedido para a volta do foco.

*Lacunas apontadas pela lente QA:* a regra 2 (ordem dos serviços do VS) só é testável quando 53, 9 e 7 existirem; o critério 20 depende do Dano (15) publicar o evento de morte; o critério 16 é de feel e fica como playtest.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| ~~O hit-stop do Impacto (18) é global ou local?~~ Resolvido em 2026-12-24 no GDD do 18: local; lentidão global só no golpe final de chefe. | — | — |
| Diálogo em texto (47) pausa o tempo de jogo ou só desliga o input de gameplay? Recomendação: só input, com o mundo seguindo (diálogos ficam em áreas seguras). | GDD do 47 | Vertical Slice |
| Padrão de implementação: cena persistente aditiva, registro de serviços por injeção, reinício de estado sem recarga de domínio. | `/architecture-decision` (ADR do Bootstrap) | Antes do código do MVP |
| A referência da engine não tem `modules/core.md`: o comportamento de Play Mode sem recarga de domínio no 6.7 (citado só para o 6.6) e a API de carga aditiva de cenas não foram confirmados contra a versão fixada. | technical-director | No ADR do Bootstrap |
| Meta de retentativa de 5 s: validar no playtest do Nível 0. | Victor + Igris | Protótipo do Nível 0 |
| Cor do fade e da tela de carregamento (a art bible não define). | art-director | Antes do `/asset-spec` deste sistema |
