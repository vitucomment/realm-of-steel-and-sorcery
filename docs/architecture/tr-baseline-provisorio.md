# Baseline provisória de requisitos técnicos (TR) dos 22 GDDs do MVP

Rascunho de 2026-12-24. IDs provisórios, ainda não registrados em docs/architecture/tr-registry.yaml. Coberturas avaliadas contra ADR-001 a ADR-006; atualizadas para ADR-009 e ADR-010 em 2026-12-24 (arquitetura v1.3).

- Total de requisitos: 89
- Cobertos: 64
- GAP: 25

| Req ID (provisional) | GDD | Requisito (uma linha, português do Brasil) | Domínio | Cobertura |
|---|---|---|---|---|
| TR-bootstrap-001 | bootstrap-e-estados-de-jogo | Cena persistente com raiz de composição, ordem de serviços por dados, injeção sem singleton estático e sem depender de domain reload | Core | ADR-003 |
| TR-bootstrap-002 | bootstrap-e-estados-de-jogo | Dono único do estado global: máquina de estados com fila de transições com prioridade e pausa como modificador por pedidos | Core | ADR-003 |
| TR-bootstrap-003 | bootstrap-e-estados-de-jogo | Dois relógios (tempo de jogo e tempo real de UI), escala de tempo com dono único e passo manual de 1/60 s | Core | ADR-003 |
| TR-bootstrap-004 | bootstrap-e-estados-de-jogo | Transição de cena aditiva com participantes de prontidão, tela mínima e timeout, preparada para ganchos de save | Core | ADR-003 |
| TR-bootstrap-005 | bootstrap-e-estados-de-jogo | Mapas de ação do Input System ativados por estado, sem teclas da pausa nem apertos antigos no buffer | Input | ADR-003 |
| TR-catalogo-001 | banco-de-dados-de-conteudo | Definições com ID estável, somente leitura em jogo, validadas antes do build com bloqueio | Core | ADR-004 |
| TR-catalogo-002 | banco-de-dados-de-conteudo | Consulta por ID, tipo e tag em tempo constante, handles resolvidos uma vez, sem alocação no combate | Core | ADR-004 |
| TR-catalogo-003 | banco-de-dados-de-conteudo | Assets pesados fora do catálogo (referência Addressables) e metadados carregados no boot | Core | ADR-004 |
| TR-catalogo-004 | banco-de-dados-de-conteudo | Recarga validada do catálogo entre passos e tabela de apelidos/aposentados para migrar saves | Save | ADR-004 |
| TR-animacao-001 | controlador-de-animacao | Relógio de ação por ator em tempo de jogo, com velocidade local por pedidos (menor vence), única fonte de tempo do combate | Animation | ADR-002 |
| TR-animacao-002 | controlador-de-animacao | Eventos de quadro nunca pulados (intervalo absoluto, inclusive em loop e com queda de quadros) | Animation | ADR-002 |
| TR-animacao-003 | controlador-de-animacao | Root motion XZ e giro Y extraído por passo e entregue como delta à Locomoção | Animation | ADR-002 |
| TR-animacao-004 | controlador-de-animacao | Tempo, eventos e root motion continuam fora da tela; só a pose é pulada; orçamento de 2,0 ms | Animation | ADR-002 |
| TR-animacao-005 | controlador-de-animacao | Esqueleto Humanoid compartilhado e Generic próprio, camada aditiva de reação e IK de pés desligável | Animation | ADR-002 |
| TR-camera-001 | camera-e-lock-on | Câmera própria com órbita em tempo real e seguimento em tempo de jogo, rodando após a interpolação visual | Core | ADR-005 |
| TR-camera-002 | camera-e-lock-on | Registro de candidatos de lock-on com pontuação, troca, transferência e quebra por linha de visão | Core | ADR-005 |
| TR-camera-003 | camera-e-lock-on | Colisão por varredura em esfera sem alocação, com retorno lento, e yaw publicado ao Input | Physics | ADR-005 |
| TR-camera-004 | camera-e-lock-on | Serviço de tremor com teto e escala, e publicação do alvo travado a HUD, Frame data e Locomoção | Core | ADR-005 |
| TR-vfx-001 | vfx-e-particulas | Efeitos por ID com âncora, pool pré-aquecido sem criar/destruir na luta e devolução ao sair da cena | Rendering | ADR-006 |
| TR-vfx-002 | vfx-e-particulas | Orçamento de custo e de partículas por quadro com reservas e descarte por prioridade | Rendering | ADR-006 |
| TR-vfx-003 | vfx-e-particulas | Sinais de combate em renderizador dedicado, sem oclusão, tamanho mínimo, nunca cortados | Rendering | ADR-006 |
| TR-vfx-004 | vfx-e-particulas | Efeitos presos ao ator avançam com a velocidade efetiva dele (congelam no hit-stop) | Rendering | ADR-006, ADR-002 |
| TR-framedata-001 | frame-data-e-arbitragem | Janelas avaliadas pelo quadro de referência do relógio de ação, em tempo de ação do ator | Core | ADR-002 |
| TR-framedata-002 | frame-data-e-arbitragem | Ordem fixa do passo de combate (pedidos, animação, locomoção, varredura, pipeline) por orquestrador | Core | ADR-003 |
| TR-framedata-003 | frame-data-e-arbitragem | Validação das fichas de quadros (janelas, fases, ligações) no build | Core | ADR-004 |
| TR-framedata-004 | frame-data-e-arbitragem | Runtime de arbitragem por ator: buffer único, aceitação, prioridade no mesmo passo, pedidos forçados e API de consulta (estado, janelas, quadros restantes) | Core | ADR-009 (Proposed) |
| TR-input-001 | input-e-controlador-do-jogador | Leitura exclusiva pelo Input System, com mapas gameplay/interface/debug e troca automática de esquema | Input | ADR-003 |
| TR-input-002 | input-e-controlador-do-jogador | Reconhecedor de gestos em tempo real de UI, entregando pedidos por carimbo de tempo no mesmo passo | Input | ADR-003 |
| TR-input-003 | input-e-controlador-do-jogador | Serviço de vibração do controle com escala configurável e pedidos de outros sistemas | Input | GAP |
| TR-input-004 | input-e-controlador-do-jogador | Remapeamento por rebinding com sobrescritas persistidas, tratamento de controle desconectado | Input | GAP |
| TR-locomocao-001 | locomocao | Cápsula cinemática (CharacterController) movida só dentro do passo fixo de 60 Hz, estável a 30/60 Hz de render | Physics | ADR-003 |
| TR-locomocao-002 | locomocao | Aplicação do delta de root motion com colisão e publicação de velocidade/regime ao animador | Physics | ADR-002 |
| TR-locomocao-003 | locomocao | Colisão entre atores, separação suave e matriz de camadas físicas (cenário, atores, hurtboxes, câmera) | Physics | ADR-010 (Proposed) |
| TR-locomocao-004 | locomocao | Empurrões externos com decaimento aplicados em qualquer regime | Physics | ADR-010 (Proposed) |
| TR-atributos-001 | atributos-modificadores-e-recursos | Ficha por ator com modificadores (plano/percentual/multiplicador), cache com chaves sujas e leitura no instante | Core | GAP |
| TR-atributos-002 | atributos-modificadores-e-recursos | Recursos (vida, mana, postura) com API alterar(delta, fonte), limites e eventos de mudança | Core | GAP |
| TR-atributos-003 | atributos-modificadores-e-recursos | Catálogo de atributos e arquétipos como definições do banco, injetadas sem estático | Core | ADR-004 |
| TR-atributos-004 | atributos-modificadores-e-recursos | Persistência de primários e reconstrução de modificadores pelas fontes (VS) | Save | GAP |
| TR-inventario-001 | inventario | Instâncias de item com ID estável nunca reaproveitado, consulta sem alocação e eventos para view model | Core | GAP |
| TR-inventario-002 | inventario | Seção de save própria com versão de formato e IDs migráveis por apelidos (VS) | Save | GAP |
| TR-inventario-003 | inventario | Abertura da tela pausa o jogo por pedido com motivo e bloqueia input de gameplay | UI | ADR-003 |
| TR-debug-001 | debug-e-balanceamento | Código de debug em assembly condicional, ausente do build final | Core | GAP |
| TR-debug-002 | debug-e-balanceamento | Passo único de simulação sob pausa exclusiva e escala de tempo via Bootstrap | Core | ADR-003 |
| TR-debug-003 | debug-e-balanceamento | Recarga a quente de definições com validação, sem afetar ações em curso | Core | ADR-004 |
| TR-debug-004 | debug-e-balanceamento | Painéis e gizmos lendo view models de debug de cada sistema, com teto de custo e sem custo desligado | Core | GAP |
| TR-dano-001 | dano-e-pipeline-de-acerto | Lote síncrono de acertos por passo, ordenação determinística e estágios em ordem fixa | Core | ADR-001 |
| TR-dano-002 | dano-e-pipeline-de-acerto | Um acerto por golpe e alvo (conjunto consumido), IDs de golpe atribuídos antes das consultas | Core | ADR-001 |
| TR-dano-003 | dano-e-pipeline-de-acerto | Morte no lote, derrota prevalece na morte simultânea, sem inserção de dano por assinantes | Core | ADR-001, ADR-003 |
| TR-dano-004 | dano-e-pipeline-de-acerto | Evento acerto resolvido entregue uma vez a HUD, VFX, Áudio e IA, sem alocação e com diagnóstico de lote cheio | Core | ADR-001, ADR-006 |
| TR-equipamento-001 | equipamento-modular-visivel | Malhas de peça skinned religadas aos ossos do esqueleto de referência pelo nome, sem custo por quadro | Rendering | GAP |
| TR-equipamento-002 | equipamento-modular-visivel | Máscara de corpo e combinação de peças com orçamento de draw calls e memória por personagem | Rendering | GAP |
| TR-equipamento-003 | equipamento-modular-visivel | Validação no import de malhas (ossos, linhas de corte, triângulos) por ferramenta de Editor | Rendering | GAP |
| TR-equipamento-004 | equipamento-modular-visivel | Pré-carga Addressables das malhas da cena antes de Jogando, via prontidão | Core | ADR-003, ADR-004 |
| TR-equipamento-005 | equipamento-modular-visivel | Arma presa por ponto de fixação com ossos de hitbox acessíveis ao esqueleto de combate | Animation | GAP |
| TR-ataque-001 | ataque-corpo-a-corpo | Varredura de hitboxes da pose anterior à atual com subpassos, após a locomoção e antes do pipeline | Physics | ADR-001, ADR-002, ADR-003 |
| TR-ataque-002 | ataque-corpo-a-corpo | Hurtboxes e hitboxes como volumes presos a ossos, com hurtbox de ponto fraco ligável por janela | Physics | ADR-002, ADR-001 |
| TR-ataque-003 | ataque-corpo-a-corpo | Conjuntos de golpes (grafo de combo, técnicas) como definições validadas no build | Core | ADR-004 |
| TR-defesa-001 | defesa-esquiva-parry-e-bloqueio | Avaliador do estágio 2 (parry/bloqueio) por janela e arco, pulado por golpes imbloqueáveis | Core | ADR-001 |
| TR-defesa-002 | defesa-esquiva-parry-e-bloqueio | Esquiva gasta o golpe (golpe_id consumido por alvo) sem dano tardio na janela | Core | ADR-001 |
| TR-defesa-003 | defesa-esquiva-parry-e-bloqueio | Soltura de guarda consumida após os contatos e pedidos forçados arbitrados no passo seguinte | Core | ADR-001 |
| TR-postura-001 | postura | Postura como recurso dos Atributos, alterada só pela API, com regeneração em tempo de jogo | Core | ADR-003 |
| TR-postura-002 | postura | Quebra emite pedido forçado ao Frame data, com Morte vencendo no mesmo acerto | Core | ADR-001 |
| TR-postura-003 | postura | Estado de postura por ator sem estático, resetado ao recarregar a arena | Core | GAP |
| TR-impacto-001 | impacto-hit-stop-e-reacao | Hit-stop local por pedido de velocidade ao animador, sem parar o mundo | Animation | ADR-002 |
| TR-impacto-002 | impacto-hit-stop-e-reacao | Lentidão global no golpe final de chefe via pedido ao Bootstrap | Core | ADR-003 |
| TR-impacto-003 | impacto-hit-stop-e-reacao | Pedidos de tremor à câmera e de efeitos a VFX/Áudio no mesmo passo do acerto | Rendering | ADR-005, ADR-006 |
| TR-impacto-004 | impacto-hit-stop-e-reacao | Reações forçadas por nível de impacto vs super armor, com camada aditiva para tranco | Animation | ADR-002 |
| TR-ia-001 | ia-de-inimigos | NavMesh da arena assado no Editor, caminho calculado sem mover o ator, NavMesh por zona no 1A | Navigation | GAP |
| TR-ia-002 | ia-de-inimigos | Percepção (visão, audição, linha de visão) com consultas físicas sem alocação | Navigation | GAP |
| TR-ia-003 | ia-de-inimigos | Ciclo de decisão a 10 Hz escalonado entre inimigos, com orçamento de CPU para N inimigos | Core | GAP |
| TR-ia-004 | ia-de-inimigos | Leitura atrasada da ação pública do jogador por consulta ao Frame data | Core | GAP |
| TR-ia-005 | ia-de-inimigos | Gerador aleatório com semente por inimigo, reprodutível dada a mesma cena | Core | GAP |
| TR-ia-006 | ia-de-inimigos | Arquétipos como definições de catálogo com referências a atributos, equipamento e golpes | Core | ADR-004 |
| TR-chefes-001 | chefes | Fases por ator com limiar de vida, piso de proteção e transição obrigatória no pipeline | Core | ADR-001 |
| TR-chefes-002 | chefes | Hurtboxes de ponto fraco ligadas por janela das fichas e priorizadas na resolução do golpe | Physics | ADR-001, ADR-002 |
| TR-chefes-003 | chefes | Definição de chefe e padrões validados no build (conjunto, fase, ligações) | Core | ADR-004 |
| TR-chefes-004 | chefes | Golpe perigoso com sinal vermelho imbloqueável desde o quadro 0, nunca cortado | Rendering | ADR-006 |
| TR-loot-001 | loot-desenhado | Cálculo de drop no mesmo passo do evento de morte, a partir do equipamento atual | Core | ADR-001 |
| TR-loot-002 | loot-desenhado | Objeto de coleta no mundo com malha Addressable, pool e posicionamento sem atravessar paredes | Core | GAP |
| TR-loot-003 | loot-desenhado | Sistema de interação/coleta (alcance, cone, prompt, gesto) com Inventário e Equipamento atômicos | Input | GAP |
| TR-loot-004 | loot-desenhado | Validação de build do drop_fixo contra o equipamento do chefe e persistência de drops (VS) | Save | ADR-004 |
| TR-hud-001 | hud-de-combate | HUD em UI Toolkit de runtime com um documento por bloco, escala de UI e margens de segurança | UI | GAP |
| TR-hud-002 | hud-de-combate | View models com eventos de Atributos, Dano, Chefes e Câmera, zero alocação por quadro | UI | GAP |
| TR-hud-003 | hud-de-combate | Orçamento de 0,5 ms por quadro e ordem de desenho do overlay em relação ao pós-processamento e aos sinais | UI | GAP |
| TR-hud-004 | hud-de-combate | Acessibilidade de UI (contraste, tamanho de texto, localização de textos) | UI | GAP |
| TR-audio-001 | audio | Serviço de áudio por evento ID, pool de fontes emprestáveis, mixer com barramentos e limite de repetição | Audio | ADR-006 |
| TR-audio-002 | audio | Sinais de combate nunca cortados, com vozes reservadas | Audio | ADR-006 |
| TR-audio-003 | audio | Sons em tempo real (sem efeito de hit-stop), pausa por barramento e snapshots de estado | Audio | ADR-006, ADR-003 |
| TR-audio-004 | audio | Ouvinte híbrido na câmera com atenuação pela distância ao jogador e licença/origem validadas no catálogo | Audio | ADR-006, ADR-004 |

## GAPs agrupados

**1. Atributos, recursos e view models (Core)** (candidato a ADR): TR-atributos-001, -002, -004, TR-postura-003, TR-inventario-001. Estrutura da ficha com modificadores e cache, API de recursos, padrão de eventos/view models de gameplay (inclusive zero alocação).

**2. Navegação, percepção e orçamento de IA**: TR-ia-001 a -005. NavMesh por arena/zona, consultas de percepção, escalonamento de decisão, leitura atrasada do jogador, RNG com semente.

**3. Runtime de arbitragem do Frame data**: TR-framedata-004. Buffer, aceitação, prioridade, pedidos forçados e API de consulta (consumida por IA, Input, Locomoção, HUD). Pode entrar no ADR de ação/combate ou ser ADR próprio.

**4. HUD em UI Toolkit**: TR-hud-001 a -004. Documentos por bloco, bindings de view model, orçamento, ordem de desenho com pós-processamento e sinais, acessibilidade e localização.

**5. Equipamento modular, malhas e arma**: TR-equipamento-001, -002, -003, -005. Skinned meshes religados por nome de osso, máscara de corpo, orçamento de draw calls/memória, ferramenta de validação de import, ponto de fixação da arma e ossos de hitbox.

**6. Física e camadas de colisão**: TR-locomocao-003, -004. Matriz de camadas (cenário, atores, hurtboxes, câmera, coleta), separação entre cápsulas, empurrões.

**7. Persistência e save (VS)**: TR-atributos-004, TR-inventario-002, TR-input-004 (rebinding). Formato versionado por seção, migração por apelidos, ganchos do Bootstrap.

**8. Ferramentas de debug e build condicional**: TR-debug-001, -004. Assembly só de desenvolvimento, view models de debug, gizmos e custo.

**9. Interação, coleta e drops no mundo**: TR-loot-002, -003. Objetos de coleta, pool, prompt, cone e atomicidade Inventário+Equipamento.

**10. Vibração do controle**: TR-input-003. Pequeno; pode ser absorvido por um ADR de input/dispositivos junto com o rebinding.
