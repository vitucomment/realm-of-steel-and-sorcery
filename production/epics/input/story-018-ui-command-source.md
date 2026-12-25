# Story 018: O IUiCommandSource junta as bordas dos mapas sistema e ui, entrega cada uma uma única vez no LateTick, fora do buffer de gameplay, e copia o rótulo da tecla atual num Span de char sem alocar

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 7, linhas Inventário e Pausa; Interactions: Bootstrap e HUD)
**Requirement**: `TR-input-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-013: UI de runtime, HUD, telas e inventário (§9), com ADR-003 §5 (emenda do ADR-013)
**ADR Decision Summary**: Gestos que abrem telas a partir do jogo (`PauseMenu`, `ToggleInventory`) vêm do mapa `sistema`; gestos de dentro das telas (abas, secundária, fechar) vêm do mapa `ui`. O Input junta as bordas dos dois em `IUiCommandSource` (Abstractions), com consumo único no `LateTick` da UI, e dá o esquema ativo e o rótulo da tecla atual copiado em `Span<char>` sem alocar.
**ADR Version**: ADR-013 2026-12-25; ADR-003 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Rótulo da tecla: `InputAction.GetBindingDisplayString` aloca string; gerar a tabela de rótulos por ação e esquema na composição (e, no VS, ao remapear) e copiar para o `Span<char>` do chamador. Navegação (Navigate/Submit/Cancel) não passa por aqui: o UI Toolkit lê o mapa `ui` direto.

**Control Manifest Rules (this layer)**:
- Required: a UI roda só na etapa 7 do `LateUpdate`; pausa e inventário no mapa `sistema`; mapa `ui` desligado sem tela (ADR-003 emenda do ADR-013)
- Forbidden: `Unity.InputSystem` referenciado por asmdef de UI (ADR-007 matriz)
- Guardrail: zero alocação por quadro (HUD ≤ 0,5 ms e 0 B, ADR-013 §10)

---

## Acceptance Criteria

*Do ADR-013 §9 e ADR-003 §5, escopo desta story:*

- [ ] Um aperto de Esc (mapa `sistema`, `PauseMenu`) e um de aba seguinte (mapa `ui`) no mesmo quadro aparecem cada um uma única vez no consumo do `LateTick` e nunca no buffer de gameplay; com o inventário aberto, o Esc que o fecha (mapa `ui`) não é entregue também como `PauseMenu`; e pedir o rótulo da ação Fraco copia "LMB" (Teclado+Mouse) ou o rótulo do X (Controle) para o `Span<char>` dado, sem alocação (`Is.Not.AllocatingGCMemory()`)

---

## Implementation Notes

*Do ADR-013 §9 e ADR-003 §5:*

- `UiCommandSource : IUiCommandSource` com buffer próprio de `UiGesture` (consumo único por quadro de UI), separado do `InputEdgeBuffer`.
- Esquema ativo vem do `ActiveSchemeTracker` (story 016).
- O texto exato dos rótulos (glifo, nome localizado) é do HUD/UX; aqui só o mecanismo e uma tabela de rótulos padrão por binding. Se a UX pedir ícone em vez de texto, o contrato continua o mesmo.
- **Diferença a relatar:** o GDD 1 (regra 7) diz que Inventário e Pausa são "pedido ao Bootstrap"; pelo ADR-013 a tela (UI) recebe o gesto e ela pede a pausa ao 59. O Input não chama o Bootstrap.

---

## Out of Scope

- Telas, foco e pedidos de pausa feitos pela UI (épico de UI do ADR-013, épico `bootstrap`)
- Rótulos após remapeamento (Vertical Slice)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Ui/UiCommandSource.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Ui/KeyLabelTable.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/UiCommandSourceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `IUiCommandSource` com bordas de `sistema` e `ui` de consumo único e rótulo sem alocar
  - Given: `UiCommandSource` com Esc (`sistema`, `PauseMenu`) e aba seguinte (`ui`) gravados no mesmo quadro
  - When: o `LateTick` consome duas vezes
  - Then: cada gesto aparece uma vez no primeiro consumo e nenhum no segundo; o `InputEdgeBuffer` de gameplay não tem nenhum dos dois
  - Given: inventário aberto (mapa `ui` ligado, `sistema` em estado de tela) e Esc apertado
  - Then: sai só o fechar do mapa `ui`, nunca também `PauseMenu`
  - Given: esquema Teclado+Mouse e um `Span<char>` do chamador
  - When: pede o rótulo de Fraco
  - Then: o span recebe "LMB"; no esquema Controle recebe o rótulo do X da tabela padrão (fixture); `Assert.That(() => source.CopyLabel(...), Is.Not.AllocatingGCMemory())` após aquecer
  - Edge cases: span menor que o rótulo trunca ou devolve falso sem lançar (o contrato decide; testar o escolhido); o Input não chama o Bootstrap (a tela pede a pausa)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/UiCommandSourceTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-016-troca-automatica-de-esquema.md`, `production/epics/bootstrap/story-023-mapas-de-acao-por-estado.md`; `IUiCommandSource`/`UiGesture` em `production/epics/estrutura/story-002-realm-foundation-abstractions.md`
- Unlocks: menu de pausa e telas em `production/epics/bootstrap/`
