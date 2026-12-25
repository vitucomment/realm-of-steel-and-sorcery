# ADR-008: Atributos, recursos, eventos de passo e view models sem alocação

## Status
Accepted

## Date
2026-12-24

## Last Verified
2026-12-25 (lote pós-stories). Verificação anterior: 2026-12-24

## Decision Makers
Igris (Claude Code), por delegação de Victor (modo autônomo, 2026-12-24). Revisão: unity-specialist e technical-director (TD-ADR).

Vereditos: unity-specialist APROVADO COM NOTAS (8 itens, todos aplicados). TD-ADR CONCERNS (11 itens, todos aplicados nesta versão: recálculo único, F4 imediato nas chaves de máximo, capacidade fixa, etapa 6b, fusão de eventos, assemblies dos tipos, brecha do tipo concreto, primários e F3, desvio da regra 8 do GDD 58, ciclo de vida, medição de alocação).

## Summary
Atributos (58), Postura (16), Inventário (35) e HUD (50) precisam de três coisas: uma ficha por ator com modificadores e cache, recursos escritos só por donos autorizados e um padrão de eventos que alimente a interface sem alocar. Esta decisão adota:
- uma ficha de capacidade fixa por ator, com leitura O(1);
- escrita restrita por um assembly de interfaces que a matriz do ADR-007 controla;
- resultado síncrono para quem escreve;
- eventos fundidos e entregues em lote numa nova subetapa 6b do passo.

A entrega segue um padrão único (`IStepEventSink<T>`), que também serve ao Inventário e aos view models do HUD.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS) |
| **Domain** | Core (lógica de jogo, C# puro) |
| **Layer** | Core |
| **Knowledge Risk** | LOW. O módulo é C# sem referência à engine (`noEngineReferences`, ADR-007) e usa só APIs do .NET Standard 2.1 (`Span<T>`, `MathF`, `MidpointRounding`). |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `current-best-practices.md` (Testing), `docs/registry/architecture.yaml`, ADR-001, ADR-003 (etapas e `SceneContext` por cena), ADR-004 (catálogo, com o padrão Authoring emendado), ADR-007 (assemblies, Abstractions, matriz) |
| **Post-Cutoff APIs Used** | Nenhuma no runtime. Nos testes: `Is.Not.AllocatingGCMemory()` (`UnityEngine.TestTools.Constraints`) e `Measure.Method(...).GC()` (`Unity.PerformanceTesting`), nas versões 1.9.0 e 6.7.0, a confirmar. |
| **Verification Required** | (1) `Is.Not.AllocatingGCMemory()` existe no Test Framework 1.9.0 e mede zero em 1000 leituras e em 10 trocas por passo, com uma chamada de aquecimento antes (GDD 58, AC 10). Se não existir, usar `Measure.Method(...).GC()`. `GC.GetAllocatedBytesForCurrentThread()` fica de fora, porque não é confiável no GC Boehm do Mono do Unity. (2) O custo de 20 fichas com 10 trocas no mesmo passo fica em ≤ 0,2 ms (F5). Medir **só num player de desenvolvimento**, em Mono e em IL2CPP: o Editor compila em modo Debug, e a medida feita nele não vale. (3) Dois Play Mode seguidos sem domain reload, automatizados com `[UnityTest]` e `EnterPlayMode`/`ExitPlayMode` (AC 14). |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-003, ADR-004 e ADR-007, todos Accepted em 2026-12-25 e a aceitar antes da implementação. Quem atribui o `ActorId` é decidido pelo documento 009, que depende deste; aqui só se usa a forma do tipo (em `Realm.Shared`), sem depender do documento 009 (emenda C1, 2026-12-24). |
| **Amends** | **ADR-003**: acrescenta a subetapa `SimStage.EventFlush` (6b) e a entrega no `LateUpdate` quando nenhum passo roda no quadro. **GDD 58, regra 8**: Dano, Postura e Magia decidem pelo resultado devolvido pela alteração, não pelo evento (texto do GDD atualizado junto). |
| **Enables** | ADR-013 (o HUD consome os eventos de passo), ADR-012 (o equipamento empurra modificadores), retrofit do ADR-001 (o Dano escreve a vida e decide a morte pelo retorno) |
| **Blocks** | Épicos de Atributos (58), Postura (16), Dano (15), Inventário (35) e HUD (50) |
| **Ordering Note** | Escrito antes do ADR-009. Se o ADR-009 mudar a forma do `ActorId`, este ADR é emendado. |

## Context

### Problem Statement
O GDD 58 define uma ficha por ator com:
- modificadores de três operações;
- cache com chaves sujas e leitura sem alocação;
- recursos (vida, mana, postura) alterados por `alterar(delta, fonte)`;
- a regra F4 ao mudar o máximo.

Quem decide morte, quebra e falta de mana não é o 58. O GDD 50 exige view models com eventos e zero alocação por quadro. O GDD 35 exige eventos de item. O GDD 16 exige estado de postura por ator, sem estático, zerado ao recarregar a arena.

O gate TD-ARCHITECTURE apontou três problemas:
- nada garantia "só o 15 e donos autorizados escrevem";
- o 58 consumia o 36, que está na camada acima;
- faltava um padrão de eventos.

Dano, Postura e HUD precisam dessas interfaces antes de qualquer código.

### Constraints
- Passo fixo de 1/60 s. A resolução de acertos é em lote ordenado (ADR-001): a morte é atualizada **dentro** do lote, sem perda silenciosa.
- Nenhuma reentrada durante o passo (ADR-002, ADR-003).
- Zero alocação por chamada no combate, inclusive no VS, quando os Efeitos de estado (17) adicionam modificadores em combate.
- Orçamento de 0,2 ms para todas as fichas no pior caso do MVP (F5).
- Sem estado estático, com domain reload desligado. O módulo não referencia a engine nem `*.DevTools` (ADR-007).

### Requirements
- Leitura do valor final em O(1), sem alocar e sem percorrer modificadores (regra 6).
- Ordem de cálculo da F1, limites por chave e por tipo de ator, marcas "no limite" e "excedente".
- Modificadores adicionados e removidos por fonte. A mesma tupla chave + fonte + operação substitui o anterior em vez de somar.
- Recursos limitados a 0..máximo, F4 aplicada assim que o máximo muda, eventos "mudou" e "zerou".
- Primários do jogador convertidos pela F2; multiplicador de resistência pela F3.
- Só módulos autorizados escrevem.
- Eventos para HUD, Inventário, Loot, Chefes e Debug sem alocação, sem reentrada e sem perda.
- Estado recriado ao recarregar a arena.

## Decision

### 1. A ficha
- **Chaves como índices.** Na montagem do catálogo, cada definição `atributo.<nome>` recebe um `AttributeKey` denso (0..N−1), e cada recurso (`vida`, `mana`, `postura`) recebe um `ResourceKey`. As chaves usadas pelo código (`vida_max` e outras) são resolvidas por nome uma única vez, na composição, para um `AttributeKeys` injetado. Nenhuma busca por texto acontece durante o jogo.
- **Definições sem engine** (padrão Authoring do ADR-007, emenda do ADR-004):
  - `AttributeDefinitionData`, `ArchetypeData` e `PlayerClassData` são DTOs `[System.Serializable]` declarados no módulo, com campos públicos e sem `readonly`, propriedades, `Dictionary` ou nullable.
  - ScriptableObjects em `Realm.Core.Attributes.Authoring` embrulham esses DTOs.
  - Os nomes dos campos ficam congelados, porque sem engine não existe `[FormerlySerializedAs]`; uma migração exige um script de Editor no Authoring.
  - Os DTOs guardam nomes e `DefHandle`, nunca `AttributeKey`.
  - Na montagem, o catálogo copia cada DTO para uma estrutura imutável de runtime, lida por `IDataCatalog<T>`.
- **Armazenamento.** O `AttributeService` guarda as fichas num array indexado por `ActorId.Slot`. Cada `AttributeSheet` aloca ao nascer:
  - `base[N]`, `final[N]` e `flags[N]`;
  - um bitset de chaves sujas;
  - uma lista plana de modificadores com **capacidade fixa**, vinda do arquétipo (padrão 48). A lista nunca cresce depois do nascimento.
- **Modificador.** `Modifier { AttributeKey key; ModifierOp op; float value; SourceId source; }`.
  - `Add` com uma tupla `(key, source, op)` que já existe substitui o valor.
  - Com a lista cheia, `Add` recusa de forma determinística: devolve `false`, não muda nada e grava um diagnóstico.
  - A validação de dados (ADR-004) garante que a soma das fontes possíveis de um arquétipo cabe na capacidade. No MVP, essa soma é: peças equipáveis × máximo de modificadores por peça, mais os primários e uma reserva para o debug.
- **Cálculo.** Só existe recálculo, sem soma incremental. Recalcular uma chave percorre a lista inteira da ficha, filtrando pela chave: **O(capacidade da ficha)**. Com 48 entradas, 10 trocas e cerca de 3 chaves por troca, são umas 1.500 iterações simples, ordens de grandeza abaixo de 0,2 ms. A ordem segue a F1: base → somas dos planos → × (1 + soma dos percentuais) → × produto dos multiplicadores → limite da chave para o tipo de ator.
- **Leitura.** `Get` devolve `final[key]` se a chave está limpa. Se está suja, recalcula só essa chave, limpa o bit e devolve o valor. Nunca aloca.
- **Chaves de máximo de recurso são imediatas.** Em `Add`, `AddRange` e `RemoveSource`, as chaves que servem de máximo a algum recurso (`vida_max`, `mana_max`, `postura_max`) são recalculadas **na hora**. Em seguida a F4 é aplicada ao valor atual e `ResourceChanged` entra no canal. Assim, nunca há uma janela em que `Alter` limite contra um máximo velho. As demais chaves continuam preguiçosas.
- **Arredondamento da F4.** `MathF.Round(x, MidpointRounding.AwayFromZero)` (187,5 → 188), aplicado só quando a chave do máximo é de tipo inteiro (GDD 58, regra 2). Recursos fracionários, como uma postura definida em fração, não são arredondados.
- **Determinismo.** A soma segue a ordem de inserção dos modificadores. O resultado se repete no mesmo backend, e os testes comparam com tolerância de 1e-4. A ficha **não** é bit-determinística entre Mono e IL2CPP, porque o C++ gerado pode reordenar operações ou usar FMA. Replay ou lockstep exigiriam outro ADR, com ponto fixo.

### 2. Primários e F2, F3
- **Primários do jogador.** Força, Vitalidade, Destreza e Intelecto ficam num `PrimaryStats` por ficha de jogador, fora das N chaves. O 58 aplica a F2 na criação e sempre que um primário muda (no VS, pela Experiência e nível, 28, por meio de `IPrimaryStatsWriter` em `Writing`):
  - escreve em `base[]` as bases derivadas (`vida_max_base`, `postura_max_base`, `mana_max_base`);
  - substitui os percentuais da fonte `SourceId.Primaries` (`RemoveSource` + `AddRange`).

  As chaves afetadas ficam sujas, e as de máximo são aplicadas na hora, com F4. Inimigos não têm primários: o arquétipo escreve `base[]` diretamente.
- **F3.** O 58 calcula o multiplicador de dano recebido (`IAttributeReader.GetDamageTakenMultiplier(actor, elemento)`, com teto por tipo de ator). O Dano (15) aplica esse multiplicador, como diz o GDD 58: "este sistema entrega o multiplicador".

### 3. Escrita separada da leitura, por assembly
| Assembly | Conteúdo | Quem referencia |
|---|---|---|
| `Realm.Shared` | `SourceId` (tipo e instância: item, efeito, primários, debug), `SourceKind`, `ModifierOp`, `AttributeKey`, `ResourceKey`, `ActorId` | Todos |
| `Realm.Core.Attributes.Writing` (só interfaces e tipos de escrita; `noEngineReferences`; `autoReferenced: false`) | `IResourceWriter`, `IModifierWriter`, `IPrimaryStatsWriter`, `Modifier`, `ResourceChange`, `ResourceWriteReason` | Só os assemblies da matriz: Dano (15), Postura (16), Equipamento (36), `Realm.Core.Attributes` (que implementa), `Realm.Core.Attributes.DevTools` e as extensões `*.DevTools` que usam os canais de debug, `Realm.Tests.EditMode.Core`, `Realm.Tests.EditMode.Feature` e `Realm.Tests.Support`. No VS: Magia (22), Efeitos (17), Conjuntos (40) e Experiência (28). |
| `Realm.Core.Attributes` (`noEngineReferences`) | Implementação `internal`; `IAttributeReader`, `IResourceReader`, `ResourceValue`, `AttributeFlags`, `ModifierView`, `AttributeChanged`, `ResourceChanged`, `AttributesInstaller` | Leitores (3, 4, 5, 18, 15, HUD e outros), conforme a matriz |

- **A implementação é `internal`.** `AttributeService` é `internal sealed` e implementa as interfaces de forma explícita. O `AttributesInstaller` registra só as interfaces. Quem referencia `Realm.Core.Attributes` não alcança o tipo concreto, e portanto não escreve sem referenciar `Writing`.
- **Restrição por recurso.** Que o 16 escreva só a postura e o 15 só a vida não cabe no compilador. `ResourceWriteReason` é obrigatório, e `Alter` registra cada escrita num buffer circular interno, que `Realm.Core.Attributes.DevTools` lê pela `IAttributesDevView` (ADR-007). A revisão de código e os testes garantem o resto.
- **Inversão removida.** Equipamento, efeitos e conjuntos empurram modificadores para a ficha (seta para baixo). A interface `IModifierSource` da arquitetura v1.1 deixa de existir.
- **Diagnóstico sem debug no runtime.** Capacidade estourada, `ActorId` velho e inscrição fora da composição vão para um `IDiagnosticSink`, contrato em `Realm.Foundation.Abstractions`, injetado. Em desenvolvimento, quem mostra os diagnósticos é o `Realm.Foundation.DevTools`; no build final, eles vão para o log.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`.
- (2) `ElementKey` mora em `Realm.Shared`, ao lado de `AttributeKey` e `ResourceKey`.
- (3) `PrimaryStats` mora em `Realm.Shared` (não em `Writing`, que fica só com escrita); a F2 continua em `Realm.Core.Attributes`.
- (16) `IModifierWriter.Add` que substitui uma tupla (key, source, op) existente devolve `true` mesmo com a lista cheia; `AddRange` conta contra a capacidade só as tuplas novas (tudo ou nada).

### 4. Resultado síncrono para quem escreve
`IResourceWriter.Alter` devolve `ResourceChange { IsValid, Before, After, Max, Zeroed, LeftZero }`.
- O Dano decide a morte **dentro** do lote do ADR-001 por esse retorno. A Postura decide a quebra pelo retorno, e a Magia (VS), a falta de mana.
- **Desvio declarado do GDD 58, regra 8.** O GDD dizia que esses três sistemas "assinam os eventos e decidem". Pelo evento, a decisão só chegaria depois do lote, e o ADR-001 exige a morte decidida dentro dele. O texto da regra 8 do GDD 58 foi atualizado junto com este ADR.

### 5. Eventos de passo: canal, entrega e fusão
- **Onde cada parte mora.**
  - Os **contratos** ficam em `Realm.Foundation.Abstractions`: `IStepEventSink<T>`, `IStepEventSource<T>` e `SubscriptionToken`.
  - *(Emenda de 2026-12-25, estrutura-006)* `SubscriptionToken` é `readonly struct : IDisposable` (índice + geração) e alcança o canal por um contrato novo em Abstractions, `ISubscriptionOwner { void Release(in SubscriptionToken token); }`, que os canais de `Realm.Foundation.Events` implementam explicitamente. Depois de `Seal()` (chamado pela composição), `Subscribe` é recusado com o diagnóstico `SubscribeAfterSeal = 4` (detail = assinantes inscritos). Outros diagnósticos dos canais: `EventKeySlotOutOfRange = 1`, `EventKeyIndexOutOfRange = 2` (estrutura-004), `EventChannelOverflow = 3` (estrutura-005).
  - A **implementação** fica em `Realm.Foundation.Events`, sem engine: `StepEventChannel<T>`. Ela tem lógica (buffer duplo, fusão, diagnóstico), por isso não pode ficar em Abstractions.
  - Os **tipos de evento** pertencem ao dono do domínio: `AttributeChanged` e `ResourceChanged` em `Realm.Core.Attributes`, `ItemChanged` no Inventário, e assim por diante.
- **Subetapa 6b, `SimStage.EventFlush`** (emenda ao ADR-003). Depois de todos os participantes da etapa 6, o `SimulationLoop` faz o flush de todos os canais **na ordem fixada nos dados da composição** (`BootstrapConfig`). A ordem padrão é: Atributos, Postura, Dano, Chefes, Câmera, Inventário, Loot.
- **Buffer duplo.** No flush, cada canal entrega o buffer A e passa a gravar no B. O que um assinante gerar dentro de `OnEvents`, por exemplo um pedido que mude estado, sai no **próximo** lote; o lote corrente nunca muda. Mudar estado de jogo dentro de `OnEvents` é proibido (diretriz 6). Pedidos aos donos valem no passo seguinte, como no ADR-001.
- **Fora do passo.** Com o jogo pausado, o menu aberto, o equipamento trocado pelo menu ou o console de debug aberto, nenhum `Tick` roda. Se nenhum passo rodou no quadro, o `GameRoot` faz o flush no `LateUpdate`, no tempo da UI, antes do despachante de apresentação. Assim, HUD e inventário nunca congelam.
- **Fusão nos canais do 58.**
  - `ResourceChanged` é fundido por (ator, recurso) a cada lote: o `Before` vem do primeiro `Alter`, `After` e `Max` vêm do último, `Zeroed` é verdadeiro se algum `Alter` do lote zerou o recurso, e `LastSource` vem do último.
  - `AttributeChanged` é fundido por (ator, chave).
  - A ordem de entrega é por (`ActorId.Slot`, índice da chave). A regra do GDD 58 de que uma cura posterior não retira o "zerou" continua valendo.
  - O tamanho do lote fica limitado a atores × (recursos + chaves exibidas), e o buffer é dimensionado para esse limite. Por isso ele **nunca transborda**.
- **"Atributo mudou"** só existe para chaves marcadas como `exibida` no catálogo. No flush, as chaves exibidas sujas são recalculadas, e só as que mudaram publicam o par antes/depois.
- **Demais canais** (Inventário, Chefes, Câmera, Loot): não fundem. Entregam na ordem de inserção, com um `int Sequence` preenchido pelo canal, e têm capacidade dimensionada pelo pior caso provado em teste. Se transbordarem, há assert em desenvolvimento; no build final, o canal grava um diagnóstico e descarta os eventos mais novos, o que conta como defeito de capacidade a corrigir nos dados.
- **Ciclo de vida.** Os canais da arena são serviços do `SceneContext` da arena, recriados a cada recarga. `Subscribe` só pode ser chamado na composição e devolve um `SubscriptionToken` descartável. Os assinantes persistentes (HUD, inventário do jogador) se reinscrevem pelo instalador da arena e descartam o token antigo quando ela é descarregada.

### 6. View models
- O **dono do dado** publica eventos de passo e consultas de leitura. O **consumidor** (HUD, inventário) monta o próprio view model na Presentation.
- O sistema nunca conhece o HUD. O view model guarda só a cópia do último valor recebido.
- `ReadOnlySpan<T>` é ref struct: não pode ser guardado, capturado em lambda nem usado em corrotina ou `async`. O assinante copia o que precisa dentro de `OnEvents`.
- Consultas para a UI escrevem num `Span<T>` fornecido por quem chama e devolvem quantos itens escreveram (`GetBreakdown`).
- As barras que interpolam leem, a cada quadro, o último valor guardado no view model, sem consultar o sistema.

### 7. Escopo, ciclo de vida das fichas e `ActorId`
- `AttributeService`, os contadores da Postura (arrays por `ActorId.Slot`) e os canais da arena vivem no `SceneContext` da arena (ADR-003). Recarregar a arena recria tudo (GDD 58, regra 10; TR-postura-003).
- O inventário do jogador e seu contador de IDs ficam no contexto persistente. Os IDs de instância são `long` monotônicos, nunca reaproveitados. A gravação deles entra no ADR de save do VS.
- A ficha nasce com `CreateSheet(actor, arquétipo)` e termina com `ReleaseSheet(actor)`, ambas chamadas pelo fluxo de nascimento do ADR-009. Um ator morto mantém a ficha até ser liberado.
- **`ActorId` velho ou slot liberado:**
  - em desenvolvimento, assert e diagnóstico;
  - no build final, `Get` devolve o valor padrão da chave, `Alter` devolve um `ResourceChange` com `IsValid = false` e sem efeito, e `Add` devolve `false`.

### 8. Modo deus
`IResourceWriter.SetFloor(actor, recurso, piso, fonte)` aceita só `SourceId.Debug`; as demais fontes são recusadas com diagnóstico. Com o piso ativo, `Alter` limita o valor atual ao piso e não publica "zerou". Esse é o canal declarado no GDD 56. Ele fica no build final sem nenhum chamador, como risco aceito no ADR-007.

### Architecture Diagram

```
 Escritores (só pela matriz)                         Observadores
 15 Dano ─┐ 16 Postura ─┐ 36 Equip ─┐ (VS: 17,22,28,40)   50 HUD  35 Inv-UI  37 Loot  21 Chefes  DevTools
          ▼             ▼           ▼                        ▲       ▲         ▲        ▲         ▲
   Realm.Core.Attributes.Writing  (interfaces; autoReferenced false)     │  IStepEventSink<T>, lote fundido
          │ Alter → ResourceChange (síncrono)                           │  6b EventFlush (ou LateUpdate sem passo)
          ▼                                                             │
   Realm.Core.Attributes  (AttributeService internal)  ── canais ──► Realm.Foundation.Events
      fichas por ActorId.Slot: base[], final[], flags[], sujas, modificadores (capacidade fixa)
      chaves de máximo: recálculo imediato + F4;   demais: preguiçosas
      IAttributeReader / IResourceReader  ◄── 3, 4, 5, 18, 15 (leitura no instante)
```

### Key Interfaces

```csharp
// Realm.Shared (sem engine)
/// Identidade de ator: slot denso mais geração. O ADR-009 fixa quem atribui.
public readonly struct ActorId : IEquatable<ActorId> { public readonly int Slot; public readonly int Generation; }
public readonly struct AttributeKey { public readonly int Index; }
public readonly struct ResourceKey  { public readonly int Index; }
public enum SourceKind : byte { Item, Effect, Primaries, Set, Debug, Environment }
/// Fonte de um modificador ou de uma escrita de recurso.
public readonly struct SourceId : IEquatable<SourceId> {
    public readonly SourceKind Kind; public readonly long Instance;
    public static SourceId Debug => new(SourceKind.Debug, 0);
    public static SourceId Primaries => new(SourceKind.Primaries, 0);
}
public enum ModifierOp : byte { Flat, Percent, Multiplier }

// Realm.Core.Attributes (sem engine)
/// Leitura sem alocação. Nunca guarde o valor entre passos (GDD 58, regra 12).
public interface IAttributeReader {
    float Get(ActorId actor, AttributeKey key);
    AttributeFlags GetFlags(ActorId actor, AttributeKey key);          // AtLimit, Excess
    int GetBreakdown(ActorId actor, AttributeKey key, Span<ModifierView> destination);
    /// F3: multiplicador de dano recebido, com teto por tipo de ator.
    float GetDamageTakenMultiplier(ActorId actor, ElementKey element);
}
public interface IResourceReader { ResourceValue Get(ActorId actor, ResourceKey resource); }
public struct AttributeChanged { public ActorId Actor; public AttributeKey Key; public float Before, After; }
public struct ResourceChanged  { public ActorId Actor; public ResourceKey Resource; public float Before, After, Max; public bool Zeroed; public SourceId LastSource; }

// Realm.Core.Attributes.Writing (só interfaces; referência restrita)
public interface IResourceWriter {
    /// Limita a 0..máximo, aplica o piso de debug, enfileira ResourceChanged. Síncrono.
    ResourceChange Alter(ActorId actor, ResourceKey resource, float delta, SourceId source, ResourceWriteReason reason);
    /// Só aceita SourceId.Debug.
    void SetFloor(ActorId actor, ResourceKey resource, float floor, SourceId source);
}
public interface IModifierWriter {
    /// Substitui (key, source, op). false se a capacidade fixa estiver cheia (nada muda).
    bool Add(ActorId actor, in Modifier modifier);
    bool AddRange(ActorId actor, ReadOnlySpan<Modifier> modifiers);   // tudo ou nada
    void RemoveSource(ActorId actor, SourceId source);
}
public interface IPrimaryStatsWriter {                                 // VS: Experiência (28)
    void SetPrimaries(ActorId actor, in PrimaryStats primaries);       // reaplica F2
}
public readonly struct ResourceChange { public readonly bool IsValid, Zeroed, LeftZero; public readonly float Before, After, Max; }

// Realm.Foundation.Abstractions (sem engine)
public interface IStepEventSink<T> where T : unmanaged {
    /// Chamado na subetapa 6b, ou no LateUpdate se nenhum passo rodou. Não guarde o span.
    void OnEvents(ReadOnlySpan<T> events);
}
public interface IStepEventSource<T> where T : unmanaged {
    /// Só na composição. Descarte o token ao sair do contexto.
    SubscriptionToken Subscribe(IStepEventSink<T> sink);
}
public interface IDiagnosticSink { void Report(DiagnosticCode code, ActorId actor, int detail); }
```

### Implementation Guidelines
1. Ler um atributo **deve** ser O(1) numa chave limpa e **nunca deve** alocar.
2. Nenhum sistema **deve** guardar um valor final entre passos.
3. Só os assemblies da matriz **devem** referenciar `Realm.Core.Attributes.Writing`, que **deve** ter `autoReferenced: false`.
4. `AttributeService` **deve** ser `internal`, com implementação explícita das interfaces. Toda escrita de recurso **deve** passar por `IResourceWriter.Alter`, com um `ResourceWriteReason`.
5. Quem decide morte, quebra ou falta de mana **deve** usar o `ResourceChange` devolvido, nunca o evento.
6. Um assinante de `IStepEventSink<T>` **nunca deve** mudar estado de jogo dentro de `OnEvents` nem guardar o `ReadOnlySpan`. Pedidos feitos ali valem no passo seguinte.
7. As inscrições **devem** acontecer na composição, e o `SubscriptionToken` **deve** ser descartado junto com o contexto.
8. Os tipos de evento **devem** ser `unmanaged`, pertencer ao assembly do dono e ter capacidade declarada ou ser fundidos por chave.
9. A lista de modificadores **nunca deve** crescer depois que a ficha nasce.
10. O estado por ator de 58 e 16 **deve** viver num serviço do `SceneContext` da arena, nunca em campo estático.
11. **Nunca** usar `MakeGenericType`, composição por reflexão sobre genéricos, `event Action` no passo nem `MemoryExtensions.Sort` sobre `Span`, que não existe no .NET Standard 2.1. Para ordenar, usar `Array.Sort(arr, 0, n, comparer)` com um comparador guardado em cache.

## Alternatives Considered

### Alternative 1: Recalcular a cada leitura (sem cache)
- **Description**: `Get` percorre os modificadores em toda chamada.
- **Pros**: Não precisa de bitset e nunca lê valor velho.
- **Cons**: O Dano lê cerca de 8 chaves por acerto, e Locomoção e Animação leem a cada passo. Viola a regra 6 do GDD 58.
- **Rejection Reason**: Contradiz o GDD (regra 6, AC 10) sem ganho.

### Alternative 2: Eventos C# síncronos a cada `Alter`
- **Description**: Um `event Action<...>` disparado na hora.
- **Pros**: Simples e familiar.
- **Cons**: Os assinantes rodam no meio do lote do ADR-001, o que quebra a regra de não reentrar. A ordem passa a depender da ordem de inscrição, e há o custo de um delegate no caminho quente.
- **Rejection Reason**: Quebra a garantia de ordem do lote, base do Pilar 2.

### Alternative 3: Token de escrita verificado em runtime
- **Description**: `Alter` exige um `WriteToken` por recurso, emitido para os instaladores autorizados.
- **Pros**: Também restringe por recurso.
- **Cons**: O erro só aparece em execução, a checagem fica no caminho quente e o token pode ser repassado.
- **Rejection Reason**: A matriz pega o caso principal já na compilação, sem custo. Se aparecer um vazamento real, o token entra só em desenvolvimento.

### Alternative 4: View models publicados pelos sistemas
- **Description**: O 58 expõe objetos prontos para a UI.
- **Pros**: O HUD fica fino.
- **Cons**: O Core passa a conhecer apresentação, o que é uma dependência para cima disfarçada.
- **Rejection Reason**: Princípio 2 da arquitetura.

### Alternative 5: Lista de modificadores indexada por chave
- **Description**: Uma faixa da lista para cada chave, para recalcular em O(modificadores da chave).
- **Pros**: Recálculo mínimo.
- **Cons**: A capacidade passa a ser por chave, o que complica a validação e desperdiça memória. Com 48 entradas, o ganho nem aparece.
- **Rejection Reason**: A varredura completa cabe com folga no orçamento. Reavaliar no VS se alguma ficha passar de cerca de 200 modificadores.

## Consequences

### Positive
- O Dano decide a morte dentro do lote pelo retorno, sem depender da ordem dos eventos.
- Os observadores recebem os dados sempre depois do passo, fundidos, em ordem determinística e sem perda nos canais do 58.
- Cinco sistemas usam um único padrão de eventos, que também funciona com o jogo pausado.
- Escrita indevida não compila, ler nunca aloca e a lista não cresce em combate.
- O reset da arena vem da troca de contexto.

### Negative
- Um observador nunca vê o estado intermediário dentro do lote. Por isso, o painel de Acertos do Debug lê o 15, não o 58.
- A fusão perde a sequência fina de um mesmo recurso dentro de um passo (dano seguido de cura, por exemplo): fica só o primeiro "antes", o último "depois" e se zerou. Isso basta para HUD e Loot.
- A capacidade fixa obriga a dimensionar as fontes nos dados. Se a capacidade estourar, o modificador é recusado, com diagnóstico.
- Há um assembly de interfaces a mais e regras de matriz a manter.
- A restrição por recurso fica fora do compilador.
- O ADR se desvia do texto original da regra 8 do GDD 58; o GDD foi atualizado.

## Risks
- **Capacidade mal dimensionada no VS**, com muitos efeitos ao mesmo tempo. Mitigação: validação de dados das fontes possíveis por arquétipo e diagnóstico visível.
- **Deriva de `float`.** Mitigação: sempre recalcular, nunca acumular. Um teste de 10.000 ciclos de equipar e desequipar compara o resultado com uma ficha nova.
- **Diferença de bits entre Mono e IL2CPP perto de .5 na F4.** Mitigação: aceita, porque o jogo não tem replay nem rede; documentada no item 1.
- **Mudança na forma do `ActorId` no ADR-009.** Mitigação: os campos ficam isolados em `Realm.Shared`.
- **Inscrição fora da composição.** Mitigação: o canal recusa e grava diagnóstico.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| atributos-modificadores-e-recursos.md | Regras 1, 4–6: ficha por ator, modificadores por fonte, F1, cache com chaves sujas, leitura sem alocação (TR-atributos-001) | Ficha por `ActorId.Slot`, bitset, recálculo da chave suja, substituição por tupla, capacidade fixa |
| atributos-modificadores-e-recursos.md | Regras 8 e 9, F4: recursos com `alterar`, limites, eventos e proporção ao mudar o máximo (TR-atributos-002) | `Alter` com `ResourceChange`; chaves de máximo recalculadas na hora, com F4; AwayFromZero só em chaves inteiras |
| atributos-modificadores-e-recursos.md | Regra 3 e F2: primários do jogador como base e percentuais | `PrimaryStats` por ficha; a F2 escreve `base[]` e os percentuais da fonte `Primaries` |
| atributos-modificadores-e-recursos.md | F3: multiplicador de resistência entregue pelo 58 | `GetDamageTakenMultiplier` |
| atributos-modificadores-e-recursos.md | Regra 7: evento "atributo mudou" para chaves exibidas | Recálculo das chaves exibidas sujas na 6b; `AttributeChanged` fundido |
| atributos-modificadores-e-recursos.md | Regras 10 e 14: recriar ao recarregar; sem estático | Serviço do `SceneContext` da arena |
| atributos-modificadores-e-recursos.md | F5: ≤ 0,2 ms com 20 fichas e 10 trocas | O(capacidade ≤ 48) por chave suja; medição em player de desenvolvimento |
| atributos-modificadores-e-recursos.md | Edge Cases: mesma fonte duas vezes; cura depois de zerar no mesmo passo; modo deus; ator morto | Substituição; `Zeroed` agregado por OU; `SetFloor`; ficha mantida até `ReleaseSheet` |
| atributos-modificadores-e-recursos.md | UI Requirements: parcelas por fonte, "no limite", "excedente" | `GetBreakdown` em `Span`; `AttributeFlags` |
| postura.md | Regras 1 e 11; TR-postura-003 | A Postura referencia `Writing`; contadores num serviço da arena |
| inventario.md | Regras 2, 6 e 9; TR-inventario-001 | `long` monotônico no contexto persistente; consultas em `Span`; canal `ItemChanged` com `Sequence` |
| hud-de-combate.md | Regras 2 e 10, F3; TR-hud-002 | Eventos `unmanaged` em lote; view model na Presentation; flush no `LateUpdate` quando não há passo |
| dano-e-pipeline-de-acerto.md | Morte decidida dentro do lote (ADR-001) | Decisão pelo `ResourceChange` |
| debug-e-balanceamento.md | Canais declarados (fonte "debug", modo deus) e painel da ficha | `SourceId.Debug`, `SetFloor`, `IAttributesDevView` |

## Performance Implications
- **CPU**: Leitura O(1). Recálculo O(capacidade), só nas chaves sujas. Flush linear no lote fundido. Orçamento de 0,2 ms (F5).
- **Memory**: Por ator, cerca de 16 chaves × 3 arrays de `float`, mais 48 modificadores × 16 bytes: em torno de 1 KB. Para 20 atores, uns 20 KB. Os canais usam buffers duplos pré-alocados.
- **Load Time**: A resolução das chaves por nome e a cópia dos DTOs acontecem uma vez, na montagem.
- **Network**: Não se aplica.

## Migration Plan
Ainda não há código. Junto com este ADR, mudam:
- a arquitetura-mestre: linha do 58, tabela de inversões (sai `IModifierSource`), etapa 6b no caminho do quadro, padrão de UI e bloco de API;
- o ADR-003: subetapa 6b e flush no `LateUpdate`;
- o ADR-007: `SourceId` no lugar de `DamageSourceId`/`ModifierSourceId`, `Realm.Foundation.Events` e `IDiagnosticSink` em Abstractions;
- o GDD 58: texto da regra 8.

## Validation Criteria
- Os AC 1 a 15 do GDD 58 passam em Edit Mode, com catálogo de teste injetado.
- Zero alocação com `Is.Not.AllocatingGCMemory()`, com aquecimento antes, em 1000 leituras e em 10 trocas (AC 10).
- 20 fichas com 10 trocas no mesmo passo em ≤ 0,2 ms num player de desenvolvimento (AC 13).
- F4 imediata: depois de equipar uma peça de +50 de vida, um `Alter` no mesmo passo limita pelo máximo novo.
- Fusão: dano até zero seguido de cura no mesmo passo gera um único `ResourceChanged`, com `Zeroed = true` e o `After` final.
- Reentrada: um evento gerado dentro de `OnEvents` sai no lote seguinte, e o lote corrente não muda.
- Pausa: equipar pelo menu com o jogo pausado atualiza o HUD no mesmo quadro, pelo flush do `LateUpdate`.
- `ActorId` velho: assert em desenvolvimento; no build final, `IsValid = false` e nenhum efeito.
- Um módulo fora da matriz que referencie `Writing` falha no `Check-Assemblies.ps1`, e um leitor não consegue chamar `Alter` pelo tipo concreto.

## Related
- ADR-001 (lote de acertos; morte decidida pelo retorno)
- ADR-002 (`IFrameEventSink`, mesmo desenho de lote)
- ADR-003 (emendado: subetapa 6b e flush no `LateUpdate`; `SceneContext` da arena)
- ADR-004 (padrão Authoring, emendado pelo ADR-007)
- ADR-007 (assemblies, Abstractions, Events, matriz, DevTools)
- ADR-009 (atribuição do `ActorId`; nascimento e liberação das fichas)
- ADR-013 (o HUD consome os eventos de passo)
- `design/gdd/atributos-modificadores-e-recursos.md`, `postura.md`, `inventario.md`, `hud-de-combate.md`
