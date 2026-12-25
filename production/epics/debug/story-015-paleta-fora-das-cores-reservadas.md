# Story 015: As cores das sobreposições vêm de dados e a validação recusa qualquer cor dentro das zonas reservadas do combate

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 5, Tuning Knob "Cores das sobreposições", Visual/Audio Requirements)
**Requirement**: `TR-debug-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5)
**ADR Decision Summary**: Painéis, sobreposições e medição de custo ficam no núcleo `Realm.Foundation.DevTools`; o resto do comportamento segue o GDD 56.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Conversão RGB → HSV com `Color.RGBToHSV` (existe antes do corte) ou função própria; a validação roda no Editor (`OnValidate`/validador do asset) e no carregamento do `DevToolsConfig`.

**Control Manifest Rules (this layer)**:
- Required: números e cores de design em dados
- Forbidden: estado estático
- Guardrail: nenhum

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 5 e Tuning Knobs), escopo desta story:*

- [ ] As cores das sobreposições vêm do `DevToolsConfig` (padrão magenta para hitbox ativa, cinza para hitbox fora da janela, ciano para janelas) e a validação recusa, com a chave e a zona no erro, qualquer cor dentro das zonas reservadas do combate da art bible §4.2 (vermelho-perigo, branco-frio, amarelo-quente)

---

## Implementation Notes

*Da art bible `design/art/art-bible.md` §4.2 (fonte das zonas, em HSV):*

- Vermelho-perigo: H 350–10°, S ≥ 75%, V ≥ 85%. Branco-frio: S ≤ 15%, V ≥ 92% (e a regra da zona do parry: S < 45% com V > 80% pertence ao branco-frio). Amarelo-quente: H 47–58°, S ≥ 70%, V ≥ 92%.
- As zonas ficam numa tabela de dados do núcleo com a referência à seção da art bible, não espalhadas no código.
- **Atenção ao cinza:** um cinza claro (S ≤ 15%, V > 80%) cai na zona do parry. O padrão precisa de V ≤ 80% (ex.: cinza médio). O teste cobre esse caso.
- Ciano das janelas fica perto do elemento água/gelo (H 183–192°), que não é reservado: permitido, mas vale a nota na revisão do lead (story 020).
- Uma cor recusada mantém o valor anterior válido.

---

## Out of Scope

- Story 020: desenho com essas cores
- Extensão do épico `frame-data`/Ataque: hitbox magenta na janela ativa de um imbloqueável (critério 11)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Overlays/DevPalette.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Overlays/ReservedColorZones.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DevPaletteTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: paleta de dados validada contra as zonas reservadas
  - Given: `DevToolsConfig` padrão
  - When: a validação roda
  - Then: zero erros; hitbox ativa é magenta, fora da janela é cinza com V ≤ 80%, janelas é ciano
  - Given: uma cor em cada zona, por caso de teste: vermelho-perigo (H 0°, S 90%, V 90%), branco-frio (S 10%, V 95%), amarelo-quente (H 52°, S 80%, V 95%)
  - Then: cada uma é recusada com a chave da cor e o nome da zona no erro, e a chave mantém o valor anterior válido
  - Edge cases: borda da faixa circular H 355° e H 8° (S 80%, V 90%) recusadas; H 11° aceita; cinza claro S 10% V 85% recusado (zona do parry, S < 45% e V > 80%); cinza S 10% V 80% aceito; ciano H 185° aceito; valores de borda são o ponto do teste (exceção da regra de dados inline)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DevPaletteTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-001-assembly-nucleo-devtools.md`
- Unlocks: `production/epics/debug/story-020-camada-de-sobreposicoes.md`
