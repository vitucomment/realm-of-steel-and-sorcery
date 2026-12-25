# Sprint 1 — 2026-12-28 to 2027-01-10

> **Review**: PR-SPRINT CONCERNS → escopo ajustado (opção B, decisão do Igris por delegação, 2026-12-25) · QA plan: rodar `/qa-plan sprint` antes da implementação

## Sprint Goal
Esqueleto de código do ADR-007 de pé e provado por teste em linha de comando: `Realm.Shared`, `Realm.Foundation.Abstractions` e `Realm.Foundation.Events` (canais de evento de passo), asmdefs de teste e execução CLI — primeiro passo do marco M1 "primeiro golpe".

## Goal Prerequisites
| Needed to show the goal | Status |
|-------------------------|--------|
| Projeto Unity 6000.7.1f1 com asmdefs de teste por camada | exists (`realm-of-steel-and-sorcery/Assets/Tests/`, /test-setup 7fbc90d) |
| Execução EditMode em batchmode | exists (verificada 2026-12-25: 1/1 Passed) |
| Decisão sobre dividir `Realm.Foundation.Abstractions` | decidido (TD nº 1: não dividir agora; um assembly com pastas por domínio) |
| Arquivo do TD commitado e estrutura-002 atualizada com os contratos novos do lote | **missing** — fazer antes do início do sprint (fora de story: atualização de documento) |

Cena: nenhuma — o objetivo é lógica e testes, nada a rodar no Play Mode.

## Capacity
- Total: 10 sessões de trabalho (~1 dia cada; projeto hobby, período inclui o Ano-Novo; cada `/dev-story` iniciado por Victor; sem velocidade medida — este sprint a estabelece)
- Buffer (20%): 2 sessões
- Overhead de QA (`/qa-plan`, `/smoke-check`, `/team-qa`): 0,5 sessão
- Available: 7,5 sessões
- Conversão de estimativa usada: S = 0,5 d · M = 1 d · L = 2,5 d

## Tasks

### Must Have (Critical Path)
| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria |
|----|------|-------------|-----------|-------------|-------------------|
| estrutura-001 | Assembly `Realm.Shared` com os tipos de valor comuns (inclui `ActorId.None`) | engine-programmer | 1 | — | story-001 AC |
| estrutura-002 | Assembly `Realm.Foundation.Abstractions` com os contratos (incluindo os novos do lote do TD) | engine-programmer | 2,5 | 001; story atualizada pelo lote do TD | story-002 AC |
| estrutura-003 | `StepEventChannel` com buffer duplo e flush sem alocação | engine-programmer | 1 | 002 | story-003 AC |
| estrutura-004 | Canal fundido por chave | engine-programmer | 1 | 003 | story-004 AC |
| estrutura-005 | Canal sem fusão: capacidade, transbordo e Sequence | engine-programmer | 0,5 | 003 | story-005 AC |
| estrutura-006 | Inscrição só na composição (`Seal`, `SubscriptionToken`) | engine-programmer | 0,5 | 003 | story-006 AC |
| estrutura-008 | Asmdefs de teste e execução CLI | devops-engineer | 0,5 | 001, 002 | story-008 AC |

Subtotal Must: 7 sessões. **Ordem de execução:** 001 → 002 → 008 → 003 → 004/005/006 (008 formaliza os asmdefs de teste de que 001/003–006 precisam; a 001 pode criar o asmdef de teste da Foundation se vier antes).

### Should Have
| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria |
|----|------|-------------|-----------|-------------|-------------------|
| estrutura-007 | Matriz de assemblies e `Check-Assemblies.ps1` | devops-engineer | 2,5 | 001, 002 | story-007 AC |

Subtotal Should: 2,5 sessões (provável subestimativa: 7 regras, fixtures e runner PowerShell 5.1 sem Pester). Must + Should = 9,5 — usa o buffer; se apertar, a 007 escorrega para o sprint 2.

### Nice to Have
| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria |
|----|------|-------------|-----------|-------------|-------------------|
| estrutura-009 | Nível de API .NET Standard 2.1 e template de asmdef | engine-programmer | 0,5 | 007 | story-009 AC |
| atores-001 | Slot 0 ambiente, jogador no slot 1 (asmdef Actors) | engine-programmer | 0,5 | estrutura 001, 002, 008 | story AC |
| atores-002 | Menor slot livre a partir do 2, geração +1 | engine-programmer | 0,5 | atores-001 | story AC |
| atores-003 | `ActiveSlots` em ordem crescente | engine-programmer | 0,5 | atores-002 | story AC |
| atores-004 | Fila: liberações antes de nascimentos | engine-programmer | 1 | atores-003 | story AC |
| atores-005 | Resultado do nascimento por sink | engine-programmer | 0,5 | atores-004 | story AC |
| atores-006 | Recusa por `max_atores` | engine-programmer | 0,5 | atores-005 | story AC |
| catalogo-001 | Consulta por ID com contrato comum (asmdef Catalog, Definition) | engine-programmer | 2,5 | estrutura 001, 002, 007 | story AC |

*Nice to Have só entram com a story atualizada pelo lote do TD e a dependência concluída: atores-001 e atores-006 esperam a decisão nº 15 (`IArenaLimits`, `MaxActors`); catalogo-001 depende da estrutura-007.*

**Critério de sucesso:** Must fechado com os testes EditMode passando em batchmode (`testcasecount > 0`) e a velocidade medida registrada para o sprint 2.

## Carryover from Previous Sprint
| Task | Reason | New Estimate |
|------|--------|-------------|
| — | primeiro sprint | — |

## Risks
| Risk | Probability | Impact | Mitigation |
|------|------------|--------|------------|
| Estrutura-002 cresce com os contratos novos do lote do TD | Média | Médio | Reestimada como L; se passar disso, dividir em 002a/002b |
| Arquivo do TD e stories afetadas não atualizados antes do início | Baixa | Alto | Igris atualiza e commita antes de 2026-12-28 |
| Estimativas sem velocidade (S/M/L convertidos por chute) | Alta | Médio | Sprint 1 mede velocidade; replanejar em `/sprint-plan update` |
| `/dev-story` só pode ser iniciado por Victor | Certa | Médio | Ordem de execução fixada no `sprint-status.yaml`; cada story chega pronta |
| `InputTestFixture` não roda em batchmode | — | Baixo neste sprint | Não afeta: nenhum teste de Input aqui |
| Test Framework no 6.7 não reverificado | Baixa | Médio | Execução CLI já passou 1/1; estrutura-008 formaliza |

## Dependencies on External Factors
- Victor disponível para iniciar `/dev-story` e revisar
- Unity 6000.7.1f1 instalado (ok)

## Definition of Done for this Sprint
- [ ] All Must Have tasks completed
- [ ] All tasks pass acceptance criteria
- [ ] QA plan exists (`production/qa/qa-plan-sprint-001-[date].md`, from `/qa-plan sprint`)
- [ ] All Logic/Integration stories have passing unit/integration tests
- [ ] Smoke check passed (`/smoke-check sprint`)
- [ ] QA sign-off report: APPROVED or APPROVED WITH CONDITIONS (`/team-qa sprint`)
- [ ] No S1 or S2 bugs in delivered features
- [ ] Design documents updated for any deviations
- [ ] Code reviewed and merged
