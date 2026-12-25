# ADR-009: Runtime de arbitragem do Frame data e registro de atores

## Status
Accepted

## Date
2026-12-24

## Last Verified
2026-12-25 (lote pós-stories). Verificação anterior: 2026-12-24

## Decision Makers
Igris (Claude Code), por delegação de Victor (modo autônomo, 2026-12-24). Revisão: unity-specialist e technical-director (TD-ADR).

Vereditos: unity-specialist APROVADO COM NOTAS (11 itens, aplicados). TD-ADR CONCERNS (12 itens, aplicados; o item 1, morte recusada pelo próprio 4, era bloqueante e foi resolvido pela ordem `PlayAction` → `Morto`).

## Summary
O Frame data (5) precisa de um runtime de arbitragem por ator. Esse runtime cuida de cinco coisas: buffer único com validade em tempo de ação, aceitação por janelas, prioridade dos forçados, consultas para IA e Debug, e sinais. Todo o combate também precisa de uma identidade de ator estável e de uma ordem determinística. Esta decisão cria um registro de atores por arena, com `ActorId` formado por slot denso e geração. O slot 0 fica reservado ao ambiente. Nascimento e liberação só acontecem entre passos, e os sistemas participam por uma interface de ciclo de vida. A arbitragem é um módulo sem engine que roda na etapa 2, em ordem de slot, sobre arrays por ator e fichas de quadros copiadas do catálogo.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS) |
| **Domain** | Core (lógica de combate, C# puro) |
| **Layer** | Core (arbitragem, 5) e Foundation (registro de atores) |
| **Knowledge Risk** | LOW. Os dois módulos não referenciam a engine (`noEngineReferences`, ADR-007). O único ponto com engine é o spawner da arena, que já é coberto pelo ADR-003. |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `docs/registry/architecture.yaml`, ADR-001 (IDs estáveis, atacante 0 do ambiente, lote ordenado), ADR-002 (`IActionClock`, `PlayAction`, eventos em lote), ADR-003 (etapas e `SceneContext` da arena), ADR-004 (catálogo), ADR-007 (Abstractions, Authoring, matriz), ADR-008 (`ActorId`, eventos de passo, diagnóstico) |
| **Post-Cutoff APIs Used** | Nenhuma |
| **Verification Required** | (1) Custo da etapa 2 com 20 atores ≤ 0,15 ms em player de desenvolvimento, Mono e IL2CPP. (2) Zero alocação em 1000 passos de arbitragem com buffer, forçados e consultas (`Is.Not.AllocatingGCMemory()` com aquecimento). (3) Reprodutibilidade: a mesma sequência gravada de pedidos produz as mesmas ordens de `PlayAction`, na mesma ordem de slot, em 100 execuções e com a ordem de criação dos pedidos permutada dentro do passo. |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-002, ADR-003, ADR-004, ADR-007, ADR-008 (todos Accepted em 2026-12-25; aceitar juntos). O documento 001 consome `IsInvulnerable` e `IForcedRequestSink` deste ADR, então depende dele, e não o contrário (emenda C1, 2026-12-24). |
| **Amends** | **ADR-008**: confirma a forma do `ActorId` (`Slot`, `Generation`) e fixa que quem chama `CreateSheet`/`ReleaseSheet` é o participante de ciclo de vida do 58. **ADR-007**: `IActorRegistry`, `IActorLifecycleParticipant`, `ISpawnResultSink`, `IPresentationQueue` e `IActionArbiter` (leitura) passam a `Realm.Foundation.Abstractions`; novo assembly `Realm.Foundation.Actors`. **ADR-003**: pré-passo do registro antes da etapa 1 e, sem passo, no `LateUpdate` depois do flush 6b. **ADR-006**: `IPresentationQueue` muda de assembly (contrato igual). **ADR-002**: o 4 marca o ator como morto só depois de tocar uma ação de categoria `morte`; `ActionFinished` só é emitido no fim natural da ação corrente, nunca para uma ação cancelada. **GDD 5, regra 8**: texto alinhado à regra 15.6 (forçados valem no passo seguinte). |
| **Enables** | ADR-011 (a IA usa as consultas e o mesmo buffer), retrofit do ADR-001 (IDs estáveis do registro e consultas de invencibilidade e de super armor), ADR-010 (cápsulas por ator) |
| **Blocks** | Épicos de Frame data (5), Input (1), IA (20), Ataque (12), Defesa (13), Impacto (18) e Dano (15) |
| **Ordering Note** | Este ADR fecha o `IActionArbiter` provisório da arquitetura-mestre. |

## Context

### Problem Statement
O GDD 5 define a arbitragem: fichas de quadros, janelas, um único pedido voluntário pendente por ator com validade de `janela_buffer` quadros em tempo de ação, aceitação pela F2, prioridade Morte > Quebra > Reação > voluntário, forçados que entram no passo seguinte, consultas e sinais. A arquitetura deixou `IActionArbiter` provisório, e o baseline marca TR-framedata-004 como lacuna.

Vários contratos já dependem de uma identidade de ator que ninguém atribui:
- o ADR-001 pede "IDs estáveis do registro de atores da arena" e usa o atacante 0 para o ambiente;
- o ADR-002 e o ADR-003 iteram "por `ActorId`";
- o ADR-008 indexa as fichas por `ActorId.Slot`.

Sem um registro, cada sistema inventaria a própria ordem, e o determinismo do Pilar 2 cairia.

O GDD 5 tinha um conflito de texto: a regra 8 dizia que os forçados interrompem "no passo em que chegam", e a regra 15.6, que valem no passo seguinte. Este ADR segue a 15.6, a única que não deixa a ordem dos atores decidir uma troca de golpes, e o texto da regra 8 foi corrigido junto.

### Constraints
- Passo fixo de 1/60 s com as etapas do ADR-003. A arbitragem é a etapa 2.
- O tempo de ação vem só do `IActionClock` (ADR-002). As janelas e o buffer param no hit-stop e na pausa.
- Velocidade de ação de 0,8 a 1,25 (GDD 4): o `quadro_ref` pode pular um quadro dentro de um passo.
- Zero alocação no combate. Módulos sem engine (ADR-007). Nada estático.
- Até 20 atores de combate no MVP (GDD 58, F5) e a arena recarregável.

### Requirements
- Identidade estável e ordem determinística de atores, inclusive com nascimento e morte no meio da luta.
- Buffer, aceitação, prioridade, forçados no passo seguinte, consultas e sinais, conforme as regras 1–15 e F1–F2 do GDD 5.
- Janelas de defesa e de invencibilidade avaliadas pelo intervalo (anterior, atual] (Edge Case de queda de quadros).
- Consultas sem efeito colateral, iguais para o jogador e para a IA (TD B4).

## Decision

### 1. Registro de atores (`Realm.Foundation.Actors`, sem engine)
- **`ActorId = (Slot, Generation)`**.
  - O **slot 0 é o ambiente**: um pseudoator sem ficha nem ações, usado como atacante 0 pelo ADR-001.
  - O **slot 1 é sempre o jogador**.
  - Inimigos e chefes ocupam os slots seguintes.
  - A capacidade `max_atores` vem dos dados da arena (padrão 32, incluindo o 0).
  - `ActorId.None` tem slot −1.
- **Atribuição determinística.** Um nascimento recebe o **menor slot livre** e incrementa a geração do slot. A ordem de nascimento vem da lista de nascimento da definição da arena (catálogo), nunca da hierarquia da cena nem da ordem de `Awake`. Nascimentos durante a luta (ondas, invocações) entram na fila na ordem em que são pedidos dentro do passo, e quem pede já é determinístico.
- **Só entre passos.** `RequestSpawn` e `RequestRelease` entram numa fila. O registro aplica as liberações primeiro e os nascimentos depois:
  - **no início do passo, antes da etapa 1**, quando há passo;
  - **no `LateUpdate`**, quando nenhum passo roda no quadro.

  Assim, nenhum ator aparece ou some no meio de uma etapa, e um lote de eventos nunca cita um slot já reaproveitado no mesmo passo.
- **Participantes de ciclo de vida.** O registro chama `IActorLifecycleParticipant.OnSpawned(actor, kind, arquétipo)` e `OnReleased(actor)` em cada participante, **na ordem fixada nos dados da composição**: Atributos (58) → Frame data (5) → Postura (16) → Animação (4) → Locomoção (3) → os demais. A liberação segue a ordem inversa. É uma inversão: o contrato mora em Abstractions, e os módulos de cima implementam. O 58 cria e libera a ficha aqui (emenda ao ADR-008).
- **Morte não libera.** Um ator morto continua registrado, com o estado Morto no 5, até que a arena peça a liberação (fim da animação de morte, corpo some). Isso preserva os golpes já emitidos (ADR-001) e a leitura da ficha pelo HUD e pelo Loot.
- **Iteração.** `IActorRegistry.ActiveSlots` devolve um `ReadOnlySpan<int>` de slots vivos em ordem crescente, refeito só quando a fila é aplicada. Toda etapa que itera atores **deve** usar essa ordem.
- **Resultado do nascimento.** `RequestSpawn` devolve um `SpawnTicket`. Quando a fila é aplicada (início do passo ou `LateUpdate`), o registro chama `ISpawnResultSink.OnSpawnResolved(ticket, actorId)`, uma interface pré-alocada indicada no `SpawnRequest` (nunca uma lambda com captura). Uma recusa por `max_atores` chega como `ActorId.None`, com diagnóstico.
- **Ponte com a cena.**
  - **População inicial.** É aplicada como um "passo 0" explícito, depois da carga da arena e antes do primeiro `Tick`. O `ArenaSpawner` emite `RequestSpawn` **na ordem da lista da arena**, sem esperar prefabs prontos: a ordem de término de cargas assíncronas nunca decide slots.
  - **Pool por arquétipo.** O `ArenaSpawner` usa instâncias pré-aquecidas na carga da arena, sob um `Transform` contêiner **inativo**. Assim, `Awake` e `OnEnable` não rodam antes da hora, e nascimentos em combate não chamam `Instantiate`.
  - **Bind.** No `OnSpawnResolved`, o spawner liga a raiz de simulação ao `ActorId` por um componente de bind e ativa a instância. Nenhum componente do ator lê o `ActorId` em `Awake`/`OnEnable`: ele chega injetado no bind.
  - **Nascimentos durante a luta** só são pedidos de dentro de um passo.
  - O mapeamento GameObject → ator nunca usa `GetInstanceID`/`EntityId`. O ADR-010 fixa a cápsula e as camadas.
- **Escopo e gerações.** O registro é serviço do `SceneContext` da arena, mas o **contador de geração por slot é monotônico no processo**: ele vive no contexto persistente e não recomeça na recarga. Um `ActorId` velho guardado fora da arena (Loot, Debug, evento em trânsito) nunca coincide com um ator novo. Mesmo assim, nada fora da arena deve guardar `ActorId` além da duração de um lote, e um `IsAlive` falso dispara assert em desenvolvimento.
- **Ordem no `LateUpdate` sem passo** (e o mesmo código no caminho com passo): flush 6b → liberações → nascimentos. Assim nenhum lote pendente cita um slot liberado, e os eventos gerados em `OnSpawned` saem no flush seguinte.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`. (15) `max_atores` e a lista de nascimento vêm de `ArenaDefinition` (`arena`, dono Bootstrap 59, ADR-007 §2); módulos sem engine leem limites por `IArenaLimits { int MaxActors; int MaxActiveHitWindows; int MaxTargets; }` (Abstractions). (22) O `SpawnRequest` leva `FactionId`; o registro a guarda por slot e implementa `IFactionQuery { FactionId GetFaction(ActorId actor); }`; slot 0 é `Neutral`.

### 2. Estado da arbitragem (`Realm.Core.FrameData`, sem engine)
Tudo fica em arrays por slot, alocados com `max_atores`:

| Campo | Tipo | Observação |
|---|---|---|
| `combatState` | `CombatState` (Livre, EmAcao, Reagindo, PosturaQuebrada, Morto) | Dono único: 5 |
| `currentAction` | `ActionId` (o mesmo tipo do ADR-002, em `Realm.Shared`; índice denso, sem conversão) | Ficha em uso |
| `prevFrame`, `curFrame` | `int` | Do `IActionClock.ReferenceFrame` antes e depois do último `Tick` (bases na troca de ação: item 5) |
| `buffer` | `VoluntaryRequest { ActionOrCategory, RequestSource, int ageFrames, bool valid, bool bornThisStep }` | **Um** por ator; o mais recente substitui |
| `forcedNext` | `ForcedRequest { Kind, ActionId, int impactLevel, bool valid }` | O melhor forçado recebido no passo, aplicado no **próximo** |
| `forcedNow` | idem | O que será aplicado nesta etapa 2 (buffer duplo) |

- **Fichas.** `ActionFrameData` é um DTO no padrão Authoring (ADR-007), copiado na montagem do catálogo para uma estrutura imutável de runtime com:
  - fases;
  - janelas por tipo em arrays ordenados por início;
  - categorias aceitas como bitmask;
  - ligações de combo já resolvidas para `ActionId`;
  - atributos da ação.

  A validação da regra 3 do GDD 5 roda no Editor e no build (ADR-004).
- **Idade do buffer em tempo de ação (inteira).** O buffer envelhece **ao processar o lote do fim da etapa 3**, depois do `Tick`, somando os quadros de ação que o ator avançou nesse `Tick`.
  - Sem troca de ação no passo, o avanço é `curFrame − prevFrame`.
  - Se houve `PlayAction` na etapa 2, a base é 0: o avanço é `curFrame` da ação nova, porque nada da ação antiga correu depois da troca.
  - Com o relógio congelado (hit-stop, pausa), o avanço é 0.
  - Um pedido criado na etapa 1 recebe só o avanço do `Tick` do próprio passo, nunca o do anterior.
  - O pedido é válido enquanto `ageFrames ≤ janela_buffer` (F2).

  Exemplo da F2: aperto no quadro 12; avanços de 1 nos passos seguintes; janela de cancelamento a partir do 16. Na etapa 2 do passo em que o `curFrame` já é 16, a idade é 4, e o pedido é aceito.

### 3. Etapa 2: algoritmo, por slot crescente
Para cada ator em `ActiveSlots`:
1. **Troca de buffer dos forçados.** `forcedNow ← forcedNext`; `forcedNext ← vazio`.
2. **Forçado.** Se `forcedNow` é válido, consultar a matriz de transição abaixo. Se o forçado se aplica, **primeiro** chamar `PlayAction(ação forçada, isCancel: true)` e **só então** gravar o novo estado: Morte → Morto, Quebra → PosturaQuebrada, Reação → Reagindo. O 4 só marca o ator como morto depois de tocar uma ação de categoria `morte` (emenda ao ADR-002), então a animação de morte nunca é recusada. Limpar o buffer quando o novo estado o descarta (PosturaQuebrada e Morto). Pular o passo 3. Um forçado que não se aplica vai ao `IDiagnosticSink` em desenvolvimento.

   | Estado atual | Morte | Quebra | Reação |
   |---|---|---|---|
   | Livre, EmAcao | aplica | aplica | aplica |
   | Reagindo | aplica | aplica | aplica (reação nova) |
   | PosturaQuebrada | aplica | ignora | ignora |
   | Morto | ignora | ignora | ignora |
3. **Voluntário.** Envelhecer o buffer. Se ele está válido, avaliar a F2:
   - aceita se o estado é Livre;
   - ou aceita se existe janela de cancelamento ativa cuja bitmask contém a categoria.

   Se aceito, resolver a ação concreta pela ligação de combo (fraco durante a janela do fraco_1 vira fraco_2), chamar `PlayAction(ação, isCancel: estado ≠ Livre)`, passar o estado para EmAcao e limpar o buffer. Se expirou, descartar sem efeito.
4. **`PlayResult.IgnoredDead` ou `UnknownAction`** (ADR-002): o pedido é descartado e o motivo vai ao `IDiagnosticSink`.

Os pedidos voluntários chegam na etapa 1, de Input (1) e IA (20), por `IActionArbiter.Request`. Pedidos durante PosturaQuebrada ou Morto são descartados na chegada. Um pedido novo substitui o pendente, e só vale a última intenção.

### 4. Forçados: coleta e prioridade
- Os forçados chegam durante a etapa 5 (Dano 15, Postura 16, Impacto 18), por `IActionArbiter.RequestForced`, e são gravados em `forcedNext`. Valem só no passo seguinte, pela regra 15.6 do GDD 5.
- **Um por ator por passo, o de maior prioridade.** Morte > Quebra > Reação. Entre duas reações no mesmo passo, vence a de maior `impactLevel`; no empate, a primeira recebida. A ordem de recebimento já é determinística, porque o lote do ADR-001 é ordenado.
- **Super armor.** É decidida **na hora do pedido de reação**, pelo Impacto (18). Antes de pedir, ele consulta `GetSuperArmorLevel(actor)` e, se o golpe é absorvido, pede só o tranco aditivo ao 4 e nenhuma reação chega ao 5. A quebra ignora a super armor (regra 10). Assim o 5 não reimplementa a tabela de níveis do 18.
- **Fim de ação → Livre.** `IActionClock.ActionFinished(ActorId, ActionId)` (ADR-002) chega no lote do fim da etapa 3. O 4 emite esse evento só no fim natural da ação corrente, nunca para uma ação cancelada, de modo que uma reação repetida ("Reagindo (nova)") não recebe o fim da anterior. Por segurança, o 5 ignora um `ActionFinished` cujo `ActionId` difere de `currentAction`. Ao recebê-lo, passa o ator para Livre (exceto Morto, que é terminal), e o pedido pendente é aceito na etapa 2 do passo seguinte. Uma janela de cancelamento que cobre o último quadro aceita o pedido na própria etapa 2, antes do fim, sem quadro neutro (Edge Case).

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`. (7) "`IActionClock.ActionFinished`" acima passa a ser a entrega por `IActionFinishedSink.OnActionsFinished` no fim da etapa 3 (ADR-002, emenda do lote); a regra do item não muda.

### 5. Janelas e intervalos
- `IsWindowActive(actor, tipo)` aplica a F1 a `curFrame`.
- **Defesa, invencibilidade, super armor e sinal** usam o intervalo `(prevFrame, curFrame]`. Uma janela que caiu inteira entre dois quadros conta como ativa naquele passo, então uma esquiva não perde a invencibilidade quando um quadro é pulado. **Base na troca de ação:** depois de um `PlayAction` na etapa 2, `prevFrame = −1` para os intervalos, para que uma janela que começa no quadro 0 (parry com `inicio_janela_defensiva` 0, sinal no quadro 0) seja detectada.
- **Janela `golpe`** é avaliada por `curFrame`. Para não perder uma janela de um quadro a 1,25×, a validação de dados (ADR-004) exige que toda janela `golpe` dure pelo menos 2 quadros de referência. A varredura do ADR-010 também usa as poses do quadro anterior e do atual.
- A consulta de invencibilidade (estágio 1 do pipeline do 15) e a de super armor (18) leem o estado após o `Tick` da etapa 3 do mesmo passo, que é o estado em que os golpes da etapa 4 foram detectados.
- **Giro e mobilidade** (regras 11 e 12) são consultados pela Locomoção (3) na etapa 3, depois do `Tick`: `GetTurnLimit(actor)` em graus por segundo de ação (0 fora da janela) e `HasMobility(actor)`. O alvo do giro vem do instantâneo de entrada (alvo travado da câmera, ADR-005) ou da IA.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`.
- (8) Janelas de **estado** (defesa, invencibilidade, super armor) usam `(prevFrame, curFrame]` quando `curFrame > prevFrame` e o ponto `[curFrame, curFrame]` quando `prevFrame == curFrame` (relógio congelado). Janelas de **início** (sinal) usam só `(prevFrame, curFrame]` e não disparam com intervalo vazio.
- (20) `IActionArbiter` ganha `float GetMobilitySpeed(ActorId actor)` (m/s, 0 fora da janela); `HasMobility` = `GetMobilitySpeed > 0`. O deslocamento da mobilidade usa tempo de ação: `intenção × vel_mobilidade × gameDelta × EffectiveSpeed`.

### 6. Sinais
Ao processar o lote de eventos de quadro da etapa 3, o 5 percorre, para cada ator, as janelas `sinal` com início em `(prevFrame, curFrame]` e publica um pedido na `IPresentationQueue` (contrato movido para Abstractions). O pedido leva o tipo (imbloqueável, parry ou ponto fraco), o ator e o fim da janela em quadros de ação, e o VFX lê o fim pelo `IActionClock` (ADR-006). O evento de sinal para o Áudio (52) segue pela mesma fila.

### 7. Consultas
`IActionArbiter` (leitura) não tem efeito colateral e é igual para todos os atores. As consultas leem o estado da última etapa 2 ou 3 concluída. Na etapa 1, a IA vê o estado do passo anterior, o que é determinístico e igual ao que o jogador vê.
- `GetState`, `GetCurrentAction`, `GetReferenceFrame`;
- `IsWindowActive`, `WouldAccept(request)` (F2 sem efeito);
- `FramesUntilWindowAccepting(request)`: quadros de ação até a próxima janela que aceitaria o pedido, contando Livre no fim da ação; −1 se nunca;
- `GetSuperArmorLevel`, `IsInvulnerable`, `GetTurnLimit`, `HasMobility`.

Escrever passa por `Request` (voluntário) e `RequestForced` (forçado), que ficam em interfaces separadas (`IActionRequestSink`, `IForcedRequestSink`). A matriz restringe `IForcedRequestSink` a 15, 16, 18 e DevTools.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`. (23) `IActionArbiter` ganha `ActionPhase GetPhase(ActorId actor)`, `ActionPhase { None, Preparacao, Ativa, Recuperacao }` em Abstractions, calculada pelo 5 pela ficha e `curFrame`. O 15 não lê a ficha.

### 8. Eventos
O 5 publica `CombatStateChanged { ActorId, From, To, ActionId }` por um canal `IStepEventSource` (ADR-008), entregue na 6b. O HUD, o Debug e os Chefes assinam esse canal.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`. (9) `CombatStateChanged` também é publicado quando a ação corrente muda sem mudar o enum (`From == To`, `ActionId` novo), e ao ir para Livre com `ActionId.None`.

### Architecture Diagram

```
   início do passo: IActorRegistry aplica liberações → nascimentos (participantes em ordem dos dados)
etapa 1  Input(1), IA(20) ── IActionRequestSink.Request ──► buffer[slot] (1 por ator, substitui)
etapa 2  FrameData (por slot crescente):
           forcedNow ← forcedNext ─► forçado? PlayAction(forçada, cancel) : F2 no buffer ─► PlayAction
etapa 3  ActionPlayer.Tick (4) ─► prevFrame/curFrame; lote de FrameEvent ─► 5: ActionEnded→Livre, sinais→IPresentationQueue
         Locomoção (3) ◄── GetTurnLimit / HasMobility
etapa 4  Ataque (12) ◄── janelas golpe
etapa 5  Dano (15) ◄── IsInvulnerable (intervalo); Impacto (18) ◄── GetSuperArmorLevel
         15/16/18 ── IForcedRequestSink.RequestForced ──► forcedNext[slot] (maior prioridade)
etapa 6b canal CombatStateChanged ─► HUD, Debug, Chefes
```

### Key Interfaces

```csharp
// Realm.Foundation.Abstractions (sem engine)
public interface ISpawnResultSink {
    /// Chamado quando a fila é aplicada. ActorId.None se recusado (max_atores).
    void OnSpawnResolved(SpawnTicket ticket, ActorId actor);
}
/// SpawnRequest, SpawnTicket e ActorKind ficam em Abstractions; DefHandle e ActorId em Realm.Shared.
public interface IActorRegistry {
    /// Slots vivos em ordem crescente; refeito só quando a fila é aplicada (entre passos).
    ReadOnlySpan<int> ActiveSlots { get; }
    bool IsAlive(ActorId actor);          // slot ocupado e geração igual
    ActorKind GetKind(ActorId actor);     // Environment, Player, Enemy, Boss
    ActorId FromSlot(int slot);
    /// Enfileira; o ActorId é atribuído quando a fila é aplicada (resultado pelo callback do spawner).
    SpawnTicket RequestSpawn(in SpawnRequest request);   // request inclui o ISpawnResultSink
    void RequestRelease(ActorId actor);
}
/// Implementado por cada sistema com estado por ator; chamado na ordem dos dados.
public interface IActorLifecycleParticipant {
    void OnSpawned(ActorId actor, ActorKind kind, DefHandle archetype);
    void OnReleased(ActorId actor);
}

/// Leitura do Frame data, sem efeito colateral (TD B4: igual para jogador e IA).
public interface IActionArbiter {
    CombatState GetState(ActorId actor);
    ActionId GetCurrentAction(ActorId actor);
    int GetReferenceFrame(ActorId actor);
    bool IsWindowActive(ActorId actor, WindowKind kind);
    bool IsInvulnerable(ActorId actor);                 // intervalo (prev, cur]
    int GetSuperArmorLevel(ActorId actor);              // intervalo (prev, cur]; 0 se nenhuma
    float GetTurnLimit(ActorId actor);                  // °/s de ação; 0 fora da janela giro
    bool HasMobility(ActorId actor);
    float GetMobilitySpeed(ActorId actor);              // emenda 2026-12-25, decisão 20
    ActionPhase GetPhase(ActorId actor);                // emenda 2026-12-25, decisão 23
    bool WouldAccept(ActorId actor, in ActionRequest request);
    int FramesUntilWindowAccepting(ActorId actor, in ActionRequest request);   // -1 se nunca
}
// Emenda de 2026-12-25, revisão independente C13: os tipos que a assinatura acima usa moram em
// Realm.Foundation.Abstractions, junto do IActionArbiter: CombatState, WindowKind, ActionRequest,
// ActionCategory e RequestSource. Abstractions não pode referenciar Realm.Core.FrameData (o 5 referencia
// Abstractions, e a volta seria referência circular, que a Unity recusa). As declarações de ActionRequest
// abaixo valem com essa colocação; o 5 só as usa. ForcedRequest, ForcedKind e CombatStateChanged ficam no 5.

// Realm.Core.FrameData (sem engine)
public interface IActionRequestSink {                    // Input (1), IA (20)
    void Request(ActorId actor, in ActionRequest request);   // voluntário → buffer
}
public interface IForcedRequestSink {                    // 15, 16, 18 (matriz)
    void RequestForced(ActorId actor, in ForcedRequest request);  // vale no próximo passo
}
public readonly struct ActionRequest { public readonly ActionCategory Category; public readonly ActionId Specific; public readonly RequestSource Source; }
public readonly struct ForcedRequest { public readonly ForcedKind Kind; public readonly ActionId Action; public readonly int ImpactLevel; }
public struct CombatStateChanged { public ActorId Actor; public CombatState From, To; public ActionId Action; }
```

### Implementation Guidelines
1. Toda etapa que itera atores **deve** usar `IActorRegistry.ActiveSlots`, em ordem crescente de slot.
2. Nascimentos e liberações **nunca devem** ser aplicados durante uma etapa; só entram pela fila do registro.
3. Slot 0 **deve** ser o ambiente e slot 1 o jogador. Nenhum sistema **deve** depender de outro número de slot.
4. A ordem de nascimento **deve** vir da lista da definição da arena, nunca da hierarquia da cena.
5. O 5 **deve** ser o único escritor de `combatState`. Os demais leem por `IActionArbiter` ou pelo canal `CombatStateChanged`.
6. A idade do buffer **deve** ser inteira, contar em quadros de ação e envelhecer depois do `Tick`. Usar `Time` ou o passo real é proibido.
12. O 5 **deve** chamar `PlayAction` da ação forçada antes de gravar Morto ou PosturaQuebrada.
13. `ReadOnlySpan<int> ActiveSlots` **nunca deve** ser guardado nem usado fora da iteração corrente: o array é reescrito quando a fila é aplicada.
7. Forçados **devem** valer só no passo seguinte ao pedido (buffer duplo `forcedNext`/`forcedNow`).
8. Defesa e invencibilidade **devem** ser avaliadas pelo intervalo `(prevFrame, curFrame]`.
9. As consultas de `IActionArbiter` **nunca devem** mudar estado.
10. A super armor **deve** ser decidida pelo 18 antes de pedir a reação. O 5 não reavalia níveis de impacto.
11. Zero alocação: estado em arrays por slot, fichas imutáveis pré-montadas, nada de LINQ ou closures no passo.

## Alternatives Considered

### Alternative 1: `ActorId` como contador global crescente, sem reutilizar slots
- **Description**: Cada nascimento recebe o próximo inteiro, e os sistemas usam `Dictionary<ActorId, T>`.
- **Pros**: Identidade nunca reaproveitada, sem precisar de geração.
- **Cons**: Os sistemas não podem indexar arrays e precisam de dicionário, com custo de hash e risco de alocação ao crescer. A iteração exige ordenar as chaves a cada passo.
- **Rejection Reason**: Quebra a leitura O(1) do ADR-008 e o "zero alocação". Slot com geração dá a mesma segurança contra ID velho.

### Alternative 2: Ordem de atores pela hierarquia da cena ou por `GetInstanceID`
- **Description**: Iterar na ordem dos objetos na cena.
- **Pros**: Nada a construir.
- **Cons**: A ordem muda ao editar a cena, entre máquinas e entre Editor e build. O `InstanceID` também está sendo trocado por `EntityId` na linha 6.x.
- **Rejection Reason**: Mata o determinismo do ADR-001.

### Alternative 3: Buffer de pedidos no Input (1)
- **Description**: O Input segura o aperto até a janela abrir.
- **Pros**: Fica perto da origem.
- **Cons**: A IA precisaria de um buffer próprio, e o GDD 5 decidiu que o buffer é genérico por ator (tensão 1). Duas implementações divergiriam.
- **Rejection Reason**: Contradiz o GDD 5 e o TD B4.

### Alternative 4: Super armor reavaliada pelo 5
- **Description**: O 18 sempre pede a reação, e o 5 compara o nível do impacto com a janela.
- **Pros**: O 5 vira dono completo da decisão.
- **Cons**: A tabela de níveis é do 18, e o tranco aditivo também. O 5 precisaria conhecer as duas coisas.
- **Rejection Reason**: Duplicaria a regra do 18. O 5 só responde ao nível, que é dado da janela.

### Alternative 5: Forçados aplicados no mesmo passo em que chegam
- **Description**: Reagir já na etapa 5.
- **Pros**: Um passo a menos de latência.
- **Cons**: A ordem dos atores passaria a decidir quem reage primeiro numa troca, o que o GDD 5 proíbe (regra 15.6).
- **Rejection Reason**: Contradiz o GDD.

## Consequences

### Positive
- Uma única identidade e uma única ordem para todos os sistemas. ADR-001, ADR-002, ADR-003 e ADR-008 passam a ter uma fonte concreta.
- A IA e o jogador usam o mesmo buffer e as mesmas consultas, com regras idênticas.
- A arbitragem é testável em Edit Mode sem cena: pedidos gravados entram, ordens de `PlayAction` saem.
- Nascimentos e mortes no meio da luta não corrompem lotes nem ordens.

### Negative
- A latência de um forçado é de um passo (16,7 ms), pela regra do GDD.
- A fila entre passos atrasa o nascimento até o próximo passo (ou `LateUpdate`). O `ArenaSpawner` precisa tratar o prefab como inativo até receber o `ActorId`.
- Um teto `max_atores` por arena. Passar dele recusa o nascimento, com diagnóstico.
- Os slots são reaproveitados. Quem guardar um `ActorId` precisa checar `IsAlive`, que compara a geração.

## Risks
- **Um sistema guarda o slot (`int`) em vez do `ActorId`** e lê um ator novo no mesmo slot. Mitigação: as APIs recebem `ActorId`, nunca `int`. Fora do registro, só `ActiveSlots` expõe slots crus. Em desenvolvimento, uma geração divergente dispara assert.
- **`FramesUntilWindowAccepting` caro com fichas grandes.** Mitigação: janelas ordenadas por início, busca binária. A IA consulta a 10 Hz escalonada (ADR-011).
- **Participante fora da ordem dos dados** (uma ficha criada depois do 5 consultá-la). Mitigação: ordem nos dados validada no Editor, mais um teste de nascimento que verifica a ficha antes da primeira consulta.
- **Quadro pulado em velocidade 1,25×.** Mitigação: avaliação por intervalo nas janelas de defesa (item 5). Os eventos de quadro do 4 já usam intervalo (ADR-002).

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| frame-data-e-arbitragem.md | Regras 5–8, F2: buffer de um pedido por ator com validade em tempo de ação, aceitação por janelas, prioridade Morte > Quebra > Reação > voluntário (TR-framedata-004) | Arrays por slot, `ageFrames` pelo avanço do `quadro_ref`, algoritmo da etapa 2, `forcedNext` com maior prioridade |
| frame-data-e-arbitragem.md | Regra 15.6: forçados no passo seguinte | Buffer duplo `forcedNext`/`forcedNow` |
| frame-data-e-arbitragem.md | Regra 14: consultas de estado, janelas, "seria aceito?" e "quantos quadros faltam?" | `IActionArbiter` sem efeito colateral |
| frame-data-e-arbitragem.md | Regras 9 e 10: invencibilidade e super armor | `IsInvulnerable` por intervalo, `GetSuperArmorLevel` consultado pelo 18 |
| frame-data-e-arbitragem.md | Regras 11 e 12: giro e mobilidade | `GetTurnLimit`, `HasMobility` consultados pela Locomoção na etapa 3 |
| frame-data-e-arbitragem.md | Regra 13: sinais com fim igual ao da janela | Pedido na `IPresentationQueue` ao cruzar o início da janela `sinal` |
| frame-data-e-arbitragem.md | Regra 1 e TD B4: genérico por ator | Mesmos arrays, regras e consultas para jogador, inimigo e chefe |
| frame-data-e-arbitragem.md | Edge Cases: substituição no buffer, hit-stop, pedido em Quebrado ou Morto, troca de golpes, queda de quadros, cancelamento no último quadro | Itens 3–5 |
| dano-e-pipeline-de-acerto.md (via ADR-001) | IDs estáveis do registro de atores; atacante 0 do ambiente; ordem por ator | Slot 0 do ambiente; `ActiveSlots` crescente |
| atributos-modificadores-e-recursos.md (via ADR-008) | Ficha criada ao nascer, mantida até liberar | Participante de ciclo de vida do 58 |

## Performance Implications
- **CPU**: Etapa 2 linear em atores, O(janelas de cancelamento ativas) por ator; alvo ≤ 0,15 ms com 20 atores. Consultas O(1), exceto `FramesUntilWindowAccepting`, que é O(log janelas).
- **Memory**: Arrays por slot (cerca de 100 bytes por ator) e fichas imutáveis pré-montadas (cerca de 1 KB por ação, com ~60 ações no MVP).
- **Load Time**: Cópia e resolução das fichas na montagem do catálogo.
- **Network**: Não se aplica.

## Migration Plan
Não há código. Junto com este ADR:
- a arquitetura-mestre troca o `IActionArbiter` provisório por estas interfaces, acrescenta o registro de atores à Foundation e o canal `CombatStateChanged`;
- o ADR-007 ganha `Realm.Foundation.Actors` e os contratos novos em Abstractions;
- o registro de arquitetura ganha `combat_state` e `actor_identity`.

## Validation Criteria
- Os AC do GDD 5 passam em Edit Mode com fichas de teste, entre eles: buffer de 10 quadros (F2), substituição, hit-stop congelando a idade, prioridade dos forçados e troca de golpes.
- Teste de reprodutibilidade (verificação 3).
- Um nascimento e uma morte no meio de um passo gravado não alteram a ordem de `PlayAction` dos demais atores, e o slot liberado só é reaproveitado no passo seguinte, com geração nova.
- Uma esquiva com invencibilidade [2, 2] a 1,25× nunca perde o quadro 2 (intervalo).
- `IsAlive` com um `ActorId` velho devolve `false`.
- Etapa 2 com 20 atores em ≤ 0,15 ms num player de desenvolvimento.

## Related
- ADR-001 (lote ordenado e atacante 0; o retrofit cita este registro)
- ADR-002 (`IActionClock`, `PlayAction`, `IFrameEventSink`)
- ADR-003 (etapas; a fila do registro roda antes da etapa 1)
- ADR-005 (alvo travado no instantâneo de entrada)
- ADR-006 (sinais pela `IPresentationQueue`; fim lido do `IActionClock`)
- ADR-007 (Abstractions, Authoring, matriz)
- ADR-008 (`ActorId`, fichas, eventos de passo)
- ADR-010 (cápsulas e camadas por ator), ADR-011 (IA)
- `design/gdd/frame-data-e-arbitragem.md`
