# Áudio

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "impacto e telegrafo são parte do combate" (conceito, Technical Considerations)
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; sinais sonoros com assinatura própria e nunca cortados, coerentes com a regra "a cor nunca é o único canal" da art bible 4.7; MVP com efeitos provisórios e sem música, como decidido no PR-SCOPE)

## Summary

O serviço de som do jogo. Toca **eventos de áudio genéricos** por ID (nota TD B6), pedidos por qualquer sistema com uma posição ou um ator: passos, cortes, impactos por material, sinais de combate, vozes de alerta, UI. Organiza tudo em **barramentos** (sinais, impacto, ações, ambiente, UI, música), com **prioridade** e limite de vozes. Os **sinais de combate** (imbloqueável, parry, ponto fraco) têm assinatura própria, saem no mesmo quadro do sinal visual e nunca são cortados. Pausa congela os sons de jogo. MVP: efeitos provisórios, sem música, com licença registrada por arquivo.

> **Quick reference** — Layer: `Presentation` · Priority: `MVP` · Key deps: `Controlador de animação (4); Dano (15)` · suave: `Impacto (18); VFX (10); Bootstrap (59)`

## Overview

O Áudio é o ouvido do combate. O conceito diz que impacto e telegrafo fazem parte da luta, e a art bible (4.7) exige que todo sinal de combate tenha **forma, movimento e som**: a cor nunca é o único canal. Este sistema garante o terceiro canal.

Funciona por **eventos**: um sistema pede "toque `som.impacto.metal.ponto_fraco` no ponto X" ou "toque `som.passo.terra` no pé do ator Y". O evento é uma definição em dados (`som.*` no Banco 6) com: as variações de arquivo, o barramento, a prioridade, o volume e o tom com variação, se é 3D e com que alcance, e o limite de repetição. Quem pede não conhece arquivos nem mixer; só o ID. Isso é o que a nota TD B6 chama de áudio por eventos genéricos.

As fontes de eventos no MVP:
- **Controlador de animação (4):** eventos de quadro dos clipes (passos, corte no ar, grito de esforço);
- **Impacto (18):** impactos por material e variante (normal, ponto fraco, bloqueio, parry, imune, final);
- **Frame data (5) / VFX (10):** sinais de combate (imbloqueável, janela de parry, ponto fraco), no mesmo quadro do sinal visual;
- **IA (20) e Chefes (21):** grito de alerta, urro da transição;
- **Postura (16):** "guarda partida" na quebra;
- **Loot (37), Equipamento (36), HUD (50):** pegar, equipar, slot pronto, barra do chefe.

Os sons são organizados em **barramentos** no mixer: Sinais, Impacto, Ações, Ambiente, UI e Música (vazio no MVP). Os **Sinais** têm prioridade máxima, nunca perdem a voz e, quando tocam, abaixam um pouco os outros barramentos de jogo (ducking), para que o aviso do golpe perigoso nunca se perca no barulho. Com o jogo pausado, os sons de jogo congelam e só a UI toca.

No MVP, os efeitos são **provisórios** (gerados por IA ou de bibliotecas gratuitas, restrição indie), e cada arquivo tem a sua **licença e origem registradas** na definição. Não há música no MVP (nota PR-SCOPE).

## Player Fantasy

O jogador **ouve** o golpe antes de ver. De costas para o chefe, um som agudo e cortante avisa o golpe vermelho; ele esquiva sem olhar. O parry tem um "tinido" limpo, inconfundível, que vira recompensa por si só. A lâmina na carne soa diferente da lâmina no escudo. No caos de um grupo, os avisos nunca se perdem.

Serve o **Pilar 2 (Golpe com peso)**: o som é metade do peso do golpe e um terço de cada sinal de leitura.

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Audio systems:
- *game-designer:* sinais sonoros são regras de jogo, não enfeite: precisam de assinatura única, prioridade máxima e o mesmo quadro do visual.
- *audio-director:* identidade sonora "ferro e couro, peso": impactos graves e curtos, sinais agudos e limpos, nada de música no MVP para ouvir o combate cru; ducking suave nos sinais.
- *sound-designer:* cada evento com 3–5 variações e variação de tom ± 5% contra repetição; categorias por material (carne, metal, madeira, osso, terra); limite de repetição por evento.
- *technical-artist / engine:* mixer da Unity com barramentos; pool de fontes de áudio 3D; carga dos clipes curtos na memória (descompactados ao carregar) e longos em streaming (VS).
- *Tensões decididas (delegadas a Igris):* (1) **Sem música no MVP** (PR-SCOPE). (2) **O som não sofre hit-stop nem câmera lenta**: o impacto toca no tempo real, no instante do contato (a lentidão do golpe final abaixa o tom do ambiente em 10%, efeito só de mixagem). (3) **Licença obrigatória por arquivo**: nenhum som entra sem origem e licença registradas.

### Core Rules

1. **Evento por ID.** Todo som é tocado por `tocar(id_evento, âncora)`, com âncora = posição no mundo, osso de um ator (segue o ator) ou "2D" (UI). Nenhum sistema toca arquivos diretamente.
2. **Definição do evento** (`som.<categoria>.<nome>` no Banco 6): `variacoes` (lista de clipes), `barramento`, `prioridade` (0–100), `volume` e `variacao_volume`, `tom` e `variacao_tom`, `espacial` (2D/3D), `dist_min`/`dist_max` (atenuação), `limite_repeticao` (máx. instâncias em `janela_repeticao`), `licenca` e `origem` por clipe (obrigatórios).
3. **Barramentos.** Master → { Sinais, Impacto, Ações, Ambiente, Música, UI }. Volumes por barramento (Configurações 53, VS). No MVP: Música vazio.
4. **Sinais de combate.** Eventos do barramento Sinais (imbloqueável, janela de parry, ponto fraco, prestes a quebrar no chefe) têm prioridade 100, **nunca são cortados** pelo limite de vozes nem pelo limite de repetição, e tocam **no mesmo passo** do pedido de sinal visual (VFX 10), pedidos pela mesma origem (Frame data 5 / Chefes 21). Para o aviso de postura, Áudio observa a fração publicada por Postura (16) no chefe ativo. Disparar uma vez ao passar de ≥ 25% para (0%, 25%), rearmar ao voltar a ≥ 25%. Ao cair direto para zero, tocar apenas a quebra. Enquanto tocam, aplicam ducking de `ducking_db` nos barramentos Impacto, Ações e Ambiente.
5. **Assinaturas.** Cada sinal da art bible 4.7 tem um som único e reconhecível de olhos fechados:
   - imbloqueável: agudo crescente e áspero, curto;
   - parry (janela aparável no inimigo): sino metálico curto e limpo;
   - parry bem-sucedido (Impacto 18): "tinido" brilhante, o som mais limpo do jogo;
   - ponto fraco: pulso duplo agudo.
6. **Variação.** A cada disparo, escolhe uma variação sem repetir a última (round-robin embaralhado) e aplica variação de tom e volume.
7. **Limite de vozes.** Pool normal de `vozes_max` fontes, todas emprestáveis. Se cheio, reutilizar imediatamente a fonte comum escolhida por F2. Fade de 30 ms só em encerramento voluntário com fonte disponível. Reservar mais 4 fontes exclusivas para saturação por sinais. Validar no build que o pico simultâneo de sinais de cada encontro cabe em `vozes_max + 4`, incluindo reaberturas e duração máxima dos clipes.
8. **Repetição.** Um evento não toca mais de `limite_repeticao` vezes em `janela_repeticao` (ex.: o giro acertando 5 alvos toca 3 impactos, não 5).
9. **Tempo.** Os sons tocam em tempo real: hit-stop e câmera lenta não alteram tom nem velocidade. **Pausa:** barramentos de jogo pausados (fontes pausam e retomam de onde estavam); UI continua. **Derrota:** sons de jogo com fade-out de 0,5 s; o som da derrota (UI) toca.
10. **Ouvinte.** O ouvinte fica na câmera, com a atenuação calculada a partir do personagem para os sons de combate próximos (híbrido: posição da câmera, distância do jogador), para que os golpes perto do personagem não fiquem baixos com a câmera recuada (chefe).
11. **Provisório e licença.** Todo clipe tem `origem` (gerado por IA com ferramenta X, biblioteca Y) e `licenca`; a validação do Banco (6) bloqueia o build sem esses campos.
12. **Genérico.** Nada específico de ator: os eventos vêm por ID de qualquer sistema.
13. **Sem estado estático.** Serviço criado pelo Bootstrap (ordem: Banco → Input → Áudio).

### States and Transitions

| Estado do serviço | Entra quando | Efeito |
|---|---|---|
| Ativo | Jogando sem pausa | Todos os barramentos |
| Pausado | Pausa (Bootstrap 59) | Barramentos de jogo pausados; UI ativa |
| Silenciando | Derrota, Carregando | Fade-out dos de jogo (0,5 s); UI ativa |
| Ducking | Sinal tocando | −`ducking_db` em Impacto, Ações, Ambiente |

### Interactions with Other Systems

| Sistema | Entra no Áudio | Sai do Áudio | Dono da interface |
|---|---|---|---|
| Controlador de animação (4) | Eventos de quadro com ID de som | — | 4 (eventos); 52 (IDs) |
| Impacto (18) | Impactos por material e variante | — | 18 |
| Frame data (5), Chefes (21) | Sinais (mesmo passo do VFX) | — | 5/21 |
| VFX (10) | — (pedidos paralelos pela mesma origem) | — | — |
| Dano (15) | "Acerto resolvido" (indiretamente, pelo 18) | — | 15 |
| IA (20), Postura (16), Loot (37), Equipamento (36), HUD (50) | Eventos próprios | — | cada um |
| Bootstrap (59) | Estado (pausa, derrota, carregando) | — | 59 |
| Banco de dados (6) | Definições `som.*` | — | 6; 52 (campos) |
| Configurações (53, VS) | Volumes por barramento | — | 53 |
| Debug (56) | — | Vozes ativas, cortes, eventos por segundo | 56 |

## Formulas

### F1. Volume final de uma instância

The volume_final formula is defined as:

`v = volume_evento × (1 ± variacao_volume) × vol_barramento × vol_master × atenuacao(d) × ducking`
`atenuacao(d) = 1` se `d ≤ dist_min`; `= dist_min / d` (curva logarítmica do motor) até `dist_max`; `0` além

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| d | — | m | ≥ 0 | Distância do ouvinte híbrido (regra 10) |
| dist_min / dist_max | — | m | — | Do evento. Impacto: 2 / 30. Passo: 1 / 15. Sinal: 3 / 40 |
| ducking | — | linear | — | 10^(−ducking_db/20) nos barramentos afetados; 1 nos outros |

**Example:** impacto a 6 m (dist_min 2) → atenuação 0,33 (−9,5 dB); com um sinal tocando (ducking 4 dB → 0,63) → 0,21 do volume do evento.

### F2. Escolha da voz a cortar

The voz_cortada formula is defined as:

`cortar = argmin(prioridade, −distância, −idade)` entre as comuns do pool normal cheio, incluindo o pedido se comum (em empate completo, rejeitar o novo). Se só houver sinais, recusar o comum ou usar a reserva para sinal. Esgotar também a reserva é erro de conteúdo, registrar falha sem interromper sinais ativos.

**Example:** 32 vozes ativas, chega um impacto (prioridade 60): a voz cortada é um passo distante (prioridade 20, a 14 m).

### F3. Latência

The latencia_audio formula is defined as:

`passo_envio = passo_evento_visual`. Medir separadamente `latência = instante_saída_audível − instante_pedido` em tempo real, meta ≤ 1 quadro + 20 ms.

**Example:** a 60 fps, ≤ 36,7 ms do pedido à saída. Comparar o registro do pedido com a captura da saída no mesmo relógio. O tamanho do buffer sozinho não comprova a meta.

### F4. Custo

The custo_audio formula is defined as:

`custo_cpu ≤ 0,5 ms` por quadro (lógica de eventos + mixer) com 32 vozes; memória dos clipes do MVP ≤ 64 MB.

## Edge Cases

- **Com 31 sons comuns e 1 sinal**, outro sinal substitui o comum de menor prioridade. Com 32 sinais, o próximo usa a primeira fonte exclusiva. Nenhum sinal ativo é interrompido.
- **Se o pedido de sinal chega com o jogo pausado**: impossível (passo não roda).
- **Se o ator âncora é destruído com um som tocando**: o som continua na última posição até o fim.
- **Se uma definição tem um clipe sem licença**: erro de build (regra 11).
- **Se um evento não existe**: nada toca; aviso no Debug com o ID.
- **Se o giro acerta 5 alvos no mesmo passo**: 3 impactos (limite de repetição 3 em 50 ms); hit-stop e efeitos visuais seguem por alvo.
- **Se a janela perde o foco**: o Bootstrap pausa (motivo "foco") e os sons de jogo pausam.
- **Se o mesmo sinal é pedido duas vezes seguidas pelo mesmo golpe** (janela reaberta): toca de novo; sinais ignoram o limite de repetição.

## Dependencies

**Upstream:**
- *Obrigatória:* Controlador de animação (4) (eventos de quadro), Dano (15) (pelo Impacto 18), Banco de dados (6) (definições), Bootstrap (59) (estado).
- *Suave:* Impacto (18), Frame data (5), VFX (10), IA (20), Chefes (21), Postura (16), Loot (37), Equipamento (36), HUD (50).

**Downstream:** nenhum sistema depende do resultado do áudio (só pedem). Configurações (53, VS) ajusta volumes.

**Bidirecionalidade:** o índice lista para o 52: Controlador de animação, Dano. Já citam o Áudio: 4, 5, 10, 13, 15, 16, 18, 20, 21, 35, 36, 37, 50, 59. Devem entrar no índice Banco de dados e Bootstrap.

## Tuning Knobs

| Knob | Padrão | Faixa | Efeito | Interage com |
|---|---|---|---|---|
| vozes_max | 32 (+4 exclusivas para sinais) | 24–64 | Densidade sonora vs. custo | F2 |
| ducking_db ★ | 4 dB | 0–10 | Sinais destacados | Regra 4 |
| limite_repeticao / janela | 3 / 50 ms | 1–6 / 30–150 ms | Grupos sem "metralhadora" | Regra 8 |
| variacao_tom | ± 5% | 0–10% | Anti-repetição | Regra 6 |
| Distâncias por categoria | F1 | — | Espacialização | F1 |
| Volumes por barramento ★ | Sinais 1,0 / Impacto 0,9 / Ações 0,8 / Ambiente 0,6 / UI 0,7 | 0–1 | Mix | Configurações (53) |

## Visual/Audio Requirements

Este GDD é o requisito de áudio. **Lista mínima de eventos do MVP** (provisórios): passos (terra, pedra) do jogador, do soldado e do chefe; corte no ar (fraco, forte, giro); impactos por material (carne, metal, madeira) × variantes (normal, ponto fraco, bloqueio, parry, imune, final); sinais (imbloqueável, janela de parry, ponto fraco, postura baixa do chefe); parry bem-sucedido; quebra de postura; esforço e dor (jogador, soldado, chefe); alerta do soldado; urro do chefe; morte; pegar e equipar (couro, metal); UI (slot pronto, barra do chefe, aviso); derrota. Cada evento com 3–5 variações.

📌 **Asset Spec** — rodar `/asset-spec system:audio` (ou `/team-audio`) para a lista detalhada com fontes e licenças.

## Game Feel

- **Sinal se ouve sempre:** prioridade máxima, ducking suave, assinatura única.
- **Peso no grave:** impactos curtos e graves; o parry é o som mais limpo.
- **Sem metralhadora:** limite de repetição em grupos.
- **Silêncio do combate:** sem música no MVP, o combate se ouve cru (decisão de escopo; música no 1A).

## UI Requirements

Sem interface própria no MVP. Configurações (53, VS) terão os volumes por barramento e a opção de legendas de sinais (ícone na borda da tela quando um sinal toca fora da visão, acessibilidade auditiva — pergunta aberta). **Debug (56):** vozes ativas, cortes, ducking, eventos por segundo.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Forma, movimento e som dos sinais | Art bible 4.7 | Regras 4, 5 | Aprovado |
| Eventos de quadro | Controlador de animação (4) | Regra 1 | Designed (2026-12-24) |
| Sinais no mesmo passo | Frame data (5), VFX (10) | Regra 4 | Designed (2026-12-24) |
| Impactos por variante | Impacto (18), Dano (15) | Regra 5 | Designed (2026-12-24) |
| Pausa, foco, derrota, ordem de serviços | Bootstrap (59) | Regras 9, 13 | Designed (2026-12-24) |
| Eventos de áudio genéricos (nota TD B6); sem música no MVP (PR-SCOPE) | Índice de sistemas | Regras 1, 3 | Aprovado |
| Mixer, AudioSource | `docs/engine-reference/unity/modules/audio.md` (escrito para 6.3) | Regras 3, 7 | Não reverificado no 6.7 |

## Acceptance Criteria

**[Auto]** = PlayMode com eventos de teste; **[Build]** = validação; **[Play]** = playtest.

1. **[Auto]** (regra 4) **GIVEN** o pedido de sinal imbloqueável no passo N, **THEN** som e VFX são solicitados no passo N. **[Play]** Medir saída em até 36,7 ms a 60 fps.
2. **[Auto]** (F2) Com 32 comuns, um sinal substitui o comum de menor prioridade no mesmo passo. Com 32 sinais, mais quatro usam a reserva. **[Build]** Rejeitar encontro com pico de 37 sinais simultâneos no padrão.
3. **[Auto]** (regra 4) **GIVEN** um sinal tocando, **THEN** os barramentos Impacto, Ações e Ambiente estão 4 dB abaixo; ao fim, voltam.
4. **[Auto]** (regra 8) **GIVEN** 5 pedidos do mesmo impacto em 10 ms, **THEN** 3 instâncias tocam.
5. **[Auto]** (regra 6) **GIVEN** 10 disparos de um evento com 4 variações, **THEN** nenhuma variação se repete em disparos consecutivos.
6. **[Auto]** (regra 9) **GIVEN** pausa, **THEN** os sons de jogo pausam e retomam do ponto; um som de UI toca durante a pausa.
7. **[Auto]** (regra 9) **GIVEN** hit-stop de 0,1 s, **THEN** o som do impacto toca sem alteração de tom.
8. **[Build]** (regra 11) **GIVEN** um clipe sem `licenca`, **THEN** erro de build.
9. **[Auto]** (F4) **GIVEN** 32 vozes, **THEN** custo de CPU do áudio ≤ 0,5 ms por quadro.
10. **[Play]** Nível 0: de olhos fechados (ou de costas), Victor distingue o som do imbloqueável, do parry e do ponto fraco em 9 de 10 tentativas, depois de 5 minutos de jogo.
11. **[Auto]** Postura do chefe 30 → 24 → 20 → 25 → 23% produz dois avisos. A queda 30 → 0% produz apenas quebra.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Música: estilo, fonte (Higgsfield) e troca por fase de chefe. | audio-director | 1A |
| Legendas visuais de sinais fora da visão (acessibilidade auditiva). | accessibility-specialist | VS |
| Áudio espacial avançado (oclusão por parede). | sound-designer | Se o playtest pedir |
| Middleware (FMOD/Wwise) ou mixer nativo: ADR. Recomendação: nativo no MVP. | technical-director | Arquitetura |
