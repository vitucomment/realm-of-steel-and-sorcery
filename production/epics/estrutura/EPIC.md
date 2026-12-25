# Epic: Estrutura de código, contratos e testes

> **Layer**: Foundation
> **GDD**: — (sem GDD; fonte: `docs/architecture/architecture.md` e ADR-007 §3)
> **Architecture Module**: `Realm.Shared`, `Realm.Foundation.Abstractions`, `Realm.Foundation.Events`, matriz de asmdefs e pastas de teste
> **Status**: Ready
> **Stories**: 9 stories (ver tabela abaixo)
> **Manifest Version**: 2026-12-25

## Overview

Épico 0, criado pela revisão PR-EPIC (2026-12-25), para que o esqueleto do ADR-007 tenha um dono. Ele entrega os assemblies de base que todos os outros módulos referenciam: `Realm.Shared` (tipos de valor e IDs: `ActorId`, `DefHandle`, `ActionId`, `FrameEvent`, `Float3`, `QuatF`, `PoseF` e afins), `Realm.Foundation.Abstractions` (os contratos consumidos por módulos sem engine: `IActionClock`, `IActionCommandSink`, `IActionArbiter`, `ICameraState`, `ICameraInputSource`, `IStepEventSink<T>`, `IPresentationQueue`, `IUiCommandSource` e os demais listados na matriz do ADR-007), `Realm.Foundation.Events` (`StepEventChannel<T>`, ADR-008), a matriz de asmdefs com `noEngineReferences` onde o ADR exige e as pastas de teste EditMode/PlayMode por camada (já semeadas pelo `/test-setup`, 7fbc90d).

**Por que assim.** Sem um dono, cada épico inventaria o seu pedaço de Abstractions, e as fronteiras que a revisão de arquitetura levou três rodadas para fechar se perderiam na primeira semana de código. O épico é curto (2 a 4 stories) e vem antes de todos.

**Riscos.** MEDIUM: nome exato do assembly do Input System no 6.7 (ADR-007, verificação 6) e pacotes de teste `builtin`. Abstractions já passou dos ~30 tipos em que o ADR-007 previa a divisão em `*.Contracts`. **Decidido em 2026-12-25 (decisão 1 do lote do TD):** não dividir agora; Abstractions fica um assembly, em pastas por domínio com namespace único, e a divisão passa a depender de recompilação incremental > 15 s acima da linha de base ou de mais de 100 tipos (a story 002, Estimate L, recebe todos os contratos novos do lote).


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes | Um assembly por módulo, Shared/Abstractions/Events com `noEngineReferences`, Abstractions só com interfaces, structs e atributos, asmdefs de teste por camada | MEDIUM |
| ADR-008: Atributos, recursos, eventos de passo e view models sem alocação | `StepEventChannel<T>` com buffer duplo e fusão por chave, flush na subetapa 6b | LOW |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| — | Sem TR próprio: este épico é a base que os TRs dos outros épicos usam (contratos de Abstractions nomeados nos ADRs 002, 005, 007, 008, 009, 013 e 015) | ADR-007 ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Todas as Verification Required do ADR-007 que dependem do esqueleto (itens 2, 3, 5 e 6) verificadas
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Nenhum outro épico precisa criar tipo em Shared ou Abstractions fora do contrato que o ADR dele já nomeia

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Assembly Realm.Shared com os tipos de valor comuns | Logic | Complete | ADR-007 |
| 002 | Assembly Realm.Foundation.Abstractions com os contratos comuns | Logic | Complete | ADR-007 |
| 003 | StepEventChannel com buffer duplo e flush sem alocação | Logic | Complete | ADR-008 |
| 004 | Canal de eventos fundido por chave | Logic | Ready | ADR-008 |
| 005 | Canal sem fusão com Sequence, capacidade e política de transbordo | Logic | Ready | ADR-008 |
| 006 | Inscrição em canais só na composição, com token descartável | Logic | Ready | ADR-008 |
| 007 | Matriz de assemblies e Check-Assemblies.ps1 | Logic | Ready | ADR-007 |
| 008 | Asmdefs de teste conformes e execução por linha de comando | Integration | Ready | ADR-007 |
| 009 | Nível de API .NET Standard 2.1 e template de módulo | Logic | Ready | ADR-007 |
