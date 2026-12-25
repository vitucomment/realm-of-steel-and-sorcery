# Story 018: Numa ação sem janela de mobilidade, HasMobility é falso com o movimento pressionado, e o ator só se move pelo root motion

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 13; regra 12)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§5 "Giro e mobilidade", §7)
**ADR Decision Summary**: `HasMobility(actor)` é consultado pela Locomoção (3) na etapa 3: verdadeiro em Livre ou dentro de uma janela `mobilidade`; fora disso, o input de movimento é ignorado e o corpo se move só pelo root motion.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca deixar as consultas de `IActionArbiter` mudarem estado

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 13, na parte do 5 (a aplicação só do root motion é verificada no épico `locomocao`):*

- [ ] **GIVEN** uma ação sem janela de mobilidade, **WHEN** o input de movimento está pressionado, **THEN** `HasMobility` é falso em todos os quadros da ação (o ator se move só pelo root motion), verdadeiro dentro de uma janela `mobilidade` e verdadeiro em Livre

---

## Implementation Notes

*Do ADR-009 §5:*

- `IActionArbiter.GetMobilitySpeed(ActorId actor)` é um multiplicador 0–1 da velocidade de locomoção (ADR-009 §5 e §7, emenda 2026-12-25; decidido pelo Igris 2026-12-25): em Livre devolve 1; dentro de uma ação devolve o campo `velocidade` da janela `mobilidade` ativa (story 001) e 0 fora dela. `HasMobility` = `GetMobilitySpeed > 0`, logo verdadeiro em Livre e o critério abaixo vale. O deslocamento da mobilidade usa tempo de ação, então o hit-stop o congela junto com a ação.
- O 5 não lê input: o "input pressionado" só existe no teste da Locomoção. Aqui o teste prova que a resposta depende só do estado e da janela.
- O critério inteiro do GDD (corpo movido só pelo root motion) fecha com um teste do épico `locomocao` que usa um dublê deste `IActionArbiter`.

---

## Out of Scope

- Aplicação do movimento: épico `locomocao`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/MobilityQueryTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `HasMobility` depende só de estado e janela
  - Given: ação A sem janela `mobilidade` e ação B com `mobilidade` [10, 20]
  - When: o ator percorre todos os quadros de A
  - Then: `HasMobility` é falso em todos
  - When: o ator percorre B
  - Then: verdadeiro de 10 a 20, falso fora
  - Given: ator em Livre
  - Then: verdadeiro
  - `GetMobilitySpeed`: 1 em Livre; o `velocidade` da janela ativa (ex.: 0,5 → 0,5; padrão 1); 0 fora de janela e em PosturaQuebrada, Reagindo e Morto sem janela
  - Edge cases: PosturaQuebrada, Reagindo e Morto sem janela → falso; o 5 não tem entrada de input (o teste confirma que nenhuma API de input existe no arranjo); "move só pelo root motion" fecha no épico `locomocao` com dublê deste `IActionArbiter`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/MobilityQueryTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-005-invencibilidade-quadro-a-quadro.md`
- Unlocks: épico `locomocao` (regime em ação)
