# Story 017: Em build de desenvolvimento, o painel Atores de Realm.Foundation.Actors.DevTools lista slot, geração, tipo e arquétipo de cada ator vivo e o tamanho das filas pendentes

> **Epic**: Registro de atores e spawner da arena
> **Status**: Ready
> **Layer**: Foundation
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (regras 4 e 6; o épico não tem GDD próprio)
**Requirement**: N/A — sem TR registrado; extensão de debug do módulo (Definition of Done do EPIC.md); a barreira de build é TR-debug-001, do épico `debug`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5, `*.DevTools`), sobre o registro do ADR-009
**ADR Decision Summary**: Cada módulo pode ter uma extensão `*.DevTools`, restrita a Editor e build de desenvolvimento, que lê o módulo só por uma `internal interface I<Módulo>DevView` e se registra no núcleo `Realm.Foundation.DevTools` por `[assembly: DevInstaller(..., Order ≥ 100)]`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]` e `[assembly: UnityEngine.Scripting.AlwaysLinkAssembly]` (ADR-007 §4–5); painel em UI Toolkit de runtime, como o núcleo do 56.

**Control Manifest Rules (this layer)**:
- Required: extensão `*.DevTools` lê o módulo só pela `I<Módulo>DevView` e escreve só por canais públicos declarados (ADR-007, diretriz 9)
- Forbidden: runtime referenciando `*.DevTools` [runtime_references_devtools_assembly]
- Guardrail: ferramentas de desenvolvimento com custo zero no build final

---

## Acceptance Criteria

*Do EPIC.md (Definition of Done), GDD 56 regras 4 e 6 e ADR-007 §5, escopo desta story:*

- [ ] Num build de desenvolvimento com a arena do MVP, F2 mostra o painel Atores com uma linha por slot vivo (slot, geração, `ActorKind`, ID do arquétipo), em ordem crescente, destacando o ator selecionado (alvo travado, ou o jogador), mais os contadores de nascimentos e liberações pendentes; o screenshot fica retido em `production/qa/evidence/`

---

## Implementation Notes

*Do ADR-007 §5 e GDD 56:*

- Asmdef `Realm.Foundation.Actors.DevTools` em `Assets/Game/Foundation/Actors/DevTools/`, referências: `Realm.Foundation.Actors`, `Realm.Foundation.DevTools`, Shared, Abstractions (`IDevInstaller`, `IDevScope`); `[assembly: InternalsVisibleTo("Realm.Foundation.Actors.DevTools")]` no módulo para a `internal interface IActorRegistryDevView` (contadores de fila, arquétipo por slot).
- `ActorsDevInstaller` implementa `IDevInstaller.Install(IDevScope scope)` (decisão 13b do lote do TD): resolve o `IDevRegistry` que o núcleo (Order 0) publicou no escopo de dev e registra o painel; o `IActorRegistry`/`IActorRegistryDevView` vêm do runtime pelo mesmo escopo. O instalador não publica tipo que o runtime já registra (erro) e não guarda o escopo depois do `Install`.
- Só leitura: o painel não pede nascimento nem liberação. Os comandos `criar`/`remover` do GDD 56 são da "Fábrica de atores (20/21)", não deste painel.
- Leitura por quadro sem alocação de string por linha (buffers reutilizados), dentro do `teto_debug` do GDD 56.
- O GDD 56 não lista um painel "Atores" entre os do MVP (regra 4); este painel cumpre o Definition of Done do épico (ver relatório).

---

## Out of Scope

- Núcleo do console, registro de painéis e F2 (épico `debug`)
- Comandos `criar`/`remover` (IA/Chefes)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/DevTools/Realm.Foundation.Actors.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/DevTools/ActorsDevInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/DevTools/ActorsPanel.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/IActorRegistryDevView.cs`
- `production/qa/evidence/` (screenshot do painel Atores)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: painel Atores (DEFERRED: exige build de desenvolvimento com a arena do MVP)
  - Manual check:
    - Setup: build de desenvolvimento, arena do MVP com jogador e ao menos 2 inimigos; abrir com F2 e escolher o painel Atores
    - Verify: uma linha por slot vivo, em ordem crescente, com slot, geração, `ActorKind` e ID do arquétipo; o jogador destacado sem alvo; com alvo travado, o alvo destacado; os contadores de nascimentos e liberações pendentes visíveis (0 em repouso)
    - Pass condition: o painel bate com o estado (ex.: matar e liberar um inimigo remove a linha; a geração do slot reaproveitado sobe) e os screenshots (sem alvo e com alvo) ficam retidos em `production/qa/evidence/`
  - Edge cases: se o travamento de alvo ainda não existir no build, registrar o caso do jogador e anotar o do alvo como pendente

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: screenshot retido do painel Atores em `production/qa/evidence/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atores/story-016-liberacao-devolve-ao-pool.md`; núcleo do épico debug (stories a criar), em `production/epics/debug/`
- Unlocks: None
