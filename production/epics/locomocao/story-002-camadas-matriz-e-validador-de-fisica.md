# Story 002: Camadas, matriz de colisão e validador de física que bloqueia o build

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes
**ADR Decision Summary**: Matriz mínima: camadas 6 `Environment`, 7 `EnvironmentNoCamera`, 8 `ActorBody`, 9 `Interactable`, 10 `Hazard`; matriz zerada com só 6↔8 e 7↔8 ligados; opções globais gravadas no `DynamicsManager`; validador de Editor bloqueia o build.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Matriz ajustada pela janela Project Settings > Physics ou por script de Editor (`Physics.IgnoreLayerCollision` + gravação dos assets), nunca editando o YAML do `DynamicsManager` à mão. Confirmar no 6.7 que a janela mostra o backend PhysX (verificação 6 do ADR-010).

**Control Manifest Rules (this layer)**:
- Required: todo collider de jogo numa camada da tabela; constantes em `PhysicsLayers` (`Realm.Shared`)
- Required: `Physics.simulationMode = Script`, `autoSyncTransforms = false`, `queriesHitTriggers = false`, `queriesHitBackfaces = false`, gravados no `DynamicsManager`
- Required: validador bloqueia o build (nomes do `TagManager`, matriz em todos os pares, nenhum collider em `Default`, nenhum trigger em 9 e 10)
- Forbidden: `Default` para collider de jogo; `ActorBody × ActorBody` ligado

---

## Acceptance Criteria

*Do ADR-010 §1 e Validation Criteria (último item):*

- [ ] O projeto tem as camadas 6–10 com os nomes de `PhysicsLayers`, a matriz com só 6↔8 e 7↔8 ligados e as quatro opções globais gravadas no `DynamicsManager`; o validador de física passa nesse estado e recusa, com erro que bloqueia o build, um collider de cena em `Default`, um `isTrigger` na camada 9, um par ligado fora de 6↔8 e 7↔8 (incluindo `Default` × qualquer) e uma raiz de ator com escala diferente de 1

---

## Implementation Notes

*Do ADR-010 §1 e Migration Plan:*

- Script de Editor `PhysicsSetup` (menu) que zera a matriz e religa 6↔8 e 7↔8, grava `TagManager` e `DynamicsManager`; roda uma vez e o resultado é commitado.
- `PhysicsSetupValidator` em `Realm.Core.Locomotion.Editor`: percorre `Physics.GetIgnoreLayerCollision` para os pares 0–31, os nomes de camada contra `PhysicsLayers`, colliders das cenas do build e dos prefabs de ator; entra no pré-build como as outras validações (`IPreprocessBuildWithReport`).
- Testes EditMode com cenas e prefabs de teste criados em memória; o teste do estado real do projeto lê os assets do `ProjectSettings`.
- As máscaras (`LayerMask`) de locomoção ficam em `Realm.Core.Locomotion` (a da câmera é do épico camera).

---

## Out of Scope

- Uso das máscaras pela câmera (épico `production/epics/camera/`) e pela interação (ADR-014, fora do MVP desta camada)
- Story 001: configuração da cápsula

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/Editor/Realm.Core.Locomotion.Editor.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/Editor/PhysicsSetup.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/Editor/PhysicsSetupValidator.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionMasks.cs`
- `realm-of-steel-and-sorcery/ProjectSettings/TagManager.asset` (via script)
- `realm-of-steel-and-sorcery/ProjectSettings/DynamicsManager.asset` (via script)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/PhysicsSetupValidatorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: camadas 6–10, matriz 6↔8 e 7↔8, opções globais e validador que bloqueia o build
  - Given: o estado real do projeto (`TagManager` e `DynamicsManager` lidos dos assets do `ProjectSettings`)
  - When: o teste lê os nomes das camadas 6–10, os 32×32 pares de `Physics.GetIgnoreLayerCollision` e as opções globais
  - Then: os nomes são os de `PhysicsLayers`; só 6↔8 e 7↔8 colidem (todo outro par, incluindo 8↔8 e `Default` × qualquer, ignorado); `simulationMode = Script`, `autoSyncTransforms = false`, `queriesHitTriggers = false`, `queriesHitBackfaces = false`; o `PhysicsSetupValidator` devolve zero erros
  - Given: cenas e prefabs de teste criados em memória, um defeito por caso: collider de cena em `Default`; `isTrigger` na camada 9; um par ligado fora de 6↔8/7↔8 (um caso 8↔8 e um caso `Default`↔6); raiz de ator com escala (1, 1,01, 1)
  - When: o validador roda como no pré-build (`IPreprocessBuildWithReport`)
  - Then: cada caso gera um erro que bloqueia o build (`BuildFailedException` ou o mecanismo da catalogo story 013) e nomeia o objeto ou o par
  - Edge cases: `isTrigger` na camada 10 também é recusado; escala 1 com rotação qualquer passa; um nome de camada trocado (camada 8 chamada `Actors`) é recusado; a matriz é restaurada no teardown de cada teste

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/PhysicsSetupValidatorTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md` (`PhysicsLayers`), `production/epics/catalogo/story-013-erro-de-validacao-bloqueia-build.md` (padrão de bloqueio do build)
- Unlocks: story 003, story 015, story 017
