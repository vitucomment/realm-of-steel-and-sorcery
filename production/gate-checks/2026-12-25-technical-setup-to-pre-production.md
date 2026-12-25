# Gate Check: Technical Setup → Pre-Production

**Date**: 2026-12-25
**Checked by**: gate-check skill (Igris, Claude Code, modo autônomo autorizado por Victor)
**Config**: `workflow: full`, `review_mode: full`, `qa.level: full`, `team.size: studio`, `testing.strict` não definido (Logic e Integration bloqueantes por padrão), `performance.enforce: warn`, sem `system_overrides`.

> **Estágio registrado**: `production/stage.txt` e `project.yaml` (`project.stage`) dizem **Systems Design**, não Technical Setup. O gate Systems Design → Technical Setup nunca teve relatório em `production/gate-checks/` (só existe `2026-12-24-concept-to-systems-design.md`). Este gate foi rodado com o alvo explícito Technical Setup → Pre-Production, como pedido. O salto está listado em Concerns.
>
> **Decisões tomadas no modo autônomo** (onde a skill pediria confirmação): (1) rodar o gate nomeado no pedido, sem a confirmação de estágio da auto-detecção; (2) itens que dependem do dono (julgamento visual e medições com hardware real do spike) não são itens deste gate, então ficam como recomendação, não como MANUAL CHECK; (3) o estágio **não** foi avançado, por instrução do pedido, qualquer que fosse o veredito.

### Required Artifacts: 13/13 present
- [x] Engine escolhida — Unity 6000.7.1f1 (CLAUDE.md, `project.yaml` `engine:`)
- [x] Config do projeto — `project.yaml` com engine, naming e performance (`draw_call_limit` e `memory_ceiling_mb` marcados provisórios, sem fonte)
- [x] Art bible — `design/art/art-bible.md`, seções 1 a 9 (1–4 exigidas)
- [x] ≥3 ADRs Foundation — 10 ADRs em `docs/architecture/adr-001..010`, todos com Status **Accepted** (conferido no campo Status de cada um)
- [x] Engine reference — `docs/engine-reference/unity/VERSION.md` e módulos
- [x] Test root — `realm-of-steel-and-sorcery/Assets/Tests/EditMode/` e `PlayMode/` (`engine.test_root`)
- [x] CI — `.github/workflows/tests.yml` (game-ci/unity-test-runner@v4, Edit e Play Mode)
- [x] Teste-exemplo — `TestInfrastructureTests.cs` (EditMode), `PlayModeInfrastructureTests.cs` (PlayMode)
- [x] Arquitetura-mestre — `docs/architecture/architecture.md` v1.4
- [x] Traceability index — `docs/architecture/requirements-traceability.md` (existe; contagem desatualizada, ver Concerns)
- [x] `/architecture-review` rodado — `architecture-review-2026-12-25.md`, `Mode: full`, veredito CONCERNS
- [x] `design/accessibility-requirements.md` — tier **Basic** (decidido por Victor em 2026-12-24)
- [x] `design/ux/interaction-patterns.md`

`artifact-check.sh --phase technical-setup`: 6 PRESENT, 1 ABSENT (`control-manifest`, que este gate não exige; o `/create-epics` em `full` exige). NO_CHECK: 0.

### Quality Checks: 9/9 passing, 2 com ressalva
- [x] ADRs cobrem os sistemas centrais — bootstrap/passo/estados (003), input pelo 003/005, animação (002), catálogo (004), física (010), apresentação (006), estrutura de código (007). Renderização **sem ADR próprio** (ver Concerns).
- [x] Naming e performance definidos em `project.yaml` (60 fps, 16,67 ms; limites de draw call e memória provisórios)
- [x] Tier de acessibilidade definido (Basic)
- [x] UX spec iniciado — `design/ux/hud.md`, `design/ux/inventario.md`
- [x] 10/10 ADRs com seção Engine Compatibility e versão 6000.7.1f1
- [x] 10/10 ADRs com seção GDD Requirements Addressed
- [x] Nenhum ADR usa API de `deprecated-apis.md` — as menções (`GetInstanceID`, `isReadyToPlay`, `SetDSPBufferSize`, `FindObjectOfType`) são todas proibições explícitas; auditoria de engine da revisão full: "Deprecated API References: nenhuma usada"
- [x] Domínios HIGH RISK tratados — `architecture.md` lista os domínios de risco (Animation, Core/Input HIGH; Addressables, Physics MEDIUM) e tem tabela de Open Questions; cada ADR traz Knowledge Risk
- [x] Zero gaps ❌ na camada Foundation (59, 6, 4, 56 em `architecture.md`). **Ressalva**: dois requisitos de sistemas Foundation estão ⚠️ Parcial — TR-bootstrap-006 (tecnologia de UI das telas de sistema) e TR-catalogo-005 (tabela de localização), ambos à espera do ADR-013. O único gap ❌ em Foundation/Core é TR-input-003 (vibração), que é do Input (1), camada Core.

**ADR Circular Dependency Check** (`adr-dep-graph.sh`): 10 ADRs, 28 arestas, nenhum `CYCLE:`, `NO_DEPS_SECTION` e `UNFILLED_DEPS` vazios. Ordem: 003, 004, 005, 002, 007, 006, 008, 009, 010, 001. **Passa.**

**Engine Validation**:
- [x] ADRs pós-corte marcados com Knowledge Risk (HIGH: 002, 003, 004, 006; MEDIUM: 005, 007, 010; LOW: 001, 008, 009)
- [x] Auditoria de engine sem API depreciada (revisão `full` de 2026-12-25)
- [x] Todos os ADRs na mesma versão (6000.7.1f1); sem referência a 6.3 como alvo

**Testes** (runner configurado em `commands.test`; rodados agora, batchmode):
- Edit Mode: 1/1 passou (`TestInfrastructureTests.EditModeRunner_DiscoversThisAssembly_RunsTest`)
- Play Mode: 1/1 passou (`PlayModeInfrastructureTests.PlayModeRunner_SeesSupportAssembly_RunsTest`)
- Resultados brutos ficaram fora do repositório (scratchpad da sessão). Os testes só provam que o framework roda; não há código de jogo ainda.

**Performance**: sem dados de profiling do projeto real (só proxies do spike em `prototypes/spike-adrs/`). Neste gate não há requisito de orçamento medido; `performance.enforce: warn`. Fica como recomendação.

**Spike de verificação** (`production/qa/evidence/spike-adrs-2026-12-25.md`): sem falha aberta. Pendentes com o dono: julgamento visual do ADR-002 (2), latência de áudio real do ADR-006 (4), `ctx.time` a 144 Hz do ADR-003 (5). Não avaliados: ADR-009 (1) e a parte de HUD do ADR-006 (3).

## Director Panel Assessment

Panel: 4 de 4 (`workflow: full`).

Creative Director:  **CONCERNS**
  Artefatos completos; pilares 1 e 2 bem cobertos, pilar 3 em parte. O pilar 4 ("A Strada lembra") não aparece no Nível 0 (escopo assumido); o vertical slice (1A) precisa levar uma semente dele. A fantasia central ainda não foi validada em jogo: os cenários pendentes da revisão cruzada (leitura do chefe, guarda repetida × parry, piso de dificuldade, coletar × sobreviver) são o roteiro obrigatório de playtest. Recomenda seguir.

Technical Director: **CONCERNS**
  Base técnica pronta (pin igual ao instalado, 10 ADRs Accepted, grafo sem ciclos, testes e CI). Achados: traceability e resumo da revisão ainda dizem "0 Accepted"; TR-input-003 sem ADR-015; TR-bootstrap-006 e TR-catalogo-005 parciais; falta ADR de pipeline de renderização (fatia de Render de 8,0 ms é estimativa); limites de draw call e memória sem fonte; itens manuais do spike; camada aditiva Humanoid continua a maior incerteza; control manifest ausente; estágio registrado como Systems Design sem gate intermediário.

Producer:           **CONCERNS**
  Nenhum bloqueio. Traceability desatualizada; registro de fase pula um degrau; ADR-015 e ADR de renderização devem abrir a Pre-Production, antes de épicos de Input ou de arte de nível; ADRs aceitos com verificação parcial (risco de retrabalho); control manifest a gerar; 22 GDDs MVP para dono solo sem capacidade definida — rodar `/estimate` cedo.

Art Director:       **CONCERNS**
  Seções 1–4 do art bible completas e alinhadas à âncora visual; referências, paleta e UX de acessibilidade presentes; sinais de combate protegidos pelo ADR-006. Preocupação de prazo: sem ADR de renderização, o grading por Volume, a sobrevivência do âmbar (4.4), GI Surface Cache × baked, SSAO, névoa e recorte (2.2, 2.3) ficam sem base; decidir antes de pintar albedo e trim sheets do Nível 0. Tensões 3 e 6 abertas, sem bloquear.

### Blockers
Nenhum. Todos os artefatos exigidos existem, os testes configurados passam e nenhum diretor retornou NOT READY ou NOT ASSESSED. Nenhuma verificação exigida ficou NOT ASSESSED.

### Concerns (precisam ser aceitas explicitamente para avançar o estágio)
1. **Traceability desatualizada** — `requirements-traceability.md` (e a linha 322 de `architecture.md`) ainda contam 0 Accepted / 70 Proposed após o aceite dos 10 ADRs (commit eda29a3).
2. **Registro de fase pula um degrau** — estágio em Systems Design; sem relatório do gate Systems Design → Technical Setup.
3. **ADR de pipeline de renderização ausente** — exigido antes do Nível 0 pela revisão, pelo TD e pelo AD.
4. **ADR-015 (vibração, TR-input-003, Core MVP) ausente** — antes do épico de Input/Impacto.
5. **Parciais em sistemas Foundation** — TR-bootstrap-006 e TR-catalogo-005 dependem do ADR-013.
6. **Verificação parcial do spike** — itens manuais com Victor (ADR-002 2, ADR-006 4, ADR-003 5) e não avaliados (ADR-009 1, ADR-006 3 parte HUD).
7. **Orçamentos sem fonte** — `draw_call_limit` e `memory_ceiling_mb` provisórios; nenhum dado de profiling do projeto real.
8. **Validação criativa pendente** — pilar 4 sem representação no Nível 0; cenários de playtest da revisão cruzada abertos.
9. **Control manifest ausente** (recomendado aqui; obrigatório para `/create-epics` em `full`).

### Recommendations (em ordem)
1. Atualizar `requirements-traceability.md` para Accepted (rodar `/architecture-review rtm` ou `coverage`) e corrigir a contagem em `architecture.md`.
2. Decidir o registro do degrau pulado: rodar `/gate-check technical-setup` retroativamente, ou registrar a decisão de salto em `decisoes`, antes de qualquer escrita de estágio.
3. `/create-control-manifest` a partir dos 10 ADRs Accepted e da v1.4.
4. `/architecture-decision` de pipeline de renderização (URP, Surface Cache GI × baked, sombras, SSAO, pós, AA, render scale), com o technical-artist, antes do primeiro protótipo visual do Nível 0.
5. `/architecture-decision` ADR-015 (vibração MVP; remapeamento VS).
6. Victor fecha os itens manuais do spike (cena `AnimationReview.unity`, latência de áudio, 144 Hz).
7. `/vertical-slice` com o roteiro de playtest da revisão cruzada e a semente do pilar 4 no 1A; `/estimate` para definir capacidade.
8. Depois: ADR-013 (UI de runtime), ADR-011 (IA), ADR-012 e ADR-014 antes dos épicos correspondentes.

### Verdict: CONCERNS

Lacunas menores, todas resolvíveis durante a Pre-Production. O estágio **não** foi alterado: pela instrução do pedido, a decisão de aceitar os riscos acima e avançar fica com Victor (Seção 6 da skill). Não há FAIL nem NOT ASSESSED, então a aceitação explícita dos riscos é suficiente para avançar.

Chain-of-Verification: 5 perguntas checadas — veredito inalterado.
- Algum concern vira bloqueio? Não: nenhum artefato exigido falta; o ADR de renderização e o ADR-015 são exigidos antes de épicos/Nível 0, não antes de entrar em Pre-Production. [TOOL ACTION: releitura do Status dos 10 ADRs e da matriz de traceability]
- Amaciei algum FAIL? Gaps ❌ em Foundation: zero (camadas conferidas em `architecture.md` §Foundation). [TOOL ACTION: grep de camadas e de TR parciais]
- APIs depreciadas? As ocorrências nos ADRs são proibições. [TOOL ACTION: grep em `adr-0*.md`]
- Testes realmente rodaram? Sim, Edit e Play Mode em batchmode, 1/1 cada.
- Juntos formam bloqueio? Não: os itens 3–5 seguem a ordem natural da Pre-Production e o 1–2 são registro.

### Next step (Seção 7, escolha recomendada no modo autônomo)
Primeiro resolver as recomendações 1–2 e, se Victor aceitar os riscos, avançar o estágio. Em seguida, `/create-control-manifest` (opção [A] do menu da skill), depois o ADR de renderização e o `/vertical-slice`.

---

## Fechamento dos concerns e avanço de estágio (2026-12-25, Igris por delegação de Victor)

- 1 Traceability: atualizada, 79 cobertos, todos Accepted, 0 Proposed (8fbfd4b e seguintes).
- 2 Degrau pulado: registrado como decisão de salto em `memoria/decisoes.md` do Igris. O conteúdo do Technical Setup (pin da engine, ADRs, testes, CI) foi verificado por este gate; um gate retroativo não traria informação nova.
- 3 ADR de renderização: ADR-016 aceito (5b36b79), spike 7/7.
- 4 ADR-015: aceito (9dbc461).
- 5 Parciais Foundation: ADR-013 aceito (01ca989), spike das verificações bloqueantes (7e9fdbf).
- 9 Control manifest: gerado (1558502), TD-MANIFEST APPROVE (1fb96dc).
- Riscos aceitos, não bloqueantes: 6 itens manuais do spike (cena AnimationReview, latência de áudio, 144 Hz), 7 orçamentos provisórios sem profiling, 8 pilar 4 e playtest no vertical slice.

**Estágio avançado: Systems Design → Pre-Production** (`project.yaml`, `production/stage.txt`).
