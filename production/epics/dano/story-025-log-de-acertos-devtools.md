# Story 025: Em build de desenvolvimento, o painel Acertos de Realm.Core.Damage.DevTools lista cada acerto resolvido com o resultado de cada estágio e os termos de F1

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (UI Requirements, "Debug (56): log de acertos com cada estágio e os termos de F1"; Interactions, linha Debug (56))
**Requirement**: `TR-dano-004` (consumidor Debug do `HitResolved`)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação ("Canais de passo do 15": `HitResolved` tem o Debug (56) como consumidor), com ADR-007 (assemblies `*.DevTools`, `IDevInstaller`) e ADR-008 (inscrição só na composição)
**ADR Decision Summary**: O Debug lê o `HitResolved` na 6b como qualquer consumidor; a extensão `Realm.Core.Damage.DevTools` existe só em build de desenvolvimento, registrada por `IDevInstaller`, e não altera o lote.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: O painel usa o host de painéis do núcleo do épico debug; o assembly DevTools sai do build final pela constraint de define do ADR-007.

**Control Manifest Rules (this layer)**:
- Required: inscrições em `IStepEventSink<T>` só na composição; o `SubscriptionToken` é descartado com o contexto
- Forbidden: nunca guardar o `ReadOnlySpan` nem mudar estado de jogo dentro de `OnEvents`; nunca inserir dano no lote a partir de um assinante
- Global: build final sem código de debug

---

## Acceptance Criteria

*Do GDD 15, UI Requirements (linha do Debug 56), conforme o Definition of Done do EPIC.md:*

- [ ] Em build de desenvolvimento, com dois acertos resolvidos na arena de teste (um normal e um em bloqueio), o painel Acertos mostra uma linha por acerto, mais recente no topo, com atacante, alvo, `golpe_id`, o resultado de cada estágio (invencível, defesa, dano, postura, impacto), os termos de F1 (`bruto`, `apos_def`, `apos_res`, `apos_bloq`) e o dano final, e a captura de cada estado fica retida em `production/qa/evidence/`

---

## Implementation Notes

- `DamageDevInstaller` (`IDevInstaller`) recebe no `Install` o `IDevScope : IServiceResolver` e resolve o `IDevRegistry` publicado pelo núcleo DevTools (Order 0); como extensão (Order ≥ 100), registra o painel nesse `IDevRegistry` (ADR-007 §5, emenda 2026-12-25). Inscreve um assinante de `HitResolved` na composição; o assinante copia os campos para um buffer circular próprio pré-alocado (N últimos acertos, N em dado de debug), sem guardar o span.
- O painel lê o buffer só enquanto aberto (regra do host de painéis do épico debug).
- O resultado "sem dano neste padrão" da F2 (story 011) pode aparecer como coluna "golpes para matar" do alvo; opcional, decidir no QL-STORY-READY.
- Linha nova em `tools/ci/assembly-matrix.json` para `Realm.Core.Damage.DevTools`.

---

## Out of Scope

- Comandos de acerto de teste e imortalidade: a imortalidade é `SetFloor` do épico atributos; o comando "acerto de teste" do Debug pode ser story futura deste épico se o GDD 56 o pedir

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DevTools/Realm.Core.Damage.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DevTools/DamageDevInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DevTools/HitLogPanel.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DevTools/HitLogBuffer.cs`
- `tools/ci/assembly-matrix.json` (linha do DevTools)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitLogBufferTests.cs`
- `production/qa/evidence/dano-025-painel-acertos.png`
- `production/qa/evidence/dano-025-painel-acertos-bloqueio.png`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: painel Acertos do DevTools
  - Manual check:
    - Setup: build de desenvolvimento, arena de teste, painel Acertos aberto; provocar um acerto normal e depois um acerto em bloqueio
    - Verify: o painel mostra duas linhas, a mais recente (bloqueio) no topo; cada linha tem atacante, alvo, `golpe_id`, o resultado de cada estágio (invencível, defesa, dano, postura, impacto), os termos `bruto`, `apos_def`, `apos_res`, `apos_bloq` e o dano final; os números batem com a F1 do caso (ex.: normal 36,32 → 36; bloqueio × 0,2 → 7)
    - Pass condition: captura de cada estado (painel com uma linha e com duas linhas) retida em `production/qa/evidence/`; com o painel fechado, o buffer não é lido
  - Edge cases: com mais acertos que N, a linha mais antiga sai; build final não contém o assembly `Realm.Core.Damage.DevTools` (linha da matriz conferida por `Check-Assemblies.ps1`); a coluna "golpes para matar" (F2) é opcional e fora do critério

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: capturas retidas `production/qa/evidence/dano-025-painel-acertos.png` e `production/qa/evidence/dano-025-painel-acertos-bloqueio.png`
- Teste do buffer: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/HitLogBufferTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-020-acerto-resolvido-com-cada-estagio.md`, `production/epics/dano/story-023-instalador-na-arena-e-etapa-5.md`, núcleo do épico debug (stories a criar; `production/epics/debug/`, host de painéis)
- Unlocks: —
