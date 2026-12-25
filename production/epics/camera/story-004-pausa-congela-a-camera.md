# Story 004: Com a pausa ativa, o alvo de seguimento movido por debug não move a câmera

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regras 4 e 15; critério 4)
**Requirement**: `TR-camera-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (itens 2 e 11), sobre o `GameClock` do ADR-003 §3
**ADR Decision Summary**: Com `gameDelta = 0` (pausa, Derrota) o seguimento, a mistura e o retorno da colisão congelam; a órbita fica bloqueada porque o mapa `gameplay` está desligado (ADR-003 §5).
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Teste em EditMode com o rig, uma fonte falsa de entrada e um alvo de seguimento falso (posição injetada).

**Control Manifest Rules (this layer)**:
- Required: seguimento, mistura e retorno em tempo de jogo
- Forbidden: a câmera escrever em estado de simulação ou rodar dentro do passo

---

## Acceptance Criteria

*Do GDD 2, critério 4:*

- [ ] **GIVEN** a pausa ativa (`gameDelta = 0` em todos os `Update` do rig), **WHEN** o alvo de seguimento se move (como faria o debug), **THEN** a posição e o ponto de mira da câmera não mudam em nenhum quadro, e uma mistura de enquadramento em curso fica parada até a pausa acabar

---

## Implementation Notes

*Do ADR-005 itens 2 e 11 e GDD 2, Edge Cases (Tempo e estado):*

- O rig não testa "está pausado": ele só usa `gameDelta`. Com 0, `CameraFollow.Fraction` dá 0, a mistura não avança e o retorno da colisão não avança. Isso evita um segundo caminho de pausa.
- A órbita também não se move na pausa porque o Input não grava delta com o mapa `gameplay` desligado (ADR-003 §5). No teste, a fonte falsa devolve delta zero; o rig não precisa bloquear nada.
- O alvo de seguimento é um ponto injetado (interface pequena do módulo, ex.: `IFollowTarget` com posição em `Float3`); a ligação ao Transform do filho visual é a story 006.
- O caso "mistura congelada" depende da mistura da story 007; se esta story for feita antes, teste só o seguimento e deixe o caso da mistura no teste da 007, anotando aqui.

---

## Out of Scope

- Story 005: lentidão global e órbita em tempo real
- Story 008: estados Carregando e Jogando

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraRigClockTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pausa congela seguimento e mistura
  - Given: rig com câmera estável, `IFollowTarget` falso e `gameDelta` = 0 em todos os quadros (uiDelta normal)
  - When: o alvo de seguimento se move 2 m e o rig roda 30 quadros
  - Then: posição e ponto de mira da câmera idênticos (igualdade exata) em todos os quadros
  - Given: mistura de enquadramento em 50% quando a pausa começa → Then: o progresso fica em 50% durante a pausa e, ao voltar `gameDelta` > 0, retoma de 50% (caso coberto aqui ou, se a story 007 vier depois, no teste da 007 com nota nesta story)
  - Edge cases: o retorno da colisão também não avança com `gameDelta` 0; o rig não consulta flag de pausa (só `gameDelta`); fonte de input falsa entrega delta zero na pausa, e a órbita fica parada

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraRigClockTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-003-seguimento-f4-independente-de-fps.md`
- Unlocks: None
