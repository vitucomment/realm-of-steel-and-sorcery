# HUD de combate

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): sinal no inimigo, HUD mínimo em combate (art bible 7.A)
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; segue a art bible 7: o que importa no combate fica no inimigo, a tela mostra só vida, postura, recurso, slots, alvo e chefe)

## Summary

A interface fixa da tela durante o jogo. No MVP: vida e postura do jogador, slots de técnica com recarga, marcador do alvo travado com a vida e a postura dele, barra do chefe (nome, vida com marca de fase, postura), prompt de coleta e avisos curtos (pegou, equipou). Mínimo por regra da art bible: os sinais de combate ficam no inimigo (VFX 10), não no HUD. Lê os sistemas só por **view models** (nota TD B6) e nunca decide nada. UI Toolkit de runtime.

> **Quick reference** — Layer: `Presentation` · Priority: `MVP` · Key deps: `Câmera (2); Dano (15); Postura (16); Chefes (21); Atributos (58)`

## Overview

O HUD de combate é a parte da tela que o jogador lê sem tirar os olhos da luta. A art bible (7.A) fixa o limite: em combate, a tela mostra só **vida, postura e recurso de magia do jogador; slots; alvo travado; barra do chefe**. Todo o resto fica no mundo: os glifos de imbloqueável, parry e ponto fraco aparecem no inimigo (VFX 10), a quebra de postura se vê na pose, o poder brilha no cenário.

No MVP, o HUD tem cinco blocos:
1. **Jogador** (canto inferior esquerdo): barra de vida e, logo abaixo, barra de postura. A barra de recurso de magia existe no layout, oculta para o guerreiro.
2. **Slots** (inferior central): até 4 ícones com o botão do esquema ativo e o preenchimento da recarga; no MVP, um slot (golpe de ombro).
3. **Alvo travado** (no mundo, sobre o inimigo travado): marcador de trava e, para inimigos comuns, barras finas de vida e postura sobre a cabeça. Sem trava, nenhuma barra sobre inimigos.
4. **Chefe** (topo central): nome, barra de vida com a marca de fase (50%) e barra de postura, que aparece ao entrar em combate com o chefe.
5. **Contexto** (inferior direito, curto): prompt de coleta, avisos "Pegou"/"Equipado", item novo.

O HUD **lê** por view models que os sistemas publicam (Atributos 58, Postura 16, Câmera 2, Chefes 21, Ataque 12, Loot 37, Input 1). Não consulta componentes de jogo direto e não guarda estado de jogo. Some com o Bootstrap (59) fora de Jogando e na Derrota (a tela de derrota é do Bootstrap).

## Player Fantasy

O jogador quase não percebe o HUD: ele está olhando o inimigo, onde estão os sinais. Quando precisa saber quanto aguenta, a barra está no canto de sempre; quando o chefe aparece, o nome dele surge no topo como uma placa gravada, e a barra comprida diz que a luta vai ser longa. Nada pisca à toa, nada cobre o inimigo.

Serve o **Pilar 2 (Golpe com peso)** pela regra da art bible: "sinal no inimigo, HUD mínimo em combate".

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha UI systems:
- *game-designer:* só o necessário para decisões de combate: vida (risco), postura (quanto ainda bloqueio), recarga (posso usar a técnica?), vida e postura do alvo (falta pouco para quebrar?).
- *ux-designer:* posições fixas; contraste ≥ 4,5:1; texto ≥ 24 px de corpo em 1080p; escala de UI 80–150%; nada só por cor; prompt com o ícone do esquema ativo (Input 1).
- *ui-programmer:* UI Toolkit de runtime, um documento por bloco; view models com eventos (sem leitura por quadro, exceto as barras que interpolam); sem alocação por quadro.
- *art-director:* pergaminho sobre ferro (art bible 4.6), placa gravada para o nome do chefe, números tabulares (sem números de dano por padrão); nenhuma barra usa as cores reservadas do combate; animação de peso (≤ 150 ms, sem quique).
- *technical-artist:* barras desenhadas por shader simples ou elementos UI Toolkit, sem custo relevante; overlay acima do pós-processamento (não sofre bloom, para não virar flash).
- *Tensões decididas (delegadas a Igris):* (1) **Barra de postura do jogador sempre visível** (é o custo do bloqueio; sem stamina, é o recurso que o jogador gerencia). (2) **Barras sobre inimigos só no travado** (art bible: tela mínima). (3) **Sem números de dano** no MVP (opção no VS, Configurações 53).

### Core Rules

1. **Blocos e posições.** Cinco blocos (Overview) com âncoras relativas à tela, escaláveis (`escala_ui` 0,8–1,5). Margens de segurança de 5% da tela.
2. **View models.** Cada bloco assina um view model:
   - Jogador: `vida`, `vida_max`, `postura`, `postura_max` (Atributos 58), `estado_postura` (Postura 16);
   - Slots: ícone, tecla/botão (Input 1), recarga restante e total (Ataque 12);
   - Alvo: ator travado e ponto de trava (Câmera 2), vida e postura dele (58/16);
   - Chefe: nome-chave, vida, limiares de fase, postura, combate ativo (Chefes 21);
   - Contexto: item em foco e prompt (Loot 37), avisos (Inventário 35, Equipamento 36).
3. **Barras.**
   - Vida: barra cheia com uma **barra de perda** atrás que desce até o valor novo depois de `atraso_perda` (mostra o tamanho do golpe recebido);
   - Postura: barra que esvazia (Postura 16); **pisca** entre 0% e 25% (extremos excluídos) (prestes a quebrar) no máximo 2 vezes por segundo (piso de flashes da art bible);
   - Recuperação de postura: a barra sobe suavemente (interpolação, F1).
4. **Alvo travado.** Marcador sobre o ponto de trava (forma de anel partido, art bible 3.4, cor neutra); barras finas de vida e postura sobre a cabeça do inimigo comum travado. Chefe travado: só o marcador (a barra do chefe está no topo).
5. **Chefe.** Ao "combate ativo" do chefe (Chefes 21, IA percebeu o jogador), a barra entra deslizando (≤ 150 ms) com o nome em placa gravada. Marca de fase na barra. Some ao morrer o chefe, depois do golpe final (com a lentidão, Impacto 18), substituída pela tela de evento "chefe derrotado" (≈ 2,5 s, art bible 7.A).
6. **Slots.** Ícone gravado; preenchimento radial da recarga; ícone escurecido em recarga; pulso curto (1 vez) ao ficar pronto.
7. **Contexto.** Prompt de coleta com ícone do botão do esquema ativo e nome do item; avisos curtos (2,5 s) com fila de até 3.
8. **Visibilidade por estado.** Jogando sem pausa: blocos conforme gatilhos. Ameaça fora da tela mantém aviso sonoro (52), sem seta no MVP. Avaliar legenda direcional no VS. Pausa e menus: HUD oculto (o menu cobre). Carregando, Derrota, Menu principal: HUD oculto. Fora de combate (VS): só contexto e jogador esmaecido.
9. **Sem decisão.** O HUD nunca altera estado de jogo; não há botões clicáveis no HUD.
10. **Desempenho.** ≤ `teto_hud` ms por quadro; zero alocação por quadro.
11. **Acessibilidade.** Contraste ≥ 4,5:1 do texto contra o fundo (placa de fundo semitransparente); barras ≥ 3:1 na fronteira entre preenchido e trilho vazio (WCAG 1.4.11; a vida usa trilho #A89F8C e contorno claro, art bible 4.6); texto ≥ 24 px de corpo a 1080p; nada só por cor (a postura baixa pisca **e** muda o contorno); escala de UI; opção de reduzir flashes (o piscar vira contorno fixo).
12. **Sem estado estático.**

### States and Transitions

| Bloco | Oculto | Visível | Gatilho |
|---|---|---|---|
| Jogador, Slots | Fora de Jogando; pausa | Jogando | Bootstrap (59) |
| Alvo travado | Sem trava | Com trava | Câmera (2) |
| Chefe | Sem combate de chefe; após a morte | Combate ativo do chefe | Chefes (21) |
| Contexto | Sem item em foco nem aviso | Item em foco ou aviso | Loot (37), 35, 36 |

### Interactions with Other Systems

| Sistema | Entra no HUD | Sai do HUD | Dono da interface |
|---|---|---|---|
| Atributos (58) | Vida, postura (valores e máximos) | — | 58 (view model) |
| Postura (16) | Estado (pressionado, quebrado) | — | 16 |
| Dano (15) | "Acerto resolvido" (para a barra de perda e efeitos no alvo) | — | 15 |
| Câmera (2) | Alvo travado e ponto de trava | — | 2 |
| Chefes (21) | Nome, fases, combate ativo | — | 21 |
| Ataque (12) | Slots e recargas | — | 12 |
| Input (1) | Esquema ativo e nomes das teclas | — | 1 |
| Loot (37), Inventário (35), Equipamento (36) | Foco, prompt, avisos | — | 37, 35, 36 |
| Bootstrap (59) | Estado de jogo, pausa | — | 59 |
| Configurações (53, VS) | Escala de UI, redução de flashes, números de dano | — | 53 |

## Formulas

### F1. Interpolação das barras

The barra_exibida formula is defined as:

`exibido += (alvo − exibido) × (1 − e^(−dt_real / tau_barra))`; barra de perda: espera `atraso_perda` e então interpola com `tau_perda`

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| tau_barra | — | s | 0,03–0,2 | Padrão 0,06 (quase imediato) |
| atraso_perda | — | s | 0,2–1,0 | Padrão 0,5 |
| tau_perda | — | s | 0,1–0,5 | Padrão 0,25 |
| dt_real | — | s | — | Tempo real de interface (a barra anda mesmo em câmera lenta) |

**Example:** após 200 → 128, com tempos padrão, a barra principal indica 129,12 em 0,25 s. A barra de perda fica em 200 até 0,5 s e indica 154,49 em 0,75 s desde o golpe.

### F2. Tamanho mínimo e contraste

The legibilidade_hud formula is defined as:

`altura_texto_px = ceil(24 × altura_tela / 1080 × max(1, escala_ui))` com `contraste(texto, placa) ≥ 4,5`. Abaixo de 100%, encolhem ícones e espaçamentos, preservando o piso do texto.

**Example:** nas escalas 0,8 e 1,0, o texto mede 24 px em 1080p e 32 px em 1440p. Em 720p, a escala mínima de todo o HUD é 1,0 e o texto mede 16 px.

### F3. Custo do HUD

The custo_hud formula is defined as:

`custo ≤ teto_hud = 0,5 ms` por quadro (UI Toolkit, barras e marcador) com o chefe e 1 alvo travado.

## Edge Cases

- **Se o alvo travado morre**: o marcador some no mesmo quadro da morte; se a trava passa para outro (Câmera 2), aparece no novo.
- **Se o chefe e o jogador morrem no mesmo passo**: Derrota (Dano 15); a barra do chefe some com o HUD; não há tela de chefe derrotado.
- **Se a vida sobe e desce no mesmo passo** (cura e dano, VS): a barra de perda mostra só a perda líquida.
- **Se a escala de UI faz blocos se sobreporem** (escala 1,5 em 16:10): as âncoras empurram os blocos para a margem; o bloco de contexto sobe acima do de slots.
- **Se o jogador quebra**: a barra de postura fica vazia, contorno de alerta; volta cheia ao fim da quebra (Postura 16, regra 7).
- **Se a recarga de um slot termina durante a pausa**: impossível (tempo de jogo parado).
- **Se houver muitos avisos seguidos**: fila de 3; o mais antigo sai.
- **Se o esquema muda (teclado ↔ controle) com um prompt aberto**: o ícone troca no mesmo quadro.

## Dependencies

**Upstream:**
- *Obrigatória:* Câmera (2), Dano (15), Postura (16), Chefes (21), Atributos (58).
- *Suave:* Ataque (12), Input (1), Loot (37), Inventário (35), Equipamento (36), Bootstrap (59).

**Downstream:** nenhum sistema de jogo depende do HUD. Configurações (53, VS) ajusta as opções.

**Bidirecionalidade:** o índice lista para o 50: Câmera, Dano, Postura, Chefes, Atributos (+ Efeitos de estado e Magia no 1A). Todos já citam o HUD; 12, 1, 37, 35 e 36 também.

## Tuning Knobs

| Knob | Padrão | Faixa | Efeito |
|---|---|---|---|
| escala_ui ★ | 1,0 | 0,8–1,5 (720p: mín. 1,0) | Legibilidade |
| atraso_perda / tau_perda | 0,5 / 0,25 s | — | Leitura do tamanho do golpe |
| Limiar de alerta de postura | 25% | 15–40% | Aviso de quebra |
| Frequência do piscar | 2 Hz | ≤ 2 Hz | Piso de flashes da art bible |
| Duração dos avisos | 2,5 s | 1–5 | — |
| reduzir_flashes ★ | não | sim/não | Piscar vira contorno fixo |

★ = exposto nas Configurações (53, VS); no MVP, valores fixos.

## Visual/Audio Requirements

Segue a art bible 7.A e 4.6: pergaminho sobre ferro, ícones gravados monocromáticos, placa gravada no nome do chefe, números tabulares, animação de peso ≤ 150 ms sem quique. Nenhuma barra usa vermelho (imbloqueável), branco-frio (parry), amarelo-quente (ponto fraco) ou âmbar (poder). Vida em tom quente dessaturado, postura em tom metálico claro. Sons: entrada da barra do chefe (gongo curto), slot pronto (clique metálico), aviso de postura baixa (opcional, sutil) — eventos ao Áudio (52).

📌 **UX Flag — HUD**: rodar `/ux-design hud` em Pre-Production (design/ux/hud.md) com os cinco blocos, antes das histórias de implementação.

## Game Feel

- **Invisível até ser necessário:** o olho fica no inimigo.
- **O tamanho do golpe se vê:** a barra de perda mostra quanto doeu.
- **Postura como recurso lido:** o jogador vê quando parar de bloquear.
- **Chefe com peso:** placa e barra entram como a abertura de uma luta.

## UI Requirements

Este GDD é o próprio requisito de UI. Layout de referência (1080p, escala 1,0):

```
┌───────────────────────── [ CAPITÃO DA ARENA ] ─────────────────────────┐
│                  ███████████████|███████████  (vida, marca 50%)         │
│                  ▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬ (postura)                              │
│                                                                         │
│                         ◜ ◝  (marcador de trava no inimigo)            │
│                                                                         │
│ ██████████░░ (vida)                      [1]◔            [E] Pegar      │
│ ▬▬▬▬▬▬▬▬ (postura)                    (slot e recarga)   Couraça        │
└─────────────────────────────────────────────────────────────────────────┘
```

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| HUD mínimo, paleta, tipografia, acessibilidade | Art bible 7, 4.6 | Toda a regra | Aprovado |
| Vida e postura | Atributos (58), Postura (16) | Regras 2, 3 | Designed (2026-12-24) |
| Alvo travado | Câmera (2) | Regra 4 | Designed (2026-12-24) |
| Barra do chefe, fases | Chefes (21) | Regra 5 | Designed (2026-12-24) |
| Slots e recarga | Ataque (12) | Regra 6 | Designed (2026-12-24) |
| Prompt e avisos | Loot (37), Inventário (35), Equipamento (36), Input (1) | Regra 7 | Designed (2026-12-24) |
| View models (nota TD B6) | Índice de sistemas | Regra 2 | Aprovado |

## Acceptance Criteria

**[Auto]** = PlayMode com view models falsos; **[Shot]** = captura de tela retida em `production/qa/evidence/`; **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** vida 200 → 128 e tempos padrão, **THEN** após 0,25 s a diferença para 128 é ≤ 2 unidades. A barra de perda fica em 200 até 0,5 s e chega a 154,49 ± 0,1 em 0,75 s (amostras exatas a 60 Hz).
2. **[Auto]** (regra 3) **GIVEN** postura positiva abaixo de 25%, **THEN** a barra pisca a 2 Hz e o contorno muda; com `reduzir_flashes`, só o contorno muda.
3. **[Auto]** (regra 4) **GIVEN** trava num inimigo comum, **THEN** marcador e barras finas sobre ele; **GIVEN** sem trava, **THEN** nenhuma barra sobre inimigos.
4. **[Auto]** (regra 5) **GIVEN** combate ativo com o chefe, **THEN** a barra do chefe entra em ≤ 150 ms com o nome e a marca de 50%.
5. **[Auto]** (regra 6) **GIVEN** técnica em recarga de 8 s com 3 s passados, **THEN** o preenchimento mostra 37,5%.
6. **[Auto]** (regra 8) **GIVEN** pausa, **THEN** HUD oculto; despausar, **THEN** visível no mesmo quadro.
7. **[Auto]** (regra 9) **GIVEN** qualquer execução, **THEN** o HUD não escreve em nenhum sistema (verificação por interfaces só de leitura).
8. **[Auto]** (F3) **GIVEN** chefe e alvo travado, **THEN** custo ≤ 0,5 ms e zero alocações por quadro.
9. **[Auto]** (Edge Cases) **GIVEN** troca do esquema com um prompt aberto, **THEN** o ícone troca no mesmo quadro.
10. **[Shot]** Capturas do HUD em 720p, 1080p e 1440p, com o chefe e um alvo travado: nas escalas mínima e máxima, texto com pelo menos 16, 24 e 32 px respectivamente e nenhuma sobreposição de blocos.
11. **[Shot]** Contraste medido ≥ 4,5:1 nos textos e ≥ 3:1 na fronteira preenchido/vazio das barras, sobre a arena clara e escura.
12. **[Play]** Nível 0: depois da luta com o chefe, Victor diz o quanto de postura tinha "quase quebrando" pelo menos uma vez e não reclama de o HUD cobrir o inimigo.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Números de dano como opção. | Configurações (53) | VS |
| Glifos com prioridade em grupos (art bible 7.B). | VFX (10) / HUD | 1A (grupos) |
| Fontes e licenças. | art-director | Antes do VS |
| Bússola e HUD fora de combate. | ux-designer | VS |
