# Story 032: A extensão Realm.Foundation.Bootstrap.DevTools mostra o painel Estado de jogo e liga os comandos tempo, recarregar_arena, cena inicial e passo, só em Editor e build de desenvolvimento

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (regras 2, 3, 4 e 8; painel "Estado de jogo") e `design/gdd/bootstrap-e-estados-de-jogo.md` (Interactions, linha Debug)
**Requirement**: `TR-debug-002`, `TR-debug-004` (sem TR próprio do bootstrap para a extensão)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5)
**ADR Decision Summary**: Cada módulo com painel tem uma extensão `Realm.<Camada>.<Módulo>.DevTools`, restrita a `UNITY_EDITOR || DEVELOPMENT_BUILD`, que lê o módulo só por uma `internal interface I<Módulo>DevView` e escreve só pelos canais públicos declarados (pausa "debug", multiplicador de tempo, recarga).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`; `[assembly: UnityEngine.Scripting.AlwaysLinkAssembly]` porque nada o referencia; `[assembly: DevInstaller(typeof(BootstrapDevInstaller), Order = 100)]`; o módulo concede `[assembly: InternalsVisibleTo("Realm.Foundation.Bootstrap.DevTools")]`.

**Control Manifest Rules (this layer)**:
- Required: `*.DevTools` lendo só por `I<Módulo>DevView` e escrevendo só por canais públicos; nada de `IDebugViewRegistry` no runtime
- Forbidden: código de desenvolvimento em `#if` dentro de módulo de runtime (exceção: descoberta de `DevInstaller` no `GameRoot`)
- Forbidden: asmdef de runtime referenciar `*.DevTools` [runtime_references_devtools_assembly]
- Guardrail: ferramentas de desenvolvimento com custo zero no build final; painel fechado não lê nada

---

## Acceptance Criteria

*Do EPIC.md (Definition of Done) e GDD 56, regras 3, 4 e 8, escopo do Bootstrap:*

- [ ] Em Editor e build de desenvolvimento, o painel "Estado de jogo" mostra estado atual, pedidos de pausa com motivo, escala de tempo e aviso de passos cortados, lendo só por `IBootstrapDevView`; os comandos `tempo <0.1–4>` (recusa fora da faixa), `recarregar_arena`, sobrescrita de `cena_inicial` e o passo F5 chegam ao Bootstrap só pelos canais públicos; e o assembly não existe no build final

---

## Implementation Notes

*Do ADR-007 §5 e GDD 56:*

- `internal interface IBootstrapDevView` no módulo Bootstrap, implementada pelo próprio dono, com leituras sem alocação (cópia para `Span<T>` quando houver lista de pedidos).
- Comandos registrados no `IDevRegistry` do núcleo do debug; `tempo` grava `mult_debug` por `ISimulationDebugControl.SetDebugTimeScale` (o `BootstrapConfig` continua imutável: o multiplicador é estado de runtime do `GameClock`); `recarregar_arena` = Carregar cena da arena atual; o passo usa `ISimulationDebugControl.RequestSingleStep()` (story 008).
- Aviso de teto de passos (story 006) mostrado no painel, lido de `ISimulationDebugControl.StepsClippedLastFrame`.
- O instalador (`IDevInstaller.Install(IDevScope)`) resolve o `IDevRegistry` publicado pelo núcleo (Order 0) e o `ISimulationDebugControl` do runtime pelo escopo de dev (story 010; ADR-007 §5, emenda 2026-12-25).
- Prova do build final limpo: `Check-Assemblies.ps1` (épico estrutura, story 007) passa e um build Release não contém o assembly.

---

## Out of Scope

- Núcleo do épico `debug`: console, `IDevRegistry`, mapa de debug, F4
- Story 008: a regra do passo manual

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/DevTools/Realm.Foundation.Bootstrap.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/DevTools/BootstrapDevInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/DevTools/GameStatePanel.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/DevTools/BootstrapCommands.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/IBootstrapDevView.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/BootstrapDevToolsTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: extensão DevTools do Bootstrap
  - Given (EditMode): o painel ligado a um `IBootstrapDevView` falso com estado Jogando, pedidos [Menu, Foco], escala 0.5 e aviso de passos cortados
  - Then: o modelo do painel expõe exatamente esses valores; trocar o falso muda o que o painel mostra
  - Given: os comandos com fakes dos canais públicos
  - When: `tempo 0.1`, `tempo 4`, `tempo 0.09`, `tempo 4.1`, `tempo abc`, `recarregar_arena`, sobrescrita de `cena_inicial`, passo
  - Then: os dois primeiros chegam ao canal; os três seguintes são recusados com mensagem e o canal não recebe nada; os demais chegam cada um ao seu canal público (`RequestSingleStep`, pedido de carga, provedor de cena inicial)
  - Given: o asmdef `Realm.Foundation.Bootstrap.DevTools`
  - Then: a restrição de define exclui o build final (`UNITY_EDITOR || DEVELOPMENT_BUILD`); nenhum outro asmdef de jogo o referencia; ele só referencia a API pública do Bootstrap (sem `InternalsVisibleTo`)
  - Edge cases: painel sem `IBootstrapDevView` registrado não lança; comando com espaço extra ou vírgula decimal segue a regra do parser, registrada no teste
  - Verificação de build (no build de release do M1): o assembly não aparece em `Managed/` nem no build report

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/BootstrapDevToolsTests.cs` must exist and pass; captura retida do painel em `production/qa/evidence/`; saída do `Check-Assemblies.ps1` sem violação

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-008-passo-manual-de-debug.md`, `production/epics/bootstrap/story-031-tela-de-erro.md`, `production/epics/debug/story-001-assembly-nucleo-devtools.md`, `production/epics/debug/story-002-registro-e-execucao-de-comandos.md`, `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`
- Unlocks: fechamento do épico
