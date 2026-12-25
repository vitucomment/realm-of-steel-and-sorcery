# Story 001: Definição `locomocao.<arquetipo>` e cápsula cinemática configurada

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes
**ADR Decision Summary**: `CharacterController` clássico por ator na raiz de simulação, camada `ActorBody`; raio, altura, `stepOffset` e `slopeLimit` vêm de `locomocao.<arquetipo>`; `skinWidth = 0,1 × raio`, `minMoveDistance = 0`, `enableOverlapRecovery = true`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `CharacterController` de GameObjects (anterior ao corte); referência de física escrita para 6.3, não reverificada no 6.7. O Character Controller do Entities (core no 6.7) é proibido. Definição no padrão Authoring do ADR-004/ADR-007 (ScriptableObject que embrulha DTO `[Serializable]`).

**Control Manifest Rules (this layer)**:
- Required: ator = raiz de simulação (`CharacterController`, colliders) + filho visual; colliders só na raiz; escala uniforme 1 na raiz
- Required: `minMoveDistance = 0`
- Forbidden: Character Controller do Entities; `Rigidbody` para lógica de jogo no MVP

---

## Acceptance Criteria

*Do GDD, Core Rules 1 e Tuning Knobs, com ADR-010 §2:*

- [ ] Uma definição `locomocao.<arquetipo>` com velocidades, acelerações, giros, `tau_empurrao`, `vel_separacao`, `massa_separacao`, `gravidade`, raio, altura, `altura_degrau` e `inclinacao_max` é lida pelo catálogo, e ao nascer um ator desse arquétipo o `CharacterController` da raiz fica com raio, altura, `stepOffset = altura_degrau`, `slopeLimit = inclinacao_max`, `skinWidth = 0,1 × raio`, `minMoveDistance = 0` e `enableOverlapRecovery = true`; valor fora da faixa segura dos Tuning Knobs é recusado pelo validador de conteúdo

---

## Implementation Notes

*Do ADR-010 §2, ADR-007 (Authoring) e GDD Tuning Knobs:*

- DTO `LocomotionDefinition` (`[Serializable]`, campos em unidades do GDD: m/s, m/s², °/s, s, m, graus) em `Realm.Core.Locomotion`; asset `LocomotionDefinitionAsset` em `Realm.Core.Locomotion.Authoring`, registrado no catálogo pelo adaptador do padrão (catálogo story 006).
- Padrões do GDD: `vel_andar` 1.6, `vel_trote` 3.8, `vel_corrida` 5.8, `vel_guarda` 2.2, `aceleracao` 16, `desaceleracao` 24, `vel_giro_livre` 720, `vel_giro_guarda` 360, `tau_empurrao` 0.15, `vel_separacao` 1.0, `altura_degrau` 0.3, `inclinacao_max` 45, `mult_vel_min`/`max` 0.5/1.3, `limiar_andar` 0.5.
- A configuração da cápsula acontece em `IActorLifecycleParticipant.OnSpawned` (ordem dos participantes: atores story 007), antes de qualquer `Move`.
- Regras de validação (faixas seguras) entram no `ContentValidator` do catálogo como regra do tipo `locomocao`.
- Nada estático (GDD regra 16): parâmetros por instância, lidos do catálogo na composição.

---

## Out of Scope

- Story 002: camadas e matriz de física
- Story 003: o `Move` na etapa 3
- Conjunto de definições do MVP no build: catálogo story 020

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/Realm.Core.Locomotion.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionDefinition.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/CapsuleSetup.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/Authoring/Realm.Core.Locomotion.Authoring.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/Authoring/LocomotionDefinitionAsset.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/LocomotionDefinitionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: definição `locomocao.<arquetipo>` lida pelo catálogo, cápsula configurada no nascimento, faixas seguras validadas
  - Given: uma `LocomotionDefinition` da fábrica de teste com os padrões do GDD e raio 0,4, altura 1,8, `altura_degrau` 0,3, `inclinacao_max` 45, registrada num catálogo de teste pelo adaptador Authoring
  - When: o catálogo é carregado e um ator desse arquétipo nasce (`OnSpawned` chamado num GameObject com `CharacterController`)
  - Then: o catálogo devolve a definição com todos os campos listados no critério iguais aos do asset; o `CharacterController` fica com `radius` 0,4, `height` 1,8, `stepOffset` 0,3, `slopeLimit` 45, `skinWidth` 0,04 (± 1e-6), `minMoveDistance` 0 e `enableOverlapRecovery` true
  - Given: uma definição por vez com um campo fora da faixa segura dos Tuning Knobs (um caso por campo com faixa: abaixo do mínimo e acima do máximo)
  - When: o `ContentValidator` roda
  - Then: a definição é recusada com erro que nomeia o campo e o arquétipo; os valores exatamente nos limites da faixa passam
  - Edge cases: dois arquétipos com raios diferentes dão `skinWidth` diferentes (nada estático, regra 16); `OnSpawned` de reuso do pool reconfigura a cápsula com a definição nova; raio 0 ou negativo é recusado pelo validador, nunca chega à cápsula

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/LocomotionDefinitionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`, `production/epics/catalogo/story-006-data-catalog-padrao-authoring.md`, `production/epics/catalogo/story-013-erro-de-validacao-bloqueia-build.md`, `production/epics/atores/story-007-ordem-dos-participantes-de-ciclo-de-vida.md`
- Unlocks: todas as stories seguintes deste épico; `production/epics/catalogo/story-020-conteudo-do-mvp-valida-no-build.md`
