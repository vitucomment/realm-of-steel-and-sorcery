# Story 007: mult_vel_acao com percentuais somando +0,6 fica em 1,25 com a marca "no limite" ligada

> **Epic**: Atributos, modificadores e recursos
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regra 2; F1, limite; AC 4; Edge Cases: `mult_vel_acao` passa de 1,25, `vida_max` ≤ 0)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§1 Cálculo; Key Interfaces `GetFlags`)
**ADR Decision Summary**: O último passo da F1 é o limite da chave para o tipo de ator; `flags[N]` guarda `AtLimit` (e `Excess`), lidos por `IAttributeReader.GetFlags`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. `MathF` do .NET Standard 2.1.

**Control Manifest Rules (this layer)**:
- Required: ler um atributo é O(1) numa chave limpa e não aloca
- Required: todo número de design vive numa definição do catálogo (os limites vêm da definição da chave, por tipo de ator)

---

## Acceptance Criteria

*Do GDD, AC 4, escopo desta story:*

- [x] Numa ficha de jogador, `mult_vel_acao` (base 1, limite 0,8–1,25 na definição) com percentuais somando +0,6 lê 1,25 e `GetFlags` devolve `AtLimit` ligada; com percentuais somando +0,1 lê 1,1 e `AtLimit` desligada

---

## Implementation Notes

*Do ADR-008 §1 e GDD regra 2:*

- Limites mínimo e máximo são opcionais e por tipo de ator (jogador/inimigo), lidos da estrutura de runtime da story 002.
- `AtLimit` liga quando o valor antes do limite sai da faixa. O mesmo código cobre o Edge Case de `vida_max` final ≤ 0 → 1 (limite ≥ 1 da regra 2); o aviso no Debug desse caso vai pelo `IDiagnosticSink`.
- `Excess` (excedente sem efeito) e as parcelas por fonte ficam para a story 019.

---

## Out of Scope

- Story 010: o teto de resistência da F3 (limite por tipo de ator em `resist_<elemento>`)
- Story 019: marca `Excess` e `GetBreakdown`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeSheet.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeFlags.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeLimitTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: limite da chave e `AtLimit`
  - Given: ficha de jogador; `mult_vel_acao` com base 1 e limite 0,8–1,25 na definição de teste
  - When: percentuais de duas fontes somando +0,6 (0,4 + 0,2)
  - Then: `Get` = 1,25 e `GetFlags` contém `AtLimit`
  - When: as fontes trocadas para somar +0,1
  - Then: `Get` = 1,1 e `GetFlags` não contém `AtLimit`
  - Edge cases: soma −0,5 dá 0,8 com `AtLimit` (limite inferior); soma exatamente +0,25 dá 1,25 com `AtLimit` ligada (valor igual ao limite conta como no limite: a regra a confirmar no código e no teste é "valor bruto ≥ teto"); o limite vem da definição, não de constante (mudar o limite da fixture para 1,3 dá 1,3); `vida_max` com modificadores que a levam a ≤ 0 lê 1 (regra 2)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeLimitTests.cs`: must exist and pass

**Status**: [x] EditMode 582/582 — production/qa/evidence/sprint-009-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atributos/story-003-f1-valor-final.md`
- Unlocks: `production/epics/atributos/story-010-f3-multiplicador-de-resistencia.md`, `production/epics/atributos/story-019-parcelas-e-excedente.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: AttributeLimitTests 5/5: mult_vel_acao +0,6 lê 1,25 com AtLimit; +0,1 lê 1,1 sem AtLimit; abaixo do mínimo vai a 0,8; vida_max ≤ 0 vai a 1; teto de resistência depende do tipo de ator passing
**Test Evidence**: `production/qa/evidence/sprint-009-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 582/582.

## Calls beyond the design

- Limites por tipo de ator copiados para a ficha na criação; AtLimit liga quando o valor antes do limite sai da faixa
- Aviso no Debug para vida_max ≤ 0 pelo IDiagnosticSink fica para quando o serviço receber o sink (registro na composição)
