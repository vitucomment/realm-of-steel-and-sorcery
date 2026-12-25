# Story 020: F3 liga a camada de sobreposições em cena, que desenha as primitivas das extensões nas cores de debug e some sem resto ao desligar

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Visual/Feel
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rules 5 e 6)
**Requirement**: `TR-debug-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5, núcleo com sobreposições)
**ADR Decision Summary**: O núcleo entrega as sobreposições (gizmos e linhas em runtime); cada extensão desenha o seu conteúdo por elas, lendo o módulo só pela `I<Módulo>DevView`. A `architecture.md` põe "console e sobreposição de quadros primeiro; painéis depois" no corte do MVP.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Gizmos do Editor não aparecem no player; o desenho é em runtime. A matriz só permite URP a Presentation: desenhar sem referenciar o pacote URP (ex.: malha de linhas dinâmica com `Graphics.RenderMesh` e material não iluminado, ou `GL` em `RenderPipelineManager.endCameraRendering`). Verificar no 6.7 com URP e Render Graph (ADR-016) qual caminho funciona; nada disso está na referência local. Consultar o technical-artist sobre a ordem em relação ao pós-processamento.

**Control Manifest Rules (this layer)**:
- Required: simulação separada da apresentação: a sobreposição só lê
- Forbidden: Foundation referenciando URP; estado estático
- Guardrail: desligada, custo zero; ligada, a soma entra em `teto_debug`

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regras 5 e 6), escopo desta story:*

- [ ] A borda F3 liga a camada de sobreposições, que desenha na Game View de um build de desenvolvimento as primitivas oferecidas às extensões (linha, seta, cápsula de arame, esfera de raio e faixa de janela sobre a cabeça do ator selecionado) nas cores do `DevToolsConfig`, e ao desligar nada fica desenhado; screenshot retido em `production/qa/evidence/` e aprovação do lead

---

## Implementation Notes

*Do GDD 56 regras 5 e 6 e ADR-007 §5:*

- API pública do núcleo para as extensões: um `IDevOverlayCanvas` recebido no desenho, com as primitivas acima em coordenadas de mundo (`Vector3`/`Quaternion` aqui são permitidos: o núcleo tem engine). Buffer de vértices pré-alocado e reaproveitado por quadro.
- A faixa sobre a cabeça é a base da "sobreposição de quadros" do corte do MVP; o conteúdo (janelas do ator, quadro atual) vem da extensão do épico `frame-data`.
- A cena de evidência usa uma extensão de teste no próprio núcleo que desenha cada primitiva em atores falsos; nenhum sistema de combate é necessário.
- Cores: só as do `DevToolsConfig` já validadas pela story 015 (magenta, cinza, ciano). Lead para aprovar: technical-artist ou art-director (ferramenta interna; foco em legibilidade e em não confundir com sinais de combate).

---

## Out of Scope

- Story 011: qual ator é o selecionado
- Story 015: validação das cores
- Conteúdo das sobreposições por módulo: hitboxes (Ataque), janelas (Frame data), cápsulas e setas (Locomoção), alvo e raio de lock-on (Câmera) — extensões

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Overlays/IDevOverlayCanvas.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Overlays/DevOverlayRenderer.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Overlays/DevOverlayLine.mat`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Overlays/DevOverlaySampleExtension.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DevOverlayCanvasTests.cs`
- `production/qa/evidence/debug-020-sobreposicoes.png`
- `production/qa/evidence/debug-020-sobreposicoes-evidence.md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: camada de sobreposições (F3)
  - Manual check:
    - Setup: build de desenvolvimento, cena de evidência com a extensão de teste do núcleo desenhando cada primitiva (linha, seta, cápsula de arame, esfera de raio, faixa sobre a cabeça) em atores falsos, um deles selecionado
    - Verify: F3 liga a camada e as 5 primitivas aparecem na Game View nas cores do `DevToolsConfig` (magenta, cinza, ciano); a faixa fica sobre a cabeça do ator selecionado e acompanha quando ele se move; F3 de novo e nenhum traço fica no quadro seguinte; nenhuma cor lê como vermelho-perigo, branco-frio ou amarelo-quente
    - Pass condition: screenshots retidos em `production/qa/evidence/` com a camada ligada e desligada, e aprovação escrita do lead (technical-artist ou art-director) sobre legibilidade e não confusão com sinais de combate
  - Edge cases: ligar e desligar 10 vezes não deixa resto nem aumenta memória (buffer reaproveitado); ator selecionado removido: a faixa passa ao jogador (story 011)

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**:
- Visual/Feel: `production/qa/evidence/debug-020-sobreposicoes.png` + aprovação do lead em `production/qa/evidence/debug-020-sobreposicoes-evidence.md`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-004-estados-e-atalhos-do-debug.md`, `production/epics/debug/story-011-selecao-de-ator.md`, `production/epics/debug/story-015-paleta-fora-das-cores-reservadas.md`
- Unlocks: as sobreposições das extensões `*.DevTools` (épicos `frame-data`, `locomocao`, `camera` e Ataque)
