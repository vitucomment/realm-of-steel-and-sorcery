# Epic: Bootstrap e estados de jogo

> **Layer**: Foundation
> **GDD**: design/gdd/bootstrap-e-estados-de-jogo.md
> **Architecture Module**: 59 Bootstrap (`Realm.Foundation.Bootstrap`)
> **Status**: Ready
> **Stories**: 32 stories (ver tabela)
> **Manifest Version**: 2026-12-25

## Overview

Este épico liga o jogo e decide em que modo ele está. Ele sobe a cena persistente que nunca é descarregada e inicializa os serviços dos outros sistemas na ordem fixa definida em dados (`BootstrapConfig`). Depois leva o jogador à arena do MVP. A partir daí o Bootstrap é o único dono do estado de jogo global (Inicialização, Carregando, Jogando, Derrota, Encerrando e Erro; o Menu principal entra no Vertical Slice), dos pedidos de pausa, da escala de tempo e do laço de simulação de passo fixo, com a interpolação visual e o `GameTimeBridge`. Toda troca de cena passa por ele, com fade e tela de carregamento.

O registro de atores e o `ArenaSpawner` ficaram no épico `atores`, separado deste pela revisão PR-EPIC: o Bootstrap é o caminho crítico de tudo e não deve carregar mais um módulo.

**Por que assim (ADR-003).** O passo manual de 1/60 s com dois relógios separa o tempo do combate do tempo da interface. Com isso a pausa congela o mundo no mesmo quadro e o hit-stop não afeta menus. A raiz de composição sem estático aguenta o Play Mode sem recarga de domínio, padrão do 6.6+.

**Riscos.** HIGH: Play Mode sem domain reload (6.6+) e Input System como pacote do núcleo (6.7). `Physics.simulationMode`/`SyncTransforms` e `RuntimeInitializeOnLoadMethod` estão marcados "verificar" na arquitetura. Este épico vem primeiro, porque todo outro módulo se registra no laço dele.


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-003: Bootstrap, passo fixo de simulação e estados de jogo | Cena persistente com raiz de composição, passo manual de 1/60 s, dois relógios, máquina de estados com fila de transições e pausa por pedidos | HIGH |
| ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes | Um assembly por módulo, Abstractions sem engine, injeção sem singleton estático | MEDIUM |
| ADR-013: UI de runtime: HUD, telas de sistema e inventário | Telas de sistema (pausa, carregamento, derrota, erro) em UI Toolkit de runtime, foco inicial e folga de 30% para localização | MEDIUM |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-bootstrap-001 | Cena persistente com raiz de composição, ordem de serviços por dados, injeção sem singleton estático e sem depender de domain reload | ADR-003, ADR-007 ✅ |
| TR-bootstrap-002 | Dono único do estado global: máquina de estados com fila de transições com prioridade e pausa como modificador por pedidos | ADR-003 ✅ |
| TR-bootstrap-003 | Dois relógios (tempo de jogo e tempo real de UI), escala de tempo com dono único e passo manual de 1/60 s | ADR-003 ✅ |
| TR-bootstrap-004 | Transição de cena aditiva com participantes de prontidão, tela mínima e timeout, preparada para ganchos de save | ADR-003 ✅ |
| TR-bootstrap-005 | Mapas de ação do Input System ativados por estado, sem teclas da pausa nem apertos antigos no buffer | ADR-003 ✅ |
| TR-bootstrap-006 | Telas de sistema (pausa, carregamento, derrota, erro) navegáveis por teclado e controle, foco inicial definido, textos com folga de 30% para localização, em UiTime | ADR-003 (UiTime, mapa ui) + ADR-013 (tecnologia, foco, +30%) ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/bootstrap-e-estados-de-jogo.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Carregar cena e morte do jogador no mesmo quadro levam a Derrota, com a carga descartada e registrada | Logic | Ready | ADR-003 |
| 002 | Com pausa pedida pelo menu e pela perda de foco, a volta do foco deixa o jogo pausado até o menu fechar | Logic | Ready | ADR-003 |
| 003 | Pedido de pausa em Carregando, Derrota ou Menu principal é descartado e pedidos_pausa continua 0 | Logic | Ready | ADR-003 |
| 004 | A escala F1 vale 0,1 com lentidões 0,1 e 0,5, sobe ao piso 0,05 com pedido 0,0 e é 0 com pausa ativa | Logic | Ready | ADR-003 |
| 005 | Uma lentidão de 0,2 s pausada aos 0,1 s por 5 s continua por mais 0,1 s ao despausar | Logic | Ready | ADR-003 |
| 006 | O SimulationLoop executa Tick(1/60) pelo acumulador double, na ordem das etapas 0 a 6b, com teto de passos e descarte do excesso | Logic | Ready | ADR-003 |
| 007 | O orquestrador do LateUpdate chama as etapas 1 a 7 na ordem fixa, com alpha na interpolação e flush só quando nenhum passo rodou | Logic | Ready | ADR-003 |
| 008 | Em Jogando com pausa só de debug, F5 injeta um passo de 1/60 s sem liberar gameplay; com perda de foco junto, F5 não avança nem deixa pedido | Logic | Ready | ADR-003 |
| 009 | Um teste de varredura não encontra escrita direta na escala de tempo da engine fora do Bootstrap | Logic | Ready | ADR-003 |
| 010 | Com a ordem 6 → 1 → 52 → 56 na configuração, os serviços inicializam nessa ordem, registrada no log, e o estado vai para Carregando | Integration | Ready | ADR-003, ADR-007 |
| 011 | Um serviço obrigatório que falha leva a Erro com o nome do serviço, sem carregar cena de jogo | Logic | Ready | ADR-003 |
| 012 | Uma sessão de Play Mode terminada com pausa ativa começa a seguinte, sem recarga de domínio, com pedidos_pausa = 0 e escala 1 | Integration | Ready | ADR-003 |
| 013 | No Editor, apertar Play em qualquer cena inicia pela cena Bootstrap, que depois carrega a cena aberta | Integration | Ready | ADR-003 |
| 014 | Com cena_inicial = arena, ao fim da inicialização a arena é a cena carregada e o estado é Jogando | Integration | Ready | ADR-003 |
| 015 | Um serviço opcional que falha gera aviso no log e o estado chega a Jogando | Logic | Ready | ADR-003 |
| 016 | Cargas de 0, 0,3 e 0,5 s transitam em 0,85, 1,15 e 1,35 s sem tela; carga de 0,6 s com tela visível em 0,5 ou 0,55 s a mostra por 1,0 s e transita em 2,35 ou 2,40 s | Logic | Ready | ADR-003 |
| 017 | Dois pedidos Carregar cena (A, depois B) em Carregando resultam em só B carregada ao fim da carga atual | Logic | Ready | ADR-003 |
| 018 | Encerrar em Carregando espera a carga terminar (ou estourar o timeout) antes de entrar em Encerrando | Logic | Ready | ADR-003 |
| 019 | Um participante de prontidão que nunca responde leva a Erro aos 10 s (± 1 quadro), com o nome dele no log | Logic | Ready | ADR-003 |
| 020 | Um pedido para cena inexistente leva a Erro "Cena desconhecida" sem carregar nada | Logic | Ready | ADR-003 |
| 021 | Com um ouvinte de encerramento de 10 s e timeout_encerramento = 5 s, o processo fecha aos 5 s (± 1 quadro) | Logic | Ready | ADR-003 |
| 022 | Na tela de derrota, "continuar" em 1,0 s é ignorado, em 1,6 s começa a recarga, e sem aperto a recarga começa em 2,5 s | Logic | Ready | ADR-003 |
| 023 | O GameStateMachine ativa os mapas gameplay, ui, sistema e debug por estado a partir de dados, com o mapa ui ligado só com tela aberta | Integration | Ready | ADR-003 |
| 024 | O GameTimeBridge é o único escritor de velocidade e pausa em VFX Graph, ParticleSystem, PlayableDirector e áudio de mundo, a cada quadro | Integration | Ready | ADR-003 |
| 025 | Jogador e chefe morrendo no mesmo quadro levam a Derrota e, após a recarga, o chefe está vivo e não há drop na arena | Integration | Ready | ADR-003 |
| 026 | Ataque apertado durante a pausa não dispara ao despausar, e uma esquiva já no buffer antes da pausa sai ao despausar | Integration | Ready | ADR-003 |
| 027 | No meio de uma esquiva, Esc para o personagem no mesmo quadro e, ao despausar, ele continua sem salto | Visual/Feel | Ready | ADR-003 |
| 028 | Captura retida da tela de carregamento, com indicador discreto sobre fundo escuro e véu do fade, navegável e com folga de 30% | UI | Ready | ADR-013 |
| 029 | Captura retida do menu de pausa, com a cena congelada visível e escurecida por trás, foco inicial em Continuar e folga de 30% | UI | Ready | ADR-013 |
| 030 | Captura retida da tela de derrota, dessaturada, com vinheta e sem vermelho, texto central sobre a cena e dica "Continuar" depois de t_derrota_min | UI | Ready | ADR-013 |
| 031 | Captura retida da tela de erro, com a mensagem nomeando o serviço ou a cena, Tentar de novo e Sair, foco inicial definido e folga de 30% | UI | Ready | ADR-013 |
| 032 | A extensão Realm.Foundation.Bootstrap.DevTools mostra o painel Estado de jogo e liga os comandos tempo, recarregar_arena, cena inicial e passo, só em Editor e build de desenvolvimento | Integration | Ready | ADR-007 |
