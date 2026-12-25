# Story 004: O Debug segue a tabela de estados: parte em Inativo, a borda Console alterna o console, F2 e F3 alternam painéis e sobreposições de forma independente, e nada é lido com tudo fechado

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 2, States and Transitions, Core Rule 10)
**Requirement**: `TR-debug-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5, Custo)
**ADR Decision Summary**: Com todos os painéis fechados, o único custo do debug é a leitura do mapa de teclas de debug; os painéis só leem enquanto estão abertos.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: O mapa `debug` é do Input System (pacote do núcleo no 6.7, ADR-003 §5). A matriz da story 007 do épico `estrutura` só permite `Unity.InputSystem` a `Realm.Core.Input` e aos seus Authoring/DevTools; por isso o núcleo lê os atalhos por uma abstração (`IDevHotkeySource`) e os testes usam uma fonte falsa.

**Control Manifest Rules (this layer)**:
- Required: os mapas `gameplay`, `ui`, `sistema` e `debug` são ativados pelo `GameStateMachine`
- Forbidden: `wasPressedThisFrame` para gameplay; estado estático
- Guardrail: com tudo desligado, só a leitura do mapa de teclas

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (States and Transitions, regras 2 e 10), escopo desta story:*

- [ ] Com uma fonte de atalhos falsa, o Debug parte em Inativo; a borda Console (` ou F1) alterna Console aberto e Inativo; F2 alterna Painéis e F3 alterna Sobreposições de forma independente (podem ficar ligados juntos e com o console aberto); com console, painéis e sobreposições fechados, nenhum `IDevPanel.Draw` nem desenho de sobreposição é chamado

---

## Implementation Notes

*Do GDD 56 (States and Transitions) e ADR-007 §5:*

- `IDevHotkeySource` (no núcleo) entrega, uma vez por quadro, as bordas `Console`, `Panels`, `Overlays`, `DebugPause` e `Step`. A implementação real lê o mapa `debug` e fica na extensão `Realm.Core.Input.DevTools` (épico `input`), que tem acesso ao Input System. **Decisão do Igris (2026-12-25):** abstração `IDevHotkeySource` aprovada; a matriz não ganha `Unity.InputSystem` na linha do 56. O núcleo funciona com qualquer fonte injetada.
- A máquina de estados roda no `LateUpdate` (ordem do orquestrador, fora da simulação), lê as bordas e decide o que está aberto. Painéis e sobreposições guardam o próprio estado; abrir o console não fecha os dois.
- Abrir o console também pede o mapa de interface para digitar (regra 3). Esse pedido usa o canal do `GameStateMachine` (épico `bootstrap`); aqui só a transição de estado.
- F4 e F5 são tratados nas stories 006 e 007; aqui a borda chega e é repassada.
- Sem alocação por quadro na leitura das bordas.

---

## Out of Scope

- Story 005: pausa ao abrir o console
- Stories 006 e 007: F4 e F5
- Stories 018 a 020: o que cada estado mostra na tela
- Épico `input`: implementação de `IDevHotkeySource` sobre o mapa `debug`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/IDevHotkeySource.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/DevToolsStateMachine.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DevToolsStateMachineTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/Fakes/FakeDevHotkeySource.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: máquina de estados por bordas falsas
  - Given: um `IDevHotkeySource` falso sem bordas e um painel e uma sobreposição de teste (spies) registrados
  - When: o primeiro `LateTick`
  - Then: estado Inativo; zero chamadas de `Draw` e de desenho de sobreposição
  - When: borda `Console`; depois borda `Console` de novo
  - Then: Console aberto; depois Inativo
  - When: borda `Panels`, borda `Overlays` e borda `Console` em quadros seguidos
  - Then: painéis, sobreposições e console abertos juntos; `Draw` do painel e desenho da sobreposição chamados 1 vez por quadro
  - When: `Panels` de novo
  - Then: só painéis fecham; console e sobreposições continuam
  - Then (com tudo fechado por N = 60 quadros): zero chamadas aos spies
  - Edge cases: duas bordas iguais no mesmo quadro contam como uma (a fonte entrega bordas, não níveis); bordas `DebugPause` e `Step` chegam e são repassadas sem mudar o estado aberto/fechado; leitura das bordas não aloca (`Is.Not.AllocatingGCMemory()` após aquecer)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DevToolsStateMachineTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-001-assembly-nucleo-devtools.md`
- Unlocks: `production/epics/debug/story-005-pausa-ao-abrir-console.md`, `production/epics/debug/story-006-f4-pausa-de-debug.md`, `production/epics/debug/story-011-selecao-de-ator.md`, `production/epics/debug/story-012-medicao-de-custo-e-alerta-de-teto.md`, `production/epics/debug/story-016-custo-desligado.md`, `production/epics/debug/story-018-interface-do-console.md`, `production/epics/debug/story-019-host-de-paineis.md`, `production/epics/debug/story-020-camada-de-sobreposicoes.md`; extensão `Realm.Core.Input.DevTools` (épico `input`)
