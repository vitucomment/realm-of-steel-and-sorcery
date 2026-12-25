# Story 026: Em build de desenvolvimento, o painel Input de Realm.Core.Input.DevTools mostra o esquema ativo, a intenção, o último gesto e os pedidos emitidos

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (regra 4, painel Input) e `design/gdd/input-e-controlador-do-jogador.md` (Interactions: Debug)
**Requirement**: N/A — sem TR registrado; extensão de debug do módulo (Definition of Done do EPIC.md); a barreira de build é TR-debug-001, do épico `debug`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código, assemblies, debug e testes (§5, `*.DevTools`)
**ADR Decision Summary**: A extensão `*.DevTools` lê o módulo só por uma `internal interface I<Módulo>DevView` e se registra no núcleo `Realm.Foundation.DevTools` por `[assembly: DevInstaller(..., Order ≥ 100)]`; o `Install` recebe `IDevScope` e resolve o `IDevRegistry` publicado pelo núcleo (Order 0), emenda do lote 2026-12-25 (#13).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Painel em UI Toolkit de runtime, no host de painéis do núcleo do 56; `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`.

**Control Manifest Rules (this layer)**:
- Required: extensão `*.DevTools` lê o módulo só pela `IInputDevView` e não escreve no Input
- Forbidden: runtime referenciando `*.DevTools` [runtime_references_devtools_assembly]
- Guardrail: dentro do `teto_debug` do GDD 56; custo zero no build final

---

## Acceptance Criteria

*Do EPIC.md (Definition of Done), GDD 56 regra 4 e GDD 1 (Interactions: Debug), escopo desta story:*

- [ ] Num build de desenvolvimento com a arena do MVP, F2 mostra o painel Input com o esquema ativo, a intenção do passo (direção, intensidade, `correndo`), o estado de cada reconhecedor (Solto, Apertado, Segurando, Bloqueado), o último gesto com carimbo, os últimos 8 pedidos emitidos com o índice do passo e a intensidade de vibração do quadro; o screenshot (teclado e controle) fica retido em `production/qa/evidence/`

---

## Implementation Notes

*Do ADR-007 §5 e GDD 56:*

- `internal interface IInputDevView` no módulo, com `[assembly: InternalsVisibleTo("Realm.Core.Input.DevTools")]`; anel de 8 pedidos e último gesto mantidos pelo módulo só quando a view está ativa (ou sempre, se o custo for desprezível; medir).
- `InputDevInstaller.Install(IDevScope scope)`: resolve o `IDevRegistry` do escopo de dev (não do resolvedor do jogo) para registrar o painel; se precisar de diagnósticos, o núcleo já escuta o `IDiagnosticTap`.
- Leitura por quadro sem alocar string por linha (buffers reutilizados).
- Mostrar o tempo entre o aperto da Defesa e o pedido `bloqueio` ajuda o playtest (story 024).
- A injeção de input gravado (GDD 1 Interactions) não entra: o GDD 56 decidiu "sem gravação e repetição de input no MVP".

---

## Out of Scope

- Host de painéis e F2 (épico `debug`, story 019)
- Gravação e repetição de input (fora do MVP, GDD 56)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/IInputDevView.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/DevTools/InputPanel.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/DevTools/InputDevInstaller.cs`
- `production/qa/evidence/` (screenshot do painel Input)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: painel Input do DevTools
  - Manual check:
    - Setup: build de desenvolvimento com a arena do MVP; um teclado e um controle conectados
    - Verify: F2 abre o painel Input; com W + Shift e depois analógico, o painel mostra o esquema ativo, a intenção do passo (direção, intensidade, `correndo`), o estado de cada reconhecedor (Solto, Apertado, Segurando, Bloqueado), o último gesto com carimbo, os últimos 8 pedidos com índice do passo e a intensidade de vibração do quadro; segurar Defesa mostra Segurando e o pedido `bloqueio`
    - Pass condition: todos os campos visíveis e atualizando nos dois esquemas; dois screenshots (teclado e controle) retidos em `production/qa/evidence/`

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: screenshot retido do painel Input em `production/qa/evidence/` (esquema teclado e esquema controle)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-025-atalhos-de-debug-pelo-mapa-debug.md`, `production/epics/input/story-009-instantaneo-de-entrada-e-correndo.md`, `production/epics/input/story-011-defesa-aperto-segurar-soltar.md`, `production/epics/input/story-016-troca-automatica-de-esquema.md`, `production/epics/debug/story-019-host-de-paineis.md`
- Unlocks: `production/epics/input/story-024-playtest-nivel-0-teclado-e-controle.md`
