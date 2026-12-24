# Revalidação independente · 2026-12-24 (Claude Code)

Base: commit fb147c8 (correções feitas no Codex). Esta sessão não escreveu as correções.

**Método.** Para cada um dos 25 apontamentos bloqueantes dos pareceres, li o diff de fb147c8 no GDD correspondente e refiz as contas dos casos de regressão. `tools/Test-Gdd.ps1` passou (22 GDDs, 44 constantes, 45 entradas). Revisão documental, sem execução na Unity. Não houve nova leitura integral de cada GDD.

**Resultado: 25 de 25 tratados.** Nenhum bloqueio novo.

| Sistema | Bloqueio | Conferência |
|---|---|---|
| 21, 15 | Fase após a trava | Fase persistida por ator; 420 − 60 → 401, fase 2 após a transição; golpe de 500/900 mantém 401 com um evento |
| 58 | Força aplicada duas vezes | Só no multiplicador: 20 × 1,12 = 22,4; desarmado 8 × 1,12 → 9 |
| 16 | Fonte do multiplicador do parry | Defensor: 30 × 1,08 × 2,5 = 81 calculado, 60 efetivo; 5 bloqueios quebram 124 |
| 5, 18 | Combo garantido | Defesa abre em 32; ligação em 16 acerta em 26 (garantido); 22 empata; 26 acerta em 36, coberto pela esquiva [34, 50] |
| 13 | Recuperação do parry | Cancelamentos em [6, 24]; F4 = 28 − 18 − 1 = 9 |
| 12 | Execução no fim da quebra | Reserva do alvo e manutenção da quebra até o contato [40, 44] |
| 15 | Dano ambiental | `dano_base` obrigatório, `mult_tipo_atk = 1`; 20 − 4 = 16 |
| 6 | Prefixos sem tipo | Tipos `arquetipo`, `chefe`, `locomocao`, `golpes`, `atributos` registrados; teste de build com prefixo desconhecido |
| 59 | Tela de carga curta | `max(t_carga, t_exibicao + t_min_tela)`: 0,6 s → 2,35 s; derrota automática 2,5 s → 4,85 s |
| 56 | Passo único sob pausa | Concedido pelo Bootstrap só sob pausa exclusiva de debug |
| 2 | Trava na troca de fase | Transição do chefe tem precedência e solta sem transferir |
| 4 | Eventos em loop | Intervalo absoluto: 46 → 50 emite 47, 48 (0), 50 (2) |
| 3 | Inversão no trote | Frenagem a 24 até zero, depois 16: zero em 0,16 s, trote oposto em 0,40 s |
| 20 | Idade da amostra | Projeção pela idade e velocidade observada: 0,25 s → 7, 0,30 s → 4 quadros |
| 1 | Métrica antiga do playtest | Mede parries involuntários e atraso até o bloqueio |
| 35, 37, 36 | Coleta em guarda | Marcas `novo` e `equipada` independentes; "Pegou" até confirmação; revalidação da instância antes de aplicar |
| 10 | Orçamento e alcance do VFX | Reserva dos sinais dentro dos tetos; profundidade separada do raio de trava; 42 m a 55° → 1,53 m |
| 50 | Tolerância da barra e piso do texto | ≤ 2 unidades em 0,25 s; 154,49 em 0,75 s; texto nunca abaixo de 100% (16/24/32 px) |
| 52 | Reserva de vozes e aviso de postura | 32 emprestáveis + 4 exclusivas; aviso ao cruzar 25% com rearme |

## Observações não bloqueantes

1. **HUD × bíblia de arte.** A bíblia (seção de UI, linha 536) admite escala de texto de 80% a 150%. O HUD agora trava o texto em 100% no mínimo e usa os 80% só para ícones e espaçamento. Coerente com o piso de 24 px em 1080p, mas a bíblia deveria registrar essa leitura.
2. **Riscos de playtest** da [revisão global](../gdd-cross-review-2026-12-24.md) continuam abertos; só o Nível 0 os resolve.

## Recomendação

Os 22 GDDs podem passar de In Review para Approved. A revisão global segue CONCERNS só pelos riscos de playtest, que não bloqueiam a arquitetura.
