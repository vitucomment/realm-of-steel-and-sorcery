# Architecture Traceability Index
Last Updated: 2026-12-25
Engine: Unity 6000.7.1f1 (6.7 LTS), URP 17.7.0

> Gerado por `/architecture-review full` (revisor independente, modo autônomo). IDs permanentes registrados em `tr-registry.yaml` (v2). Os 89 IDs provisórios da linha de base foram mantidos sem renumeração; 4 requisitos novos foram acrescentados (mais TR-vfx-005 e TR-vfx-006 em 2026-12-25, com o ADR-016). Relatório: [architecture-review-2026-12-25.md](architecture-review-2026-12-25.md) (anterior: [architecture-review-2026-12-24.md](architecture-review-2026-12-24.md)). Revisão de 2026-12-25: C1–C5 resolvidos; TR-animacao-003 e TR-ataque-001 voltam a 🟡.

## Coverage Summary
- Total requirements: 95
- Covered (Accepted): 0 (0%) — nenhum ADR está Accepted
- Covered (Proposed): 79 (83%) — 2026-12-25, integração do ADR-016: entraram TR-vfx-005 e TR-vfx-006, os dois cobertos (Proposed); 2026-12-25, depois da revisão: TR-input-003 passou a ADR-015 (Proposed); TR-hud-001, -003, -004, TR-bootstrap-006, TR-inventario-004 e TR-catalogo-005 passaram a ADR-013 (Proposed)
- Partial: 3
- Gaps: 13
- Nota: os ADRs 001–010 foram aceitos depois desta matriz (commit eda29a3); as contagens de Accepted só são refeitas pela próxima `/architecture-review`.
- Nota (ADR-016, 2026-12-25): os requisitos de renderização que vêm da art bible (2.2, 2.3, 4.4, 8.B) e de `design/accessibility-requirements.md` (brilho/gama, reduzir flashes, sem desfoque de movimento) não têm GDD, e o `tr-registry.yaml` só aceita GDD como fonte. Ficam como requisitos do próprio ADR-016 (seção Requirements), sem TR-ID.

## Full Matrix
| Requirement ID | GDD | Requisito | Domínio | ADR Coverage | Status |
|---|---|---|---|---|---|
| TR-bootstrap-001 | bootstrap-e-estados-de-jogo.md | Cena persistente com raiz de composição, ordem de serviços por dados, injeção sem singleton estático e sem depender de domain reload | Core | ADR-003, ADR-007 | 🟡 Coberto (Proposed) |
| TR-bootstrap-002 | bootstrap-e-estados-de-jogo.md | Dono único do estado global: máquina de estados com fila de transições com prioridade e pausa como modificador por pedidos | Core | ADR-003 | 🟡 Coberto (Proposed) |
| TR-bootstrap-003 | bootstrap-e-estados-de-jogo.md | Dois relógios (tempo de jogo e tempo real de UI), escala de tempo com dono único e passo manual de 1/60 s | Core | ADR-003 | 🟡 Coberto (Proposed) |
| TR-bootstrap-004 | bootstrap-e-estados-de-jogo.md | Transição de cena aditiva com participantes de prontidão, tela mínima e timeout, preparada para ganchos de save | Core | ADR-003 | 🟡 Coberto (Proposed) |
| TR-bootstrap-005 | bootstrap-e-estados-de-jogo.md | Mapas de ação do Input System ativados por estado, sem teclas da pausa nem apertos antigos no buffer | Input | ADR-003 | 🟡 Coberto (Proposed) |
| TR-catalogo-001 | banco-de-dados-de-conteudo.md | Definições com ID estável, somente leitura em jogo, validadas antes do build com bloqueio | Core | ADR-004 | 🟡 Coberto (Proposed) |
| TR-catalogo-002 | banco-de-dados-de-conteudo.md | Consulta por ID, tipo e tag em tempo constante, handles resolvidos uma vez, sem alocação no combate | Core | ADR-004 | 🟡 Coberto (Proposed) |
| TR-catalogo-003 | banco-de-dados-de-conteudo.md | Assets pesados fora do catálogo (referência Addressables) e metadados carregados no boot | Core | ADR-004 | 🟡 Coberto (Proposed) |
| TR-catalogo-004 | banco-de-dados-de-conteudo.md | Recarga validada do catálogo entre passos e tabela de apelidos/aposentados para migrar saves | Save | ADR-004 | 🟡 Coberto (Proposed) |
| TR-animacao-001 | controlador-de-animacao.md | Relógio de ação por ator em tempo de jogo, com velocidade local por pedidos (menor vence), única fonte de tempo do combate | Animation | ADR-002 | 🟡 Coberto (Proposed) |
| TR-animacao-002 | controlador-de-animacao.md | Eventos de quadro nunca pulados (intervalo absoluto, inclusive em loop e com queda de quadros) | Animation | ADR-002 | 🟡 Coberto (Proposed) |
| TR-animacao-003 | controlador-de-animacao.md | Root motion XZ e giro Y extraído por passo e entregue como delta à Locomoção | Animation | ADR-002 (emenda C5: Locomoção dona do yaw; delta local à raiz), ADR-009, ADR-010 (emenda C10) | 🟡 Coberto (Proposed) |
| TR-animacao-004 | controlador-de-animacao.md | Tempo, eventos e root motion continuam fora da tela; só a pose é pulada; orçamento de 2,0 ms | Animation | ADR-002 | 🟡 Coberto (Proposed) |
| TR-animacao-005 | controlador-de-animacao.md | Esqueleto Humanoid compartilhado e Generic próprio, camada aditiva de reação e IK de pés desligável | Animation | ADR-002 | 🟡 Coberto (Proposed) |
| TR-camera-001 | camera-e-lock-on.md | Câmera própria com órbita em tempo real e seguimento em tempo de jogo, rodando após a interpolação visual | Core | ADR-005, ADR-003 (C3 resolvido: `ICameraInputSource`/`ICameraState` em Abstractions) | 🟡 Coberto (Proposed) |
| TR-camera-002 | camera-e-lock-on.md | Registro de candidatos de lock-on com pontuação, troca, transferência e quebra por linha de visão | Core | ADR-005 | 🟡 Coberto (Proposed) |
| TR-camera-003 | camera-e-lock-on.md | Colisão por varredura em esfera sem alocação, com retorno lento, e yaw publicado ao Input | Physics | ADR-005 | 🟡 Coberto (Proposed) |
| TR-camera-004 | camera-e-lock-on.md | Serviço de tremor com teto e escala, e publicação do alvo travado a HUD, Frame data e Locomoção | Core | ADR-005 | 🟡 Coberto (Proposed) |
| TR-vfx-001 | vfx-e-particulas.md | Efeitos por ID com âncora, pool pré-aquecido sem criar/destruir na luta e devolução ao sair da cena | Rendering | ADR-006 | 🟡 Coberto (Proposed) |
| TR-vfx-002 | vfx-e-particulas.md | Orçamento de custo e de partículas por quadro com reservas e descarte por prioridade | Rendering | ADR-006 | 🟡 Coberto (Proposed) |
| TR-vfx-003 | vfx-e-particulas.md | Sinais de combate em renderizador dedicado, sem oclusão, tamanho mínimo, nunca cortados | Rendering | ADR-006 | 🟡 Coberto (Proposed) |
| TR-vfx-004 | vfx-e-particulas.md | Efeitos presos ao ator avançam com a velocidade efetiva dele (congelam no hit-stop) | Rendering | ADR-006, ADR-002 | 🟡 Coberto (Proposed) |
| TR-vfx-005 | vfx-e-particulas.md | Cores reservadas ficam nas faixas da art bible no quadro final, depois de bloom e tonemapping (critério 18 e Edge Cases) | Rendering | ADR-016 (tonemapping Neutral, bloom com limiar alto, V10; glifos e âmbar protegido por construção), ADR-006 | 🟡 Coberto (Proposed) |
| TR-vfx-006 | vfx-e-particulas.md | Custo dos efeitos dentro de teto_vfx = 1,5 ms por quadro na RTX 4050 Laptop (F1, critério 11) | Rendering | ADR-006 (orçamento contábil), ADR-016 (fatia de 1,5 ms de transparentes e VFX no orçamento de GPU) | 🟡 Coberto (Proposed) |
| TR-framedata-001 | frame-data-e-arbitragem.md | Janelas avaliadas pelo quadro de referência do relógio de ação, em tempo de ação do ator | Core | ADR-002 | 🟡 Coberto (Proposed) |
| TR-framedata-002 | frame-data-e-arbitragem.md | Ordem fixa do passo de combate (pedidos, animação, locomoção, varredura, pipeline) por orquestrador | Core | ADR-003 | 🟡 Coberto (Proposed) |
| TR-framedata-003 | frame-data-e-arbitragem.md | Validação das fichas de quadros (janelas, fases, ligações) no build | Core | ADR-004 | 🟡 Coberto (Proposed) |
| TR-framedata-004 | frame-data-e-arbitragem.md | Runtime de arbitragem por ator: buffer único, aceitação, prioridade no mesmo passo, pedidos forçados e API de consulta (estado, janelas, quadros restantes) | Core | ADR-009, ADR-002 (C2 resolvido: `IActionCommandSink`) | 🟡 Coberto (Proposed) |
| TR-input-001 | input-e-controlador-do-jogador.md | Leitura exclusiva pelo Input System, com mapas gameplay/interface/debug e troca automática de esquema | Input | ADR-003 | 🟡 Coberto (Proposed) |
| TR-input-002 | input-e-controlador-do-jogador.md | Reconhecedor de gestos em tempo real de UI, entregando pedidos por carimbo de tempo no mesmo passo | Input | ADR-003, ADR-005 (C3 resolvido) | 🟡 Coberto (Proposed) |
| TR-input-003 | input-e-controlador-do-jogador.md | Serviço de vibração do controle com escala configurável e pedidos de outros sistemas | Input | ADR-015 (2026-12-25; emenda o ADR-006 na aceitação) | 🟡 Coberto (Proposed) |
| TR-input-004 | input-e-controlador-do-jogador.md | Remapeamento por rebinding com sobrescritas persistidas, tratamento de controle desconectado | Input | GAP | ❌ GAP |
| TR-locomocao-001 | locomocao.md | Cápsula cinemática (CharacterController) movida só dentro do passo fixo de 60 Hz, estável a 30/60 Hz de render | Physics | ADR-003, ADR-010 | 🟡 Coberto (Proposed) |
| TR-locomocao-002 | locomocao.md | Aplicação do delta de root motion com colisão e publicação de velocidade/regime ao animador | Physics | ADR-002 | 🟡 Coberto (Proposed) |
| TR-locomocao-003 | locomocao.md | Colisão entre atores, separação suave e matriz de camadas físicas (cenário, atores, hurtboxes, câmera) | Physics | ADR-010 | 🟡 Coberto (Proposed) |
| TR-locomocao-004 | locomocao.md | Empurrões externos com decaimento aplicados em qualquer regime | Physics | ADR-010 | 🟡 Coberto (Proposed) |
| TR-atributos-001 | atributos-modificadores-e-recursos.md | Ficha por ator com modificadores (plano/percentual/multiplicador), cache com chaves sujas e leitura no instante | Core | ADR-008 | 🟡 Coberto (Proposed) |
| TR-atributos-002 | atributos-modificadores-e-recursos.md | Recursos (vida, mana, postura) com API alterar(delta, fonte), limites e eventos de mudança | Core | ADR-008 | 🟡 Coberto (Proposed) |
| TR-atributos-003 | atributos-modificadores-e-recursos.md | Catálogo de atributos e arquétipos como definições do banco, injetadas sem estático | Core | ADR-004 | 🟡 Coberto (Proposed) |
| TR-atributos-004 | atributos-modificadores-e-recursos.md | Persistência de primários e reconstrução de modificadores pelas fontes (VS) | Save | GAP | ❌ GAP |
| TR-inventario-001 | inventario.md | Instâncias de item com ID estável nunca reaproveitado, consulta sem alocação e eventos para view model | Core | ADR-008 | 🟡 Coberto (Proposed) |
| TR-inventario-002 | inventario.md | Seção de save própria com versão de formato e IDs migráveis por apelidos (VS) | Save | GAP | ❌ GAP |
| TR-inventario-003 | inventario.md | Abertura da tela pausa o jogo por pedido com motivo e bloqueia input de gameplay | UI | ADR-003 | 🟡 Coberto (Proposed) |
| TR-debug-001 | debug-e-balanceamento.md | Código de debug em assembly condicional, ausente do build final | Core | ADR-007 | 🟡 Coberto (Proposed) |
| TR-debug-002 | debug-e-balanceamento.md | Passo único de simulação sob pausa exclusiva e escala de tempo via Bootstrap | Core | ADR-003 | 🟡 Coberto (Proposed) |
| TR-debug-003 | debug-e-balanceamento.md | Recarga a quente de definições com validação, sem afetar ações em curso | Core | ADR-004 | 🟡 Coberto (Proposed) |
| TR-debug-004 | debug-e-balanceamento.md | Painéis e gizmos lendo view models de debug de cada sistema, com teto de custo e sem custo desligado | Core | ADR-007 | 🟡 Coberto (Proposed) |
| TR-dano-001 | dano-e-pipeline-de-acerto.md | Lote síncrono de acertos por passo, ordenação determinística e estágios em ordem fixa | Core | ADR-001 | 🟡 Coberto (Proposed) |
| TR-dano-002 | dano-e-pipeline-de-acerto.md | Um acerto por golpe e alvo (conjunto consumido), IDs de golpe atribuídos antes das consultas | Core | ADR-001 | 🟡 Coberto (Proposed) |
| TR-dano-003 | dano-e-pipeline-de-acerto.md | Morte no lote, derrota prevalece na morte simultânea, sem inserção de dano por assinantes | Core | ADR-001, ADR-003 | 🟡 Coberto (Proposed) |
| TR-dano-004 | dano-e-pipeline-de-acerto.md | Evento acerto resolvido entregue uma vez a HUD, VFX, Áudio e IA, sem alocação e com diagnóstico de lote cheio | Core | ADR-001, ADR-006 | 🟡 Coberto (Proposed) |
| TR-equipamento-001 | equipamento-modular-visivel.md | Malhas de peça skinned religadas aos ossos do esqueleto de referência pelo nome, sem custo por quadro | Rendering | GAP | ❌ GAP |
| TR-equipamento-002 | equipamento-modular-visivel.md | Máscara de corpo e combinação de peças com orçamento de draw calls e memória por personagem | Rendering | GAP | ❌ GAP |
| TR-equipamento-003 | equipamento-modular-visivel.md | Validação no import de malhas (ossos, linhas de corte, triângulos) por ferramenta de Editor | Rendering | GAP | ❌ GAP |
| TR-equipamento-004 | equipamento-modular-visivel.md | Pré-carga Addressables das malhas da cena antes de Jogando, via prontidão | Core | ADR-003, ADR-004 | 🟡 Coberto (Proposed) |
| TR-equipamento-005 | equipamento-modular-visivel.md | Arma presa por ponto de fixação com ossos de hitbox acessíveis ao esqueleto de combate | Animation | GAP | ❌ GAP |
| TR-ataque-001 | ataque-corpo-a-corpo.md | Varredura de hitboxes da pose anterior à atual com subpassos, após a locomoção e antes do pipeline | Physics | ADR-001, ADR-002 (emenda C4: pose local à raiz), ADR-003, ADR-010 | 🟡 Coberto (Proposed) |
| TR-ataque-002 | ataque-corpo-a-corpo.md | Hurtboxes e hitboxes como volumes presos a ossos, com hurtbox de ponto fraco ligável por janela | Physics | ADR-010, ADR-002, ADR-001 | 🟡 Coberto (Proposed) |
| TR-ataque-003 | ataque-corpo-a-corpo.md | Conjuntos de golpes (grafo de combo, técnicas) como definições validadas no build | Core | ADR-004 | 🟡 Coberto (Proposed) |
| TR-defesa-001 | defesa-esquiva-parry-e-bloqueio.md | Avaliador do estágio 2 (parry/bloqueio) por janela e arco, pulado por golpes imbloqueáveis | Core | ADR-001 | 🟡 Coberto (Proposed) |
| TR-defesa-002 | defesa-esquiva-parry-e-bloqueio.md | Esquiva gasta o golpe (golpe_id consumido por alvo) sem dano tardio na janela | Core | ADR-001 | 🟡 Coberto (Proposed) |
| TR-defesa-003 | defesa-esquiva-parry-e-bloqueio.md | Soltura de guarda consumida após os contatos e pedidos forçados arbitrados no passo seguinte | Core | ADR-001 | 🟡 Coberto (Proposed) |
| TR-postura-001 | postura.md | Postura como recurso dos Atributos, alterada só pela API, com regeneração em tempo de jogo | Core | ADR-008, ADR-003 | 🟡 Coberto (Proposed) |
| TR-postura-002 | postura.md | Quebra emite pedido forçado ao Frame data, com Morte vencendo no mesmo acerto | Core | ADR-001 | 🟡 Coberto (Proposed) |
| TR-postura-003 | postura.md | Estado de postura por ator sem estático, resetado ao recarregar a arena | Core | ADR-008 | 🟡 Coberto (Proposed) |
| TR-impacto-001 | impacto-hit-stop-e-reacao.md | Hit-stop local por pedido de velocidade ao animador, sem parar o mundo | Animation | ADR-002 | 🟡 Coberto (Proposed) |
| TR-impacto-002 | impacto-hit-stop-e-reacao.md | Lentidão global no golpe final de chefe via pedido ao Bootstrap | Core | ADR-003 | 🟡 Coberto (Proposed) |
| TR-impacto-003 | impacto-hit-stop-e-reacao.md | Pedidos de tremor à câmera e de efeitos a VFX/Áudio no mesmo passo do acerto | Rendering | ADR-005, ADR-006 | 🟡 Coberto (Proposed) |
| TR-impacto-004 | impacto-hit-stop-e-reacao.md | Reações forçadas por nível de impacto vs super armor, com camada aditiva para tranco | Animation | ADR-002 | 🟡 Coberto (Proposed) |
| TR-ia-001 | ia-de-inimigos.md | NavMesh da arena assado no Editor, caminho calculado sem mover o ator, NavMesh por zona no 1A | Navigation | GAP | ❌ GAP |
| TR-ia-002 | ia-de-inimigos.md | Percepção (visão, audição, linha de visão) com consultas físicas sem alocação | Navigation | GAP | ❌ GAP |
| TR-ia-003 | ia-de-inimigos.md | Ciclo de decisão a 10 Hz escalonado entre inimigos, com orçamento de CPU para N inimigos | Core | GAP | ❌ GAP |
| TR-ia-004 | ia-de-inimigos.md | Leitura atrasada da ação pública do jogador por consulta ao Frame data | Core | ADR-009 dá as consultas; atraso de leitura sem ADR (ADR-011) | ⚠️ Parcial |
| TR-ia-005 | ia-de-inimigos.md | Gerador aleatório com semente por inimigo, reprodutível dada a mesma cena | Core | GAP | ❌ GAP |
| TR-ia-006 | ia-de-inimigos.md | Arquétipos como definições de catálogo com referências a atributos, equipamento e golpes | Core | ADR-004 | 🟡 Coberto (Proposed) |
| TR-chefes-001 | chefes.md | Fases por ator com limiar de vida, piso de proteção e transição obrigatória no pipeline | Core | ADR-001 | 🟡 Coberto (Proposed) |
| TR-chefes-002 | chefes.md | Hurtboxes de ponto fraco ligadas por janela das fichas e priorizadas na resolução do golpe | Physics | ADR-001, ADR-002 | 🟡 Coberto (Proposed) |
| TR-chefes-003 | chefes.md | Definição de chefe e padrões validados no build (conjunto, fase, ligações) | Core | ADR-004 | 🟡 Coberto (Proposed) |
| TR-chefes-004 | chefes.md | Golpe perigoso com sinal vermelho imbloqueável desde o quadro 0, nunca cortado | Rendering | ADR-006 | 🟡 Coberto (Proposed) |
| TR-loot-001 | loot-desenhado.md | Cálculo de drop no mesmo passo do evento de morte, a partir do equipamento atual | Core | ADR-001 | 🟡 Coberto (Proposed) |
| TR-loot-002 | loot-desenhado.md | Objeto de coleta no mundo com malha Addressable, pool e posicionamento sem atravessar paredes | Core | GAP | ❌ GAP |
| TR-loot-003 | loot-desenhado.md | Sistema de interação/coleta (alcance, cone, prompt, gesto) com Inventário e Equipamento atômicos | Input | GAP (ADR-010 só reserva a camada Interactable) | ❌ GAP |
| TR-loot-004 | loot-desenhado.md | Validação de build do drop_fixo contra o equipamento do chefe e persistência de drops (VS) | Save | ADR-004 (validação); persistência VS sem ADR | ⚠️ Parcial |
| TR-hud-001 | hud-de-combate.md | HUD em UI Toolkit de runtime com um documento por bloco, escala de UI e margens de segurança | UI | ADR-013 | 🟡 Coberto (Proposed) |
| TR-hud-002 | hud-de-combate.md | View models com eventos de Atributos, Dano, Chefes e Câmera, zero alocação por quadro | UI | ADR-008 | 🟡 Coberto (Proposed) |
| TR-hud-003 | hud-de-combate.md | Orçamento de 0,5 ms por quadro e ordem de desenho do overlay em relação ao pós-processamento e aos sinais | UI | ADR-013 (orçamento, ordem dos painéis) + ADR-006 (glifos sob o HUD) | 🟡 Coberto (Proposed) |
| TR-hud-004 | hud-de-combate.md | Acessibilidade de UI (contraste, tamanho de texto, localização de textos) | UI | ADR-013 | 🟡 Coberto (Proposed) |
| TR-audio-001 | audio.md | Serviço de áudio por evento ID, pool de fontes emprestáveis, mixer com barramentos e limite de repetição | Audio | ADR-006 | 🟡 Coberto (Proposed) |
| TR-audio-002 | audio.md | Sinais de combate nunca cortados, com vozes reservadas | Audio | ADR-006 | 🟡 Coberto (Proposed) |
| TR-audio-003 | audio.md | Sons em tempo real (sem efeito de hit-stop), pausa por barramento e snapshots de estado | Audio | ADR-006, ADR-003 | 🟡 Coberto (Proposed) |
| TR-audio-004 | audio.md | Ouvinte híbrido na câmera com atenuação pela distância ao jogador e licença/origem validadas no catálogo | Audio | ADR-006, ADR-004 | 🟡 Coberto (Proposed) |
| TR-camera-005 | camera-e-lock-on.md | Fade do jogador por dither (não alfa) abaixo de dist_fade_jogador, compatível com o estilo pintado e a ordenação de transparência | Rendering | ADR-005 decide o gatilho; shader/material de dither em URP sem ADR | ⚠️ Parcial |
| TR-bootstrap-006 | bootstrap-e-estados-de-jogo.md | Telas de sistema (pausa, carregamento, derrota, erro) navegáveis por teclado e controle, foco inicial definido, textos com folga de 30% para localização, em UiTime | UI | ADR-003 (UiTime, mapa ui) + ADR-013 (tecnologia, foco, +30%) | 🟡 Coberto (Proposed) |
| TR-catalogo-005 | banco-de-dados-de-conteudo.md | chave_nome de localização por definição, com textos em tabela de localização embutida do 6.7, fora da definição | Core | ADR-004 (contrato comum) + ADR-013 (localização embutida do 6.7) | 🟡 Coberto (Proposed) |
| TR-inventario-004 | inventario.md | Tela de inventário do MVP (abas por categoria, foco por teclado e controle, marca de novo, equipar, comparação do atributo principal) alimentada por view model sem alocação | UI | ADR-013 (o equipar depende do ADR-012) | 🟡 Coberto (Proposed) |

## Known Gaps
| TR-ID | Requisito (resumo) | ADR sugerido | Prazo |
|---|---|---|---|
| ~~TR-input-003~~ | Serviço de vibração (MVP, Core) | **Escrito em 2026-12-25:** ADR-015 Vibração do controle (Proposed; só vibração) | Aceitar antes do épico de Input/Impacto |
| TR-input-004 | Remapeamento persistido (VS) | ADR próprio de remapeamento (o ADR-015 ficou só com a vibração) + ADR de save | VS |
| TR-atributos-004 | Persistência de primários (VS) | ADR de Save/load | VS |
| TR-inventario-002 | Seção de save do inventário (VS) | ADR de Save/load | VS |
| TR-equipamento-001, -002, -003, -005 | Religação de malhas, máscara/draw calls, validação de import, ponto de fixação da arma | ADR-012 Equipamento modular | Antes do épico 36 |
| TR-ia-001, -002, -003, -005 | NavMesh (API NavWorld do 6.7), percepção, decisão escalonada e orçamento, RNG com semente | ADR-011 IA | Antes do épico 20 |
| TR-loot-002, -003 | Objeto de coleta em pool; interação/coleta atômica | ADR-014 Interação e coleta | Antes do épico 37 |
| ~~TR-hud-001, -004~~ | HUD em UI Toolkit; acessibilidade e localização | **Escrito em 2026-12-25:** ADR-013 UI de runtime (Proposed; também cobre TR-hud-003, TR-bootstrap-006 e TR-catalogo-005) | Aceitar antes do épico 50 |
| ~~TR-inventario-004~~ | Tela de inventário | **Escrito em 2026-12-25:** ADR-013 (Proposed; o equipar depende do ADR-012) | Aceitar antes do épico 35 (UI) |

Parciais (⚠️): TR-loot-004, TR-ia-004 e TR-camera-005 têm parte do requisito sem ADR. TR-hud-003, TR-bootstrap-006 e TR-catalogo-005 passaram a 🟡 com o ADR-013 (2026-12-25).

## Superseded Requirements
Nenhum. (Os GDDs 3, 5, 15, 58 e 59 foram emendados pelos ADRs depois da linha de base; as emendas mudaram o texto, não a intenção dos requisitos registrados.)
