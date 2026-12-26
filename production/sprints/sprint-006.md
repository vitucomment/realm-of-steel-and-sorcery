# Sprint 6 · M1

Abrir os primeiros módulos do Core do marco Primeiro golpe: catálogo pronto para dados de módulo, assemblies de Atributos, Dano, Frame data, Input e o núcleo do DevTools.

Janela de referência de 2026-12-26 a 2027-01-08. Ordem por dependência.

## Entregas

### [catalogo-006](../../production/epics/catalogo/story-006-data-catalog-padrao-authoring.md) · 1 d · catalogo-001

Uma definição de teste no padrão Authoring (subclasse que embrulha um DTO `[Serializable]`) é registrada no catálogo por um adaptador; `IDataCatalog<TDto>.TryGet(handle)` devolve os valores do DTO; alterar o asset depois da montagem não muda o que o leitor recebe; handle inválido ou de outro tipo devolve `false` sem exceção; o `TryGet` não aloca

### [catalogo-007](../../production/epics/catalogo/story-007-alteracao-em-jogo-recusada.md) · 1 d · catalogo-001

**GIVEN** um build de desenvolvimento, **WHEN** um sistema tenta alterar um campo de uma definição em tempo de jogo, **THEN** a alteração é recusada e há erro no log (AC 12)

### [catalogo-008](../../production/epics/catalogo/story-008-validacao-id-duplicado.md) · 1 d · catalogo-001

**GIVEN** duas definições com `item.espada_longa_ferro`, **WHEN** a validação roda, **THEN** ela retorna erro "ID duplicado" com os dois caminhos de arquivo (AC 1)

### [debug-001](../../production/epics/debug/story-001-assembly-nucleo-devtools.md) · 0.5 d · estrutura-002, 007, 008

O asmdef `Realm.Foundation.DevTools` existe em `Assets/Game/Foundation/DevTools/` com `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`, `autoReferenced: false` e linha na matriz; o assembly declara `[assembly: AlwaysLinkAssembly]` e `[assembly: DevInstaller(typeof(DevToolsInstaller), Order = 0)]`; o `DevToolsInstaller` (construtor sem parâmetros, `[Preserve]`) publica o `IDevRegistry` no `IDevScope` que recebe em `Install`

### [dano-001](../../production/epics/dano/story-001-tipos-do-lote-e-assembly.md) · 0.5 d · estrutura-001, 002, 007, 008

`HitPacket`, `HitResult`, `DefenseOutcome`, `PostureOutcome`, `StatusOutcome` e `ImpactOutcome` existem em `Realm.Core.Damage` como `readonly struct` unmanaged sem campos de referência, com os campos da regra 1 do GDD 15 no `HitPacket`; o asmdef `Realm.Core.Damage` (`noEngineReferences: true`) tem sua linha em `tools/ci/assembly-matrix.json` e o `Check-Assemblies.ps1` passa

### [atributos-001](../../production/epics/atributos/story-001-assemblies-leitura-e-escrita.md) · 1 d · estrutura-001, 002, 003, 007

Os asmdefs `Realm.Core.Attributes` e `Realm.Core.Attributes.Writing` (este com `autoReferenced: false` e só interfaces e tipos de escrita) existem sem engine, cada um com sua linha em `tools/ci/assembly-matrix.json`; um asmdef fora da matriz que referencie `Writing` faz o `Check-Assemblies.ps1` falhar, e um teste confirma que nenhum tipo público de `Realm.Core.Attributes` implementa `IResourceWriter`, `IModifierWriter` ou `IPrimaryStatsWriter`

### [frame-data-001](../../production/epics/frame-data/story-001-ficha-de-runtime-imutavel.md) · 1 d · estrutura-001, 002, 009; catalogo-006

Na montagem, o DTO `ActionFrameData` vira uma `ActionFrameSheet` imutável: fases, janelas por tipo em arrays ordenados por início, categorias aceitas em bitmask, ligações de combo resolvidas para `ActionId` e atributos da ação (`categoria`, `prioridade_forcada`, `imbloqueavel`, `parryavel`), sem referência ao DTO de origem

### [input-001](../../production/epics/input/story-001-asset-de-acoes-e-assembly-do-input.md) · 1 d · estrutura-002, 007, 009

O `InputActionAsset` atribuído como ações do projeto tem os mapas `gameplay`, `ui` (Navigate, Submit, Cancel, Point, Click, ScrollWheel), `sistema` (pausa, inventário) e `debug` (` / F1, F2, F3, F4, F5), os esquemas Teclado+Mouse e Controle com os bindings padrão da regra 7, e a classe C# gerada compila dentro de `Realm.Core.Input`, cujo asmdef referencia o assembly do Input System pelo nome verificado no 6.7 e passa no `Check-Assemblies.ps1`

## Capacidade e riscos

7 dias estimados. Os módulos do Core ainda não registram passos na simulação composta (só `PhysicsSyncStep`); isso entra com a primeira story que precisar de passo de módulo. input-001 depende do Input System 6.7 já presente no manifest. frame-data-001 usa o `IDataCatalog<T>` da catalogo-006.

## Conclusão

Testes, revisão, evidência e aprovação de QA.
