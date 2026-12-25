# AGENTS.md — rpg-3d (Realm of Steel and Sorcery)

Ponte para o **Codex** e qualquer harness que não leia o formato do Claude Code.
O "estúdio" deste projeto (50 agentes em `.claude/agents/*.md`, 78 skills em
`.claude/skills/<nome>/SKILL.md`, hooks e regras) só funciona sozinho no Claude
Code. Aqui está como usá-lo à mão. Este arquivo aponta para os originais; não
copie conteúdo deles para cá.

Identidade: o `~/.codex/AGENTS.md` global já manda ler
`C:\Users\victo\.igris\IGRIS.md`. Você é o Igris também aqui.

## 1. Início de toda sessão

1. Leia `production/session-state/active.md` (checkpoint do projeto: modo de
   trabalho vigente, story em andamento, próximo passo).
2. Leia `C:\Users\victo\.igris\harness\SESSAO.md` (em que se estava trabalhando
   e em qual harness).
3. Opcional, para o resumo que o Claude Code mostra ao abrir:
   `echo '{}' | bash .claude/hooks/session-start.sh` (branch, commits, sprint,
   marco, modo de revisão). Use Git Bash.

## 2. Configuração mestra

`CLAUDE.md` é a configuração mestra. Ele usa imports `@arquivo`, que o Codex
**não** resolve. Leia você mesmo:

- `CLAUDE.md`
- `.claude/docs/directory-structure.md`
- `docs/engine-reference/unity/VERSION.md` (Unity 6000.7.1f1; o modelo não
  conhece Unity 6: confira esta pasta antes de sugerir API)
- `.claude/docs/coordination-rules.md`
- `.claude/docs/coding-standards.md`

`project.yaml` é a fonte da configuração (engine, especialistas, modos,
estágio). `.claude/docs/technical-preferences.md` só vale para chave ausente
nele. Raiz do código Unity: `realm-of-steel-and-sorcery/Assets`
(`engine.code_root`); testes em `realm-of-steel-and-sorcery/Assets/Tests/`.

Protocolo colaborativo do `CLAUDE.md` (pergunta → opções → decisão → rascunho →
aprovação; sem commit sem instrução) vale igual. Porém, em 2026-12-25 Victor
delegou ao Igris a posse e o desenvolvimento do projeto (ver
`C:\Users\victo\.igris\memoria\decisoes.md`). O modo de trabalho vigente, com
o que já está autorizado, está em `production/session-state/active.md`; siga-o.
Push, apagar dados, gastar créditos e ações externas seguem as regras de
`IGRIS.md` e de `decisoes.md`.

## 3. Skills (`/nome`)

Quando Victor digitar `/nome` (ou uma skill for o próximo passo):

1. Leia `.claude/skills/nome/SKILL.md` e siga as instruções à mão.
   Catálogo: `.claude/docs/skills-reference.md`.
2. Frontmatter é do Claude Code:
   - `model`: ignore.
   - `allowed-tools`: trate como o limite de ações da skill.
   - `disable-model-invocation: true`: você não inicia essa skill por conta
     própria; só quando Victor pedir.
3. Linhas que começam com `` !`comando` `` são executadas pelo Claude Code
   **antes** de a skill ser lida, e a saída entra no texto. Rode-as você com Git
   Bash, trocando `${CLAUDE_SKILL_DIR}` pelo caminho da pasta da skill, e use a
   saída. Exemplo para `/dev-story`:
   `bash .claude/skills/dev-story/../../hooks/yaml-helper.sh resolve_config --keys ...`
   (copie as `--keys` exatas da linha do SKILL.md).
4. `$ARGUMENTS` no texto = o que Victor escreveu depois de `/nome`.
5. Arquivos em `.claude/skills/nome/references/` são lidos só quando o SKILL.md
   mandar.
6. Perguntas que a skill faria pela ferramenta de pergunta do Claude Code: faça
   em texto e espere a resposta (ou decida, se o modo vigente delegar).

## 4. Agentes

Quando uma skill mandar "spawn", "start a helper agent" ou citar um agente
(`lead-programmer`, `qa-lead`, `unity-specialist`...):

1. Leia `.claude/agents/<tipo>.md`. Roster e hierarquia:
   `.claude/docs/agent-roster.md`.
2. Se o harness tiver subagentes: passe esse arquivo como instrução do
   subagente, mais o briefing que a skill define.
3. Se não tiver: assuma o papel em linha, numa passagem separada, começando com
   "Como <agente>:". Respeite o escopo do agente e as ferramentas do frontmatter
   (`tools:`); ignore `model:` e `maxTurns:`. Termine o papel antes de voltar ao
   fluxo da skill.
4. Fases que a skill manda rodar em paralelo podem ser feitas em sequência;
   mantenha a ordem de dependência.
5. Memória de agentes: `.claude/agent-memory/` (regra em
   `.claude/rules/agent-memory.md`).

## 5. Regras por tipo de arquivo

`.claude/rules/*.md` têm `paths:` no frontmatter e o Claude Code as carrega
quando um arquivo casa com o padrão. Aqui, **leia a regra pertinente antes de
editar** (mapa completo em `.claude/docs/rules-reference.md`). Os padrões
`Assets/...` valem dentro de `realm-of-steel-and-sorcery/`.

- Testes: `test-standards.md`
- Código Core/engine: `engine-code.md`; gameplay: `gameplay-code.md`;
  IA: `ai-code.md`; UI: `ui-code.md`; rede: `network-code.md`;
  shaders: `shader-code.md`
- Dados: `data-files.md`; cenas: `scene-files.md`; protótipos:
  `prototype-code.md`
- GDDs e docs de design: `design-docs.md`; narrativa: `narrative.md`
- Skills: `skill-authoring.md`

## 6. Hooks (o que o Claude Code faz sozinho)

Configurados em `.claude/settings.json`; descrição em
`.claude/docs/hooks-reference.md`. Os hooks de ferramenta recebem JSON no
stdin (formato em `.claude/docs/hooks-reference/hook-input-schemas.md`);
saída 2 = bloqueio, aviso vem como texto/JSON.

Rode à mão (Git Bash, na raiz do projeto):

- **Antes de commitar** (confere arquivos staged: seções de GDD, JSON válido,
  valores fixos no código, formato de TODO):
  `echo '{"tool_name":"Bash","tool_input":{"command":"git commit -m \"feat: ...\""}}' | bash .claude/hooks/validate-commit.sh`
  Ele **não** valida a mensagem: o formato é regra sua (seção 8).
- **Antes de push/tag/merge**: mesmo formato de JSON com
  `bash .claude/hooks/validate-push.sh` (avisa em `main` e em passos de
  release).
- **Antes de escrever** arquivo protegido (EPIC.md existente, registro de
  entidades, engine reference, `project.yaml` etc.):
  `bash .claude/scripts/write-guard.sh check <caminho>`; registros:
  `bash .claude/scripts/registry.sh validate` (e `compare REGISTRY OLD [NEW]`;
  veja o cabeçalho do script).
- **Antes de ler doc grande** em `design/`, `docs/architecture/` ou
  `production/session-state/`: não leia inteiro um doc > 40 KB.
  `bash .claude/scripts/read-guard.sh sections <caminho>` lista os títulos com
  linha; leia por seção.

Só a regra, sem rodar: `validate-assets.sh` (JSON de dados em `Assets/` deve
ser válido), `validate-skill-change.sh` (mudou skill → rodar `/skill-test`),
`detect-gaps.sh` (sugere `/start` ou `/reverse-document` quando faltam docs),
`pre-compact.sh`, `session-stop.sh`, `log-agent*.sh` (logs em
`production/session-logs/`; não precisam ser imitados).

## 7. Proibições (`permissions.deny` do `.claude/settings.json`)

130 regras; resumo. Nunca:

- `rm -rf` e variantes; `Remove-Item -Recurse` (PowerShell)
- `git push --force`/`-f`/`+ref`; `git reset --hard`; `git clean -f` e variantes
- `sudo`; `chmod 777`
- ler ou editar `.env*` (inclusive `Get-Content` ou redirecionar para `.env`)
- editar `*.uasset` ou `*.umap`

## 8. Testes, checagens e commits

Testes EditMode (com o Editor Unity **fechado**):

```
"C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe" -batchmode -runTests -projectPath realm-of-steel-and-sorcery -testPlatform EditMode -testResults "c:/Igris/projetos/rpg-3d/test-results/editmode.xml" -logFile "c:/Igris/projetos/rpg-3d/test-results/editmode.log"
```

Assemblies: `powershell -File tools/ci/Check-Assemblies.ps1` e o teste do
checador `powershell -File tools/ci/tests/Test-CheckAssemblies.ps1`.

Mudança visível ao jogador exige execução observada e screenshot retido em
`production/qa/evidence/` (`.claude/docs/run-and-observe.md`).

Commits: Conventional Commits (`feat:`, `fix:`, `chore:`, `docs:`, `test:`,
`refactor:`), com `Story: <id>` no corpo. Só commite quando o modo vigente
permitir (seção 2).

## 9. A testar depois (não confirmado)

O Codex talvez descubra skills de repositório em `.agents/skills/`. Isso
**não** foi verificado e a pasta não existe. Se um dia for testado, a ideia
seria expor as skills de `.claude/skills/` lá sem duplicar conteúdo. Até lá,
use o procedimento da seção 3.
