# Epic: Input e controlador do jogador

> **Layer**: Core
> **GDD**: design/gdd/input-e-controlador-do-jogador.md
> **Architecture Module**: 1 Input (`Realm.Core.Input`)
> **Status**: Ready
> **Stories**: Not yet created — run `/create-stories input`
> **Manifest Version**: 2026-12-25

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
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`
