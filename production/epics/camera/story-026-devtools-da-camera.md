# Story 026: Em build de desenvolvimento, Realm.Core.Camera.DevTools sobrepõe candidatos com pontuação, visão e alvo travado, mostra enquadramento e distâncias, e o comando de câmera livre troca o alvo de seguimento

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (regras de leitura e escrita por canais declarados; linha Câmera (2) das interações) e `design/gdd/camera-e-lock-on.md` (regra 1; Interactions, Debug (56))
**Requirement**: N/A — sem TR registrado; extensão de debug do módulo (Definition of Done do EPIC.md); a barreira de build é TR-debug-001, do épico `debug`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5, `*.DevTools`), sobre o ADR-005
**ADR Decision Summary**: Cada módulo pode ter uma extensão `*.DevTools`, restrita a Editor e build de desenvolvimento, que lê o módulo só por uma `internal interface I<Módulo>DevView` e se registra no núcleo `Realm.Foundation.DevTools` por `[assembly: DevInstaller(..., Order ≥ 100)]`; o `Install` recebe um `IDevScope` (emenda 2026-12-25 do ADR-007, decisão 13), do qual a extensão resolve o `IDevRegistry` publicado pelo núcleo (Order 0).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]` e `[assembly: UnityEngine.Scripting.AlwaysLinkAssembly]` (ADR-007 §4–5); texto do painel em UI Toolkit de runtime, como o núcleo do 56; marcas em cena pelo desenho de sobreposição do núcleo do 56.

**Control Manifest Rules (this layer)**:
- Required: extensão `*.DevTools` lê o módulo só pela `I<Módulo>DevView` e escreve só por canais públicos declarados (ADR-007)
- Forbidden: runtime referenciando `*.DevTools` [runtime_references_devtools_assembly]
- Guardrail: ferramentas de desenvolvimento com custo zero no build final

---

## Acceptance Criteria

*Do EPIC.md (Definition of Done), GDD 56 (linha Câmera) e GDD 2 (regra 1), escopo desta story:*

- [ ] Num build de desenvolvimento com a arena do MVP, a sobreposição de câmera marca cada candidato elegível com pontuação F1, visão (livre/bloqueada) e o alvo travado em destaque, o painel mostra enquadramento atual, distância desejada e real, `LockedDistance` e contagem de perda de visão, e o comando de câmera livre troca o alvo de seguimento e o devolve ao jogador; os screenshots (sobreposição com trava e câmera livre) ficam retidos em `production/qa/evidence/`

---

## Implementation Notes

*Do ADR-007 §5, GDD 56 e GDD 2, regra 1:*

- Asmdef `Realm.Core.Camera.DevTools` em `Assets/Game/Core/Camera/DevTools/`, referências: `Realm.Core.Camera`, `Realm.Foundation.DevTools`, Shared, Abstractions; `[assembly: InternalsVisibleTo("Realm.Core.Camera.DevTools")]` no módulo para a `internal interface ICameraDevView` (candidatos com pontuação e visão do último cálculo, enquadramento, distâncias, contagem de perda de visão).
- `CameraDevInstaller.Install(IDevScope scope)` resolve o `IDevRegistry` no escopo de dev (publicado pelo núcleo); a extensão não registra nada no resolvedor do jogo.
- Escrita só pelo canal declarado do GDD 56: troca do alvo de seguimento (câmera livre). O rig expõe esse canal (ex.: `SetFollowTargetOverride`), usado só pelo DevTools; ele não pula a colisão nem escreve na simulação.
- Um comando para forçar o enquadramento (Exploração/Combate livre) ajuda a story 024 sem a IA (20); é opcional e deve passar pelo mesmo tipo de canal.
- Leitura por quadro sem alocação de string por linha (buffers reutilizados), dentro do `teto_debug` do GDD 56.

---

## Out of Scope

- Núcleo do console, registro de painéis e sobreposições (épico `debug`)
- Indicador de trava do jogo (HUD 50)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/DevTools/Realm.Core.Camera.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/DevTools/CameraDevInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/DevTools/CameraOverlay.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/DevTools/FreeCameraCommand.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/ICameraDevView.cs`
- `production/qa/evidence/` (screenshots da sobreposição com trava e da câmera livre)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: DevTools da câmera
  - Manual check:
    - Setup: build de desenvolvimento com a arena do MVP, pelo menos 3 candidatos (um atrás de parede) e trava ativa
    - Verify: a sobreposição marca cada elegível com a pontuação F1 e visão livre/bloqueada, com o travado em destaque; o painel mostra enquadramento atual, distância desejada e real, `LockedDistance` e contagem de perda de visão (que sobe ao bloquear a visão); o comando de câmera livre troca o alvo de seguimento e o devolve ao jogador
    - Pass condition: valores da sobreposição batem com o cálculo (pontuação conferida à mão num candidato, ± 0,01); câmera livre volta ao jogador sem salto fora da colisão; screenshots (sobreposição com trava e câmera livre) retidos em `production/qa/evidence/`
  - Automatizável junto: leitura por quadro do painel sem alocação (`Is.Not.AllocatingGCMemory()`) em PlayMode
  - DEFERRED (aceito): screenshots exigem a arena do MVP

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: screenshots retidos da sobreposição de câmera (com trava) e da câmera livre em `production/qa/evidence/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-021-alvo-publicado-igual-para-os-leitores.md`, `production/epics/camera/story-019-colisao-com-trava-libera-a-visao.md`; núcleo do épico debug (stories a criar), em `production/epics/debug/`
- Unlocks: None
