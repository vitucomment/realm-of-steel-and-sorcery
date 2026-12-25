# Story 018: Com a carga do catálogo configurada para falhar, o banco vai para Falhou e o Bootstrap entra em Erro com "Falha ao iniciar: Banco de dados"

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 13; States and Transitions; Interactions com Bootstrap 59)
**Requirement**: `TR-catalogo-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables (§5b), com ADR-003 para o Bootstrap
**ADR Decision Summary**: Falha ao montar (manifesto ausente, erro de leitura, catálogo vazio) leva o catálogo a Falhou; o Bootstrap trata o catálogo como serviço obrigatório, o primeiro da ordem, e entra em Erro com "Falha ao iniciar: Banco de dados".
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Depende do `GameRoot`, do `BootstrapConfig` e do estado Erro do `GameStateMachine` (ADR-003), entregues pelo épico `bootstrap`. Play Mode sem recarga de domínio: o estado Falhou não pode vazar para o Play Mode seguinte.

**Control Manifest Rules (this layer)**:
- Required: a cena `Bootstrap` é a primeira do build; um único `GameRoot` cria os instaladores listados no `BootstrapConfig`
- Required: só o `GameStateMachine` muda o estado
- Required: configuração do Bootstrap e do próprio catálogo lida por referência direta, fora do catálogo

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [ ] **GIVEN** o carregamento do catálogo configurado para falhar, **WHEN** o Bootstrap inicia, **THEN** o banco vai para Falhou e o Bootstrap (59) entra em Erro com "Falha ao iniciar: Banco de dados" (entre sistemas, 6 → 59) (AC 13)

---

## Implementation Notes

*Do ADR-004 §5b e ADR-003:*

- Lado do catálogo (esta story): `ContentCatalog.Build` vai para `Failed` com manifesto nulo, erro de leitura ou catálogo vazio (GDD F1: `n_defs = 0` é corrompido). Em Falhou, consultas respondem como ausente.
- `CatalogInstaller : IServiceInstaller` registra só a fábrica do catálogo (ADR-007 §4) e expõe o resultado da inicialização de serviço obrigatório no contrato que o Bootstrap define. O nome do serviço exibido é "Banco de dados".
- Lado do Bootstrap: a ordem de serviços (catálogo primeiro) e a transição para Erro são do épico `bootstrap`; esta story só pluga o catálogo nesse contrato e prova a integração.
- Teste de integração: `BootstrapConfig` de teste com um `CatalogManifest` vazio ou nulo; o `GameRoot` sobe e o estado final é Erro com o texto esperado. A tela de Erro usa o texto pt-BR padrão do UXML (ADR-013 §8), independente do catálogo.
- `link.xml` / `[Preserve]` no `CatalogInstaller` (ADR-007 diretriz 10).

---

## Out of Scope

- Épico `bootstrap` (`production/epics/bootstrap/`): `GameRoot`, ordem de serviços, estado Erro e tela de Erro
- Story 005: consulta em Não iniciado

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/CatalogInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ContentCatalog.cs` (estado Falhou)
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Catalog/CatalogBootstrapFailureTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: falha do catálogo leva o Bootstrap a Erro
  - Given: (lado do catálogo, EditMode) `ContentCatalog.Build` com manifesto nulo; e, em outro caso, com manifesto vazio (`n_defs = 0`)
  - When: `Build` roda
  - Then: estado `Failed`; nenhuma exceção escapa; consultas seguintes devolvem ausente
  - Given: (integração, PlayMode) `BootstrapConfig` de teste apontando para um `CatalogManifest` vazio ou nulo
  - When: o `GameRoot` sobe
  - Then: o catálogo termina em `Failed` e o `GameStateMachine` termina em Erro com o texto "Falha ao iniciar: Banco de dados" (o nome do serviço vem do `CatalogInstaller`); nenhum serviço posterior ao catálogo é iniciado
  - Edge cases: um segundo Play Mode com config válida (sem recarga de domínio) sobe Pronto, sem herdar `Failed`; manifesto com erro de leitura (asset corrompido simulado) também vai a `Failed`; `CatalogInstaller` tem `[Preserve]` ou está no `link.xml` (verificação da regra da story 014)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Catalog/CatalogBootstrapFailureTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-005-consulta-antes-do-boot.md`; stories do épico `bootstrap` em `production/epics/bootstrap/` que entregam `GameRoot`, `BootstrapConfig`, ordem de serviços obrigatórios e o estado Erro (em criação)
- Unlocks: None
