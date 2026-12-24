# HUD Design

> **Status**: Draft (autoria autônoma por delegação, aguardando validação do dono)
> **Author**: Victor + ux-designer (autoria delegada; decisões tomadas pela sessão orquestradora de `/ux-design hud` em nome do dono)
> **Last Updated**: 2026-12-24
> **Platform Targets**: PC (Steam). Teclado e mouse como entrada principal; controle (layout Xbox como referência) com suporte parcial no MVP e completo no gate do VS. Sem toque. Resoluções de 1280×720 a 2560×1440 (art bible 7.B), proporção de referência 16:9.
> **Template**: HUD Design
> **Fonte principal**: `design/gdd/hud-de-combate.md` (GDD 50, Approved 2026-12-24). Este documento **não muda nenhuma regra do GDD 50**; ele organiza a informação, fixa a geometria de orçamento, os estados, as filas e os critérios de tela. Onde encontrou conflito com outro documento aprovado, registrou em Open Questions em vez de decidir.
> **Documentos consultados**: `design/accessibility-requirements.md` (nível Basic (decisão de 2026-12-24)), `design/ux/interaction-patterns.md` (padrões citados pelo nome, não redefinidos), `design/art/art-bible.md` (3.4, 4.2, 4.6, 4.7, 7), `design/gdd/camera-e-lock-on.md` (2), `design/gdd/postura.md` (16), `design/gdd/chefes.md` (21), `design/gdd/vfx-e-particulas.md` (10), `design/gdd/atributos-modificadores-e-recursos.md` (58); arquitetura: ADR-001 (canais `HitResolved`, `ActorDied`, `PhaseThresholdReached`), ADR-006 (`IPresentationQueue.RequestSignal`), ADR-008 (canais de passo, subetapa 6b, `ResourceChanged`), ADR-009 (`CombatStateChanged`); ADR-013 (HUD em UI Toolkit) **pendente**.
> **Não consultado por não existir**: `design/player-journey.md` (lacuna registrada em Open Questions).

> **Convenções**
> - **Fase**: **MVP** (Nível 0, arena) ou **VS** (Vertical Slice).
> - **★** = opção exposta ao jogador nas Configurações (53, VS); no MVP, valor fixo no asset de configuração.
> - Medidas em px valem para **1080p e `escala_ui` 1,0**; escalam com a altura da tela e com a `escala_ui` (texto segue o piso do GDD 50, F2).
> - **(a verificar, ADR-013)** = nome ou comportamento de API da Unity 6.7 não confirmado na documentação do 6.7.
> - As medidas de caixa (largura × altura) são **caixas de orçamento** para a regra de cobertura de tela. A forma final de cada elemento é do art-director (art bible 4.6 e 7.A); se a forma final passar da caixa, o orçamento da seção Visual Budget é que precisa ser revisto, não ignorado.

---

## HUD Philosophy

**Mínimo e periférico em combate; o que importa está no inimigo.** O HUD é a parte da tela que o jogador lê sem tirar os olhos da luta. Os sinais de combate (imbloqueável, parry, ponto fraco) vivem no corpo do inimigo, desenhados pelo VFX (10); a tela só guarda o que o jogador precisa para decidir e não consegue ler no mundo: quanto aguenta (vida), quanto ainda pode bloquear (postura), se a técnica está pronta (slots), quem está travado e quanto falta para quebrá-lo (alvo), e a escala da luta contra o chefe (barra do chefe).

Na escala de referências do guia, é **"mínimo mas presente" (Dark Souls)** em combate, com uma camada **adaptativa** fora do combate que só chega no VS (bússola, contexto). Fonte: art bible 7.A ("sinal no inimigo, HUD mínimo em combate") e GDD 50 (Overview, Player Fantasy). Serve o **Pilar 2 (Golpe com peso)**.

**Consequências práticas desta filosofia** (cada uma é um teste para qualquer elemento novo):

1. **Nenhum elemento fixo no retângulo central** (ver Layout Zones, "zona livre"). Só elementos presos ao mundo entram ali: o Marcador de trava e as barras finas do alvo comum.
2. **Nada pisca à toa.** O único elemento que pisca é a postura baixa do jogador (≤ 2 Hz); todo o resto anima uma vez ou fica estático.
3. **Sem números em combate por padrão.** Tamanhos se leem por proporção (barra, barra de perda, preenchimento radial). Números de dano são opção do VS, desligada.
4. **O HUD não decide e não é clicável** (GDD 50, regra 9). Nenhum elemento tem foco, hover ou clique.
5. **Exceção de acessibilidade aceita:** o Indicador de sinal fora da tela (VS, padrão ligado; opcional no Basic) é o único elemento de borda que carrega informação de sinal. Ele não fere a filosofia porque só aparece quando o sinal **não pode** ser visto no mundo (`design/accessibility-requirements.md`, Auditory).

**Conflito com a filosofia verificado:** a lista Must Show tem 3 itens (vida, postura e, quando existir, recurso de magia do jogador). Isso cabe no "mínimo". Não há conflito a resolver.

---

## Information Architecture

### Full Information Inventory

Tudo o que os GDDs pedem para comunicar na tela durante o jogo. Coluna "Fonte" = sistema dono do dado; "Canal" = como o dado chega ao view model do HUD.

| # | Informação | Fonte (dono) | Canal até o view model | Fase |
|---|---|---|---|---|
| 1 | Vida atual / máxima do jogador | Atributos (58) | `ResourceChanged` (ADR-008), filtrado por ator = jogador (slot 1, ADR-009) e recurso = vida | MVP |
| 2 | Tamanho do golpe recebido (barra de perda) | Atributos (58) / Dano (15) | `ResourceChanged` com `After < Before` (já fundido por lote: mostra a perda líquida) | MVP |
| 3 | Postura atual / máxima do jogador | Atributos (58) | `ResourceChanged`, recurso = postura | MVP |
| 4 | Estado da postura do jogador (estável, pressionado, quebrado) | Postura (16) | Canal de estado da Postura (nome a confirmar; ver Open Questions) ou `CombatStateChanged` (ADR-009) | MVP |
| 5 | Recurso de magia do jogador | Atributos (58) | `ResourceChanged`, recurso = mana | VS (layout reservado no MVP, oculto para o guerreiro) |
| 6 | Slots de técnica: ícone, tecla atual, recarga | Ataque (12), Input (1) | Evento "recarga iniciada" (duração total, instante em tempo de jogo) do 12; tecla pelo esquema ativo e sobrescritas do Input (1) | MVP (1 slot) |
| 7 | Alvo travado e ponto de trava | Câmera (2) | Alvo publicado (Câmera regra 14), no canal da Câmera na 6b | MVP |
| 8 | Vida e postura do alvo comum travado | Atributos (58) | `ResourceChanged` filtrado pelo ator travado | MVP |
| 9 | Morte do alvo / do chefe | Dano (15) | `ActorDied` (ADR-001) | MVP |
| 10 | Chefe: nome, vida, marca de fase, postura, combate ativo | Chefes (21), Atributos (58) | "Combate ativo" do 21; `ResourceChanged` do chefe; `PhaseThresholdReached` (ADR-001) | MVP |
| 11 | Prompt de coleta (item em foco, verbo, tecla) | Loot (37), Input (1) | Evento de foco do Loot | MVP |
| 11b | Comparação do item em foco com a peça equipada (▲/▼ + valor com sinal do atributo principal; arma e armadura) | Loot (37, UI Requirements), Equipamento (36) | Evento de foco do Loot + peça equipada no slot correspondente | MVP |
| 12 | Avisos "Pegou: X" e "Equipado: X" | Inventário (35), Equipamento (36) | Eventos de item | MVP |
| 13 | Chefe derrotado (tela de evento) | Chefes (21) / HUD | `ActorDied` do chefe, depois do golpe final e da lentidão (Impacto 18) | MVP |
| 14 | Sinal de combate de inimigo engajado fora do quadro | Frame data (5) via apresentação | `IPresentationQueue.RequestSignal(tipo, origem, fim)` (ADR-006), o mesmo evento do VFX e do Áudio | VS |
| 15 | Números de dano | Dano (15) | `HitResolved` (ADR-001) | VS, opcional, desligado |
| 16 | Glifos de sinal (imbloqueável, parry, ponto fraco) | VFX (10) | — | **Não é do HUD** (VFX 10, tensão decidida) |
| 17 | Quebra de postura do inimigo | Postura (16) / VFX (10) | — | **Não é do HUD**: pose + losango no inimigo (art bible 4.6) |
| 18 | Bússola, objetivo, missões | Exploração (48), Missões (46) | — | VS (Gaps da biblioteca de padrões) |
| 19 | Efeitos de estado | Efeitos de estado (17) | — | 1A/VS (Gaps da biblioteca) |
| 20 | Segundos de recarga em número | Ataque (12) | — | Avaliar no VS junto dos números de dano (Gaps) |

### Categorization

Decisões tomadas sob delegação, cada uma conferida contra o GDD 50 e a art bible 7.A.

| # | Informação | Categoria | Por quê |
|---|---|---|---|
| 1, 2 | Vida do jogador + barra de perda | **Must Show** | Risco imediato; o jogador decide se recua ou cura sem procurar. GDD 50, regra 3 |
| 3 | Postura do jogador | **Must Show** | É o custo do bloqueio; sem stamina, é o recurso que o jogador gerencia (GDD 50, tensão 1) |
| 4 | Estado da postura | **Must Show** (como estado da barra 3) | Não é elemento próprio: muda o contorno e o piscar da barra de postura |
| 5 | Recurso de magia | **Must Show para classes com magia; oculto para o guerreiro** | Art bible 7.A lista o recurso no HUD mínimo; GDD 50 reserva o espaço |
| 6 | Slots de técnica | **Must Show** (em Jogando) | "Posso usar a técnica?" é decisão de combate. Slot vazio continua visível como moldura |
| 7 | Marcador de trava | **Contextual** (com trava) | Câmera (2) |
| 8 | Barras finas do alvo comum | **Contextual** (com trava em inimigo comum) | Tensão 2 do GDD 50: barras sobre inimigos só no travado |
| 10 | Barra do chefe | **Contextual** (combate ativo do chefe) | Chefes 21 |
| 11 | Prompt de coleta | **Contextual** (item em foco) | Loot 37 |
| 12 | Avisos | **Contextual** (transitório, 2,5 s) | Confirmação; a informação continua no inventário (marca `novo`) |
| 13 | Tela de evento | **Contextual** (transitório, ≈ 2,5 s) | Art bible 7.A |
| 14 | Indicador de sinal fora da tela | **Contextual** (VS, ★ padrão ligado) | Acessibilidade, Auditory: informação crítica que seria só sonora |
| 15 | Números de dano | **On Demand** (opção ★, VS, desligada) | GDD 50, tensão 3 |
| 20 | Segundos de recarga | **Hidden** no MVP; candidato a On Demand no VS | HUD mínimo; o preenchimento radial carrega a proporção |
| 16, 17 | Glifos de sinal, quebra do inimigo | **Hidden** (no mundo) | VFX 10 desenha no osso do inimigo; congela no hit-stop |
| 18, 19 | Bússola, objetivo, efeitos de estado | **Contextual fora de combate** (VS / 1A) | Fora do escopo deste rascunho; ver Gaps da biblioteca de padrões |
| — | Valores exatos de vida, postura, atributos | **On Demand** fora do HUD | Menu de status / inventário (VS); Debug (56) no desenvolvimento |

**Contagem:** Must Show = 4 elementos visíveis no guerreiro do MVP (vida, barra de perda dentro dela, postura, slot); 5 com recurso de magia. Dentro da filosofia.

---

## Layout Zones

### Arranjos considerados

| Arranjo | Descrição | Prós | Contras | Decisão |
|---|---|---|---|---|
| **A. Cantos e topo (do GDD 50)** | Jogador no inferior esquerdo, slots no inferior central, contexto no inferior direito, chefe no topo central, alvo preso ao mundo | Padrão do gênero (modelo mental de soulslike); centro livre; chefe no topo marca "luta grande" | Distância olho → canto inferior esquerdo ≈ 0,4 da diagonal | **Adotado** (é a regra 1 do GDD 50; este documento não reabre) |
| B. Agrupado no inferior central | Vida, postura e slots juntos sob o personagem | Menos movimento de olho (Fitts aplicado ao olhar) | Cobre os pés do personagem e o chão onde áreas de golpe aparecem; contradiz o GDD 50 | Rejeitado |
| C. Barras orbitais em volta do personagem | Barras curvas presas ao jogador | Mínimo movimento de olho | Ruído no centro da ação; contradiz art bible 7.A (centro é do inimigo) | Rejeitado |

### Mapa de zonas (1080p, escala 1,0, 16:9)

Margem de segurança: **5% da tela** em cada borda (GDD 50, regra 1) = 96 px nas laterais e 54 px em cima e embaixo, em 1080p.

```
 0                                                                      1920
 ┌─────────────────────────────────────────────────────────────────────────┐ 0
 │ ░░░░░░░░░░░░░░░░░░░░░ margem de segurança 5% (54 px) ░░░░░░░░░░░░░░░░░░░│
 │░░        ┌──────────── Z2  CHEFE (topo central) ───────────┐        ░░│
 │░░        │          [ placa: CAPITÃO DA ARENA ]            │        ░░│
 │░░        │ █████████████████████|██████████████  vida (50%)│        ░░│
 │░░        │ ▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬  postura                       │        ░░│
 │░░        └─────────────────────────────────────────────────┘        ░░│
 │░░          ┌───────────────── Z0  ZONA LIVRE ─────────────────┐      ░░│
 │░░          │  retângulo central 50% × 50% (960 × 540 px)      │      ░░│
 │░░          │  nada fixo aqui; só elementos presos ao mundo:   │      ░░│
 │░░          │  Marcador de trava e barras finas do alvo (Z5)   │      ░░│
 │░░          └──────────────────────────────────────────────────┘      ░░│
 │░░                                                                    ░░│
 │░░ ┌─ Z1 JOGADOR ─────┐        ┌─ Z3 SLOTS ─┐        ┌─ Z4 CONTEXTO ─┐ ░░│
 │░░ │ ◆ ████████████░░ │        │ [1]◔ ...   │        │ Pegou: Elmo   │ ░░│
 │░░ │ ◇ ▬▬▬▬▬▬▬▬▬░░░  │        │            │        │ [E] Pegar     │ ░░│
 │░░ │ (○ mana, oculto) │        └────────────┘        │ Couraça       │ ░░│
 │░░ └──────────────────┘                              └───────────────┘ ░░│
 │ ░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░ │
 └─────────────────────────────────────────────────────────────────────────┘ 1080
   Z6 (VS): faixa de borda logo dentro da margem, onde o Indicador de sinal
   fora da tela corre em volta da tela, na direção do inimigo.
```

| Zona | Âncora | Caixa de orçamento (1080p, 1,0) | Conteúdo | Regra |
|---|---|---|---|---|
| **Z0 Zona livre** | Centro | 960 × 540 (25% da tela) | Nenhum elemento fixo | Só Z5 (preso ao mundo) entra. Nenhum aviso, prompt, tela de evento parcial ou indicador cruza Z0 |
| **Z1 Jogador** | Inferior esquerdo, dentro da margem | 420 × 96 (+ 24 px com mana) | Vida, barra de perda, postura, mana (reservada) | Posições fixas; vida em cima, postura embaixo, mana embaixo da postura |
| **Z2 Chefe** | Topo central, dentro da margem | 1000 × 110 | Placa com o nome, vida com marca de fase, postura | Base da caixa fica acima de 15% da altura (162 px); nunca invade Z0 |
| **Z3 Slots** | Inferior central | 96 × 110 por slot; até 4 slots = 408 × 110 | Ícone de slot de técnica | Cresce para os dois lados a partir do centro |
| **Z4 Contexto** | Inferior direito, dentro da margem | 400 × 120 (prompt) + até 3 avisos de 400 × 48 acima | Prompt de ação contextual, Avisos | Prompt na linha de base; avisos empilham para cima |
| **Z5 Alvo (mundo)** | Ponto de trava do alvo (Câmera 2) | Marcador ≈ 64 × 64; barras finas 96 × 14 sobre a cabeça | Marcador de trava; barras finas do alvo comum | Tamanho constante na tela (não encolhe com a distância); preso ao ponto de trava publicado |
| **Z6 Borda (VS)** | Elipse inscrita dentro da margem de segurança | Indicador ≈ 72 × 72 | Indicador de sinal fora da tela | Nunca dentro de Z0; desvia de Z1, Z3 e Z4 (ver Element Specs) |

### Proporções e resoluções

- **16:9** (1280×720, 1920×1080, 2560×1440): referência. Em 720p a `escala_ui` mínima é 1,0 (GDD 50, F2).
- **16:10**: âncoras relativas; na escala 1,5, Z4 sobe acima de Z3 em vez de se sobrepor (GDD 50, Edge Cases).
- **Ultrawide (21:9 e acima), decisão desta versão:** o HUD ancora numa caixa 16:9 centrada na altura da tela, para que Z1 e Z4 não fiquem no canto extremo e o olho não viaje mais que em 16:9. O Indicador de sinal fora da tela (Z6) usa a tela inteira, porque indica direção. Não há compromisso formal de suporte a ultrawide (art bible 7.B lista até 2560×1440); confirmar em Open Questions.

---

## HUD Element Specifications

Cada elemento cita o padrão da biblioteca (`design/ux/interaction-patterns.md`) pelo nome. O comportamento do padrão **não é repetido** aqui; só o que é específico deste HUD.

### E1. Vida do jogador

| Campo | Especificação |
|---|---|
| Categoria | Must Show |
| Padrão | **Barra de recurso** |
| Zona | Z1, linha de cima |
| Conteúdo | Vida atual / máxima; barra de perda atrás |
| Forma | Barra horizontal, 360 × 14 px de preenchimento; **ícone de rótulo** à esquerda (≥ 24 px, silhueta própria, desenho do art-director) — exigência da auditoria de cor da acessibilidade |
| Cor | Vida #8E2A24 (art bible 4.6), sem brilho, estática. Trilho vazio #A89F8C e contorno 1 px #E6DCC6 (contraste da barra resolvido em 2026-12-24, ver Open Questions 1) |
| Largura | Proporcional à `vida_max`? **Não no MVP**: largura fixa (a ficha do jogador não muda de máximo no Nível 0). Crescimento com `vida_max` fica em Open Questions (VS, progressão) |
| Atualização | Por evento (`ResourceChanged`); interpolação por quadro só da largura exibida (GDD 50, F1, tempo real de interface) |
| Gatilho | Visível em todo Jogando sem pausa |
| Animação | F1 (`tau_barra` 0,06 s; barra de perda: atraso 0,5 s, `tau_perda` 0,25 s). **Sem flash de dano** (padrão Barra de recurso). Sem pulso de vida crítica no MVP (art bible 4.6 permite na borda; ver Open Questions) |
| Vazio | Zero de vida: Derrota assume e o HUD some (Bootstrap 59) |

### E2. Postura do jogador

| Campo | Especificação |
|---|---|
| Categoria | Must Show |
| Padrão | **Barra de recurso** (eventos de postura baixa e quebrada) |
| Zona | Z1, logo abaixo da vida |
| Conteúdo | Postura atual / máxima; estado (estável, pressionado, quebrado) como contorno |
| Forma | Barra 360 × 8 px (**mais fina que a vida**: espessura é o segundo reforço não cromático); ícone de rótulo próprio ≥ 24 px |
| Cor | Osso #D8CBB0 (art bible 4.6) com trilho #1C1E22 (≈ 10:1; cálculo pelos hex aproximados, medir nas cores finais); não usar #A89F8C como trilho (≈ 1,6:1 contra #D8CBB0) |
| Atualização | Evento + interpolação F1; a recuperação sobe suave |
| Estados | **Alerta**: postura > 0 e < 25% (`limiar_alerta_postura`) → pisca ≤ 2 Hz **e** contorno de alerta; com `reduzir_flashes`, só o contorno, fixo; com movimento reduzido, idem. **Quebrada**: barra vazia, contorno de alerta fixo (sem piscar); volta cheia ao fim da quebra (Postura 16, regra 7) |
| Som | Aviso sutil de postura baixa é opcional e do Áudio (52); nunca é o único canal |

### E3. Recurso de magia do jogador (reservado)

| Campo | Especificação |
|---|---|
| Categoria | Must Show para classes com magia; **oculto para o guerreiro (MVP)** |
| Padrão | **Barra de recurso** |
| Zona | Z1, abaixo da postura (+24 px na caixa) |
| Forma | Barra 360 × 8 px com ícone de rótulo em anel (art bible 3.4: círculo/anel = magia); cor âmbar #E3A23B (art bible 4.6) |
| MVP | Elemento existe no documento de UI, com `display: none` ou equivalente (a verificar, ADR-013), sem custo de atualização (não assina eventos enquanto oculto) |

### E4. Slots de técnica

| Campo | Especificação |
|---|---|
| Categoria | Must Show (em Jogando) |
| Padrão | **Ícone de slot de técnica** |
| Zona | Z3 |
| Conteúdo | Até 4 slots; no MVP, 1 (golpe de ombro). Tecla atual abaixo do ícone ("1" no teclado; "LB+X" no controle), em texto ≥ 24 px |
| Atualização | Por evento "recarga iniciada" (duração, instante); o preenchimento radial é calculado por quadro a partir disso, **em tempo de jogo** (congela na pausa, desacelera na lentidão do golpe final). Sem leitura por quadro do sistema de Ataque |
| Animação | Pulso único ao ficar pronto (≤ 150 ms); com redução de flashes ou movimento reduzido, borda acesa fixa por 0,5 s |
| Som | Clique metálico de slot pronto (barramento de jogo, Áudio 52) |
| Troca de esquema | Rótulo troca no mesmo quadro (GDD 50, critério 9) |

### E5. Marcador de trava

| Campo | Especificação |
|---|---|
| Categoria | Contextual (com trava) |
| Padrão | **Marcador de trava** |
| Zona | Z5, preso ao ponto de trava publicado pela Câmera (2) |
| Atualização | Posição por quadro (projeção mundo → painel, a verificar, ADR-013); presença por evento (alvo publicado, `ActorDied`) |
| Regras | Some no mesmo quadro da morte do alvo; troca de alvo: some no antigo e aparece no novo no mesmo quadro. Chefe travado: só o marcador (a barra fica em Z2) |
| Tamanho | Constante na tela, multiplicado pela `escala_ui` |

### E6. Barras finas do alvo comum

| Campo | Especificação |
|---|---|
| Categoria | Contextual (trava em inimigo **comum**) |
| Padrão | **Barra de recurso** (variante fina) |
| Zona | Z5, acima da cabeça do alvo travado (ponto de ancoragem: acima do ponto de trava; deslocamento vertical é dado do inimigo, a confirmar com o 2) |
| Forma | 96 px de largura; vida 6 px, postura 4 px, 4 px de espaço; contorno escuro de 1 px em volta das duas (separa do mundo) |
| Cor | Vida #8E2A24 com trilho #A89F8C e contorno 1 px #E6DCC6 (por dentro do contorno escuro externo); postura #D8CBB0 com trilho #1C1E22. Fronteira preenchido/vazio ≥ 3:1 (GDD 50, regra 11) |
| Atualização | Evento (`ResourceChanged` filtrado pelo ator travado) + F1 |
| Troca de alvo | As barras assumem o valor atual do novo alvo **sem animação de perda** (fotografia instantânea), para não sugerir que o novo alvo levou dano |
| Postura baixa do alvo | **Não pisca** (só o jogador pisca, GDD 50, regra 3); a quebra do inimigo se lê na pose e no losango (VFX 10) |
| Oculta | Sem trava; trava em chefe; alvo morto |

### E7. Barra do chefe

| Campo | Especificação |
|---|---|
| Categoria | Contextual (combate ativo do chefe, Chefes 21) |
| Padrão | **Barra do chefe** |
| Zona | Z2 |
| Forma | Placa gravada com o nome (fonte de título, ≥ 32 px, contraste ≥ 3:1 por ser título grande); vida 960 × 16 px com **entalhe** de fase em 50%; postura 960 × 8 px abaixo |
| Cor | Vida #8E2A24 com trilho #A89F8C e contorno 1 px #E6DCC6; postura #D8CBB0 com trilho #1C1E22. Fronteira preenchido/vazio ≥ 3:1 (GDD 50, regra 11) |
| Atualização | Evento: combate ativo, `ResourceChanged` do chefe, `PhaseThresholdReached`, `ActorDied` |
| Fase | Ao chegar o `PhaseThresholdReached`, a barra para no limiar (a trava de fase do Dano 15 zera a perda durante a transição) e o entalhe muda de **vazado para preenchido** (mudança de forma, sem flash). Fase 2 não cura (Chefes 21, tensão 1) |
| Entrada | Desliza ≤ 150 ms com gongo curto; com movimento reduzido, fade ≤ 100 ms |
| Saída | Some depois do golpe final e da lentidão (Impacto 18); a Tela de evento "chefe derrotado" assume |
| Chefe travado | Barra do chefe continua em Z2; Z5 mostra só o marcador |

### E8. Prompt de coleta

| Campo | Especificação |
|---|---|
| Categoria | Contextual (item em foco, Loot 37) |
| Padrão | **Prompt de ação contextual** (inclui o estado "Segurando" com anel de progresso em `t_segurar`) |
| Zona | Z4, linha de base |
| Conteúdo | Ícone da tecla atual + verbo + nome do item ("[E] Pegar — Couraça"; "[segurar E] Pegar e equipar") |
| Comparação | ▲/▼ + valor com sinal do atributo principal contra a peça equipada, no mesmo espaço, ao lado do nome; só arma e armadura (Loot 37, UI Requirements); nunca só cor (inventário 11b) |
| Regra | Nunca cobre Z1 nem Z3; na escala alta, sobe acima de Z3 (GDD 50, Edge Cases) |

### E9. Avisos

| Campo | Especificação |
|---|---|
| Categoria | Contextual (transitório) |
| Padrão | **Aviso (Toast / Notification)** |
| Zona | Z4, empilhados acima do prompt |
| Conteúdo | "Pegou: [item]" (35), "Equipado: [item]" (36). **Item novo** não tem aviso próprio: "Pegou" já é o aviso de item novo, e a marca `novo` fica no inventário (decisão desta versão, para não gerar dois avisos por coleta) |
| Fila e prioridade | Ver Feedback & Notification Systems |

### E10. Tela de evento "chefe derrotado"

| Campo | Especificação |
|---|---|
| Categoria | Contextual (transitório) |
| Padrão | **Tela de evento** |
| Zona | Placa central. **Única exceção à zona livre Z0**: só aparece depois da morte do chefe, quando não há ameaça ativa do chefe; se ainda houver inimigo engajado (VS, arena com adds), ver Open Questions |
| Duração | ≈ 2,5 s (art bible 7.A), em tempo de jogo: congela na pausa e some da tela enquanto a pausa estiver aberta (o HUD inteiro some na pausa) |
| Durante | Z1 e Z3 continuam visíveis; avisos são **retidos** até a placa sair (ver filas) |

### E11. Indicador de sinal fora da tela (VS)

| Campo | Especificação |
|---|---|
| Categoria | Contextual, ★ padrão ligado (acessibilidade, Auditory) |
| Padrão | **Indicador de sinal fora da tela** |
| Zona | Z6: na elipse inscrita na margem de segurança, no ponto da direção do inimigo projetada no plano da tela |
| **Dono (decisão desta versão)** | **O HUD (50) desenha.** O VFX (10) é dono da **forma e da predefinição de cor** dos glifos, que o HUD reaproveita do mesmo asset. O evento é o mesmo `IPresentationQueue.RequestSignal` (ADR-006) que já alimenta o VFX e o Áudio. *Por quê:* é um elemento de tela (2D, preso à borda), não ao osso; o VFX 10 decidiu que só desenha glifos no mundo. Segue a recomendação registrada na acessibilidade. Depende de confirmação do lead-programmer e do art-director (Open Questions) |
| Desvio de zonas | Se o ponto cair sobre Z1, Z3 ou Z4, o indicador desliza pela elipse até a borda livre mais próxima da caixa; nunca é escondido por um bloco |
| Regras | Só inimigos engajados com o jogador e dentro do raio de lock-on (VFX regra 7); máximo 3; prioridade imbloqueável > parry > ponto fraco; some quando o inimigo entra no quadro (o glifo do mundo assume) |
| MVP | Ausente: no MVP vale o GDD 50, regra 8 (aviso só sonoro, sem seta) |
| Nível | **Opcional no Basic** (decisão de 2026-12-24). Desligado ou não implementado, vale o GDD 50, regra 8 (só som) |

### E12. Números de dano (VS, opcional)

Padrão **Número de dano**; desligado por padrão; lê `HitResolved`. Não faz parte do layout fixo (presos ao mundo, fora da zona livre por natureza não garantida). Fora do orçamento de elementos fixos; contam no orçamento de ruído (máximo 6 simultâneos, do padrão).

---

## HUD States by Gameplay Context

### Por contexto de jogo

| Contexto | Z1 Jogador | Z3 Slots | Z5 Alvo | Z2 Chefe | Z4 Contexto | Z6 Borda (VS) | Fonte da regra |
|---|---|---|---|---|---|---|---|
| **Combate** (Jogando, inimigo engajado) | Visível | Visível | Com trava | Com combate ativo do chefe | Prompt se item em foco; avisos | Ativo quando houver sinal fora do quadro | GDD 50, regra 8 |
| **Exploração** — MVP (arena sem inimigo engajado) | Visível | Visível | Com trava | Oculto | Prompt / avisos | Inativo (sem inimigo engajado) | GDD 50, regra 8 |
| **Exploração** — VS (fora de combate) | **Esmaecido** (opacidade 50%, a calibrar) | Esmaecido | Com trava | Oculto | Visível (+ bússola, VS) | Inativo | GDD 50, regra 8 ("Fora de combate (VS): só contexto e jogador esmaecido") |
| **Diálogo / cena** (VS, Diálogo 47) | Oculto | Oculto | Oculto | Oculto | Oculto | Oculto | Decisão desta versão: a Caixa de diálogo é a legenda e ocupa a parte inferior; o mundo não ameaça durante o diálogo. Confirmar ao escrever o GDD 47 (Open Questions) |
| **Pausa e menus de jogo** | Oculto | Oculto | Oculto | Oculto | Oculto | Oculto | GDD 50, regra 8 (o menu cobre); despausar: visível no mesmo quadro (critério 6) |
| **Carregando, Menu principal** | Oculto | Oculto | Oculto | Oculto | Oculto | Oculto | GDD 50, regra 8; Bootstrap (59) |
| **Derrota** | Oculto | Oculto | Oculto | Oculto | Oculto | Oculto | A tela de derrota é do Bootstrap (59) |
| **Tela de evento** (chefe derrotado) | Visível | Visível | Oculto (alvo morreu) | Saiu | Avisos retidos | Ativo se houver outro inimigo engajado (VS) | GDD 50, regra 5 |

### Estados e variantes durante o jogo

| State / Variant | Trigger | What Changes |
|---|---|---|
| Default | Jogando, sem trava, sem chefe | Z1 + Z3 visíveis; resto oculto |
| Golpe recebido | `ResourceChanged` de vida do jogador com `After < Before` | Barra principal desce (F1); barra de perda espera 0,5 s e desce; sem flash |
| Cura (VS) | `ResourceChanged` com `After > Before` | Barra sobe (F1); barra de perda mostra só a perda líquida |
| Postura em alerta | Postura do jogador > 0 e < 25% | Pisca ≤ 2 Hz + contorno de alerta (ou só contorno com redução de flashes / movimento reduzido) |
| Postura quebrada | Estado quebrado (Postura 16) | Barra vazia, contorno de alerta fixo; volta cheia ao fim da quebra |
| Slot em recarga | Evento "recarga iniciada" | Ícone escurecido + preenchimento radial |
| Slot pronto | Recarga chega ao fim | Pulso único (ou borda acesa 0,5 s); clique metálico |
| Slot vazio | Sem técnica no slot | Moldura vazia (padrão Ícone de slot de técnica) |
| Trava em inimigo comum | Alvo publicado (Câmera 2) | Marcador + barras finas em Z5 |
| Trava em chefe | Alvo publicado = chefe | Só marcador em Z5 |
| Troca de alvo | Novo alvo publicado | Marcador e barras saem do antigo e entram no novo no mesmo quadro; barras sem animação de perda |
| Alvo morre | `ActorDied` do alvo | Marcador e barras somem no mesmo quadro; se a Câmera passar a trava, aparecem no novo |
| Chefe entra em combate | Combate ativo (Chefes 21) | Z2 desliza ≤ 150 ms; gongo |
| Fase do chefe | `PhaseThresholdReached` | Barra para no limiar; entalhe muda de vazado para preenchido |
| Chefe morre | `ActorDied` do chefe, após lentidão (Impacto 18) | Z2 sai; Tela de evento ≈ 2,5 s; avisos retidos |
| Chefe e jogador morrem no mesmo passo | Derrota (Dano 15) | HUD some inteiro; sem tela de chefe derrotado |
| Item em foco | Foco do Loot (37) | Prompt em Z4 (fade 100 ms) |
| Coleta / equipar | Eventos 35 / 36 | Aviso entra em Z4 (fila) |
| Troca de esquema (teclado ↔ controle) | Último dispositivo usado (Input 1) | Rótulos de tecla dos slots e do prompt trocam no mesmo quadro |
| Escala alta (1,5) em 16:10 | `escala_ui` | Âncoras empurram para a margem; Z4 sobe acima de Z3 |
| Sinal fora do quadro (VS) | `RequestSignal` de inimigo engajado fora do quadro | Indicador em Z6 com a forma do sinal até o fim da janela |
| Classe sem magia | Ficha sem recurso de mana | E3 oculto, sem custo |

**O que muda a densidade no meio do jogo:** só três gatilhos acrescentam elementos (trava, combate ativo do chefe, item em foco/aviso) e, no VS, a saída de combate esmaece Z1 e Z3. Tudo o que entra **desliza curto ou faz fade** (≤ 150 ms, sem quique, sem escala acima de 1,0); nada "bate" na tela. Tudo o que sai sai por fade, exceto o marcador e as barras do alvo, que somem no mesmo quadro (a informação deixou de ser verdadeira).

---

## Information Hierarchy

Ordem em que o orçamento visual corta elementos (de baixo para cima). "Substituto" = o que carrega a informação quando o elemento some.

| Elemento | Tier | Por quê | Substituto quando oculto |
|---|---|---|---|
| E1 Vida do jogador | **MUST KEEP** | Risco de morte | Nenhum (nunca é cortado em Jogando) |
| E2 Postura do jogador | **MUST KEEP** | Custo do bloqueio; prevê a quebra | Pose de guarda pressionada no personagem (Postura 16); som opcional |
| E3 Recurso de magia (classes com magia) | **MUST KEEP** | Decide se a magia sai | Nenhum |
| E7 Barra do chefe (vida e nome) | **MUST KEEP** durante o combate ativo | Escala e progresso da luta | Nenhum |
| E11 Indicador fora da tela (VS, ligado) | **MUST KEEP** quando ligado | Acessibilidade (opcional no Basic): único canal visual do sinal fora do quadro; desligado, vale o GDD 50 regra 8 (só som) | Assinatura sonora (Áudio 52) |
| E4 Slots | **SHOULD KEEP** | Disponibilidade da técnica | Clique metálico de slot pronto |
| E5 Marcador de trava | **SHOULD KEEP** | Confirma o alvo | Enquadramento da câmera de trava (Câmera 2) |
| E7 Postura do chefe | **SHOULD KEEP** | "Falta pouco para quebrar?" | Pose do chefe; losango ao quebrar (VFX 10) |
| E6 Barras finas do alvo comum | **CAN HIDE** | Útil, não essencial; o inimigo comum morre rápido | Reação do corpo e hit-stop; losango na quebra |
| E8 Prompt de coleta | **CAN HIDE** em combate com chefe | Coleta raramente é urgente | Item continua no chão; brilho do item no mundo |
| E9 Avisos | **CAN HIDE** (retidos) | Confirmação; informação persiste no inventário | Som de item pego; marca `novo` |
| E10 Tela de evento | **CAN HIDE** | Celebração, sem ação | Som; o ganho aparece no inventário |
| E12 Números de dano | **ALWAYS HIDE** por padrão | HUD mínimo (GDD 50, tensão 3) | Barra de perda, hit-stop |
| Segundos de recarga | **ALWAYS HIDE** no MVP | HUD mínimo | Preenchimento radial |
| Glifos de sinal, quebra do inimigo | **ALWAYS HIDE** no HUD | São do mundo (VFX 10) | O próprio mundo |

---

## Visual Budget

### Limites

| Métrica | Exploração (MVP: arena sem chefe) | Combate com chefe e alvo | Teto absoluto (escala 1,5) |
|---|---|---|---|
| Elementos fixos simultâneos (E1–E4, E7–E9) | ≤ 4 | ≤ 6 | ≤ 6 |
| Elementos presos ao mundo (E5, E6) | ≤ 2 | ≤ 2 | ≤ 2 |
| Indicadores de borda (VS) | 0 | ≤ 3 | ≤ 3 |
| Cobertura de tela (soma das caixas de orçamento ÷ área da tela) | **≤ 5%** | **≤ 12%** | **≤ 25%** |
| Elementos fixos dentro de Z0 | 0 | 0 | 0 (exceção única: Tela de evento, E10) |

### Conta de referência (1080p, escala 1,0; área da tela = 2.073.600 px²)

| Elemento | Caixa | Área | % da tela |
|---|---|---|---|
| Z1 Jogador (sem mana) | 420 × 96 | 40.320 | 1,9% |
| Z3 Slots (MVP, 1 slot) | 96 × 110 | 10.560 | 0,5% |
| Z3 Slots (4 slots) | 408 × 110 | 44.880 | 2,2% |
| Z2 Chefe | 1000 × 110 | 110.000 | 5,3% |
| Z4 Prompt | 400 × 120 | 48.000 | 2,3% |
| Z4 Avisos (3) | 400 × 144 | 57.600 | 2,8% |
| Z5 Marcador + barras finas | 64 × 64 + 96 × 14 | 5.440 | 0,3% |

- **Exploração MVP típica** (Z1 + 1 slot + prompt): 4,7%. Dentro de ≤ 5%.
- **Combate com chefe, alvo, 1 slot, sem contexto**: 8,0%. **Pior caso com prompt + 3 avisos**: 13,1% — passa de 12%. Regra de corte abaixo.
- **Escala 1,5** multiplica áreas por 2,25: combate sem contexto 18%; pior caso 29%. Regra de corte abaixo.

### Regra de corte (quando um estado passaria do orçamento)

Aplicada nesta ordem, até caber:
1. **Avisos (E9) ficam retidos** enquanto o combate ativo do chefe durar e o orçamento estiver estourado; saem depois na ordem da fila.
2. **Prompt (E8)** só aparece com o chefe em combate ativo se o jogador estiver parado sobre o item (foco do Loot); caso contrário fica oculto até o fim do combate. *Por quê:* durante a luta com o chefe, coleta não é decisão de combate.
3. **Barras finas (E6)** cedem antes de qualquer elemento SHOULD KEEP (só relevante se, no 1A, houver chefe com adds travados).
4. MUST KEEP **nunca** é cortado. Se só os MUST KEEP já passarem do teto (não acontece com a geometria acima), o orçamento é revisto com o art-director.

---

## Feedback & Notification Systems

| Notificação | Sistema gatilho | Posição | Duração | Máx. simultâneos | Prioridade (1 = maior) | Fila / comportamento |
|---|---|---|---|---|---|---|
| Indicador de sinal fora da tela (VS) | `RequestSignal` (ADR-006) de inimigo engajado fora do quadro | Z6, direção do inimigo | Janela do sinal (`endReferenceFrame`) | 3 | 1 | **Nunca enfileirado.** Aparece no mesmo passo do sinal. Acima de 3: o de menor prioridade de sinal sai (imbloqueável > parry > ponto fraco); empate: o mais distante sai |
| Alerta de postura baixa | Postura do jogador < 25% | Z1 (estado da barra E2) | Enquanto durar | 1 | 2 | **Nunca enfileirado** (é estado, não mensagem) |
| Entrada da barra do chefe | Combate ativo (21) | Z2 | ≤ 150 ms de entrada; persiste | 1 | 3 | Nunca enfileirada. Se outra notificação estiver entrando no mesmo quadro, as duas animam (zonas diferentes) |
| Fase do chefe | `PhaseThresholdReached` | Z2 (entalhe) | Instantâneo | 1 | 3 | Nunca enfileirada |
| Slot pronto | Fim da recarga (12) | Z3 | Pulso ≤ 150 ms (ou borda 0,5 s) | 1 por slot | 4 | Nunca enfileirado; vários slots prontos no mesmo quadro pulsam juntos |
| Tela de evento "chefe derrotado" | `ActorDied` do chefe, após a lentidão | Centro | ≈ 2,5 s | 1 | 5 | Não enfileira outras telas de evento no MVP (só há um chefe). VS: telas de evento em fila FIFO, uma por vez |
| Prompt de coleta | Foco do Loot (37) | Z4, linha de base | Enquanto houver foco | 1 | 6 | Não enfileira: o foco mais recente substitui o anterior no mesmo quadro. Oculto pela regra de corte durante combate de chefe |
| Aviso "Pegou: X" | Inventário (35) | Z4, acima do prompt | 2,5 s (★ 1–5 s) | 3 | 7 | **Fila de 3**: o novo entra na base da pilha (junto do prompt) e empurra os outros para cima; o 4º faz o mais antigo sair (GDD 50, regra 7). **Retido** durante a Tela de evento e, com orçamento estourado, durante o combate do chefe; retidos saem em ordem de chegada, mantendo o limite de 3 (os excedentes mais antigos são descartados, já que a informação persiste no inventário) |
| Aviso "Equipado: X" | Equipamento (36) | Igual ao anterior | Igual | Compartilha a fila de 3 | 7 | Igual. Pegar e equipar o mesmo item em sequência gera dois avisos (são ações diferentes) |
| Números de dano (VS, opcional) | `HitResolved` | Presos ao mundo | 0,6 s | 6 | 8 | Padrão Número de dano: acima de 6, o mais antigo sai |

**Regras gerais de fila**
- Notificações em **zonas diferentes** nunca disputam fila entre si; a prioridade só decide o que o orçamento visual corta.
- **Nenhuma notificação sobe para Z0.**
- **O que nunca é retido**: tudo de prioridade 1 a 4 (são estados de combate).
- **Pausa:** o tempo dos avisos e da Tela de evento congela (tempo de jogo); o HUD some e volta com os tempos restantes.
- **Som:** cada notificação usa o som do evento de origem (biblioteca, Sound Standards); o Aviso não tem som próprio.

---

## Platform Adaptation

| Plataforma / entrada | Diferenças | Notas |
|---|---|---|
| PC, teclado e mouse (principal) | Rótulos de tecla do esquema de teclado ("1", "E") | Sobrescritas de remapeamento aparecem no rótulo (Input 1, VS) |
| PC, controle (parcial no MVP) | Rótulos do controle ("LB+X", "A"); ícones de botão no layout Xbox | Troca automática pelo último dispositivo, no mesmo quadro. Rótulo "LB+X" precisa caber em 96 px a 24 px de texto; se não couber, o ícone do botão substitui o texto (ícones de botão: art-director) |
| Steam Input | Possível duplicação de ícones | Pergunta aberta da acessibilidade (ADR-015) |
| Steam Deck / 800p | **Não comprometido** | 1280×800 é 16:10 com altura 800: F2 dá texto de 18 px na escala 1,0; abaixo do piso de 24 px de 1080p mas acima do de 720p. Registrado em Open Questions |
| Ultrawide | HUD na caixa 16:9 central; Z6 usa a tela inteira | Ver Layout Zones; confirmar |
| Console, toque | N/A | Sem lançamento |

Safe area: a margem de 5% vale em todas as resoluções suportadas; não há inset de sistema no PC.

---

## Accessibility

Nível do projeto: **Basic (decisão de 2026-12-24)** (`design/accessibility-requirements.md`). Este HUD aplica os compromissos de lá; não cria compromissos novos.

| Item do checklist | Como este HUD atende | Fonte |
|---|---|---|
| Foco por teclado / controle | **N/A**: nenhum elemento é interativo ou focável (GDD 50, regra 9) | Biblioteca, Overview, regra 2 |
| Usável só com teclado / só com controle | Rótulos seguem o esquema ativo; nenhuma informação do HUD depende do dispositivo | Input 1; acessibilidade, Motor |
| Tamanho de texto | Corpo ≥ 24 px em 1080p, `altura_texto_px = ceil(24 × altura_tela / 1080 × max(1, escala_ui))`; texto nunca abaixo de 100% (`escala_ui` < 1,0 só encolhe ícones e espaços). Nome do chefe ≥ 32 px | GDD 50, F2; acessibilidade, Visual |
| Contraste de texto | Texto sobre placa de fundo semitransparente, ≥ 4,5:1 (título grande ≥ 3:1); a UI não sofre o grading da região e fica acima do pós-processamento (sem bloom) | GDD 50, regra 11; art bible 4.6 |
| Contraste de elementos não textuais | Barras ≥ 3:1 na fronteira preenchido/vazio (GDD 50, regra 11); vida com trilho #A89F8C e contorno #E6DCC6 (resolvido em 2026-12-24); postura com trilho #1C1E22 | GDD 50, regra 11; WCAG 2.1 1.4.11 |
| Nada só por cor | Vida × postura: posição fixa, espessura (14 × 8 px) e ícone de rótulo. Postura baixa: piscar + contorno. Recarga: preenchimento radial. Fase do chefe: entalhe (forma). Indicador fora da tela: forma do sinal | Acessibilidade, Color-as-Only-Indicator Audit |
| Flashes | Único elemento que pisca: postura baixa, ≤ 2 Hz (abaixo do limite de 3/s). Nenhum flash de dano. Com `reduzir_flashes` ★: piscar vira contorno fixo; pulso de slot vira borda acesa 0,5 s; Tela de evento sem clarão | Art bible 7.B/7.C; acessibilidade, Visual |
| Movimento reduzido ★ (VS) (opcional, Basic) | Deslizes (barra do chefe, avisos) viram fade ≤ 100 ms; pulsos e piscar viram estados estáticos; barras continuam interpolando (é leitura de valor, não decoração) | Biblioteca, Motion reduction overrides |
| Leitor de tela | Fora do escopo (Known Intentional Limitations). Mitigação: todo elemento com texto tem o texto como dado (nome acessível), sem texto embutido em imagem | Acessibilidade, Platform API |
| Informação só sonora | Sinal fora do quadro → Indicador de sinal fora da tela (VS, ligado por padrão; opcional no Basic: desligado, vale o GDD 50 regra 8, só som). Gongo do chefe, clique de slot, som de item pego: todos têm par visual | Acessibilidade, Gameplay-Critical SFX Audit |
| Escala de UI ★ | `escala_ui` 0,8–1,5 (720p: mínimo 1,0); sem sobreposição de blocos | GDD 50, regra 1 |
| Reposicionamento do HUD | Fora do escopo (Known Intentional Limitations) | Acessibilidade |
| Tempo de leitura | Avisos 2,5 s são confirmação, não pedem ação; duração ★ 1–5 s | Acessibilidade, Cognitive |

---

## Tuning Knobs

### Opções do jogador (★, Configurações 53, VS; no MVP, valor fixo)

| Opção | Faixa | Padrão | Efeito | Fonte |
|---|---|---|---|---|
| `escala_ui` ★ | 0,8–1,5, passos de 0,1 (720p: mín. 1,0) | 1,0 | Tamanho de todo o HUD; texto com piso de 100% | GDD 50 |
| `reduzir_flashes` ★ | sim / não | não | Piscar → contorno fixo; pulso → borda acesa | GDD 50 |
| Movimento reduzido ★ (global) (opcional, Basic) | sim / não | não | Deslizes → fade ≤ 100 ms; pulsos → estático | Acessibilidade |
| Duração dos avisos ★ | 1–5 s, passos de 0,5 | 2,5 s | Tempo de leitura dos avisos | **Decisão desta versão** (fecha a recomendação da acessibilidade); dentro da faixa do GDD 50 |
| Indicador de sinal fora da tela ★ | ligado / desligado | ligado | Mostra a forma do sinal na borda | Acessibilidade (VS; opcional no Basic) |
| Números de dano ★ | ligado / desligado | desligado | Números flutuantes complementares | GDD 50, tensão 3 (VS) |
| Ocultar HUD / opacidade do HUD | — | — | **Não oferecido nesta versão** (ver Open Questions) | — |

Opções que mexem no que o HUD mostra mas são de outros sistemas: escala e contorno dos glifos e predefinição de cor por sinal (VFX 10; o Indicador fora da tela as herda), `t_segurar` (Input 1; o anel do prompt acompanha).

### Ajustes de design (não expostos ao jogador)

| Knob | Padrão | Faixa | Efeito | Fonte |
|---|---|---|---|---|
| `tau_barra` | 0,06 s | 0,03–0,2 | Rapidez da barra principal | GDD 50, F1 |
| `atraso_perda` / `tau_perda` | 0,5 / 0,25 s | 0,2–1,0 / 0,1–0,5 | Leitura do tamanho do golpe | GDD 50, F1 |
| `limiar_alerta_postura` | 25% | 15–40% | Início do alerta | GDD 50 |
| Frequência do piscar | 2 Hz | ≤ 2 Hz | Alerta de postura | GDD 50 |
| Opacidade do esmaecido fora de combate (VS) | 50% | 30–70% | Presença do HUD fora de combate | Esta spec (a calibrar) |
| Opacidade da placa de fundo do texto | a calibrar | o mínimo que garante 4,5:1 sobre a arena clara | Contraste sem cobrir o mundo | GDD 50, regra 11 |
| Margem de segurança | 5% | 3–8% | Distância da borda | GDD 50, regra 1 |
| Tamanho da zona livre Z0 | 50% × 50% | 40–60% | Área central sem HUD fixo | Esta spec |
| Teto de cobertura (exploração / combate) | 5% / 12% | — | Orçamento visual | Esta spec |
| `teto_hud` | 0,5 ms | — | Custo por quadro | GDD 50, F3 |

---

## Acceptance Criteria

**[Auto]** = PlayMode com view models falsos; **[Shot]** = captura de tela retida em `production/qa/evidence/`; **[Play]** = playtest; **[Med]** = medição com ferramenta (analisador de contraste, contador de pixels). Estes critérios complementam os 12 do GDD 50, sem repeti-los.

**Layout e margens**
- [ ] **[Shot]** Em 1280×720, 1920×1080 e 2560×1440, nas escalas mínima permitida e 1,5, com chefe em combate, alvo comum travado, prompt e 3 avisos: nenhum pixel de elemento fixo fica a menos de 5% da borda da tela.
- [ ] **[Shot]** Nas mesmas capturas: nenhum elemento fixo (Z1–Z4) tem pixel dentro do retângulo central de 50% × 50% da tela; só o marcador de trava e as barras finas do alvo aparecem ali.
- [ ] **[Shot]** Em 1920×1200 (16:10) na escala 1,5: o bloco Contexto fica inteiro acima do bloco Slots, sem sobreposição.

**Elementos por contexto**
- [ ] **[Auto]** Jogando sem trava e sem chefe: só os blocos Jogador e Slots estão visíveis (barra de mana oculta no guerreiro).
- [ ] **[Auto]** Com trava num chefe em combate ativo: marcador no chefe, barra do chefe em Z2 e **nenhuma** barra fina sobre o chefe.
- [ ] **[Auto]** Troca de alvo entre dois inimigos comuns com vidas diferentes: no quadro da troca, as barras finas mostram o valor do novo alvo e nenhuma barra de perda anima.
- [ ] **[Auto]** `PhaseThresholdReached` do chefe: a barra de vida para no limiar e o entalhe muda de vazado para preenchido no mesmo quadro do evento; nenhum elemento pisca.
- [ ] **[Auto]** Pausa, menu de jogo, Carregando e Derrota: todos os blocos ocultos; ao despausar, os blocos e os tempos restantes dos avisos voltam como estavam.
- [ ] **[Auto]** Classe sem recurso de mana: o elemento de mana não assina nenhum evento (contador de assinaturas = 0).

**Orçamento visual**
- [ ] **[Med]** Na arena sem chefe, com prompt aberto, escala 1,0, 1080p: a soma das caixas dos elementos visíveis é ≤ 5% da área da tela.
- [ ] **[Med]** Em combate com chefe, alvo e 1 slot, escala 1,0, 1080p: soma ≤ 12%; com 3 avisos chegando durante o combate do chefe, a regra de corte retém os avisos e a soma continua ≤ 12%.

**Notificações e filas**
- [ ] **[Auto]** 4 avisos em sequência rápida: no máximo 3 visíveis; o mais antigo sai quando o 4º entra; o novo entra junto do prompt.
- [ ] **[Auto]** 2 avisos durante a Tela de evento "chefe derrotado": nenhum aparece enquanto a placa está na tela; os dois aparecem, em ordem de chegada, logo depois que ela sai.
- [ ] **[Auto]** Com a duração dos avisos em 1 s e em 5 s, o aviso fica visível por esse tempo ± 1 quadro (tempo de jogo).
- [ ] **[Auto]** (VS) 4 inimigos engajados fora do quadro iniciam sinais no mesmo passo (2 imbloqueáveis, 1 parry, 1 ponto fraco): 3 indicadores aparecem no mesmo passo, e o de ponto fraco é o que fica de fora.
- [ ] **[Auto]** (VS) Um indicador cuja direção cai sobre o bloco Jogador aparece deslocado ao longo da borda, sem nenhum pixel sobreposto ao bloco.

**Acessibilidade (nível Basic (decisão de 2026-12-24))**
- [ ] **[Med]** Em capturas sobre a arena clara e a escura: todo texto do HUD ≥ 4,5:1 contra o fundo imediato (nome do chefe ≥ 3:1), e a borda do preenchimento de cada barra ≥ 3:1 contra o trilho vazio.
- [ ] **[Shot]** Capturas do bloco Jogador em escala de cinza e nas simulações protan, deutan e tritan: um testador que não viu o jogo identifica qual barra é vida e qual é postura sem ajuda (posição, espessura e ícone).
- [ ] **[Auto]** Com `reduzir_flashes`: nenhum elemento do HUD muda de luminância de forma periódica (postura em alerta só com contorno; slot pronto com borda acesa 0,5 s).
- [ ] **[Auto]** (opcional, Basic; não bloqueia o gate) Com movimento reduzido (VS): a entrada da barra do chefe e dos avisos não tem deslocamento de posição, só opacidade, em ≤ 100 ms.

**Desempenho**
- [ ] **[Auto]** Combate com chefe, alvo travado, prompt e 3 avisos: custo do HUD ≤ 0,5 ms por quadro e zero alocações por quadro no Profiler, durante 60 s (amplia o critério 8 do GDD 50 ao pior caso de notificações).

**Playtest**
- [ ] **[Play]** Nível 0: depois da luta com o chefe, o jogador diz sem consultar nada em que canto estava a vida e se a técnica estava pronta no último uso, e não relata ter perdido um golpe por causa de algo do HUD na frente do inimigo.

---

## Open Questions

| # | Pergunta | Dono | Resolver até | Estado |
|---|---|---|---|---|
| 1 | **Conflito de contraste da barra de vida.** O critério 11 do GDD 50 pede "contraste ≥ 4,5:1 nas barras e textos", mas a vida é #8E2A24 (art bible 4.6), que dá **≈ 2,0:1** sobre o ferro-escuro #1C1E22 (cálculo WCAG pelos hex aproximados; postura #D8CBB0 dá ≈ 10:1). Proposta: (a) aplicar 4,5:1 a texto e 3:1 (WCAG 1.4.11, elementos não textuais) às barras, medido na **borda do preenchimento contra o trilho** — exige trilho e/ou contorno claro, sem mudar a cor da vida; (b) clarear a vida (mantendo-a fora do vermelho-perigo, V ≤ 55% da art bible precisaria ser revisto). **Resolvido em 2026-12-24 pela opção (a):** texto ≥ 4,5:1; barras ≥ 3:1 na fronteira preenchido/vazio, com trilho #A89F8C (≈ 3,2:1 contra a vida) e contorno #E6DCC6. GDD 50 (regra 11, critério 11) e art bible 4.6 atualizados | art-director + ux-designer | — | Resolved |
| 2 | **Dono do Indicador de sinal fora da tela** decidido nesta versão: **HUD (50) desenha**, VFX (10) é dono da forma e da predefinição de cor, evento `RequestSignal` (ADR-006). Falta: confirmação do lead-programmer (assinatura do HUD na fila de apresentação) e do art-director (padrão ligado contra o HUD mínimo); atualizar GDD 50 regra 8, VFX 10 (Edge Cases, Open Questions), a acessibilidade e a biblioteca de padrões, que ainda dizem "em aberto" | lead-programmer + art-director | Antes do GDD das Configurações (53) / VS | Proposto |
| 3 | **Lacuna:** não existe `design/player-journey.md`. Sem ele, não há fonte para: em que momento do VS o HUD fora de combate e a bússola aparecem pela primeira vez, como o jogador descobre o Indicador fora da tela e as opções ★ (tela de primeira abertura), e se o HUD é introduzido aos poucos no prólogo (54). Autorar a partir de `.claude/docs/templates/player-journey.md` | ux-designer + game-designer | Pre-Production | Unresolved |
| 4 | **APIs da Unity 6.7 a verificar (ADR-013):** um `UIDocument` por bloco com `PanelSettings` compartilhado; modo de escala do painel pela altura da tela; projeção mundo → painel para o marcador e as barras finas (ex.: `RuntimePanelUtils.CameraTransformWorldToPanel`); ocultar sem custo (`display: none` / `DisplayStyle.None`); painel de overlay desenhado depois do pós-processamento do URP (sem bloom); preenchimento radial (shader ou `generateVisualContent`/`Painter2D`); atualização de texto sem alocação. Nenhum desses nomes foi confirmado na documentação do 6.7 | ui-programmer + unity-specialist | ADR-013 | Unresolved |
| 5 | **Canais ainda sem nome nos ADRs:** estado da postura (estável / pressionado / quebrado) do 16 — canal próprio ou `CombatStateChanged` (ADR-009)?; "recarga iniciada" do Ataque (12); foco do Loot (37); avisos do Inventário (35) e do Equipamento (36); "combate ativo" do Chefes (21); alvo publicado da Câmera (2) na 6b. Todos precisam ser entregues na 6b (ADR-008) para o HUD não ler sistemas por quadro | lead-programmer | ADR-013 / ADRs dos sistemas 12, 16, 21, 37 | Unresolved |
| 6 | **Art bible 7.B** ainda diz "escala de texto de 80% a 150%"; este HUD segue o GDD 50 F2 (texto nunca abaixo de 100%). Pendência já registrada na acessibilidade | art-director | — | Resolved (2026-12-24: art bible 7.B corrigida para 100–150%) |
| 7 | **Pulso de vida crítica:** a art bible 4.6 (item 3) permite um pulso de vida crítica "na borda da tela e com forma própria"; o GDD 50 não o inclui. Esta spec não o adiciona (seria o segundo elemento que pisca). Decidir se entra no VS e com qual forma | game-designer + art-director | VS | Unresolved |
| 8 | **Definição de "fora de combate"** para o esmaecimento do VS (GDD 50, regra 8): nenhum inimigo engajado com o jogador há X s? Quem publica (IA 20)? | game-designer | GDD da Exploração (48) / VS | Unresolved |
| 9 | **HUD em diálogo e cenas (VS):** esta spec oculta o HUD inteiro; confirmar ao escrever o Diálogo (47), inclusive diálogo durante perigo (se existir) | game-designer + ux-designer | GDD 47 | Proposto |
| 10 | **Ultrawide e Steam Deck (1280×800):** a caixa 16:9 central em ultrawide e o texto de 18 px em 800p não têm compromisso formal de plataforma. Confirmar se entram no suporte e, em 800p, se a `escala_ui` mínima sobe (como em 720p) | producer + ux-designer | Gate de Pre-Production | Unresolved |
| 11 | **Opção de ocultar o HUD / opacidade** (comum em soulslike, útil para captura e imersão): não oferecida. Ocultar vida ou postura remove MUST KEEP; se entrar, só como "modo foto" ou com aviso | ux-designer + game-designer | GDD 53 | Unresolved |
| 12 | **Largura da barra de vida proporcional à `vida_max`** (convenção do gênero, comunica progressão): fixa no MVP; decidir no VS com a progressão do personagem | game-designer | VS | Unresolved |
| 13 | **Avisos retidos durante a Tela de evento e o combate do chefe** (decisão desta versão) e **"Pegou" como único aviso de item novo** (sem aviso extra): confirmar com o dono do Inventário (35) | game-designer | Primeira história do bloco Contexto | Proposto |
| 14 | **Tela de evento com inimigos ainda engajados** (VS, chefe com adds): a placa central cobre a zona livre; reduzir para faixa superior nesse caso? | ux-designer + art-director | 1A (grupos) | Unresolved |
| 15 | **Fontes e licenças** (art bible 7.A, NOT DECIDED): todas as medições de tamanho e contraste desta spec dependem da fonte final | art-director | Antes do VS | Unresolved |
| 16 | **Prioridade de glifos em grupo** (art bible 7.B/7.C; GDD 50, Open Questions): é do VFX, mas define se o Indicador fora da tela também reduz tamanho para inimigos que não atacam | VFX (10) / ux-designer | 1A | Unresolved |
| 17 | **Ícones de rótulo de vida e postura e ícones de botão do controle:** forma final é do art-director (silhuetas distintas em escala de cinza, ≥ 24 px) | art-director | Antes da primeira história do bloco Jogador | Unresolved |
