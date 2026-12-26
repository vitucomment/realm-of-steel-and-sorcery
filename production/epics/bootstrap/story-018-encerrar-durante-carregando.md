# Story 018: Encerrar em Carregando espera a carga terminar (ou estourar o timeout) antes de entrar em Encerrando

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: Encerrar é o pedido de maior prioridade e nunca se perde; durante Carregando ele espera a carga, porque abortar deixaria cenas meio carregadas.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro com `SceneTransitioner` falso e relógio `UiTime` falso.

**Control Manifest Rules (this layer)**:
- Required: fila resolvida uma vez por quadro, pela prioridade Encerrar > Erro > Derrota > Carregar cena > pausa
- Forbidden: estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 8:*

- [x] **GIVEN** o estado Carregando, **WHEN** chega Encerrar, **THEN** a carga termina (ou estoura o timeout) antes de entrar em Encerrando

---

## Implementation Notes

*Do GDD regra 7 e Edge Case "Encerrar durante Carregando":*

- Encerrar em Carregando fica guardado (não é descartado nem ocupa a vaga de carga da story 017) e é executado quando a carga termina ou quando `timeout_carregamento` estoura, o que vier primeiro. Com Encerrar pendente, a vaga de carga é descartada com registro.
- Ao executar, Encerrando segue a story 021 (ouvintes de encerramento com timeout).
- Fechar a janela durante a Inicialização fecha o processo direto, sem ouvintes (Edge Case do GDD); a regra entra aqui como teste do caminho Inicialização → fim.

---

## Out of Scope

- Story 021: timeout dos ouvintes de encerramento
- Story 019: timeout de carga levando a Erro (aqui o timeout só libera o Encerrar)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameStateMachine.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/QuitDuringLoadTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: Encerrar espera a carga
  - Given: Carregando com transicionador falso e relógio falso
  - When: chega Encerrar e a carga termina 1 s depois
  - Then: o estado só vira Encerrando no quadro em que a carga termina, nunca antes; não passa por Jogando
  - Given: Carregando com carga que nunca termina e `timeout_carregamento` = 10 s
  - When: chega Encerrar
  - Then: aos 10 s (± 1 quadro) entra em Encerrando, e não em Erro
  - Edge cases: Encerrar com Carregar B na vaga → B descartada com registro; dois Encerrar não duplicam a sequência; Encerrar durante Inicialização fecha direto (`IApplicationQuitter.Quit()` chamado, nenhum ouvinte de encerramento chamado)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/QuitDuringLoadTests.cs`: must exist and pass

**Status**: [x] EditMode 316/316 — production/qa/evidence/sprint-004-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-017-vaga-unica-de-espera-na-carga.md`
- Unlocks: `production/epics/bootstrap/story-021-encerrar-com-timeout-dos-ouvintes.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-004-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 316/316.

## Calls beyond the design

- timeout_carregamento entrou no BootstrapConfig (padrão 30 s, faixa 10 a 120) e no construtor da máquina. É medido em UiTime desde o início da carga e conferido no ResolvePending, por isso a precisão é de mais ou menos um quadro. O ramo timeout → Erro sem Encerrar fica para bootstrap-019.
- Encerrar guardado também vence uma falha de carga: vai para Encerrando, não para Erro (Encerrar > Erro).
- IApplicationQuitter.Quit() é chamado só no Encerrar durante a Inicialização. Nos outros estados, Encerrando segue a bootstrap-021. Encerrar em Encerrando é ignorado sem registro.
