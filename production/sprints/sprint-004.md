# Sprint 4 · M1

Compor o jogo pela cena Bootstrap, fechar os casos de carga e encerramento e ligar o registro de atores ao laço.

Janela de referência de 2026-12-26 a 2027-01-08. Ordem por dependência.

## Entregas

### [bootstrap-008](../../production/epics/bootstrap/story-008-passo-manual-de-debug.md) · 0.5 d · bootstrap-006, bootstrap-002

Em Jogando, pausar apenas por debug. F5 injeta um passo de 1/60 s sem liberar gameplay. Com perda de foco simultânea, F5 não avança nem deixa pedido para a volta do foco

### [bootstrap-009](../../production/epics/bootstrap/story-009-varredura-de-escrita-na-escala.md) · 0.5 d · estrutura-008

**GIVEN** um sistema qualquer, **WHEN** ele tenta mudar a escala de tempo da engine por fora do Bootstrap, **THEN** um teste de varredura do código não encontra nenhuma escrita direta em `Time.timeScale` fora do Bootstrap, nem nenhuma escrita em `Time.fixedDeltaTime` em lugar nenhum, inclusive no Bootstrap (decisão 17 do lote do TD)

### [bootstrap-017](../../production/epics/bootstrap/story-017-vaga-unica-de-espera-na-carga.md) · 0.5 d · bootstrap-001

**GIVEN** o estado Carregando, **WHEN** chegam dois pedidos Carregar cena (A, depois B), **THEN** ao fim da carga atual só B é carregada

### [bootstrap-018](../../production/epics/bootstrap/story-018-encerrar-durante-carregando.md) · 0.5 d · bootstrap-017

**GIVEN** o estado Carregando, **WHEN** chega Encerrar, **THEN** a carga termina (ou estoura o timeout) antes de entrar em Encerrando

### [bootstrap-010](../../production/epics/bootstrap/story-010-composicao-e-ordem-de-inicializacao.md) · 2.5 d · bootstrap-001, 006, 007, estrutura-008

**GIVEN** a configuração com a ordem 6 → 1 → 52 → 56, **WHEN** o jogo inicia, **THEN** os serviços inicializam exatamente nessa ordem (registrada no log) e o estado vai para Carregando

### [bootstrap-011](../../production/epics/bootstrap/story-011-servico-obrigatorio-falha.md) · 0.5 d · bootstrap-010

**GIVEN** um serviço obrigatório configurado para falhar, **WHEN** o jogo inicia, **THEN** o estado vai para Erro, a mensagem nomeia o serviço e nenhuma cena de jogo é carregada

### [bootstrap-012](../../production/epics/bootstrap/story-012-zerar-estado-sem-recarga-de-dominio.md) · 1 d · bootstrap-010, bootstrap-002

**GIVEN** uma sessão de Play Mode que terminou com a pausa ativa, **WHEN** o Play Mode é iniciado de novo sem recarga de domínio, **THEN** pedidos_pausa = 0 e a escala de tempo = 1

### [bootstrap-013](../../production/epics/bootstrap/story-013-play-pela-cena-bootstrap.md) · 0.5 d · bootstrap-010

No Editor, apertar Play com uma cena de conteúdo aberta inicia pela cena Bootstrap e, depois da inicialização, carrega a cena que estava aberta no lugar de `cena_inicial`

### [bootstrap-014](../../production/epics/bootstrap/story-014-primeira-cena-por-dados.md) · 1 d · bootstrap-010, bootstrap-013

**GIVEN** `cena_inicial` = arena, **WHEN** a inicialização termina, **THEN** a arena é a cena carregada e o estado é Jogando

### [atores-012](../../production/epics/atores/story-012-pre-passo-no-tick-e-no-late-update.md) · 1 d · atores-009, bootstrap-006, 007, 010

Em PlayMode, com a arena carregada, um nascimento pedido entre passos é aplicado antes da etapa 1 do próximo `Tick`; com o jogo pausado (nenhum passo no quadro), o mesmo pedido é aplicado no `LateUpdate`, depois do flush dos canais de passo e antes do despachante, e o `ActorGenerationStore` é o mesmo objeto do contexto persistente entre duas cargas da arena

## Capacidade e riscos

**Mudança de escopo (2026-12-25):** atores-012 exige a arena carregada pelo SceneContext, que nasce na bootstrap-014 (e esta depende da 013). As duas entraram antes da atores-012; o sprint passa a 8,5 dias estimados.

7.0 dias estimados. Risco alto em bootstrap-010 (composição, linker IL2CPP, descoberta de IDevInstaller). 017 e 018 entram antes da 010 com transicionador falso; a ligação com a cena real fica para bootstrap-014.

## Conclusão

Testes, revisão, evidência, smoke e aprovação de QA.
