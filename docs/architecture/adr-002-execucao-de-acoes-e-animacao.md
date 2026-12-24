# ADR-002: Execução de ações e animação por PlayableGraph manual

## Status
Proposed

## Date
2026-12-24

## Last Verified
2026-12-24 — contra Unity 6000.7.1f1 (referência local) e os GDDs 4 e 5 aprovados em 71a91c6.

## Decision Makers
Igris (Claude Code), por delegação de Victor em 2026-12-24. Revisão: unity-specialist e technical-director (gate TD-ADR).
Vereditos: unity-specialist: APROVADO COM NOTAS (notas aplicadas). TD-ADR: CONCERNS → APPROVE após revisão (2026-12-24).

## Summary
Os sistemas Controlador de animação (4) e Frame data (5) precisam de um relógio de ação por ator que pare no hit-stop, nunca pule eventos, funcione fora da tela e seja a única fonte de tempo do combate. Decidimos executar a animação com um `PlayableGraph` por ator em `DirectorUpdateMode.Manual`, sem Animator Controller: o tempo da ação, os eventos de quadro e o root motion são calculados em C# a partir dos dados da ação, e o grafo apenas posa o esqueleto.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS) |
| **Domain** | Animation |
| **Layer** | Foundation |
| **Knowledge Risk** | HIGH — 6.7 é posterior ao corte do modelo. A referência local de animação foi escrita para 6.3 e não foi reverificada para 6.7 |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `modules/animation.md`, `breaking-changes.md` (6.6 → 6.7: Playables Delay removido), `deprecated-apis.md` (Animation), `design/animation/pipeline.md` |
| **Post-Cutoff APIs Used** | Nenhuma API nova. Usa `PlayableGraph`, `AnimationClipPlayable`, `AnimationMixerPlayable`, `AnimationLayerMixerPlayable`, `AnimationScriptPlayable` + `IAnimationJob`, `AnimationPlayableOutput`. A página de upgrade do 6.7 não cita Humanoid, Animation Jobs nem `AnimationClipPlayable`. Evidência local: `tools/animation/ComboCheck.cs`, `StepCheck.cs` e `KimodoCheck.cs` compilaram e rodaram em 6000.7.1f1 em 2026-12-22 com grafo manual, `SetTime`, `Evaluate` e um `IAnimationJob` (FootLockJob) |
| **Verification Required** | (1) Grafo manual com `Evaluate(0)` após `SetTime` posa Humanoid corretamente com mistura de 2 entradas e camada aditiva. (2) `AnimationMixerPlayable` com pesos trocados no mesmo quadro não gera estalo. (3) Custo de `Evaluate` por ator ≤ 0,15 ms (F6 do GDD 4) com IK de pés, medido no Profiler da RTX 4050 Laptop. (4) Pular `Evaluate` de atores fora da tela não quebra a pose ao voltar. (5) Camada aditiva Humanoid com `SetLayerAdditive` e clipe autorado contra a pose de guarda produz o tranco sem deriva da pose base |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-001 (Proposed): a ordem do passo e os IDs estáveis de ator. ADR-003 (Proposed): dono do passo de simulação e do tempo de jogo. ADR-004 (Proposed): onde a definição `acao` e sua trilha de root motion são guardadas |
| **Enables** | ADR do Bootstrap (o passo precisa chamar o tique de ações na etapa 3); ADR de VFX e Áudio (consomem eventos de quadro); ADR da câmera (lê o Transform após o root motion) |
| **Blocks** | Épicos de Controlador de animação (4), Frame data (5), Locomoção (3), Ataque (12), Defesa (13), Impacto (18), IA (20) e Chefes (21) |
| **Ordering Note** | Este ADR fixa o contrato de tempo e eventos. O tamanho do passo (fixo ou variável) é decidido no ADR-003; este ADR funciona com qualquer delta ≥ 0 |

## Context

### Problem Statement
O Pilar 2 (golpe com peso) só se sustenta se a lógica de combate e a animação compartilharem o mesmo relógio. O GDD 4 exige: tempo da ação começando no quadro 0 da ordem, mesmo durante a mistura; congelamento por velocidade local (hit-stop) sem parar o mundo; eventos que nunca pulam, inclusive em loops; root motion entregue como delta por passo, independente da taxa de quadros; e tempo, eventos e root motion calculados mesmo com o ator fora da tela. O GDD 5 lê todas as janelas pelo `quadro_ref` desse relógio. Precisamos decidir agora porque oito sistemas do MVP consomem esse contrato.

### Constraints
- Unity 6000.7.1f1, URP, C#, PC. Playables Delay não existe mais no 6.7.
- Clipes a 30 fps vindos do Blender e do Kimodo; combate em quadros de referência de 60 Hz.
- Todos os humanoides compartilham um avatar Humanoid; criaturas usam Generic (GDD 4, regra 12).
- Equipe de uma pessoa com agentes: nada de plugin pago nem pilha experimental.
- Orçamento de animação de 2,0 ms por quadro a 60 fps (GDD 4, F6).

### Requirements
- Uma única fonte de `t_acao` e `quadro_ref` por ator (GDD 4, regra 3).
- `delta_t_acao = delta_t_jogo × vel_local × vel_acao` (GDD 4, F1), com teto de preparação por ficha.
- Eventos de quadro definidos nos dados da ação, disparados no intervalo (anterior, atual], com viradas de ciclo (F4).
- Root motion XZ e giro Y amostrados entre dois tempos da ação, multiplicados por `escala_root` (F5), aplicados pela Locomoção (3) com colisão.
- Ordem "toque a ação X" nunca recusada; mistura de entrada ou de cancelamento (F3).
- Fora da tela: ossos podem parar, tempo, eventos e root motion não.
- Ordem fixa do passo (GDD 5, regra 15; ADR-001).

## Decision

Cada ator tem um **ActionPlayer**, dividido em duas partes:

1. **Núcleo de tempo (C# puro, sem `UnityEngine.Object`).** Guarda a ação atual, `t_acao` em `double`, `quadro_ref` (F2), pedidos de velocidade local, o cursor de eventos e o cursor da trilha de root motion. É a fonte única de tempo do combate. Roda em todo tique de simulação, visível ou não.
2. **Pose (PlayableGraph manual).** Um `PlayableGraph` por ator com `DirectorUpdateMode.Manual` e uma `AnimationPlayableOutput` ligada ao `Animator` do ator, **sem `RuntimeAnimatorController`** e com `applyRootMotion = false`. O grafo nunca avança sozinho: a cada quadro de renderização em que o ator é visível, o núcleo escreve o tempo em cada `AnimationClipPlayable` com `SetTime` e chama `graph.Evaluate(0)`.

**Root motion pré-assado.** Uma ferramenta de Editor amostra cada clipe com root motion na importação e grava na definição `acao` uma **trilha de raiz**: posição XZ e giro Y acumulados a 60 Hz de referência. Em execução, `delta = trilha(t_acao_atual) − trilha(t_acao_anterior)` com interpolação linear entre amostras, rotacionado pela frente do ator e multiplicado por `escala_root`. A Locomoção (3) aplica com colisão. O root motion nunca vem do `Animator`.

**Ossos de combate pré-assados.** A mesma ferramenta amostra, a 60 Hz e no espaço local da raiz do ator, os ossos que carregam hitboxes, hurtboxes e pontos de emissão de eventos (arma, mão, tronco, cabeça, membros e ossos de ponto fraco). Isso forma a **trilha de combate** da ação. Hitboxes e hurtboxes do Ataque (12) continuam "presas aos ossos", mas a posição do osso vem dessa trilha no `t_acao` atual, composta com o Transform simulado do ator. A pose visual nunca alimenta a lógica. Durante uma mistura, a lógica usa a trilha da ação nova (o tempo dela já corre desde o quadro 0). Na pose neutra, usa a trilha do clipe de locomoção de maior peso. O IK de pés é só visual e não entra na trilha.

**Eventos de quadro só nos dados.** `eventos_quadro` da ação é a única fonte de eventos de gameplay, áudio e VFX. Nenhum `AnimationEvent` nos clipes, nenhum `StateMachineBehaviour`. A posição de emissão do evento vem da trilha de combate.

**Ordem dentro do passo (etapa 3 do GDD 5, regra 15).** Para cada ator, em ordem crescente de `ActorId`: (1) avançar `t_acao`; (2) aplicar o giro permitido pela janela `giro` (5, regra 11); (3) obter o delta da trilha de raiz, rotacioná-lo pela frente **já girada** e entregá-lo à Locomoção (3), que o aplica com colisão ainda na etapa 3; (4) emitir eventos. A varredura da etapa 4 vê as posições finais do passo.

**Sem reentrada.** Durante o `Tick`, assinantes de eventos de quadro e de `ActionFinished` não chamam `PlayAction` nem `RequestLocalSpeed` com efeito imediato. Esses pedidos entram numa fila e valem a partir do próximo passo, como os forçados do ADR-001. Os eventos de um passo são entregues em **lote ordenado** por (`ActorId`, quadro, índice na lista), ao fim da etapa 3, independente da ordem de atualização.

**Morte e fim de ação** *(emenda do ADR-009, 2026-12-24)*: o 4 só marca o ator como Morto **depois** de tocar uma ação de categoria `morte`. O Frame data (5) chama `PlayAction(morte, isCancel: true)` antes de gravar Morto, e a partir daí o 4 devolve `IgnoredDead` para qualquer outra ordem. `ActionFinished` é emitido só no fim natural da ação corrente, nunca para uma ação cancelada por outra.

### Architecture Diagram

```
Tique de simulação (dono: Bootstrap, ordem do GDD 5 regra 15)
 1 Input/IA ─► pedidos
 2 Arbitragem (5) ─► PlayAction(id, cancelamento)  ─┐
 3 ActionPlayer.Tick(dt_jogo)  ◄────────────────────┘
      núcleo: t_acao += dt × vel_local × vel_acao
              quadro_ref, eventos (anterior, atual] ─► FrameEventBus ─► Áudio 52, VFX 10, 5
              giro da janela (5) → rootDelta = trilha(t1) − trilha(t0) ─► Locomoção 3 aplica já na etapa 3
              trilha de combate ─► ICombatSkeleton (ossos lógicos para 12, 52, 10)
              fim do clipe ─► ActionFinished ─► 5
 4 Golpes (12/22) varrem janelas pelo quadro_ref
 5 Dano (15) resolve lote (ADR-001)

Quadro de renderização (LateUpdate, só atores visíveis)
 ActionPlayer.Pose(): SetTime nos clipes + pesos da mistura + graph.Evaluate(0)

PlayableGraph por ator (Manual)
 AnimationPlayableOutput ─► Animator (avatar, sem controller)
   └ AnimationScriptPlayable  FootIkJob (ligado/desligado pelos dados do job; só Humanoid)
       └ AnimationLayerMixerPlayable
           ├ [0] base: AnimationMixerPlayable (3 slots em rodízio)
           │       ├ entrando: ação ou LocomotionMixer (pesos calculados em C#)
           │       ├ saindo:   ação ou LocomotionMixer
           │       └ congelado: sub-mixer parado no tempo e peso da mistura interrompida
           └ [1] aditiva: reação curta (tranco de super armor)
```

### Key Interfaces

```csharp
/// Fonte única de tempo de ação por ator. Lida pelo Frame data, Áudio, VFX e Debug.
public interface IActionClock {
    ActionId CurrentAction { get; }
    double ActionTime { get; }          // t_acao, segundos de ação
    int ReferenceFrame { get; }         // quadro_ref (F2), 60 Hz
    float EffectiveSpeed { get; }       // vel_local × vel_acao do último passo; lido por VFX e GameTimeBridge (ADR-006)
    bool IsFrozen { get; }              // velocidade efetiva = 0
    event Action<ActorId, ActionId> ActionFinished;   // entregue no lote ordenado do fim da etapa 3, nunca no meio do Tick
}

/// Ordens do Frame data (5). Não recusa ordens válidas. Exceções (GDD 4, critérios 15 e 16):
/// ator Morto → ignora e registra no log; ID inexistente no catálogo → não toca nada e registra erro.
public interface IActionPlayer : IActionClock {
    PlayResult PlayAction(ActionId action, bool isCancel);   // Played | IgnoredDead | UnknownAction
    void SetLocomotionIntent(Vector2 localVelocity);   // Locomoção (3), na pose neutra
    void PlayAdditiveReaction(ActionId reaction);      // Impacto (18)
    /// Vários pedidos ativos: vale o menor. Duração em tempo de jogo. Chamado durante o Tick, vale no próximo passo.
    void RequestLocalSpeed(SpeedSourceId source, float speed, float gameSeconds);
}

/// Posição lógica de um osso de combate neste passo (trilha de combate × Transform simulado).
public interface ICombatSkeleton {
    Pose GetBone(CombatBoneId bone);           // passo atual
    Pose GetBonePrevious(CombatBoneId bone);   // passo anterior, para a varredura do 12
}

/// Saída por tique, consumida pela Locomoção (3).
public readonly struct RootMotionDelta { public readonly Vector2 PlanarXZ; public readonly float YawDeg; }

/// Eventos de quadro, em ordem, no passo em que ocorrem.
public readonly struct FrameEvent {
    public readonly ActorId Actor; public readonly ActionId Action;
    public readonly int ReferenceFrame; public readonly EventId Id;
}
/// sourceBone vem da trilha de combate (lógica), nunca da pose renderizada.
public interface IFrameEventSink { void OnFrameEvents(ReadOnlySpan<FrameEvent> orderedBatch); }
// Cada FrameEvent carrega também o Pose do osso de emissão, lido de ICombatSkeleton.
```

O núcleo expõe `Tick(double gameDelta, out RootMotionDelta delta)` para o orquestrador do passo; nenhum outro sistema chama `Tick`.

### Implementation Guidelines
- O tempo de combate **must** vir só de `IActionClock`. Nenhum sistema **must ever** contar timer próprio para a mesma ação nem ler `Playable.GetTime()` como verdade.
- O grafo **must** usar `DirectorUpdateMode.Manual`; **must never** ser tocado por `GameTime` ou `UnscaledGameTime`.
- Hitboxes, hurtboxes e pontos de emissão **must** ler `ICombatSkeleton`; **must never** ler `Transform` de ossos renderizados para lógica.
- A pose visual **must** ler um tempo interpolado fornecido pelo ADR-003 e **must never** escrever no núcleo.
- O `Animator` **must** ficar habilitado, com `cullingMode = AlwaysAnimate` (a visibilidade é decidida pelo nosso `CullingGroup`), sem `RuntimeAnimatorController` e com `applyRootMotion = false`.
- A importação **must** configurar clipes com root motion assim: Root Transform Rotation e Position XZ **sem** Bake Into Pose, Position Y **com** Bake Into Pose. Senão o deslocamento sai dobrado. A ferramenta de trilha **must** rejeitar clipe fora dessa regra.
- O núcleo **must** passar ao `SetTime` o tempo já ajustado (volta no loop, travado no fim sem loop), sem depender da flag `loopTime` do asset.
- O grafo **must** ser criado no nascimento do ator e destruído com `graph.Destroy()` no `OnDestroy`; os `AnimationClipPlayable` dos slots **must** ser reaproveitados, não criados a cada `PlayAction`.
- A camada aditiva **must** usar `AnimationLayerMixerPlayable.SetLayerAdditive(1, true)` com clipes de reação autorados contra a pose de guarda como referência.
- Liga e desliga do IK **must** passar pelos dados do job (`GetJobData`/`SetJobData`); atores Generic **must** usar grafo sem o job Humanoid. **Must never** usar `Animator.Play`, `CrossFade`, parâmetros, transições ou `OnAnimatorMove` para gameplay.
- **Must never** usar `AnimationEvent` em clipes, `StateMachineBehaviour`, Timeline ou o componente legado `Animation` para lógica de jogo.
- **Must never** usar Playables Delay (removido no 6.7) nem atrasar playables por API: o atraso é o núcleo não avançar.
- O núcleo **must** ser C# puro e testável em EditMode com relógio injetado (Coding Standards: DI em vez de singletons).
- `Tick` **must** rodar para todos os atores ativos na etapa 3 do passo, visíveis ou não. `Pose()` **may** ser pulado para atores fora da tela (`CullingGroup` ou `Renderer.isVisible`); ao voltar, a primeira pose usa o tempo atual sem recalcular o passado.
- Eventos **must** sair em ordem crescente de quadro e, no mesmo quadro, na ordem da lista; loops **must** usar o intervalo absoluto de F4.
- A mistura **must** usar três slots em rodízio: entrando, saindo e congelado. Uma nova ordem durante mistura congela os dois slots atuais no tempo e peso correntes (um sub-mixer congelado) e mistura dele para a ação nova. Assim a pose de saída continua sendo A+B, sem estalo. Uma terceira ordem dentro da mesma mistura descarta o congelado mais antigo.
- A trilha de raiz **must** ser regenerada pela ferramenta de importação sempre que o clipe mudar; a validação do Banco de dados (6) **must** rejeitar ação com `root_motion` e trilha ausente ou com hash de clipe divergente.
- IK de pés **must** ficar num `AnimationScriptPlayable` desligável por peso e **must** ser desligado em ações de combate (GDD 4, regra 11).
- Ações de morte **must** congelar no último quadro: o núcleo para em `duracao`, o grafo continua posando esse tempo.

## Alternatives Considered

### Alternative 1: Animator Controller (Mecanim) com estados, transições e Animation Events
- **Description**: Um controller por arquétipo; o Frame data dispara `CrossFade`; janelas e sons via `AnimationEvent`; root motion por `OnAnimatorMove`.
- **Pros**: Fluxo padrão da Unity, ferramentas visuais, documentação farta.
- **Cons**: O relógio verdadeiro fica dentro do Animator e avança com o `Update` da engine; `AnimationEvent` pode ser perdido ou duplicado em transições e quedas de quadro; culling do Animator para eventos e root motion fora da tela (`cullingMode`), contra a regra 13; eventos e janelas presos no clipe exigem reimportação para ajuste; a lógica de mistura fica dividida entre o controller e o código.
- **Rejection Reason**: Viola as regras 3, 7 e 13 do GDD 4 e a regra 4 do GDD 5 sem contornos frágeis.

### Alternative 2: Plugin de animação por código (ex.: Animancer)
- **Description**: Biblioteca que encapsula Playables com API de alto nível.
- **Pros**: Menos código de grafo, transições prontas.
- **Cons**: Dependência paga e de terceiro, sem garantia de suporte no 6.7; ainda teríamos de manter nosso próprio relógio para cumprir F1 e F4; a camada extra esconde o controle fino de `SetTime` que o determinismo exige.
- **Rejection Reason**: Não remove o núcleo de tempo, que é a parte difícil, e adiciona risco de versão.

### Alternative 3: Animator Controller apenas para locomoção, grafo para ações
- **Description**: Híbrido: blend trees do Mecanim na locomoção, Playables no combate.
- **Pros**: Blend tree visual para a locomoção.
- **Cons**: Dois sistemas de pose no mesmo `Animator`, transição entre eles fora do nosso relógio, e a locomoção também dispara eventos (passos) e root motion que precisam do mesmo contrato.
- **Rejection Reason**: Complexidade dupla para ganhar só a interface visual da blend tree; um mixer 1D/2D em C# basta para parado, andar, correr, partida e parada.

### Alternative 4: Animação em DOTS/Entities
- **Description**: Esqueleto e amostragem em ECS.
- **Pros**: Escala para multidões.
- **Cons**: O MVP tem ~6 atores; não há pacote de animação de produção confirmado no 6.7 para Humanoid com equipamento modular; o resto do jogo é GameObject.
- **Rejection Reason**: Custo e risco sem necessidade de escala.

## Consequences

### Positive
- Um relógio só para combate, áudio, VFX e debug: o hit-stop congela janelas, sons e efeitos juntos por construção.
- Determinismo: tempo, eventos e root motion dependem só dos dados e do delta, não da taxa de quadros nem da visibilidade.
- Núcleo testável em EditMode sem cena, cobrindo F1, F2, F4 e F5 diretamente.
- Ajuste de eventos sem reimportar clipes; janelas e eventos no mesmo asset da ação.
- Continuidade com o pipeline já validado no laboratório (grafo manual e FootLockJob).

### Negative
- Perdemos as ferramentas visuais do Animator (janela de estados, preview de transições). O Debug (56) precisa mostrar ação, quadro e eventos por ator.
- Mais código próprio: mixer de locomoção, rodízio de três slots e ferramenta de trilhas (raiz e combate).
- As trilhas duplicam dado do clipe e exigem verificação de hash para não divergir.
- A pose roda no quadro de renderização e a lógica no tique. A interpolação de Transform e de `t_acao` na pose é responsabilidade do ADR-003; a pose só lê esse tempo interpolado.

## Risks
- **A referência local de animação foi escrita para 6.3 e recomenda Mecanim; mixers, camada aditiva Humanoid e rodízio de slots não foram exercitados no laboratório** (só `SetTime` + `Evaluate` e um `IAnimationJob`). Mitigação: teste de PlayMode no primeiro sprint com mistura dupla, ordem dentro da mistura e reação aditiva, comparando com a pose amostrada pelo método do `ComboCheck`.
- **Trilha de combate diverge da pose visual durante misturas.** Por até 0,08 s (golpe) a lâmina desenhada fica entre duas poses, enquanto a lógica usa a ação nova. Aceito: a mistura cai na preparação, antes da janela `golpe`. O Debug (56) desenha as cápsulas lógicas para conferência.
- **Custo do grafo acima de 0,15 ms por ator.** Mitigação: medir no primeiro protótipo; se passar, desligar IK de inimigos distantes e pular `Pose()` a cada 2 quadros para atores longe, mantendo o núcleo intacto.
- **Trilha de raiz divergir do clipe após edição.** Mitigação: hash do clipe na trilha e bloqueio de build pela validação do Banco de dados.
- **Estalo ao interromper uma mistura em andamento.** Mitigação: congelar o slot de saída no tempo e peso atuais; teste automatizado de ordem dupla em 3 quadros.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| controlador-de-animacao.md | Regra 3: tempo da ação vem da animação, ninguém conta timer próprio | `IActionClock` é a única fonte; diretriz proíbe timers paralelos |
| controlador-de-animacao.md | Regra 4, 5 e F1: tempo de jogo × velocidade local × velocidade da ação, menor pedido vence | Núcleo integra `dt × vel_local × vel_acao`; `RequestLocalSpeed` guarda pedidos e aplica o mínimo |
| controlador-de-animacao.md | Regra 6 e F3: ordem nunca recusada, mistura de entrada ou cancelamento | `PlayAction(id, isCancel)` toca toda ordem válida; só recusa ator Morto ou ID inexistente (`PlayResult`); rodízio de slots com duração de F3 |
| controlador-de-animacao.md | Regra 7 e F4: eventos nunca pulam, inclusive em loop | Cursor de eventos no núcleo com intervalo absoluto |
| controlador-de-animacao.md | Regra 8: fim da ação avisa e volta ao neutro | `ActionFinished` entregue no lote do passo; slot de entrada passa ao `LocomotionMixer` |
| controlador-de-animacao.md | Regra 10: locomoção contínua pela intenção | `SetLocomotionIntent` alimenta o mixer de locomoção calculado em C# |
| controlador-de-animacao.md | Regra 12: Humanoid compartilhado e Generic próprio | Grafo igual para os dois; job de IK só no Humanoid; trilhas de combate por esqueleto |
| ataque-corpo-a-corpo.md | Regras 7–9 e 12: hitboxes e hurtboxes nos ossos, varredura do passo anterior ao atual | `ICombatSkeleton.GetBone`/`GetBonePrevious` a partir da trilha de combate; posições finais da etapa 3 |
| controlador-de-animacao.md | Regra 9 e F5: root motion XZ e Y, sem altura, entregue à Locomoção | Trilha de raiz pré-assada, delta entre tempos, `RootMotionDelta` |
| controlador-de-animacao.md | Regra 11: camada aditiva de reação e IK de pés desligável | `AnimationLayerMixerPlayable` [1] aditiva; `FootIkJob` com peso |
| controlador-de-animacao.md | Regra 13: fora da tela tempo, eventos e root motion continuam | `Tick` sempre; só `Pose()` é pulado |
| controlador-de-animacao.md | Regra 14: morte congela no último quadro | Núcleo trava em `duracao` |
| controlador-de-animacao.md | F6: ≤ 2,0 ms de animação por quadro | Pose só de visíveis; núcleo é aritmética barata; verificação no Profiler |
| frame-data-e-arbitragem.md | Regra 4: janelas avaliadas pelo `quadro_ref` | Frame data lê `IActionClock.ReferenceFrame` |
| frame-data-e-arbitragem.md | Regra 15: ordem fixa do passo | `Tick` só na etapa 3, chamado pelo orquestrador |
| locomocao.md | Aplicação do root motion com colisão | Locomoção consome `RootMotionDelta` e aplica no motor |
| impacto-hit-stop-e-reacao.md | Hit-stop local congela atacante e alvo | `RequestLocalSpeed(fonte, 0, duração)` |
| audio.md, vfx-e-particulas.md | Eventos no mesmo passo do sinal, com posição do osso | `IFrameEventSink` recebe evento e pose do osso |

## Performance Implications
- **CPU**: núcleo O(eventos do passo) por ator, desprezível. Pose: um `Evaluate` por ator visível; meta 0,15 ms com IK (F6), total MVP ~0,9 ms.
- **Memory**: um grafo por ator (dezenas de KB); trilha de raiz a 60 Hz ≈ 12 bytes por amostra, ~1 KB por ação de 1,5 s.
- **Load Time**: criação do grafo no nascimento do ator; clipes carregados pelo Banco de dados.
- **Network**: não se aplica.

## Migration Plan
Não há código de jogo na raiz. Os scripts de `tools/animation/` são laboratório e não migram; servem de referência para a ferramenta de trilha de raiz (o `StepCheck` já amostra a raiz pelo Animator).

## Validation Criteria
- Testes EditMode do núcleo: F1 (1,25 × 1/60 = 0,0208 s), F2 (0,25 s → 15), F4 (10 → 14 dispara 12 e 14; loop 46 → 50 dispara 47, 0, 2), F5 (0,600 m × 1,1 = 0,66 m somando passos de 1/60 e 1/30 com o mesmo total).
- PlayMode: hit-stop de 0,1 s congela quadro, eventos e raiz do atacante e do alvo e nada mais.
- PlayMode: ator com renderer desligado acerta no mesmo quadro que visível.
- Profiler: ≤ 0,15 ms por ator visível com IK, 6 atores na arena a 60 fps.

## Related
- ADR-001 — resolução de acertos (ordem do passo e IDs estáveis).
- ADR-003 — Bootstrap, passo de simulação e tempo de jogo.
- ADR-004 — catálogo e definição `acao`.
- GDDs: `design/gdd/controlador-de-animacao.md`, `design/gdd/frame-data-e-arbitragem.md`, `design/gdd/locomocao.md`, `design/gdd/impacto-hit-stop-e-reacao.md`.
- Pipeline: `design/animation/pipeline.md`.
