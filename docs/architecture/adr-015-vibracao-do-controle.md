# ADR-015: Vibração do controle — pedido pela fila de apresentação, envelope em tempo de jogo e motores escritos só pelo Input

## Status
Accepted

## Date
2026-12-25

## Last Verified
2026-12-25 — contra Unity 6000.7.1f1: a referência local (`docs/engine-reference/unity/`) não cobre háptica; a API foi conferida no código-fonte do pacote `com.unity.inputsystem` 6.7.0 que vem com o editor instalado (`Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.inputsystem`). GDDs 1 e 18 aprovados.

## Decision Makers
Igris (Claude Code), por delegação de Victor em modo autônomo (2026-12-25). Revisões: unity-specialist (APROVADO COM NOTAS) e technical-director (gate TD-ADR, CONCERNS), itens aplicados; detalhes em "Revisões" no fim do documento.

## Summary
O GDD do Input (1, regra 13) pede um serviço de vibração do controle que recebe pedidos (intensidade 0–1, duração) do Impacto (18) e de outros sistemas, com `escala_vibracao` (0 desliga) e teto `vibracao_max`, sem vibração no esquema Teclado+Mouse nem com o tempo de jogo parado; é a única lacuna de núcleo do MVP (TR-input-003). Decidimos que a vibração é **apresentação**: a simulação só enfileira `RequestRumble` na `IPresentationQueue` (ADR-006); o despachante, no `LateUpdate`, mantém o envelope em tempo de jogo do ator dono (congela no hit-stop, é descartado na pausa) e entrega uma intensidade por quadro a `IRumbleOutput` (Abstractions), implementado pelo Input, único módulo que toca no `Gamepad`, aplica escala, teto e esquema e chama `SetMotorSpeeds` só quando o valor muda.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS) |
| **Domain** | Input |
| **Layer** | Core (o serviço é do Input, 1; o envelope roda no despachante da Presentation, ADR-006) |
| **Knowledge Risk** | HIGH no domínio (o Input System virou pacote do núcleo no 6.7, VERSION.md e `breaking-changes.md` 6.6 → 6.7, resumo). A API de háptica usada é anterior ao corte (Input System 1.x) e foi confirmada no código do pacote 6.7.0 instalado, sem mudança de assinatura |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `modules/input.md` (sem seção de háptica), `breaking-changes.md` (Input System como pacote do núcleo), `deprecated-apis.md` (Input); código-fonte do pacote 6.7.0 instalado: `InputSystem/Runtime/Devices/Gamepad.cs` (`SetMotorSpeeds`, `PauseHaptics`, `ResumeHaptics`, `ResetHaptics`), `Devices/Haptics/DualMotorRumble.cs`, `IDualMotorRumble.cs`, `IHaptics.cs`, `InputSystem.cs` (`InputSystem.PauseHaptics/ResumeHaptics/ResetHaptics` estáticos), `DocCodeSamples.Tests/GamepadHapticsExample.cs` |
| **Post-Cutoff APIs Used** | Nenhuma nova. Usadas (pré-corte, confirmadas no código 6.7.0): `Gamepad.SetMotorSpeeds(float low, float high)` (valores presos em [0, 1] pelo próprio pacote; envia `DualMotorRumbleCommand`), `InputSystem.ResetHaptics()` (só no descarte, como última barreira). **Não usadas de propósito:** `PauseHaptics`/`ResumeHaptics` (Decision §4) e `Gamepad.ResetHaptics()` para parar um controle (condicional ao valor guardado em C#; Decision §3) |
| **Verification Required** | (1) **unverified:** no Windows, controle Xbox (XInput) e DualSense/DualShock 4 (HID, USB) vibram com `SetMotorSpeeds` no 6000.7.1f1; a referência local não cobre háptica por dispositivo. **Provável falha conhecida:** no código do pacote 6.7.0, `DualSenseGamepadHID.SetMotorSpeeds` envia sempre o relatório USB, com o comentário `////FIXME: Bluetooth reports are not working`, então o DualSense por Bluetooth provavelmente não vibra; e o mesmo relatório leva a cor da barra de luz (preta, se nunca definida), então vibrar pode apagar a barra. (2) **unverified:** ao sair do Play Mode (sem recarga de domínio) e ao fechar o Player, os motores param sozinhos; mitigado pelo `InputSystem.ResetHaptics()` explícito no descarte do serviço, e o teste confirma que nada fica vibrando. (3) **unverified:** controle desconectado vibrando e reconectado não volta a vibrar com o valor antigo. (4) **unverified:** qual versão do `com.unity.inputsystem` o `manifest.json` do projeto resolve (a 6.7.0 do núcleo ou uma 1.x mantida na atualização, `breaking-changes.md`); a API de háptica é a mesma nas duas, mas a confirmação vale para a versão resolvida. (5) **unverified:** com o Steam Input ativo para o controle, a vibração chega ao dispositivo. (6) Latência: pedido enfileirado no quadro N gera `SetMotorSpeeds` no `LateUpdate` de N (teste automático); a percepção no hardware ≤ 2 quadros a 60 fps é verificação manual |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-003 (Accepted): `IGameClock` (`GameTime`, `GameScale`, `IsPaused`), ordem do `LateUpdate`, pausa por pedidos (foco e controle desconectado entram como pausa). ADR-006 (Accepted): despachante e `IPresentationQueue`. ADR-007 (Accepted): contratos em `Realm.Foundation.Abstractions`, `Unity.InputSystem` só em `Realm.Core.Input`. ADR-002 (Accepted): `IActionClock.EffectiveSpeed` do ator dono. ADR-009 (Accepted): `ActorId`, `IPresentationQueue` em Abstractions. ADR-004 (Accepted): `escala_vibracao` e `vibracao_max` como dados do Input |
| **Enables** | Nenhum ADR. O remapeamento (TR-input-004), que a lista de ADRs obrigatórios juntava a este, fica para um ADR próprio no VS, junto com a persistência do ADR de save |
| **Blocks** | História de vibração do épico de Input (1) e a de tremor e vibração do épico de Impacto (18), regra 11. Nenhuma história existe ainda em `production/` |
| **Ordering Note** | Ao ser aceito, emenda o ADR-006 (Key Interfaces: `IPresentationQueue` ganha `RequestRumble`; Decision §1: o despachante entrega também a vibração). A linha **Amended By** do ADR-006 e a entrada `presentation_requests` do registro são atualizadas na aceitação, não antes |

## Context

### Problem Statement
O Impacto (18, regra 11) pede vibração proporcional ao nível do golpe quando o jogador é atacante ou alvo, e o Input (1, regra 13) é o dono do serviço: escala do jogador, teto, nada no Teclado+Mouse, nada com o tempo parado, e vibração em curso para ao pausar (Edge Cases do GDD 1). O pedido nasce dentro do passo de simulação (etapa 5, pipeline do Dano), mas o motor é um dispositivo de hardware que roda em tempo real, fora do relógio de jogo, como o áudio e o VFX do ADR-006. Três coisas precisam de dono antes do épico de Input/Impacto: por onde o pedido viaja sem a simulação tocar a engine, em que relógio a duração corre (hit-stop local, pausa, lentidão global do golpe final) e quem é o único escritor dos motores.

### Constraints
- Módulos sem engine (5, 13, 15, 16, 58) só enxergam `Realm.Shared` e `Realm.Foundation.Abstractions` (ADR-007 §3); o Impacto (18) tem engine, mas pede efeitos só pela `IPresentationQueue` (ADR-006, padrão `direct_presentation_play`).
- `Unity.InputSystem` só pode ser referenciado por `Realm.Core.Input` e seus Authoring/DevTools (ADR-007 §7).
- `Time.timeScale` fica sempre em 1 (ADR-003); quem roda no relógio da engine não para sozinho.
- Nenhum estado estático (GDD 1, regra 15; ADR-003): o serviço é instância criada pelo Bootstrap e injetada.
- Sem alocação por quadro em combate.
- Meta de acessibilidade do projeto: Basic. A vibração é linha **Standard** (opcional) em `design/accessibility-requirements.md`, mas a regra 13 do GDD 1 exige `escala_vibracao` com 0 desligando, então a opção é obrigatória pela exceção "exigida por GDD". A tela da opção é das Configurações (53, VS); no MVP o valor vem dos dados.

### Requirements
- GDD 1, regra 13: pedidos (intensidade 0–1, duração), `× escala_vibracao`, limitados a `vibracao_max`; sem vibração com Teclado+Mouse ativo nem com o tempo de jogo parado. Critério 12: escala 0,5 e pedido 1,0 → motor 0,5; escala 1,0 e pedido 1,0 → 0,8; pausa → 0.
- GDD 1, Edge Cases: pedido com o tempo parado (Derrota, pausa) é descartado; vibração em curso para ao pausar.
- GDD 1, regra 15: serviço sem estado estático, criado pelo Bootstrap.
- GDD 18, regra 11: pedido só quando o jogador está envolvido, com a mesma intensidade normalizada do tremor (metade sem trava e de longe).
- Princípios fixados pela arquitetura para este ADR: vibração é apresentação, disparada pelo despachante do ADR-006, nunca pela simulação; o hit-stop e a pausa congelam ou param a vibração; ela respeita a opção de acessibilidade.

## Decision

### 1. O pedido viaja pela fila de apresentação
A `IPresentationQueue` (Abstractions, ADR-006/009) ganha `RequestRumble(in RumbleRequest)`. `RumbleRequest` (Abstractions, sem engine) carrega `Intensity` (0–1, já normalizada por quem pede), `Duration` (segundos de tempo de jogo) e `ClockOwner` (`ActorId` cujo tempo local conta a duração; `ActorId.None` para usar só o `GameTime`). O Impacto (18) chama `RequestRumble` na etapa 5, no mesmo lugar em que pede o tremor à Câmera (2), com `ClockOwner` = o jogador. Nenhum sistema de jogo conhece o `Gamepad`, o Input nem `IRumbleOutput`.

A fila guarda o pedido com o índice do passo, como os de VFX e áudio, e não o entrega antes do `LateUpdate`. Um pedido enfileirado num passo em que o jogo entra em pausa logo depois é descartado na entrega (§4).

### 2. O despachante mantém o envelope em tempo de jogo
No `LateUpdate`, depois de entregar VFX e áudio, o despachante do ADR-006 passa os pedidos de vibração do quadro a um `RumbleEnvelope` (C# puro, no módulo do despachante), que guarda até `MaxRumbleEntries = 8` entradas ativas num array fixo:

- **Envelhecimento.** A cada quadro, cada entrada perde `ΔGameTime × velocidade_local(ClockOwner)`, em que `ΔGameTime` é a diferença de `IGameClock.GameTime` desde o quadro anterior (já inclui `GameScale`, a lentidão global F1 e a pausa) e `velocidade_local` é `IActionClock.EffectiveSpeed` do dono, lida pelo mesmo acesso por ator que o `GameTimeBridge` e o `SignalRenderer` já usam (ADR-006 §2–§3); sem dono, 1. Nenhuma leitura de `Time.*`.
- **Dono vivo.** O envelope guarda `ClockOwner` por mais de um lote, o que o ADR-009 só permite com checagem de geração: a cada quadro ele chama `IActorRegistry.IsAlive(ClockOwner)` e, se o ator morreu ou o slot foi reaproveitado, troca o dono por `ActorId.None` (velocidade 1) sem disparar assert. É uma exceção análoga à do `SignalRenderer`, que também lê o relógio de um ator por vários quadros. Na descarga da arena (Carregando), o envelope é esvaziado.
- **Teto de duração.** Na entrada, a duração é limitada a `duracao_max_vibracao` (dado do Input, ADR-004; padrão 0,5 s, faixa 0,1–1 s, valor provisório a registrar no GDD 1). O Input continua dono da segurança tátil, sem depender de quem pede.
- **Hit-stop congela.** No hit-stop do jogador, a velocidade local cai para `vel_hitstop` (0,1 por padrão; 0 congela de vez): a contagem quase para e o motor **segura** o nível durante o congelamento, terminando depois dele. É o mesmo comportamento das faíscas presas ao ator (GDD 10, regra 4): o golpe pesa no congelamento.
- **Combinação.** A intensidade do quadro é o **máximo** das entradas vivas, nunca a soma (três acertos num giro não saturam o motor). Envelope retangular no MVP: nível constante até a duração acabar.
- **Lotação.** Com as 8 entradas ocupadas, um pedido novo substitui a entrada de menor intensidade se for maior que ela; senão é descartado.
- **Ordem no quadro.** Primeiro o envelope lê `IsPaused`/`GameScale` (§4); só se o jogo não estiver parado os pedidos do quadro entram e as entradas envelhecem.
- **Entrega.** O despachante chama `IRumbleOutput.SetFrameIntensity(bruta)` **uma vez por quadro**, mesmo com 0, para o Input poder desligar o motor.

### 3. O Input é o único escritor dos motores
`RumbleService` (`Realm.Core.Input`, com engine) implementa `IRumbleOutput` e é o único código do projeto que chama API de háptica:

- **Fórmula** (GDD 1, regra 13 e critério 12): `motor = min(bruta × escala_vibracao, vibracao_max)`, aplicada igual aos dois motores (`SetMotorSpeeds(motor, motor)`) no MVP.
- **Esquema.** Só vibra o `Gamepad` do esquema Controle ativo, o último usado que o Input já rastreia pela regra 3 (nunca `Gamepad.current` às cegas). Com Teclado+Mouse ativo, a saída é 0. Quando o esquema ou o controle ativo muda, o controle anterior recebe `SetMotorSpeeds(0, 0)` antes de o novo receber qualquer valor, e o último valor escrito volta a 0 no cache.
- **Escrita só na mudança.** `SetMotorSpeeds` envia um comando ao dispositivo a cada chamada (código do pacote), então o serviço guarda o último valor escrito e só escreve de novo quando a diferença passa de `epsilon_motor = 0,01` ou na **transição** para 0 (uma escrita só, não a cada quadro em 0). Para parar um controle, o serviço usa `SetMotorSpeeds(0, 0)` no aparelho, e não `ResetHaptics()` do aparelho: no código do pacote, o reset só envia comando se o valor guardado em C# indicar que está vibrando (`isRumbling`; no DualShock/DualSense, `HasValue`), e vira no-op se o valor guardado e o hardware divergirem, como numa reconexão.
- **Dados.** `escala_vibracao` (padrão 1,0, faixa 0–1) e `vibracao_max` (padrão 0,8, faixa 0,3–1) vêm da definição de dados do Input (ADR-004). No VS, as Configurações (53) escrevem `escala_vibracao` por `IRumbleSettings.Scale`, da API pública do Input; a mudança vale no quadro seguinte, e 0 desliga na hora.
- **Descarte e início.** O `GameRoot` descarta a composição em `OnDestroy`/`OnApplicationQuit` (o que cobre a saída do Play Mode e o fechamento do jogo); no `Dispose`, o serviço zera o controle ativo com `SetMotorSpeeds(0, 0)` e chama `InputSystem.ResetHaptics()` como última barreira para os demais. Sem recarga de domínio, o dispositivo pode guardar o último valor entre sessões de Play; por isso, na construção, o serviço também escreve 0 no controle ativo e zera o cache. Um travamento do processo não passa por nenhum dos dois: risco aceito.
- **Desconexão.** Se o controle ativo some, o serviço solta a referência sem chamar nada nele; o Input já pede a pausa com motivo "controle" (GDD 1, regra 12), e a pausa limpa o envelope (§4).

### 4. Pausa e tempo parado param e descartam
Quando `IGameClock.IsPaused` é verdadeiro ou `GameScale` é 0 (pausa por menu, foco ou controle, Derrota congelada, pausa de debug), o `RumbleEnvelope` **esvazia** todas as entradas e descarta os pedidos do quadro, e o `RumbleService` força 0 como segunda barreira. Ao sair da pausa nada volta a vibrar: o GDD 1 diz que a vibração em curso "para ao pausar", e um tremor de 100 ms retomado depois de um menu parece defeito.

Por isso `PauseHaptics`/`ResumeHaptics` **não** são usados: o código do pacote mostra que `PauseHaptics` zera os motores guardando os valores e `ResumeHaptics` os reenvia, que é exatamente o "retomar" que o GDD não quer. A lentidão global do golpe final (`GameScale` 0,5 por 0,5 s) não é pausa: o envelope só envelhece mais devagar.

### Architecture Diagram

```
Passo (ADR-003), etapa 5: Dano (15) → Impacto (18, IImpactStage)
        ├─► ICameraShake (2)                     tremor (já existente)
        └─► IPresentationQueue.RequestRumble     (Abstractions; Intensity, Duration, ClockOwner)
LateUpdate: pose → câmera → PresentationDispatcher (ADR-006)
        ├─► VfxService / SignalRenderer / AudioService          (sem mudança)
        └─► RumbleEnvelope (C# puro: 8 entradas, ΔGameTime × EffectiveSpeed, máximo, pausa esvazia)
                └─► IRumbleOutput.SetFrameIntensity(bruta)      (Abstractions; uma vez por quadro)
                        └─► RumbleService (Realm.Core.Input): min(bruta × escala, vibracao_max),
                              esquema ativo, escreve só na mudança → Gamepad.SetMotorSpeeds(m, m)
Dispose da composição → InputSystem.ResetHaptics()
```

### Key Interfaces

```csharp
// Realm.Foundation.Abstractions (sem engine) — novos tipos deste ADR.
/// Pedido de vibração feito pela simulação. Intensidade já normalizada por quem pede.
public readonly struct RumbleRequest {
    public readonly float Intensity;      // 0–1, antes da escala do jogador
    public readonly float Duration;       // segundos de tempo de jogo, contados no relógio do dono
    public readonly ActorId ClockOwner;   // ActorId.None = só GameTime
    public RumbleRequest(float intensity, float duration, ActorId clockOwner) { /* ... */ }
}

/// Saída de vibração; implementada pelo Input (1), chamada só pelo despachante (ADR-006).
public interface IRumbleOutput {
    /// Intensidade bruta do quadro (máximo do envelope). Chamado uma vez por LateUpdate, mesmo com 0.
    void SetFrameIntensity(float raw01);
}

// Emenda ao contrato do ADR-006 (aplicada na aceitação deste ADR):
public interface IPresentationQueue {
    void RequestVfx(DefHandle vfx, in Anchor anchor, ContinuousId? handle = null);
    void StopVfx(ContinuousId handle);
    void RequestSignal(SignalType type, ActorId source, int endReferenceFrame);
    void RequestSound(DefHandle som, in Anchor anchor);
    void RequestRumble(in RumbleRequest request);   // novo (ADR-015)
}

// Realm.Core.Input (com engine) — API pública do Input para as Configurações (53, VS).
public interface IRumbleSettings {
    /// escala_vibracao, 0–1; 0 desliga. Vale no quadro seguinte.
    float Scale { get; set; }
}
```

### Implementation Guidelines
- Sistemas de jogo **must** pedir vibração só por `IPresentationQueue.RequestRumble`; **must never** referenciar `Gamepad`, `InputSystem`, `IRumbleOutput` ou o `RumbleService`.
- Só o `RumbleService` (`Realm.Core.Input`) **may** chamar `SetMotorSpeeds` e `ResetHaptics`; nenhum outro código **must** chamar API de háptica.
- `IRumbleOutput.SetFrameIntensity` **must** ser chamado só pelo despachante, uma vez por `LateUpdate`, inclusive com 0.
- A duração **must** envelhecer por `ΔGameTime × EffectiveSpeed` do dono; **must never** usar `Time.deltaTime`, `Time.unscaledDeltaTime` ou timer próprio em tempo real.
- Intensidades simultâneas **must** combinar por máximo; **must never** somar.
- Com `IsPaused` ou `GameScale == 0`, o envelope **must** esvaziar e descartar os pedidos do quadro; **must never** retomar vibração depois da pausa (`PauseHaptics`/`ResumeHaptics` proibidos).
- O `RumbleService` **must** aplicar `min(bruta × escala_vibracao, vibracao_max)` e saída 0 com Teclado+Mouse ativo.
- O `RumbleService` **must** escrever no dispositivo só quando o valor muda além de `epsilon_motor` ou na transição para 0; **must** parar um controle com `SetMotorSpeeds(0, 0)`, nunca só com `ResetHaptics()` do aparelho; **must** escrever 0 na construção e no `Dispose`, e chamar `InputSystem.ResetHaptics()` no `Dispose`.
- O envelope **must** checar `IActorRegistry.IsAlive(ClockOwner)` a cada quadro e cair para `ActorId.None` se o dono morreu; **must** limitar a duração a `duracao_max_vibracao` na entrada; **must** checar a pausa antes de aceitar os pedidos do quadro.
- `RumbleEnvelope` e a fórmula do `RumbleService` **must** ser testáveis sem cena: o envelope é C# puro com relógio falso; a escrita no dispositivo fica atrás de um adaptador fino (`IGamepadMotor`, interno ao Input) trocado por um falso nos testes.
- Nada de estado estático; o `RumbleService` é registrado pelo `InputInstaller` (ADR-007 §4) e o `RumbleEnvelope` pelo instalador do despachante.

## Alternatives Considered

### Alternative 1: o Impacto chama o serviço de vibração do Input diretamente (texto literal do GDD 18)
- **Description**: `IRumbleService.Request(intensidade, duração)` exposto pelo Input e chamado pelo Impacto no passo; o Input conta a duração e escreve os motores.
- **Pros**: Um caminho a menos; segue a frase "pedido de vibração ao Input (1)" do GDD 18 ao pé da letra.
- **Cons**: A simulação passa a disparar saída de hardware no meio do passo (com 0 ou 2 passos por quadro, a escrita sai em quadros irregulares); o Input precisaria de um relógio de jogo por ator para o hit-stop e de uma segunda regra de pausa; a seta Feature → Core.Input vira dependência de saída, e o registro já proíbe saída direta de apresentação (`direct_presentation_play`).
- **Rejection Reason**: Contraria o princípio fixado (vibração é apresentação, disparada pelo despachante) e duplica a lógica de tempo que o ADR-006 já centraliza.

### Alternative 2: envelope e duração em tempo real, dentro do Input
- **Description**: O despachante repassa cada pedido ao Input, que conta a duração com `Time.unscaledDeltaTime` e corta tudo na pausa.
- **Pros**: O Input fica autocontido; nenhum acesso a `IActionClock` fora da simulação.
- **Cons**: O hit-stop não congela a vibração (ela acabaria no meio do congelamento, justo no momento que o GDD 18 quer pesado); a lentidão global do golpe final não alongaria a vibração; viola o modelo de tempo do ADR-003, em que o tempo real é só da interface.
- **Rejection Reason**: O princípio "o hit-stop congela a vibração" não é atendido.

### Alternative 3: parar o motor durante o hit-stop
- **Description**: Com a velocidade local do jogador abaixo de 1, o motor vai a 0 e volta quando o hit-stop termina.
- **Pros**: Simples; o "congelamento" fica literal (nada se move, nada vibra).
- **Cons**: Corta a vibração exatamente no quadro do acerto, que é quando ela deve ser sentida; o retorno tátil passaria a chegar 50–120 ms depois do golpe.
- **Rejection Reason**: Esvazia o propósito da regra 11 do GDD 18. Segurar o nível com a contagem congelada atende o princípio sem perder o impacto.

### Alternative 4: `PauseHaptics`/`ResumeHaptics` na pausa
- **Description**: Ao pausar, `InputSystem.PauseHaptics()`; ao sair, `ResumeHaptics()`.
- **Pros**: API pronta do Input System; uma linha em cada transição.
- **Cons**: `ResumeHaptics` reenvia os valores guardados, retomando a vibração depois do menu; o GDD 1 manda parar e descartar.
- **Rejection Reason**: Comportamento oposto ao do GDD. Reavaliar só se um GDD futuro pedir retomada.

### Alternative 5: perfis de vibração por ID no catálogo (`vibracao.*`), como `som.*` e `vfx.*`
- **Description**: Definições com curva, duração e mistura grave/agudo por motor, pedidas por `DefHandle`.
- **Pros**: Autoria rica, motores separados, curvas de ataque e decaimento.
- **Cons**: O GDD só pede intensidade e duração; o MVP tem uma fonte (Impacto) com três níveis; mais um tipo de definição a validar.
- **Rejection Reason**: Excesso para o MVP. O `RumbleRequest` pode ganhar um `DefHandle` opcional no VS sem quebrar quem já pede por intensidade.

## Consequences

### Positive
- A simulação continua sem tocar hardware; a vibração segue as mesmas regras de tempo de VFX e áudio (congela no hit-stop, para na pausa, desacelera na lentidão global).
- Um único escritor dos motores, com fórmula, esquema e opção de acessibilidade num lugar só e testável sem cena.
- Nenhuma aresta nova entre assemblies: tudo passa por Abstractions; `Unity.InputSystem` continua só no Input.
- Envio ao dispositivo só quando o valor muda.

### Negative
- O comando sai no `LateUpdate` do mesmo quadro do passo do acerto, como o áudio (GDD 52, F3); a percepção no hardware (≤ 2 quadros) é verificação manual.
- Emenda o contrato `IPresentationQueue` de um ADR já aceito (ADR-006); toda implementação falsa da fila nos testes ganha um método.
- No MVP os dois motores recebem o mesmo valor; sem textura grave/aguda até um ADR ou emenda de VS.
- O hit-stop alonga a vibração pela duração do congelamento (de 50 a 120 ms com `vel_hitstop` 0,1); é intencional, mas soma ao `vibracao_max` na percepção de conforto.

## Risks
- **Controle sem vibração em algum modelo (Steam Input; DualSense por Bluetooth, provável pelo `FIXME` do pacote 6.7.0).** Mitigação: verificações 1 e 5 com os controles de Victor; o jogo não depende de vibração para nenhuma informação (o sinal é visual e sonoro). Se o DualSense por Bluetooth falhar, registrar como limitação conhecida; nunca fazer contorno com relatório HID próprio sem emenda.
- **Barra de luz do DualSense apagada ao vibrar** (o relatório de motor leva a cor; sem cor definida, vai preta). Mitigação: aceito no MVP, que não usa a barra; se um sistema passar a usá-la, o `RumbleService` define a cor antes de vibrar, por emenda.
- **Motor preso ligado ao sair do Play Mode ou com o jogo travado.** Mitigação: `InputSystem.ResetHaptics()` no `Dispose`; teste PlayMode de saída; verificação 2.
- **Reconexão com valor antigo.** Mitigação: o serviço solta a referência ao desconectar, o controle que volta recebe `SetMotorSpeeds(0, 0)` explícito e o cache começa em 0; verificação 3.
- **Vibração longa por hit-stop com `vel_hitstop` 0.** Mitigação: `duracao_max_vibracao` limita cada pedido na entrada; o congelamento em si dura no máximo o hit-stop do Impacto (F2); o Debug (56) mostra a intensidade e as entradas ativas no painel do Input.
- **Versão do Input System resolvida diferente da conferida.** Mitigação: verificação 4 no primeiro sprint; a API de háptica é a mesma desde a 1.0.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| input-e-controlador-do-jogador.md | Regra 13: serviço de vibração, pedidos (intensidade 0–1, duração) do Impacto e de outros sistemas | `RequestRumble` na fila, envelope no despachante, `RumbleService` como dono dos motores |
| input-e-controlador-do-jogador.md | Regra 13 e critério 12: `× escala_vibracao`, 0 desliga, teto `vibracao_max` | `min(bruta × escala, vibracao_max)` no `RumbleService`; teste EditMode com os três casos do critério |
| input-e-controlador-do-jogador.md | Regra 13: sem vibração com Teclado+Mouse | Saída 0 e `SetMotorSpeeds(0, 0)` no controle anterior quando o esquema muda (como no §3; `ResetHaptics` só no descarte) *(correção de texto, 2026-12-25)* |
| input-e-controlador-do-jogador.md | Edge Cases: pedido com tempo parado descartado; vibração em curso para ao pausar | §4: envelope esvaziado com `IsPaused`/`GameScale == 0`; sem `ResumeHaptics` |
| input-e-controlador-do-jogador.md | Regra 15: sem estado estático, criado pelo Bootstrap | `RumbleService` e `RumbleEnvelope` registrados pelos instaladores (ADR-007) |
| input-e-controlador-do-jogador.md | Regra 12: controle desconectado | Referência solta sem escrita; a pausa por "controle" limpa o envelope |
| impacto-hit-stop-e-reacao.md | Regra 11: vibração com a intensidade normalizada do tremor, só com o jogador envolvido | O Impacto pede `RequestRumble` com `ClockOwner` = jogador; a regra de envolvimento continua no Impacto |
| impacto-hit-stop-e-reacao.md | Regras 1 e 9: hit-stop local pela velocidade local | Duração envelhece por `EffectiveSpeed` do jogador: congela no hit-stop, segura o nível |
| impacto-hit-stop-e-reacao.md | Regra 10: lentidão global no golpe final | `ΔGameTime` inclui `GameScale`: a vibração desacelera junto |
| accessibility-requirements.md | Linha "Vibração ★": `escala_vibracao` 0–1, 0 desliga | Dado do Input no MVP; `IRumbleSettings.Scale` para as Configurações (53) no VS |

## Performance Implications
- **CPU**: envelope O(8) por quadro e uma comparação no `RumbleService`; estimado < 0,01 ms, dentro da fatia de 1,0 ms da apresentação (arquitetura-mestre, orçamento consolidado). Comando ao dispositivo só na mudança de valor.
- **Memory**: array fixo de 8 entradas; nenhuma alocação por quadro (`RumbleRequest` é struct passada por `in`).
- **Load Time**: nenhum.
- **Network**: não se aplica.

## Migration Plan
Nenhum código existente. Na aceitação: (1) emendar o ADR-006 (linha **Amended By**, Key Interfaces e Decision §1) com `RequestRumble` e a entrega a `IRumbleOutput`; (2) no registro, na entrada `presentation_requests`: `signal_signature` com `RequestRumble`, `consumers` com o Input (1) e `referenced_by` com este ADR (o contrato `rumble_output`, de `IRumbleOutput`, já foi registrado com este ADR como Proposed); e a linha `IPresentationQueue` da arquitetura-mestre (API Boundaries e Data Flow, "Pedidos de apresentação"); (3) GDD sync abaixo.

**GDD sync pendente (não é renomeação, é caminho):**
- `impacto-hit-stop-e-reacao.md`, regra 11 e tabela de dependências ("Input (1) — Pedido de vibração"): o pedido passa a ir pela `IPresentationQueue` (`RequestRumble`), e o Input recebe a intensidade do despachante. O efeito para o jogador é o mesmo.
- `input-e-controlador-do-jogador.md`, regra 13 e Tuning Knobs: acrescentar `duracao_max_vibracao` (provisório 0,5 s), que pedidos simultâneos combinam por máximo, que a duração corre no tempo do jogador (segura no hit-stop) e a origem do pedido (despachante).

## Validation Criteria
- EditMode (`RumbleServiceTests`): escala 0,5 e bruta 1,0 → motor 0,5; escala 1,0 e bruta 1,0 → 0,8; escala 0 → 0; esquema Teclado+Mouse → 0; mesma bruta em dois quadros → uma escrita só (GDD 1, critério 12).
- EditMode (`RumbleEnvelopeTests`, relógio falso): pedido de 0,15 s envelhece em 9 quadros de 1/60; com `EffectiveSpeed` 0,1 durante 0,1 s de hit-stop, termina 0,09 s depois do previsto sem hit-stop; dois pedidos 0,4 e 0,7 → 0,7; `IsPaused` esvazia e um pedido no quadro pausado é descartado; ao despausar, 0; pedido de 3 s é limitado a `duracao_max_vibracao`; dono liberado no meio da vibração cai para o `GameTime` sem assert.
- EditMode com `IGamepadMotor` falso: troca de controle ativo zera o anterior antes de o novo receber valor; controle reconectado recebe 0 explícito; construção do serviço escreve 0.
- PlayMode com `InputTestFixture`: pedido enfileirado no quadro N gera `DualMotorRumbleCommand` no `LateUpdate` de N, capturado por `runtime.SetDeviceCommandCallback` (no dispositivo falso, `ExecuteCommand` falha em silêncio e a velocidade não é pública); pausa leva o motor a 0 no mesmo quadro.
- PlayMode: sair do Play Mode com vibração ativa chama `ResetHaptics` (verificação 2).
- Manual com Victor: Xbox e DualSense vibram no Nível 0; nada vibra com Teclado+Mouse; nada vibra depois de fechar o menu de pausa (verificações 1, 5 e 6).

## Related
- ADR-006 (emendado por este na aceitação: `IPresentationQueue.RequestRumble` e entrega a `IRumbleOutput`); ADR-003 (relógios, pausa, ordem do `LateUpdate`); ADR-007 (Abstractions e matriz de assemblies); ADR-002 (`IActionClock`); ADR-009 (`ActorId`, fila em Abstractions); ADR-004 (dados do Input).
- GDDs: `design/gdd/input-e-controlador-do-jogador.md` (regras 3, 12, 13, 15; critério 12), `design/gdd/impacto-hit-stop-e-reacao.md` (regras 1, 9, 10, 11), `design/accessibility-requirements.md` (linha Vibração).
- Requisito: TR-input-003. Fora do escopo: TR-input-004 (remapeamento, VS).

## Revisões
Revisões independentes por subagentes (contexto próprio, somente leitura), em 2026-12-25. Em modo autônomo, a opção aplicada foi "Revisar os itens apontados".

- **unity-specialist: APROVADO COM NOTAS**, sem bloqueantes; API conferida no código do pacote 6.7.0. Aplicado: (a) a diretriz que citava `PauseHaptics`/`ResumeHaptics` como permitidos contradizia §4 e foi corrigida; (b) DualSense: `////FIXME` de Bluetooth e cor da barra de luz no mesmo relatório, em Verification 1 e Risks; (c) `ResetHaptics` do aparelho é condicional ao valor guardado em C#: parar com `SetMotorSpeeds(0, 0)`; (d) sem recarga de domínio: escrever 0 na construção e dizer quem chama o `Dispose`; (e) testes: `IGamepadMotor` falso e `runtime.SetDeviceCommandCallback`; (f) "vai a 0" = só na transição.
- **technical-director (gate TD-ADR): CONCERNS**, sem bloqueantes. Aplicado: (1) `ClockOwner` guardado além de um lote → `IsAlive` a cada quadro, queda para `ActorId.None`, envelope esvaziado na descarga da arena; (2) Migration Plan com os itens do registro (`signal_signature`, `consumers`, `referenced_by`) e o contrato `rumble_output` registrado; (3) latência com um só texto (comando no `LateUpdate` do quadro N; hardware ≤ 2 quadros manual); (4) teto `duracao_max_vibracao` no Input; (5) testes de troca de controle e reconexão; (6) checagem de pausa antes de aceitar os pedidos do quadro.

GDD sync: 2 GDDs referenciados conferidos (`input-e-controlador-do-jogador.md`, `impacto-hit-stop-e-reacao.md`); nenhuma renomeação de interface, mas o caminho do pedido e duas regras novas (máximo, teto de duração) pedem atualização, listada no Migration Plan. Os GDDs não foram editados nesta passada.
