# Requisitos de acessibilidade

> Orientação de autoria: `.claude/docs/templates/guidance/accessibility-requirements-guide.md` (carregar por seção).

> **Status**: Draft (autoria autônoma por delegação, aguardando validação do dono)
> **Author**: Victor + ux-designer (autoria delegada; nível decidido pela sessão orquestradora de `/ux-design`)
> **Last Updated**: 2026-12-24
> **Accessibility Tier Target**: Basic (decidido por Victor em 2026-12-24; a versão anterior propunha Standard)
> **Platform(s)**: PC (Steam). Teclado e mouse como entrada principal; controle (layout Xbox como referência) com suporte parcial no MVP. Sem toque.
> **External Standards Targeted**:
> - WCAG 2.1 nível AA como referência para contraste e tamanho de texto (aplicado ao que faz sentido num jogo; não é certificação)
> - AbleGamers / Game Accessibility Guidelines como checklist de referência (sem consultoria contratada)
> - Xbox Accessibility Guidelines (XAG): Parcial, só como boa prática (não há lançamento em Xbox)
> - PlayStation Accessibility: Não (sem lançamento em PlayStation)
> - Apple / Google: N/A (sem versão móvel)
> **Accessibility Consultant**: Nenhum contratado
> **Linked Documents**: `design/gdd/systems-index.md`, `design/ux/interaction-patterns.md`, `design/art/art-bible.md` (Seções 4.2, 4.3, 4.6, 4.7 e 7), `design/gdd/hud-de-combate.md`, `design/gdd/vfx-e-particulas.md`, `design/gdd/audio.md`, `design/gdd/input-e-controlador-do-jogador.md`, `design/gdd/camera-e-lock-on.md`, `design/gdd/bootstrap-e-estados-de-jogo.md`
> **Template**: Accessibility Requirements

> **Por que este documento existe**: as anotações de acessibilidade de cada tela ficam nas specs de UX (`design/ux/*.md`). Aqui ficam os compromissos do projeto inteiro, a matriz por sistema, o plano de testes e o histórico de auditorias. Se um recurso entrar em conflito com um compromisso daqui, este documento vence: muda-se o recurso, não o compromisso, salvo revisão formal aprovada pelo producer.
>
> **Quando atualizar**: depois de cada `/gate-check`, depois de qualquer auditoria e sempre que um sistema novo entrar em `systems-index.md`.
>
> **Caminho fixo**: este arquivo fica em `design/accessibility-requirements.md`, fora de `design/ux/`, de propósito. Os gates e o `/architecture-review` checam este caminho exato.

> **Convenções deste documento**
> - **Fase**: MVP (Nível 0, arena) ou VS (Vertical Slice). Quase todas as opções de jogador moram nas Configurações e acessibilidade (sistema 53, VS). No MVP, os valores ficam fixos no asset de configuração, como já decidido nos GDDs; o que o MVP precisa garantir são as **restrições de design** (contraste, nada só por cor, flashes, pausa).
> - **Critério verificável**: cada linha das tabelas de recursos tem um critério de aceite que um QA consegue marcar como passou/falhou. Onde o critério depende de uma API da Unity não confirmada para o 6.7, está marcado **(API a verificar)**.
> - **★** = opção exposta ao jogador nas Configurações (53, VS).

---

## Accessibility Tier Definition

### Tier Definitions

| Tier | Core Commitment | Typical Effort |
|------|----------------|----------------|
| **Basic** | Texto crítico legível na resolução padrão. Nenhum recurso exige distinguir cores. Volumes independentes de música, efeitos e voz. Jogo completável sem risco de fotossensibilidade. | Baixo, principalmente restrições de design |
| **Standard** | Tudo do Basic, mais: remapeamento total de entradas, legendas com identificação de quem fala, tamanho de texto ajustável, pelo menos um modo para daltonismo e nenhuma entrada com tempo que não possa ser estendida ou alternada. | Médio, exige implementação dedicada |
| **Comprehensive** | Tudo do Standard, mais: leitor de tela nos menus, áudio mono, modos de assistência de dificuldade, reposicionamento do HUD, modo de movimento reduzido e indicador visual para todo áudio crítico. | Alto |
| **Exemplary** | Tudo do Comprehensive, mais: personalização total de legenda, alto contraste, ferramentas de carga cognitiva, alternativa tátil para todo sinal sonoro e auditoria externa. | Muito alto |

### This Project's Commitment

**Target Tier**: **Basic**

**Decisão do dono (2026-12-24)**: Victor escolheu o Basic. O jogo é feito por ele e para ele, então a meta formal fica no mínimo: texto crítico legível, nada que dependa só de cor, volumes independentes, nenhum risco de fotossensibilidade e pausa em qualquer lugar.

**Como ler as tabelas deste documento depois da decisão**:
- Linhas marcadas **Basic** continuam obrigatórias e entram nos gates.
- Linhas marcadas **Standard**, **Comprehensive** ou "acima do baseline" deixam de ser compromisso de acessibilidade. Elas viram **opcionais**: ficam registradas como ideias com critério pronto, mas nenhum gate cobra.
- **Exceção:** quando um GDD aprovado já exige o recurso por conta própria, ele continua valendo, porque a exigência vem do GDD e não deste documento. É o caso do remapeamento (Input, regra 14), da `escala_ui` do HUD (HUD, regra 1), das predefinições de cor e da escala dos glifos (VFX, regra 12), do contorno extra nos glifos (VFX, regra 12), da opção de reduzir flashes (HUD, regra 11), da opção de tremor da câmera (Câmera, F6) e do contraste ≥ 4,5:1 do HUD (GDD 50). Para tirar qualquer um deles, é preciso mudar o GDD. Nas tabelas, as linhas com Target Tier "GDD (sistema, regra)" são exatamente essas exceções: obrigatórias por exigência do GDD citado.

*Proposta anterior (Standard), registrada para histórico*: a versão de autoria delegada propunha Standard, argumentando que remapeamento, escala de texto, modo para daltonismo e extensão de janelas de tempo são baratos se planejados cedo. O dono preferiu não assumir esse compromisso formal. Os itens seguem descritos abaixo para o caso de ele mudar de ideia.

**Itens opcionais (antes "in scope beyond tier baseline"; não são mais compromisso)**:
- **Indicador visual de sinal fora da tela** (do Comprehensive): os sinais de combate têm som de assinatura que se ouve mesmo com o inimigo fora do quadro (Áudio 52), e o glifo só aparece no quadro (VFX 10, Edge Cases). Isso é informação crítica só por áudio, a falha que o guia chama de "falha de design antes mesmo de acessibilidade". Entra no VS, resolvendo a avaliação já prevista no HUD (regra 8) e no Áudio (Open Questions).
- **Modo de movimento reduzido** (do Comprehensive): o tremor de tela já vai a zero (Câmera 2, F6) e o campo de visão é configurável; o modo reduzido junta isso a transições de UI por fade e pulsos estáticos. Custo baixo, ajuda enjoo e sensibilidade vestibular.
- **Áudio mono** (do Comprehensive): baixo custo provável; preserva a direção da informação para quem ouve de um lado só, junto com o indicador de sinal fora da tela. **(API a verificar)**.
- **Reduzir sangue** (pedido da art bible 4.3, regra 4): o VFX já tem o canal semântico `sangue` (VFX 10, regra 1), então a opção filtra um canal existente.

**Features explicitly out of scope**:
- Leitor de tela nos menus (Comprehensive) — ver Known Intentional Limitations.
- Reposicionamento livre do HUD (Comprehensive) — idem.
- Seletor de dificuldade e controles granulares de dano (linha "Difficulty options" do template) — idem; a assistência de tempo de defesa cobre a parte motora.
- Modo de alto contraste completo (Comprehensive) — idem; a paleta de UI já é de alto contraste (art bible 4.6).
- Personalização total de legenda (fonte, cor, posição) (Comprehensive) — idem.
- Alternativa tátil para todo áudio (Exemplary) — idem.

---

## Visual Accessibility

Os sinais de combate são a informação mais importante da tela e já têm regra fechada na art bible (4.2 e 4.7) e no VFX (10): **a forma sozinha precisa comunicar o sinal**, em escala de cinza e nas três simulações de daltonismo. Este documento não reabre essa regra; acrescenta as opções do jogador e os critérios de teste.

**Escala de texto (pendência resolvida aqui):** o texto do HUD **nunca** fica abaixo de 100%. A `escala_ui` do HUD vai de 0,8 a 1,5, mas abaixo de 1,0 só ícones e espaçamentos encolhem; o texto mantém o piso (HUD 50, F2: `altura_texto_px = ceil(24 × altura_tela / 1080 × max(1, escala_ui))`). Este documento estende a mesma regra a todo texto do jogo: a escala de texto vai de **100% a 150%**. A art bible 7.B foi corrigida para 100–150% em 2026-12-24. *Alternativa considerada:* permitir 80% nos menus para quem quer mais informação na tela — rejeitada porque 80% de 20 px dá 16 px em 1080p, abaixo do piso de texto corrido da própria art bible.

| Feature | Target Tier | Scope | Status | Implementation Notes |
|---------|-------------|-------|--------|---------------------|
| Tamanho mínimo de texto — HUD | Basic | HUD de combate (50) | Not Started | Corpo ≥ 24 px em 1080p, proporcional à altura da tela (HUD F2). Texto nunca abaixo da escala 100%. **Critério:** capturas em 720p, 1080p e 1440p nas escalas 0,8 e 1,5 medem ≥ 16, 24 e 32 px (HUD, critério 10). Fase: MVP. |
| Tamanho mínimo de texto — menus e texto corrido | Basic | Inventário (35), Menus (51), Configurações (53), Menu principal (55), diálogo (47), tomos e bestiário | Not Started | ≥ 20 px de altura de corpo em 1080p para texto corrido, ≥ 24 px para rótulos de controles (art bible 7.B). Linhas de no máximo ~70 caracteres. Fonte decorativa só em títulos e telas de evento (art bible 7.C, decisão 1). **Critério:** captura de cada tela em 1080p, escala 100%, mede o corpo ≥ 20 px; nenhuma linha de texto corrido passa de 75 caracteres. Fase: MVP (inventário) e VS. |
| Escala de texto ★ | Standard | Todo texto | Not Started | 100% a 150%, passos de 10%, padrão 100%. Independente da `escala_ui` do HUD. Layout com folga de +30% para localização (Inventário, UI Requirements) já absorve parte do aumento. **Critério:** em 150%, nenhuma tela corta texto, sobrepõe elementos ou esconde um controle focável (captura de cada tela). Fase: VS. |
| Escala de UI do HUD ★ | GDD (HUD 50, regra 1) | HUD | Not Started | `escala_ui` 0,8–1,5 (720p: mínimo 1,0), âncoras relativas, margem de segurança de 5% (HUD regra 1). **Critério:** HUD critério 10 e Edge Case "escala 1,5 em 16:10" sem sobreposição. Fase: MVP (fixo), VS (exposto). |
| Contraste — texto de UI sobre fundo | Basic | Todo texto de UI | Not Started | ≥ 4,5:1 para corpo, ≥ 3:1 para títulos grandes (≥ 24 px ou ≥ 19 px negrito). Paleta da art bible 4.6: pergaminho claro #E6DCC6 sobre ferro-escuro #1C1E22. Texto do HUD sobre placa de fundo semitransparente (HUD regra 11). A UI não sofre o grading da região (art bible 4.6, item 2). **Critério:** medição com analisador de contraste nas cores finais; HUD critério 11 (arena clara e escura). Texto secundário #A89F8C: ≈ 6,4:1 sobre #1C1E22 pelos hex; confirmar nas cores finais e sobre a placa do HUD. Fase: MVP. |
| Contraste — elementos gráficos (barras) | GDD (HUD 50, regra 11) | HUD | Not Started | ≥ 3:1 na fronteira preenchido/vazio (WCAG 1.4.11); vida com trilho #A89F8C e contorno 1 px #E6DCC6; postura com trilho #1C1E22 (art bible 4.6). **Critério:** HUD critério 11, arena clara e escura. Fase: MVP. |
| Contraste — diálogo e legendas | Standard | Caixa de diálogo (47), legendas de falas (VS) | Not Started | ≥ 7:1 por padrão, com placa de fundo de opacidade ≥ 85%. ★ Opacidade da placa 50–100% (padrão 85%). **Critério:** medição com a placa no padrão sobre a captura mais clara e a mais escura do VS. Fase: VS. |
| Modo para daltonismo — sinais de combate ★ | GDD (VFX 10, regra 12) | Glifos de imbloqueável, parry e ponto fraco (VFX 10) | Not Started | **Forma é obrigatória e não muda** (triângulo/estrela, anel de 4 pontas, losango/mira). A opção é uma **predefinição de cor por sinal**: Padrão, Protan, Deutan, Tritan (VFX regra 12; art bible 4.7). A cor alternativa nunca cai nas faixas das famílias de criatura (art bible 4.5) nem na zona do parry fora do canal parry. Valores exatos: pendentes com o art-director (Open Questions). *Alternativa considerada:* filtro de tela inteira (correção global de cor) — rejeitada porque muda também as famílias de criatura e o placar ocupada/libertada, e pode empurrar cores do mundo para as faixas reservadas. **Critério:** com cada predefinição, capturas de combate passam pela simulação da condição correspondente e os três sinais continuam distinguíveis pela forma **e** pela cor; nenhum hex da predefinição cai nas faixas 4.5. Fase: VS. |
| Escala dos glifos de combate ★ | GDD (VFX 10, regra 12) | Glifos (VFX 10, F4) | Not Started | `escala_acess` 1–2, padrão 1, passos de 0,25. Multiplica o tamanho mínimo do glifo na tela. **Critério:** VFX critério 5 (0,66 m a 18 m com escala 1; 0,98 m com escala 1,5). Fase: MVP (asset), VS (exposto). |
| Contorno extra nos glifos ★ | GDD (VFX 10, regra 12) | Glifos | Not Started | Contorno escuro de espessura fixa em pixels de tela em volta do glifo, para separá-lo de fundo claro e de bloom. Padrão desligado. **Critério:** com contorno ligado, glifo de parry (branco-frio) sobre céu claro da arena tem contraste de borda ≥ 3:1 medido na captura. Fase: VS. |
| Auditoria de cor como único indicador | Basic | Toda a UI e o combate | Not Started | Tabela abaixo. Toda linha precisa de reforço não cromático antes do VS. Fase: MVP. |
| Brilho / gama ★ | Basic | Global | Not Started | Controle nas opções gráficas com imagem de calibração (símbolo quase invisível no ponto certo). Faixa −50% a +50%. Os sinais de combate e a UI não podem sair das suas faixas medidas por causa do ajuste (o ajuste é antes do passe dos sinais, ver art bible 4.4, "ponto técnico"). **Critério:** em −50% e +50%, captura de combate mantém os três sinais distinguíveis pela forma e o HUD com contraste ≥ 4,5:1. Fase: VS. |
| Aviso de fotossensibilidade | Basic | Primeira abertura do jogo | Not Started | Tela de aviso antes do menu principal, com texto curto e atalho para "Reduzir flashes". Não some sozinha: o jogador confirma. **Critério:** primeira execução mostra o aviso; ele só sai com confirmação; o atalho abre a opção. Fase: VS (no MVP, a cena inicial é a arena, sem menu). |
| Limite de flashes | Basic | Todo VFX, HUD e telas de evento | Not Started | **Nenhum elemento pisca mais de 3 vezes por segundo** (art bible 7.B e 7.C). Imbloqueável: flash único. Postura baixa no HUD: ≤ 2 Hz. Pulso do ponto fraco: período padrão 0,35 s, faixa 0,34–0,6 s (VFX 10, ajustado em 2026-12-24), sempre ≤ 3 por segundo. **Critério:** análise quadro a quadro (ou ferramenta de análise de flash tipo Harding) das capturas de combate do Nível 0: nenhuma região acima de 3 transições de luminância por segundo. Fase: MVP. |
| Reduzir flashes ★ | GDD (HUD 50, regra 11) | Sinais de combate, HUD, telas de evento | Not Started | Com a opção ligada: (1) o piscar da postura baixa vira contorno fixo (HUD regra 11, critério 2); (2) o flash e o bloom dos sinais caem de intensidade (fator a calibrar com o technical-artist), **mantendo forma, movimento e som** (art bible 7.C); (3) o pulso do ponto fraco vira brilho estável com o losango; (4) telas de evento sem clarão. **Critério:** com a opção ligada, a medição de flash não encontra transições de luminância acima do limiar em nenhum sinal, e os três sinais continuam identificáveis pela forma em captura. Fase: VS. |
| Modo de movimento reduzido ★ | Comprehensive (acima do baseline) | UI, câmera, VFX de tela | Not Started | Liga em conjunto: tremor de tela em 0 (Câmera F6), transições de UI por fade de no máximo 100 ms (padrões em `design/ux/interaction-patterns.md`), pulsos de UI viram estados estáticos, desfoque de movimento desligado se existir no Volume do URP. **Não remove:** animação dos personagens, hit-stop e lentidão do golpe final (são leitura de combate, Pilar 2). O tremor continua ajustável à parte (0–100%). **Critério:** com o modo ligado, o pedido de tremor 1,0 aplica amplitude 0 (Câmera critério 17) e nenhuma tela de UI tem deslize ou escala animada (revisão das capturas em vídeo). Fase: VS. |
| Campo de visão ★ | Standard | Câmera | Not Started | 45°–75°, padrão 55° (Câmera, Tuning Knobs). Os glifos compensam pelo F4 do VFX. **Critério:** a 75°, glifo a 20 m mantém a fração mínima de tela (VFX F4). Fase: VS. |
| Legendas — ligar/desligar ★ | Basic | Toda fala com voz (se houver) | Not Started | O diálogo do VS é em **texto** (sistema 47, "Diálogo em texto"), então a caixa de diálogo já é a legenda. Qualquer fala com voz (gritos de chefe, falas de Nêmesis, narração) terá legenda. **Padrão: ligado** (diferente do padrão do template): sem voz dublada na maioria do jogo, a legenda é o canal principal e não atrapalha imersão. **Critério:** 100% das linhas com voz no roteiro aparecem como legenda (conferência contra o roteiro). Fase: VS. |
| Legendas — identificação de quem fala | Standard | Toda fala | Not Started | Nome de quem fala antes da linha, em texto. Cor por personagem só como complemento, nunca sozinha. Fala vinda de fora da tela leva seta de direção ao lado do nome. **Critério:** em toda cena com mais de um falante, toda linha tem nome. Fase: VS. |
| Legendas — estilo | Comprehensive (parcial) | Legendas e diálogo | Not Started | Parcial: o tamanho segue a escala de texto (100–150%) e a opacidade da placa é ajustável. Fonte, cor e posição livres ficam fora (Known Intentional Limitations). Fase: VS. |
| Legendas de efeitos sonoros | Comprehensive (parcial) | Sinais de combate fora da tela | Not Started | Coberto pelo indicador de sinal fora da tela (Auditory). Não há legenda em texto "[SOM]" para efeitos em combate: texto exigiria leitura no meio da luta; o indicador usa a **forma** do sinal, que o jogador já conhece. Fase: VS. |
| Números de dano ★ | Opcional | Combate | Not Started | Desligado por padrão (Dano 15, HUD tensão 3). Ligado, é informação **complementar**: o jogo continua jogável sem eles. **Critério:** com a opção desligada, nenhuma informação de combate necessária some (barra de perda e hit-stop continuam). Fase: VS. |
| Reduzir sangue ★ | Acima do baseline | VFX do canal `sangue`, decalques | Not Started | Desliga respingos, poças e decalques do canal `sangue` (VFX regra 1) ou troca por poeira/faísca neutra. Não afeta nenhum sinal. **Critério:** com a opção ligada, uma luta completa do Nível 0 não produz nenhum efeito do canal `sangue` (contador do painel de debug 56). Fase: VS. |

### Color-as-Only-Indicator Audit

| Location | Color Signal | What It Communicates | Non-Color Backup | Status |
|----------|-------------|---------------------|-----------------|--------|
| Glifo imbloqueável (VFX 10) | Vermelho-perigo | Golpe que não aceita parry nem bloqueio | Triângulo/estrela acima do inimigo; flash único; som de assinatura (art bible 4.7) | Resolvido no design; verificar em captura (Not Started) |
| Glifo de parry (VFX 10) | Branco-frio | Janela de parry aberta | Anel de 4 pontas na arma; brilho instantâneo; som de assinatura | Resolvido no design; verificar |
| Glifo de ponto fraco (VFX 10) | Amarelo-quente | Ponto fraco exposto | Losango/mira no osso; pulso; som de assinatura | Resolvido no design; pulso ≤ 3/s desde 2026-12-24 |
| Fontes de poder (âmbar) | Âmbar-dourado | Fonte de poder no mundo | Geometria vertical/círculo, brilho estável; ambiente sonoro próprio | Resolvido no design |
| Elementos mágicos | Laranja, azul, ciano, magenta | Tipo de elemento | Forma de partícula própria por elemento (art bible 4.2) | Resolvido no design |
| Famílias de criatura | Verde, lilás, púrpura | Família do inimigo | Silhueta-assinatura (art bible 3.2) | Resolvido no design |
| Barra de vida × barra de postura (HUD) | Vermelho-escuro × osso | Qual recurso é qual | Posição fixa (vida em cima, postura embaixo), espessura diferente e ícone de rótulo em cada barra (exigência deste documento) | Not Started |
| Postura baixa do jogador (HUD) | Mudança de contorno | Guarda prestes a quebrar | Piscar ≤ 2 Hz **e** mudança de contorno; com redução de flashes, contorno fixo (HUD regra 11) | Resolvido no design |
| Quebra de postura do inimigo | Losango amarelo | Inimigo aberto | Pose de quebra + losango (art bible 4.6) | Resolvido no design |
| Slot em recarga (HUD) | Ícone escurecido | Técnica indisponível | Preenchimento radial proporcional; pulso único ao ficar pronto (HUD regra 6) | Resolvido no design |
| Marca de item novo (Inventário 35) | (a definir) | Item ainda não visto | Deve ser um selo com forma (ex.: ponto ou "novo" em texto), nunca só cor do nome | Not Started |
| Raridade do item (acabamento) | Fosco → emissivo | Qualidade da peça | Moldura de ícone diferente por nível (art bible 7.B) e nome do nível no painel de detalhe | Not Started (VS) |
| Item equipado na lista | (a definir) | Peça em uso | Ícone de "equipado" + texto no painel de detalhe | Not Started |
| Mapa ocupada × libertada (Alpha) | Cinza × cor plena | Estado da região | Hachura nas áreas ocupadas (art bible 4.6, item 4; 7.B) | Not Started (Alpha) |
| Foco de UI | Pergaminho brilhante | Elemento focado | Borda mais grossa (art bible 4.6) | Resolvido no design |

---

## Motor Accessibility

O combate pede tempo (parry de 167 ms, esquiva com abertura de 150 ms, buffer de 10 quadros) e um gesto de segurar (Defesa: aperto = parry, segurar = bloqueio). O Input (1) já decidiu: nenhum gesto exige dois botões ao mesmo tempo no teclado, troca automática de dispositivo, remapeamento total e "alternar em vez de segurar" para correr. Os itens abaixo são opcionais, salvo exigência de GDD.

**Entradas com tempo neste jogo** (lista exigida pelo template):

| Entrada | Janela padrão | Dono | Tratamento (opcional) |
|---|---|---|---|
| Parry (aperto de Defesa) | `janela_parry` [1, 10] = 167 ms | Defesa 13 | Assistência de tempo de defesa (abaixo) |
| Buffer de pedidos | `janela_buffer` 10 quadros ≈ 167 ms | Frame data 5 | Assistência de tempo de defesa amplia também o buffer |
| Toque × segurar | `t_segurar` 0,25 s | Input 1 | ★ exposto, 0,15–0,5 s |
| Esquiva (invencibilidade) | [2, 18] | Defesa 13 | Não é janela de entrada do jogador (é duração); pausa permite ler o telégrafo |
| Tela de derrota | continua sozinha em 2,5 s | Bootstrap 59 | Não exige entrada; ver Open Questions |

| Feature | Target Tier | Scope | Status | Implementation Notes |
|---------|-------------|-------|--------|---------------------|
| Remapeamento total ★ | GDD (Input 1, regra 14) | Todas as ações de gameplay e de menu, teclado/mouse e controle separados | Not Started | Pela API de rebinding do Input System (Input regra 14) **(API a verificar no 6.7)**. Sobrescritas salvas e carregadas pelas Configurações (53). Conflito: a tela avisa e oferece trocar as duas ações de lugar ou cancelar; nunca deixa duas ações de gameplay na mesma tecla sem confirmação explícita (Input regra 14: conflito decidido só na tela). "Restaurar padrões" usa Button (Destructive) + Confirmation Dialog. **Proteção contra trancar o jogador:** o clique do mouse sempre confirma em menus e o mouse sempre navega, mesmo se Enter/Esc forem remapeados. Prompts do HUD e dos menus mostram a tecla **atual** (Input, UI Requirements). **Critério:** remapear todas as ações para teclas não padrão, jogar o Nível 0 inteiro, reiniciar o jogo: todas as ações funcionam, os prompts mostram as teclas novas e os remapeamentos persistem. Fase: VS (MVP com padrões fixos, já decidido). |
| Troca de método de entrada | GDD (Input 1, regra 3) | PC | Not Started | Automática pelo último dispositivo usado (Input regra 3); ícones e textos trocam no mesmo quadro (HUD, Edge Cases). **Critério:** HUD critério 9 e Input critério 10. Fase: MVP. |
| Jogo completo só com teclado e mouse | Basic | Todo o jogo | Not Started | Entrada principal. **Critério:** QA completa o Nível 0 e navega todos os menus sem controle. Fase: MVP. |
| Jogo completo só com controle | Standard | Todo o jogo | Not Started | Gameplay com controle já no MVP (Input regra 7). Menus: toda tela com foco navegável desde o primeiro desenho (art bible 7.B). Meta: todas as telas operáveis só com controle até o gate do VS. Debug (56) fica só no teclado (não existe no build final). **Critério:** QA completa o Nível 0 e todas as telas do VS sem tocar teclado nem mouse. Fase: VS (MVP parcial, ver Known Intentional Limitations). |
| Modo de uma mão | Não comprometido | — | Not Started | Auditoria: teclado e mouse exigem as duas mãos (movimento na esquerda, golpes no mouse), como qualquer ação em terceira pessoa; o remapeamento total permite montar um esquema de uma mão no teclado. Controle: slots usam LB + botão de face (acorde de duas mãos), remapeável. Sem modo dedicado. Fase: — (Known Intentional Limitations). |
| Alternativas a segurar ★ | Standard | Todas as entradas de segurar | Not Started | Lista de entradas de segurar: **Correr** (Shift; alternar ★ já existe, `alternar_correr`, Input); **Bloqueio** (segurar Defesa) — sem alternativa decidida, ver Open Questions; **Pegar e equipar** (segurar E/A) — alternativa já existe: pegar com toque e equipar pelo inventário; **Trava** — padrão já é alternar, com opção segurar (Câmera regra 7). **Critério:** com as alternativas ligadas, completar o Nível 0 sem manter nenhum botão apertado por mais de `t_segurar` + 0,1 s, exceto o bloqueio enquanto a pergunta aberta não fecha. Fase: VS. |
| Alternativas a apertos rápidos | Standard | — | Not Started | Não existe entrada de martelar botão no design atual. **Regra:** nenhum sistema futuro pode exigir mais de 3 apertos por segundo sustentados sem alternativa de um aperto. **Critério:** revisão de cada GDD novo de combate (checklist do `/design-review`). |
| Assistência de tempo de defesa ★ | Standard | Parry e buffer do jogador (nunca da IA) | Not Started | Três níveis: **Padrão** (`janela_parry` 10 quadros, `janela_buffer` 10), **Ampliada** (12 e 14) e **Máxima** (14 e 20). Os valores ficam **dentro das faixas seguras já aprovadas** (Defesa 13: janela 6–14 quadros; Frame data 5: buffer 4–20), então nenhuma regra de GDD muda; o que muda é que o valor do jogador vira opção. Só afeta o jogador (o 5 é genérico por ator, a opção é um modificador da ficha do jogador). *Alternativas consideradas:* (a) multiplicador livre 0,5×–3× como sugere o template — rejeitado porque 3× (500 ms) passa muito da faixa segura e transforma o parry em bloqueio sem custo; ampliar além de 14 quadros fica como pergunta aberta ao game-designer; (b) velocidade global do jogo (ex.: 0,8×) — promissora para quem precisa de mais tempo de leitura e de reação ao mesmo tempo, mas mexe na escala de tempo do Bootstrap (F1) e no peso dos golpes; fica em Open Questions. **Critério:** com Ampliada, um golpe aparável que encosta no quadro 12 do parry é aparado e no 13 não; com Máxima, um pedido feito 18 quadros antes da janela de cancelamento é aceito. Fase: VS. |
| Ajuste de toque × segurar ★ | Standard | Todos os gestos de segurar | Not Started | `t_segurar` 0,15–0,5 s, padrão 0,25 (Input F3). Ajuda quem aperta devagar (bloqueio sem querer) ou rápido. **Critério:** Input critério 5 com `t_segurar` 0,5: aperto de 0,4 s gera só `parry`. Fase: VS. |
| Pausa como ferramenta de leitura | Basic | Combate | Not Started | Pausar no meio do telégrafo é permitido de propósito e não é exploit (Bootstrap, Edge Cases): o jogador vê a cena congelada e não age. **Critério:** Bootstrap, critério de pausa no mesmo quadro. Fase: MVP. |
| Mira assistida | N/A no MVP | Combate à distância (Magia 22, VS) | Not Started | Não há combate à distância no MVP; o lock-on (Câmera 2) cumpre o papel de alvo. Quando a Magia de combate (22) tiver projéteis, este item vira obrigatório: força, raio e desaceleração como opções separadas. Fase: VS (revisar ao escrever o GDD 22). |
| Sensibilidade e inversão de câmera ★ | Standard | Câmera | Not Started | Sensibilidade X/Y 0,1–5, inversão X/Y, modo da trava (alternar/segurar), por esquema (Câmera, Tuning Knobs). **Critério:** Câmera critério 1. Fase: VS. |
| Vibração ★ | Standard | Controle | Not Started | `escala_vibracao` 0–1, 0 desliga (Input regra 13). **Critério:** Input critério 12. Fase: VS. |
| Auto-correr / assistências de movimento | Não comprometido | Locomoção | Not Started | Correr alternado cobre a entrada contínua mais comum. Auto-correr (seguir andando sem segurar direção) fica fora: em combate de compromisso, andar sem intenção é risco. Fase: —. |
| Assistências de plataforma | N/A | — | Not Started | O jogo não tem plataforma como sistema. |
| Reposicionamento do HUD | Comprehensive | HUD | Not Started | Fora do escopo (Known Intentional Limitations). |

---

## Cognitive Accessibility

O jogo pede ao jogador, no combate, rastrear ao mesmo tempo: o telégrafo do inimigo (pose + glifo + som), a própria postura, a do alvo e a recarga dos slots. A art bible já reduziu isso pondo os sinais no inimigo (onde o olho já está) e mantendo o HUD mínimo. O conceito ainda promete "a falha ensina" (art bible 7.B: o bestiário registra o golpe que derrubou o jogador).

| Feature | Target Tier | Scope | Status | Implementation Notes |
|---------|-------------|-------|--------|---------------------|
| Opções de dificuldade | Standard (não cumprido integralmente) | Combate | Not Started | **Decisão desta versão:** sem seletor de dificuldade nem controles de dano/agressividade no VS. A parte motora da barreira é coberta pela assistência de tempo de defesa, pela pausa para ler e pelo ajuste de `t_segurar`; a parte de desafio fica no design (sem escalonamento de nível, o jogador escolhe a luta pelo equipamento visível, conceito). Motivo: Challenge é a estética 1 e o desafio ainda não foi calibrado (Nível 0). As decisões pré-brainstorm previram dificuldade "aos poucos"; reavaliar no Alpha. Registrado em Known Intentional Limitations e Open Questions. |
| Pausar em qualquer lugar | Basic | Todos os estados de jogo | Not Started | Pausa aceita em todo o estado Jogando, inclusive no meio de golpe e hit-stop (Bootstrap regra 8). Sem pausa em Carregando (justificado: não há nada a ler, Bootstrap, alternativas descartadas) e na Derrota (não há ação em curso). Cenas e diálogos do VS **devem** ser pausáveis. Menus de jogo pausam (Bootstrap, tensão decidida). Perda de foco pausa por padrão (`pausar_ao_perder_foco`). Controle desconectado pausa (Input regra 12). **Critério:** Bootstrap critério de pausa; teste de pausa em diálogo e cena do VS. Fase: MVP / VS. |
| Persistência dos tutoriais | Standard | Prólogo e tutorial (54) | Not Started | Toda dica dispensada pode ser relida numa entrada "Ajuda" do menu de pausa, organizada por tema (ataque, defesa, postura, coleta). Dicas não somem sozinhas no meio do combate. **Critério:** dispensar todas as dicas do prólogo e achar cada uma em Ajuda em ≤ 3 ações. Fase: VS. |
| Clareza de objetivo | Standard | Missões (46) | Not Started | Objetivo ativo acessível em ≤ 2 apertos (menu de pausa → aba de missões), com texto completo. Sem objetivos que exijam adivinhar o local. **Critério:** de qualquer ponto do VS, o objetivo completo aparece em ≤ 2 apertos. Fase: VS. |
| Indicadores visuais para informação só sonora | Standard | Todo som que pede ação | Not Started | Auditoria na seção Auditory. O único caso hoje é o sinal de combate de inimigo engajado fora da tela, resolvido pelo indicador de borda (VS). Fase: VS. |
| Tempo de leitura | Standard | Avisos, dicas, diálogos | Not Started | Nada com informação que pede ação some em menos de 5 s; o preferido é não sumir sozinho. Itens que somem sozinhos hoje: **avisos do HUD** "Pegou"/"Equipado" (2,5 s, HUD regra 7) — são confirmação, não pedem ação, e a informação continua no inventário (marca `novo`); ★ duração dos avisos exposta dentro da faixa do HUD (1–5 s). **Tela de derrota** (continua sozinha em 2,5 s) — não pede ação no MVP; se no VS mostrar o golpe que derrubou o jogador, a informação também vai para o bestiário. Diálogo **nunca** avança sozinho. **Critério:** lista completa de elementos que somem sozinhos, com duração, revisada a cada gate. Fase: MVP / VS. |
| Registro da causa da derrota | Standard (do conceito) | Derrota / Bestiário (49) | Not Started | "A falha ensina": o golpe que derrubou o jogador fica registrado e consultável depois (art bible 7.B). **Critério:** após morrer para um golpe nomeado, o nome do golpe aparece no registro consultável. Fase: Alpha (bestiário); no VS, pelo menos na tela de derrota. |
| Documentação de carga cognitiva | Comprehensive | Por sistema | Not Started | Não exigido no Basic; a coluna "Cognitive Concerns" da matriz faz o papel mínimo. |
| Assistências de navegação | Standard | Exploração (48) | Not Started | Bússola e marcador do objetivo atual fora de combate (art bible 7.A, HUD contextual); viagem por totens (conceito). O mapa precisa de legenda e de marcador do jogador sempre legível (art bible 7.B). Fase: VS (bússola) / Alpha (mapa e totens). |

---

## Auditory Accessibility

O Áudio (52) trata os sinais como regra de jogo: assinatura única, prioridade máxima, nunca cortados, com ducking dos outros barramentos. Isso é ótimo para quem ouve e cria o risco para quem não ouve: o som é o único canal quando o glifo está fora do quadro.

| Feature | Target Tier | Scope | Status | Implementation Notes |
|---------|-------------|-------|--------|---------------------|
| Legendas de toda fala | Basic | Toda fala com voz | Not Started | Ver Visual. 100% de cobertura, inclusive falas distantes. Fase: VS. |
| Volumes independentes ★ | Basic | Barramentos Master, Sinais, Impacto, Ações, Ambiente, Música, UI | Not Started | Um controle por barramento (Áudio regra 3), 0–100%, padrões do Áudio (Sinais 100, Impacto 90, Ações 80, Ambiente 60, UI 70; Master 100). Disponíveis nas Configurações e no menu de pausa. *Nota:* o barramento Sinais pode ir a 0 por escolha do jogador; nesse caso o indicador de sinal fora da tela continua funcionando. Falas com voz (raras: gritos de chefe, Nêmesis, narração) usam o barramento Ações até existir um barramento Voz; proposta registrada para o Áudio 52. **Critério:** cada controle muda só o seu barramento (Áudio F1) e persiste ao reiniciar. Fase: VS. |
| Indicador de sinal fora da tela ★ | Comprehensive (acima do baseline) | Sinais de combate de inimigos engajados fora do quadro | Not Started | Na borda da tela, na direção do inimigo, aparece a **forma** do sinal (triângulo, anel de 4 pontas ou losango) com uma seta, durante a janela do sinal. Usa a mesma predefinição de cor do glifo. Só para inimigos engajados com o jogador e dentro do raio de lock-on (mesma regra do glifo, VFX regra 7). **Padrão: ligado.** *Alternativas consideradas:* (a) desligado por padrão, oferecido na primeira abertura — mais fiel ao HUD mínimo, mas deixa informação crítica só por áudio para quem não sabe que precisa da opção; (b) legenda em texto "[golpe imbloqueável atrás]" — rejeitada por exigir leitura no meio da luta. Dono do desenho: HUD (50) ou VFX (10), a decidir (Open Questions). **Critério:** com o som desligado, um inimigo engajado atrás do jogador que inicia um imbloqueável gera o indicador com a forma certa no mesmo passo do sinal (mesmo evento do Frame data 5 que dispara som e VFX). Fase: VS. |
| Áudio mono ★ | Comprehensive (acima do baseline) | Saída global | Not Started | Junta os canais sem dobrar o volume. **(API a verificar: modo de alto-falante mono nas configurações de áudio da Unity 6.7, ou mixagem no barramento Master.)** **Critério:** com mono ligado, um sinal tocado à esquerda sai igual nos dois lados, com volume percebido igual ao estéreo (medição de pico ±1 dB). Fase: VS. |
| Representação visual de áudio direcional | Comprehensive (parcial) | Ameaças fora da tela | Not Started | Parcial: só os sinais de combate (indicador acima). Passos e aproximação de inimigos não ganham indicador. Fase: VS. |
| Compatibilidade com aparelho auditivo | Standard | Assinaturas dos sinais | Not Started | As três assinaturas sonoras dos sinais precisam ter energia relevante abaixo de 4 kHz (o audio-director descreve os sinais como "agudos e limpos", Áudio, lentes). **Critério:** análise espectral de cada assinatura mostra componente principal ou forte abaixo de 4 kHz; com filtro passa-baixa em 4 kHz, um ouvinte de teste ainda distingue os três. Fase: VS (quando as assinaturas finais existirem). |

### Gameplay-Critical SFX Audit

| Sound Effect | What It Communicates | Visual Backup | Caption Required | Status |
|-------------|---------------------|--------------|-----------------|--------|
| Assinatura do imbloqueável | Golpe sem parry nem bloqueio: esquivar | Glifo triângulo/estrela + pose, **só se no quadro** | Opcional (VS): indicador de borda com a forma | Not Started |
| Assinatura da janela de parry | Momento de aparar | Anel de 4 pontas na arma, só se no quadro | Opcional (VS): indicador de borda | Not Started |
| Assinatura do ponto fraco | Ponto fraco exposto | Losango no osso, só se no quadro | Opcional (VS): indicador de borda | Not Started |
| Impacto de golpe recebido | Levei dano | Barra de vida + barra de perda; reação do corpo; hit-stop | Não | Resolvido no design |
| Aviso sutil de postura baixa (opcional, HUD) | Guarda quase quebrando | Piscar/contorno da barra de postura | Não | Resolvido no design |
| Quebra de postura (do jogador ou do inimigo) | Guarda quebrou / inimigo aberto | Pose de quebra; barra vazia com contorno de alerta; losango no inimigo | Não | Resolvido no design |
| Gongo de entrada do chefe | Luta de chefe começou | Barra do chefe com nome entra no topo | Não | Resolvido no design |
| Clique de slot pronto | Técnica disponível | Pulso único do ícone + preenchimento completo | Não | Resolvido no design |
| Som de item pego | Item entrou no inventário | Aviso "Pegou" no HUD; marca `novo` | Não | Resolvido no design |
| Passos / grito de inimigo que se aproxima por trás | Ameaça chegando | Nenhum fora do quadro | Não no Basic (o golpe que vier terá sinal, se for perigoso) | Known Intentional Limitations |
| Som de parry bem-sucedido | Aparei | Anel que se expande (flash de parry, Defesa 13), atacante cambaleia | Não | Resolvido no design |

---

## Platform Accessibility API Integration

| Platform | API / Standard | Features Planned | Status | Notes |
|----------|---------------|-----------------|--------|-------|
| Steam (PC) | Steam Input | Remapeamento de controle no nível do sistema funciona por cima do jogo | Not Started | O remapeamento dentro do jogo continua obrigatório (teclado e mouse não passam pelo Steam Input). Verificar se o Steam Input e o rebinding do Input System convivem sem duplicar ícones de botão **(a verificar)**. |
| PC (leitor de tela) | Windows Narrator / NVDA | Nenhum no Basic | N/A | Fora do escopo. A referência de engine registra "desktop screen reader support" no Unity 6.3 LTS; como isso se liga ao UI Toolkit de runtime no 6.7 **não está verificado**. Mitigação barata: todo controle de UI tem nome acessível legível (o rótulo visível) desde o primeiro desenho, para não fechar a porta. |
| Xbox / PlayStation / iOS / Android | — | — | N/A | Sem lançamento nessas plataformas. |

---

## Per-Feature Accessibility Matrix

| System | Visual Concerns | Motor Concerns | Cognitive Concerns | Auditory Concerns | Addressed | Notes |
|--------|----------------|---------------|-------------------|------------------|-----------|-------|
| Input (1) | Prompts com ícone do esquema ativo | Segurar para bloquear; acorde LB+face no controle | — | — | Partial | Remapeamento, `t_segurar` e correr alternado decididos; alternativa ao bloqueio em aberto |
| Câmera e lock-on (2) | Tremor e FOV causam enjoo | Trava por segurar | Troca de alvo previsível | — | Yes | Tremor 0–100%, FOV 45–75°, trava alternar por padrão |
| Frame data (5) / Defesa (13) | — | Janela de parry de 167 ms; buffer | Ler telégrafo e escolher resposta em ~0,5 s | — | Partial | Assistência de tempo de defesa (VS); pausa para ler |
| VFX (10) | Sinais por cor e flash; bloom; sangue | — | Glifos de vários inimigos competem | — | Partial | Forma obrigatória, escala, contorno, predefinições; pulso do ponto fraco ≤ 3/s (2026-12-24) |
| Ataque (12) | — | Combos por tempo (com buffer) | Sequência fraco/forte | — | Yes | Sem martelar; buffer de 10 quadros |
| Dano (15) / Impacto (18) | Hit-stop e tremor | — | — | Impacto como confirmação | Yes | Tremor ajustável; números opcionais |
| Postura (16) | Piscar da barra | — | Rastrear a própria postura e a do alvo | Aviso sutil opcional | Yes | Piscar ≤ 2 Hz + contorno; redução de flashes |
| IA (20) / Chefes (21) | Telégrafos legíveis | Fases com janelas | Padrões de chefe | Sinais fora da tela | Partial | Indicador de borda (VS); geometria âmbar a ≤ 40% nas janelas (art bible 4.2) |
| Inventário (35) / Equipamento (36) | Marca de novo, equipado e raridade | Segurar E para pegar e equipar | Comparar atributos | — | Partial | Reforços não cromáticos definidos acima; pegar com toque + equipar no menu |
| Loot (37) | Prompt de coleta | Segurar para equipar | — | Som de pegar | Yes | Prompt com texto + ícone da tecla atual |
| HUD (50) | Tamanho, contraste, escala | Nenhum (sem botões no HUD) | HUD mínimo | — | Yes | Regras 1, 11; F2; texto ≥ 100% |
| Áudio (52) | — | — | — | Sinais só por som fora da tela; volumes | Partial | Volumes por barramento, mono, indicador de borda (VS) |
| Bootstrap (59) | Fades de transição | — | Pausa, derrota automática | — | Yes | Pausa em todo Jogando; derrota em Open Questions |
| Debug (56) | — | — | — | — | N/A | Não existe no build final |
| Diálogo (47, VS) | Tamanho e contraste do texto | Avanço só por aperto | Leitura longa | Fala com voz | Not Started | Caixa de diálogo = legenda; nunca avança sozinha |
| Prólogo e tutorial (54, VS) | Dicas legíveis | — | Dicas vistas uma vez | — | Not Started | Ajuda no menu de pausa |
| Configurações (53, VS) | Menus legíveis | Navegação por controle | Muitas opções | — | Not Started | Primeira abertura oferece as opções principais |
| Menus (51) / Menu principal (55), VS | Texto, foco visível | Foco navegável | Hierarquia | Sons de UI | Not Started | `design/ux/interaction-patterns.md` |
| Magia de combate (22, VS) | Cores e formas dos elementos | Mira à distância | Combinações | — | Not Started | Mira assistida obrigatória se houver projéteis |
| Exploração e mapa (48, Alpha) | Hachura × cor | — | Objetivo e navegação | — | Not Started | Legenda do mapa e marcador do jogador |

---

## Accessibility Test Plan

| Feature | Test Method | Test Cases | Pass Criteria | Responsible | Status |
|---------|------------|------------|--------------|-------------|--------|
| Tamanho de texto | Medição em captura | HUD e cada tela em 720p, 1080p, 1440p; escalas mínima e máxima | HUD ≥ 16/24/32 px; texto corrido ≥ 20 px em 1080p a 100%; nada cortado a 150% | ux-designer | Not Started |
| Contraste | Analisador de contraste nas capturas | Todo par texto/fundo; HUD na arena clara e escura; diálogo | Corpo ≥ 4,5:1; título ≥ 3:1; diálogo ≥ 7:1 com placa padrão; barras ≥ 3:1 na fronteira preenchido/vazio | ux-designer | Not Started |
| Sinais por forma | Simulação protan, deutan, tritan e escala de cinza nas capturas de combate | Os três sinais, isolados e juntos, com bloom | Os três distinguíveis só pela forma em todas as simulações (art bible 4.7) | art-director + ux-designer | Not Started |
| Predefinições de cor | Simulação da condição de cada predefinição | Capturas de combate com cada predefinição | Distinguíveis por forma e cor; nenhuma cor nas faixas 4.5 | art-director | Not Started |
| Flashes | Análise quadro a quadro / ferramenta de flash | Luta completa do Nível 0, com e sem redução de flashes | ≤ 3 flashes/s sempre; com redução, nenhum acima do limiar | technical-artist + qa-tester | Not Started |
| Remapeamento | Manual | Todas as ações em teclas não padrão; tentativa de conflito; reinício | Tudo funciona; conflito avisado; persiste; prompts atualizados | qa-tester | Not Started |
| Só controle / só teclado | Manual | Nível 0 e todas as telas do VS | Completável sem o outro dispositivo; foco sempre visível | qa-tester | Not Started |
| Alternativas a segurar | Manual | Correr alternado, trava alternada, pegar com toque | Nível 0 completável sem segurar além de `t_segurar` + 0,1 s (exceto bloqueio, em aberto) | qa-tester | Not Started |
| Assistência de tempo de defesa | Automático (PlayMode) + manual | Contato no quadro 12/13 (Ampliada) e 14/15 (Máxima) | Aparado dentro do limite e não aparado fora; IA não afetada | gameplay-programmer + qa-tester | Not Started |
| Movimento reduzido | Manual com vídeo | Menus, HUD, tremor | Tremor 0; sem deslize nem escala animada na UI | ux-designer | Not Started |
| Indicador de sinal fora da tela | Automático + manual sem som | Inimigo engajado atrás iniciando cada sinal | Indicador com a forma certa no mesmo passo do sinal | qa-tester | Not Started |
| Volumes e mono | Manual com medição | Cada barramento; sinal à esquerda com mono | Controle isolado por barramento; mono igual nos dois lados | qa-tester | Not Started |
| Pausa | Automático | Pausa em golpe, hit-stop, diálogo, cena | Congela no mesmo quadro; nenhum input fantasma ao voltar | qa-tester | Not Started |
| Teste com jogadores daltônicos | Teste de usuário (informal, voluntários) | Nível 0 com e sem predefinição | Nenhuma pergunta sobre "qual sinal era esse" | producer | Not Started |

---

## Known Intentional Limitations

| Feature | Tier Required | Why Not Included | Risk / Impact | Mitigation |
|---------|--------------|-----------------|--------------|------------|
| Seletor de dificuldade e controles de dano/agressividade | Standard (linha do template) | Challenge é a estética 1 e o desafio ainda não foi calibrado no Nível 0; decidir dificuldade antes disso seria chute | Jogadores com limitações cognitivas ou motoras maiores podem não passar de chefes | Assistência de tempo de defesa, `t_segurar`, pausa para ler, lutas opcionais (conceito); reavaliar no Alpha (Open Questions) |
| Leitor de tela nos menus | Comprehensive | Integração do UI Toolkit de runtime com leitor de tela no 6.7 não verificada; custo de arquitetura | Jogadores cegos ou com baixa visão grave não navegam menus | Nomes acessíveis em todos os controles desde já; menus com texto grande e alto contraste |
| Reposicionamento livre do HUD | Comprehensive | O HUD tem posições fixas por regra (HUD 50) e a leitura depende disso | Quem tem campo visual reduzido não pode aproximar as barras do centro | Escala de UI 0,8–1,5; os sinais ficam no inimigo, no centro da atenção |
| Alto contraste completo | Comprehensive | Escopo | Baixa visão em cenas escuras | Paleta de UI já ≥ 4,5:1; placa de diálogo opaca; contorno extra nos glifos |
| Personalização total de legenda (fonte, cor, posição) | Comprehensive | Escopo; fontes ainda não escolhidas (art bible 7.A) | Dislexia e baixa visão com necessidades específicas | Escala de texto 100–150%, opacidade da placa, fonte sem serifa humanista no corpo |
| Escala de texto até 200% | WCAG 1.4.4 | A art bible fixa 150% como teto e o HUD foi desenhado para isso | Baixa visão moderada | Escala de UI e de glifos; reavaliar após o VS |
| Modo de uma mão | Não exigido no Basic | Ação em terceira pessoa com câmera livre pede duas mãos no esquema padrão | Jogadores com uma mão funcional | Remapeamento total permite esquemas próprios; trava alternada reduz uso da câmera |
| Indicador para passos e aproximação fora da tela | Comprehensive | Só os sinais pedem ação imediata; mais indicadores poluem o HUD mínimo | Surdos percebem ameaças de trás mais tarde | O golpe perigoso tem sinal e indicador; câmera de trava enquadra o alvo |
| Controle completo em todos os menus no MVP | Standard | Gamepad parcial na primeira fase (`/setup-engine`) | Quem só usa controle depende do teclado em telas do MVP | Gameplay completo com controle desde o MVP; telas com foco navegável desde o desenho; completo no gate do VS |
| Alternativa tátil a todo áudio | Exemplary | Escopo | Surdos sem retorno tátil para sinais | Indicador visual de borda cobre os sinais |

---

## Audit History

| Date | Auditor | Type | Scope | Findings Summary | Status |
|------|---------|------|-------|-----------------|--------|
| 2026-12-24 | ux-designer (autoria delegada) | Revisão de documentos | GDDs aprovados do MVP e art bible contra o nível Standard | 33 menções a acessibilidade consolidadas; 4 conflitos/lacunas: pulso do ponto fraco a 4 Hz (VFX) × limite de 3/s (art bible); escala de texto 80% (art bible) × piso de 100% no HUD; sem alternativa ao segurar para bloquear; sem `design/player-journey.md`. **Situação em 2026-12-24:** pulso resolvido (padrão 0,35 s); escala de texto resolvida (100–150%); contraste das barras resolvido (≥ 3:1, trilhos #A89F8C e #1C1E22); segurar para bloquear continua aberto; player-journey em escrita (`design/player-journey.md`). | Open (1 item) |

---

## External Resources

| Resource | URL | Relevance |
|----------|-----|-----------|
| WCAG 2.1 | https://www.w3.org/TR/WCAG21/ | Contraste, tamanho de texto |
| Game Accessibility Guidelines | https://gameaccessibilityguidelines.com | Checklist por categoria e custo |
| AbleGamers Player Panel | https://ablegamers.org/player-panel/ | Teste com jogadores com deficiência |
| Xbox Accessibility Guidelines (XAG) | https://docs.microsoft.com/gaming/accessibility/guidelines | Boa prática de referência |
| Coblis (simulador de daltonismo) | https://www.color-blindness.com/coblis-color-blindness-simulator/ | Simulação nas capturas |
| Accessible Games Database | https://accessible.games | Exemplos de decisões |
| Prévia da paleta do projeto | `design/art/palette-preview.html` | Simulação de daltonismo e escala de cinza da paleta da art bible |

---

## Open Questions

| Question | Owner | Deadline | Resolution |
|----------|-------|----------|-----------|
| **Conflito:** o pulso do ponto fraco tem período padrão de 0,25 s (4 Hz) e faixa 0,15–0,5 s (VFX 10), acima do limite de 3 flashes/s da art bible (7.B, 7.C) se a variação de luminância passar do limiar de flash. Proposta: período mínimo 0,34 s (padrão 0,35 s) **ou** amplitude de luminância abaixo do limiar; com redução de flashes, brilho estável. | art-director + technical-artist (dono do VFX 10) | — | Resolved (2026-12-24: padrão 0,35 s, faixa 0,34–0,6 s no VFX 10) |
| **Atualizar a art bible 7.B:** trocar "escala de texto de 80% a 150%" por "100% a 150%; texto do HUD nunca abaixo de 100% (a escala de UI abaixo de 1,0 encolhe só ícones e espaços, HUD F2)". | art-director | — | Resolved (2026-12-24) |
| Alternativa ao **segurar para bloquear** (Defesa: aperto = parry, segurar = bloqueio). Opções: (a) "guarda alternada": o aperto ainda emite `parry`, a guarda entra sozinha após `t_segurar` e um segundo aperto a encerra; (b) separar parry e bloqueio em dois botões (a tabela gesto → pedido em dados já permite, Input, Game Feel); (c) aceitar a limitação. Exige mudança no Input (1) e na Defesa (13). | game-designer + ux-designer | Antes do GDD das Configurações (53) | Unresolved |
| A assistência de tempo de defesa pode passar de 14 quadros (teto da faixa segura da Defesa 13) num nível opcional? E a opção de velocidade global do jogo (ex.: 0,8×) cabe na escala de tempo do Bootstrap (F1) sem quebrar o peso do golpe? | game-designer | Playtest do Nível 0 | Unresolved |
| Confirmar que expor `janela_parry` e `janela_buffer` do jogador como opção (dentro das faixas aprovadas) não fere o Pilar 2. | game-designer + creative-director | Antes do GDD 53 | Unresolved |
| Valores exatos (hex) das predefinições de cor por sinal para protan, deutan e tritan, fora das faixas das famílias (VFX 10, Open Questions; art bible 4.7). | art-director + ux-designer | Pre-Production | Unresolved |
| Dono do desenho do **indicador de sinal fora da tela**: HUD (50, camada 2D) ou VFX (10, que já recebe o evento do sinal)? E o padrão ligado é aceito pela direção de arte (HUD mínimo)? | ux-designer + art-director + lead-programmer | Antes do `/ux-design hud` | Proposto: HUD desenha (hud.md E11), ouvindo o mesmo evento de sinal da `IPresentationQueue` (ADR-006); falta confirmação do lead-programmer e do art-director. Opcional no Basic. |
| Tela de derrota: oferecer ★ "continuar só ao apertar" (desliga o automático de 2,5 s, Bootstrap regra 14) quando a tela mostrar o golpe que derrubou o jogador (VS)? A meta de retentativa de 5 s valeria só para o padrão. | game-designer (dono do Bootstrap 59 / Morte e retorno 26) | GDD 26 (VS) | Unresolved |
| Expor ★ a duração dos avisos do HUD (1–5 s, hoje fixa em 2,5 s, HUD Tuning Knobs). | ux-designer | `/ux-design hud` | Unresolved (recomendado) |
| Seletor de dificuldade ou modos de assistência no Alpha, depois da calibração do desafio. | creative-director + game-designer | Gate do Alpha | Unresolved |
| Todas as telas operáveis só com controle no gate do VS: confirmar com o producer (o `/setup-engine` decidiu gamepad parcial na primeira fase). | producer | Gate de Pre-Production | Unresolved |
| Leitor de tela: o suporte de leitor de tela de desktop citado no Unity 6.3 LTS funciona com UI Toolkit de runtime no 6.7? (verificar na documentação do 6.7). | ux-designer + engine-programmer | Antes do ADR-013 (HUD em UI Toolkit) | Unresolved |
| Áudio mono: qual o caminho no 6.7 (modo de alto-falante mono ou mixagem no Master)? | audio-director + engine-programmer | Antes do GDD 53 | Unresolved |
| Steam Input e o rebinding do Input System convivem (ícones, duplicação de bindings)? Entra no ADR-015 (Input e remapeamento). | engine-programmer | ADR-015 | Unresolved |
| **Lacuna:** não existe `design/player-journey.md`. Os momentos de primeira abertura (aviso de fotossensibilidade, oferta das opções principais) e o tutorial dependem dele. Autorar a partir de `.claude/docs/templates/player-journey.md`. | ux-designer + game-designer | Pre-Production | Em escrita (`design/player-journey.md`) |
| Barramento **Voz** no Áudio (52): falas com voz (gritos de chefe, Nêmesis, narração) usam o barramento Ações até lá. Criar um barramento Voz com controle próprio de volume? | audio-director | GDD 52 / Configurações (53) | Unresolved (proposta registrada) |
