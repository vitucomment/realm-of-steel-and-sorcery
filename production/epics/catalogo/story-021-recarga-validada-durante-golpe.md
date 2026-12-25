# Story 021: Recarga inválida mantém a ficha e os índices anteriores; recarga corrigida preserva o golpe em curso e muda a próxima execução

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: L
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 19; regra 12; Edge Cases "Em tempo de jogo")
**Requirement**: `TR-catalogo-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables (§5 e §5b), com ADR-003 para "entre dois passos"
**ADR Decision Summary**: `recarregar` cria um catálogo candidato com novas cópias, valida e, se passar, troca a referência ativa entre dois passos de simulação; ações em curso guardam a referência antiga até terminar; o candidato preserva o `DefHandle` de todo ID existente; o catálogo antigo destrói as suas cópias; `Version` sobe a cada recarga publicada.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `ScriptableObject.Instantiate` e `Object.Destroy` das cópias (anteriores ao corte, não reverificados no 6.7). Teste em PlayMode (Editor), como pede o ADR-004 Validation Criteria. Play Mode sem recarga de domínio: as cópias do catálogo antigo precisam ser destruídas também ao sair do Play Mode.

**Control Manifest Rules (this layer)**:
- Required: o catálogo antigo destrói suas cópias (`Object.Destroy`) ao publicar uma recarga e ao sair do Play Mode; recarga só entre passos e só no Editor ou build de desenvolvimento
- Forbidden: timer próprio de ação (a ação em curso continua no `IActionClock`)

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [ ] Alterar uma ação durante um golpe. Uma recarga inválida mantém a ficha e os índices anteriores. Corrigir e recarregar preserva o golpe em curso e muda a próxima execução (AC 19)

---

## Implementation Notes

*Do ADR-004 §5, §5b e Implementation Guidelines:*

- `ContentCatalog.Reload(manifest)` (só `UNITY_EDITOR || DEVELOPMENT_BUILD`): monta o candidato com novas cópias, índices e apelidos; roda a validação de runtime equivalente (o `ContentValidator` é de Editor: a recarga chama o mesmo núcleo de regras por um caminho disponível no Editor; em build de desenvolvimento, só as regras que não precisam de `AssetDatabase`; documente o que roda em cada caso).
- Com erro: o ativo não muda (`Version` igual) e a lista de erros volta a quem pediu.
- Sem erro: a publicação é agendada para o ponto entre dois passos do `SimulationLoop` (ADR-003) e não acontece no meio de um `Tick`. O candidato reaproveita os handles existentes e só acrescenta novos; ID removido aponta para ausente.
- Ação em curso: quem executa a ação (épico `animacao`/`frame-data`) guarda a referência da definição no início da ação; a recarga não a troca. A próxima ativação resolve pelo handle e pega a nova. Esta story prova isso com uma ação de teste; ela não implementa o `ActionPlayer`.
- Depois de publicar, o catálogo antigo destrói as suas cópias no fim da ação que ainda as usa ou no próximo ponto seguro; registre a decisão de quando destruir para não destruir uma cópia em uso.
- Também chama `VerifyIntegrity` (story 007) a cada recarga.

---

## Out of Scope

- Story 022: comando `recarregar` do console e exibição dos erros
- Épicos `animacao` e `frame-data`: `ActionPlayer` e retenção da ficha na ação

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ContentCatalog.cs` (`Reload`, publicação, preservação de handles)
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Catalog/CatalogReloadTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: recarga inválida mantém a versão; recarga corrigida preserva o golpe em curso e muda a próxima execução
  - Given: (PlayMode) catálogo Pronto com `acao.teste_golpe` (`duracao_quadros` 30), `Version` = v; um executor de ação de teste que guarda a definição ao iniciar e já está no quadro 10 da ação
  - When: o manifesto candidato muda `acao.teste_golpe` para 45 quadros e inclui um erro de validação (ex.: referência para ID inexistente); `Reload(candidato)` é chamado
  - Then: `Version` continua v; a lista de erros volta a quem pediu; `Resolve`/`Get` e as listas por tipo e tag devolvem o mesmo que antes; a ação em curso segue com 30 quadros
  - When: o erro é corrigido e `Reload` é chamado de novo durante a mesma ação
  - Then: a publicação só acontece entre dois passos do `SimulationLoop` (nunca no meio de um `Tick`); `Version` = v + 1; a ação em curso termina com 30 quadros; a próxima ativação, pelo mesmo `DefHandle`, executa 45 quadros
  - Edge cases: o handle de `acao.teste_golpe` é o mesmo antes e depois; um ID novo ganha handle novo; um ID removido passa a resolver como ausente; `VerifyIntegrity` é chamado a cada recarga; as cópias antigas só são destruídas depois que a ação que as usa termina e também ao sair do Play Mode (nenhum objeto vazado entre Play Modes)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Catalog/CatalogReloadTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-006-data-catalog-padrao-authoring.md`, `production/epics/catalogo/story-007-alteracao-em-jogo-recusada.md`, `production/epics/catalogo/story-012-validacao-ciclo-e-cadeia-de-apelidos.md`; `SimulationLoop` e o ponto entre passos do épico `bootstrap` (`production/epics/bootstrap/`, stories em criação); execução de ação com ficha retida do épico `animacao` (stories a criar)
- Unlocks: `production/epics/catalogo/story-022-devtools-do-catalogo.md`
