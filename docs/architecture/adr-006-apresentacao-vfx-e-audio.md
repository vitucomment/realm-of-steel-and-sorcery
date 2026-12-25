# ADR-006: Apresentação de combate — VFX Graph em pool, sinais dedicados e áudio por eventos

## Status
Accepted

## Date
2026-12-24

## Last Verified
2026-12-25 (lote pós-stories). Verificação anterior: 2026-12-24 — contra Unity 6000.7.1f1 (referência local) e os GDDs 10 e 52 aprovados em 71a91c6.

## Decision Makers
Igris (Claude Code), por delegação de Victor em 2026-12-24. Revisão: unity-specialist e technical-director (gate TD-ADR).
Vereditos: unity-specialist BLOQUEADO (glifos antes do pós-processamento) → corrigido; TD-ADR CONCERNS → itens 1–7 aplicados (2026-12-24).

## Summary
VFX (10) e Áudio (52) recebem pedidos por ID vindos dos eventos de quadro (ADR-002), dos acertos (ADR-001) e dos sinais do Frame data, com prioridades, orçamentos, sinais que nunca são cortados e tempo ligado ao ator. Decidimos efeitos comuns em VFX Graph com pool pré-aquecido e reservas de orçamento, sinais de combate num renderizador dedicado (glifos em quads com shader sem oclusão, fora do sistema de partículas), e áudio com o sistema nativo da Unity (pool de `AudioSource` e `AudioMixer` com barramentos), ambos alimentados por um despachante que entrega os pedidos do passo no quadro de renderização.

*(Emenda 2026-12-25 (lote pós-stories): "dos acertos (ADR-001)" acima quer dizer os pedidos que o Impacto (18) faz no estágio 6; quem assina `HitResolved` (HUD, IA, Debug) não pede efeito de impacto.)*

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS), URP |
| **Domain** | Rendering (VFX) e Audio |
| **Layer** | Presentation |
| **Knowledge Risk** | HIGH — 6.7 removeu APIs de áudio obsoletas (`AudioClip.isReadyToPlay`, `AudioSettings.SetDSPBufferSize` e outras) e acrescentou recursos de áudio (resumo); o "Legacy Particle System" da referência local é o sistema de emissores removido em 2018.3, não o `ParticleSystem` atual; Render Graph obrigatório no URP desde 6.4 |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `breaking-changes.md` (6.6 → 6.7: áudio; partículas legadas), `deprecated-apis.md` (Particles), `current-best-practices.md` (áudio 6.7, resumo), `modules/audio.md`, `modules/rendering.md` |
| **Post-Cutoff APIs Used** | Nenhuma nova adotada. Proibidas por remoção no 6.7: `AudioClip.isReadyToPlay` (usar `loadState`), `AudioSettings.SetDSPBufferSize` (usar `GetConfiguration`/`Reset`) |
| **Verification Required** | (1) `VisualEffect.playRate` por instância congela em 0 e retoma sem perder o estado. (2) `VisualEffect` reaproveitado do pool com `Reinit`/`Play` sem alocação. (3) Renderer Feature em `AfterRenderingPostProcessing` (Render Graph) desenha os glifos sobre a geometria, sem pós-processamento, e abaixo do HUD UI Toolkit. (6) Versão do pacote Visual Effect Graph compatível com 6000.7.1f1. (7) `numRealVoices` comporta `vozes_max + 4`. (4) Latência de saída de áudio medida ≤ 36,7 ms a 60 fps (GDD 52, F3) com a configuração de DSP de "melhor latência". (5) `AudioMixer` snapshot de pausa e fade de derrota |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-002 (eventos de quadro em lote, `ICombatSkeleton` para âncoras); ADR-003 (`GameTimeBridge`, relógios, ordem do `LateUpdate`); ADR-004 (definições `vfx.*` e `som.*`, `AssetReference`); ADR-005 (`LockedDistance` e câmera para F3/F4) |
| **Enables** | Épicos de HUD (50) e Impacto (18) que pedem efeitos e sons |
| **Blocks** | Épicos de VFX (10) e Áudio (52) |
| **Ordering Note** | Aceitar junto com o ADR-005 ou depois dele, e depois de ADR-002 a ADR-004 |
| **Amended By** | *(Emenda de 2026-12-25, aceite do ADR-015)* ADR-015 (vibração do controle): `IPresentationQueue` ganha `RequestRumble(in RumbleRequest)` (Key Interfaces) e o despachante ganha a etapa do envelope de vibração, que entrega uma intensidade por quadro a `IRumbleOutput` (Decision §1). *(Emenda de 2026-12-25, aceite do ADR-016)* ADR-016 (pipeline de renderização): no evento `AfterRenderingPostProcessing`, o `SignalRenderer` roda **depois** do `ProtectedEmissivePass` (Decision §3); nada mais muda neste ADR. |

## Context

### Problem Statement
Os pedidos nascem dentro do passo de simulação (eventos de quadro na etapa 3, acertos na etapa 5, sinais do Frame data na etapa 2), mas efeitos e sons vivem no quadro de renderização. O GDD 10 exige classes de prioridade, orçamento com reservas para sinais, redução por distância, glifo com tamanho mínimo na tela e sem oclusão, cores reservadas validadas, efeitos presos ao ator seguindo a velocidade local, e pool sem alocação. O GDD 52 exige eventos por ID com variações, barramentos, sinais nunca cortados com reserva própria, limite de repetição, sons em tempo real (sem mudar tom no hit-stop), pausa por barramento e latência de um quadro + 20 ms.

### Constraints
- RTX 4050 Laptop como alvo de referência; 60 fps.
- Nada criado ou destruído durante a luta (GDD 10, regra 13).
- Licença e origem por clipe obrigatórias (GDD 52, regra 11).
- Sem middleware pago no MVP.

### Requirements
- GDD 10 regras 1–14 e F1–F4; GDD 52 regras 1–13 e F1–F3.

## Decision

### 1. Despachante de apresentação
Um adaptador `FrameEventPresenter` (deste ADR) é o consumidor de `IFrameEventSink` (ADR-002): traduz cada evento de quadro cujo ID seja `som.*` ou `vfx.*` em `RequestSound`/`RequestVfx`, com âncora no osso lógico do evento. VFX e Áudio não assinam eventos de quadro diretamente.

Pedidos de VFX e áudio feitos no passo entram numa fila de apresentação com o índice do passo e a âncora resolvida (osso lógico pelo `ICombatSkeleton`, posição ou superfície com normal). No `LateUpdate`, depois da pose e da câmera (ADR-003/005), o despachante entrega a fila ao VFX e ao Áudio na ordem do passo. *(Emenda de 2026-12-25, revisão independente C11: desde a emenda C4 do ADR-002, o `ICombatSkeleton` devolve pose **local à raiz**. A âncora `Bone` é resolvida em mundo compondo essa pose com a raiz de simulação do ator naquele passo, como faz o Ataque (12) no ADR-010 §5; nunca se usa a pose local como se fosse de mundo.)* O áudio de um sinal e o glifo do mesmo sinal saem no mesmo quadro (GDD 52, F3: `passo_envio = passo_evento_visual`). Efeitos presos a ossos passam a seguir o **osso visual** correspondente do filho visual a partir do primeiro quadro.

*(Emenda de 2026-12-25, aceite do ADR-015)* **Vibração.** Pedidos `RequestRumble` entram na mesma fila, com o índice do passo, e não são entregues antes do `LateUpdate`. No `LateUpdate`, **depois** de entregar VFX e áudio, o despachante passa os pedidos de vibração do quadro ao `RumbleEnvelope` (C# puro, neste módulo, até 8 entradas num array fixo): primeiro lê `IGameClock.IsPaused`/`GameScale` (pausa ou `GameScale` 0 esvazia as entradas e descarta os pedidos do quadro); senão, aceita os pedidos (duração limitada a `duracao_max_vibracao` do Input), envelhece cada entrada por `ΔGameTime × EffectiveSpeed` do `ClockOwner` (checando `IActorRegistry.IsAlive` a cada quadro e caindo para `ActorId.None` se o dono morreu) e combina as entradas vivas por **máximo**, nunca por soma. Por fim chama `IRumbleOutput.SetFrameIntensity(bruta)` uma vez por quadro, mesmo com 0. O `IRumbleOutput` é implementado pelo Input (1), único escritor dos motores. Detalhes e regras no ADR-015 §§ 1, 2 e 4.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`. (10) O sinal tem uma rota só: `RequestSignal`. O despachante entrega o mesmo pedido ao `SignalRenderer` e ao Áudio no mesmo quadro; o Áudio escolhe o som pelo `SignalType` numa tabela de dados própria. Não há `RequestSound` separado para sinal.

### 2. VFX comum: VFX Graph com pool e reservas
- Cada definição `vfx` (não sinal) aponta, por `AssetReference`, para um asset de VFX Graph. No carregamento da cena, o pool pré-aquece `n_pool` instâncias de `VisualEffect` por definição usada na arena.
- O orçamento é contábil, não lido da GPU: cada definição declara `custo` e `pico_particulas`; o VFX mantém a soma das reservas das instâncias vivas (Tocando, Congelado e Terminando) e aplica F1/F2 do GDD 10 antes de tocar, sem ler `aliveParticleCount` da GPU.
- Tempo: o VFX registra cada instância viva no `GameTimeBridge` (ADR-003) com o ator dono, se houver; o bridge é o único escritor de `playRate` (`GameScale × EffectiveSpeed` do ator, ou `GameScale`).
- Pool: instâncias ficam ativas no pool; reuso por `Stop`/`Reinit`/`Play`, nunca `SetActive(false)` (desativar libera buffers de GPU). Propriedades expostas por IDs em cache (`Shader.PropertyToID`/`ExposedProperty`), nunca string.
- Distância (F3) aplica `SetFloat("densidade", ...)` e corte por `d_corte`.
- Atenuação perto de sinal ativo (regra 11) por propriedade exposta `brilho`.

### 3. Sinais: renderizador dedicado depois do pós-processamento
Glifos de sinal não são partículas. Um `SignalRenderer` desenha quads orientados à câmera por um **Renderer Feature do URP no evento `AfterRenderingPostProcessing`, escrito na API Render Graph** (o modo de compatibilidade saiu no 6.4), com shader próprio (`ZTest Always`, sem sombra). Assim os glifos não passam por tonemapping, bloom, color grading, DOF nem motion blur, e as cores reservadas da art bible (4.2) chegam à tela como validadas. O HUD em UI Toolkit de tela é composto depois e fica sempre por cima. O shader expõe escala, contorno extra e predefinição de cor por sinal (GDD 10, regra 12), com tamanho calculado por F4 (mínimo na tela × escala de acessibilidade) usando a profundidade no eixo da câmera e o raio de trava publicado (ADR-005). Os sinais vêm de uma reserva fixa de quads e nunca disputam orçamento. O fim de cada glifo é decidido lendo, a cada quadro, `IActionClock.ReferenceFrame` do ator fonte contra `endReferenceFrame`, respeitando o mínimo de exibição; o renderizador nunca conta tempo próprio, então o glifo congela junto no hit-stop. Faíscas e brilhos de acompanhamento de um sinal, se houver, são VFX comuns da classe Sinal dentro da reserva.

*(Emenda de 2026-12-25, aceite do ADR-016)* **Ordem no `AfterRenderingPostProcessing`:** o `ProtectedEmissivePass` do ADR-016 (§7) roda **antes** do `SignalRenderer`; a ordem completa é `ProtectedEmissivePass` → `SignalRenderer` → (fora do URP) HUD em UI Toolkit. Os glifos continuam por cima das cores protegidas e abaixo do HUD; nada mais muda nesta seção.

### 4. Áudio: sistema nativo
- `AudioService` (C# puro) com pool de `vozes_max` `AudioSource` emprestáveis + 4 exclusivas para sinais, pré-criadas no Bootstrap.
- Barramentos = grupos de um `AudioMixer` (Master → Sinais, Impacto, Ações, Ambiente, Música, UI). Ducking dos sinais por snapshot ou send/receive do mixer; pausa e derrota por snapshot.
- Sons em tempo real: `pitch` nunca é escalado pelo tempo de jogo. Pausa por `AudioListener.pause` (escrito pelo `GameTimeBridge`), com fontes de UI em `ignoreListenerPause`; `AudioMixer.updateMode = UnscaledTime`.
- No Bootstrap, antes do primeiro som: `AudioSettings.GetConfiguration`, ajustar buffer de DSP e `numRealVoices ≥ vozes_max + 4`, e `AudioSettings.Reset`.
- Seleção de variação, limite de repetição e escolha de voz a cortar (F2) no `AudioService`.
- Clipes carregados por `AssetReference` na entrada da cena; estado verificado por `AudioClip.loadState`.
- Ouvinte híbrido (regra 10): `AudioListener` na câmera; para sons de combate próximos, `spatialBlend = 1` com rolloff `Custom` plano, e a atenuação pela distância ao jogador é calculada no serviço e aplicada por `volume`, sem somar com o rolloff 3D.
- Assinaturas (regra 5) são definições `som.sinal.*` distintas; o serviço é genérico por ID (regra 12) e criado pelo Bootstrap sem estado estático (regra 13).

### Architecture Diagram

```
Passo (ADR-003): eventos de quadro (etapa 3), sinais (etapa 2), acertos (etapa 5)
        └─► PresentationQueue (índice do passo, ID, âncora lógica)
LateUpdate: pose → câmera → PresentationDispatcher
        ├─► VfxService ── pool VisualEffect (VFX Graph) ── orçamento contábil, F1–F3, playRate
        ├─► SignalRenderer ── quads ZTest Always, F4, reserva fixa (depois do ProtectedEmissivePass, ADR-016)
        ├─► AudioService ── pool AudioSource + AudioMixer (barramentos, snapshots), F1–F3
        └─► RumbleEnvelope ── 8 entradas, máximo, pausa esvazia ─► IRumbleOutput (Input)   [Emenda de 2026-12-25, aceite do ADR-015]
```

### Key Interfaces

```csharp
// Contrato em Realm.Foundation.Abstractions (emenda do ADR-009); a fila concreta continua neste módulo.
public interface IPresentationQueue {
    void RequestVfx(DefHandle vfx, in Anchor anchor, ContinuousId? handle = null);
    void StopVfx(ContinuousId handle);
    void RequestSignal(SignalType type, ActorId source, int endReferenceFrame);
    void RequestSound(DefHandle som, in Anchor anchor);
    void RequestRumble(in RumbleRequest request);   // Emenda de 2026-12-25, aceite do ADR-015
}
public readonly struct Anchor { /* Bone(ActorId, CombatBoneId) | World(Float3) | Surface(Float3 point, Float3 normal) | Ui */ }
// Emenda de 2026-12-25, revisão independente C11: Anchor mora com IPresentationQueue em Abstractions
// (noEngineReferences: true, ADR-007), então usa Float3 de Realm.Shared, e não Vector3. A conversão
// para Vector3 é do despachante, com engine, no LateUpdate. SignalType e ContinuousId também ficam em Abstractions.

// (Emenda de 2026-12-25, aceite do ADR-015) Tipos novos em Abstractions, sem engine:
public readonly struct RumbleRequest {
    public readonly float Intensity;      // 0–1, já normalizada por quem pede, antes da escala do jogador
    public readonly float Duration;       // segundos de tempo de jogo, contados no relógio do dono
    public readonly ActorId ClockOwner;   // ActorId.None = só GameTime
}
public interface IRumbleOutput {          // implementado pelo Input (1); chamado só pelo despachante
    void SetFrameIntensity(float raw01);  // uma vez por LateUpdate, mesmo com 0
}
```

### Implementation Guidelines
- Sistemas de jogo **must** pedir efeitos e sons só por `IPresentationQueue` com IDs do catálogo; **must never** instanciar prefab, chamar `VisualEffect.Play` ou `AudioSource.Play` diretamente.
- Nada de `Instantiate`/`Destroy` de efeitos ou fontes durante a luta; tudo **must** sair de pools pré-aquecidos.
- O orçamento de VFX **must** ser contábil (reservas declaradas); **must never** depender de leitura de contagem da GPU.
- Glifos de sinal **must** ser desenhados pelo `SignalRenderer`; **must never** entrar no orçamento de partículas.
- O áudio **must never** escalar `pitch` pelo tempo de jogo; pausa por `Pause`/`UnPause` e snapshots.
- **Must never** usar `AudioClip.isReadyToPlay` ou `AudioSettings.SetDSPBufferSize` (removidos no 6.7).
- A validação do catálogo (ADR-004) **must** checar `cores_emissivas`, `licenca` e `origem`.
- Efeitos de combate **must** usar VFX Graph; `ParticleSystem` (Shuriken, não obsoleto) só por exceção registrada, sempre sob o `GameTimeBridge`.
- O `SignalRenderer` **must** ler o tempo da fonte por `IActionClock`; **must never** contar timer próprio.
- `playRate` e pausa **must** ser escritos só pelo `GameTimeBridge`.

## Alternatives Considered

### Alternative 1: `ParticleSystem` (Shuriken) para todos os efeitos
- **Description**: Sistema de partículas na CPU com `simulationSpeed` por instância.
- **Pros**: Contagem de partículas lida na CPU, sem GPU readback; maduro.
- **Cons**: Custo de CPU maior com muitas faíscas; simulação na CPU disputa o orçamento com a lógica de combate. (Não está obsoleto: o que a engine removeu foi o sistema de emissores antigo, em 2018.3.)
- **Rejection Reason**: Desempenho na GPU e o orçamento contábil, que elimina a vantagem da contagem na CPU.

### Alternative 2: Glifos de sinal como efeitos de VFX Graph
- **Description**: Sinal como mais um efeito, com prioridade máxima.
- **Pros**: Um sistema só.
- **Cons**: Tamanho mínimo na tela, ausência de oclusão e "nunca cortado" exigiriam exceções no orçamento e no shader do VFX; leitura do sinal é o requisito mais crítico do combate.
- **Rejection Reason**: Isolar o sinal num caminho simples e garantido reduz o risco no ponto que mais importa.

### Alternative 3: FMOD ou Wwise
- **Description**: Middleware de áudio com barramentos, variações e limites nativos.
- **Pros**: Ferramentas de autoria e mixagem superiores; limites de vozes por evento.
- **Cons**: Licença e integração extra; versão compatível com 6.7 a verificar; o MVP tem poucas dezenas de eventos.
- **Rejection Reason**: O sistema nativo com `AudioMixer` cobre o MVP; reavaliar no VS se o número de eventos e a mixagem crescerem.

## Consequences

### Positive
- Sinais isolados e garantidos; orçamento previsível sem leitura da GPU.
- Um ponto de entrega coerente com o passo fixo e a interpolação.
- Sem middleware nem licença extra.

### Negative
- Até um quadro entre o passo do evento e a aparição (aceito pelo GDD 52, F3).
- Custos e picos de partículas precisam ser declarados e mantidos em cada definição.
- Shader próprio de glifo a manter.

## Risks
- **Picos declarados errados estourarem a GPU.** Mitigação: o Debug (56) compara reserva declarada com a contagem real em desenvolvimento (leitura lenta permitida só lá).
- **Latência de áudio acima da meta no PC.** Mitigação: verificação 4; ajustar a configuração de DSP pela API nova do 6.7. *(Emenda de 2026-12-25, spike de verificação: o buffer padrão de 1024×4 já soma 85,3 ms, acima dos 36,7 ms. O projeto usa a configuração de "melhor latência" (256×4, 21,3 ms de buffer). A medição de ponta a ponta com microfone continua pendente com Victor.)*
- **`playRate` 0 não congelar algum bloco do VFX Graph.** Mitigação: verificação 1; fallback `pause = true`.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| vfx-e-particulas.md | Regras 1–3: efeito por ID, pedido com âncora, classes | `IPresentationQueue` + definições `vfx` |
| vfx-e-particulas.md | Regra 4: tempo do ator e congelamento no hit-stop | `playRate` por instância com velocidade local |
| vfx-e-particulas.md | Regras 5–7 e F4: sinal com janela, nunca cortado, tamanho mínimo sem oclusão | `SignalRenderer` com reserva e shader `ZTest Always` |
| vfx-e-particulas.md | Regra 8, F1 e F2: orçamento com reservas | Orçamento contábil por reserva declarada |
| vfx-e-particulas.md | Regra 9 e F3: distância | Densidade e corte por definição |
| vfx-e-particulas.md | Regras 10–11: cores reservadas, atenuação perto do sinal | Validação no catálogo; propriedade `brilho` |
| vfx-e-particulas.md | Regras 13–14: pool, fim de cena | Pool pré-aquecido; devolução em Carregando |
| audio.md | Regras 1–3, 6, 8: evento por ID, variação, barramentos, repetição | `AudioService` + `AudioMixer` |
| audio.md | Regras 4, 7 e F2: sinais nunca cortados, reserva de 4 | Pool normal emprestável + 4 exclusivas |
| audio.md | Regra 9: tempo real, pausa, derrota | `pitch` fixo, `Pause`, snapshots |
| audio.md | Regra 10: ouvinte híbrido | Atenuação por distância ao jogador para combate próximo |
| audio.md | F3: mesmo passo do visual, latência | Despachante único; verificação 4 |
| audio.md | Regra 11: licença e origem | Validação do catálogo |
| audio.md | Regras 5, 12 e 13: assinaturas, genérico, sem estático | Definições `som.sinal.*`; serviço por ID criado pelo Bootstrap |
| vfx-e-particulas.md | Regra 12: escala, contorno e cores alternativas dos glifos | Propriedades do shader do `SignalRenderer` |

## Performance Implications
- **CPU**: despachante O(pedidos); áudio O(vozes); glifos O(sinais ativos).
- **GPU**: VFX Graph dentro de `teto_vfx`/`teto_particulas` (GDD 10); glifos ≤ 0,1 ms.
- **CPU de áudio**: meta ≤ 0,5 ms por quadro no `AudioService`.
- **Memory**: pools pré-aquecidos por cena; clipes por `AssetReference`.
- **Load Time**: pré-aquecimento no Carregando (participante de prontidão do ADR-003).
- **Network**: não se aplica.

## Migration Plan
Nenhum código existente. Instalar o pacote Visual Effect Graph no projeto no primeiro sprint de apresentação.

## Validation Criteria
- PlayMode: hit-stop congela faíscas e rastro do atacante e do alvo e nada mais (GDD 10, regra 4).
- PlayMode: teste adicional de F2 do GDD 10 (19.990 partículas + poeira + sinal) recusa a poeira e mostra o sinal.
- PlayMode: com 32 sons comuns, um sinal substitui o de menor prioridade no mesmo passo (GDD 52, CA2).
- Captura: glifo visível atrás de coluna fina; HUD por cima do glifo.
- Medição: latência de áudio ≤ 36,7 ms a 60 fps.

## Related
- ADR-001, ADR-002, ADR-003, ADR-004, ADR-005.
- *(Emenda de 2026-12-25)* ADR-015 (vibração pela fila e envelope no despachante) e ADR-016 (ordem dos passes depois do pós), ambos emendam este ADR.
- GDDs: `design/gdd/vfx-e-particulas.md`, `design/gdd/audio.md`.
