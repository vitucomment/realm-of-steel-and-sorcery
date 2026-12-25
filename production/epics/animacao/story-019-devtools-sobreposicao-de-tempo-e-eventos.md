# Story 019: Extensão Animation.DevTools mostra, por ator, quadro atual, ação e eventos

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (Interactions, linha Debug 56: "sobreposição com quadro atual, ação e eventos"; Edge Cases "clipe não carregou"); `design/gdd/debug-e-balanceamento.md` (painéis)
**Requirement**: `TR-animacao-???` — nenhum TR do registro cobre a extensão de debug
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes
**ADR Decision Summary**: Debug em assemblies `*.DevTools` com `defineConstraints UNITY_EDITOR || DEVELOPMENT_BUILD`, que leem o módulo só por `I<Módulo>DevView` e escrevem só por canais públicos; custo zero no build final.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: A UI da sobreposição segue o que o núcleo do épico debug escolher (UI Toolkit, ADR-013). Conferir que o build final não contém o assembly.

**Control Manifest Rules (this layer)**:
- Required: `*.DevTools` referencia só o módulo (`I<Módulo>DevView`) e `Realm.Foundation.DevTools`
- Guardrail: ferramentas de desenvolvimento com custo zero no build final
- Forbidden: a sobreposição escrever no núcleo

---

## Acceptance Criteria

*Do Definition of Done do EPIC.md e da linha Debug (56) das Interactions do GDD:*

- [ ] Com o build de desenvolvimento, o pedido do Debug (56) para um ator mostra a sobreposição com a ação atual, o quadro_ref, o estado de reprodução e os últimos eventos de quadro disparados, e um ID de ação inexistente ou clipe não carregado aparece na tela; captura retida em `production/qa/evidence/`.

---

## Implementation Notes

*Do ADR-007 (DevTools) e do GDD 56:*

- `IAnimationDevView` em `Realm.Foundation.Animation`: leitura por ator de `CurrentAction`, `ReferenceFrame`, estado, `EffectiveSpeed`, últimos N eventos (anel pré-alocado) e o último ID ausente (story 016).
- `Realm.Foundation.Animation.DevTools` (asmdef com `defineConstraints UNITY_EDITOR || DEVELOPMENT_BUILD`): o `AnimationDevInstaller` (extensão, Order ≥ 100) recebe o `IDevScope` em `IDevInstaller.Install`, resolve o `IDevRegistry` que o núcleo (Order 0) publicou nele e registra a sobreposição (`DevInstallerAttribute`); lote do TD, decisão 13.
- Captura: `production/qa/evidence/animacao-devtools-sobreposicao-[data].png`, com uma ação em curso e eventos visíveis, mais uma segunda com o ID ausente.

---

## Out of Scope

- Linha do tempo de janelas do Frame data (painel do épico frame-data)
- Console e registro de comandos: núcleo do épico debug

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/IAnimationDevView.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/DevTools/Realm.Foundation.Animation.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/DevTools/AnimationDevOverlay.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/DevTools/AnimationDevInstaller.cs`
- `production/qa/evidence/animacao-devtools-sobreposicao-[data].png`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: sobreposição de animação no Debug
  - Manual check:
    - Setup: build de desenvolvimento, ator executando um golpe, sobreposição aberta pelo Debug (56) para esse ator
    - Verify: mostra a ação atual, o quadro_ref avançando, o estado de reprodução e os últimos eventos de quadro; depois de pedir um ID inexistente, o ID aparece na tela
    - Pass condition: as duas capturas retidas em `production/qa/evidence/animacao-devtools-sobreposicao-[data].png` (ação em curso e ID ausente); num build de release o assembly DevTools não existe

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: captura retida de cada estado da sobreposição em `production/qa/evidence/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-004-pausa-do-bootstrap-retoma-no-mesmo-quadro.md`, `production/epics/animacao/story-016-acao-inexistente-nao-toca-nada.md`; núcleo do épico debug (stories a criar), `production/epics/debug/`
- Unlocks: nenhuma story (última do épico)
