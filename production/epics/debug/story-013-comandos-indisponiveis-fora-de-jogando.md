# Story 013: Um comando que depende de Jogando, executado em Derrota ou Carregando, responde "indisponível neste estado" sem rodar

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Edge Case "console aberto durante Derrota ou Carregando")
**Requirement**: `TR-debug-???` (nenhum TR cobre os comandos do console)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§2, `IGameState`)
**ADR Decision Summary**: Só o `GameStateMachine` muda o estado; os outros leem `IGameState.Current`. Pedidos incompatíveis com o estado são descartados.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro com `IGameState` falso.

**Control Manifest Rules (this layer)**:
- Required: estado lido de `IGameState`, nunca guardado em cópia própria
- Forbidden: estado estático
- Guardrail: nenhum

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (Edge Cases), escopo desta story:*

- [ ] Um comando registrado com a marca "depende de Jogando", executado em Derrota ou Carregando, responde "indisponível neste estado" sem chamar o handler; em Jogando ele roda; comandos sem a marca (como `ajuda`) rodam em qualquer estado

---

## Implementation Notes

- A marca é um parâmetro opcional do registro (sobrecarga de `AddCommand` ou um flag na definição do comando); o padrão é "qualquer estado". A assinatura base do ADR-007 continua valendo.
- As extensões decidem a marca dos seus comandos (`criar`, `ir`, `mod`... dependem de Jogando); a verificação é do núcleo, num lugar só.
- A resposta inclui o estado atual ("indisponível neste estado: Derrota").

---

## Out of Scope

- Story 005: pausa do console fora de Jogando

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Console/CommandRegistry.cs` (marca de estado)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/CommandStateGateTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: marca "depende de Jogando"
  - Given: comando `x` registrado com a marca (handler spy), `ajuda` sem marca, `IGameState` falso
  - When: estado Derrota e a linha `x`
  - Then: resposta "indisponível neste estado: Derrota" e o spy não é chamado
  - When: estado Carregando e a linha `x`
  - Then: resposta "indisponível neste estado: Carregando" e o spy não é chamado
  - When: estado Jogando e a linha `x`
  - Then: o spy é chamado 1 vez
  - Then: `ajuda` roda nos três estados
  - Edge cases: comando registrado sem a marca roda em qualquer estado (padrão); estado muda entre duas linhas e cada linha usa o estado do momento da execução

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/CommandStateGateTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-002-registro-e-execucao-de-comandos.md`, `production/epics/debug/story-005-pausa-ao-abrir-console.md` (injeção de `IGameState`)
- Unlocks: os comandos das extensões que dependem de Jogando (épicos `atores`, `atributos`, `locomocao`, `bootstrap` e os de Feature)
