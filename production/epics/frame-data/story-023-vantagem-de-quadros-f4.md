# Story 023: Para fraco_1 (fim 34, contato 12) e reação leve de 28, a ferramenta calcula vantagem +6 e classifica as ligações em 16, 22 e 26

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 18; F4)
**Requirement**: `TR-framedata-???` — nenhum TR do registro cobre a ferramenta de balanceamento F4 (não é regra de execução)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (fichas imutáveis do §2, lidas pela ferramenta)
**ADR Decision Summary**: A F4 não é regra de execução: é ferramenta de desenho e de IA, calculada sobre as fichas imutáveis.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: `Realm.Core.FrameData` sem engine
- Forbidden: nunca usar LINQ ou closures no passo (a ferramenta não roda no passo, mas fica no mesmo assembly)

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 18 (F4):*

- [ ] **GIVEN** fraco_1 (fim 34, contato 12) e reação leve de 28, **THEN** a ferramenta de balanceamento calcula vantagem +6 e, com velocidades iguais e alcance confirmado, marca ligação em 16 como garantida, em 22 (empate) e 26 como não garantidas

---

## Implementation Notes

*Da F4:*

- `vantagem = duracao_reacao_alvo − (fim_acao_atacante − quadro_contato)`; hit-stop não entra.
- Garantido só o contato estritamente anterior ao primeiro instante de defesa do alvo (12 + 20 = 32 no exemplo, com o segundo fraco acertando 10 quadros após a ligação); empate não é garantido.
- Velocidades diferentes: converter as duas linhas de tempo pelas velocidades antes de comparar (fora do critério, mas a assinatura recebe as velocidades).
- Função pura `FrameAdvantage` em `Realm.Core.FrameData`, para a IA (20) e um futuro painel de balanceamento.

---

## Out of Scope

- Interface de balanceamento no Editor (Open Question do GDD, Vertical Slice)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/FrameAdvantage.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/FrameAdvantageTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F4 e classificação das ligações
  - Given: fraco_1 com fim 34 e contato 12; reação leve de 28 quadros com defesa aberta no quadro 20 da reação (primeira defesa do alvo em 12 + 20 = 32); segundo fraco acertando 10 quadros depois da ligação; velocidades iguais (1.0) e alcance confirmado (valores do exemplo da F4)
  - When: `FrameAdvantage` calcula
  - Then: vantagem = 28 − (34 − 12) = +6
  - Then: ligação em 16 (contato 26 < 32) → garantida; em 22 (contato 32 = 32, empate) → não garantida; em 26 (contato 36) → não garantida
  - Edge cases: reação 0 (super armor) → vantagem −22; alcance não confirmado → nada garantido; o hit-stop não entra (parâmetro ausente da assinatura ou ignorado); velocidades diferentes ficam fora do critério (só a assinatura as recebe)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/FrameAdvantageTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-001-ficha-de-runtime-imutavel.md`
- Unlocks: None
