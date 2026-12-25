# Story 025: O painel de debug da ficha mostra base, cada modificador e valor final de qualquer ator, e o comando mod aplica um modificador com fonte debug

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (UI Requirements, Debug 56; Interactions: Debug); `design/gdd/debug-e-balanceamento.md` (regra 4, painel Atributos; comando `mod <chave> <op> <valor>`)
**Requirement**: `TR-atributos-001` (leitura da ficha pela visão de debug); serve `TR-debug-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§3, `IAttributesDevView` e buffer circular de escritas), com ADR-007 §5 (extensões `*.DevTools`)
**ADR Decision Summary**: `Realm.Core.Attributes.DevTools` lê o módulo só pela `IAttributesDevView` interna e escreve só pelos canais públicos declarados (`IModifierWriter` com `SourceId.Debug`); o assembly tem `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]` e é descoberto por `IDevInstaller`.
**ADR Version**: ADR-008 2026-12-25; ADR-007 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM (a tecnologia de painel é a do núcleo do debug; o 58 continua LOW)
**Engine Notes**: O painel desenha com o `DevDrawContext` do núcleo do `debug`, no `LateUpdate`, só enquanto aberto. `IAttributesDevView` é `internal` no 58: exige `InternalsVisibleTo("Realm.Core.Attributes.DevTools")`, que a regra 5 do `Check-Assemblies.ps1` confere.

**Control Manifest Rules (this layer)**:
- Required: `*.DevTools` com `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`, lendo só por `I<Módulo>DevView` e escrevendo só por canais públicos; nada de `IDebugViewRegistry` no runtime
- Required: todo `IDevInstaller` tem construtor sem parâmetros, é preservado e só registra fábricas
- Forbidden: um asmdef de runtime nunca referencia `*.DevTools` [runtime_references_devtools_assembly]
- Forbidden: nenhum namespace termina em `Debug` (usar `.DevTools`)

---

## Acceptance Criteria

*Do GDD UI Requirements (Debug 56) e Definition of Done do EPIC, escopo desta story:*

- [ ] Num build de desenvolvimento, com a arena rodando, o painel "Atributos" do console mostra para o ator selecionado (jogador ou inimigo) a base, cada modificador com fonte, operação e valor e o valor final de cada chave, e as últimas escritas de recurso com motivo; `mod dano_fisico plano 10` aplica um modificador com `SourceId.Debug` ao jogador e o painel mostra a parcela nova e o valor final atualizado; um screenshot de cada estado fica retido em `production/qa/evidence/`

---

## Implementation Notes

*Do ADR-008 §3, ADR-007 §5 e Key Interfaces (`IAttributesDevView.CopySheet(ActorId, Span<AttributeDevRow>)`):*

- Asmdef `Realm.Core.Attributes.DevTools` em `Assets/Game/Core/Attributes/DevTools/`, referências: `Realm.Core.Attributes`, `Realm.Core.Attributes.Writing`, `Realm.Foundation.DevTools`, `Realm.Shared`, `Realm.Foundation.Abstractions`; linha na matriz.
- `IAttributesDevView` (no 58, `internal`): `CopySheet` escreve linhas (chave, base, final, flags) e parcelas; mais a leitura do buffer circular de escritas de `Alter` (§3, restrição por recurso). O buffer circular nasce nesta story se ainda não existir.
- `mod <chave> <op> <valor>`: a chave é resolvida por nome **no comando** (fora do passo); `op` aceita `plano`, `percentual`, `multiplicador`. Uma segunda chamada com a mesma chave e operação substitui (story 006).
- O `AttributesDevInstaller` é extensão (Order ≥ 100): recebe o `IDevScope` em `IDevInstaller.Install` e resolve o `IDevRegistry` que o núcleo (Order 0) publicou nele (lote do TD, decisão 13). Registrar a fábrica do painel no `IDevRegistry` é registro de fábrica, compatível com a regra "só registra fábricas" (decidido pelo Igris 2026-12-25).
- O comando `deus`/imortalidade não entra aqui (épicos do Dano e da Postura, conforme EPIC do `debug`).
- O painel só lê enquanto aberto; fechado, custo zero (TR-debug-004).

---

## Out of Scope

- Comando de modo deus: épicos `dano` e Postura
- Console, `IDevRegistry` e `IDevPanel`: núcleo do épico `debug`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/DevTools/Realm.Core.Attributes.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/DevTools/AttributesDevInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/DevTools/AttributesDevPanel.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/DevTools/ModCommand.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/IAttributesDevView.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AssemblyInfo.cs` (`InternalsVisibleTo` do DevTools)
- `tools/ci/assembly-matrix.json` (linha do DevTools)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributesDevViewTests.cs`
- `production/qa/evidence/atributos-025-painel-ficha.png`
- `production/qa/evidence/atributos-025-painel-mod-debug.png`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25; DEFERRED: exige build de desenvolvimento rodando):*

- **AC-1**: painel "Atributos" e comando `mod`
  - Manual check:
    - Setup: build de desenvolvimento com a arena rodando; jogador e um inimigo vivos; console aberto
    - Verify: (1) com o jogador selecionado, o painel mostra por chave a base, cada modificador com fonte, operação e valor, e o valor final (o guerreiro mostra `vida_max` 200 e a parcela de `Primaries` +0,12 em `mult_dano_fisico`); (2) com o inimigo selecionado, o painel mostra a ficha dele, sem parcela de `Primaries`; (3) depois de um golpe, a lista de últimas escritas de recurso mostra a escrita com o motivo (ex.: Damage); (4) `mod dano_fisico plano 10` adiciona uma parcela com fonte Debug e o valor final de `dano_fisico` sobe 10; (5) repetir o comando com 15 substitui a parcela (final sobe 15 em relação ao inicial, não 25)
    - Pass condition: os 5 itens conferem e há screenshots retidos em `production/qa/evidence/` do painel do jogador, do painel do inimigo, das escritas de recurso e do painel depois do `mod`
  - Edge cases: `mod` com chave inexistente ou operação inválida mostra erro no console sem aplicar nada; com o painel fechado, nenhum custo de leitura (conferir no profiler ou pela ausência de chamadas a `CopySheet`)

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: screenshots retidos `production/qa/evidence/atributos-025-painel-ficha.png` e `production/qa/evidence/atributos-025-painel-mod-debug.png`
- Apoio: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributesDevViewTests.cs` (cópia da ficha e comando `mod`)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-019-parcelas-e-excedente.md`, `production/epics/atributos/story-022-ficha-no-ciclo-de-vida-da-arena.md`; núcleo do épico debug (stories a criar), em `production/epics/debug/`
- Unlocks: None
