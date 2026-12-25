# ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables

## Status
Accepted

## Date
2026-12-24

## Last Verified
2026-12-24 — contra Unity 6000.7.1f1 (referência local) e o GDD 6 aprovado em 71a91c6.

## Decision Makers
Igris (Claude Code), por delegação de Victor em 2026-12-24. Revisão: unity-specialist e technical-director (gate TD-ADR).
Vereditos: unity-specialist: BLOQUEADO (referência direta entre definições) → corrigido. TD-ADR: CONCERNS → itens 1–5 aplicados (2026-12-24).

## Summary
Todo conteúdo nomeado do jogo (itens, atores, ações, golpes, atributos, sons, efeitos) precisa de uma definição com ID estável, somente leitura em jogo, validada antes do build e consultável em tempo constante durante o combate. Decidimos um ScriptableObject por definição, serializado como texto, com tipos registrados pelos sistemas donos; um manifesto gerado no Editor lista todas as definições e é carregado pelo Bootstrap; assets pesados ficam fora do catálogo, como `AssetReference` do Addressables.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS) |
| **Domain** | Core |
| **Layer** | Foundation |
| **Knowledge Risk** | HIGH — 6.7 é pós-corte; Addressables não foi reverificado para 6.7 na referência local |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `current-best-practices.md` (Addressables em vez de Resources), `deprecated-apis.md`, `breaking-changes.md`; GDD 6 |
| **Post-Cutoff APIs Used** | Nenhuma nova. `ScriptableObject`, `Object.Instantiate`, `IPreprocessBuildWithReport`, `BuildFailedException`, `TypeCache`, `AssetReference`/`AssetReferenceT<T>` (Addressables). Nenhuma está verificada para 6.7 na referência local (`plugins/addressables.md` foi escrito para 6.3); versão do pacote Addressables compatível **não verificada** |
| **Verification Required** | (1) Pacote Addressables instala e constrói no 6000.7.1f1. (2) Definição com `AssetReferenceT<AnimationClip>` não carrega o clipe ao carregar o manifesto. (3) `IPreprocessBuildWithReport` lançando `BuildFailedException` bloqueia o build. (4) Montagem do catálogo do MVP, incluindo as trilhas pré-assadas do ADR-002, ≤ orçamento de F2 do GDD 6. (5) Build por Build Profile executa o pré-processamento e falha na validação. (6) Content Directories (6.6) não interfere com Addressables; o ADR não depende dele |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-003 (Accepted): o Bootstrap inicializa o catálogo primeiro e lê sua configuração por referência direta |
| **Enables** | ADR-002 (trilhas de raiz e de combate guardadas na definição `acao`, com hash do clipe); ADRs de VFX e Áudio (IDs `vfx.*` e `som.*`) |
| **Blocks** | Épicos de Banco de dados (6) e de todo sistema que lê definições (3, 4, 5, 12, 13, 15, 16, 18, 20, 21, 35, 36, 37, 50, 52, 56, 58) |
| **Ordering Note** | Aceitar junto com ADR-001, ADR-002 e ADR-003, antes de qualquer história dos épicos bloqueados |

## Context

### Problem Statement
O GDD 6 define o contrato comum (`id`, `tipo`, `chave_nome`, `tags`, `versao_dados`), IDs legíveis e eternos, apelidos, validação que bloqueia o build, catálogo montado no boot com consulta O(1), consultas por tipo e tag, separação entre metadados e assets pesados, e recarga validada no Editor sem alterar a cópia em uso. Precisamos escolher o formato do dado, como ele é carregado e como fica imutável em jogo.

### Constraints
- Unity 6000.7.1f1; Git com diffs legíveis; equipe de uma pessoa editando no Inspector.
- Esquema descentralizado: cada GDD dono define os campos do seu tipo (GDD 6, tensão decidida).
- Play Mode sem recarga de domínio (ADR-003): nada de registro estático vivo entre execuções.
- Consultas no combate sem alocação.

### Requirements
- Regras 1–12 do GDD 6; F2 (tempo de montagem), F3 (custo de consulta), F4 (cadeia de apelidos).
- Definições `acao` carregam as trilhas pré-assadas do ADR-002 sem carregar o clipe.

## Decision

### 1. Uma definição = um ScriptableObject em texto
Classe base abstrata `Definition : ScriptableObject` com o contrato comum (campos serializados privados, só getters). Cada sistema dono declara sua subclasse no próprio assembly (`ActionDefinition`, `ItemDefinition`, `AttributeSheetDefinition`...) e a registra com `[DefinitionType("acao", owner: "GDD 4/5")]`. **Emenda do ADR-007 (2026-12-24), padrão Authoring:** para os módulos sem engine (5, 13, 15, 16, 58), a subclasse fica no assembly `Realm.<Camada>.<Módulo>.Authoring` e embrulha um DTO `[System.Serializable]` declarado no módulo (campos públicos, nomes congelados; migração por script de Editor). Na montagem do catálogo, o DTO é copiado para uma estrutura de runtime imutável, lida pelo módulo por `IDataCatalog<T>`. Isso adota a Alternativa 4 só para esses cinco módulos, onde o compilador não deixa o módulo ver `ScriptableObject`; os demais seguem com getters. O projeto usa **Asset Serialization: Force Text**, então cada definição é um YAML versionado. Pasta: `Assets/Content/Definitions/<tipo>/`.

### 2. Assets pesados por `AssetReference`
Campos que apontam para malha, textura, clipe, prefab ou áudio **são** `AssetReferenceT<T>` do Addressables, nunca referência direta. Assim, carregar uma definição não puxa o asset. Quem carrega e libera é o sistema dono (ou o Carregamento de zonas, 7, no VS). Exceção: dados pequenos derivados que a lógica precisa sempre, como as trilhas de raiz e de combate do ADR-002, ficam **dentro** da definição `acao`, junto do hash do clipe de origem.

### 3. Manifesto gerado
Uma ferramenta de Editor gera `CatalogManifest` (ScriptableObject) com a lista de todas as definições, a tabela de apelidos e a lista de IDs aposentados. Ela roda na validação e antes do build. O `BootstrapConfig` (ADR-003) referencia o manifesto diretamente. Apelidos e aposentados são assets de texto editados à mão; o manifesto só os inclui.

### 4. Catálogo em memória
No boot, o serviço `ContentCatalog` (C# puro) percorre o manifesto (que já traz a tabela prefixo → tipo gerada no Editor) e monta:
- `Dictionary<string, DefHandle>` de ID textual para um `DefHandle` (int interno, estável durante a execução);
- um array de definições indexado pelo handle;
- listas por tipo e por tag, prontas.

Sistemas resolvem IDs para handles **uma vez** (ao criar o ator ou carregar a ficha) e consultam pelo handle no combate: O(1), sem alocação. Logs, eventos do mundo e saves usam o ID textual.

### 5. Imutabilidade
- **Build final:** o catálogo usa os assets originais. Nenhuma API pública altera campos; os tipos expõem só leitura.
- **Editor:** o catálogo ativo usa **cópias** (`ScriptableObject.Instantiate`) feitas no boot, então editar o asset no Inspector não muda o jogo em curso. `recarregar` (Debug 56) cria um catálogo candidato com novas cópias, valida, e, se passar, troca a referência ativa entre dois passos de simulação (ADR-003). Ações em curso guardam a referência da definição antiga até terminar.

### 5b. Estados do catálogo, consulta antes do boot e handles estáveis
- O catálogo tem os estados Não iniciado, Pronto e Falhou. Falha ao montar (manifesto ausente, erro de leitura) → Falhou; o Bootstrap (ADR-003) trata como serviço obrigatório e entra em Erro com "Falha ao iniciar: Banco de dados" (GDD 6, CA13).
- Consulta em Não iniciado devolve inválido e registra "consulta antes do boot" (CA9).
- O catálogo candidato de uma recarga **preserva o `DefHandle`** de todo ID que já existia e só acrescenta handles novos; IDs removidos ficam com o handle apontando para "ausente". Assim nenhum dono precisa revalidar handles após recarga; `Version` serve só para quem quiser reagir à mudança.

### 5c. Proteção contra alteração em jogo (GDD 6, CA12)
- Coleções de definição são expostas como `ReadOnlyCollection<T>` (envoltório sobre cópia privada), nunca como array ou `List<T>`.
- Em build de desenvolvimento, o catálogo guarda um hash do conteúdo serializado de cada definição ao montar. O Debug (56) confere os hashes a cada recarga e a cada `intervalo_hash` (padrão 2 s de tempo real, espalhado em lotes). Divergência → a definição é restaurada a partir da cópia de referência, e o log registra erro com ID e campo. Isso cobre alteração por reflexão ou por referência vazada. Em release não há verificação.

### 6. Validação
`ContentValidator` (Editor) roda: formato e unicidade de ID, aposentados, apelidos e cadeia ≤ `max_cadeia_apelidos`, referências existentes, tipo registrado, campos obrigatórios, faixas declaradas pelo dono, e validadores próprios de cada tipo (`IDefinitionValidator<T>`, registrado pelo dono; ex.: fichas de quadros do GDD 5, regra 3; hash de trilha do ADR-002). Um `IPreprocessBuildWithReport` executa a validação e lança `BuildFailedException` em qualquer erro. Avisos vão ao console e ao relatório.

### Architecture Diagram

```
Editor                                    Jogo
Assets/Content/Definitions/<tipo>/*.asset   BootstrapConfig ─► CatalogManifest
   │ (YAML, Inspector)                                      │
   ▼                                                        ▼
ContentValidator ◄─ IDefinitionValidator<T> (donos)   ContentCatalog.Build()
   │ erros → BuildFailedException                     ├ id → DefHandle
   ▼                                                  ├ handle → Definition (cópia no Editor)
ManifestGenerator ─► CatalogManifest                  ├ por tipo / por tag
                                                      └ apelidos → resolução
Definition ──AssetReferenceT<T>──► assets pesados (Addressables, carregados pelo dono)
```

### Key Interfaces

```csharp
public readonly struct DefHandle { public readonly int Value; public bool IsValid => Value > 0; }

public interface IContentCatalog {
    /// Resolve apelidos; ausente devolve inválido e registra erro com o solicitante.
    DefHandle Resolve(string id, string requester);
    T Get<T>(DefHandle handle) where T : Definition;          // O(1), sem alocação
    bool TryGet<T>(string id, out T def, string requester) where T : Definition;
    IReadOnlyList<DefHandle> OfType(string type);
    IReadOnlyList<DefHandle> WithTag(DefHandle tag);
    int Version { get; }                                         // sobe a cada recarga publicada
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class DefinitionTypeAttribute : Attribute {
    public DefinitionTypeAttribute(string prefix, string owner) { }
}
public interface IDefinitionValidator<in T> where T : Definition {
    void Validate(T def, IValidationContext ctx);   // ctx.Error(...), ctx.Warning(...)
}
```

### Implementation Guidelines
- Toda definição **must** herdar de `Definition`, ficar em `Assets/Content/Definitions/<tipo>/` e ter o prefixo do tipo registrado.
- Campos de definição **must** ser privados serializados com getters; **must never** haver setter público ou método que altere dado em jogo.
- Uma definição **must** referenciar outra só por ID textual (`DefinitionRef`, string validada); **must never** ter campo do tipo `Definition` ou subclasse. O validador **must** rejeitar esse campo. Senão a cópia de A no Editor apontaria para o B original.
- Definições **must never** ser marcadas como Addressable, e assets pesados **must never** ser referenciados diretamente por cenas ou definições, para não duplicar o asset entre o Player e os bundles.
- O catálogo antigo **must** destruir suas cópias (`Object.Destroy`) ao publicar uma recarga e ao sair do Play Mode.
- Referências a malha, textura, clipe, prefab ou áudio **must** ser `AssetReferenceT<T>`; **must never** ser referência direta em definição.
- **Must never** usar `Resources.Load` para conteúdo.
- Sistemas **must** resolver IDs para `DefHandle` fora do laço de combate e consultar por handle dentro dele.
- A tabela prefixo → tipo **must** ser gerada no Editor com `TypeCache` sobre `DefinitionTypeAttribute` e gravada no manifesto; **must never** usar reflexão no boot (IL2CPP) nem estático vivo.
- Todo build **must** passar pelo `ContentValidator`; erro bloqueia. A ordem do build **must** ser: validação → geração do manifesto → build de conteúdo Addressables ("Build Addressables on Player Build" ligado, ou passo equivalente no CI) → build do Player, também quando disparado por Build Profile.
- Recarga **must** publicar só entre passos de simulação e só no Editor ou build de desenvolvimento.
- Configuração do Bootstrap e do próprio catálogo **must** ser lida por referência direta, fora do catálogo (GDD 6, regra 5).

## Alternatives Considered

### Alternative 1: Arquivos JSON/YAML próprios com importador
- **Description**: Definições como arquivos de texto em formato nosso, importados por `ScriptedImporter`.
- **Pros**: Formato totalmente controlado, fácil de gerar por script.
- **Cons**: Sem edição no Inspector sem ferramenta extra; referências a assets viram strings frágeis; mais código de importação e validação de tipos.
- **Rejection Reason**: ScriptableObject com Force Text já é texto versionável e dá Inspector, referências tipadas e `AssetReference` de graça.

### Alternative 2: Uma tabela única (planilha ou SO gigante) por tipo
- **Description**: Todas as ações num só asset.
- **Pros**: Visão de conjunto, ordenação fácil.
- **Cons**: Conflitos de merge constantes; uma edição invalida o asset inteiro; trilhas pré-assadas inflam um arquivo só.
- **Rejection Reason**: Um asset por definição isola diffs e casa com "um ID, um registro".

### Alternative 3: Tudo por Addressables, inclusive metadados
- **Description**: Carregar definições por label assíncrono no boot.
- **Pros**: Um mecanismo só.
- **Cons**: Boot assíncrono e mais lento para dados pequenos; consulta O(1) exige montar o índice do mesmo jeito; mais pontos de falha antes do catálogo existir.
- **Rejection Reason**: Metadados são poucos KB; referência direta pelo manifesto é mais simples e síncrona. Addressables fica para os assets pesados.

### Alternative 4: Cópia imutável convertida em structs/records de runtime
- **Description**: Converter cada SO em um modelo C# imutável no boot.
- **Pros**: Imutabilidade garantida pelo tipo.
- **Cons**: Duplica cada esquema (SO + record) e o código de conversão para cada tipo.
- **Rejection Reason**: Getters sem setters + cópias no Editor dão a mesma garantia prática com metade do código. Reavaliar se surgir mutação acidental. *Reavaliada pelo ADR-007: adotada só para os módulos sem engine (decisão 1).*

## Consequences

### Positive
- Edição no Inspector, diffs legíveis, referências tipadas.
- Consulta O(1) sem alocação no combate.
- Boot síncrono e simples; assets pesados sob demanda.
- Recarga segura no Editor sem tocar o jogo em curso.

### Negative
- Dependência do pacote Addressables (versão no 6.7 a confirmar).
- Cópias no Editor dobram a memória dos metadados durante o Play Mode (irrelevante no MVP).
- Todas as definições entram no Player e carregam no boot pelo manifesto; aceitável para metadados, mas as trilhas pré-assadas precisam caber no F2.

## Risks
- **Referência direta a asset pesado escapar numa definição e puxar dados no boot.** Mitigação: o validador rejeita campos `UnityEngine.Object` pesados que não sejam `AssetReference`.
- **Manifesto desatualizado.** Mitigação: geração automática na validação e no pré-build; o boot de desenvolvimento compara a contagem com as definições do projeto e avisa.
- **Addressables incompatível ou mudado no 6.7.** Mitigação: verificação 1 no primeiro sprint; fallback temporário para referência direta só em assets do MVP, com débito registrado.
- **Handle usado após recarga apontar para definição antiga.** Mitigação: handles preservados por ID entre recargas (5b).

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| banco-de-dados-de-conteudo.md | Regras 1–3: contrato comum, formato de ID, ID eterno | `Definition` base; validador de formato, unicidade e aposentados |
| banco-de-dados-de-conteudo.md | Regra 4 e CA12: somente leitura em jogo | Getters sem setters, `ReadOnlyCollection`, cópias no Editor, hash com restauração em desenvolvimento |
| banco-de-dados-de-conteudo.md | CA9 e CA13: consulta antes do boot, falha do catálogo | Estados Não iniciado/Pronto/Falhou; Bootstrap entra em Erro |
| banco-de-dados-de-conteudo.md | Regra 5: tipos registrados pelos donos | `DefinitionTypeAttribute` + `IDefinitionValidator<T>` |
| banco-de-dados-de-conteudo.md | Regra 6: referência por ID | `DefinitionRef` textual; campo `Definition` direto proibido pelo validador |
| banco-de-dados-de-conteudo.md | Regra 7: validação bloqueia o build | `IPreprocessBuildWithReport` + `BuildFailedException` |
| banco-de-dados-de-conteudo.md | Regra 8: catálogo no boot, assets pesados fora | Manifesto direto; `AssetReferenceT<T>` |
| banco-de-dados-de-conteudo.md | Regras 9 e F4: apelidos com cadeia limitada | Tabela no manifesto; `Resolve` segue até o limite |
| banco-de-dados-de-conteudo.md | Regra 10: consulta segura | `Resolve`/`TryGet` devolvem inválido e registram |
| banco-de-dados-de-conteudo.md | Regra 11 e F3: por tipo e tag, montadas no boot | Listas pré-montadas; handles O(1) |
| banco-de-dados-de-conteudo.md | Regra 12: recarga validada entre passos | Catálogo candidato, publicação entre passos, `Version` |
| controlador-de-animacao.md | Regra 2: campos de reprodução na definição `acao` | `ActionDefinition` com clipe por `AssetReference` e trilhas pré-assadas |
| frame-data-e-arbitragem.md | Regra 3: validação das fichas | `IDefinitionValidator<ActionDefinition>` do dono |

## Performance Implications
- **CPU**: montagem única no boot (F2 do GDD 6); consulta O(1).
- **Memory**: metadados de poucas centenas de definições no MVP; trilhas pré-assadas ~1–3 KB por ação.
- **Load Time**: síncrono e curto; assets pesados por demanda.
- **Network**: não se aplica.

## Migration Plan
Sem conteúdo de jogo na raiz ainda. Ativar Force Text e instalar Addressables no projeto `realm-of-steel-and-sorcery/` no primeiro sprint.

## Validation Criteria
- EditMode: catálogo de teste com ID duplicado, aposentado, referência quebrada e cadeia de apelidos longa → erros esperados.
- EditMode: `Get` por handle sem alocação (teste com `GC.GetAllocatedBytesForCurrentThread`).
- PlayMode (Editor): editar uma ação durante um golpe não muda o golpe; recarga inválida mantém a versão; válida muda a próxima execução (GDD 6, critério 19).
- Build: prefixo desconhecido bloqueia (GDD 6, critério 18).
- EditMode: consulta antes do boot devolve inválido com o log esperado (CA9); manifesto ausente leva o catálogo a Falhou e o Bootstrap a Erro (CA13).
- PlayMode (desenvolvimento): alterar um campo por reflexão é detectado, restaurado e registrado (CA12).
- EditMode: recarga preserva handles de IDs existentes.
- Build: relatório mostra a memória dos metadados ≤ 64 MB (F1, CA14) e o aviso de teto com o catálogo sintético de 20 000 definições.

## Related
- ADR-002 — trilhas pré-assadas guardadas na definição `acao`.
- ADR-003 — Bootstrap inicializa o catálogo e publica recargas entre passos.
- GDD: `design/gdd/banco-de-dados-de-conteudo.md`.
