# Story 008: Na transição de Carregando para Jogando, o primeiro quadro jogável já tem a câmera atrás do jogador, sem mistura vinda da posição anterior

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 15; critério 18)
**Requirement**: `TR-camera-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 11), com os estados do ADR-003 §2
**ADR Decision Summary**: Em Carregando o rig não roda; ao entrar em Jogando ele se posiciona direto atrás do jogador com corte, zerando suavizações, mistura e trava.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode com a máquina de estados do bootstrap (ou um `IGameState` de teste que publica `StateChanged`). A colisão (story 009), se já existir, também corta no mesmo quadro (caso de borda "posição desejada dentro de geometria").

**Control Manifest Rules (this layer)**:
- Required: a câmera é atualizada só pelo orquestrador
- Forbidden: guardar estado de jogo em campo `static` (ADR-003)

---

## Acceptance Criteria

*Do GDD 2, critério 18:*

- [ ] **GIVEN** a câmera parada no último quadro de uma cena anterior e a transição de Carregando para Jogando, **WHEN** roda o primeiro `LateUpdate` em Jogando, **THEN** a câmera já está na pose desejada atrás do jogador (posição e mira iguais às desejadas, com tolerância de 1 mm), sem trava, no enquadramento inicial, e nenhuma suavização ou mistura parte da pose anterior

---

## Implementation Notes

*Do ADR-005 item 11 e GDD 2, regra 15 e Edge Cases:*

- O rig recebe `StateChanged` (ADR-003 §2) pelo instalador; ao ver `Jogando` vindo de `Carregando`, arma um `SnapNextUpdate`: no próximo `Update` calcula a pose desejada e a aplica sem F4, zera o progresso da mistura e solta a trava.
- Em Carregando o orquestrador não chama o rig ou o rig não faz nada (escolha uma das duas e teste); a câmera fica parada sob o fade.
- Derrota e pausa não são corte: congelam por `gameDelta = 0` (story 004). Ao recarregar depois da Derrota, a câmera começa sem trava (Edge Cases) pelo mesmo corte.
- Sem estado estático: duas entradas seguidas no Play Mode sem recarga de domínio repetem o mesmo resultado (ADR-003, verificação 2).

---

## Out of Scope

- Fade e tela de carregamento (épico `bootstrap`)
- Story 009: varredura em esfera

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Camera/CameraEnterPlayingTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: corte ao entrar em Jogando
  - Given: cena PlayMode com a câmera numa pose antiga distante (ex.: 50 m do jogador), trava ativa e mistura em curso, e o estado em Carregando
  - When: o estado muda para Jogando (`StateChanged`) e roda o primeiro `LateUpdate`
  - Then: posição e mira da câmera iguais à pose desejada atrás do jogador (± 1 mm), `LockedTarget` nulo, enquadramento inicial e progresso de mistura zerado já nesse quadro
  - Then: durante Carregando a pose não muda em nenhum quadro (o teste fixa qual das duas formas foi escolhida: rig não chamado ou rig inerte)
  - Edge cases: entrar duas vezes seguidas no Play Mode sem recarga de domínio dá o mesmo resultado (sem estado estático); Derrota → recarga → Jogando também corta e começa sem trava; pausa e Derrota não armam o corte (congelam por `gameDelta` 0)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Camera/CameraEnterPlayingTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-006-rig-na-etapa-4-do-orquestrador.md`; máquina de estados e `StateChanged` do épico `bootstrap` (stories em `production/epics/bootstrap/`, em revisão)
- Unlocks: None
