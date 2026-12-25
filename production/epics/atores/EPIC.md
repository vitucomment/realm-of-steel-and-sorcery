# Epic: Registro de atores e spawner da arena

> **Layer**: Foundation
> **GDD**: — (sem GDD próprio; fonte: ADR-009 e `docs/architecture/architecture.md`, Module Ownership)
> **Architecture Module**: Registro de atores (`Realm.Foundation.Actors`, `noEngineReferences`) e `ArenaSpawner` (no Bootstrap)
> **Status**: Ready
> **Stories**: Not yet created — run `/create-stories atores`
> **Manifest Version**: 2026-12-25

## Overview

Separado do Bootstrap pela revisão PR-EPIC (2026-12-25). O registro de atores dá a cada ator vivo um `ActorId (Slot, Generation)` estável. Ele mantém os slots ativos em ordem determinística e processa as filas de nascimento e liberação em pontos fixos do passo, com um contador de geração monotônico que torna inválido qualquer ID guardado de um ator que já morreu. Os módulos que guardam estado por ator (Frame data, Locomoção, Atributos, Dano) participam do ciclo de vida por `IActorLifecycleParticipant`. O `ArenaSpawner` com pool por arquétipo, que fica no Bootstrap, cria os atores da arena do MVP.

**Por que assim (ADR-009).** IDs com geração em vez de referências a `GameObject` deixam os módulos de combate sem engine e protegem contra uso de ator já liberado. Fazer nascimento e liberação só em pontos fixos do passo mantém a ordem determinística.

**Riscos.** LOW no registro (C# puro). O item 1 das verificações do ADR-009 ficou não avaliado no spike de 2026-12-25 e deve virar critério da primeira story.


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-009: Runtime de arbitragem do Frame data e registro de atores | `ActorId (Slot, Generation)`, slots ativos em ordem, filas de nascimento e liberação, contador de geração monotônico, `IActorLifecycleParticipant` | LOW |
| ADR-003: Bootstrap, passo fixo de simulação e estados de jogo | O `ArenaSpawner` (com engine) fica no Bootstrap, com pool por arquétipo em contêiner inativo | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| — | Sem TR próprio: o registro serve TR-framedata-004 (runtime por ator) e os TRs de Locomoção e Dano que endereçam atores por `ActorId` | ADR-009 ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Validation Criteria do ADR-009 da parte do registro verificados, inclusive o item 1 que o spike não avaliou
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`
