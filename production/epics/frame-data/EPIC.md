# Epic: Frame data e arbitragem

> **Layer**: Core
> **GDD**: design/gdd/frame-data-e-arbitragem.md
> **Architecture Module**: 5 Frame data (`Realm.Core.FrameData`, `noEngineReferences`)
> **Status**: Ready
> **Stories**: 32 stories (ver tabela)
> **Manifest Version**: 2026-12-26

## Overview

O Frame data é o juiz do combate. Toda ação jogável tem uma ficha de quadros na definição `acao`, que marca as fases (preparação, ativa, recuperação) e as janelas: acerto, cancelamento, invencibilidade, super armor, giro e sinal de perigo, em quadros de referência de 60 Hz. O épico entrega a leitura dessas janelas a cada passo, pelo tempo de ação do ActionPlayer, e a API de consulta usada por todos ("está invencível?", "o golpe está ativo?", "posso cancelar?"), com intervalos (prev,cur]. A outra metade é a **arbitragem**: jogador (Input) e inimigos (IA) mandam pedidos ao mesmo buffer por ator, e o juiz decide o que entra, na ordem, inclusive pedidos forçados de Dano, Postura e Impacto. As ordens saem ao ActionPlayer só por `IActionCommandSink`.

**Por que assim (ADR-009).** Um juiz único e sem engine (`noEngineReferences`) garante que jogador e IA obedecem às mesmas regras e permite testar a arbitragem inteira em EditMode, sem cena.

**Riscos.** O módulo é LOW por si só (C# puro); o risco HIGH vem dos ADRs de animação, bootstrap e catálogo de que depende. O buffer de 10 quadros e a defesa num botão (toque = parry) são hipóteses a validar no Nível 0.


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-002: Execução de ações e animação por PlayableGraph manual | Janelas avaliadas pelo quadro de referência do relógio de ação do ator | HIGH |
| ADR-003: Bootstrap, passo fixo de simulação e estados de jogo | Ordem fixa do passo de combate (pedidos, animação, locomoção, varredura, pipeline) pelo orquestrador | HIGH |
| ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables | Fichas de quadros (janelas, fases, ligações) validadas no build | HIGH |
| ADR-009: Runtime de arbitragem do Frame data e registro de atores | Buffer de pedidos por ator, aceitação, prioridade no mesmo passo, `forcedNext`/`forcedNow`, API de consulta e canal `CombatStateChanged` | LOW |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-framedata-001 | Janelas avaliadas pelo quadro de referência do relógio de ação, em tempo de ação do ator | ADR-002 ✅ |
| TR-framedata-002 | Ordem fixa do passo de combate (pedidos, animação, locomoção, varredura, pipeline) por orquestrador | ADR-003 ✅ |
| TR-framedata-003 | Validação das fichas de quadros (janelas, fases, ligações) no build | ADR-004 ✅ |
| TR-framedata-004 | Runtime de arbitragem por ator: buffer único, aceitação, prioridade no mesmo passo, pedidos forçados e API de consulta (estado, janelas, quadros restantes) | ADR-009, ADR-002 (C2 resolvido: `IActionCommandSink`) ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/frame-data-e-arbitragem.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Na montagem, o DTO ActionFrameData vira uma ficha de runtime imutável com janelas ordenadas, bitmask e ligações resolvidas | Logic | Ready | ADR-009 |
| 002 | O nascimento de um ator o deixa Livre com buffer e forçados vazios, e a liberação zera o slot sem alocar | Logic | Ready | ADR-009 |
| 003 | Depois do Tick, prevFrame e curFrame vêm do relógio de ação do ator, com base −1 após uma troca de ação | Logic | Ready | ADR-009 |
| 004 | Em Livre, o pedido do buffer é aceito na etapa 2 e o fim natural da ação devolve o ator a Livre | Logic | Ready | ADR-009 |
| 005 | Numa esquiva com invencibilidade [2, 18], "invencível?" responde não no 1, sim do 2 ao 18 e não no 19 | Logic | Ready | ADR-009 |
| 006 | Com invencibilidade [5, 5] e o passo pulando do quadro 4 para o 7, o acerto avaliado nesse passo é invencível | Logic | Ready | ADR-009 |
| 007 | Com hit-stop de 0.1 s no quadro 10 de uma janela [8, 14], a janela fica ativa no hit-stop e termina no quadro 14 do tempo da ação | Logic | Ready | ADR-002 |
| 008 | Esquiva pedida no quadro 12 do fraco_2 com cancelamento_defesa [16, 30] sai no 16; com o cancelamento em [24, 30], expira no 23 | Logic | Ready | ADR-009 |
| 009 | Fraco e depois esquiva antes da janela fazem sair só a esquiva; fraco pedido duas vezes faz sair um único fraco_2 | Logic | Ready | ADR-009 |
| 010 | Um pedido no buffer com idade 5 continua com idade 5 depois de um hit-stop de 0.2 s | Logic | Ready | ADR-009 |
| 011 | Com a ligação fraco_1 → fraco_2 em [16, 26], fraco pedido no quadro 18 faz o 4 receber acao.guerreiro.fraco_2 com flag de cancelamento | Logic | Ready | ADR-009 |
| 012 | Um pedido voluntário que chega em Postura quebrada ou Morto é descartado na chegada, sem entrar no buffer | Logic | Ready | ADR-009 |
| 013 | Um forçado recebido num passo é aplicado no passo seguinte pela matriz de transição, com PlayAction antes de gravar o estado | Logic | Ready | ADR-009 |
| 014 | No mesmo passo, a reação forçada vence a esquiva aceitável no buffer, e a quebra de postura vence a reação | Logic | Ready | ADR-009 |
| 015 | Com super armor nível 2, o 5 informa nível 2 ao Impacto, e a quebra de postura é aplicada mesmo com super armor | Logic | Ready | ADR-009 |
| 016 | Dois atores que se acertam no mesmo passo entram os dois em Reagindo no passo seguinte, em qualquer ordem de processamento | Logic | Ready | ADR-009 |
| 017 | Com vel_giro 540°/s e alvo a 40°, o golpe gira 9° num passo de 1/60 s na preparação e 0° na fase ativa | Logic | Ready | ADR-009 |
| 018 | Numa ação sem janela de mobilidade, HasMobility é falso com o movimento pressionado, e o ator só se move pelo root motion | Logic | Ready | ADR-009 |
| 019 | Numa ação imbloqueável com sinal [0, 20], o pedido de sinal sai no quadro 0 com fim no 20, no mesmo passo para VFX e Áudio | Logic | Ready | ADR-009 |
| 020 | WouldAccept responde pela F2 o mesmo que a etapa 2 decidiria, sem mudar estado nem buffer | Logic | Ready | ADR-009 |
| 021 | No quadro 10 de uma ação com cancelamento_defesa em 20, "quantos quadros até poder esquivar?" responde 10 | Logic | Ready | ADR-009 |
| 022 | Um inimigo e o jogador com as mesmas fichas e os mesmos pedidos recebem decisões idênticas da arbitragem | Logic | Ready | ADR-009 |
| 023 | Para fraco_1 (fim 34, contato 12) e reação leve de 28, a ferramenta calcula vantagem +6 e classifica as ligações em 16, 22 e 26 | Logic | Ready | ADR-009 |
| 024 | Cada mudança de estado de combate publica um CombatStateChanged entregue na subetapa 6b | Logic | Ready | ADR-009 |
| 025 | Quando PlayAction devolve IgnoredDead ou UnknownAction, o pedido é descartado, o estado não muda e o motivo vai ao IDiagnosticSink | Logic | Ready | ADR-009 |
| 026 | Janela fora da ação e imbloqueável sem sinal bloqueiam o build, e sinal depois do início da ativa gera aviso | Logic | Ready | ADR-004 |
| 027 | No SimulationLoop real, a esquiva apertada no quadro 12 do fraco_2 sai no passo em que o quadro chega a 16, a 60 e a 20 fps | Integration | Ready | ADR-003 |
| 028 | A etapa 2 de arbitragem com 20 atores custa no máximo 0,15 ms por passo em player de desenvolvimento, Mono e IL2CPP | Integration | Ready | ADR-009 |
| 029 | Mil passos de arbitragem com buffer, forçados e consultas não alocam memória gerenciada | Logic | Ready | ADR-009 |
| 030 | A mesma sequência gravada de pedidos produz as mesmas ordens de PlayAction, na mesma ordem de slot, em 100 execuções e com a criação permutada | Logic | Ready | ADR-009 |
| 031 | O painel do Frame data mostra, por ator, fases e janelas coloridas, o quadro atual, o pedido no buffer com idade e o último pedido aceito ou descartado | UI | Ready | ADR-007 |
| 032 | `GetPhase` devolve a `ActionPhase` do ator (Preparação, Ativa, Recuperação ou None) calculada da ficha e de `curFrame`, sem mudar estado | Logic | Ready | ADR-009 |

**Ordem de execução:** a numeração segue o brief (base, bordas, desempenho, UI), mas a story 028 (verificação 1 do ADR-009, custo ≤ 0,15 ms) roda **logo depois da 004**, a primeira em que a arbitragem roda, e é reexecutada quando 008 e 013 fecham.
