# Story 015: O build mede a memória dos metadados do catálogo do MVP, mostra o valor (≤ 64 MB) no relatório e avisa do teto com 20 000 definições de 16 KB

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 14, [Build]; F1; Tuning Knobs `teto_mem_catalogo`)
**Requirement**: `TR-catalogo-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: Metadados carregados no boot e assets pesados fora do catálogo; o relatório de build mostra a memória dos metadados ≤ 64 MB e o aviso de teto com o catálogo sintético de 20 000 definições (Validation Criteria).
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: A medição usa o tamanho serializado das definições (o YAML de texto ou `Profiler.GetRuntimeMemorySizeLong` no Editor, a escolher e documentar); nenhuma das duas foi reverificada no 6.7. F1: `mem_catalogo = n_defs × tam_medio_def × (1 + fator_indices)`.

**Control Manifest Rules (this layer)**:
- Required: todo build passa pelo `ContentValidator`
- Forbidden: referenciar asset pesado diretamente em definição
- Guardrail: catálogo dentro do orçamento; `teto_mem_catalogo` 64 MB vem do `CatalogConfig`

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [ ] (F1) **GIVEN** o catálogo do MVP, **WHEN** o build mede a memória dos metadados, **THEN** ela fica ≤ 64 MB e o valor aparece no relatório. **GIVEN** um catálogo de teste com 20 000 definições de 16 KB, **THEN** o build emite o aviso de teto (AC 14)

---

## Implementation Notes

*Do GDD F1 e ADR-004 Validation Criteria:*

- `CatalogMemoryEstimator` (Editor) calcula `n_defs`, `tam_medio_def` medido e `fator_indices` (estimado a partir do número de entradas de índice: IDs, tipos, tags, apelidos) e devolve `mem_catalogo`. O valor entra no relatório de validação da story 013.
- Acima de `teto_mem_catalogo` é **aviso** (não erro): o GDD diz "o aviso de build pega". O aviso diz que assets pesados podem ter vazado para os metadados.
- O catálogo sintético de 20 000 × 16 KB não deve ir para `Assets/`: gere em memória no teste EditMode do estimador (dados de fábrica, não arquivo). A evidência de build com o catálogo do MVP fica em `production/qa/evidence/catalogo-015-evidence.md` com o valor medido.
- A regra que rejeita campo `UnityEngine.Object` pesado fora de `AssetReference` (mitigação do ADR-004, Risks) não é desta story: fica na story 020, junto com a instalação do Addressables.

---

## Out of Scope

- Story 016: tempo de montagem (F2)
- Story 020: instalação do Addressables e conteúdo real do MVP

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/CatalogMemoryEstimator.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/CatalogMemoryEstimatorTests.cs`
- `production/qa/evidence/catalogo-015-evidence.md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25; a medição do catálogo do MVP no build é DEFERRED até o conjunto da story 020 existir, não BLOCKED):*

- **AC-1**: memória dos metadados (F1) no relatório e aviso de teto
  - Given: catálogo sintético em memória com 20 000 definições de 16 KB cada (fábrica, nada em `Assets/`) e `teto_mem_catalogo` 64 MB lido da config de teste
  - When: o `CatalogMemoryEstimator` calcula `mem_catalogo`
  - Then: o valor é ≥ 20 000 × 16 KB (≈ 312,5 MiB) e o relatório de validação contém um Aviso de teto (severidade Aviso, não Erro), citando possível vazamento de assets pesados
  - Given: catálogo sintético pequeno (ex.: 10 definições de 4 KB)
  - Then: sem aviso; `mem_catalogo` aparece no relatório
  - Given (build real): o catálogo do MVP
  - Then: o relatório do build mostra `mem_catalogo` ≤ 64 MB; valor, `n_defs` e data registrados em `production/qa/evidence/catalogo-015-evidence.md`
  - Edge cases: `n_defs = 0` não divide por zero; valor exatamente no teto não avisa (≤ passa); o método de medição escolhido (YAML de texto ou `Profiler`) fica documentado na evidência; se o build for medido antes da story 020, registrar o `n_defs` e remedir quando o conjunto do MVP fechar

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/CatalogMemoryEstimatorTests.cs` passando + valor do build do MVP em `production/qa/evidence/catalogo-015-evidence.md`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-013-erro-de-validacao-bloqueia-build.md`
- Unlocks: None
