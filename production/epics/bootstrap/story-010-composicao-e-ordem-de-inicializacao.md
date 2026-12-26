# Story 010: Com a ordem 6 → 1 → 52 → 56 na configuração, os serviços inicializam nessa ordem, registrada no log, e o estado vai para Carregando

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: L
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§1, emendado pelo ADR-007 §4)
**ADR Decision Summary**: A cena `Bootstrap` é a primeira do build e nunca descarrega; um único `GameRoot` cria os instaladores listados no `BootstrapConfig`, roda os `Install` nessa ordem (cada um registra fábricas preguiçosas) e resolve os serviços por construtor; só em Editor e build de desenvolvimento, depois, roda os `IDevInstaller` descobertos.
**ADR Version**: 2026-12-25 (ADR-003 e ADR-007)

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: `[UnityEngine.Scripting.Preserve]` em todo instalador com engine e `link.xml` com um `<assembly>` por nome completo (o curinga no nome do assembly não casa no linker do 6.7; emenda do spike no ADR-007). `DefaultExecutionOrder` no `GameRoot`. A descoberta de `IDevInstaller` por `AppDomain.CurrentDomain.GetAssemblies()` fica sob `#if UNITY_EDITOR || DEVELOPMENT_BUILD` (única exceção a `#if` em runtime).

**Control Manifest Rules (this layer)**:
- Required: a cena `Bootstrap` é a primeira do build e nunca descarrega; um único `GameRoot` cria os instaladores listados no `BootstrapConfig`, roda os `Install` e resolve os serviços por construtor
- Required: todo `IServiceInstaller` e `IDevInstaller` tem construtor sem parâmetros, é preservado e só registra fábricas
- Forbidden: framework de injeção de terceiros (VContainer, Zenject) no MVP
- Forbidden: `Resources.Load`, `FindObjectOfType`/`FindFirstObjectByType` ou campos estáticos mutáveis para ligar módulos [static_service_lookup]
- Forbidden: alterar `BootstrapConfig` em runtime

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 1:*

- [x] **GIVEN** a configuração com a ordem 6 → 1 → 52 → 56, **WHEN** o jogo inicia, **THEN** os serviços inicializam exatamente nessa ordem (registrada no log) e o estado vai para Carregando

---

## Implementation Notes

*Do ADR-003 §1 e ADR-007 §4 e §5:*

- `ServiceRegistry` implementa `IServiceRegistry` e `IServiceResolver` (Abstractions): fábricas preguiçosas, construção única por contexto na primeira resolução, ciclo é erro com a cadeia no diagnóstico.
- `BootstrapConfig` (ScriptableObject, lido por referência direta, fora do catálogo) guarda os instaladores em ordem como `SerializableType`, cada um com a marca obrigatório/opcional, mais os knobs do GDD. Nunca alterado em runtime.
- `GameRoot.Awake`: cria cada instalador pelo tipo, roda os `Install` na ordem, resolve os serviços, registra os `ISimulationStep` e os participantes do `LateUpdate`, e então (só Editor/dev) cria o escopo de dev (`IDevScope : IServiceResolver` com `Publish<T>(T instance) where T : class`) sobre o resolvedor selado, descobre e roda os `IDevInstaller` na ordem `(Order, nome do assembly)`, cada `Install(IDevScope)`; o escopo fecha depois do último instalador de dev. `Resolve` procura primeiro no publicado e depois no runtime; publicar um tipo que o runtime já registra é erro (ADR-007 §5, emenda 2026-12-25). O núcleo DevTools (Order 0) publica o `IDevRegistry`; as extensões (Order ≥ 100) o resolvem. `Update`: `GameStateMachine.ResolvePending()` → `SimulationLoop`. `LateUpdate`: orquestrador (story 007).
- **Ordem registrada no log.** Pelo ADR-007 §4, a ordem do `BootstrapConfig` decide a ordem dos `Install`, não a das construções (que seguem as dependências). O teste verifica a ordem dos `Install` (6 → 1 → 52) e a do `IDevInstaller` do Debug (56) por último, pois o 56 entra pela descoberta de DevTools e não pela lista (ADR-003 §1 emendado). Ver contradição registrada no relatório da criação das stories.
- O `IDiagnosticSink` do Bootstrap é um distribuidor: guarda os últimos 64 diagnósticos num anel e expõe `IDiagnosticTap { void Attach(IDiagnosticSink listener); void Detach(IDiagnosticSink listener); }` (Abstractions); o anel é reenviado no `Attach`. O núcleo DevTools resolve o `IDiagnosticTap` e se anexa no próprio `Install` (ADR-007 §5, emenda 2026-12-25).
- O teste PlayMode usa instaladores falsos em `Tests/Support` no lugar dos reais (catálogo, input e áudio ainda não existem), um `BootstrapConfig` de teste e verifica o `StateChanged(Inicialização → Carregando)`.
- `link.xml` em `Assets/Game/` lista `Realm.Foundation.Bootstrap` pelo nome completo; a validação que compara essa lista com os asmdefs é do épico `catalogo` (`ContentValidator`).

---

## Out of Scope

- Story 011: serviço obrigatório que falha
- Story 015: serviço opcional que falha
- Story 012: zerar estado sem recarga de domínio
- Story 014: carga da primeira cena
- Épico `catalogo`: a validação de Editor que recusa instalador inexistente ou sem construtor vazio

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameRoot.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/ServiceRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/BootstrapConfig.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/SerializableType.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/BootstrapInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/link.xml`
- `realm-of-steel-and-sorcery/Assets/Scenes/Bootstrap.unity`
- `realm-of-steel-and-sorcery/Assets/Content/Config/BootstrapConfig.asset`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/ServiceRegistryTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/ServiceInitOrderTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/Bootstrap/FakeServiceInstallers.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ordem de inicialização por dados (vale a ordem do ADR: Debug 56 entra por `IDevInstaller`, depois dos de jogo)
  - Given (EditMode): `ServiceRegistry` com instaladores falsos 6, 1, 52, 56 configurados nessa ordem, com logger falso
  - When: a composição roda
  - Then: a ordem de `Install`/`Initialize` registrada é exatamente 6, 1, 52, 56; o log tem uma linha por serviço nessa ordem; trocar a ordem no config troca a ordem registrada
  - Given (PlayMode, `Tests/PlayMode/Bootstrap/`): a cena Bootstrap com um `BootstrapConfig` de teste usando `FakeServiceInstallers`
  - When: o jogo inicia
  - Then: o log captado por `LogAssert`/listener tem a mesma ordem e o estado passa a Carregando
  - Given: um `IDevInstaller` falso que publica um `IDevRegistry` falso e outro de Order maior que o resolve; um terceiro que publica um tipo já registrado pelo runtime
  - Then: o segundo recebe o publicado; o terceiro falha com diagnóstico; depois do último instalador de dev, `Publish` falha
  - Edge cases: tipo de instalador inexistente no config falha com nome claro (não `NullReference`); instalador duplicado é recusado; em build sem dev, o 56 não aparece e a ordem dos outros se mantém

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Bootstrap/ServiceInitOrderTests.cs` e `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/ServiceRegistryTests.cs`: must exist and pass

**Status**: [x] EditMode 326/326 — production/qa/evidence/sprint-004-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-001-fila-de-transicoes-com-prioridade.md`, `production/epics/bootstrap/story-006-simulation-loop-passo-fixo.md`, `production/epics/bootstrap/story-007-orquestrador-do-late-update.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`
- Unlocks: `production/epics/bootstrap/story-011-servico-obrigatorio-falha.md`, `production/epics/bootstrap/story-012-zerar-estado-sem-recarga-de-dominio.md`, `production/epics/bootstrap/story-013-play-pela-cena-bootstrap.md`, `production/epics/bootstrap/story-014-primeira-cena-por-dados.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-004-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 326/326.

## Calls beyond the design

- PlayMode 3/3 em production/qa/evidence/sprint-004-playmode.xml: GameRoot com instaladores falsos registra a ordem e entra em Carregando; a cena Bootstrap é a 0 do build e liga o BootstrapConfig real.
- A lógica da composição fica na classe pura Composition (testável em EditMode); o GameRoot só a chama. O BootstrapInstaller registra os serviços do próprio Bootstrap antes da lista do config, sem linha no log de ordem; o BootstrapConfig é registrado pelo GameRoot.
- A descoberta de IDevInstaller só olha assemblies cujo nome termina em .DevTools, para instaladores de teste não entrarem no jogo no Editor. Ainda não existe assembly DevTools, então o 56 é verificado em EditMode com entradas falsas.
- Falha de instalador de dev vira diagnóstico DevInstallerFailed (21) e o jogo segue; publicar tipo do runtime gera DevPublishRejected (20) e lança exceção.
- Ainda não há instaladores reais de 6, 1 e 52: o BootstrapConfig.asset nasce com a lista vazia. Os passos de simulação e participantes de LateUpdate dos módulos ainda não são registrados pela composição; o laço nasce só com o PhysicsSyncStep. O registro por módulo entra com o primeiro módulo que tiver passo.
- Cena e asset foram gerados por um script de Editor temporário (removido depois). A referência ao config na cena foi corrigida no YAML, e o teste PlayMode da cena real protege essa ligação. SampleScene continua no build, depois da Bootstrap.
- Realm.Tests.PlayMode passou a referenciar Shared, Abstractions e Bootstrap (matriz atualizada). AssemblyInfo do Bootstrap expõe internals aos testes EditMode e PlayMode.
