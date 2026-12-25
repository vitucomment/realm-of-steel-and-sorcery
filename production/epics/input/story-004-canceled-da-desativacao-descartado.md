# Story 004: Bordas canceled geradas pela desativação de um mapa são descartadas e nunca viram gesto nem pedido

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 2; Edge Case "Defesa apertada e a pausa entra antes de `t_segurar`")
**Requirement**: `TR-input-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5)
**ADR Decision Summary**: Bordas `canceled` geradas pela desativação de um mapa são descartadas; desativar um mapa dispara `canceled` sem gerar pedido.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Verificação 4 do ADR-003: a troca de mapas por estado dispara `canceled` nas ações em curso. Distinguir esse `canceled` de uma soltura real exige marcar a janela da desativação (o Input é avisado pelo `IInputMapSwitch` antes de desligar o mapa, ou observa `actionMap.enabled` no callback); confirmar qual sinal o Input System do 6.7 oferece.

**Control Manifest Rules (this layer)**:
- Required: gameplay consome entrada pelo buffer de bordas do Input (1)
- Forbidden: o Input nunca liga um mapa por conta própria (GDD 1 regra 2; o dono é o Bootstrap)
- Guardrail: zero alocação no passo

---

## Acceptance Criteria

*Do ADR-003 §5 e GDD 1 (regra 2 e borda da Defesa na pausa), escopo desta story:*

- [ ] Com Defesa apertada há 0,1 s (antes de `t_segurar`), quando o Bootstrap desliga o mapa `gameplay` a borda `canceled` resultante é descartada: nenhum `toque`, `segurar`, `soltar` nem pedido sai, e o reconhecedor do botão volta a Solto sem pedido pendente

---

## Implementation Notes

*Do ADR-003 §5:*

- O `InputSystemEdgeAdapter` (story 003) marca `canceled` recebidas com o mapa já desligado (ou dentro da notificação de troca do Bootstrap) como `DisableCancel` e não as grava no buffer.
- O reconhecedor de gesto (story 010) recebe um aviso de "mapa desligado" e descarta o gesto em curso sem pedido.
- Exceção a esta regra: com o bloqueio já segurado, o `fim_bloqueio` na pausa segue a story 014 (contradição aberta, ver lá).
- Teste EditMode com o adaptador alimentado por eventos sintéticos (borda `canceled` marcada como desativação) e um PlayMode curto com `InputTestFixture` no Editor com foco, desligando o mapa de verdade.

---

## Out of Scope

- Story 013: aperto fresco ao religar o mapa
- Story 014: `fim_bloqueio` com bloqueio segurado ao entrar na pausa
- Ligar e desligar mapas (épico `bootstrap`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Edges/InputSystemEdgeAdapter.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/DisableCancelTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/MapDisableCancelTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `canceled` da desativação de mapa descartado
  - Núcleo (EditMode, CI): adaptador alimentado por eventos sintéticos
  - Given: Defesa com `started` em t = 0.0 (antes de `t_segurar` 0.25) e o reconhecedor em Apertado
  - When: chega um `canceled` em t = 0.1 marcado como desativação de mapa (notificação de troca do Bootstrap ou mapa já desligado)
  - Then: a borda não entra no buffer; nenhum `toque`, `segurar`, `soltar` nem pedido chega ao sink falso; o reconhecedor está em Solto e, avançando passos além de t = 0.25, nenhum `bloqueio` sai
  - Given: o mesmo `canceled` sem a marca (soltura real)
  - Then: segue o caminho normal (controle negativo do teste)
  - Edge cases: Defesa sem nada apertado no desligamento não gera nada; `parry` emitido no aperto antes do desligamento continua entregue (só o `canceled` é descartado); bloqueio já segurado é a story 014
  - Adaptador (PlayMode, Editor com foco): `InputTestFixture`, Defesa apertada, o mapa `gameplay` desligado de verdade; nenhum pedido no sink. Registrar em `production/qa/evidence/` qual sinal o Input System 6.7 dá (`actionMap.enabled` no callback ou notificação)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/DisableCancelTests.cs`: must exist and pass; `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/MapDisableCancelTests.cs` (Editor com foco): must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-003-buffer-de-bordas-por-passo.md`; `production/epics/bootstrap/story-023-mapas-de-acao-por-estado.md`
- Unlocks: `production/epics/input/story-013-aperto-fresco-ao-religar-mapa.md`, `production/epics/input/story-015-carregando-sem-pedido-e-intencao-zero.md`
