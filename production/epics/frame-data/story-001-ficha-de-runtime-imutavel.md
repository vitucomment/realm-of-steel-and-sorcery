# Story 001: Na montagem, o DTO ActionFrameData vira uma ficha de runtime imutável com janelas ordenadas, bitmask e ligações resolvidas

> **Epic**: Frame data e arbitragem
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Core Rules, regra 2)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§2, "Fichas"; com ADR-007 padrão Authoring e ADR-004 para o catálogo)
**ADR Decision Summary**: `ActionFrameData` é um DTO `[Serializable]` declarado no módulo; na montagem do catálogo ele é copiado para uma estrutura imutável de runtime com fases, janelas por tipo em arrays ordenados por início, categorias aceitas como bitmask, ligações de combo resolvidas para `ActionId` e atributos da ação.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, .NET Standard 2.1. O módulo nunca vê `ScriptableObject`: lê o próprio DTO por `IDataCatalog<T>.TryGet(DefHandle, out T)` (ADR-007).

**Control Manifest Rules (this layer)**:
- Required: `Realm.Core.FrameData` com `noEngineReferences: true`, referenciando só `Realm.Shared`, `Realm.Foundation.Abstractions` e módulos sem engine
- Required: zero alocação no passo — fichas imutáveis pré-montadas (ADR-009)
- Forbidden: o 5 nunca referencia `Realm.Foundation.Animation` nem `IActionPlayer` [frame_data_references_animation_assembly]

---

## Acceptance Criteria

*Do ADR-009 §2 e da regra 2 do GDD, escopo desta story:*

- [x] Na montagem, o DTO `ActionFrameData` vira uma `ActionFrameSheet` imutável: fases, janelas por tipo em arrays ordenados por início, categorias aceitas em bitmask, ligações de combo resolvidas para `ActionId` e atributos da ação (`categoria`, `prioridade_forcada`, `imbloqueavel`, `parryavel`), sem referência ao DTO de origem

---

## Implementation Notes

*Do ADR-009 §2, ADR-007 (padrão Authoring) e regra 2 do GDD:*

- Cria o asmdef `Realm.Core.FrameData` em `Assets/Game/Core/FrameData/` a partir do template da story 009 do épico `estrutura` (`noEngineReferences: true`, `autoReferenced: false`, referências `Realm.Shared` e `Realm.Foundation.Abstractions`). Acrescenta a referência ao asmdef de teste `Realm.Tests.EditMode.Core`.
- `WindowKind` (Abstractions) cobre `golpe`, `cancelamento_combo`, `cancelamento_defesa`, `invencibilidade`, `super_armor`, `giro`, `mobilidade`, `sinal`. Cada janela guarda início e fim inclusivos e o dado do tipo: ID da forma de acerto (`golpe`), categorias e ligações (`cancelamento_combo`), categorias (`cancelamento_defesa`), nível (`super_armor`), `vel_giro` (`giro`), `SignalType` (`sinal`), `velocidade` (`mobilidade`: 0–1, padrão 1; multiplicador da velocidade de locomoção, decidido pelo Igris 2026-12-25).
- Ligação de combo: (categoria pedida → `ActionId` de destino), resolvida por ID textual para `ActionId` na montagem. Uma ligação que não resolve não é erro aqui (é da validação, story 026); a ficha a omite e registra pelo `IDiagnosticSink`.
- Arrays dimensionados uma vez na montagem; nenhuma coleção cresce depois. A ficha expõe só leitura (`ReadOnlySpan<T>` ou indexadores).
- O ScriptableObject `ActionDefinition` (prefixo `acao`) mora em `Realm.Core.FrameData.Authoring` e compõe dois DTOs simples: `ActionAnimationData` (declarado em `Realm.Foundation.Animation`, campos do 4) e `ActionFrameData` (declarado em `Realm.Core.FrameData`, campos do 5). O adaptador registra as duas projeções: `IDataCatalog<ActionAnimationData>` para o 4 e `IDataCatalog<ActionFrameData>` para o 5; cada módulo valida o próprio DTO (ADR-002 Key Interfaces; ADR-007 §2). Esta story entrega o DTO, o construtor da ficha, o asmdef do Authoring e os testes.
- `Realm.Foundation.Abstractions` é um assembly só, organizado em pastas por domínio com o mesmo namespace (decisão de 2026-12-25): a referência acima não muda se o assembly for dividido depois; dependência satisfeita pela story 002 do épico `estrutura`.

---

## Out of Scope

- Story 026: validação das fichas no Editor e no build
- Story 003: leitura do quadro de referência do relógio
- Stories 005–021: uso das janelas pela arbitragem

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/Realm.Core.FrameData.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/ActionFrameData.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/ActionFrameSheet.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/FrameSheetBuilder.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/Authoring/Realm.Core.FrameData.Authoring.asmdef`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/FrameSheetBuilderTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: DTO `ActionFrameData` → `ActionFrameSheet` imutável
  - Given: um DTO de teste (fábrica de fixtures) com fases, janelas de vários tipos declaradas fora de ordem de início, `cancelamento_combo` com categorias e ligação `fraco → "acao.guerreiro.fraco_2"`, e atributos `categoria`, `prioridade_forcada`, `imbloqueavel`, `parryavel`; um catálogo falso que resolve o ID textual para um `ActionId` conhecido
  - When: `FrameSheetBuilder` monta a ficha
  - Then: cada array de janelas por tipo está ordenado por início, com início/fim inclusivos e o dado do tipo preservados; a bitmask contém exatamente as categorias declaradas; a ligação aponta para o `ActionId` resolvido; os quatro atributos batem com o DTO
  - Then: alterar o DTO depois da montagem (janela, categoria, atributo) não muda nada na ficha (sem referência à origem)
  - Edge cases: ligação para ID inexistente é omitida da ficha e gera um relato no `IDiagnosticSink` falso, sem exceção; tipo de janela ausente devolve span vazio; duas janelas do mesmo tipo com o mesmo início mantêm ordem estável; a ficha não expõe setter nem array mutável (teste por reflexão ou só pela API de leitura)
  - Escopo: o adaptador `Authoring` (`ActionDefinition`) fica fora do teste; o teste cobre só DTO → ficha

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/FrameSheetBuilderTests.cs`: must exist and pass

**Status**: [x] EditMode 430/430 — production/qa/evidence/sprint-006-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md`, `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`, épico `catalogo` (`IDataCatalog<T>` e montagem: `production/epics/catalogo/`, stories em criação)
- Unlocks: todas as demais stories deste épico

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-006-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 430/430.

## Calls beyond the design

- Valores dos enums WindowKind (8 tipos), ActionCategory (None mais as 9 categorias da regra 2) e SignalType (None, Unblockable, Parry) preenchidos em Realm.Foundation.Abstractions
- Ficha guarda as janelas num array só, agrupado por tipo e ordenado por início com inserção estável, mais offsets por tipo; Windows(kind) devolve ReadOnlySpan sem alocação
- IActionIdResolver no próprio módulo resolve o ID textual na montagem; ligação não resolvida gera DiagnosticCode.FrameDataLinkUnresolved (22) com detail = handle da ação
- ActionDefinition (acao) em Realm.Core.FrameData.Authoring projeta por ora só ActionFrameData; a projeção ActionAnimationData entra com Realm.Foundation.Animation
- Fase ativa ausente: activeStart negativo, PhaseAt devolve Preparacao até o fim da ação
- Realm.Core.Damage passa a referenciar Realm.Core.FrameData, fechando a linha da matriz da dano-001
