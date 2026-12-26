# Story 001: O assembly `Realm.Foundation.DevTools` existe só em Editor e build de desenvolvimento, sempre linkado, e o `DevToolsInstaller` (Order 0) registra o `IDevRegistry`

> **Epic**: Debug e balanceamento
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rules 1 e 11)
**Requirement**: `TR-debug-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§4 e §5)
**ADR Decision Summary**: As ferramentas de desenvolvimento vão para assemblies `*.DevTools` com `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`; o núcleo `Realm.Foundation.DevTools` entra no jogo por `[assembly: DevInstaller(typeof(X), Order = 0)]`, descoberto pelo `GameRoot` depois da composição, sem estado estático nem objeto na cena.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: O `||` dentro de uma entrada de `defineConstraints` já passou no spike (`production/qa/evidence/spike-adrs-2026-12-25.md`, item ADR-007 (1): a DLL aparece no DAG de desenvolvimento e não no final). `AlwaysLinkAssemblyAttribute` e `PreserveAttribute` são de `UnityEngine.Scripting`: o asmdef do núcleo tem engine (diferente de Shared/Abstractions).

**Control Manifest Rules (this layer)**:
- Required: `*.DevTools` com `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`, `autoReferenced: false` e linha em `tools/ci/assembly-matrix.json`
- Required: todo `IDevInstaller` tem construtor sem parâmetros, é preservado e só registra fábricas
- Forbidden: namespace terminando em `Debug` (usar `.DevTools`); estado estático; `RuntimeInitializeOnLoadMethod` ou objeto de debug na cena
- Guardrail: ferramentas de desenvolvimento com custo zero no build final

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regras 1 e 11) e ADR-007 §5, escopo desta story:*

- [x] O asmdef `Realm.Foundation.DevTools` existe em `Assets/Game/Foundation/DevTools/` com `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`, `autoReferenced: false` e linha na matriz; o assembly declara `[assembly: AlwaysLinkAssembly]` e `[assembly: DevInstaller(typeof(DevToolsInstaller), Order = 0)]`; o `DevToolsInstaller` (construtor sem parâmetros, `[Preserve]`) publica o `IDevRegistry` no `IDevScope` que recebe em `Install`

---

## Implementation Notes

*Do ADR-007 §4, §5 e Implementation Guidelines 2, 7, 8 e 10:*

- Asmdef gerado pelo template da story 009 do épico `estrutura`; referências por nome: `Realm.Shared`, `Realm.Foundation.Abstractions`, `Realm.Foundation.Bootstrap` e `Realm.Foundation.Catalog` (a linha 56 da `architecture.md` diz que o núcleo depende de `IGameClock` e `IContentCatalog`). As duas últimas entram na matriz agora e no asmdef quando os asmdefs existirem (épicos `bootstrap` e `catalogo`).
- Namespace `Realm.Foundation.DevTools`. Nunca `Realm.Foundation.Debug`: sombrearia `UnityEngine.Debug`.
- `IDevRegistry`, `IDevPanel` e `DevDrawContext` ficam neste assembly, com as assinaturas do ADR-007 Key Interfaces. `DevCommandHandler` é o delegado dos comandos (assinatura definida na story 002).
- `IDevInstaller.Install` recebe `IDevScope : IServiceResolver` com `void Publish<T>(T instance) where T : class` (Abstractions; ADR-007 §5, emenda 2026-12-25). O `GameRoot` cria o escopo de dev sobre o resolvedor selado: `Resolve` procura primeiro no que foi publicado, depois no runtime. O `DevToolsInstaller.Install(IDevScope)` cria o serviço do núcleo (C# puro, dependências por construtor) e o publica como `IDevRegistry`; as extensões (`Order ≥ 100`) o resolvem pelo mesmo escopo. Publicar um tipo que o runtime já registra é erro; o escopo fecha depois do último instalador de dev; sem `static`.
- No próprio `Install`, o núcleo resolve o `IDiagnosticTap` e se anexa (story 010).
- A descoberta dos `DevInstaller` no `GameRoot` (`AppDomain`, filtro por nome, ordem `(Order, nome)`) é do épico `bootstrap`; aqui o teste instancia o instalador direto.
- Acrescentar a referência `Realm.Foundation.DevTools` ao `Realm.Tests.EditMode.Foundation.asmdef` (e ao `Realm.Tests.PlayMode.asmdef`, para as stories 007 e 016).

---

## Out of Scope

- Story 002: comandos (`AddCommand`, execução de linhas)
- Story 017: verificação do build final
- Épico `bootstrap`: a descoberta dos `DevInstaller` no `GameRoot`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Realm.Foundation.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/AssemblyInfo.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/DevToolsInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/IDevRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/IDevPanel.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/DevRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Realm.Tests.EditMode.Foundation.asmdef` (referência nova)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DevToolsInstallerTests.cs`
- `tools/ci/assembly-matrix.json` (linha do 56)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: assembly condicional, sempre linkado, e instalador Order 0
  - Given: o assembly `Realm.Foundation.DevTools` carregado no Editor (EditMode)
  - When: o teste lê os atributos do assembly por reflexão
  - Then: existe `AlwaysLinkAssemblyAttribute` e um `DevInstallerAttribute` com `typeof(DevToolsInstaller)` e `Order == 0`
  - Given: `DevToolsInstaller` instanciado pelo construtor sem parâmetros e um `IDevScope` falso
  - When: `Install(scope)` é chamado
  - Then: o `IDevRegistry` foi publicado no escopo (resolvível por ele), não nulo; o tipo tem `[Preserve]`; nenhum campo estático mutável no assembly (reflexão sobre os tipos)
  - Given: o asmdef e `tools/ci/assembly-matrix.json`
  - Then: o check de assemblies do épico `estrutura` (story 007) passa com `defineConstraints == ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`, `autoReferenced == false` e a linha do 56 presente; plantar `autoReferenced: true` faz o check falhar
  - Edge cases: `Install` chamado duas vezes não cria um segundo registro (ou falha com diagnóstico, nunca duplica); nenhum namespace termina em `.Debug`; a prova de ausência no build final é da story 017

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DevToolsInstallerTests.cs`: must exist and pass

**Status**: [x] EditMode 411/411 — production/qa/evidence/sprint-006-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`IDevInstaller`, `DevInstallerAttribute`, `IDevScope`, `IServiceResolver`), `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`, `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`
- Unlocks: `production/epics/debug/story-002-registro-e-execucao-de-comandos.md`, `production/epics/debug/story-004-estados-e-atalhos-do-debug.md`, `production/epics/debug/story-015-paleta-fora-das-cores-reservadas.md`; as extensões `*.DevTools` dos outros épicos

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 5/5 passing
**Test Evidence**: `production/qa/evidence/sprint-006-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 411/411.

## Calls beyond the design

- DevDrawContext mínimo (frame e uiTime) agora; a story do console amplia
- DevRegistry recusa painel ou comando repetido com InvalidOperationException (comandos sem diferenciar maiúsculas)
- Assembly DevTools entra nas linhas de teste EditMode.Foundation e PlayMode da matriz
