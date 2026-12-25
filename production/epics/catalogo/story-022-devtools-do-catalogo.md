# Story 022: Extensão Realm.Foundation.Catalog.DevTools: comando recarregar, aviso de definição editada no Play Mode e erros de ID ausente na tela

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (regras 10 e 12; UI Requirements; Interactions com Debug 56) e `design/gdd/debug-e-balanceamento.md` (regras 1, 4 e 7; comando `recarregar`)
**Requirement**: `TR-catalogo-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código, assemblies, debug e testes (§5 `*.DevTools`), com ADR-004 §5, §5b e §5c
**ADR Decision Summary**: Cada módulo tem uma extensão `Realm.<Camada>.<Módulo>.DevTools` restrita a `UNITY_EDITOR || DEVELOPMENT_BUILD`, que lê o módulo só pela `internal interface I<Módulo>DevView` (com `InternalsVisibleTo`) e escreve só pelos canais públicos; registra-se com `[assembly: DevInstaller(typeof(X), Order ≥ 100)]`.
**ADR Version**: ADR-007 2026-12-25; ADR-004 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Verificação (1) do ADR-007: `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]` exclui o assembly do build final. `[assembly: UnityEngine.Scripting.AlwaysLinkAssembly]` porque nada o referencia. A tecnologia de painel é a do núcleo do Debug (56).

**Control Manifest Rules (this layer)**:
- Guardrail: ferramentas de desenvolvimento com custo zero no build final
- Required: recarga só entre passos e só no Editor ou build de desenvolvimento
- Forbidden (ADR-007): namespace `Realm.*` terminando em `Debug`; runtime referenciando `*.DevTools`

---

## Acceptance Criteria

*Do Definition of Done do EPIC.md, GDD 6 (regras 10 e 12) e GDD 56 (regra 7), escopo desta story:*

- [ ] Em build de desenvolvimento, a extensão do catálogo registra no console o comando `recarregar` (sucesso publica a nova versão; falha mantém o catálogo e lista os erros no console), mostra um aviso persistente quando uma definição é editada durante o Play Mode até o fim do Play Mode, mostra na tela os erros de "ID ausente" com ID e solicitante, e agenda a verificação de integridade a cada `intervalo_hash`; o assembly não existe no build final

---

## Implementation Notes

*Do ADR-007 §5 e ADR-004 §5/§5c:*

- Asmdef `Realm.Foundation.Catalog.DevTools` em `Assets/Game/Foundation/Catalog/DevTools/`, com `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`, referenciando `Realm.Foundation.Catalog`, `Realm.Foundation.DevTools` e Abstractions (`IDevInstaller`, `IDevScope`); linha na matriz de assemblies.
- `CatalogDevInstaller` implementa `IDevInstaller.Install(IDevScope scope)` com `Order ≥ 100` (decisão 13b do lote do TD): resolve o `IDevRegistry` publicado pelo núcleo (Order 0) para registrar o painel e o comando `recarregar`, e o catálogo do runtime pelo mesmo escopo; não publica tipo já registrado no runtime.
- O catálogo concede `[assembly: InternalsVisibleTo("Realm.Foundation.Catalog.DevTools")]` e declara `internal interface ICatalogDevView` (estado, `Version`, listas por tipo, últimos erros de ausente, erros da última recarga). A extensão lê só por ela.
- `recarregar` chama `ContentCatalog.Reload` (story 021). Aviso de edição no Play Mode: no Editor, detectar alteração do asset original (o jogo usa a cópia) e manter o aviso até sair do Play Mode.
- Verificação de integridade (story 007) a cada recarga e a cada `intervalo_hash` (padrão 2 s de tempo real, em lotes, ADR-004 §5c), com o valor vindo de dados.
- Listas por tipo ficam disponíveis no painel para os comandos de spawn do Debug (`criar <ator_id>`), que são do núcleo e das fábricas.
- Evidência UI: screenshots retidos em `production/qa/evidence/` do console após `recarregar` com erro, do aviso de edição e de um erro de ID ausente na tela.

---

## Out of Scope

- Núcleo do épico `debug`: console, registro de painéis e comandos, sobreposições
- Story 021: lógica da recarga

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/DevTools/Realm.Foundation.Catalog.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/DevTools/CatalogDevInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/DevTools/CatalogDevPanel.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ICatalogDevView.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/CatalogDevToolsTests.cs`
- `production/qa/evidence/catalogo-022-recarregar-erro.png`, `catalogo-022-aviso-edicao.png`, `catalogo-022-id-ausente.png`
- `tools/ci/assembly-matrix.json` (linha de `Realm.Foundation.Catalog.DevTools`)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25; "não existe no build final" é DEFERRED para um build de release, não BLOCKED):*

- **AC-1**: extensão DevTools do catálogo
  - Manual check (console após `recarregar` com erro):
    - Setup: Play Mode em build de desenvolvimento (ou Editor); uma definição editada para ficar inválida (ex.: referência para ID inexistente)
    - Verify: digitar `recarregar` no console do Debug
    - Pass condition: o console lista o erro com ID e caminho; `Version` exibido não muda; o jogo segue com o catálogo anterior. Screenshot `production/qa/evidence/catalogo-022-recarregar-erro.png`. Corrigir e repetir: o console diz que a nova versão foi publicada e `Version` sobe
  - Manual check (aviso de edição no Play Mode):
    - Setup: Play Mode no Editor
    - Verify: editar um campo de uma definição original no Inspector
    - Pass condition: aparece um aviso persistente na tela que continua visível depois de novos quadros e só some ao sair do Play Mode. Screenshot `production/qa/evidence/catalogo-022-aviso-edicao.png`
  - Manual check (ID ausente na tela):
    - Setup: build de desenvolvimento; um sistema de teste pede `item.nao_existe` com solicitante conhecido
    - Verify: observar a tela
    - Pass condition: o erro aparece na tela com o ID e o solicitante. Screenshot `production/qa/evidence/catalogo-022-id-ausente.png`
  - Automated (`CatalogDevToolsTests`): com um relógio de teste, a verificação de integridade é agendada a cada `intervalo_hash` lido de dados (2 s no padrão) e também a cada recarga
  - Edge cases: o asmdef tem `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`; em build de release, o assembly `Realm.Foundation.Catalog.DevTools` não aparece na pasta `Managed`/no build (registrar na evidência quando o primeiro build de release existir); a extensão lê o catálogo só pela `ICatalogDevView`

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: screenshot retido de cada tela tocada em `production/qa/evidence/` (console após `recarregar` com erro, aviso de edição, erro de ID ausente)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-002-consulta-por-tipo-e-tag.md`, `production/epics/catalogo/story-004-id-ausente-sem-excecao.md`, `production/epics/catalogo/story-007-alteracao-em-jogo-recusada.md`, `production/epics/catalogo/story-021-recarga-validada-durante-golpe.md`; núcleo do épico debug (stories a criar)
- Unlocks: None
