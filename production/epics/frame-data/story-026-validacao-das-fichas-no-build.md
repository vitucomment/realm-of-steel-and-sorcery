# Story 026: Janela fora da ação e imbloqueável sem sinal bloqueiam o build, e sinal depois do início da ativa gera aviso

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 2; regra 3; Edge Cases de fichas)
**Requirement**: `TR-framedata-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables (com ADR-009 §5 para o mínimo de 2 quadros da janela `golpe`)
**ADR Decision Summary**: O `ContentValidator` roda os validadores próprios de cada tipo (`IDefinitionValidator<T>`, registrado pelo dono); um `IPreprocessBuildWithReport` executa a validação e lança `BuildFailedException` em qualquer erro; avisos vão ao console e ao relatório.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH (pipeline de build e validador de Editor, herdado do ADR-004)
**Engine Notes**: O validador fica em `Realm.Core.FrameData.Editor` (Editor only); a lógica de regras é C# puro sobre o DTO, testável em EditMode sem asset.

**Control Manifest Rules (this layer)**:
- Required: fichas validadas no Editor e no build (ADR-004)
- Forbidden: runtime referenciando `*.Editor` ou `*.Authoring` de outro módulo

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 2 [Build]:*

- [ ] **GIVEN** uma janela [30, 40] numa ação de 36 quadros, **THEN** erro de validação; **GIVEN** uma ação `imbloqueavel` sem janela de sinal, **THEN** erro; **GIVEN** um sinal que começa depois do início da ativa, **THEN** aviso; e um build com ficha em erro falha com `BuildFailedException`

---

## Implementation Notes

*Da regra 3 do GDD, ADR-004 e ADR-009 §5:*

- Regras de erro: janela fora de [0, fim_acao]; fases que não cobrem a ação; `inicio_ativa > fim_ativa`; ligação de combo para ID inexistente; `imbloqueavel` sem sinal imbloqueável; janela `golpe` com menos de 2 quadros (ADR-009 §5); `janela_buffer` fora de 4–20 no asset global.
- Regras de aviso: sinal começando depois do início da ativa; `cancelamento_defesa` antes da fase ativa (finta); sinal de parry que não termina no início da ativa.
- `FrameSheetRules` (puro, no módulo ou no Editor) devolve a lista de achados; o `IDefinitionValidator<ActionFrameData>` só adapta (cada módulo valida o próprio DTO; ADR-002 Key Interfaces; ADR-007 §2). O asset `ActionDefinition` mora em `Realm.Core.FrameData.Authoring`; quem grava no asset a pré-assadura do 4 é `Realm.Core.FrameData.Editor`, que referencia o Editor do 4 (Editor → Editor, para baixo).
- Evidência de build: log de um build de desenvolvimento com uma ficha inválida de teste, falhando, guardado em `production/qa/evidence/`.

---

## Out of Scope

- `ContentValidator` e o gancho de build em si: épico `catalogo`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/Editor/Realm.Core.FrameData.Editor.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/Editor/FrameSheetValidator.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/FrameSheetRules.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/FrameSheetRulesTests.cs`
- `production/qa/evidence/frame-data-026-build-falha-ficha-invalida.log`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: regras da ficha (EditMode, `FrameSheetRules` puro)
  - Given: ação de 36 quadros (fim 35) com uma janela [30, 40]
  - Then: `FrameSheetRules` devolve um achado de erro que cita a janela e a ação
  - Given: ação `imbloqueavel` sem janela `sinal` Imbloqueavel
  - Then: erro
  - Given: sinal que começa depois do início da fase ativa
  - Then: aviso, sem erro
  - Given: ficha válida de referência
  - Then: lista de achados vazia
  - Edge cases (um `[TestCase]` por regra das notas): janela [0, 35] na ação de 36 → sem erro (limite); janela golpe de 1 quadro → erro; fases que não cobrem a ação → erro; `inicio_ativa > fim_ativa` → erro; ligação de combo para ID inexistente → erro; `janela_buffer` 3 e 21 → erro, 4 e 20 → ok; `cancelamento_defesa` antes da ativa → aviso; sinal de parry que não termina no início da ativa → aviso
- **AC-2**: build falha com ficha em erro — **DEFERRED** (exige build)
  - Manual check: Setup: catálogo com uma ficha de teste inválida (janela [30, 40] em ação de 36 quadros) incluída num build de desenvolvimento. Verify: o build para com `BuildFailedException` citando a ação e a regra; com a ficha corrigida, o build passa. Pass condition: log do build falho guardado em `production/qa/evidence/`
  - Validador: `IDefinitionValidator<ActionFrameData>`; o AC-1 não depende do adaptador

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/FrameSheetRulesTests.cs`: must exist and pass
- Build: `production/qa/evidence/frame-data-026-build-falha-ficha-invalida.log`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-001-ficha-de-runtime-imutavel.md`, épico `catalogo` (`ContentValidator`, `IDefinitionValidator<T>` e `IPreprocessBuildWithReport`: `production/epics/catalogo/`, stories em criação)
- Unlocks: None
