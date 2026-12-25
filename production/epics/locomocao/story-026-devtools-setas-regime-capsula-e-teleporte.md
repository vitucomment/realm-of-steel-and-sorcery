# Story 026: DevTools da Locomoção — setas de velocidade e intenção, regime, cápsula e colisões em gizmo, teleporte

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-???`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (com ADR-007 para `*.DevTools`)
**ADR Decision Summary**: `ILocomotionTeleport` é o caminho de teste para reposicionar atores; a extensão `Realm.Core.Locomotion.DevTools` só referencia o módulo pela `ILocomotionDevView` e o `Realm.Foundation.DevTools`, compilada só com `UNITY_EDITOR || DEVELOPMENT_BUILD`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Desenho pelas primitivas da camada de sobreposições (debug story 020) e painel pelo host (debug story 019), só no `LateUpdate`.

**Control Manifest Rules (this layer)**:
- Required: `*.DevTools` → módulo (só `I<Módulo>DevView`) + `Realm.Foundation.DevTools`; nada de runtime aponta para DevTools
- Forbidden: o painel mudar estado de simulação fora de comandos (teleporte entra como comando aplicado na etapa 3 ou entre passos)

---

## Acceptance Criteria

*Do GDD, UI Requirements (Debug 56), e EPIC.md (Definition of Done):*

- [ ] Num build de desenvolvimento, com as sobreposições ligadas, o ator selecionado mostra a seta de velocidade e a seta de intenção, a cápsula em arame e os contatos do último `Move`, o painel da Locomoção mostra o regime atual (Livre/Guarda/Ação), a velocidade local e "no chão", e o comando de teleporte move o ator pelo `ILocomotionTeleport`; screenshot retido em `production/qa/evidence/`

---

## Implementation Notes

*Do GDD (UI Requirements) e ADR-007 (`*.DevTools`):*

- `ILocomotionDevView` no módulo (leitura: intenção, velocidade, regime, chão, flags do último `Move`, contagem de `Move` por passo).
- `Install(IDevScope scope)` do `LocomotionDevInstaller` (Order ≥ 100) resolve o `IDevRegistry` publicado pelo núcleo no escopo de dev (decisão #13 do TD); painel registrado por `IDevRegistry.AddPanel`; comando `teleporte <x> <z> [yaw]` por `IDevRegistry.AddCommand`, enfileirado e aplicado na etapa 3.
- Cores do `DevToolsConfig` (fora das cores reservadas, debug story 015).
- Requirement: nenhum TR do registro cobre o painel de Debug da Locomoção (`TR-locomocao-???`).

---

## Out of Scope

- Host de painéis, camada de sobreposições e console: épico debug

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/ILocomotionDevView.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/DevTools/Realm.Core.Locomotion.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/DevTools/LocomotionDevTools.cs`
- `production/qa/evidence/locomocao-devtools-[data].png`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: DevTools da Locomoção
  - Manual check:
    - Setup: build de desenvolvimento no Nível 0 ou cena de teste, sobreposições ligadas, um ator selecionado andando, depois em guarda e em ação
    - Verify: seta de velocidade e seta de intenção no ator, com cores do `DevToolsConfig`; cápsula em arame do tamanho do `CharacterController`; contatos do último `Move` visíveis ao encostar numa parede; painel com regime (Livre, Guarda, Ação conforme o estado), velocidade local e "no chão"; comando `teleporte <x> <z> [yaw]` move o ator para o ponto pedido no passo seguinte
    - Pass condition: todos os itens visíveis e coerentes com o estado; o teleporte chega à posição (± 0,05 m) e o regime muda de rótulo nas três situações; screenshot de cada situação (Livre, Guarda, Ação, contato com parede, antes/depois do teleporte) retido em `production/qa/evidence/`

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: screenshot retido em `production/qa/evidence/` do painel e das sobreposições da Locomoção num build de desenvolvimento

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 010, story 022; `production/epics/debug/story-002-registro-e-execucao-de-comandos.md`, `production/epics/debug/story-011-selecao-de-ator.md`, `production/epics/debug/story-019-host-de-paineis.md`, `production/epics/debug/story-020-camada-de-sobreposicoes.md`
- Unlocks: nenhuma (última story do épico)
