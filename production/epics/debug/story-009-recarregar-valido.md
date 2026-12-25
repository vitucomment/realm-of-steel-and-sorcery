# Story 009: `recarregar` com definições válidas publica o catálogo novo entre dois passos e o console confirma a nova versão

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 7, comando `recarregar`)
**Requirement**: `TR-debug-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables (§5 e §5b)
**ADR Decision Summary**: `recarregar` cria um catálogo candidato com cópias novas, valida e, se passar, troca a referência ativa entre dois passos de simulação; o candidato preserva o `DefHandle` de todo ID existente; `Version` sobe a cada recarga publicada; o catálogo antigo destrói as suas cópias ao publicar.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Risco herdado do ADR-004 (Addressables não reverificado no 6.7). `ScriptableObject.Instantiate`/`Object.Destroy` das cópias: o teste confirma que as cópias antigas foram destruídas.

**Control Manifest Rules (this layer)**:
- Required: recarga só entre passos e só no Editor ou build de desenvolvimento; o catálogo antigo destrói as cópias ao publicar
- Forbidden: setter público ou método que altere definição em jogo; `Resources.Load`
- Guardrail: montagem do candidato fora do passo de combate

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 7), escopo desta story:*

- [ ] `recarregar` com definições válidas monta e valida o catálogo candidato e o publica entre dois passos de simulação: `IContentCatalog.Version` sobe 1, os `DefHandle` existentes continuam válidos e o console responde com a nova versão e o número de definições

---

## Implementation Notes

*Do ADR-004 §5, §5b e Implementation Guidelines:*

- O núcleo registra `recarregar` e chama a API pública de recarga do catálogo (épico `catalogo`: "recarga validada entre passos, usada pelo Debug"). Construir, validar e publicar é do catálogo; o núcleo só dispara e mostra o resultado.
- "Entre passos": a recarga é pedida no `LateUpdate` e publicada pelo catálogo no ponto que o épico `catalogo` definir (antes do próximo `Tick`). O núcleo não chama nada dentro do passo.
- Comando marcado "depende de Jogando"? Não pelo GDD; recarregar fora de Jogando é permitido.
- A regra "ações em curso terminam com a ficha antiga" é coberta pela extensão do épico `frame-data` (critério 5 do GDD 56; ver relatório).

---

## Out of Scope

- Story 014: recarga com definição inválida
- Épico `catalogo`: montagem do candidato, validação, publicação e hashes (ADR-004 §5c)
- Épico `frame-data`: ação em curso com ficha antiga (critério 5)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Commands/ReloadCommand.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/ReloadCommandTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: recarga válida publicada entre passos
  - Given: catálogo de teste com N definições válidas, `Version = v`, um `DefHandle` h guardado e um `ISimulationStep` de teste que lê `Version` no início e no fim de cada `Tick`
  - When: `recarregar` é executado no `LateUpdate` e a simulação avança 2 passos
  - Then: `Version == v + 1`; h ainda resolve para a mesma definição; nenhum `Tick` viu `Version` mudar entre o início e o fim; o console responde com `v + 1` e N
  - Edge cases: `recarregar` fora de Jogando (Derrota) também publica; duas recargas seguidas sem mudança sobem a versão duas vezes (ou o comportamento que o épico `catalogo` definir, nunca corromper h); a recarga com erro é a story 014; "ação em curso usa a ficha antiga" é da extensão do `frame-data`

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/ReloadCommandTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-002-registro-e-execucao-de-comandos.md`; épico `catalogo` (`production/epics/catalogo/EPIC.md`, stories a criar: `IContentCatalog`, recarga validada entre passos)
- Unlocks: `production/epics/debug/story-014-recarregar-invalido.md`; extensão `*.DevTools` do épico `frame-data` (critério 5)
