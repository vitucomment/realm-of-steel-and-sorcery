# ADR 001 · Resolução de acertos em um passo de simulação

2026-12-24 · Decisão de projeto para o MVP · Implementação pendente

## Contexto

Dois combatentes podem se matar no mesmo passo. Uma lâmina pode tocar o tronco e o ponto fraco na mesma varredura. Aplicar dano diretamente na ordem de retorno da física tornaria o resultado dependente da ordem das consultas.

## Decisão

O sistema [Dano 15](../../design/gdd/dano-e-pipeline-de-acerto.md) resolve um lote síncrono por passo, depois da coleta de contatos da [regra 15 do Frame data](../../design/gdd/frame-data-e-arbitragem.md). A física fornece contatos e os emissores produzem pacotes. Só o resolvedor aplica o pipeline.

1. Obter IDs estáveis do registro de atores da arena. Atribuir IDs de golpe antes das consultas, percorrendo atores por ID e janelas pela ordem na ficha. Ambiente usa atacante 0. Para fontes simultâneas de ambiente, usar ordem de cadastro na cena.
2. Agrupar os contatos de cada golpe e alvo. Preferir ponto fraco ativo, depois menor instante de contato e, em empate, menor índice da hurtbox na ficha. Manter o conjunto de alvos consumidos até fechar a janela, inclusive para invencíveis.
3. Ordenar os pacotes pela chave da regra 9 do GDD 15. Resolver estágios na ordem da regra 5. Um parry ainda resolve postura e impacto. Para um chefe protegido, aplicar o piso antes de publicar a perda efetiva de vida. Guardar a fase no sistema 21.
4. Atualizar morte no lote imediatamente, preservando os golpes já emitidos por quem morreu. Entregar os resultados para apresentação uma vez por acerto. Adiar transições de cena até fechar o lote. Na morte simultânea de jogador e chefe prevalece Derrota.
5. Consumir soltura de guarda depois dos contatos. Arbitragem dos pedidos forçados no passo seguinte. Nenhum assinante de apresentação pode inserir dano no lote corrente.

## Consequências e verificação

Reutilizar armazenamento entre passos. Medir pico de contatos e alocações no Nível 0. Um lote cheio deve gerar diagnóstico e preservar os contatos, sem perda silenciosa. A ordenação estabiliza a resolução para os mesmos pacotes. Reprodutibilidade da física entre máquinas continua fora desta garantia.

Testes de integração previstos com entradas permutadas, 100 repetições por cenário. Comparar ordem, vida, postura, eventos e próxima ação.

| Caso | Resultado observável |
|---|---|
| Tronco e costas vulneráveis, mesmo golpe | Um dano com bônus de ponto fraco |
| Dois golpes distintos, mesmo atacante e alvo | Desempate por golpe_id. Se o primeiro matar, descartar o segundo |
| Esquiva na primeira amostra, contato mantido | Sem dano tardio na mesma janela |
| Capitão a 420, impactos de 60 e 900 | Vida 401, uma transição, perda total 19 |
| Troca letal na fase final | Duas mortes, uma Derrota e nenhuma recompensa persistida |

---

*Seções abaixo acrescentadas pelo retrofit ao modelo de ADR (`/architecture-decision retrofit`, 2026-12-24, Igris por delegação de Victor). O texto acima não foi alterado. Revisão: unity-specialist APROVADO COM NOTAS (8 notas) e TD-ADR CONCERNS (12 itens); as duas aplicadas nesta versão do retrofit.*

## Status
Accepted

## Date
2026-12-24 (data do retrofit; a decisão é do mesmo dia, linha 3)

## Last Verified
2026-12-25 (lote pós-stories)

## Decision Makers
Igris (Claude Code), por delegação de Victor. Retrofit revisado por unity-specialist e technical-director (2026-12-24); campos de cabeçalho completados pelo technical-director em 2026-12-25.

## Summary
O Dano (15) resolve todos os acertos de um passo num lote síncrono ordenado, na etapa 5, com estágios fixos chamados por interface, morte decidida dentro do lote pelo retorno de `IResourceWriter.Alter` e Derrota por `IGameOutcomeSink`. Assim o resultado não depende da ordem da física, e trocas letais simultâneas têm resultado determinístico.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS) |
| **Domain** | Core (lógica de combate) |
| **Layer** | Core |
| **Knowledge Risk** | LOW. A decisão é C# puro, sem API da engine. O Dano (15) é um assembly sem engine (`noEngineReferences: true`, ADR-007). |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `current-best-practices.md` (Testing), `realm-of-steel-and-sorcery/Packages/manifest.json` e `packages-lock.json` (Test Framework 1.9.0 fixado em 7fbc90d), ADR-007, ADR-008, ADR-009, ADR-010 |
| **Post-Cutoff APIs Used** | Nenhuma |
| **Verification Required** | Nenhuma própria de engine. Depende das verificações (2), (3) e (5) do ADR-007 (módulos sem engine compilam, `testcasecount > 0`, pacotes de teste fixados) e da (1) do ADR-008 (`Is.Not.AllocatingGCMemory()` no 1.9.0). Medição própria: lote com 20 acertos ≤ 0,3 ms por passo (GDD 15, F4 e AC 15) e zero alocação depois de aquecer, em player de desenvolvimento, Mono e IL2CPP. |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-003 (etapas 4–6 e 6b), ADR-007 (assembly sem engine, Abstractions), ADR-008 (`IResourceWriter.Alter` síncrono com `ResourceChange`, `IAttributeReader`, canais de passo, `IDiagnosticSink`), ADR-009 (`ActorId`, slot 0 = ambiente, slot 1 = jogador, `IActionArbiter.IsInvulnerable`, `IForcedRequestSink`), ADR-010 (pacotes vêm da varredura matemática do 12). Todos Proposed; aceitar juntos. |
| **Amends** | **GDD 15**, tabela de interações e regra 8: o Bootstrap recebe a Derrota por `IGameOutcomeSink.ReportDefeat`, e não filtrando "ator morreu" (o 59 é Foundation e não pode referenciar tipos do 15); VFX e Áudio do impacto saem do 18 no estágio 6, e não de quem assina "acerto resolvido". **GDD 59, regra 14**: o mesmo texto da Derrota. **Arquitetura-mestre**: a linha "15 consulta defesa, postura, impacto e fase" da tabela de inversões perde a fase, que passa a ser uma seta para baixo (21 → `IPhaseGuard` do 15). **ADR-010**: "a reprodutibilidade da física deixa de afetar o combate" passa a "a ordem dos contatos deixa de depender do PhysX". |
| **Enables** | Épicos de Dano (15), Defesa (13), Postura (16), Impacto (18), Chefes (21) |
| **Blocks** | Os mesmos épicos, até a aceitação |
| **Ordering Note** | Os ADRs 002 e 003 já citavam este ADR antes do retrofit; nada muda na ordem. |

## Contratos fixados pelo retrofit

### Tipos do lote

`HitPacket`, `HitResult` e as saídas de estágio ficam em `Realm.Core.Damage`, sem engine. São `readonly struct` **unmanaged**, sem campos de referência, montados só com tipos de `Realm.Shared`:
- `ActorId`, `ActionId`;
- `DefHandle` para material e tipo de dano;
- `Float3` para `ponto_contato` e `normal` (ADR-010);
- enums de flags e de parte.

`readonly` evita a cópia defensiva do `in` em Mono e em IL2CPP. Ser unmanaged permite levar os tipos dentro do evento `HitResolved` (regra 8 do ADR-008). O `golpe_id` é um `uint` atribuído pelo 12 antes da varredura (regra 9 do GDD 15). O 12 entrega o pacote por `IHitPacketSink.Submit(in HitPacket)`, uma interface do 15: a seta desce de Feature para Core, sem inversão. Presentation (10, 52, 50) e IA (20) referenciam `Realm.Core.Damage` para ler os eventos, também descendo. A matriz do ADR-007 recebe essas linhas.

O lote guarda pacotes e resultados em arrays pré-alocados na composição e reutilizados a cada passo (`ref results[i]`); não usa `List<T>`.

### Estágios

```csharp
// Realm.Core.Damage (sem engine).
public enum StageVerdict { Continue, Stop }
public interface IDefenseStage      { StageVerdict Resolve(in HitPacket p, in HitResult soFar, out DefenseOutcome o); } // 13 (VS: 13 delega ao 23 por dentro)
public interface IPostureStage      { StageVerdict Resolve(in HitPacket p, in HitResult soFar, out PostureOutcome o); } // 16
public interface IStatusEffectStage { StageVerdict Resolve(in HitPacket p, in HitResult soFar, out StatusOutcome o); }  // 17, VS, opcional
public interface IImpactStage       { StageVerdict Resolve(in HitPacket p, in HitResult soFar, out ImpactOutcome o); }  // 18
public interface IHitPacketSink     { void Submit(in HitPacket packet); }                                              // 12, 22 → 15
public interface IPhaseGuard        { void Arm(ActorId boss, int lifeThreshold); void Disarm(ActorId boss); }          // 21 → 15
public interface IDamageQuery       { bool IsDead(ActorId actor); }                                                     // LifeState do 15

// Realm.Foundation.Abstractions. O 59 implementa; o 15 chama ao fechar o lote (seta para baixo).
public interface IGameOutcomeSink { void ReportDefeat(); }
```

- **Regra 6 do GDD 15, garantida pelo compilador.** Cada estágio lê o acumulado como somente leitura (`in HitResult soFar`) e escreve só a sua parte (`out`). Só o 15 monta o `HitResult`, copiando cada parte. Nenhum estágio consegue apagar o que outro anotou.
- **Estágio 1, invencibilidade** (do 15): lê `IActionArbiter.IsInvulnerable` (ADR-009, intervalo `(prev, cur]`). O AC 4 do GDD 15 ("estágio 1 falso") é testado injetando um `IActionArbiter` falso.
- **Estágio 3, dano** (do 15):
  - a F1 lê os atributos no momento da resolução (`IAttributeReader`, regra 12);
  - o piso de fase (regra 13) é aplicado **antes** de `IResourceWriter.Alter(vida, −dano, …, ResourceWriteReason.Damage)`;
  - a morte vem de `ResourceChange.Zeroed` devolvido pela própria escrita, nunca do evento (ADR-008);
  - o modo deus é `SetFloor(SourceId.Debug)` no 58, que impede o `Zeroed`.
- **O 15 é dono da tabela de pulos.** Os estágios só anotam; quem decide o fluxo é o resolvedor:

  | Situação | O que o 15 faz |
  |---|---|
  | Estágio 1 responde invencível | Encerra; resultado `invencivel` |
  | Flag `sem_defesa` | Pula 1 e 2 |
  | Flag `imbloqueavel` | Pula 2 |
  | `DefenseOutcome` = Parry ou Contramagica | Pula 3 e 5; roda 4 (postura no atacante) e 6 |
  | `DefenseOutcome` = Bloqueio | Segue; o estágio 3 aplica a redução anotada |
  | `Stop` de qualquer estágio | Encerra os seguintes |
  | Estágio 5 sem implementação (MVP) | Pula 5 |

  O 13 **nunca** devolve `Stop` por parry: o parry é uma anotação, e o 15 decide o pulo.
- **Composição.** Cada estágio é injetado pelo construtor do serviço do 15, no instalador da arena. Há um implementador por estágio, num slot único. No VS, a defesa continua sendo uma só implementação (13), que consulta o 23 por dentro, em ordem explícita. Falta de um estágio obrigatório (2, 4 ou 6) ou dois implementadores para o mesmo estágio é erro de composição, nunca um pulo silencioso. Os registros congelam ao fim da composição: um registro tardio é recusado com diagnóstico.
- **Exceção dentro de um estágio.** Em desenvolvimento, é falha do passo (assert com o pacote no diagnóstico). Em build final, o acerto corrente é descartado com diagnóstico, e o lote segue. Nada é aplicado pela metade, porque a escrita de vida acontece no estágio 3, depois das anotações de 1 e 2, e as partes já calculadas de um acerto descartado não são publicadas.

### Vida e morte: três estados com nomes distintos

| Estado | Dono | Quando muda | Quem lê |
|---|---|---|---|
| `LifeState { Alive, Dead }` | 15 | Na hora, dentro do lote da etapa 5 | Leitores da própria etapa 5, Debug; `IDamageQuery.IsDead`. É a verdade de jogo dentro do passo. |
| `CombatState.Morto` | 5 (ADR-009) | No passo seguinte, depois do `PlayAction(morte)` | Arbitragem, animação, IA (via `CombatStateChanged`) |
| `IActorRegistry.IsAlive` | Registro (ADR-009) | Quando o slot é liberado, entre passos | Só "o slot está ocupado por esta geração" |

Um ator `Dead` no 15 não recebe mais pacotes no mesmo lote. O 15 envia ao 5 o forçado Morte por `IForcedRequestSink.RequestForced`. "Morte substitui a reação pedida no estágio 6" (regra 7) é a prioridade Morte > Reação do `forcedNext` (ADR-009, item 4).

### Chefes

- O 21 chama `IPhaseGuard.Arm(boss, limiar)` e `Disarm(boss)`, uma seta para baixo, como diz a regra 2 de `chefes.md` ("arma no Dano a proteção"). O estado (limiar armado, trava ligada) fica no 15, por slot.
- Quando um dano cruzaria o limiar, o 15 limita a perda a `max(0, vida − (L + 1))`, liga a trava e publica `PhaseThresholdReached` uma vez. Durante a trava, a perda de vida é zero.
- Um novo `Arm` destrava e troca o limiar. `Disarm` na última fase permite a morte (AC 11: "após a última fase, 401 de dano mata").
- O 21 chama `Arm`/`Disarm` pelo seu participante de passo, nunca dentro de `OnEvents` (ADR-008). A chamada vale a partir do próximo estágio 5.

### Canais de passo do 15

O ADR-008 fixa o mecanismo (canais, 6b, buffer duplo, tipos unmanaged no assembly do dono). Os canais do 15 são fixados aqui. Todos são sem fusão (um evento por ocorrência), com `Sequence` e capacidade declarada igual à capacidade do lote:

| Canal | Conteúdo | Consumidores |
|---|---|---|
| `HitResolved` | `HitPacket`, `DefenseOutcome`, `PostureOutcome`, `ImpactOutcome`, dano final, flags `Killed`/`Immune`/`Invulnerable` | HUD (50), IA (20), Debug (56) |
| `ActorDied` | alvo, atacante, origem | Câmera (2), Loot (37), Chefes (21), HUD (50) |
| `PhaseThresholdReached` | chefe, limiar | Chefes (21), HUD (50) |

VFX (10) e Áudio (52) do impacto saem do 18 pela `IPresentationQueue`, no estágio 6. Quem assina `HitResolved` não pede efeito de impacto, ou ele sairia duas vezes.

### Derrota

- `IGameOutcomeSink` existe porque o 59 é Foundation e não pode referenciar `ActorDied`, que é tipo do 15.
- O 15 chama `ReportDefeat()` no máximo uma vez por passo, ao fechar o lote, se o slot 1 (jogador) ficou `Dead`.
- A chamada só põe o pedido na fila do `GameStateMachine`, que o resolve no próximo `Update`, com prioridade de Derrota. A chamada é idempotente.
- Na morte simultânea de jogador e chefe, só `ReportDefeat` é chamado.
- Não há `ReportVictory`: nenhum GDD define o estado de Vitória. Ele entra por emenda quando for definido.

### Capacidade do lote

- A capacidade é calculada na composição: janelas `golpe` ativas máximas × alvos máximos, ambos dos dados da arena. O validador de dados (ADR-004) prova o limite.
- Transbordo é defeito de dados: assert em desenvolvimento e diagnóstico pelo `IDiagnosticSink` com `DiagnosticCode.HitBatchFull`.
- O pacote excedente **nunca** passa ao passo seguinte. "Preservar os contatos" (linha 21) quer dizer que nenhum pacote dentro da capacidade é descartado.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`.
- (22) Facção: lida de `IFactionQuery` (Abstractions, registro de atores). O filtro principal é do Ataque (12, ADR-010 §5); o 15 mantém o descarte da regra 4 do GDD 15 como defesa em profundidade, com diagnóstico.
- (24) Memória de (`golpe_id`, alvo) no 15: anel de capacidade `capacidade_do_lote × duracao_max_janela_golpe_em_passos` (duração máxima do validador, a 1,25×), calculada na composição; ao encher, sai o mais antigo, com diagnóstico em desenvolvimento.
- Arredondamento da F1: `MidpointRounding.AwayFromZero`, igual ao ADR-008 (decisão do Igris).
- Consumidores do `HitResolved`: os da tabela acima (HUD, IA, Debug). O TR-dano-004 foi corrigido.

## Alternatives Considered

### Alternative 1: aplicar dano na ordem dos contatos ou do callback de física
- **Rejection Reason**: A ordem de retorno do PhysX não é garantida, e uma troca de golpes teria vencedor arbitrário (Contexto, linha 7).

### Alternative 2: resolver cada pacote na chegada, sem ordenar
- **Rejection Reason**: O resultado dependeria da ordem de slot dos atacantes e da ordem das janelas, contra a regra 9 do GDD 15.

### Alternative 3: adiar a morte para o fim do passo
- **Rejection Reason**: Um alvo morto continuaria recebendo golpes no mesmo passo, contra a regra 9 ("um alvo que morre descarta os acertos seguintes").

### Alternative 4: estágios como assinantes de evento em vez de chamadas fixas
- **Rejection Reason**: A ordem viraria ordem de inscrição, e a regra 6 (não reescrever o anterior) ficaria sem garantia. Chamadas fixas por interface custam o mesmo em IL2CPP e são verificáveis.

## Consequences (complemento do retrofit)

### Positive
- A regra 6 do GDD 15 passa a ser garantida pelo compilador.
- O parry e os pulos por flag ficam num lugar só, testável com estágios falsos.
- Os três "vivo/morto" têm nomes e donos distintos.

### Negative
- Mais tipos de saída por estágio: o custo é escrita de código, não de execução.
- A capacidade do lote é um limite rígido que o level design precisa respeitar.

## Risks
- **Capacidade do lote subestimada.** Mitigação: cálculo na composição, validador de dados e diagnóstico.
- **Implementador de estágio violando o contrato.** Mitigação: tipos `in`/`out`, slot único, testes de contrato por estágio com pacotes gravados.
- **Custo de `in` com structs grandes.** Mitigação: `readonly struct` sem campos de referência; medição no player.

## Performance Implications
- **CPU**: ≤ 0,3 ms por passo com 20 acertos (GDD 15, F4 e AC 15), zero alocação. Entra no orçamento consolidado da arquitetura-mestre (fatia de Simulação).
- **Memory**: lote, resultados e canais pré-alocados na composição, com a capacidade do lote.
- **Load Time / Network**: não se aplica.

## Validation Criteria (complemento)
- Os casos da tabela original (linhas 25–31) em Edit Mode, com estágios falsos, em `Realm.Tests.EditMode.Core` (`Assets/Tests/EditMode/Core/Damage/`).
- Permutação: Fisher-Yates com `System.Random` de semente fixa por cenário. Com até 3 pacotes, todas as ordens são enumeradas, e a mesma instância do resolvedor é reutilizada nas 100 repetições, para pegar estado velho no armazenamento reutilizado. A igualdade é exata dentro do mesmo backend, nunca entre Mono e IL2CPP.
- Parry: dano zero ao alvo, postura aplicada ao atacante, impacto executado, estágio 5 pulado (AC 5 do GDD 15).
- Composição sem `IPostureStage` falha; dois `IDefenseStage` falham.
- Lote acima da capacidade gera diagnóstico e nunca entrega pacote no passo seguinte.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| dano-e-pipeline-de-acerto.md | Regras 5 e 6: ordem fixa dos estágios, contrato seguir/encerrar, estágio não altera o anterior | Item 3; estágios com `in soFar`/`out`; tabela de pulos do 15 |
| dano-e-pipeline-de-acerto.md | Regra 3: um acerto por alvo por `golpe_id` | Item 2 (o 12 consome o alvo até fechar a janela); o 15 mantém o segundo descarte por (`golpe_id`, alvo), com memória limitada (AC 7) |
| dano-e-pipeline-de-acerto.md | Regras 7 e 10: morte, Morte forçada, Derrota na morte simultânea | Item 4; `LifeState`; `ReportDefeat` |
| dano-e-pipeline-de-acerto.md | Regra 8: acerto resolvido entregue uma vez | Canal `HitResolved` na 6b |
| dano-e-pipeline-de-acerto.md | Regra 9: ordem determinística, IDs estáveis, ambiente 0 | Itens 1 e 3; `ActorId` do ADR-009 |
| dano-e-pipeline-de-acerto.md | Regras 12 e 13: leitura no instante, piso de fase, modo deus | Estágio 3; `IPhaseGuard`; `SetFloor(SourceId.Debug)` |
| dano-e-pipeline-de-acerto.md | F4 e AC 15: custo do lote | ≤ 0,3 ms por passo, zero alocação |
| frame-data-e-arbitragem.md | Regra 15: contatos na etapa 4, forçados no passo seguinte | Itens 1 e 5; `IForcedRequestSink` |
| chefes.md | Regra 2: o 21 arma a proteção no 15; fase guardada no 21 | `IPhaseGuard.Arm/Disarm` |
| bootstrap-e-estados-de-jogo.md | Regra 14: Derrota adiada até fechar o lote | `IGameOutcomeSink.ReportDefeat`, enfileirado |

## Nota de leitura (retrofit)

Algumas frases do texto original foram precisadas por ADRs posteriores. Elas valem com estas leituras:
- **"A física fornece contatos"** (Decisão, primeiro parágrafo): desde o ADR-010, os contatos vêm da varredura matemática de cápsulas do Ataque (12). A **ordem** dos contatos deixa de depender do PhysX. As posições continuam vindo do `CharacterController` (etapa 3), então a reprodutibilidade entre máquinas segue fora da garantia.
- **"Ordem de cadastro na cena"** para fontes simultâneas de ambiente (item 1): a ordem da lista de fontes nos dados da arena, nunca a hierarquia de cena (proibição `actor_order_from_scene`).
- **"Menor índice da hurtbox na ficha"** (item 2): a ordem de saída de `ICombatShapeQuery.GetHurtboxes`, que segue a ordem dos dados do arquétipo (ADR-010).
- **"Conjunto de alvos consumidos até fechar a janela"** (item 2): responsabilidade do 12 (ADR-010); o 15 mantém o segundo descarte.
- **"Atualizar morte no lote"** (item 4): o `LifeState` do 15.
- **"Testes de integração"** (Consequências): testes em Edit Mode com estágios falsos, sem cena.
- **"Lote cheio … preservar os contatos"** (Consequências): ver "Capacidade do lote".
