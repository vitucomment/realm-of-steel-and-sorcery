# Epic: Input e controlador do jogador

> **Layer**: Core
> **GDD**: design/gdd/input-e-controlador-do-jogador.md
> **Architecture Module**: 1 Input (`Realm.Core.Input`)
> **Status**: Ready
> **Stories**: 26 stories (ver tabela)
> **Manifest Version**: 2026-12-26

## Overview

O Input é a ponte entre a mão de Victor e o guerreiro. Ele usa o Input System (pacote do núcleo no 6.7) com um asset de ações e dois esquemas, teclado e mouse e controle, com troca automática pelo último dispositivo. Por quadro, ele monta a **intenção de movimento** (direção no mundo pelo yaw publicado pela câmera, intensidade de 0 a 1, marca `correndo`) para a Locomoção. Também reconhece **gestos** (toque, segurar, soltar) e os converte em **pedidos voluntários** ao Frame data pela tabela gesto → pedido, e alimenta a câmera por `ICameraInputSource`. O épico inclui o serviço de vibração do ADR-015 e o `IUiCommandSource` consumido pela UI (ADR-013).

**Por que assim.** O instantâneo de entrada montado uma vez na etapa 1 do passo faz toda a simulação ler a mesma entrada, e manter Input e Câmera sem referência mútua evita ciclo entre asmdefs.

**Riscos.** HIGH: o Input System virou pacote do núcleo no 6.7, e o nome exato do assembly ainda precisa de verificação (ADR-007, item 6). **Lacuna aceita:** TR-input-004 (remapeamento persistido e controle desconectado) não tem ADR e fica para o Vertical Slice; nenhuma story do MVP depende dele.


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-003: Bootstrap, passo fixo de simulação e estados de jogo | Leitura só pelo Input System, mapas por estado (gameplay, interface, debug), troca automática de esquema, gestos em tempo de UI entregues por carimbo no mesmo passo | HIGH |
| ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos | Input lê o `ICameraState` só na etapa 1 para o instantâneo e implementa `ICameraInputSource`; sem referência à Câmera (emenda C3) | MEDIUM |
| ADR-015: Vibração do controle | `RumbleService` do Input é o único que escreve nos motores; pedidos chegam pela fila de apresentação, com escala configurável | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-input-001 | Leitura exclusiva pelo Input System, com mapas gameplay/interface/debug e troca automática de esquema | ADR-003 ✅ |
| TR-input-002 | Reconhecedor de gestos em tempo real de UI, entregando pedidos por carimbo de tempo no mesmo passo | ADR-003, ADR-005 (C3 resolvido) ✅ |
| TR-input-003 | Serviço de vibração do controle com escala configurável e pedidos de outros sistemas | ADR-015 (2026-12-25; emenda o ADR-006 na aceitação) ✅ |
| TR-input-004 | Remapeamento por rebinding com sobrescritas persistidas, tratamento de controle desconectado | ❌ Sem ADR (lacuna do Vertical Slice) |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/input-e-controlador-do-jogador.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-26) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Asset de ações (gameplay, ui, sistema, debug) e assembly Realm.Core.Input com o Input System verificado no 6.7 | Integration | Ready | ADR-003, ADR-007 |
| 002 | Limiares, tempos e tabela controle.guerreiro vêm da definição de dados | Config/Data | Ready | ADR-004, ADR-015 |
| 003 | Buffer de bordas: cada borda consumida uma vez pelo passo que contém seu carimbo | Logic | Ready | ADR-003 |
| 004 | Bordas canceled da desativação de mapa descartadas | Logic | Ready | ADR-003 |
| 005 | F1: zona morta radial (0.5 → 0.4375; 0.1 → 0) | Logic | Ready | ADR-003 |
| 006 | F4: W + D → (0.707, 0, 0.707), W + S → 0 | Logic | Ready | ADR-003 |
| 007 | Teclado vence o analógico no mesmo quadro, sem soma | Logic | Ready | ADR-003 |
| 008 | F2: giro 90° e frente → (1, 0, 0) | Logic | Ready | ADR-005 |
| 009 | Instantâneo de entrada único na etapa 1 (intenção, correndo, yaw, alvo) | Logic | Ready | ADR-005, ADR-003 |
| 010 | Toque sem segurar: pedido fraco no quadro do aperto | Logic | Ready | ADR-003, ADR-009 |
| 011 | Defesa: parry no aperto, bloqueio em t_segurar, fim_bloqueio na soltura | Logic | Ready | ADR-003, ADR-009 |
| 012 | Mesmo carimbo: fraco depois esquiva, buffer fica com esquiva | Logic | Ready | ADR-003, ADR-009 |
| 013 | Aperto fresco ao religar o mapa; intenção vale na hora | Logic | Ready | ADR-003 |
| 014 | Soltura de guarda emitida na retomada da pausa (etapa 6) | Logic | Ready | ADR-003 |
| 015 | Carregando: nenhum pedido e intenção zero | Logic | Ready | ADR-003 |
| 016 | Troca automática de esquema acima de limiar_atividade, aviso no mesmo quadro | Logic | Ready | ADR-003, ADR-013 |
| 017 | ICameraInputSource: `ConsumeOrbit` (ponteiro acumulado + analógico atual) e bordas de trava (aperto e soltura) consumidas uma vez | Logic | Ready | ADR-005 |
| 018 | IUiCommandSource: bordas de sistema e ui com consumo único e rótulo sem alocar | Logic | Ready | ADR-013, ADR-003 |
| 019 | Vibração: escala, teto vibracao_max e 0 na pausa | Logic | Ready | ADR-015 |
| 020 | Vibração: escrita só na mudança, troca de controle, construção e Dispose | Logic | Ready | ADR-015 |
| 021 | Estado limpo em dois Play Mode sem domain reload | Integration | Ready | ADR-003, ADR-007 |
| 022 | Zero usos do Input legado e Active Input Handling só Input System | Integration | Ready | ADR-003 |
| 023 | Custo médio do Input ≤ 0,1 ms por quadro, sem alocação | Integration | Ready | ADR-003 |
| 024 | Playtest Nível 0 no teclado e no controle | Visual/Feel | Ready | ADR-003, ADR-015 |
| 025 | IDevHotkeySource sobre o mapa debug em Realm.Core.Input.DevTools | Integration | Ready | ADR-007, ADR-003 |
| 026 | Painel Input em Realm.Core.Input.DevTools | UI | Ready | ADR-007 |
