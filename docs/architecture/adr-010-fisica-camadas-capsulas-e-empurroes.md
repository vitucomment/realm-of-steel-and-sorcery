# ADR-010: Física: camadas de colisão, cápsulas de atores, empurrões e detecção de golpes

## Status
Accepted

## Date
2026-12-24

## Last Verified
2026-12-25 (lote pós-stories). Verificação anterior: 2026-12-24

## Decision Makers
Igris (Claude Code), por delegação de Victor (modo autônomo, 2026-12-24). Revisão: unity-specialist e technical-director (TD-ADR).

Vereditos: unity-specialist APROVADO COM NOTAS (N1–N9, aplicadas). TD-ADR CONCERNS (11 itens, aplicados; nenhum mudou a decisão, todos eram emendas de texto e de especificação).

## Summary
A Locomoção (3), a Câmera (2), o Ataque (12) e a interação precisam de uma matriz de camadas comum, de cápsulas de ator, de uma regra de colisão entre atores e de empurrões com decaimento. Esta decisão adota cinco regras:
- `CharacterController` clássico por ator, colidindo só com o cenário;
- bloqueio e separação entre atores calculados em C# no plano XZ, em ordem de slot;
- empurrões integrados analiticamente pela Locomoção;
- uma matriz mínima de camadas;
- detecção de golpes fora do PhysX, por cápsulas matemáticas posicionadas pela trilha de combate (ADR-002).

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS) |
| **Domain** | Physics |
| **Layer** | Core |
| **Knowledge Risk** | MEDIUM. PhysX e `CharacterController` existem desde antes do corte, mas a referência local de física foi escrita para 6.3 e não foi reverificada no 6.7. O 6.7 traz um Character Controller como pacote do núcleo do Entities, que **não** é usado aqui. |
| **References Consulted** | `docs/engine-reference/unity/modules/physics.md` (6.3), `breaking-changes.md` (Physics: iterações padrão do solver; 6.6 → 6.7), `VERSION.md`, `docs/registry/architecture.yaml`, ADR-002 (`ICombatSkeleton`), ADR-003 (`SimulationMode.Script`, `SyncTransforms` na 3b, raiz × filho visual), ADR-005 (máscara de oclusores estáticos), ADR-009 (ordem de slot), GDD 3 (regras 1, 10–13, F5), GDD 12 (regras 8 e 10, AC de desempenho) |
| **Post-Cutoff APIs Used** | Nenhuma API nova. Comportamento a confirmar no 6.7: `CharacterController.Move` fora do `FixedUpdate`, com `Physics.simulationMode = Script`; respeito à matriz de camadas pelo `CharacterController`; `minMoveDistance = 0`. |
| **Verification Required** | (1) No spike, com `SimulationMode.Script` e sem `Physics.Simulate`, `CharacterController.Move` colide com uma parede da camada 6, e dois CCs na camada 8 se atravessam (matriz respeitada também entre controladores). (2) `minMoveDistance = 0` aplica deslocamentos de 0,1 mm, sem perder root motion lento. (3) Custo da etapa 3 de locomoção com 20 atores ≤ 0,5 ms **por passo** em player de desenvolvimento. (4) `QueriesHitTriggers = false` e `QueriesHitBackfaces = false` valem para os casts da câmera e da interação. (5) `Teleport` (desligar CC, escrever posição, religar) seguido de `Move` no mesmo passo parte da posição nova. (6) A janela Project Settings > Physics mostra o backend PhysX. |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-002, ADR-003, ADR-005, ADR-007, ADR-009 (todos Accepted em 2026-12-25; aceitar juntos) |
| **Amends** | **Arquitetura-mestre**: a linha do Ataque (12) deixa de usar `Physics.OverlapCapsuleNonAlloc`/`CapsuleCast`, e a detecção passa a ser matemática. **GDD 3**: fecha a pergunta em aberto "Character Controller do Entities × clássico" em favor do clássico, e anota a leitura da regra 11 (item 2). **ADR-007**: `Float3` (struct de três floats com operações próprias) entra na lista de tipos de `Realm.Shared`, ao lado de `PhysicsLayers` e `CapsuleShape`. **ADR-003**: a regra "sincronização só na 3b" ganha uma exceção, o `Teleport` por controlador (item 2). |
| **Enables** | Épico de Ataque (varredura matemática), ADR-011 (navegação e evitação da IA usam as mesmas cápsulas lógicas), ADR-014 (camada de interação) |
| **Blocks** | Épicos de Locomoção (3), Ataque (12), Câmera (2, colisão) e Impacto (18, empurrões) |
| **Ordering Note** | A matriz de camadas é configurada no `TagManager`/`DynamicsManager` do projeto no primeiro sprint, junto com o esqueleto do ADR-007. |
| **Amended By** | *(Emenda de 2026-12-25, revisão independente C10)* Acompanha a emenda C5 do ADR-002 (Locomoção dona do yaw da raiz): §2 ganha o caminho de escrita do yaw por passo, sem `Teleport`; §6 (etapa 3) ganha a ordem giro → rotação do delta → `Move`; `ILocomotionReader` ganha `GetSimulationYaw`, para o Ataque (12) compor a pose atual com a raiz atual (§5). Nenhuma decisão muda. *(Emenda de 2026-12-25, aceite do ADR-016)* ADR-016 (pipeline de renderização): no §1, o flag `Static` do cenário passa a ser só *Contribute GI* (bake do Adaptive Probe Volume); *Batching Static* não é usado (Static Batching desligado, ADR-016 §10). Nada muda na física. |

## Context

### Problem Statement
O GDD 3 pede uma cápsula cinemática por ator (`CharacterController`), com as seguintes regras:
- atores que **não se empurram**, só se bloqueiam, com separação suave proporcional à massa;
- empurrões externos com decaimento exponencial em qualquer regime (F5);
- degraus, rampas, gravidade e retorno ao chão fora da área jogável.

O GDD 12 pede hitboxes varridas do passo anterior ao atual contra hurtboxes nos ossos, um acerto por alvo por golpe e custo ≤ 0,5 ms com 10 hitboxes e 20 hurtboxes. O ADR-005 usa uma máscara de oclusores só estáticos. O ADR-001 avisa que a reprodutibilidade da física entre máquinas fica fora da garantia de ordem. O baseline marca TR-locomocao-003 e TR-locomocao-004 como lacunas.

Duas restrições dos ADRs anteriores mudam a resposta habitual:
- A simulação nunca lê o que foi desenhado (ADR-003). Hurtboxes presas aos ossos renderizados ficariam fora do passo.
- A física roda em `SimulationMode.Script`, só com `SyncTransforms` na 3b. Não há `Physics.Simulate` nem rigidbody no MVP.

### Constraints
- Passo fixo, ordem de slot (ADR-009), zero alocação, determinismo dentro do mesmo backend.
- Arena plana e fechada no MVP, sem pulo nem queda (GDD 3, tensão 4).
- Até 20 atores; orçamento de locomoção a definir aqui; varredura de golpes ≤ 0,5 ms (GDD 12).
- Hit-stop congela movimento e empurrão pelo tempo local do ator (GDD 3, regra 15).

### Requirements
- Matriz de camadas para cenário, atores, câmera e interação (TR-locomocao-003).
- Bloqueio e separação suave entre atores, com massa.
- Empurrão com F5 analítica, pausando no hit-stop (TR-locomocao-004).
- Detecção de golpes determinística, sem depender da ordem do PhysX nem da pose renderizada.

## Decision

### 1. Camadas e configuração da física
| Índice | Camada | O que contém | Colide com (matriz) | Quem consulta |
|---|---|---|---|---|
| 6 | `Environment` | Chão, paredes, colunas estáticas | `ActorBody` | Câmera (oclusão e colisão), Locomoção (`CharacterController`), IA (linha de visão) |
| 7 | `EnvironmentNoCamera` | Cenário estático que bloqueia atores mas não a câmera (grades finas, vegetação baixa) | `ActorBody` | Locomoção, IA |
| 8 | `ActorBody` | `CharacterController` de cada ator, na raiz de simulação | `Environment`, `EnvironmentNoCamera`; **nunca** `ActorBody` | Ninguém consulta por física (atores entre si são matemáticos) |
| 9 | `Interactable` | Colliders **não-trigger** só de consulta: drops, alavancas, portas (a camada não colide com nada, então um collider sólido é inofensivo, e trigger não apareceria nas consultas) | Nada | Interação (ADR-014), por `OverlapSphereNonAlloc` |
| 10 | `Hazard` (VS) | Volumes de dano de ambiente, também não-trigger | Nada | Reservado |

- Todas as outras combinações ficam desligadas na matriz (`DynamicsManager`). **Hoje a matriz do projeto vem toda ligada**: ela é zerada e só 6↔8 e 7↔8 são religados, pela janela Project Settings > Physics ou por script de Editor (`Physics.IgnoreLayerCollision` e gravação dos assets). O YAML do `DynamicsManager` não é editado à mão. A camada `Default` não é usada por objeto de jogo.
- **Constantes.** `PhysicsLayers` (const int, em `Realm.Shared`) espelha os índices. As máscaras (`LayerMask`) são montadas em `Realm.Core.Locomotion` e na Câmera.
- **Validador de Editor** (bloqueia o build):
  - nomes do `TagManager` iguais às constantes;
  - `Physics.GetIgnoreLayerCollision` conferido para todos os pares 0–31, incluindo `Default` × tudo;
  - nenhum collider de cena em `Default`;
  - nenhum `isTrigger = true` nas camadas 9 e 10;
  - escala uniforme 1 na raiz de simulação de todo ator.
- **Configuração global.**
  - `Physics.simulationMode = Script` (ADR-003);
  - `Physics.autoSyncTransforms = false`;
  - `Physics.queriesHitTriggers = false`;
  - `Physics.queriesHitBackfaces = false`.

  Esses valores ficam **gravados no `DynamicsManager`**, e não só aplicados no boot, para que o Editor e os testes de Edit Mode vejam o mesmo estado. Toda consulta passa máscara explícita e `QueryTriggerInteraction.Ignore`, e só usa variantes NonAlloc com buffers pré-alocados.
- O cenário é estático no sentido da física: sem Rigidbody. O flag `Static` é marcado por causa da renderização e não afeta a física. *(Emenda de 2026-12-25, aceite do ADR-016)* Do flag `Static`, só *Contribute GI* é marcado (o cenário entra no bake do Adaptive Probe Volume); *Batching Static* não é usado, porque o Static Batching fica desligado (ADR-016 §10). Oclusores móveis ficam fora no MVP (ADR-005).

### 2. Cápsula de ator: `CharacterController` clássico
- Cada ator tem um `CharacterController` na **raiz de simulação** (ADR-003), camada `ActorBody`. Raio, altura, `stepOffset` (`altura_degrau`) e `slopeLimit` (`inclinacao_max`) vêm de `locomocao.<arquetipo>`. Os demais parâmetros:
  - `skinWidth = 0,1 × raio`;
  - `minMoveDistance = 0`, para que o root motion lento nunca seja descartado;
  - `enableOverlapRecovery = true`, para desencostar do cenário.
- A Locomoção chama `Move` **só dentro da etapa 3**, em ordem de slot, uma vez por ator por passo, com o deslocamento total do passo: root motion + mobilidade + empurrão + gravidade, depois do recorte contra atores (item 3). Fora do `Tick`, ninguém escreve a raiz (ADR-003).
- **Gravidade e chão.** A gravidade é aplicada pela própria Locomoção, no `Move` (`gravidade` dos dados). O chão é lido de `CollisionFlags.Below` **do `Move` principal**, guardado por slot. O `Move` curto da separação é horizontal e nunca altera esse estado. A velocidade vertical acumulada zera quando há chão. Não há pulo no MVP.
- **Paredes e regra 11 do GDD 3.** O `Move` desliza ao longo da parede por natureza. A regra 11 ("o ator para naquela direção; não há deslize lateral automático") é lida como: o ator para na direção da normal e mantém a componente tangencial do deslocamento que **ele mesmo pediu**. Não há impulso lateral extra, nem desvio automático em quinas. A mesma leitura vale entre atores (item 3). O GDD 3 recebe essa anotação.
- **Escrita da raiz fora do `Move`: só por `Teleport`.** `ILocomotionTeleport.Teleport(actor, position, yaw)` é o único caminho:
  - usado no retorno fora da área, no nascimento e na reutilização do pool (ADR-009);
  - chamado só dentro da etapa 3 ou entre passos, quando o registro aplica a fila;
  - faz `cc.enabled = false; transform.SetPositionAndRotation(...); cc.enabled = true;`, o que sincroniza só aquele controlador. É a única exceção à regra "sincronização só na 3b" do ADR-003, e não chama `Physics.SyncTransforms` global;
  - zera o empurrão e a velocidade vertical, e o ator teletransportado pula a separação naquele passo;
  - grava a raiz "anterior" igual à nova, para que a varredura de golpes não trace uma cápsula ao longo do teletransporte (item 5).

  Escrever `transform.position` da raiz por outro caminho é proibido.
- **Yaw da raiz por passo** *(Emenda de 2026-12-25, revisão independente C10)*. A Locomoção é a dona do yaw da raiz (ADR-002, emenda C5). Ela o escreve na etapa 3, por ator, **antes** do `Move`: `transform.rotation = Quaternion.Euler(0, yaw_novo, 0)` na raiz de simulação. Só o eixo Y muda, e a cápsula vertical do `CharacterController` não muda de forma, então não há contato a recalcular. Essa escrita **não** é um `Teleport`: não zera empurrão nem velocidade vertical, não pula a separação e não iguala a raiz anterior à nova. A raiz anterior (posição e yaw) é guardada antes do giro (§6). Fora da etapa 3, o yaw só muda por `Teleport`.
- **Fora da área jogável** (GDD 3, regra 13). A arena declara um polígono jogável nos dados. Se a raiz sai dele ou cai abaixo de `y_min`, a Locomoção devolve o ator ao último ponto com chão por `Teleport`, e o `IDiagnosticSink` registra o erro.
- **Não usar `CharacterController.velocity` nem `OnControllerColliderHit`.** A propriedade é calculada com o tempo da engine, não com o passo próprio, e o callback dispara dentro do `Move` com um objeto por contato. A velocidade vem do estado da Locomoção.
- **Por que não o Character Controller do Entities** (pacote do núcleo no 6.7): o projeto não usa ECS. O pacote traria Entities, Burst e o modelo de mundo de entidades para resolver um problema que o componente clássico resolve. Também quebraria o padrão de raiz de simulação com GameObject dos ADRs 002 a 005. Isso fecha a pergunta em aberto do GDD 3.

### 3. Atores entre si: matemática no plano XZ
`ActorBody × ActorBody` fica desligado na matriz. Atores não se veem pelo PhysX, e a regra "nenhum empurra o outro" é imposta pela Locomoção:
- **Recorte antes do `Move`, com divisão do vão.** Para cada ator em ordem de slot, o deslocamento horizontal pedido é recortado contra os círculos (raio da cápsula) dos outros atores, nas posições do **início do passo**. Usar o início do passo para todos torna o resultado independente da ordem de slot.
  - **Divisão do vão.** Se o par se aproxima, cada um só pode consumir a sua parte do vão livre `g = distância − (r_a + r_b)`, proporcional ao avanço que pediu na direção do outro: `parte_a = g × avanço_a / (avanço_a + avanço_b)`. Quando só um avança, ele recebe o vão inteiro. Sem essa divisão, dois atores correndo um contra o outro consumiriam o vão duas vezes (raios de 0,4, distância de 1,0, 0,1 m por passo cada um → 0,2 m de sobreposição), e a separação levaria cerca de 12 passos para desfazer.
  - **Componente tangencial.** O ator para na direção do outro e mantém a componente tangencial (leitura da regra 11, item 2).
  - A animação continua (GDD 4, regra 9). Atores mortos à espera de liberação deixam de bloquear.
- **Separação depois de todos os `Move`, para o que sobrar.** Ela trata a sobreposição que o recorte não evita: nascimento sobreposto, root motion simultâneo de vários atores e cantos com parede (regra 12 do GDD 3). Os pares sobrepostos (O(n²): com 20 atores, 190 pares) são afastados ao longo da linha entre os centros. A velocidade total é limitada por `vel_separacao` e dividida pela razão de `massa_separacao`. O afastamento é aplicado com um segundo `Move` curto por ator, em ordem de slot, para que nenhum ator entre no cenário ao ser separado.
- **Por que não o PhysX entre cápsulas.** Um `CharacterController` não empurra outro e não se separa sozinho de outro. O resultado dependeria da ordem dos `Move`, e não existe massa. A versão matemática é determinística, barata e segue a regra 12 do GDD 3 ao pé da letra.

### 4. Empurrões
- O Impacto (18) chama `IPushSink.ApplyPush(actor, Vector3 v0)`, uma seta para baixo, de Feature para Core. Um empurrão novo **substitui** o anterior (regra 10).
- A Locomoção guarda, por slot, a velocidade corrente do empurrão `v`. A cada passo, com `dt_local = (1/60) × EffectiveSpeed` do `IActionClock` do ator (o tempo local do GDD 3, regra 15):
  - deslocamento do passo `= v × tau × (1 − exp(−dt_local / tau))` (integral exata da F5 no passo);
  - depois, `v ← v × exp(−dt_local / tau)`.

  Com `dt_local = 0` (hit-stop, pausa), os dois termos ficam parados, sem código especial. O resultado é o mesmo a 30 e a 60 Hz.
- O empurrão é zerado quando `|v| < 0,01 m/s`.

### 5. Detecção de golpes fora do PhysX
- **Hurtboxes e hitboxes são cápsulas matemáticas** (dois centros e um raio), definidas nos dados por osso de combate: hurtboxes na definição do arquétipo, hitboxes na definição da arma ou do golpe (GDD 12). Elas **não** são colliders.
- **Posição.** Na etapa 4, a partir de `ICombatSkeleton` (ADR-002), que é a pose lógica da trilha pré-assada no tempo de ação do passo, composta com a raiz de simulação do ator **depois** do `Move` da etapa 3: `mundo = posRaiz + rotRaiz × local` (raiz com escala 1, conferida pelo validador). Nunca vêm dos ossos renderizados.
- **Pose anterior com a raiz anterior.** A pose do passo anterior (`GetBonePrevious`) é composta com a raiz pós-`Move` **do passo anterior**, não com a atual; do contrário, um atacante que avança por root motion varreria errado. A Locomoção guarda por slot a raiz pós-`Move` do passo anterior (posição e yaw) e a expõe em `ILocomotionReader.GetPreviousSimulationPose`. O `Teleport` iguala as duas (item 2).
- **Varredura (regra 9 e F2 do GDD 12).** A cada passo com janela `golpe` ativa:
  - Hitboxes que já estavam ativas no passo anterior varrem da pose do passo anterior para a atual.
  - Hitboxes que acabaram de ligar testam só a pose atual, e o intervalo de janela da primeira avaliação é `(anterior, atual]` (regra 15 do GDD 5).
  - O número de subpassos é a F2 do GDD 12, literal: `n_sub = clamp(ceil(max_d / (raio_hitbox × fator_sub)), 1, n_sub_max)`, com `fator_sub` e `n_sub_max` vindos dos dados (`ataque.varredura`).
  - O teste por subpasso é a distância entre segmentos, comparada com a soma dos raios.
- **O limite de subpassos limita o risco, não o elimina.** Com `n_sub_max` existe espaço vazio entre subamostras. A validação de dados (ADR-004) exige, para todo golpe do catálogo, `max_d por passo ≤ n_sub_max × raio_hitbox × fator_sub`, medido na trilha pré-assada a 1,25×, e recusa no build o golpe que violar. Em desenvolvimento, o `IDiagnosticSink` registra quando o limite corta `n_sub`.
- **Filtro e ordem.** Facção e "um acerto por alvo por `golpe_id`" são regras do Ataque. A ordem de geração dos pacotes (atacante por slot, janela pela ordem na ficha, alvo por slot) é a do ADR-001, e não depende de nenhuma estrutura da engine.
- **Custo.** 10 hitboxes × 20 alvos × cerca de 6 hurtboxes × até 8 subpassos dá menos de 10.000 testes de segmento, com descarte prévio por esfera envolvente do alvo. A meta é ≤ 0,5 ms **por passo** (GDD 12, AC de desempenho).
- **Consequência.** O Ataque (12) pode ser um módulo sem engine se receber poses como tipos de `Realm.Shared`. Isso fica para o épico do Ataque decidir. A **ordem** dos contatos deixa de depender do PhysX. As posições das raízes continuam vindo do `CharacterController` (etapa 3), então a reprodutibilidade entre máquinas segue fora da garantia (ADR-001).
- **Golpe contra o cenário** (arma batendo na parede) não existe no MVP. Se entrar, será uma consulta NonAlloc à camada `Environment` com máscara explícita, decidida no épico.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`. (22) A facção vem de `IFactionQuery` (Abstractions, implementado pelo registro de atores, ADR-009). O filtro principal é do Ataque (12), que não gera o pacote; o Dano (15) mantém o descarte da regra 4 do GDD 15 como defesa em profundidade, com diagnóstico.

### 6. Etapas onde cada coisa acontece
| Etapa (ADR-003) | O que roda |
|---|---|
| 3 | Para cada slot: guardar raiz anterior (posição e yaw) → giro e rotação do delta de root motion pela frente nova (ADR-002, emenda C5; emenda de 2026-12-25, revisão independente C10) → deslocamento = root motion + mobilidade + empurrão + gravidade → recorte contra atores (posições do início do passo, divisão do vão) → `CharacterController.Move` (grava chão). Depois de todos: separação suave → `Move` curto. `Teleport` de retorno, se houver. |
| 3b | `Physics.SyncTransforms()`: consultas de interação e de IA veem as raízes do passo. |
| 4 | Hurtboxes e hitboxes matemáticas a partir de `ICombatSkeleton` (pose atual ∘ raiz atual; pose anterior ∘ raiz anterior); varredura pela F2; pacotes ao 15. |
| LateUpdate | A câmera faz casts NonAlloc só contra `Environment` (ADR-005). |

### Architecture Diagram

```
                PhysX (SimulationMode.Script, sem Simulate)
  Environment(6) ──colide── ActorBody(8: CharacterController na raiz de simulação)
  EnvironmentNoCamera(7) ──colide── ActorBody(8)
  Interactable(9): só consulta (OverlapSphereNonAlloc)     Câmera: casts só em Environment(6)

                C# puro, ordem de slot (ADR-009)
  etapa 3: Δ = root + mobilidade + empurrão(F5) + gravidade
           → recorte XZ contra círculos dos outros atores (início do passo, vão dividido)
           → CC.Move (chão)   → separação O(n²) por massa → CC.Move curto
  etapa 4: ICombatSkeleton(t_acao) ∘ raiz atual; pose anterior ∘ raiz anterior
           → varredura subamostrada (F2, n_sub ≤ n_sub_max) → pacotes (ordem do ADR-001)
```

### Key Interfaces

```csharp
// Realm.Shared
public static class PhysicsLayers {          // espelho do TagManager, conferido no Editor
    public const int Environment = 6, EnvironmentNoCamera = 7, ActorBody = 8, Interactable = 9, Hazard = 10;
}
/// Vetor de três floats com operações próprias (emenda ao ADR-007). Sem engine.
public readonly struct Float3 { public readonly float X, Y, Z; }
/// Cápsula matemática em espaço de mundo (dois centros e raio). Sem engine.
public readonly struct CapsuleShape { public readonly Float3 A, B; public readonly float Radius; }
/// Hurtbox resolvida no passo: forma, osso de combate e o que o pacote da regra 10 do GDD 12 precisa.
public readonly struct HurtboxShape {
    public readonly CapsuleShape Shape; public readonly CombatBoneId Bone;
    public readonly bool WeakPoint; public readonly DefHandle Material;   // material de superfície (catálogo, ADR-004)
}

// Realm.Core.Locomotion (com engine)
/// Empurrão externo (GDD 3, regra 10). Substitui o anterior. Decai pela F5 no tempo local do ator.
public interface IPushSink { void ApplyPush(ActorId actor, Vector3 initialVelocity); }
/// Leitura da Locomoção para Animação (mistura), IA e Debug.
public interface ILocomotionReader {
    Vector3 GetSimulationPosition(ActorId actor);    // raiz de simulação, pós-etapa 3
    float GetSimulationYaw(ActorId actor);           // yaw da raiz, graus, pós-etapa 3 (emenda de 2026-12-25, revisão independente C10)
    void GetPreviousSimulationPose(ActorId actor, out Vector3 position, out float yaw); // raiz pós-Move do passo anterior
    Vector3 GetLocalVelocity(ActorId actor);         // do estado da Locomoção, nunca de CharacterController.velocity
    bool IsGrounded(ActorId actor);                  // flags do Move principal
}
/// Único caminho de escrita da raiz fora do Move (retorno, nascimento, pool). Etapa 3 ou entre passos.
public interface ILocomotionTeleport { void Teleport(ActorId actor, Vector3 position, float yaw); }

// Realm.Feature.Attack (detecção; a forma final é do épico do Ataque)
public interface ICombatShapeQuery {
    /// Hurtboxes do ator no passo corrente (pose lógica ∘ raiz). Escreve em destination.
    int GetHurtboxes(ActorId actor, Span<HurtboxShape> destination);
}
```

### Implementation Guidelines
1. Todo objeto de jogo com collider **deve** estar numa das camadas da tabela. Usar `Default` é proibido.
2. `ActorBody × ActorBody` **deve** ficar desligado na matriz. Bloqueio e separação entre atores **devem** ser matemáticos, em ordem de slot.
3. `CharacterController.Move` **deve** ser chamado só na etapa 3: uma vez por ator, mais o `Move` curto da separação.
4. `minMoveDistance` **deve** ser 0.
5. Toda consulta de física **deve** ser NonAlloc, com máscara explícita e `QueryTriggerInteraction.Ignore`.
6. Hitboxes e hurtboxes **nunca devem** ser colliders nem ler ossos renderizados. Elas **devem** vir de `ICombatSkeleton` composta com a raiz pós-`Move`.
7. O empurrão **deve** usar a integral analítica da F5 com o tempo local do ator. Integração explícita por Euler é proibida.
8. **Nunca** usar `Rigidbody`, `Physics.Simulate` ou triggers (`OnTriggerEnter`) para lógica de jogo no MVP.
9. **Nunca** usar o Character Controller do Entities.
10. A raiz de simulação **só deve** ser escrita por `Move` ou `ILocomotionTeleport`. Escrever `transform.position` diretamente é proibido. *(Emenda de 2026-12-25, conflito C14: exceção da §2 "Yaw da raiz por passo" (C10): a Locomoção escreve o yaw da raiz na etapa 3, antes do `Move` do mesmo passo. O spike confirmou que o `Move` não desfaz essa rotação.)*
11. **Nunca** usar `CharacterController.velocity` nem `OnControllerColliderHit`.
12. O estado de chão **deve** vir do `Move` principal.
13. `Interactable` e `Hazard` **devem** usar colliders não-trigger.

## Alternatives Considered

### Alternative 1: Hurtboxes como colliders nos ossos e `Physics.CapsuleCast`/`OverlapCapsuleNonAlloc`
- **Description**: O padrão comum: colliders em trigger presos aos ossos e consultas do PhysX na janela de golpe.
- **Pros**: Familiar, com gizmos de graça, e o PhysX faz o teste.
- **Cons**:
  - Os ossos renderizados se movem no `LateUpdate`, fora do passo. Isso viola o ADR-003, ou exige mover colliders-sombra a cada passo, com custo de `SyncTransforms`.
  - A ordem de resultados do PhysX não é garantida, e a reprodutibilidade entre máquinas fica fora da garantia (ADR-001).
  - Há alocação ou buffers por consulta, e uma varredura entre duas poses não é um cast simples.
- **Rejection Reason**: Contradiz o princípio "simulação separada da apresentação" e enfraquece o determinismo do lote.

### Alternative 2: `CharacterController` colidindo com `CharacterController`
- **Description**: Deixar `ActorBody × ActorBody` ligado.
- **Pros**: Bloqueio entre atores sem código.
- **Cons**: O resultado depende da ordem dos `Move`, não há massa e não há separação suave. Um ator pode prender o outro na parede.
- **Rejection Reason**: Não cumpre a regra 12 do GDD 3 (separação com massa) e é sensível à ordem.

### Alternative 3: `Rigidbody` cinemático com `MovePosition`
- **Description**: Rigidbody kinematic e física simulada por passo.
- **Pros**: Integração com o solver.
- **Cons**: Exige `Physics.Simulate` por passo, cujo custo e cuja ordem ficam fora do nosso controle. O GDD 3 escolheu o `CharacterController` justamente para que nada empurre o ator por física.
- **Rejection Reason**: O GDD decidiu pelo componente cinemático, e Simulate é desnecessário sem corpos dinâmicos.

### Alternative 4: Character Controller do Entities (pacote do núcleo no 6.7)
- **Description**: Usar o controlador novo do ecossistema de entidades.
- **Pros**: Mantido pela Unity no 6.7 e pensado para muitos agentes.
- **Cons**: Traz o ECS inteiro para um projeto de GameObjects e conflita com os ADRs 002 a 005.
- **Rejection Reason**: Custo de arquitetura desproporcional para 20 atores.

## Consequences

### Positive
- A detecção de golpes é determinística e independente do PhysX e da renderização, o que fortalece o ADR-001.
- Atores se bloqueiam e se separam pela regra do GDD, com massa e sem depender de ordem.
- A configuração da física é mínima: sem simulação, sem triggers, só cenário estático e consultas NonAlloc.
- O Ataque pode virar módulo sem engine, testável em Edit Mode.

### Negative
- Os gizmos de hitbox e hurtbox precisam ser desenhados pelo DevTools do Ataque, porque não são colliders.
- A varredura é uma aproximação por subpassos (até `n_sub_max`). Um golpe extremamente rápido contra uma hurtbox muito fina poderia escapar; a validação de dados recusa esses golpes no build.
- Bloqueio entre atores feito à mão: casos como três atores espremidos ou um canto com ator e parede precisam de testes próprios.
- O cenário que bloqueia a câmera e o que não bloqueia exigem disciplina de camada por parte do level design.

## Risks
- **`CharacterController.Move` com `SimulationMode.Script` se comportar diferente no 6.7.** Mitigação: verificação 1 no spike. Plano B: casts de cápsula próprios (`CapsuleCastNonAlloc` contra `Environment`) para o deslize.
- **Separação oscilando entre três ou mais atores.** Mitigação: limitar a correção por passo a `vel_separacao × dt` e testar a configuração de três atores encostados num canto.
- **Subamostragem insuficiente.** Mitigação: F2 do GDD 12 com validação de dados de `max_d` por golpe, e teste com o golpe mais rápido do MVP contra a hurtbox mais fina.
- **Escrita direta na raiz desfeita pelo `Move` seguinte** (`autoSyncTransforms` desligado). Mitigação: `ILocomotionTeleport` como caminho único e verificação 5 do spike.
- **Level design usando `Default` ou a camada errada.** Mitigação: validador de Editor que bloqueia o build.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| locomocao.md | Regra 1: cápsula cinemática `CharacterController` por ator, dados por arquétipo | `CharacterController` na raiz de simulação, parâmetros de `locomocao.<arquetipo>` |
| locomocao.md | Regra 12: atores se bloqueiam, separação suave com `vel_separacao` e `massa_separacao` (TR-locomocao-003) | Recorte XZ contra círculos e separação O(n²) por massa, em ordem de slot |
| locomocao.md | Regra 10 e F5: empurrão com decaimento exponencial, em qualquer regime, pausando no hit-stop (TR-locomocao-004) | `IPushSink`, integral analítica com o tempo local do `IActionClock` |
| locomocao.md | Regras 11 e 13: degraus, rampas, gravidade, parede sem deslize automático, retorno fora da área | `stepOffset`, `slopeLimit`, gravidade própria com chão do `Move` principal, leitura da regra 11 (tangencial só do pedido), polígono jogável e `Teleport` |
| locomocao.md | Edge Case: Δroot grande num passo não atravessa paredes | `Move` com varredura de colisão contra o cenário |
| locomocao.md | Pergunta em aberto: Entities × clássico | Clássico (item 2) |
| locomocao.md | Matriz de camadas físicas: cenário, atores, hurtboxes, câmera (TR-locomocao-003) | Tabela do item 1; hurtboxes fora do PhysX |
| ataque-corpo-a-corpo.md | Regras 8, 9 e 10, F2: hurtboxes nos ossos, varredura do passo anterior ao atual (hitbox recém-ligada só na pose atual), subpassos pela F2, um pacote por alvo | Cápsulas matemáticas a partir de `ICombatSkeleton` com raiz atual e anterior, F2 literal com knobs dos dados, validação de `max_d`, ordem do ADR-001 |
| ataque-corpo-a-corpo.md | AC de desempenho: 10 hitboxes e 20 hurtboxes ≤ 0,5 ms | Descarte por esfera e teste de segmentos |
| camera (ADR-005) | Oclusores só estáticos | Câmera consulta só `Environment` |

## Performance Implications
- **CPU**: Locomoção na etapa 3 com 20 atores: 20 `Move`, mais 190 pares de separação e até 20 `Move` curtos, orçamento de 0,5 ms **por passo**. Varredura de golpes ≤ 0,5 ms **por passo** (GDD 12). Os dois orçamentos entram no registro com este ADR. `SyncTransforms` com cerca de 20 transforms é desprezível.
- **Soma contra a linha de Simulação (2,0 ms por quadro, arquitetura-mestre).** Locomoção e varredura somam 1,0 ms por passo. No caso comum (1 passo por quadro, a 60 Hz) sobra 1,0 ms para os demais estágios. No pior caso de 2 passos por quadro (queda de quadro), as duas sozinhas consomem os 2,0 ms. Isso é aceito porque o pior caso já é um quadro atrasado, e o limite de passos por quadro do ADR-003 impede a espiral. O spike mede o caso comum com 20 atores; se a soma passar de 1,0 ms, o corte do MVP (ondas menores) entra antes da otimização.
- **Memory**: Buffers NonAlloc pré-alocados (64 entradas por consulta) e estado de empurrão por slot.
- **Load Time**: Nenhum.
- **Network**: Não se aplica.

## Migration Plan
Não há código. No primeiro sprint, junto com o esqueleto do ADR-007: configurar as camadas no `TagManager`; zerar a matriz e religar só 6↔8 e 7↔8 (janela ou script de Editor, nunca o YAML à mão); gravar as opções globais no `DynamicsManager`; criar `PhysicsLayers` e o validador. A arquitetura-mestre atualiza a linha do Ataque (12). O GDD 3 marca a pergunta em aberto como resolvida e anota a leitura da regra 11.

## Validation Criteria
- AC 9 do GDD 3: empurrão de 4 m/s com tau de 0,15 → recuo de 0,6 m ± 0,03, igual a 30 e a 60 Hz.
- AC 11 do GDD 3: jogador e chefe (massa 10×) nascidos sobrepostos se separam em ≤ 1 s, com o chefe movendo ≤ 10%.
- AC 10 do GDD 3: root motion de 1 m contra uma parede a 0,3 m para na parede, sem atravessar.
- AC 12 do GDD 3: pausa e hit-stop congelam o empurrão e o root motion.
- Dois atores correndo um contra o outro param encostados, com sobreposição ≤ 1 mm, em qualquer ordem de slot.
- `Teleport` seguido de `Move` no mesmo passo parte da posição nova, e a varredura não traça cápsula ao longo do teletransporte.
- Atacante avançando por root motion: a varredura usa a raiz anterior para a pose anterior (teste em Edit Mode com raiz deslocada).
- Três atores empurrados contra um canto não oscilam nem entram na parede em 10 s.
- O golpe mais rápido do MVP não atravessa a hurtbox mais fina em 1000 posições aleatórias com semente fixa, e o validador recusa um golpe de teste que viola `max_d ≤ n_sub_max × raio_hitbox × fator_sub`.
- AC de desempenho do GDD 12: ≤ 0,5 ms com 10 hitboxes e 20 hurtboxes, medido em player de desenvolvimento.
- O validador de Editor recusa um collider de cena na camada `Default`, um trigger na camada 9 e um par ligado fora de 6↔8 e 7↔8.

## Related
- ADR-001 (ordem dos pacotes; a ordem dos contatos deixa de depender do PhysX)
- ADR-002 (`ICombatSkeleton`)
- ADR-003 (`SimulationMode.Script`, 3b, raiz de simulação × filho visual)
- ADR-005 (oclusores estáticos, casts NonAlloc)
- ADR-007 (`Realm.Shared`, assemblies)
- ADR-009 (ordem de slot, registro de atores)
- ADR-011 (IA), ADR-014 (interação)
- `design/gdd/locomocao.md`, `design/gdd/ataque-corpo-a-corpo.md`
