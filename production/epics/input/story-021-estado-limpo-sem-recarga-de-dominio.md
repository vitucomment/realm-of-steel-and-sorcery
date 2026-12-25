# Story 021: Em dois Play Mode seguidos sem domain reload, nenhum reconhecedor nem serviço do Input mantém estado do primeiro

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 15; Acceptance Criterion 14)
**Requirement**: `TR-input-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (Implementation Guidelines: sem estado estático; eventos estáticos desinscritos no `Dispose`), com ADR-007 §4 (`InputInstaller`)
**ADR Decision Summary**: Serviços são C# puro injetados por construtor, sem campo `static` com estado de jogo; o inevitável é zerado em `SubsystemRegistration`; eventos estáticos da engine (`InputSystem.onDeviceChange`, `Application.focusChanged`) são desinscritos no `Dispose`.
**ADR Version**: ADR-003 2026-12-25; ADR-007 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Play Mode sem recarga de domínio desde o 6.6 (ADR-003, Verification 2). Callbacks de `InputAction` inscritos e não removidos sobrevivem entre sessões de Play e duplicam bordas; o asset de ações do projeto persiste entre sessões.

**Control Manifest Rules (this layer)**:
- Required: nada estático com estado de jogo; eventos estáticos desinscritos no `Dispose` e limpos em `SubsystemRegistration` (ADR-003)
- Forbidden: singleton estático do Input
- Guardrail: —

---

## Acceptance Criteria

*Do GDD 1, critério 14 (regra 15), escopo desta story:*

- [ ] **GIVEN** uma sessão de Play com fraco segurado, andar alternado, `correndo` alternado pelo L3, esquema Controle e vibração ativa, **WHEN** a composição é descartada e uma segunda sessão começa sem recarga de domínio, **THEN** todos os reconhecedores estão em Solto, andar e `correndo` desligados, o buffer de bordas vazio, o esquema no valor inicial, os motores em 0, e um aperto gera exatamente um pedido (nenhum callback duplicado)

---

## Implementation Notes

*Do ADR-003 e ADR-007 §4:*

- `InputInstaller` cria e registra leitor, reconhecedores, `CameraInputSource`, `UiCommandSource` e `RumbleService`; o `Dispose` da composição desinscreve todos os callbacks de `InputAction`, `onDeviceChange` e `focusChanged`.
- Teste PlayMode: monta e descarta a composição do Input duas vezes no mesmo domínio (equivalente ao ciclo do `GameRoot`), com `InputTestFixture` no Editor com foco; mais um teste de varredura por reflexão que falha se `Realm.Core.Input` tiver campo `static` não `readonly`/não constante.
- O ciclo do `GameRoot` e o critério de zerar do Bootstrap são do épico `bootstrap` (story de zerar estado sem recarga de domínio).

---

## Out of Scope

- Zerar estado dos demais módulos (cada épico)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/InputInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/InputCleanStateTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/InputNoStaticStateTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: estado limpo entre duas sessões de Play sem recarga de domínio
  - Adaptador (PlayMode, Editor com foco, fora do CI batchmode): monta a composição do Input, aplica o estado sujo, descarta e monta de novo no mesmo domínio
  - Given: Fraco segurado, `andar` alternado, `correndo` alternado pelo L3, esquema Controle, vibração a 0.5
  - When: a composição é descartada e uma segunda é montada sem recarga de domínio
  - Then: todos os reconhecedores em Solto; `andar` e `correndo` desligados; buffer de bordas vazio; esquema no valor inicial; motor falso em 0; um aperto de Fraco gera exatamente um pedido no sink
  - Núcleo (EditMode, CI): `InputNoStaticStateTests` varre por reflexão `Realm.Core.Input` e falha em campo `static` não `readonly`/não constante (com um tipo de fixture plantado provando que falha)
  - Edge cases: callbacks de `InputAction`, `onDeviceChange` e `focusChanged` desinscritos (contagem de inscritos volta ao valor inicial); três ciclos seguidos dão o mesmo resultado

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/InputCleanStateTests.cs` (Editor com foco) e `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/InputNoStaticStateTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-013-aperto-fresco-ao-religar-mapa.md`, `production/epics/input/story-016-troca-automatica-de-esquema.md`, `production/epics/input/story-020-vibracao-escrita-so-na-mudanca.md`; composição e zerar estado do épico bootstrap (`production/epics/bootstrap/`)
- Unlocks: None
