# ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos

## Status
Accepted

## Date
2026-12-24

## Last Verified
2026-12-25 (lote pós-stories). Verificação anterior: 2026-12-24 — contra Unity 6000.7.1f1 (referência local) e o GDD 2 aprovado em 71a91c6.

## Decision Makers
Igris (Claude Code), por delegação de Victor em 2026-12-24. Revisão: unity-specialist e technical-director (gate TD-ADR).
Vereditos: unity-specialist APROVADO COM NOTAS (aplicadas); TD-ADR CONCERNS → itens 1–6 aplicados (2026-12-24).

## Summary
A câmera do GDD 2 usa dois relógios (órbita em tempo real, seguimento em tempo de jogo), lock-on por pontuação de candidatos, colisão com retorno lento, tremor com teto e precisa rodar depois da interpolação visual do ADR-003. Decidimos uma câmera própria em C# puro, chamada pelo orquestrador no `LateUpdate`, sem Cinemachine, com um registro de candidatos alimentado pelos atores.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS) |
| **Domain** | Core (câmera) |
| **Layer** | Core |
| **Knowledge Risk** | MEDIUM — só APIs estáveis (`Camera`, `Physics.SphereCast`, `Physics.Linecast`); a referência local do Cinemachine 3 foi escrita para 6.3 e não documenta atualização manual |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `plugins/cinemachine.md` (CM3 reescrito; sem atualização manual documentada), `modules/physics.md`, ADR-003 |
| **Post-Cutoff APIs Used** | Nenhuma |
| **Verification Required** | (1) `Physics.SphereCast` de colisão com `autoSyncTransforms` desligado usa a cena sincronizada na etapa 3b do último passo. (2) Custo total da câmera ≤ 0,2 ms com 10 candidatos. (3) Projeção de pontos de trava para F1 e F2 coerente em 16:9 e 21:9 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-003 (Accepted): ordem do `LateUpdate`, `GameTime`/`UiTime`, filho visual interpolado |
| **Enables** | ADR-006 (VFX: profundidade de projeção do glifo e distância jogador–alvo publicadas pela câmera) |
| **Blocks** | Épicos de Câmera (2), Input (1) (direção relativa à câmera), HUD (50) (alvo travado) |
| **Ordering Note** | Substitui a menção a `CinemachineBrain` no ADR-003, etapa 4 do `LateUpdate` |
| **Amended By** | *(emenda de 2026-12-24, revisão independente C3 e C6)* C3: a entrada da câmera passa por `ICameraInputSource` e o estado publicado por `ICameraState`, os dois em `Realm.Foundation.Abstractions` (colocação registrada no ADR-007); `Realm.Core.Input` e `Realm.Core.Camera` não se referenciam. C6: a "máscara `CameraOccluder`" é `1 << PhysicsLayers.Environment` (camada 6 do ADR-010) |

## Context

### Problem Statement
O GDD 2 pede: órbita em tempo real de interface; seguimento suave em tempo de jogo (congela na pausa); yaw publicado para o Input; enquadramentos com mistura; candidatos registrados pelos donos com pontos de trava; travar, trocar por gesto, transferir ao morrer (com precedência da troca de fase do chefe), quebrar por distância ou falta de visão; colisão por varredura com retorno mais lento; tremor pedido por outros sistemas com teto e escala de acessibilidade; alvo publicado para HUD, Frame data e Locomoção. A câmera roda depois da interpolação e da pose (ADR-003) e não pode afetar a simulação.

### Constraints
- Sem escrita na simulação: a câmera só lê.
- Dois relógios distintos no mesmo componente.
- Equipe de uma pessoa; evitar pacote cuja API mudou e não está documentada localmente.

### Requirements
- GDD 2, regras 1–15 e F1–F6.
- Executar na etapa 4 do `LateUpdate` do ADR-003.

## Decision

1. **`CameraRig` (C# puro) + `CameraView` (MonoBehaviour fino com a `Camera`).** O orquestrador do ADR-003 chama `CameraRig.Update(uiDelta, gameDelta)` depois da pose. O rig calcula a pose desejada e o `CameraView` escreve no Transform da câmera. Nenhum `Update`/`LateUpdate` próprio.
2. **Relógios.** Órbita e gesto de troca usam `uiDelta`; suavização de posição e mira (F4), mistura de enquadramento e retorno da colisão usam `gameDelta`. Com `gameDelta = 0` a câmera congela, mas a órbita continua bloqueada pelo mapa de interface (ADR-003).
3. **Alvo de seguimento.** O ponto de câmera é um Transform filho do **filho visual** do jogador (ADR-003), para não tremer em degraus de 1/60 s.
4. **Registro de candidatos.** Atores travaveis registram um `ILockOnCandidate` no `LockOnRegistry` da cena ao nascer e removem ao morrer ou desativar. Pontos de trava são Transforms do filho visual. O dono marca "não travável" (ex.: Chefes 21 na transição de fase).
5. **Seleção e manutenção da trava.** F1 (pontuação), F2 (gesto), regra 9 (transferência com precedência da troca de fase) e regra 10 (quebra) rodam no rig. A linha de visão usa `Physics.Linecast` com a máscara `CameraOccluder`; a perda de visão conta em tempo de jogo. *(Emenda de 2026-12-24, revisão independente C6: em todo este ADR, "máscara `CameraOccluder`" é `1 << PhysicsLayers.Environment`, a camada 6 do ADR-010 §1. Não existe camada `CameraOccluder`. Cenário que não deve ocluir a câmera vai na camada 7, `EnvironmentNoCamera`.)*
6. **Colisão.** `Physics.SphereCast` do ponto de seguimento à posição desejada na máscara `CameraOccluder`; aproxima na hora, volta com `tau_retorno_colisao`. Abaixo de `dist_fade_jogador`, pede ao jogador o fade do material (regra 12).
7. **Tremor.** `RequestShake(intensidade, duracao, fonte)` soma pedidos ativos limitados por `amp_max`, multiplicados por `config_tremor` (F6). Ruído determinístico por semente; aplicado só ao Transform da câmera, nunca ao ponto de seguimento.
8. **Publicação como entrada do jogador.** O rig publica `Yaw`, `LockedTarget` (ator + ponto ou nenhum) e `LockedDistance` (jogador–alvo). Esses valores são **entrada do jogador**, escolhidos na taxa de quadros: a etapa 1 de cada passo copia `Yaw` e o `ActorId` de `LockedTarget` para o instantâneo de entrada daquele passo, e toda a simulação usa só esse instantâneo. Leitores da simulação (Frame data no giro, Locomoção na guarda, IA) resolvem o `ActorId` e usam a **raiz de simulação** ou o `ICombatSkeleton` do alvo, **nunca** o Transform do ponto de trava no filho visual. Um quadro de atraso é aceito.
9. **Entrada da câmera.** Órbita, tecla de trava e gesto de troca são lidos pelo rig no `LateUpdate`, a partir de um buffer de bordas e deltas **de quadro** mantido pelo Input (1) e separado do buffer de gameplay: as bordas são gravadas por callback (como no ADR-003) e consumidas uma vez pelo rig; o delta da órbita é acumulado desde o último `LateUpdate`. A câmera é apresentação, então lê na taxa de quadros; a simulação só vê o resultado pelo instantâneo do item 8.
   *(Emenda de 2026-12-24, revisão independente C3.)* Esse buffer é exposto pelo contrato `ICameraInputSource`, em `Realm.Foundation.Abstractions`, com tipos simples sem engine. O Input (1) o implementa; a Câmera (2) o consome. No sentido contrário, o Input lê o `ICameraState`, que também mora em Abstractions e identifica o alvo travado por `ActorId`, sem `Transform`. O `ILockOnCandidate`, que tem `Transform`, fica no módulo da câmera. Assim `Realm.Core.Input` e `Realm.Core.Camera` não se referenciam em nenhuma direção, e a referência circular entre os dois asmdefs (que a Unity recusa) deixa de existir. O comportamento do item (bordas por callback, consumo único, delta acumulado desde o último `LateUpdate`) não muda.
10. **Colisão com trava.** Com trava ativa, além do `SphereCast` até a posição desejada, um `Linecast` do ponto de seguimento ao ponto de trava; se bloqueado, a câmera se aproxima ao longo dessa linha até liberar a visão (GDD 2, regra 12).
11. **Estados (regra 15).** Em Carregando, o rig não roda (câmera parada no último quadro, sob o fade). Ao entrar em Jogando, posiciona-se direto atrás do jogador com **corte**, zerando suavizações e mistura (CA18). Em Derrota e na pausa, `gameDelta = 0` congela tudo.

### Architecture Diagram

```
ADR-003 LateUpdate: interpolação → Pose → CameraRig.Update(uiΔ, gameΔ) → CameraView
CameraRig
 ├ Orbit (uiΔ, input do mapa gameplay)        ├ LockOn (LockOnRegistry, F1/F2, regras 9–10)
 ├ Framing (enquadramentos, mistura, F3)      ├ Collision (SphereCast, retorno lento)
 ├ Follow (F4, gameΔ, alvo no filho visual)   └ Shake (pedidos, F6)
 publica ─► ICameraState { Yaw, LockedTarget, LockedDistance } ─► Input 1 (copia para o instantâneo do passo), HUD 50, VFX 10
            Frame data 5, Locomoção 3 e IA 20 leem só o instantâneo de entrada, nunca o ICameraState (item 8)
```
*(Emenda de 2026-12-25, revisão independente C12: o diagrama listava o Frame data 5 e a Locomoção 3 como leitores diretos do `ICameraState`, contra o item 8. Vale o item 8: na simulação, só o Input lê o `ICameraState`, e o faz na etapa 1, ao montar o instantâneo.)*

### Key Interfaces

```csharp
// Realm.Foundation.Abstractions (sem engine) — emenda de 2026-12-24, revisão independente C3.
public interface ICameraState {
    float Yaw { get; }                       // graus, mundo
    LockTarget? LockedTarget { get; }        // ActorId + índice do ponto de trava
    float LockedDistance { get; }            // jogador–alvo, metros
    event Action<LockTarget?> LockChanged;
}
public readonly struct LockTarget { public readonly ActorId Actor; public readonly int LockPointIndex; }   // sem Transform

/// Entrada de quadro da câmera (item 9), separada do buffer de gameplay. Implementada pelo Input (1),
/// consumida só pelo CameraRig (2) no LateUpdate. Bordas gravadas por callback e consumidas uma vez;
/// o delta da órbita é acumulado desde a última leitura. Sem tipos da engine.
public interface ICameraInputSource {
    // Emenda 2026-12-25 (lote do TD, decisão 27): ConsumeOrbitDelta e ConsumeSwitchGesture saíram;
    // o gesto de troca é detectado pelo rig sobre o CameraOrbitInput.
    CameraOrbitInput ConsumeOrbit();                     // PointerDelta acumulado no quadro (zera ao ler) + StickValue atual
    bool ConsumeLockPressed();                           // borda de pressionar a tecla de trava
    bool ConsumeLockReleased();                          // borda de soltar a tecla de trava
    bool IsLockHeld { get; }                             // tecla de trava segurada agora
}

// Realm.Core.Camera (com engine): fica no módulo da câmera, porque tem Transform.
public interface ILockOnCandidate {
    ActorId Actor { get; }
    IReadOnlyList<Transform> LockPoints { get; }
    bool IsLockable { get; }                 // dono controla (morte, transição de fase)
    float FrameSize { get; }                 // para F3
}
public interface ICameraShake { void RequestShake(float intensity, float gameSeconds, ShakeSourceId source); }
```

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`.
- (25) `ILockOnCandidate.IsLockable` vira `LockAvailability Availability { get; }`, `LockAvailability { Lockable, PhaseTransition, Unlockable }` (no módulo da câmera). `PhaseTransition`: solta sem transferir e sem voltar sozinha. `Unlockable` (inclusive morte): transfere pela regra 9.
- (26) `IEngagementSource { int EngagedWithPlayerCount { get; } }` em Abstractions, implementado pela IA (20), lido pelo rig no `LateUpdate`. `ICameraFadeTarget { void SetCameraFade(float alpha01); }` no módulo da câmera, implementado por um componente de apresentação do jogador ligado no bind do nascimento, seguindo o ADR-016 (sem `MaterialPropertyBlock` em material de mundo).
- (27) `ICameraInputSource` passa a: `CameraOrbitInput ConsumeOrbit()` (`Float2 PointerDelta` acumulado no quadro; `Float2 StickValue` atual, integrado pelo rig com `uiDelta`), `bool ConsumeLockPressed()`, `bool ConsumeLockReleased()`, `bool IsLockHeld { get; }`. `ConsumeOrbitDelta` e `ConsumeSwitchGesture` saem: o gesto F2 é detectado pelo rig, com os limiares da câmera, sobre o `CameraOrbitInput`. `CameraOrbitInput` mora em Abstractions.
- (28) `ICameraShake.RequestShake(in ShakeRequest request)`, `ShakeRequest { float Intensity; float GameSeconds; ShakeSourceId Source; Float3 WorldDirection }` (zero = sem direção).

### Implementation Guidelines
- A câmera **must** ser atualizada só pelo orquestrador do ADR-003, depois da pose; **must never** ter `Update`/`LateUpdate` próprio.
- A câmera **must never** escrever em estado de simulação; leitores do passo **must** usar o valor publicado no último `LateUpdate`.
- Órbita **must** usar tempo de interface; seguimento, mistura e retorno **must** usar tempo de jogo.
- O ponto de seguimento e os pontos de trava **must** estar no filho visual interpolado.
- Linha de visão e colisão **must** usar só a máscara `CameraOccluder`; atores não ocluem a câmera.
- Tremor **must** respeitar `amp_max` e `config_tremor`; **must never** mover o ponto de seguimento.
- **Must never** usar Cinemachine no MVP (reavaliar para cinemáticas no VS).
- Leitores da simulação **must** usar o instantâneo de entrada do passo e a raiz de simulação/`ICombatSkeleton` do alvo; **must never** ler o Transform do ponto de trava. *(Emenda de 2026-12-25, revisão independente C12: o `ICombatSkeleton` devolve pose local à raiz (ADR-002, emenda C4); quem precisa de um osso do alvo em mundo o compõe com a raiz de simulação do alvo, lida em `ILocomotionReader` (ADR-010).)*
- A máscara `CameraOccluder` **must** conter só geometria estática; oclusores móveis ficam fora no MVP.
- Colliders **must** ficar só na raiz de simulação (ADR-003), nunca no filho visual.
- Casts de câmera **must** usar `QueryTriggerInteraction.Ignore`, variantes NonAlloc e começar num pivô recuado do ponto de seguimento, com `Physics.CheckSphere` antes para detectar sobreposição inicial.

## Alternatives Considered

### Alternative 1: Cinemachine 3 com `CinemachineBrain` em atualização manual
- **Description**: Câmeras virtuais para livre e travado, `TargetGroup` para enquadrar jogador e alvo, Impulse para tremor.
- **Pros**: Mistura, colisão (Deoccluder) e tremor prontos; editor visual.
- **Cons**: API do CM3 reescrita e sem atualização manual documentada na referência local; dois relógios por componente exigem extensões; lock-on por pontuação e regras de transferência continuam código nosso; o tremor precisa de teto e escala próprios.
- **Rejection Reason**: Ganharíamos colisão e mistura, mas o núcleo do GDD 2 (lock-on, relógios, publicação para o passo) seria código nosso de qualquer forma, com risco de versão a mais.

### Alternative 2: Câmera dentro do passo de simulação
- **Description**: Atualizar a câmera no `Tick`.
- **Pros**: Valor publicado no mesmo passo.
- **Cons**: Órbita em tempo real não cabe num passo de jogo; a câmera seguiria a raiz em degraus; câmera congelaria a órbita sob lentidão.
- **Rejection Reason**: Contradiz a regra 2 do GDD 2 e a separação simulação × visual do ADR-003.

## Consequences

### Positive
- Controle total dos relógios e da ordem; nenhum pacote a verificar.
- Lógica do rig testável em EditMode com candidatos falsos.

### Negative
- Código próprio de mistura, colisão e ruído de tremor.
- Leitores do passo veem o alvo travado com um quadro de atraso.

## Risks
- **Atraso de um quadro no alvo travado afetar o giro do golpe.** Mitigação: o giro só acontece na janela `giro` da preparação, com vários quadros; medir no Nível 0.
- **Colisão pulsando em geometria fina.** Mitigação: `tau_retorno_colisao` mais lento que a aproximação, já no GDD; testar no Nível 0.
- **Ponto de trava no filho visual divergir da hurtbox lógica.** Mitigação: só a câmera e o HUD usam o ponto visual; a simulação usa a raiz do alvo (item 8).

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| camera-e-lock-on.md | Regras 1–4 e F4: alvo, órbita em tempo real, yaw publicado, seguimento em tempo de jogo | `CameraRig` com dois deltas; `ICameraState.Yaw` |
| camera-e-lock-on.md | Regra 5 e F3: enquadramentos com mistura e distância por tamanho | Módulo Framing |
| camera-e-lock-on.md | Regras 6–11, F1 e F2: candidatos, travar, trocar, transferir, quebrar | `LockOnRegistry` + `ILockOnCandidate`; precedência da troca de fase |
| camera-e-lock-on.md | Regra 12: colisão com retorno lento e fade do jogador | `SphereCast` em `CameraOccluder` |
| camera-e-lock-on.md | Regra 13 e F6: tremor com teto e escala | `ICameraShake` |
| camera-e-lock-on.md | Regras 14–15 e CA18: alvo publicado, comportamento por estado, corte ao entrar em Jogando | `ICameraState` como entrada do passo; item 11 |
| vfx-e-particulas.md | Regra 7: raio de trava jogador–alvo e profundidade do glifo | `LockedDistance` publicado |

## Performance Implications
- **CPU**: ≤ 0,2 ms (meta): 1 SphereCast + até N Linecasts por candidato no raio.
- **Memory**: desprezível.
- **Load Time**: nenhum.
- **Network**: não se aplica.

## Migration Plan
Nenhum código existente. O ADR-003 passa a citar este ADR na etapa 4 do `LateUpdate`.

## Validation Criteria
- EditMode: F1 (0,762 contra 0,488, GDD 2), F2 com parede (CA9), transferência e precedência da troca de fase (CA14).
- PlayMode: pausa congela seguimento; lentidão não desacelera a órbita.
- Profiler: ≤ 0,2 ms com 10 candidatos.

## Related
- ADR-003 — ordem do `LateUpdate` e relógios.
- ADR-006 — VFX lê `LockedDistance`.
- GDD: `design/gdd/camera-e-lock-on.md`.
