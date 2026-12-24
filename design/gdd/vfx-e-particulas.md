# VFX e partículas

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): leitura justa dos telégrafos; art bible 4.2 e 4.7 (sinais de combate)
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (aplicado por Igris na própria sessão; Pilar 2 cumprido por regras: sinal nunca cortado nem atrasado, tamanho mínimo, forma como canal principal, cores reservadas validadas no build)

## Summary

O VFX desenha os efeitos do jogo a partir de pedidos dos outros sistemas (eventos de quadro, acertos, janelas), dentro de um orçamento de 1,5 ms por quadro, com pool e redução por distância. Sua parte com regra de jogo são os três sinais de combate da art bible (imbloqueável, parry e ponto fraco), que nunca são cortados, aparecem no quadro exato da janela, têm tamanho mínimo na tela e se distinguem só pela forma. Também valida no build que nenhum outro efeito use as cores reservadas, servindo a leitura justa do Pilar 2.

> **Quick reference** — Layer: `Foundation` · Priority: `MVP` · Key deps: `Bootstrap (59); Banco de dados (6); Controlador de animação (4)`

## Overview

O VFX e partículas é o sistema que desenha os efeitos visuais do jogo: faíscas de impacto, rastro da lâmina, poeira do passo, sangue, chamas e, acima de tudo, os **sinais de combate**. Ele não decide quando nada acontece. Outros sistemas pedem "toque o efeito `vfx.impacto.metal` neste osso" ou "mostre o sinal de parry na arma deste inimigo durante esta janela", e o VFX escolhe como desenhar dentro de um orçamento de desempenho. Os pedidos vêm dos eventos de quadro do Controlador de animação (4), dos acertos do Dano (15) e do Impacto (18) e das janelas do Frame data (5). Todo efeito é uma definição `vfx` do Banco de dados (6), com prioridade, custo e canal semântico declarados.

Os **sinais de combate** são a parte com regras de jogo, e eles vêm prontos da art bible (Seções 3.4, 4.2 e 4.7):
- **vermelho-perigo** com triângulo ou estrela para o golpe imbloqueável;
- **branco-frio** com anel de 4 pontas para a janela de parry;
- **amarelo-quente** com losango para o ponto fraco.

Cada sinal tem forma, movimento e som próprios, e a forma sozinha precisa comunicar o sinal, mesmo em escala de cinza ou para daltônicos. O VFX garante quatro coisas: que um sinal nunca seja cortado pelo orçamento, que apareça no quadro em que a janela começa, que tenha tamanho mínimo legível na tela e que nenhum outro efeito do jogo use as cores reservadas a ele.

Sem esse sistema, o combate perde metade da leitura (o telégrafo vira só pose, sem confirmação) e o golpe perde metade do peso (impacto sem faísca, corte sem rastro). A escolha da tecnologia (VFX Graph, Particle System ou os dois) → ADR.

## Player Fantasy

**Direta: o perigo fala uma língua que eu aprendo uma vez e leio sempre.**

O momento-âncora é o chefe da arena no meio da luta. O machado sobe e um triângulo vermelho pisca uma vez sobre a cabeça dele, com um som seco próprio. O jogador não precisa pensar: aquele golpe não se bloqueia, ele esquiva. No golpe seguinte, um anel branco de quatro pontas brilha na lâmina por um instante, e o jogador aperta parry no tempo certo. Ele leu os dois sinais pela **forma**, não pela cor, e por isso leria igual se fosse daltônico. Isso cumpre o **Pilar 2 (Golpe com peso)**: "O inimigo também se compromete e telegrafa (leitura justa)". Cumpre também o princípio B da art bible: "A silhueta conta a força, e o telégrafo se lê no corpo".

O segundo momento é o próprio golpe. A lâmina do jogador corta com um rastro curto que segue o arco exato do clipe e explode em faíscas no metal do escudo inimigo, no quadro do contato, com o hit-stop congelando as faíscas junto com os dois corpos. O peso do golpe não é só animação: é a confirmação visual de que o golpe **chegou**.

O que essa fantasia exige do resto do design: sinais que nunca são cortados nem atrasados (Core Rules 6 e 7), tamanho mínimo na tela (F4), validação das cores reservadas (regra 10) e efeitos presos ao ator que respeitam o hit-stop local (regra 4).

*Alternativas consideradas e descartadas:* "efeitos espetaculares por toda parte" (explosões grandes a cada golpe) foi descartada porque polui a tela e apaga os sinais. A art bible manda o maior contraste do quadro para as formas-herói (3.5). "Sinais só pela pose, sem VFX" (puristas de soulslike) foi descartada porque a art bible já decidiu o reforço obrigatório por forma, movimento e som (4.7).

## Detailed Design

### Core Rules

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Visual effects da tabela de roteamento:
- *game-designer:* os sinais de combate são regra de jogo, não enfeite. Se o orçamento cortar um sinal, a luta fica injusta. Eles ficam numa classe de prioridade que nunca é descartada.
- *art-director:* as cores reservadas (4.2) e a regra da zona do parry valem para **todo** efeito, inclusive os de ambiente e os de elementos. A faixa quente (vermelho, fogo, âmbar, amarelo) só se separa por comportamento, forma e suporte. O efeito de impacto não pode ter o maior contraste do quadro quando houver um sinal ativo (3.5, hierarquia das formas-herói).
- *technical-artist:* orçamento fixo por quadro, pool de efeitos (sem criar e destruir em luta), densidade por distância e um teto de partículas. A RTX 4050 Laptop tem margem, mas o bloom dos emissivos custa caro e as transparências sobrepostas são o maior risco de queda de quadros.
- *systems-designer:* um único caminho de pedido para todo efeito (ID + âncora + duração), com dono claro de cada pedido. Os sinais são pedidos com início e fim explícitos (janela), não "toque e esqueça".
- *Tensão decidida (delegada a Igris):* **quem desenha o glifo do sinal é o VFX, no mundo, preso ao osso do inimigo**, e não o HUD. Assim ele congela no hit-stop, acompanha o corpo e respeita a escala de tamanho mínimo na tela. O HUD (50) fica com o indicador de trava e as barras. A art bible lista os glifos na gramática de UI (3.4) porque a **forma** é a mesma linguagem, não porque a camada de desenho seja a mesma.

**Regras:**

1. **Efeito por ID.** Todo efeito é uma definição `vfx` do Banco de dados (6) com: referência ao asset visual, `classe` (prioridade), `custo` estimado, `canal_semantico` (nenhum, imbloqueável, parry, ponto fraco, poder, elemento.X, sangue), `duracao` (ou contínuo), `preso_ao_ator` (sim ou não) e `cores_emissivas` declaradas.
2. **Pedido.** Qualquer sistema autorizado pede um efeito com: ID, **âncora** (osso de um ator, posição no mundo ou superfície atingida com a normal) e, para efeitos contínuos, um identificador para encerrar depois. Os pedidos chegam por três caminhos: eventos de quadro do 4 (rastro, poeira, conjuração), eventos de acerto do 15 e do 18 (faísca, sangue) e janelas do 5 (sinais).
3. **Classes de prioridade**, da maior para a menor: **Sinal** (sinais de combate) > **Impacto** (faísca, sangue, quebra de postura) > **Ação** (rastro, conjuração, poeira de passo) > **Elemento e mundo** (chamas, brasas, poeira de ambiente) > **Decorativo**.
4. **Tempo.** Efeitos presos a um ator avançam com a **velocidade efetiva desse ator** (tempo de jogo × velocidade local, do 4). Assim, no hit-stop local, as faíscas e o rastro congelam junto com os corpos. Efeitos soltos no mundo avançam com o tempo de jogo. Na pausa, tudo congela (tempo de jogo 0, Bootstrap 59).
5. **Sinal com janela.** Um sinal de combate é pedido pelo Frame data (5) com **início e fim** (a janela da definição da ação ou do ponto fraco do 21). O sinal aparece no quadro do início e some no quadro do fim. Comportamento obrigatório por tipo (art bible 4.2 e 4.7):
   - **Imbloqueável:** triângulo ou estrela vermelha acima do inimigo, no ponto `sinal_topo` do ator, com **um flash único** com bloom no início do telégrafo. Depois fica um contorno discreto até o fim da janela.
   - **Parry:** anel fino com 4 pontas, branco-frio, **brilho instantâneo** na arma do inimigo (osso `arma`), durando a janela de parry inteira.
   - **Ponto fraco:** losango ou mira amarelo-quente no osso do ponto fraco, **pulso rápido** (período `periodo_pulso_fraco`) enquanto a janela durar.
6. **Sinal nunca é cortado.** A classe Sinal não entra na disputa de orçamento (F2), não sofre redução por distância (F3) e não tem limite de quantidade. O som de assinatura de cada sinal é do Áudio (52), disparado pelo mesmo evento do 5.
7. **Sinal legível.** O glifo tem um **tamanho mínimo na tela** (F4) e a escala de acessibilidade multiplica esse tamanho. Ele é desenhado **por cima** da geometria (sem oclusão) enquanto o inimigo estiver engajado com o jogador e dentro do raio de lock-on (10–40 m, padrão 20 m, medido do jogador ao alvo pela Câmera 2). O perigo nunca fica escondido atrás de uma coluna fina.
8. **Orçamento.** O VFX mantém o custo total por quadro abaixo de `teto_vfx` e o número de partículas vivas abaixo de `teto_particulas`. Quando um pedido novo estoura o orçamento, descarta-se primeiro o efeito vivo da menor classe e, na mesma classe, o mais antigo (F2). Se o pedido novo for da menor classe presente, ele mesmo não nasce.
9. **Distância.** Efeitos das classes Ação, Elemento e Decorativo reduzem a densidade com a distância da câmera e não nascem além de `d_corte` (F3). Impacto reduz, mas sempre nasce até `raio_lockon`. Sinal e o brilho de **Poder** (fontes âmbar no horizonte, art bible 1.2 A) não reduzem.
10. **Cores reservadas validadas.** Na validação do Banco de dados (6), as `cores_emissivas` de cada definição `vfx` são checadas contra as faixas da art bible (4.2). Só efeitos do canal correspondente podem usar vermelho-perigo, branco-frio ou amarelo-quente. **Nenhum** efeito pode ter emissão com S < 45% e V > 80% fora do canal parry (regra da zona do parry). O âmbar só pode ter pulso de período ≥ 2 s. Violação = erro de validação, build bloqueado.
11. **Hierarquia com sinal ativo.** Enquanto houver um sinal de combate na tela, os efeitos de Impacto e Ação próximos (até `raio_atenuacao` do inimigo sinalizado) têm o brilho emissivo reduzido para `fator_atenuacao`, para o sinal manter o maior contraste local (art bible 3.5).
12. **Acessibilidade.** As Configurações (53, VS) oferecem: escala de tamanho dos glifos, contorno extra nos glifos e **predefinições de cor por sinal** (protan, deutan, tritan). A cor alternativa nunca substitui a forma e nunca cai nas faixas das famílias de criatura (art bible 4.5 e 4.7). No MVP, a escala de tamanho fica no asset de configuração.
13. **Pool.** Todo efeito sai de um pool pré-aquecido ao carregar a cena. Nada é criado ou destruído durante a luta.
14. **Fim de cena.** Ao sair de uma cena (Carregando), todos os efeitos são devolvidos ao pool. Efeitos contínuos sem dono vivo (o dono foi destruído) são encerrados no quadro seguinte.

### States and Transitions

Por efeito:

| Estado | Entra quando | Sai para | Gatilho |
|---|---|---|---|
| **No pool** | Pré-aquecimento da cena, ou devolução | Tocando | Pedido aceito pelo orçamento |
| **Tocando** | Pedido aceito | Terminando | Duração acabou, pedido de fim (contínuo), fim da janela (sinal) |
| | | No pool | Descartado pelo orçamento (F2), fim de cena, dono destruído |
| **Congelado** (modificador) | Velocidade do dono ou tempo de jogo = 0 | Tocando | Velocidade > 0 |
| **Terminando** | Fim pedido | No pool | Partículas restantes morreram, ou `t_max_terminando` |

Sinais não passam por Terminando: somem no quadro do fim da janela visual (respeitando o mínimo de tela em Edge Cases), porque "o sinal ainda visível depois da janela" ensinaria o tempo errado.

### Interactions with Other Systems

| Sistema | O que entra no VFX | O que sai do VFX | Dono da interface |
|---|---|---|---|
| Bootstrap (59) | Tempo de jogo, pausa, fim de cena | — | 59 |
| Banco de dados (6) | Definições `vfx`; validação das cores reservadas | — | 6 (regras e validação); 10 (campos de `vfx` e faixas) |
| Controlador de animação (4) | Eventos de quadro com ID de efeito e osso; velocidade efetiva do ator | — | 4 emite; 10 toca |
| Frame data (5) | Pedidos de sinal com início e fim | — | 5 decide a janela; 10 desenha |
| Dano (15), Impacto (18) | Eventos de acerto com superfície, normal e material | — | 15/18 emitem; 10 escolhe o efeito pelo material |
| Chefes (21) | Ponto fraco: osso e janela (via 5) | — | 21 define; 5 pede; 10 desenha |
| Câmera (2) | Posição da câmera (distância, F3); raio de lock-on (regra 7) | — | 2 |
| IA (20) | "Engajado com o jogador" (regra 7) | — | 20 |
| Áudio (52) | — (o som de cada sinal vem do mesmo evento do 5) | — | 52 |
| Iluminação por zona (11, VS), Placar de cor (44, VS) | — | Efeitos de mundo da libertação | 11/44 pedem |
| Configurações (53, VS) | Escala de glifo, contorno, predefinição de cor | — | 53 guarda; 10 aplica |
| Debug (56) | Pedido de mostrar o orçamento e os efeitos descartados | Contadores | 10 |

## Formulas

### F1. Orçamento por quadro

The custo_vfx formula is defined as:

`custo_vfx = Σ custo(e) ≤ teto_vfx` inclui sinais, efeitos tocando, congelados e terminando. Para cada instância reservar seu pico de partículas até a devolução ao pool. A soma das reservas limita `particulas_vivas ≤ teto_particulas`.

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| custo(e) | float (ms) | 0.005–0.5 | data file (definição `vfx`, medido no Profiler) | Custo médio de CPU + GPU do efeito, incluindo transparência e bloom |
| teto_vfx | float (ms) | 1.5 | data file | Fatia do VFX nos 16.7 ms do quadro a 60 fps |
| particulas_vivas | int | 0–∞ | calculated | Soma das partículas de todos os efeitos |
| teto_particulas | int | 20 000 | data file | Teto de partículas vivas |

**Output Range:** MVP, pico de luta com o chefe ≈ 1 sinal (0.05) + 3 impactos (3 × 0.08) + 2 rastros (2 × 0.04) + poeira de ambiente (0.2) ≈ **0.57 ms**. Por que 1.5 ms: deixa folga para animação (2.0 ms, GDD do 4), física, IA e renderização dentro de 16.7 ms.
**Example:** luta em grupo do Vertical Slice com 6 impactos, 6 rastros, 2 sinais e fogo de ambiente → 0.48 + 0.24 + 0.1 + 0.4 = **1.22 ms** ≤ 1.5.

### F2. Descarte por orçamento

Reservar dentro dos dois tetos o pico simultâneo dos sinais de cada encontro (incluindo duração visual mínima). Validar no build e rejeitar combinações acima do teto. Sinais usam só a reserva e nunca são expulsos. Para os demais, simular a entrada contra o saldo dos dois tetos. Selecionar apenas instâncias de classe inferior, da menor classe e mais antiga primeiro. Se couber, limpar imediatamente as partículas das selecionadas e devolver ao pool antes da entrada. Se não couber, recusar sem alterar as instâncias vivas.

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| classe | int | 0 (Decorativo) – 4 (Sinal) | data file | Prioridade da definição |
| idade | float (s) | 0–∞ | calculated | Tempo desde o nascimento |

**Output Range:** o efeito novo nasce ou não nasce; zero ou mais efeitos vivos descartados. **Example:** orçamento cheio com 4 poeiras de ambiente (classe 1) e chega uma faísca (classe 3) → descarta a poeira mais antiga e a faísca nasce. Chega outra poeira com o orçamento cheio só de impactos → a poeira não nasce.
**Boundaries checados:** um pedido comum acima do saldo total das classes comuns é recusado mesmo sem efeitos vivos. Uma cauda em Terminando ainda ocupa sua reserva.

### F3. Densidade por distância

The densidade formula is defined as:

`densidade = 1 se d ≤ d_cheio; = max(dens_min, 1 − (d − d_cheio) / (d_corte − d_cheio)) se d_cheio < d ≤ d_corte; não nasce se d > d_corte`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| d | float (m) | 0–∞ | calculated | Distância da câmera à âncora do efeito |
| d_cheio | float (m) | 5–25 | data file | Até aqui, densidade total. Padrão 15 m |
| d_corte | float (m) | 25–80 | data file | Além disso, não nasce (Ação, Elemento, Decorativo). Padrão 40 m |
| dens_min | float | 0.1–0.5 | data file | Piso de densidade antes do corte. Padrão 0.25 |

**Output Range:** 0.25 a 1, ou não nasce. Impacto usa a mesma curva, mas sempre nasce até `raio_lockon` (20 m por padrão, distância jogador–alvo). Sinal e Poder ficam sempre em 1.
**Example:** poeira a 30 m → 1 − (30 − 15)/(40 − 15) = 1 − 0.6 = **0.4** das partículas. A 38 m → max(0.25, 0.08) = **0.25**.
**Boundaries checados:** d_corte = d_cheio daria divisão por zero, por isso a validação exige d_corte ≥ d_cheio + 10.

### F4. Tamanho mínimo do glifo na tela

The tamanho_glifo formula is defined as:

`tamanho_mundo = max(tam_base_glifo, frac_min_tela × 2 × d × tan(fov_vertical / 2)) × escala_acess`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| tam_base_glifo | float (m) | 0.2–0.6 | data file | Tamanho no mundo de perto. Padrão 0.35 m |
| frac_min_tela | float | 0.02–0.06 | data file | Fração mínima da altura da tela. Padrão 0.035 (≈ 38 px a 1080p) |
| d | float (m) | > 0 | calculated | Profundidade do glifo no eixo da câmera. Fora do campo de visão, não projetar. Independe do raio de aquisição. |
| fov_vertical | float (°) | 45–75 | Câmera (2) | Campo de visão atual |
| escala_acess | float | 1–2 | Configurações (53) | Escala de acessibilidade. Padrão 1 |

**Limites:** piso de `tam_base_glifo × escala_acess`. Com profundidade 20 m, FOV 75°, fração 0,06 e escala 2, chega a 3,68 m. **Example:** chefe travado a 8.4 m com fov 55° → altura visível 8.75 m × 0.035 = 0.31 m < 0.35 → **0.35 m** (vale o tamanho de base). Inimigo a 18 m → altura visível 18.74 m × 0.035 = **0.66 m**. Com escala 1.5 → **0.98 m**.
**Por que 0.035:** um glifo com menos de ~35 px a 1080p deixa de ser lido como forma no meio da luta, e a regra "a forma sozinha comunica o sinal" (art bible 3.4) depende disso. O valor é provisório e será calibrado no playtest do Nível 0.

### F5. Atenuação perto de um sinal

`emissao_efeito = emissao_base × (d_ao_sinal ≤ raio_atenuacao ? fator_atenuacao : 1)`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| d_ao_sinal | float (m) | 0–∞ | calculated | Distância do efeito ao inimigo com sinal ativo |
| raio_atenuacao | float (m) | 1–6 | data file | Padrão 3 m |
| fator_atenuacao | float | 0.3–1 | data file | Padrão 0.6 |

**Output Range:** 60% a 100% do brilho emissivo. **Example:** faíscas do golpe do jogador no escudo do chefe enquanto o anel de parry brilha a 1 m → emissão × **0.6**.

*Lente systems-designer aplicada:* nenhum laço de realimentação. O descarte (F2) é monotônico e termina, porque cada passo remove um efeito. A única divisão (F3) está protegida pela validação.

## Edge Cases

**Sinais**
- **Se dois sinais aparecem no mesmo inimigo ao mesmo tempo** (ex.: imbloqueável e ponto fraco): os dois aparecem, cada um no seu osso e com a sua forma. Se os ossos coincidem, o imbloqueável fica por cima e o outro é deslocado em `deslocamento_glifo`. Perigo primeiro.
- **Se a janela do sinal começa e termina no mesmo quadro** (janela de 1 quadro de referência): o sinal aparece por **pelo menos 2 quadros de tela** (`min_quadros_sinal`). Um sinal invisível não é um sinal. O fim real da janela continua sendo do 5; só o visual dura mais.
- **Se o inimigo morre com um sinal ativo**: o sinal some no quadro da morte, sem Terminando.
- **Se o hit-stop local congela o inimigo durante a janela**: o sinal congela junto, e a janela também (o tempo da ação do 4 está parado). O sinal continua coerente com a janela.
- **Se o inimigo sinalizado está fora da tela, mas engajado**: o glifo não aparece (está fora do quadro). O som permanece. HUD (50) sem seta no MVP, legenda direcional em avaliação no VS.
- **Se o jogador ativa a predefinição de cor para tritanopia**: só a cor muda. Forma, movimento e som continuam iguais, e a cor nova é validada contra as faixas das famílias (art bible 4.5).

**Orçamento**
- **Se o orçamento está cheio só de sinais e impactos e chega um rastro de lâmina**: o rastro não nasce (F2), e o golpe continua tendo faísca e som. Melhor perder o rastro que um impacto.
- **Se um efeito contínuo tem o dono destruído** (a tocha de um inimigo morto): o efeito encerra no quadro seguinte (regra 14).
- **Se o pool se esgota para um ID**: o pool cresce uma vez, com aviso no log de desenvolvimento (tamanho do pool mal calibrado). Se crescer de novo na mesma cena, conta como estouro de orçamento e vale F2.

**Validação de cor**
- **Se um efeito de elemento (fogo) declara uma cor dentro do vermelho-perigo**: erro de validação, build bloqueado. O fogo tem de ficar em H 18–30° (art bible 4.2).
- **Se um efeito de gelo tem emissão quase branca (S 30%, V 90%)**: erro pela regra da zona do parry, build bloqueado. A art bible manda o gelo ser ciano saturado.
- **Se o bloom muda a cor final para dentro de uma faixa reservada**: a validação de definição não pega isso, só a captura de combate pega (critério de tela). Fica registrado como risco no teste de aprovação da art bible (4.7).

**Tempo e cena**
- **Se a pausa entra com faíscas no ar**: elas congelam e retomam ao despausar.
- **Se a cena descarrega com efeitos tocando**: todos voltam ao pool sem tocar o fim (regra 14). Nada sobrevive para a próxima cena.

## Dependencies

**Upstream (este sistema depende de):**

| Sistema | Tipo | Interface |
|---|---|---|
| Bootstrap (59) | Obrigatória | Tempo de jogo, pausa, fim de cena |
| Banco de dados (6) | Obrigatória | Definições `vfx` e a validação de cor |
| Controlador de animação (4) | Obrigatória | Eventos de quadro com ID e osso; velocidade efetiva do ator |
| Câmera (2) | Suave | Distância e campo de visão (F3, F4) |

O índice lista o 10 sem dependências. Os quatro acima entram na Phase 5.

**Downstream (dependem deste sistema):**

| Sistema | Tipo | Interface |
|---|---|---|
| Frame data (5) | Obrigatória | Pedidos de sinal com janela |
| Dano (15), Impacto (18) | Obrigatória | Efeitos de acerto por material |
| Chefes (21) | Obrigatória | Sinal de ponto fraco |
| HUD (50) | Suave | Divisão de trabalho: o HUD não desenha glifos de sinal |
| Iluminação por zona (11, VS), Placar de cor (44, VS) | Obrigatória | Efeitos de mundo (já listados no índice) |
| Magia de combate (22, VS) | Obrigatória | Efeitos de elemento |
| Configurações (53, VS) | Suave | Escala, contorno, predefinições de cor |

**Bidirecionalidade:** o índice já lista o VFX em "Depends On" para 11 e 44. Faltam 5, 15, 18, 21, 22 e 50, que devem citá-lo nos seus GDDs. O GDD do 4 já cita o VFX (10) como consumidor dos eventos de quadro.

## Tuning Knobs

Globais no asset de configuração do VFX; por efeito na definição `vfx` do Banco de dados (6). ★ = também nas Configurações (53, VS).

| Knob | Onde | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|---|
| teto_vfx | global | 1.5 ms | 1.0–2.5 | Rouba tempo de animação e IA | Efeitos sumindo em luta comum | F1, F2 |
| teto_particulas | global | 20 000 | 5 000–50 000 | Transparência sobreposta, queda de quadros | Efeitos ralos | F1 |
| d_cheio / d_corte | global | 15 / 40 m | d_corte ≥ d_cheio + 10 | Custo com efeitos invisíveis | Mundo "morto" a média distância | F3 |
| dens_min | global | 0.25 | 0.1–0.5 | — | Efeito some antes do corte | F3 |
| tam_base_glifo | global | 0.35 m | 0.2–0.6 | Glifo tapa o inimigo de perto | Glifo ilegível de perto | F4 |
| frac_min_tela | global | 0.035 | 0.02–0.06 | Glifos enormes a distância | Forma ilegível a distância | F4 |
| escala_acess ★ | global | 1 | 1–2 | — | — | F4 |
| contorno_glifo ★ | global | desligado | ligado/desligado | — | — | Regra 12 |
| predefinicao_cor ★ | global | nenhuma | nenhuma / protan / deutan / tritan | — | — | Regra 12; faixas das famílias |
| periodo_pulso_fraco | global | 0.35 s | 0.34–0.6 | Pulso lento confundível com âmbar (≥ 2 s) | Abaixo de 0.34 s passa de 3 flashes/s (art bible 7.B) | Regra 5; âmbar ≥ 2 s; limite de flashes (ajustado em 2026-12-24, antes 0.25 s / 0.15–0.5) |
| min_quadros_sinal | global | 2 | 2–4 | — | Sinal invisível em janela curta | Edge Cases |
| raio_atenuacao / fator_atenuacao | global | 3 m / 0.6 | 1–6 / 0.3–1 | Impactos apagados demais | Faísca compete com o sinal | F5 |
| deslocamento_glifo | global | 0.25 m | 0.1–0.5 | — | Glifos sobrepostos | Edge Cases |
| t_max_terminando | global | 2 s | 0.5–5 | Efeitos fantasma | Fim cortado seco | States |
| classe, custo, canal_semantico, cores_emissivas | por efeito | — | validado (regra 10) | — | — | F1, F2, regra 10 |

## Visual/Audio Requirements

Categoria Core, sistema visual por definição. Lente art-director aplicada a partir da art bible (Seções 1.2 B, 3.4, 3.5, 4.2, 4.3, 4.7).

**Sinais de combate (obrigatórios no MVP):**

| Sinal | Cor (4.2) | Forma (3.4) | Movimento (4.7) | Suporte | Som (52) |
|---|---|---|---|---|---|
| Imbloqueável | Vermelho-perigo, H 350–10°, S ≥ 75%, V ≥ 85%, emissivo | Triângulo / estrela | Flash único com bloom no início do telégrafo, depois contorno discreto | Acima do inimigo (`sinal_topo`) | Assinatura própria |
| Parry | Branco-frio, S ≤ 15%, V ≥ 92%, tinta H 195–220° | Anel fino com 4 pontas | Brilho instantâneo, mantido durante a janela | Arma do inimigo | Assinatura própria |
| Ponto fraco | Amarelo-quente, H 47–58°, S ≥ 70%, V ≥ 92% | Losango / mira | Pulso rápido (0.35 s, ≤ 3 por segundo) | Osso do ponto fraco | Assinatura própria |

**Efeitos de combate do MVP:**
- **Impacto por material:** metal (faíscas curtas, sem vermelho), carne (sangue escuro **sem emissão**, V 25–55%, art bible 4.3), madeira e pedra (lascas e poeira).
- **Rastro da lâmina:** curto, seguindo o arco do clipe, emissão baixa e cor neutra quente. Nunca nas faixas reservadas.
- **Quebra de postura:** pulso de forma própria no inimigo, sem cor reservada (o sinal de ponto fraco que vem depois é do 21).
- **Poeira do passo e da esquiva:** discreta, ocre do mundo.

**Regras de estilo:** formas estilizadas e contidas, combinando com a pintura à mão (art bible 6.2): poucas partículas grandes e legíveis em vez de muitas pequenas. Nenhum efeito de impacto tem o maior contraste do quadro quando há sinal ativo (F5, art bible 3.5).

📌 **Asset Spec** — os requisitos visuais estão definidos. Depois da art bible aprovada, rodar `/asset-spec system:vfx-e-particulas` para os três sinais, os quatro impactos por material, o rastro e a poeira do MVP.

## Game Feel

- **Sinal no quadro exato:** o sinal aparece no mesmo quadro em que a janela começa (atraso 0 quadros). Um sinal atrasado ensina o tempo errado.
- **Confirmação do golpe:** a faísca nasce no quadro do contato e congela com o hit-stop. Sem ela, o golpe parece "passar através".
- **Tela limpa:** em luta, a tela nunca fica tão cheia de partículas que esconda a pose do inimigo. Teste da art bible 2.3: a captura em escala de cinza ainda deixa ler o inimigo e a pose do golpe.
- *Playtest do Nível 0:* o tamanho do glifo (frac_min_tela) e o período do pulso são os primeiros knobs a calibrar.

## UI Requirements

O VFX não desenha interface 2D. Ele **fornece** os glifos de sinal no mundo e lê as opções de acessibilidade das Configurações (53, VS): escala dos glifos, contorno extra e predefinição de cor por sinal. **Ferramenta de debug (56):** contador de custo do VFX, partículas vivas e efeitos descartados por classe.

📌 **UX Flag — VFX e partículas**: as opções de acessibilidade dos sinais entram no `/ux-design` das Configurações e em `design/accessibility-requirements.md` (art bible 4.7) na Pre-Production.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Tempo de jogo, pausa, fim de cena | Bootstrap (59) | Regras 4 e 14 | Designed (2026-12-24) |
| Definições `vfx`, validação bloqueia o build | Banco de dados (6) | Regras 1 e 10 | Designed (2026-12-24) |
| Eventos de quadro, velocidade efetiva | Controlador de animação (4) | Regras 2 e 4 | Designed (2026-12-24) |
| Raio de lock-on (20 m), campo de visão | Câmera (2) | Regra 7, F4 | Designed (2026-12-24) |
| Janelas de sinal | Frame data (5) | Regra 5 | Designed (2026-12-24) |
| Ponto fraco | Chefes (21) | Regra 5 | Designed (2026-12-24); ligado por janela `ponto_fraco` |
| Acerto por material | Dano (15), Impacto (18) | Efeitos de impacto | 15 Designed (2026-12-24): pacote com `material_atingido` e normal; 18 Designed (2026-12-24) |
| Cores reservadas, zona do parry, faixa quente, elementos | Art bible 4.2 | Regras 5 e 10 | Aprovada |
| Forma dos sinais; reforço por forma, movimento e som | Art bible 3.4 e 4.7 | Regras 5 e 12 | Aprovada |
| Hierarquia das formas-herói | Art bible 3.5 | Regra 11, F5 | Aprovada |
| Sangue sem emissão | Art bible 4.3 | Efeitos de impacto | Aprovada |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = teste automatizado; **[Build]** = validação do banco no build; **[Tela]** = captura retida em `production/qa/evidence/`; **[Play]** = playtest.

**Sinais (regras 5–7, 11; F4, F5)**
1. **[Auto]** **GIVEN** uma janela de parry do quadro 20 ao 26 de uma ação, **WHEN** a ação toca, **THEN** o anel aparece no quadro de referência 20 e some no 26, preso ao osso `arma`.
2. **[Auto]** **GIVEN** o orçamento estourado com 50 impactos, **WHEN** o 5 pede um sinal de imbloqueável, **THEN** o sinal aparece no quadro e nenhum sinal ativo é descartado.
3. **[Auto]** **GIVEN** uma janela de 1 quadro de referência, **WHEN** o sinal é pedido, **THEN** ele fica visível por 2 quadros de tela.
4. **[Auto]** **GIVEN** um hit-stop local de 0.1 s no inimigo durante a janela de parry, **WHEN** medido, **THEN** o anel não avança a animação durante o hit-stop e some só no fim da janela, em tempo da ação.
5. **[Auto]** (F4) **GIVEN** fov 55° e escala 1, **WHEN** o glifo está a 18 m, **THEN** tamanho = 0.66 m (± 0.01). A 8.4 m, **THEN** 0.35 m. Com escala 1.5 a 18 m, **THEN** 0.98 m. Com trava a 40 m e profundidade medida de 42 m, a 55° e escala 1, esperar 1,53 ± 0,01 m.
6. **[Auto]** **GIVEN** um inimigo engajado atrás de uma coluna, **WHEN** um sinal é pedido, **THEN** o glifo é desenhado por cima da coluna.
7. **[Auto]** (F5) **GIVEN** um sinal ativo, **WHEN** uma faísca nasce a 1 m do inimigo sinalizado, **THEN** a emissão dela é 0.6 × a base. A 4 m, **THEN** 1.0.

**Orçamento e distância (regras 8, 9, 13; F1–F3)**
8. **[Auto]** (F2) **GIVEN** o orçamento cheio com 4 efeitos de classe Elemento, **WHEN** chega um Impacto, **THEN** o Elemento mais antigo é descartado e o Impacto nasce. **GIVEN** o orçamento cheio só de Impactos, **WHEN** chega um Decorativo, **THEN** ele não nasce.
9. **[Auto]** (F3) **GIVEN** uma poeira de ambiente a 30 m, **THEN** densidade 0.4. A 38 m, **THEN** 0.25. A 41 m, **THEN** não nasce. **GIVEN** um Impacto a 19 m, **THEN** nasce.
10. **[Auto]** **GIVEN** uma luta de 60 s na arena do MVP, **WHEN** medida, **THEN** nenhuma instância de efeito é criada nem destruída fora do pré-aquecimento (pool).
11. **[Auto]** (F1) **GIVEN** a arena do MVP na RTX 4050 Laptop, **WHEN** medido no Profiler por 60 s de luta com o chefe, **THEN** o custo médio do VFX ≤ 1.5 ms (meta ~0.6 ms) e as partículas vivas ≤ 20 000.

**Teste adicional F2 [Auto].** Reservar 10 partículas para sinal e ocupar as 19.990 restantes com impactos, incluindo uma cauda em Terminando. Com tempo livre, pedir simultaneamente poeira de 20 e sinal de 10. Recusar a poeira, preservar os impactos e exibir o sinal.

**Tempo e cena (regras 4, 14)**
12. **[Auto]** **GIVEN** um rastro preso ao jogador, **WHEN** o hit-stop local do jogador é 0, **THEN** o rastro congela. **WHEN** a poeira do mundo está no ar ao mesmo tempo, **THEN** ela continua (efeito solto, tempo de jogo).
13. **[Auto]** **GIVEN** efeitos tocando, **WHEN** a cena entra em Carregando, **THEN** todos voltam ao pool e nenhum aparece na cena seguinte.
14. **[Auto]** **GIVEN** uma tocha contínua num inimigo, **WHEN** o inimigo é destruído, **THEN** o efeito encerra no quadro seguinte.

**Validação de cor (regra 10)**
15. **[Build]** **GIVEN** um efeito de fogo com emissão H 5°, S 85%, V 90%, **WHEN** a validação roda, **THEN** erro de cor reservada (vermelho-perigo) e build bloqueado.
16. **[Build]** **GIVEN** um efeito de gelo com S 30% e V 90% e canal `elemento.gelo`, **THEN** erro da zona do parry. O mesmo valor no canal `parry`, **THEN** passa.
17. **[Build]** **GIVEN** um efeito de canal `poder` com pulso de 1.5 s, **THEN** erro (âmbar exige ≥ 2 s).

**Visual e leitura**
18. **[Tela]** Capturas da luta com o chefe no MVP com cada um dos três sinais ativos, mais as mesmas capturas simuladas em protan, deutan, tritan e escala de cinza (teste de aprovação da art bible 4.7): em todas, os três sinais são distinguíveis só pela forma.
19. **[Tela]** Captura em escala de cinza de uma luta com impactos e sinal ativos: inimigo e pose do golpe legíveis (art bible 2.3).
20. **[Play]** Playtest do Nível 0: Victor identifica o tipo de cada sinal na primeira vez que o vê, sem explicação, em pelo menos 2 dos 3 sinais. Os glifos são legíveis no meio da luta.

*Lacunas apontadas pela lente QA:* a validação de cor não pega a mudança causada pelo bloom (Edge Cases), e por isso o critério 18 é obrigatório; os efeitos por material dependem do 15 e do 18 definirem o evento de acerto.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Tecnologia: VFX Graph, Particle System ou os dois (por exemplo, Particle System para efeitos pequenos e VFX Graph para os grandes). A referência da engine diz que o Particle System foi descontinuado, mas isso não foi confirmado para o 6.7. | `/architecture-decision` (ADR do VFX) | Antes do código do MVP |
| Indicador de ataque vindo de fora da tela (inimigo engajado atrás do jogador). | GDD do HUD (50) | VS, avaliar legenda com Áudio 52 |
| Cores alternativas das predefinições de daltonismo: valores exatos, sem cair nas faixas das famílias. | art-director + ux-designer (`design/accessibility-requirements.md`) | Pre-Production |
| O bloom pode empurrar a cor final para uma faixa reservada: teto de intensidade de bloom por canal? | technical-artist | Calibração do Nível 0 |
| Faixa final dos elementos (raio, gelo, terra, proibida) fecha no GDD de magia (22). | GDD da Magia (22) | Vertical Slice |
