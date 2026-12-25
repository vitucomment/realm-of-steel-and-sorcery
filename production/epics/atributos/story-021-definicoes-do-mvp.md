# Story 021: As definições reais das chaves do MVP e da classe guerreiro passam no ContentValidator e dão vida 200 e postura 124

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Config/Data
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regra 2, catálogo do MVP; F2, exemplo do guerreiro; Tuning Knobs)
**Requirement**: `TR-atributos-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables (§1, §6), com ADR-008 §1
**ADR Decision Summary**: Uma definição = um ScriptableObject em texto (Force Text) em `Assets/Content/Definitions/<tipo>/`, com ID estável e prefixo registrado; todo build passa pelo `ContentValidator`.
**ADR Version**: ADR-004 2026-12-24; ADR-008 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH (do catálogo, ADR-004)
**Engine Notes**: Assets YAML criados pelo Editor (menu de criação do `Authoring`), nunca escritos à mão fora do Editor. Nenhum Addressable aqui.

**Control Manifest Rules (this layer)**:
- Required: todo número de design vive numa definição do catálogo, com validação que bloqueia o build
- Forbidden: nunca `Resources.Load` para conteúdo

---

## Acceptance Criteria

*Do GDD regra 2 e F2, escopo desta story:*

- [ ] Existem em `Assets/Content/Definitions/` uma definição `atributo.<nome>` para cada chave da tabela da regra 2 do GDD (com `resist_` para fogo, gelo, raio, veneno e físico) e `atributos.jogador.guerreiro` com bases 80/60/0, primários F14 V12 D10 I6 e os coeficientes padrão da F2; o `ContentValidator` passa sem erro e o smoke check registra que a ficha do guerreiro montada desse catálogo lê `vida_max` 200 e `postura_max` 124

---

## Implementation Notes

*Do ADR-004 §1 e GDD Tuning Knobs:*

- Valores e limites exatamente os da regra 2 (padrões, limites por tipo de ator, exibida ou não). Quais chaves são "exibidas" não está explícito na tabela do GDD: proposta `vida_max`, `postura_max`, `mana_max`, `dano_fisico`, `dano_magico`, `defesa_fisica`, `resist_*`, `mult_vel_acao`, `mult_vel_movimento` (as que o inventário mostra); confirmar com o game-designer na revisão.
- Arquétipos de inimigo (`atributos.<arquetipo>`) ficam nos épicos da IA (20) e dos Chefes (21), e o do boneco do marco M1 no épico que cria o boneco; não aqui.
- Evidência Config/Data: `production/qa/smoke-[data].md` com a saída do validador e da leitura da ficha.

---

## Out of Scope

- Arquétipos de inimigo e do boneco de treino
- Story 022: criação da ficha na arena

---

## Files

- `realm-of-steel-and-sorcery/Assets/Content/Definitions/atributo/*.asset`
- `realm-of-steel-and-sorcery/Assets/Content/Definitions/atributos/atributos.jogador.guerreiro.asset`
- `production/qa/smoke-[data].md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1** (Config/Data, evidência por smoke check): definições reais do MVP
  - Manual check:
    - Setup: projeto aberto no Editor com as definições em `Assets/Content/Definitions/`
    - Verify: (1) existe uma definição `atributo.<nome>` por linha da regra 2 do GDD, com as cinco `resist_` (fogo, gelo, raio, veneno, físico), e padrão, limites por tipo de ator e tipo iguais à tabela; (2) a marca exibida segue a lista provisória da story (`vida_max`, `postura_max`, `mana_max`, `dano_fisico`, `dano_magico`, `defesa_fisica`, `resist_*`, `mult_vel_acao`, `mult_vel_movimento`); (3) `atributos.jogador.guerreiro` tem bases 80/60/0, F14 V12 D10 I6 e os coeficientes padrão da F2; (4) o `ContentValidator` roda sem erro; (5) a ficha do guerreiro montada desse catálogo lê `vida_max` 200 e `postura_max` 124
    - Pass condition: os 5 itens conferem e `production/qa/smoke-[data].md` registra a saída do validador e as duas leituras
  - Edge cases: se um teste EditMode já carrega o catálogo real e confere as duas leituras, ele vale como reforço, não substitui o registro do smoke; mudar a lista de exibidas depois da decisão do game-designer exige repetir só o item (2)

---

## Test Evidence

**Story Type**: Config/Data
**Required evidence**:
- Config/Data: smoke check pass (`production/qa/smoke-*.md`)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-002-definicoes-do-catalogo-e-chaves.md`, `production/epics/atributos/story-008-f2-primarios-do-jogador.md`, `production/epics/atributos/story-020-validacao-de-build-dos-modificadores.md`; manifesto e `ContentValidator` do épico `catalogo` (`production/epics/catalogo/`, stories a criar)
- Unlocks: `production/epics/atributos/story-022-ficha-no-ciclo-de-vida-da-arena.md`
