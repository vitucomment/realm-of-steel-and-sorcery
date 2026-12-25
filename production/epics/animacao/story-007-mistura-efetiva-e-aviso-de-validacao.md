# Story 007: Mistura efetiva de cancelamento é 0,05 e mistura que come a antecipação gera aviso

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regras 2 e 6; F3; Tuning Knobs; critério 7)
**Requirement**: `TR-animacao-???` — nenhum TR do registro cobre a mistura (F3)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual (com ADR-004 para a definição e o validador)
**ADR Decision Summary**: A duração da mistura vem da F3 (`mistura_entrada` ou, em cancelamento, o menor entre ela e `mistura_cancelamento`). Os campos de reprodução moram na definição `acao`. Lote do TD, decisão 4: a classe `ActionDefinition` (`[DefinitionType("acao", owner: "GDD 4/5")]`) é declarada em `Realm.Core.FrameData.Authoring` (épico frame-data) e compõe o DTO `ActionAnimationData`, declarado em `Realm.Foundation.Animation` (dono dos campos de animação: este módulo); o adaptador registra `IDataCatalog<ActionAnimationData>` para o 4. Cada módulo valida o próprio DTO: o validador de `ActionAnimationData` é deste épico.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `ActionAnimationData` é um DTO `[Serializable]` (o `ScriptableObject` `ActionDefinition` que o contém é do épico frame-data) com `AssetReferenceT<AnimationClip>` (Addressables, ADR-004). A F3 é C# puro no núcleo; o validador roda no Editor.

**Control Manifest Rules (this layer)**:
- Required: toda definição herda de `Definition`, fica em `Assets/Content/Definitions/<tipo>/` e tem o prefixo do tipo registrado
- Required: campos de definição são privados serializados, com getters; referência a clipe é `AssetReferenceT<T>`
- Forbidden: setter público ou método que altere definição em jogo; campo do tipo `Definition` dentro de uma definição
- Required: todo build passa pelo `ContentValidator` (erro bloqueia; aviso vai ao relatório)

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 7:*

- [ ] (F3) **GIVEN** um cancelamento de uma ação com mistura_entrada 0.08, **THEN** a mistura efetiva é 0.05. **GIVEN** uma ação com antecipação 0.15 s e mistura 0.08, **THEN** a validação do banco emite aviso (0.08 > 0.05).

---

## Implementation Notes

*Do GDD (regra 2, F3) e do ADR-004 §1 e §4:*

- `BlendMath.Effective(mistura_entrada, isCancel, mistura_cancelamento)` = `isCancel ? min(mistura_entrada, mistura_cancelamento) : mistura_entrada`, cortada na duração da ação (edge case do GDD). `mistura_cancelamento` vem do `AnimationConfig` (story 003).
- `ActionAnimationData` (DTO em `Realm.Foundation.Animation`, parte da definição `acao`) com os campos de reprodução da regra 2: `clipe` (`AssetReferenceT<AnimationClip>`), `fps_clipe`, `mistura_entrada`, `loop`, `root_motion`, `escala_root`, `camada` (corpo inteiro/aditiva), `eventos_quadro` (quadro de referência, `EventId`), `velocidade_base`, `categoria` (para `morte`). Faixas declaradas: `mistura_entrada` 0–0.3, `escala_root` 0.8–1.2, `velocidade_base` 0.8–1.25.
- `t_antecipacao` é campo do Frame data (5), em `ActionFrameData` (`Realm.Core.FrameData`), não neste DTO. A regra do aviso cruza os dois DTOs e por isso é emitida pelo validador de `ActionDefinition` em `Realm.Core.FrameData.Authoring`, que vê os dois (decidido pelo Igris 2026-12-25); este épico mantém o critério e o teste do aviso, que roda sobre esse validador com os dois valores por fábrica.
- `ActionAnimationDataValidator` valida só o próprio DTO: **erro** quando `escala_root` sai de 0.8–1.2 com `root_motion` (edge case do GDD: build bloqueado). O **aviso** (não erro) `mistura_entrada > t_antecipacao / 3` é emitido pelo validador de `ActionDefinition` (`Realm.Core.FrameData.Authoring`, épico frame-data), que cruza os dois DTOs. Nota de implementação: se `IDefinitionValidator<T>` exigir `T : Definition`, o validador do DTO entra por um adaptador no frame-data (verificar ao implementar).
- Conversão `ActionAnimationData` → `ActionPlayback` (struct de runtime imutável da story 001) na montagem; o núcleo só consulta por handle dentro do laço.

---

## Out of Scope

- Story 010: trilhas de raiz e de combate e o hash do clipe (validação de trilha)
- Campos de janela (dano, cancelamento, invencibilidade) e o validador das fichas: épico frame-data

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Core/BlendMath.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/ActionAnimationData.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Editor/Realm.Foundation.Animation.Editor.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/Editor/ActionAnimationDataValidator.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/BlendMathTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/ActionAnimationDataValidatorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: mistura efetiva (F3) e aviso de validação
  - Given: definição com mistura_entrada 0.08 e mistura_cancelamento 0.05
  - When: `PlayAction(..., isCancel: true)`
  - Then: a mistura efetiva é 0.05; com `isCancel: false` é 0.08
  - Given: definição com t_antecipacao 0.15 s e mistura_entrada 0.08
  - When: o validador de `ActionDefinition` (frame-data, que chama o `ActionAnimationDataValidator`) roda
  - Then: exatamente 1 aviso (não erro), com o ID da ação e 0.08 > 0.05
  - Edge cases: antecipação 0.4 com mistura 0.08 → sem aviso; antecipação 0.15 com mistura 0.05 → sem aviso (a regra é ≤); mistura_cancelamento maior que mistura_entrada → usa mistura_entrada

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/BlendMathTests.cs` e `ActionAnimationDataValidatorTests.cs` (mesma pasta): must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-006-tempo-corre-durante-a-mistura.md`; `production/epics/catalogo/` (`Definition`, `DefinitionTypeAttribute`, `IDefinitionValidator<T>`, `ContentValidator`; stories a criar); `production/epics/frame-data/story-001-ficha-de-runtime-imutavel.md` (declaração de `ActionDefinition`, que compõe `ActionAnimationData`; só para o catálogo real, os testes desta story usam fábrica)
- Unlocks: `production/epics/animacao/story-009-ordem-no-meio-da-mistura-sem-salto.md`, `production/epics/animacao/story-010-root-motion-do-clipe-step.md`, `production/epics/animacao/story-015-morte-congela-e-ignora-ordens.md`, `production/epics/animacao/story-016-acao-inexistente-nao-toca-nada.md`
