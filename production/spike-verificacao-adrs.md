# Spike de verificação e aceitação conjunta dos ADRs 001–010

> **Status**: proposta, aguardando decisão de Victor
> **Preparado por**: Igris (Claude Code), 2026-12-24, por delegação
> **Origem**: seção "Viabilidade" da arquitetura-mestre (resposta ao LP-FEASIBILITY) e os campos "Verification Required" de cada ADR

## O que Victor decide

1. **Rodar o spike de 2 a 3 dias antes de aceitar os ADRs?** Recomendo que sim. Os ADRs 002, 003, 006 e 010 apoiam-se em comportamentos do Unity 6.7 que nenhuma referência local confirma, e o spike é o jeito mais barato de descobrir uma premissa errada antes de escrever stories em cima dela.
2. **Aceitar os 10 ADRs juntos depois do spike?** Eles dependem uns dos outros em cadeia (ADR-001 ← 009 ← 002/003; 010 ← 002/003/009). Aceitar um sem os outros deixa stories bloqueadas. O caminho é `/architecture-decision accept ADR-NNN` para cada um, com uma confirmação explícita.
3. **Rodar o `/architecture-review` numa sessão nova antes da aceitação?** Recomendo que sim. Ele não pode rodar na sessão que escreveu os ADRs, e dá os IDs permanentes aos 89 requisitos da linha de base.
4. **Corte do MVP** (já descrito em "Viabilidade"): confirmar ou ajustar.

## Pré-condição

O editor do projeto está aberto desde a criação. O spike e qualquer execução de testes em batchmode exigem fechar essa instância. Antes, confirmar que os `.meta` gerados para `Assets/Tests/` foram importados e versionados.

## Roteiro do spike (cena descartável em `prototypes/spike-adrs/`, fora do código de jogo)

| Dia | Bloco | Itens verificados | Passa se |
|---|---|---|---|
| 1 | Passo fixo e física | ADR-003 (1, 2, 6); ADR-010 (1, 2, 4, 5, 6); ADR-005 (1) | `Move` colide com a camada 6 e atravessa CC da camada 8; 0,1 mm aplicado; `Teleport` + `Move` parte da posição nova; dois Play Mode seguidos sem vazamento; backend PhysX |
| 1 | Testes e assemblies | ADR-007 (1, 2, 3, 5, 6); ADR-008 (1) | `-runTests` com `testcasecount > 0`; `Is.Not.AllocatingGCMemory()` existe no 1.9.0; nome do assembly do Input System anotado |
| 2 | Animação | ADR-002 (1, 2, 4, 5) | Humanoid posado pelo grafo manual, sem estalo na troca de pesos, aditiva sem deriva |
| 2 | Entrada | ADR-003 (4, 5) | Troca de mapas sem perder a pausa; `ctx.time` atribui o aperto ao passo certo a 30, 60 e 144 fps |
| 2–3 | Apresentação | ADR-006 (1, 2, 3, 6, 7); ADR-004 (1, 2, 3) | VFX congela e retoma; pool sem alocação; glifos da Renderer Feature sob o HUD; Addressables instala e o build falha na validação |
| 3 | Custo (player de desenvolvimento, Mono e IL2CPP) | ADR-002 (3), ADR-008 (2), ADR-009 (1), ADR-010 (3), ADR-005 (2), ADR-006 (4) | Pose ≤ 0,15 ms por ator; atributos ≤ 0,2 ms; arbitragem ≤ 0,15 ms; locomoção ≤ 0,5 ms por passo; câmera ≤ 0,2 ms; latência de áudio ≤ 36,7 ms |

**Ficam para as stories** (não precisam do spike): ADR-001, por ser C# puro e testado em Edit Mode; ADR-009 (2, 3) e ADR-008 (3), que são testes automatizados da primeira story de cada módulo; ADR-004 (4, 5) e ADR-006 (5), que dependem de conteúdo real.

## Se um item falhar

- O ADR correspondente volta para revisão antes da aceitação, e os que dependem dele esperam.
- **Planos B já registrados:**
  - ADR-002: Mecanim com amostragem pelo relógio nos soldados.
  - ADR-010: casts de cápsula próprios no lugar do `CharacterController`.
  - ADR-004: ScriptableObjects por referência direta no primeiro corte.
  - ADR-008: `Measure.Method(...).GC()` no lugar de `Is.Not.AllocatingGCMemory()`.
- Uma falha de custo aciona primeiro o corte do MVP: ondas menores e IK só no jogador e no chefe. A otimização vem depois.

## Resultado esperado

Uma tabela por item (passou, falhou ou não avaliado, com a evidência), salva em `production/qa/evidence/spike-adrs-<data>.md`. Ela atualiza a referência local da engine (`docs/engine-reference/unity/modules/physics.md`, `animation.md`) e, com tudo verde, leva à aceitação conjunta e depois ao `/gate-check`.
