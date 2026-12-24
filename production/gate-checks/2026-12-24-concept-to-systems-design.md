# Gate Check: Concept → Systems Design

**Date**: 2026-12-24
**Checked by**: gate-check skill (review_mode full, workflow full)

## Required Artifacts: 4/4 present
- [x] design/gdd/game-concept.md: conceito com pilares, loop central e restrição indie
- [x] Engine configurada: Unity 6000.7.1f1 (6.7 LTS), referência em docs/engine-reference/unity/
- [x] design/art/art-bible.md: completa, gate AD-ART-BIBLE REVISED
- [x] design/gdd/systems-index.md: 58 sistemas, TD/PR/CD aplicados

## Quality Checks
- [x] Loop central, público-alvo e âncora visual (1 regra + 3 princípios) definidos
- [ ] `/design-review` do conceito: não executado (CONCERNS)
- [ ] Protótipo recomendado com REPORT.md: nenhum (CONCERNS, só recomendado)

## Director Panel
| Diretor | Gate | Parecer |
|---|---|---|
| art-director | AD-PHASE-GATE | READY |
| creative-director | CD-PHASE-GATE | CONCERNS |
| technical-director | TD-PHASE-GATE | CONCERNS |
| producer | PR-PHASE-GATE | CONCERNS |

### Pontos principais
- **CD:** a hipótese central (combate fraco/forte, parry e postura é divertido) não foi provada. Escrever primeiro as GDDs do combate núcleo e usá-las no protótipo do Nível 0. Libertação, Nêmesis e criação de magia ficam para depois do PROCEED. A fórmula de XP decrescente vai para a GDD do sistema 28.
- **TD:** a engine está sólida. O teste de animação provou o pipeline, não o peso do golpe em jogo, então os números de combate são provisórios até o Nível 0. Fazer um spike de GI (Surface Cache) antes do dia/noite dinâmico. Conferir Animancer/Playables, o carregamento de zonas via Addressables e NavWorld na referência da engine.
- **PR:** escopo realista para 2 pessoas sem prazo. Escrever só as GDDs do MVP (22), prototipar o Nível 0 com REPORT.md e só então escrever as do Vertical Slice. ADRs críticos (pipeline de acerto, animação) logo depois das GDDs de Fundação e Núcleo.
- **AD:** limpezas pequenas: status da art bible, tensões da 1.5, pendências do conceito já fechadas pela bíblia. O teste do fluxo Meshy → armadura modular entra no plano do Nível 0.

## Blockers
Nenhum. Nenhuma checagem NOT ASSESSED e nenhum diretor deixou de responder.

## Verdict: CONCERNS

Chain-of-Verification: 5 perguntas checadas (2 com releitura de arquivo: conceito com prazos e animação "comprada"; índice em Draft com "33b" na ordem de design). Veredito inalterado.

## Accepted Risks
Aceitos por Victor em 2026-12-24 (delegou as escolhas ao Igris e acatou as recomendações):
1. O combate ainda não foi provado em protótipo. Mitigação: só GDDs do MVP antes do protótipo do Nível 0.
2. Os números de combate são provisórios até o Nível 0 (peso da animação não testado em jogo).
3. O conceito não passou por `/design-review` e tinha trechos desatualizados (corrigidos no mesmo dia; a revisão continua recomendada).
4. O índice de sistemas estava como rascunho e com numeração quebrada na ordem de design (corrigido no mesmo dia).
5. Os ADRs críticos (pipeline de acerto, animação) entram logo depois das GDDs de Fundação e Núcleo.

## Stage
`project.stage` → **Systems Design** (project.yaml e production/stage.txt, verificados pelo set-stage.sh, exit 0).
