# Epic: Bootstrap e estados de jogo

> **Layer**: Foundation
> **GDD**: design/gdd/bootstrap-e-estados-de-jogo.md
> **Architecture Module**: 59 Bootstrap (`Realm.Foundation.Bootstrap`)
> **Status**: Ready
> **Stories**: Not yet created — run `/create-stories bootstrap`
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
