# ADR-016: Pipeline de renderização: URP Forward+, GI por Adaptive Probe Volumes, pós por Volume, cores protegidas e perfis de PC

## Status
Accepted

## Date
2026-12-25

## Last Verified
2026-12-25

## Decision Makers
Igris (Claude Code), por delegação de Victor (modo autônomo, 2026-12-25). Sem perguntas ao dono: em cada ponto foi escolhida a opção recomendada, e a escolha fica registrada no texto.

Revisão: **revisão interna, não independente**, feita pelo autor nos papéis de unity-specialist e technical-director (TD-ADR). Nenhum agente revisor foi chamado nesta execução. As notas dessas revisões estão em "Revisão interna", no fim do documento, e já foram aplicadas. Antes da aceitação, recomenda-se uma revisão independente (`/architecture-review` em sessão nova, ou o unity-specialist e o technical-director chamados de fato).

*(Revisão TD de 2026-12-25)* Revisão **independente** do technical-director (gate TD-ADR) feita em 2026-12-25: veredito CONCERNS, notas TD-1 a TD-9 aplicadas no texto e listadas em "Revisão TD independente", no fim do documento. O papel de unity-specialist continua só com revisão interna.

## Summary
O jogo não tinha decisão sobre pipeline de renderização, GI, sombras, AO, pós-processamento, anti-aliasing, orçamento de quadro de GPU nem perfis de qualidade, e o protótipo visual do Nível 0 e a pintura de albedo e trim sheets dependem disso (gate-check de 2026-12-25, concern 3). A decisão: URP 17.7 em **Forward+** com Render Graph; luz direta em tempo real; luz indireta pré-calculada em **Adaptive Probe Volumes** (APV, sem lightmaps), com cenários de luz para ocupada/libertada; Surface Cache GI e Static Batching desligados; SRP Batcher com GPU Resident Drawer; SSAO baixa e de raio curto; pós por Volumes com tonemapping Neutral e grading em HDR; névoa própria em passe de profundidade; um **passe de cores protegidas** depois do pós, antes dos glifos do ADR-006; SMAA; e três perfis de PC (Alto, Médio, Baixo) com invariantes de legibilidade que nenhum perfil pode desligar.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS), URP `com.unity.render-pipelines.universal` 17.7.0 (instalado no projeto, `realm-of-steel-and-sorcery/Packages/manifest.json`) |
| **Domain** | Rendering |
| **Layer** | Presentation. O pipeline não está no mapa de camadas da `architecture.md`; o consumidor direto é o VFX (10, Presentation) e o HUD (50, Presentation). Precisa existir antes do protótipo visual do Nível 0, não antes da simulação. |
| **Knowledge Risk** | HIGH. O 6.7 é posterior ao corte do modelo (VERSION.md). O módulo local `modules/rendering.md` foi escrito para 6.3 e não foi reverificado no 6.7. O que o 6.7 muda em renderização vem de um resumo parcial do What's new (Surface Cache GI substitui Enlighten; Static Batching desligado por padrão e incompatível com Surface Cache GI; GTAO como AO padrão; oclusão pré-calculada depreciada). |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`; `modules/rendering.md` (6.3); `breaking-changes.md` (Renderer Feature em Render Graph; § 6.6 → 6.7); `deprecated-apis.md` (Rendering; § 6.6 → 6.7: Enlighten → Surface Cache GI, oclusão pré-calculada depreciada, `gpuSkinning` → `meshDeformation`); `current-best-practices.md` (Render Graph; adições do 6.7: GTAO padrão); `production/qa/evidence/spike-adrs-2026-12-25.md` (URP 17.7.0, `RecordRenderGraph` + `AddRasterRenderPass` em `AfterRenderingPostProcessing`, `postProcessData` ausente em renderer criado por script, captura em projeto Gamma); assets serializados do projeto real (`Assets/Settings/PC_RPAsset.asset`, `PC_Renderer.asset`, `DefaultVolumeProfile.asset`, `UniversalRenderPipelineGlobalSettings.asset`, `ProjectSettings/ProjectSettings.asset`, `QualitySettings.asset`); `design/art/art-bible.md` §§ 2.1–2.3, 4.1–4.7, 8.B, 8.C; `design/accessibility-requirements.md` (brilho/gama, flashes, movimento reduzido); `design/gdd/vfx-e-particulas.md` (`teto_vfx`, critério 18); `design/gdd/systems-index.md` (sistema 11: primeira versão com luz fixa por zona; spike de GI antes do dia/noite dinâmico); `docs/architecture/architecture.md` v1.4 (orçamento de quadro); ADR-006 §3; ADR-010 §1; `project.yaml` (`performance.*`); `docs/registry/architecture.yaml` |
| **Post-Cutoff APIs Used** | Render Graph do URP (`ScriptableRenderPass.RecordRenderGraph`, `AddRasterRenderPass`), **verificado no spike** com 17.7.0. GPU Resident Drawer, Forward+, APV e SMAA existem desde o 6.0 (antes do corte), mas o comportamento no 6.7 **não** está na referência local. Campos vistos nos assets serializados do projeto, sem documentação local: `m_RenderingMode: 2` (Forward+ no template), `m_GPUResidentDrawerMode`, `m_LightProbeSystem`, `m_SupportProbeVolumeScenarios`, `m_SupportProbeVolumeScenarioBlending`, `m_UpscalerPriority` (lista de upscalers, hoje só `unity.auto`), `SurfaceCacheGIVolumeOverride` (componente de Volume, ligado no `DefaultVolumeProfile` do template), `ScreenSpaceAmbientOcclusion.AOMethod`. Nenhuma API depreciada é usada. |
| **Verification Required** | V1 a V15, na seção "Validation Criteria". *(Revisão TD de 2026-12-25: a V13 saiu da lista, porque só pode ser medida com o Nível 0 pronto, e o Nível 0 depende deste ADR; a V12 entrou, porque decide o mecanismo do §7.)* **Bloqueiam a aceitação**, todas viáveis num projeto de spike com URP 17.7 em espaço Linear: V1 (GPU Resident Drawer ativo com URP Lit), V2s (bake de APV no 6.7 numa cena de teste), V4 (Surface Cache GI realmente desligado), V6 (ordem dos passes depois do pós em relação ao SMAA), V8 (profundidade disponível no passe de cores protegidas), V9 (cores medidas no quadro final em espaço Linear) e V12 (camada de renderização em `SkinnedMeshRenderer` e desenho filtrado por camada). As demais, inclusive a V13, são **critérios de validação depois da aceitação**, cada uma com o gatilho de revisão deste ADR escrito em "Validation Criteria". |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-003 (o `GameRoot` aplica o perfil de qualidade no boot; sem estático), ADR-005 (câmera única, FOV 45–75°), ADR-006 (`SignalRenderer` em `AfterRenderingPostProcessing`), ADR-007 (assemblies: Renderer Features no assembly de Presentation), ADR-010 (flag `Static` do cenário). Todos Accepted em 2026-12-25. |
| **Amends** | Aplicar só na aceitação deste ADR, não antes. **ADR-010 §1** (linha "O flag `Static` é marcado por causa da renderização (batching, iluminação)"): passa a valer só *Contribute GI* (bake do APV); *Batching Static* não é usado. **ADR-006 §3**: no evento `AfterRenderingPostProcessing`, o `SignalRenderer` roda **depois** do passe de cores protegidas deste ADR; nada mais muda no ADR-006. **`architecture.md`**, tabela "Orçamento de quadro consolidado": a linha "Render 8,0 ms" vira CPU da thread principal, com a divisão do §8, e entra a tabela de GPU do §8. **`project.yaml`**: o comentário de `draw_call_limit` passa a apontar a métrica do §8 (continua provisório). |
| **Enables** | Protótipo visual do Nível 0; pintura de albedo e trim sheets (art bible 6.2, 8.A); ADR-012 (combinar malhas das peças, com a métrica de batches do §8); ADR-013 (HUD em UI Toolkit composto por cima do quadro final); futuro ADR do sistema 11 dinâmico (dia/noite e clima), que reabre o Surface Cache GI. |
| **Blocks** | Primeiro protótipo visual do Nível 0 e qualquer arte de nível; épico do VFX (10) na parte do passe dos glifos; épico de Iluminação por zona (11). |
| **Ordering Note** | A migração (seção "Migration Plan") é feita no primeiro sprint de arte, antes de pintar o primeiro trim sheet: as medições HSV da art bible (4.4) só valem com tonemapping, grading e espaço de cor deste ADR. |
| **Amended By** | *(Emenda de 2026-12-25, spike do ADR-016)* Achados do spike das verificações bloqueantes (evidência em `production/qa/evidence/spike-adr016-2026-12-25.md`), aplicados sem mudar a decisão nem o status: (1) V4 e regra 4: a garantia contra o Surface Cache GI passa a ser reprovar no build qualquer renderer com `SurfaceCacheGIRendererFeature`; tirar o override do Volume é só limpeza (§2, Risks, V4); (2) §4 e V5: a SSAO é controlada só pelo Volume (`ScreenSpaceAmbientOcclusionVolumeOverride`), com modo escolhido de forma explícita; (3) §7: glifos e cores protegidas saem sem anti-aliasing; (4) regra 6 e §10: o `MaterialPropertyBlock` também vaza para o material de substituição dos passes de redesenho; (5) Migration Plan: "BatchRendererGroup Variants = Keep All" e a referência a `Unity.RenderPipelines.GPUDriven.Runtime` como passos explícitos; (6) toda captura de cor espera ≥ 3 s de player. |

## Context

### Problem Statement
A arquitetura-mestre tem uma fatia "Render 8,0 ms" marcada como estimativa, e o projeto ainda está com o template de URP (assets `PC_*` e `Mobile_*`, um `DefaultVolumeProfile` com componentes de teste, Surface Cache GI ligado por padrão, MSAA desligado, sem upscaler escolhido). A art bible depende de decisões de renderização que ninguém tomou:
- o grading por região em Volume (4.4);
- a sobrevivência do âmbar e dos sinais ao pós (4.4, "ponto técnico");
- a SSAO baixa contra iluminação dupla (2.2);
- a névoa que recua no combate e o recorte nos inimigos engajados (2.3);
- a medição das faixas HSV no quadro final (4.2).

Além disso, o 6.7 trocou o Enlighten pelo Surface Cache GI e desligou o Static Batching por padrão, e o ADR-010 ainda fala em marcar o cenário como estático "por causa do batching". Sem este ADR, o primeiro trim sheet seria pintado contra um tonemapping e um grading que podem mudar, e as faixas medidas perderiam o valor.

### Constraints
- Alvo de hardware: **1080p na RTX 4050 Laptop, VRAM ≤ ~4,5 GB, texturas ≤ 2K** (`design/gdd/game-concept.md`, citado na art bible 8.B). 60 fps, 16,67 ms (`project.yaml`).
- `draw_call_limit: 3000` e `memory_ceiling_mb: 6144` são **provisórios, sem fonte** (`project.yaml`).
- Render Graph é obrigatório no URP (o modo de compatibilidade saiu no 6.4, `architecture.md`); passes customizados usam `RecordRenderGraph`.
- Projeto em espaço de cor **Linear** (`m_ActiveColorSpace: 1` no `ProjectSettings.asset` do projeto real). O spike rodou em Gamma (`m_ActiveColorSpace: 0`), e por isso as cores puras saíram atenuadas na captura.
- Estilo pintado à mão sobre PBR leve (art bible 6.2): a luz pintada não tem direção, e a direção vem só do URP (2.2).
- Armadura modular: até 6 renderizadores com skinning por humano, ≈ 60 com 10 humanos (8.B, 8.C-1). `meshDeformation` já está em GPU em lote (`meshDeformation: 2` no projeto).
- Na primeira versão, a luz é fixa por zona; dia/noite dinâmico e clima são Full Vision, com spike de GI antes (systems-index, sistema 11, nota B7 do TD).
- Dono solo, projeto hobby: bake e ajuste de luz precisam caber num fluxo de uma pessoa.

### Requirements
- Os sinais de combate e o âmbar chegam à tela dentro das faixas da art bible 4.2, com qualquer grading, perfil de qualidade e ajuste de brilho (4.4; GDD 10, critério 18; acessibilidade, "Brilho / gama"). *(Revisão TD de 2026-12-25, TD-6: a garantia por construção vale para os **glifos** (`SignalRenderer`) e para as superfícies **âmbar protegidas** (§7). O flash vermelho no corpo do inimigo e o recorte passam pelo pós e são conferidos por medição (V10), não garantidos nos extremos do brilho de acessibilidade; o portador normativo do sinal é o glifo, com a forma, como pede o critério de acessibilidade.)*
- Piso de contraste de silhueta 3:1 do inimigo engajado em qualquer espaço de luta (2.3), com névoa que recua e recorte nos engajados.
- Estados de luz distintos por região (ocupada, libertada, noite, covil, vila) e a transição de libertação de 3–5 s (2.2, VS).
- Morte: dessaturação até quase monocromático em ≈ 0,5 s, mantendo **um** ponto âmbar visível (2.2).
- Nenhum efeito de pós que prejudique a leitura ou a acessibilidade: sem desfoque de movimento, nenhum flash acima de 3 por segundo (acessibilidade, "Limite de flashes" e "Movimento reduzido").
- A UI não sofre o grading (art bible 4.6, item 2).
- Orçamento de GPU e de CPU de renderização com fonte ou marcado como provisório, com plano de medição.

## Decision

### 1. Pipeline e caminho de renderização
- **URP 17.7.0, caminho Forward+** (o mesmo do template, `m_RenderingMode: 2`). Forward+ não tem o limite de luzes por objeto do Forward e é o que o GPU Resident Drawer exige. HDR ligado em todos os perfis, com buffer de 32 bits (`m_HDRColorBufferPrecision: 0`); 64 bits só se a V10 mostrar desvio de matiz no bloom.
- **Render Graph sempre.** Todo passe próprio implementa `RecordRenderGraph`. Nenhum `Execute(ScriptableRenderContext, ref RenderingData)`.
- **Uma câmera base**, sem câmeras de overlay (camera stacking). O HUD em UI Toolkit é composto por cima do quadro final (ADR-006, ADR-013).
- **Espaço de cor Linear**, mantido. Saída SDR; a saída HDR para monitores HDR fica desligada, porque as faixas da art bible são medidas em SDR.
- Todo `UniversalRendererData` criado por script **must** receber `postProcessData` (`Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset`). Sem isso, o pós some em silêncio (achado do spike).

### 2. Iluminação global
- **Luz direta em tempo real** para sol, lua e luzes-chave, com sombras em tempo real.
- **Luz indireta pré-calculada em Adaptive Probe Volumes (APV)**, sem lightmaps (sem UV2 a autorar). Modo de luz mista **Baked Indirect**: sol, lua e luzes práticas fixas importantes são *Mixed* (direta em tempo real, rebatimento no APV); luzes de preenchimento pequenas e fixas são *Baked*, só para o APV; luzes que se movem ou tremulam (tocha na mão, magia) são *Realtime*, sem contribuição ao bake.
- Cenário estático: *Contribute GI* ligado e *Receive GI = Light Probes*. Personagens e objetos móveis recebem o APV por pixel.
- **Cenários de luz do APV** para os estados de região que o mesmo lugar pode ter: "ocupada" e "libertada" por região, e "noite" quando houver. A transição de libertação (VS) mistura os dois cenários em 3–5 s, junto com o peso dos Volumes (§5) e a animação da cor, intensidade e ângulo do sol. No Nível 0 (arena), um só cenário.
- **Reflection probes** pré-calculados por área, com projeção de caixa e mistura (valores do template, mantidos).
- **Surface Cache GI desligado** em todos os perfis: o `SurfaceCacheGIVolumeOverride` sai do `DefaultVolumeProfile` (ou fica com `enabled = false`). *(Emenda de 2026-12-25, spike do ADR-016)* No URP 17.7 o override só tem efeito com a Renderer Feature `SurfaceCacheGIRendererFeature` no renderer (`[VolumeRequiresRendererFeatures]`); a garantia, portanto, é **nenhum `UniversalRendererData` do projeto ter `SurfaceCacheGIRendererFeature`**, conferido por uma verificação de build própria (V4). Tirar o override do Volume fica como limpeza, não como garantia. Enlighten não é usado (depreciado no 6.7). O Surface Cache GI volta à mesa no ADR do sistema 11 dinâmico, depois do spike de GI na RTX 4050 que o systems-index já pede.
- **Oclusão pré-calculada (occlusion culling baked) não é usada** (depreciada no 6.7). O culling da GPU do GPU Resident Drawer fica desligado até a medição do Nível 0 mostrar ganho (V14).

### 3. Sombras
- Luz principal: sombras suaves, cascatas conforme o perfil (§9). Distância padrão de 50 m no Alto (valor do template, provisório): cobre a câmera de terceira pessoa e o horizonte próximo da arena.
- Luzes adicionais: só as luzes práticas que a cena marca como "com sombra" (a fogueira central da vila, o key único da arena de chefe, art bible 2.2). Limite por perfil (§9). Tochas, magias e brilhos não fazem sombra.
- Personagens projetam e recebem sombra. Partículas e glifos não projetam sombra (o glifo já é `ZTest Always`, sem sombra, ADR-006).

### 4. Oclusão de ambiente
- Renderer Feature **Screen Space Ambient Occlusion** do URP, **baixa e de raio curto**, só para o contato entre objetos diferentes (art bible 2.2 e 8.B). Ponto de partida: intensidade 0,4, raio 0,3, força na luz direta 0,25 (valores do template, coerentes com a 2.2). O technical-artist fecha os valores no Nível 0 com o teste de iluminação dupla da 2.2: a fresta ou o contato não pode ficar abaixo do V mínimo da área (4.4); se ficar, corrige-se primeiro a SSAO.
- Método: o padrão do 6.7 (GTAO segundo o resumo do What's new; V5). Resolução cheia no Alto, metade no Médio, desligada no Baixo.
- *(Emenda de 2026-12-25, spike do ADR-016)* **No URP 17.7 a SSAO é controlada só pelo Volume.** Os valores da Renderer Feature `ScreenSpaceAmbientOcclusion` são ignorados (referência inerte, setter `[Obsolete]`); quem manda é o `ScreenSpaceAmbientOcclusionVolumeOverride`, e a feature só roda com intensidade, raio e falloff acima de 0 no Volume. Por isso o **modo** (SSAO ou GTAO) e os **valores** (intensidade, raio, força na luz direta) ficam no Volume, com escolha explícita gravada no perfil: um override novo nasce em GTAO, e o `DefaultVolumeProfile` do projeto real está em SSAO (`m_Mode: 0`), então nenhum dos dois pode ficar implícito. O ponto de partida continua intensidade 0,4, raio 0,3, luz direta 0,25; o modo é fechado na V5. O perfil Baixo desliga a AO tirando a feature do renderer (§9). A feature continua no renderer dos perfis Alto e Médio, porque é ela que liga o passe.

### 5. Pós-processamento por Volume
Volumes do URP, todos com o tonemapping e o modo de grading abaixo:
- **Tonemapping Neutral**, não ACES. O ACES desloca matiz e saturação dos emissivos fortes, e isso empurra cores para as faixas reservadas da 4.2. O Neutral preserva o matiz.
- **Grading em HDR** (`m_ColorGradingMode` em High Dynamic Range), LUT de 32.
- **Bloom** ligado, com limiar alto (só emissivos acima de 1 em HDR), porque o flash do imbloqueável no corpo do inimigo pede bloom (GDD 10). O teto de intensidade fica com o technical-artist, medido pela V10 (pergunta aberta do GDD 10).
- **Desligados no jogo:** desfoque de movimento, profundidade de campo, granulação, aberração cromática, lens flare de tela e projeção Panini. A vinheta só aparece no Volume de morte. *(Revisão TD de 2026-12-25, TD-1: o texto anterior permitia profundidade de campo em menus, o que contradiz a art bible 2.2, "Menus / mapa: sem pós-processo de cena".)* Menus e mapa ficam sem pós de cena. Profundidade de campo só pode existir em cenas não interativas, se o jogo vier a tê-las, nunca em jogo nem em menu.
- Pilha de Volumes, da menor para a maior prioridade:
  1. **Base global**: tonemapping, modo de grading e bloom do projeto. Nada de grading de cor aqui.
  2. **Região**: um perfil por estado de região (ocupada, libertada, noite, covil, vila), com *Color Adjustments*, *White Balance* e *Shadows Midtones Highlights* calibrados contra as médias HSV da 4.4. Volumes locais com distância de mistura nas fronteiras entre regiões.
  3. **Passe de clareza do combate** (2.3): saturação do ambiente −10% e recuo da névoa (§6), com peso animado de 0 a 1 ao entrar em combate e de volta ao sair.
  4. **Libertação** (VS): peso animado em 3–5 s, junto com a mistura de cenários do APV (§2).
  5. **Morte**: saturação até quase monocromático e vinheta, com peso de 0 a 1 em ≈ 0,5 s. Sem vermelho.
  6. **Brilho/gama de acessibilidade** (VS): *Lift Gamma Gain* global, de −50% a +50%.
  7. *(Revisão TD de 2026-12-25, TD-2)* **Reduzir flashes** (VS; acessibilidade, "Reduzir flashes", item 2): Volume global com peso 0 ou 1 que baixa a intensidade do *Bloom* (fator a calibrar pelo technical-artist). A queda de intensidade da emissão dos próprios sinais fica com o VFX (ADR-006); este Volume cobre só a parte do pós. Faltava no texto anterior: a opção pede que o bloom dos sinais caia, e nada no pipeline respondia a isso.
- Os pesos dos Volumes 3 a 7 são escritos **só** pelo `PostFxDirector` (Presentation), no `LateUpdate`, a partir de estado já publicado pela simulação; a simulação nunca lê nem escreve Volume (princípio 2 da arquitetura).

### 6. Névoa própria
- A névoa do URP por `RenderSettings.fog` fica desligada. A névoa do jogo é um **passe em tela cheia lendo a profundidade**, no evento `BeforeRenderingTransparents`, com altura (névoa baixa no chão, 2.2) e distância.
- Parâmetros num `VolumeComponent` próprio (`RealmFog`): densidade, altura, cor, distância de início e **raio de recuo em volta do jogador**, com teto de densidade dentro do raio (≈ 25 m, art bible 2.3). Por ser componente de Volume, a névoa se mistura com os perfis de região e com o passe de clareza sem código de transição próprio.
- Os materiais do mundo continuam URP Lit, sem variante de névoa. Transparentes e VFX não recebem a névoa do passe (aceito; o VFX pode ler os mesmos parâmetros globais se precisar).

### 7. Cores protegidas, recorte e glifos depois do pós
- **Passe de cores protegidas** (`ProtectedEmissivePass`), Renderer Feature no evento `AfterRenderingPostProcessing`, **antes** do `SignalRenderer` do ADR-006. Ele redesenha só os renderizadores marcados com a camada de renderização `ProtectedEmissive` (fontes de poder em âmbar; no VS, o santuário de retorno visto na morte), com shader unlit que escreve a cor emissiva validada (faixa da 4.2) e **`ZTest LEqual` contra a profundidade da cena**, para não aparecer através de paredes. A versão iluminada do mesmo objeto continua no passe de opacos, com forma, sombra e bloom normais. O que o passe garante é que a parte emissiva chega à tela sem grading, dessaturação de morte, brilho de acessibilidade ou tonemapping. Isso responde ao "ponto técnico" da art bible 4.4 e permite o único ponto âmbar na tela de morte (2.2).
- *(Revisão TD de 2026-12-25, TD-3 a TD-5)* Regras do `ProtectedEmissivePass` que faltavam:
  - **Só a máscara emissiva.** O shader do passe amostra o mapa de emissão do material e descarta (`clip`) os pixels fora dele; o objeto inteiro nunca é repintado.
  - **Morte com um só ponto âmbar** (art bible 2.2). Enquanto o Volume de morte tem peso acima de 0, o passe desenha só a camada `ReturnShrine` (o santuário de retorno). As outras fontes `ProtectedEmissive` passam pelo pós e dessaturam com o resto da cena. Quem troca o filtro é o `PostFxDirector`, junto com o peso da morte. Sem essa regra, toda fonte de poder na tela sobreviveria à morte, e a art bible pede uma só.
  - **Intensidade sem `MaterialPropertyBlock`.** A queda da geometria âmbar da arena para ≤ 40% nas janelas de ponto fraco (art bible 4.2) e o pulso lento usam uma propriedade global de shader (`Shader.SetGlobalFloat`, escrita pela apresentação) ou o material compartilhado da arena. Nunca MPB (regra 6).
  - **Compatível com o GPU Resident Drawer.** As fontes âmbar são cenário estático, desenhado pelo GPU Resident Drawer, e os shaders de substituição do `ProtectedEmissivePass` e do `EngagedRimPass` precisam suportar instanciamento do BatchRendererGroup (variante `DOTS_INSTANCING_ON`, já presente em Shader Graph). Conferido na V8.
  - **O passe ignora névoa e transparentes.** Transparentes (fumaça, poeira, VFX) não escrevem profundidade, então a fonte âmbar protegida aparece através da fumaça e sem névoa. Fica aceito como consequência (as fontes de poder são marcos de horizonte, art bible 1.2 A), registrado em Negative.
- **Recorte (rim) nos inimigos engajados** (2.3): passe `EngagedRimPass` no evento `AfterRenderingOpaques`, que redesenha com um shader aditivo de Fresnel só os renderizadores na camada de renderização `Engaged`. O VFX ou a apresentação liga e desliga a camada em `Renderer.renderingLayerMask` dos inimigos engajados. Como roda antes do pós, o recorte passa pelo grading, e a intensidade é limitada para nunca passar do flash de parry (2.3). Nada de `MaterialPropertyBlock` nem de troca de material para isso.
- **Ordem no `AfterRenderingPostProcessing`:** `ProtectedEmissivePass` → `SignalRenderer` (ADR-006) → (fora do URP) HUD em UI Toolkit.
- *(Emenda de 2026-12-25, spike do ADR-016)* **Sem anti-aliasing nos passes depois do pós.** A V6 confirmou que, no URP 17.7, o SMAA roda dentro do pós (StopNaN → SMAA → Bloom → Uber) e os passes do `AfterRenderingPostProcessing` são gravados depois dele: os glifos e as cores protegidas saem **sem AA** (0 pixels intermediários na borda, com e sem SMAA), e a cor validada não muda. Se a borda serrilhada incomodar, a suavização fica **no shader do glifo** (borda por distância ou alfa); trocar para FXAA não é a saída, porque o FXAA roda depois dos glifos e alteraria a cor nas bordas.

### 8. Orçamento de quadro de renderização
Alvo: 1080p, RTX 4050 Laptop, perfil Alto, pior caso do Nível 0 (chefe, grupo e magia de área). **Todos os valores abaixo são provisórios**, salvo onde a fonte é indicada. Medição: player de desenvolvimento, 60 s de luta com o chefe, Profiler (marcadores de CPU da thread principal e da thread de renderização) e tempos de GPU por passe, mais o Frame Debugger para contar os passes. Registro da medição em `production/qa/evidence/`.

**GPU (16,6 ms por quadro):**

| Fatia | Orçamento | Fonte |
|---|---|---|
| Opacos (Forward+, URP Lit, APV por pixel) | 5,5 ms | Provisório |
| Sombras (luz principal e até 4 adicionais) | 2,5 ms | Provisório |
| SSAO, incluindo o pré-passe de profundidade e normais *(Revisão TD de 2026-12-25)* | 0,8 ms | Provisório |
| Névoa (§6) | 0,3 ms | Provisório |
| Transparentes e VFX Graph | 1,5 ms | `teto_vfx` do GDD 10 (lá, custo médio de CPU + GPU do efeito) |
| Pós (bloom, grading, tonemapping, vinheta, SMAA) | 1,2 ms | Provisório |
| Recorte e cores protegidas (§7) | 0,2 ms | Provisório |
| Glifos | 0,1 ms | ADR-006 |
| HUD em UI Toolkit | 0,4 ms | Provisório |
| Reserva | 4,1 ms | — |
| **Total** | **16,6 ms** | |

**CPU, thread principal**: os 8,0 ms da `architecture.md` ("Render: submissão URP, sombras, pós", estimativa) ficam, divididos assim, todos provisórios: culling e GPU Resident Drawer 2,0; culling dos projetores de sombra 1,5; montagem do Render Graph e setup do URP 1,5; preparação do skinning em lote 1,0; Volumes e `PostFxDirector` 0,5; folga interna 1,5. **Thread de renderização** ≤ 12 ms (provisório; ela roda em paralelo, mas precisa caber no quadro).

*(Revisão TD de 2026-12-25, TD-7)* O GPU Resident Drawer cobre `MeshRenderer`; na documentação do 6.0 ele **não** cobre `SkinnedMeshRenderer`, e no 6.7 isso não foi verificado. Os ≈ 60 renderizadores com skinning da armadura modular contam, portanto, como desenhos do SRP Batcher, sem a economia do GPU Resident Drawer. A fatia "culling e GPU Resident Drawer 2,0" não pode ser lida como se os personagens estivessem dentro dela; o custo deles aparece na V13, e as alavancas continuam as da art bible 8.C-1 e do ADR-012.

**Draw calls**: `draw_call_limit: 3000` continua provisório. Com SRP Batcher e GPU Resident Drawer, "draw call" deixa de ser uma métrica clara; a métrica adotada é **Batches ≤ 3000 e SetPass ≤ 300** (provisório) no painel de renderização do Profiler, no pior caso do Nível 0. O número é fixado depois da primeira medição.

**Memória**: VRAM ≤ ~4,5 GB (fonte: conceito, citado na art bible 8.B). `memory_ceiling_mb: 6144` (RAM) continua provisório. Dentro da VRAM, teto provisório de 256 MB para os dados do APV por cena, somados os cenários; medido pela V3.

### 9. Perfis de qualidade para PC
Três níveis em `QualitySettings`, cada um com o próprio URP Asset. Os níveis e assets `Mobile` do template saem do projeto (alvo só PC).

| Item | **Alto** (padrão na RTX 4050 Laptop) | **Médio** | **Baixo** |
|---|---|---|---|
| Escala de render | 1,0 | 1,0 | 0,77 com upscaler espacial (V7) |
| Anti-aliasing | SMAA alto | SMAA médio | SMAA baixo |
| Sombra principal | 2048, 4 cascatas, 50 m, suave alta | 2048, 2 cascatas, 40 m, suave média | 1024, 2 cascatas, 30 m, suave baixa |
| Luzes adicionais com sombra | até 4, atlas 2048 | até 2, atlas 1024 | nenhuma |
| SSAO | resolução cheia | metade da resolução | desligada (renderer sem a feature) |
| Bloom | qualidade alta | metade da resolução | um quarto da resolução |
| LOD bias | 1,0 | 0,85 | 0,7 |

**Invariantes, iguais em todos os perfis** (nenhum perfil e nenhuma opção podem desligar): HDR, espaço Linear, tonemapping Neutral, Volumes de região e de clareza, névoa com recuo, `EngagedRimPass`, `ProtectedEmissivePass`, `SignalRenderer`, ausência de desfoque de movimento. Esses itens carregam a legibilidade do combate (Pilar 2) e as faixas da art bible; o perfil só troca custo, nunca leitura.

As medições HSV da art bible (4.4) e o piso de 3:1 (2.3) são calibrados no **Alto**. No Médio e no Baixo, o teste de aprovação é o mesmo de legibilidade (os três sinais distinguíveis pela forma, 3:1 contra o fundo), não as médias HSV.

**Anti-aliasing**: SMAA, pós-processado e sem histórico. Não há TAA nem STP por padrão: o rastro temporal borra armas rápidas e telégrafos, justamente o que o jogador precisa ler. O STP pode entrar depois como opção, se um teste de rastro em golpe rápido passar. O SMAA é configurado na câmera (modo de anti-aliasing da câmera), não no URP Asset.

### 10. Batching e materiais
- **SRP Batcher** ligado (já está no template).
- **GPU Resident Drawer** em modo de desenho instanciado em todos os perfis (V1).
- **Static Batching desligado**, nas Player Settings e no flag *Batching Static* dos objetos (emenda ao ADR-010 §1). Com o GPU Resident Drawer, o Static Batching duplica malhas na memória sem ganho esperado, e o 6.7 já o desliga por padrão. A V14 confirma a escolha medindo os dois.
- Materiais do mundo: URP Lit ou Shader Graph compatível com SRP Batcher, 1 material por peça (art bible 8.B). **Nenhum `MaterialPropertyBlock` em renderizador do mundo ou de personagem**: ele tira o renderizador do SRP Batcher e do GPU Resident Drawer. Variação por instância vem de variantes de material ou de camadas de renderização (§7). *(Emenda de 2026-12-25, spike do ADR-016)* O MPB também vaza para o material de substituição dos passes de redesenho (recorte e cores protegidas), então a proibição vale também para não estragar o §7. O `SkinnedMeshRenderer` fica no SRP Batcher, fora do GPU Resident Drawer (confirmado na V12); a métrica de batches dos personagens é a do SRP Batcher.
- LOD com transição por dithering (`m_EnableLODCrossFade: 1`, mantido); níveis da art bible 8.A.

### Architecture Diagram
```
Quadro (câmera única, Forward+, Render Graph)
 ├─ Culling (GPU Resident Drawer; sem oclusão pré-calculada)
 ├─ Sombras: luz principal (cascatas do perfil) + até N adicionais marcadas
 ├─ Pré-passe de profundidade/normais (exigido pela SSAO)
 ├─ SSAO (se o perfil liga)
 ├─ Opacos: URP Lit + APV por pixel + reflection probes
 ├─ AfterRenderingOpaques ── EngagedRimPass (camada Engaged)
 ├─ Céu
 ├─ BeforeRenderingTransparents ── RealmFogPass (profundidade + VolumeComponent RealmFog)
 ├─ Transparentes + VFX Graph
 ├─ Pós (Volumes: base → região → clareza → libertação → morte → brilho)
 │     bloom · grading HDR · tonemapping Neutral · vinheta (só morte) · SMAA
 ├─ AfterRenderingPostProcessing
 │     1. ProtectedEmissivePass (camada ProtectedEmissive, ZTest LEqual)
 │     2. SignalRenderer (ADR-006, ZTest Always)
 └─ HUD em UI Toolkit (fora do URP, por cima)

Simulação ──(estado publicado)──► PostFxDirector (LateUpdate) ──► pesos de Volume, mistura de cenário do APV
                                   VFX/Apresentação ──► Renderer.renderingLayerMask (Engaged)
```

### Key Interfaces
Contratos novos, todos no assembly de Presentation (ADR-007), sem referência a partir da simulação:

```csharp
/// Camadas de pós que a apresentação controla. As de região são Volumes de cena, sem código.
/// (Revisão TD de 2026-12-25: ReducedFlashes entra para o Volume 7 do §5.)
public enum PostFxLayer : byte { CombatClarity, Liberation, Death, AccessibilityBrightness, ReducedFlashes }

/// Único escritor dos pesos dos Volumes de PostFxLayer e da mistura de cenários do APV.
/// Chamado só no LateUpdate pela apresentação; a simulação nunca o conhece.
public interface IPostFxDirector
{
    /// Peso alvo de 0 a 1; a transição usa a duração definida no perfil da camada (dado, não código).
    void SetLayerTarget(PostFxLayer layer, float weight01);
    /// Ajuste de brilho de acessibilidade, de -0,5 a +0,5 (VS).
    void SetBrightness(float offset);
}

/// Componente de Volume da névoa (§6). Lido pelo RealmFogPass.
public sealed class RealmFog : VolumeComponent { /* densidade, altura, cor, início, raio e teto de recuo */ }

/// Nomes das camadas de renderização do projeto (em Realm.Shared, ao lado de PhysicsLayers, ADR-007).
/// (Revisão TD de 2026-12-25: ReturnShrine é o único protegido durante a morte, §7.)
public static class RenderLayers { public const string Engaged = "Engaged"; public const string ProtectedEmissive = "ProtectedEmissive"; public const string ReturnShrine = "ReturnShrine"; }
```

Renderer Features novas, todas com `RecordRenderGraph`: `EngagedRimFeature` (`AfterRenderingOpaques`), `RealmFogFeature` (`BeforeRenderingTransparents`), `ProtectedEmissiveFeature` (`AfterRenderingPostProcessing`, ordem anterior à `GlyphFeature`/`SignalRenderer` do ADR-006).

O perfil de qualidade é aplicado pelo `GameRoot` no boot (ADR-003) a partir do asset de configuração; no VS, o sistema de Configurações (53) troca o nível. Quem escreve o nível de qualidade: só o Bootstrap (59) e, no VS, as Configurações (53).

### Implementation Guidelines
1. Todo passe próprio **must** implementar `RecordRenderGraph`; **must never** sobrescrever `Execute(ScriptableRenderContext, ref RenderingData)` nem usar `CommandBuffer.DrawMesh` fora do Render Graph.
2. Todo `UniversalRendererData` criado por script **must** receber `postProcessData`.
3. O projeto **must** ficar em Forward+, espaço Linear, HDR ligado e tonemapping Neutral em todos os perfis.
4. A luz indireta **must** vir do APV; **must never** usar lightmaps, Enlighten ou Surface Cache GI sem um ADR que substitua este. *(Emenda de 2026-12-25, spike do ADR-016)* Nenhum `UniversalRendererData` **must** ter `SurfaceCacheGIRendererFeature`; uma verificação de build própria reprova o build se algum tiver (V4).
5. Cenário estático **must** ter *Contribute GI* e **must never** ter *Batching Static*; Static Batching fica desligado nas Player Settings.
6. Renderizadores do mundo e dos personagens **must never** receber `MaterialPropertyBlock`. *(Emenda de 2026-12-25, spike do ADR-016)* Além de tirar o renderizador do SRP Batcher e do GPU Resident Drawer, o MPB **vaza para o material de substituição** dos passes de redesenho (`EngagedRimPass`, `ProtectedEmissivePass`): no spike, um `_BaseColor` por MPB apagou o recorte magenta (V12).
7. Pesos de Volume e mistura de cenários do APV **must** ser escritos só pelo `IPostFxDirector`, no `LateUpdate`; a simulação **must never** ler ou escrever Volume, luz ou camada de renderização.
8. Cores reservadas e âmbar que precisam sobreviver ao pós **must** chegar à tela pelo `ProtectedEmissivePass` ou pelo `SignalRenderer`; **must never** depender de compensação de intensidade contra o grading.
9. Desfoque de movimento, profundidade de campo, granulação, aberração cromática e lens flare de tela **must** ficar desligados em jogo.
10. `RenderSettings.fog` **must** ficar desligado; a névoa vem do `RealmFog`.
11. Nenhum perfil de qualidade **must** desligar os invariantes do §9.
12. Câmeras de overlay (camera stacking) **must never** ser usadas sem ADR.
13. Oclusão pré-calculada **must never** ser usada (depreciada no 6.7).

## Alternatives Considered

### Alternative 1: Surface Cache GI (GI em tempo real do 6.7)
- **Description**: luz indireta dinâmica, sem bake, ligada pelo `SurfaceCacheGIVolumeOverride` (já ligado no template).
- **Pros**: sem bake; suporta dia/noite e libertação com luz móvel; é o substituto oficial do Enlighten.
- **Cons**: recurso novo do 6.7, fora da referência local, custo de GPU desconhecido na RTX 4050 Laptop, incompatível com Static Batching (resumo do What's new); dezenas de parâmetros (amostras, cascatas, filtros) sem guia local.
- **Rejection Reason**: a primeira versão tem luz fixa por zona (systems-index, sistema 11), então o principal ganho não se aplica ao MVP nem ao VS, e o custo é o maior risco de GPU do pipeline. Volta no ADR do sistema 11 dinâmico, depois do spike de GI que o systems-index já exige.

### Alternative 2: Lightmaps pré-calculados (Progressive Lightmapper) com light probes clássicos
- **Description**: luz indireta e sombras suaves de luzes fixas em lightmaps; probes clássicos para objetos móveis.
- **Pros**: o mais barato em GPU; maduro; sombras de contato de alta qualidade em cenário estático.
- **Cons**: exige UV2 em todo o cenário (mais trabalho no fluxo Meshy → Blender, art bible 8.A); bake lento; a transição ocupada → libertada exige dois conjuntos de lightmaps e troca de textura (VRAM); personagens recebem luz de qualidade menor que o cenário.
- **Rejection Reason**: custo de produção para um dono solo e a transição de libertação. O APV entrega a luz indireta sem UV2 e com cenários misturáveis.

### Alternative 3: Sem GI (só luz direta, céu/gradiente de ambiente e luz pintada)
- **Description**: ambiente por cor ou gradiente por região, trocado por script; o resto vem da luz pintada no albedo.
- **Pros**: zero bake e custo mínimo; coerente com o estilo pintado.
- **Cons**: interiores (vila, covil) ficam chapados, sem rebatimento das luzes práticas; o ambiente uniforme quebra o contraste em poças de luz (2.2: covil ≥ 5:1 local).
- **Rejection Reason**: os estados de luz da 2.2 dependem de rebatimento local. Fica como plano B se a V2 ou a V13 reprovarem o APV.

### Alternative 4: Deferred (ou Deferred+) no lugar de Forward+
- **Description**: G-buffer, muitas luzes baratas.
- **Pros**: custo por luz menor em cenas com muitas luzes.
- **Cons**: mais memória de render targets; o template e o GPU Resident Drawer já estão em Forward+; o número de luzes do jogo (tochas, fogueiras) cabe no Forward+.
- **Rejection Reason**: sem ganho claro para a contagem de luzes prevista, e mais VRAM.

### Alternative 5: TAA ou STP como anti-aliasing padrão
- **Description**: anti-aliasing temporal, com o STP também servindo de upscaler.
- **Pros**: melhor estabilidade em detalhes finos; o STP permite escala de render menor com boa imagem.
- **Cons**: rastro (ghosting) em objetos rápidos: armas, rastros de golpe e telégrafos, a informação mais importante do Pilar 2.
- **Rejection Reason**: legibilidade do combate. O STP pode virar opção depois de um teste de rastro.

### Alternative 6: MSAA 4×
- **Description**: anti-aliasing por amostragem na geometria.
- **Pros**: bordas de geometria nítidas, sem borrar.
- **Cons**: custo de memória e de banda em HDR a 1080p; não trata o serrilhado de shader nem o das bordas de alpha da vegetação.
- **Rejection Reason**: custo maior que o SMAA para um resultado que não cobre o serrilhado que o estilo tem.

### Alternative 7: Compensação de intensidade do âmbar e dos sinais contra o grading
- **Description**: autorar os emissivos com intensidade maior para que, depois do grading de cada região, caiam na faixa.
- **Pros**: sem passe extra.
- **Cons**: precisa ser recalibrado por perfil de região; não sobrevive à dessaturação da morte (−100% de saturação apaga qualquer âmbar) nem ao ajuste de brilho de acessibilidade.
- **Rejection Reason**: não cumpre o requisito da morte nem o da acessibilidade. O `ProtectedEmissivePass` cumpre os dois com um custo pequeno.

### Alternative 8: Névoa do URP (`RenderSettings.fog`) ou névoa nos shaders
- **Description**: névoa de distância embutida nos shaders Lit, ou uma variante própria de Lit com névoa de altura.
- **Pros**: sem passe extra; transparentes recebem a mesma névoa.
- **Cons**: a do URP não tem altura nem raio de recuo em volta do jogador (2.3); a de shader obriga um Lit próprio em todo material, contra a regra da art bible 8.B (shader próprio só se o Lit não segurar o visual).
- **Rejection Reason**: o passe de profundidade entrega altura, recuo e mistura por Volume sem tocar nos materiais.

## Consequences

### Positive
- O protótipo do Nível 0 e a pintura de albedo têm um alvo fixo: tonemapping, grading, AO e espaço de cor não mudam depois.
- A sobrevivência do âmbar e dos sinais fica garantida por construção, não por calibração, inclusive na morte e com ajuste de brilho.
- Sem UV2 e sem lightmaps, o fluxo Meshy → Blender → Unity fica mais curto.
- A transição de libertação usa recursos do pipeline (cenários do APV e pesos de Volume), sem troca de textura.
- O perfil de qualidade só troca custo; a leitura do combate é a mesma em todos.
- A fatia de renderização ganha divisão por passe e uma métrica de batches que faz sentido com GPU Resident Drawer.

### Negative
- Bake do APV a cada mudança de luz ou de cenário, e um bake por cenário de região (tempo de iteração).
- O APV tem resolução menor que lightmaps: sombras de contato do cenário vêm da SSAO e da oclusão pintada.
- Três passes próprios para manter (`EngagedRimPass`, `RealmFogPass`, `ProtectedEmissivePass`), escritos numa API pós-corte.
- Transparentes não recebem a névoa do passe.
- O Surface Cache GI fica para depois, e o dia/noite dinâmico vai exigir outro ADR.
- Sem TAA, detalhes finos (cabelo, grama) podem cintilar mais.
- *(Revisão TD de 2026-12-25)* As fontes âmbar protegidas aparecem através de fumaça e névoa (§7), e, se a V6 confirmar que o SMAA roda antes do `AfterRenderingPostProcessing`, suas bordas e as dos glifos ficam sem anti-aliasing.
- *(Revisão TD de 2026-12-25)* O flash no corpo do inimigo e o recorte passam pelo grading e pelo brilho de acessibilidade; só o glifo e o âmbar protegido têm a faixa garantida por construção.
- *(Revisão TD de 2026-12-25)* Os personagens com skinning ficam fora do GPU Resident Drawer (§8), então o ganho de CPU dele vale para o cenário, não para a armadura modular.

## Risks
- **Vazamento de luz do APV em paredes finas** (covis, interiores). Mitigação: paredes com espessura mínima, ajustes de validade e dilatação do APV, e volumes de ajuste por cômodo; testar na primeira masmorra do VS.
- **GPU Resident Drawer não ativar** com os shaders do projeto (variantes BatchRendererGroup removidas, material incompatível). Mitigação: V1 no primeiro sprint; plano B é ficar só com o SRP Batcher, revisando o orçamento de CPU.
- **Desvio de matiz no bloom com buffer HDR de 32 bits** empurrando o vermelho-perigo do corpo do inimigo para fora da faixa. Mitigação: V10; buffer de 64 bits ou teto de bloom.
- **Ordem real do SMAA e do upscaler em relação ao `AfterRenderingPostProcessing`** diferente do esperado (glifos e cores protegidas borrados ou em resolução reduzida no Baixo). Mitigação: V6 e V7; se o passe ficar antes do upscale, o glifo é calculado na resolução final pela F4 do GDD 10, e o Baixo só é liberado depois da V7.
- **O orçamento de 5,5 ms de opacos não fechar** com a armadura modular (≈ 60 renderizadores com skinning). Mitigação: V13 no Nível 0; as alavancas são as da art bible 8.C-1 (combinar peças no surgimento, LOD agressivo, limite de humanos) e o ADR-012.
- **Surface Cache GI continuar ativo** por um Volume esquecido. Mitigação: V4 e uma validação de build que reprova qualquer perfil de Volume com o override ligado. *(Emenda de 2026-12-25, spike do ADR-016)* Corrigido: o risco real é um renderer com `SurfaceCacheGIRendererFeature` (o override sozinho é inerte); a validação de build reprova qualquer `UniversalRendererData` com essa feature, e a limpeza do Volume é só higiene.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| vfx-e-particulas.md | Critério 18 e Edge Cases: o bloom não pode levar a cor final para uma faixa reservada; teto de bloom em aberto | Tonemapping Neutral, bloom com limiar alto, V10 mede no quadro final; glifos depois do pós (ADR-006) |
| vfx-e-particulas.md | `teto_vfx` = 1,5 ms (F1, critério 11) | Fatia de 1,5 ms de transparentes e VFX no orçamento de GPU (§8) |
| vfx-e-particulas.md | Regra 12: escala, contorno e predefinição de cor dos glifos (TR-vfx-003) | Ordem dos passes no `AfterRenderingPostProcessing` (§7): o glifo continua sem pós, inclusive sem o brilho de acessibilidade |
| art-bible.md (não é GDD) | 2.2: estados de luz, SSAO baixa, regra contra iluminação dupla; 2.3: piso de 3:1, névoa que recua, recorte; 4.4: grading por Volume e sobrevivência do âmbar e dos sinais; 8.B: VRAM, draw calls, shader Lit | §§ 2, 4, 5, 6, 7, 8 e 10 |
| accessibility-requirements.md (não é GDD) | Brilho/gama sem tirar os sinais e a UI das faixas; limite de flashes; movimento reduzido sem desfoque de movimento | Volume de brilho abaixo dos passes protegidos (§5, §7); desfoque de movimento desligado (§5) |
| camera (ADR-005) | FOV 45–75° | Câmera única; o FOV não muda o pipeline; a F4 do GDD 10 compensa o glifo |

## Performance Implications
- **CPU**: thread principal dentro dos 8,0 ms da `architecture.md`, com a divisão do §8 (provisória). GPU Resident Drawer e SRP Batcher reduzem o custo de submissão; a armadura modular é o maior risco.
- **GPU**: 16,6 ms no Alto a 1080p, divididos no §8; 4,1 ms de reserva. O Médio e o Baixo dão margem para GPUs abaixo da RTX 4050 Laptop.
- **Memória**: sem lightmaps; APV com teto provisório de 256 MB por cena; render targets de 1080p em HDR de 32 bits; Static Batching desligado (sem malhas duplicadas). Tudo dentro de VRAM ≤ ~4,5 GB.
- **Load Time**: dados do APV carregados com a cena; cenários extras aumentam o tamanho da cena (medir na V3).
- **Network**: não se aplica.

## Migration Plan
No projeto `realm-of-steel-and-sorcery/`, no primeiro sprint de arte, antes do primeiro trim sheet:
1. Remover o nível de qualidade `Mobile`, `Mobile_RPAsset` e `Mobile_Renderer`. Criar `PC_Alto_RPAsset`, `PC_Medio_RPAsset` e `PC_Baixo_RPAsset` a partir do `PC_RPAsset`, com os valores do §9; renderer com SSAO (Alto, Médio) e sem SSAO (Baixo).
2. Trocar o `DefaultVolumeProfile` do template por um perfil base limpo: tirar os componentes de teste (`CopyPasteTestComponent*`, `TestVolume`, `TestAnimationCurveVolumeComponent`, `OasisFogVolumeComponent`, `OutlineVolumeComponent`), o `SurfaceCacheGIVolumeOverride` e os efeitos desligados pelo §5. *(Emenda de 2026-12-25, spike do ADR-016)* Tirar o override é limpeza; a garantia é a verificação de build do passo 6. No mesmo perfil, gravar o `ScreenSpaceAmbientOcclusionVolumeOverride` com o modo escolhido e os valores do §4 (a SSAO não lê a Renderer Feature).
3. Grading em HDR, tonemapping Neutral, `m_LightProbeSystem` para Probe Volumes, cenários do APV habilitados, GPU Resident Drawer ligado, Static Batching desligado.
   - *(Emenda de 2026-12-25, spike do ADR-016)* **"BatchRendererGroup Variants = Keep All"** nas Graphics Settings, como passo explícito: sem isso o GPU Resident Drawer se desliga e o build fica sem as variantes DOTS. No 6.7 a opção é **somente leitura** pela API pública (`EditorGraphicsSettings.batchRendererGroupShaderStrippingMode`); grava-se no `ProjectSettings/GraphicsSettings.asset` (`m_BrgStripping`), pelo Editor ou por `SerializedObject`.
   - *(Emenda de 2026-12-25, spike do ADR-016)* O `.asmdef` de quem configura o GPU Resident Drawer por código (Editor ou runtime) referencia `Unity.RenderPipelines.GPUDriven.Runtime`, onde fica `GPUResidentDrawerMode` (nota registrada no ADR-007).
4. Criar as camadas de renderização `Engaged`, `ProtectedEmissive` e `ReturnShrine` e as três Renderer Features (§7, §6).
5. Configurar a câmera do jogo com SMAA.
6. *(Revisão TD de 2026-12-25)* As verificações bloqueantes já rodaram no spike antes da aceitação. *(Emenda de 2026-12-25, spike do ADR-016)* A validação de build da V4 reprova qualquer `UniversalRendererData` com `SurfaceCacheGIRendererFeature`, não o override do Volume. Toda captura de cor (V9 aqui, V10 e a captura de morte depois) só vale depois de ≥ 3 s (≈ 180 quadros) de player, por causa da rampa de brilho inicial. Aqui, repetir V1, V4, V8 e V9 no projeto real (assets reais, espaço Linear) como confirmação, criar a validação de build da V4 e registrar a evidência. Se alguma falhar no projeto real e não tiver falhado no spike, a migração para e o ADR volta para revisão.

## Validation Criteria
Cada item diz o que testar e como. Os que dependem de comportamento do 6.7 fora da referência local estão marcados **unverified**.

*(Revisão TD de 2026-12-25, TD-8)* **Dois grupos.** O critério da divisão: bloqueia a aceitação o que (a) testa uma suposição de engine da qual a forma da decisão depende e (b) dá para medir num projeto de spike com URP 17.7, sem o Nível 0. O resto vira critério de validação depois da aceitação, com gatilho de revisão escrito. A V13 estava na lista de bloqueio, mas mede o pior caso do Nível 0, que só existe depois de este ADR ser aceito: o bloqueio era circular.

**Bloqueiam a aceitação (spike, antes do aceite):** V1, V2s, V4, V6, V8, V9, V12. O spike precisa estar em espaço de cor **Linear** (o spike de 2026-12-25 rodou em Gamma); uma medição de cor feita em Gamma não conta para a V9.

**Validação depois da aceitação, com gatilho de revisão:**

| Item | Quando | Se falhar |
|---|---|---|
| V2 completa (APV na arena real do Nível 0, vazamento de luz) | Protótipo visual do Nível 0 | Ajustes do APV (validade, dilatação, volumes de ajuste); se o vazamento não sair, revisão do §2 com a Alternativa 3 como plano B |
| V3 (cenários do APV e mistura) | Antes do épico da libertação (VS) | Revisão do §2: a libertação passa a usar só pesos de Volume e luz direta, e o ADR registra a troca |
| V5 (método e custo da SSAO) | Nível 0 | Só ajuste de valores no §4; revisão do ADR só se a SSAO não couber em 0,8 ms em metade da resolução |
| V7 (upscaler e resolução do passe pós-pós) | Antes de liberar o perfil Baixo | O Baixo fica com escala 1,0 até haver solução; revisão do §9 |
| V10 (faixas no quadro final com bloom e grading) | Primeiro perfil de região calibrado | Buffer de 64 bits ou teto de bloom (§1, §5); se nenhum dos dois resolver, revisão do §5 |
| V11 (custo e contraste da névoa) | Nível 0 | Ajuste do `RealmFog`; revisão do §6 se passar de 0,6 ms |
| V13 (orçamentos no pior caso do Nível 0) | Fim do protótipo visual do Nível 0, **antes** de a arte de nível seguinte começar | Primeiro as alavancas da art bible 8.C-1 e do ADR-012. Se depois delas a GPU passar de 16,6 ms no Alto, a CPU de renderização de 8,0 ms ou a VRAM de 4,5 GB, **este ADR volta a Proposed para revisão** do §8 e do §9 (e do §10 se o GPU Resident Drawer for a causa). Os valores medidos substituem os provisórios aqui e na `architecture.md` de qualquer forma |
| V14 (Static Batching e culling da GPU) | Nível 0 | Revisão do §10 se o Static Batching ou o culling da GPU ganharem mais de 1 ms de CPU sem estourar a VRAM |
| V15 (troca de perfil em jogo) | Épico das Configurações (VS) | Troca de perfil só no menu, com recarga de cena; registro no ADR |

- **V1** *(unverified)* GPU Resident Drawer ativo com URP Lit e Shader Graph em Forward+ no 6000.7.1f1. Teste: cena com 500 props repetidos; o Frame Debugger e o painel de renderização mostram desenho instanciado pelo BatchRendererGroup, e os batches caem em relação ao GPU Resident Drawer desligado. Conferir se as variantes de BatchRendererGroup precisam ficar mantidas nas configurações de gráficos para o build.
- **V2s** *(Revisão TD de 2026-12-25; bloqueia)* Versão de spike da V2: numa cena de teste (caixa fechada com uma abertura, chão, duas paredes de espessuras diferentes, uma luz *Mixed* e uma *Baked*), o bake de APV conclui no 6000.7.1f1, uma cápsula com URP Lit e um `SkinnedMeshRenderer` recebem a luz indireta, e tempo de bake e tamanho em disco ficam registrados. Reprovação reabre a escolha de GI (Alternativas 2 e 3).
- **V2** *(unverified; depois do aceite)* Bake de APV no 6.7 na arena do Nível 0: personagens e cenário recebem luz indireta; tempo de bake, tamanho em disco e memória registrados; custo de GPU do APV por pixel a 1080p.
- **V3** *(unverified)* Cenários de luz do APV e mistura em tempo de jogo (VS): dois cenários na mesma cena, mistura de 0 a 1 em 4 s sem salto, com custo de CPU e GPU e memória dos dois cenários ≤ 256 MB.
- **V4** *(unverified)* Surface Cache GI desligado: o Frame Debugger não mostra passes de Surface Cache em nenhum perfil, e a validação de build reprova Volume com o override ligado. *(Emenda de 2026-12-25, spike do ADR-016)* Critério de build corrigido: o validador e o stripper do URP 17.7 olham a **Renderer Feature**, não o Volume; a verificação de build própria reprova qualquer `UniversalRendererData` com `SurfaceCacheGIRendererFeature`. A ausência de passes de Surface Cache passou no spike.
- **V5** *(unverified)* Método padrão da SSAO no 6.7 (GTAO segundo o resumo) e custo em resolução cheia e metade; teste de iluminação dupla da art bible 2.2 nos valores iniciais. *(Emenda de 2026-12-25, spike do ADR-016)* O método e os valores são lidos do `ScreenSpaceAmbientOcclusionVolumeOverride`, não da Renderer Feature; a V5 compara SSAO e GTAO e grava a escolha no Volume.
- **V6** *(unverified)* Ordem real, no URP 17.7, entre o SMAA, o passe final de pós e o evento `AfterRenderingPostProcessing`. Teste: glifo de borda dura sobre parede; ver no Frame Debugger se o `ProtectedEmissivePass` e o `SignalRenderer` rodam antes ou depois do SMAA, e se a cor do glifo continua a validada.
- **V7** *(unverified)* Upscalers disponíveis no 6.7 (o asset mostra `m_UpscalerPriority` só com `unity.auto`, "Auto (Bilinear or Nearest-Neighbor)"); com escala 0,77, em que resolução roda o `AfterRenderingPostProcessing` e se o glifo mantém o tamanho mínimo da F4 do GDD 10 na resolução final.
- **V8** *(unverified)* No `AfterRenderingPostProcessing` em Render Graph, a profundidade da câmera pode ser usada como attachment com `ZTest LEqual` (o spike só usou a cor). Teste: fonte âmbar atrás de uma parede não aparece; na frente, aparece com a cor validada. *(Revisão TD de 2026-12-25)* Conferir também: sem z-fighting entre o redesenho e a própria superfície iluminada (o redesenho usa outro shader, e a profundidade precisa bater); só a máscara emissiva é repintada; com o GPU Resident Drawer ligado, o objeto estático é desenhado pelo passe com o shader de substituição (variante `DOTS_INSTANCING_ON`); a troca do filtro para `ReturnShrine` deixa as outras fontes dessaturarem.
- **V9** *(unverified)* No projeto Linear, as cores escritas pelo `SignalRenderer` e pelo `ProtectedEmissivePass` saem na captura dentro das faixas da art bible 4.2 (no spike, em Gamma, o vermelho 1,0 saiu como 0,43).
- **V10** Tonemapping Neutral, grading em HDR e bloom: o flash vermelho no corpo do inimigo e o âmbar iluminado ficam nas faixas reservadas no quadro final, em cada perfil de região (GDD 10, critério 18). Se não ficarem, buffer de 64 bits ou teto de bloom.
- **V11** `RealmFogPass` ≤ 0,3 ms de GPU a 1080p; o recuo em 25 m mantém o 3:1 da art bible 2.3 no teste em escala de cinza.
- **V12** *(unverified; bloqueia desde a Revisão TD de 2026-12-25)* ~~Trocar `renderingLayerMask` de um `SkinnedMeshRenderer` mantém o renderizador no SRP Batcher e no GPU Resident Drawer~~ (o texto supunha o `SkinnedMeshRenderer` no GPU Resident Drawer, que na documentação do 6.0 não o cobre; TD-7). Teste corrigido: trocar `renderingLayerMask` de um `SkinnedMeshRenderer` em tempo de jogo o mantém compatível com o SRP Batcher (Frame Debugger), e uma lista de renderizadores filtrada por camada de renderização no Render Graph desenha só ele com o shader de recorte; um `MaterialPropertyBlock` o tira do SRP Batcher (confirma a regra 6). Reprovação muda o mecanismo do §7 (recorte por variante de material) e a regra 6.
- **V13** Orçamentos do §8 no pior caso do Nível 0, no Alto, a 1080p, na RTX 4050 Laptop: GPU ≤ 16,6 ms, CPU de renderização na thread principal ≤ 8,0 ms, thread de renderização ≤ 12 ms, Batches ≤ 3000, SetPass ≤ 300, VRAM ≤ 4,5 GB. Os valores medidos substituem os provisórios neste ADR e na `architecture.md`. *(Revisão TD de 2026-12-25: depois do aceite; gatilho de revisão na tabela acima.)*
- **V14** Static Batching ligado × desligado com o GPU Resident Drawer, e culling da GPU ligado × desligado: medir CPU, GPU e memória. Confirma ou revê o §10.
- **V15** Troca de perfil em tempo de jogo (VS, Configurações): `QualitySettings.SetQualityLevel` com URP Assets diferentes troca sombras, SSAO e escala sem recarregar a cena; os invariantes continuam ativos nos três.

*(Emenda de 2026-12-25, spike do ADR-016)* **Captura de cor.** Toda captura usada para medir cor (V9, V10, captura de morte, teste de cinza e de daltonismo) espera **≥ 3 s (≈ 180 quadros)** depois do primeiro quadro do player: nesse intervalo há uma rampa de brilho que escurece o quadro inteiro (no spike, o âmbar saiu V59 na rodada capturada cedo e V81,6 depois da rampa).

Critérios de sucesso da decisão: Nível 0 a 60 fps no Alto na RTX 4050 Laptop; capturas de combate passam no teste de cinza (2.3) e no de daltonismo (4.7) nos três perfis; a captura de morte mostra o único ponto âmbar dentro da faixa.

## Related
- ADR-006 (apresentação, VFX e áudio): `SignalRenderer` em `AfterRenderingPostProcessing`; este ADR fixa a ordem com o `ProtectedEmissivePass`. Emenda na aceitação.
- ADR-010 (física): o flag `Static` passa a significar só *Contribute GI*. Emenda na aceitação.
- ADR-003 (bootstrap): aplica o perfil de qualidade no boot.
- ADR-005 (câmera): câmera única, FOV.
- ADR-007 (estrutura de código): Renderer Features no assembly de Presentation; `RenderLayers` em `Realm.Shared`.
- ADR-012 (equipamento, pendente): usa a métrica de batches do §8.
- ADR-013 (UI de runtime; ~~pendente~~ Accepted em 2026-12-25 — *Emenda de 2026-12-25, aceite do ADR-013*): HUD composto depois do quadro final, em painéis `ScreenSpaceOverlay` depois do `ProtectedEmissivePass` e do `SignalRenderer`, fora do pós; os 0,4 ms do §8 são a fatia de GPU do HUD, e os 0,5 ms do GDD 50 são CPU (ADR-013 §10, TD-5). As verificações 1 e 8 do ADR-013 com escala de render < 1 e upscaler rodam junto com a V7 deste ADR.
- Futuro ADR do sistema 11 dinâmico: reabre o Surface Cache GI.
- `design/art/art-bible.md` §§ 2.2, 2.3, 4.2, 4.4, 4.7, 8.B; `design/accessibility-requirements.md`; `design/gdd/vfx-e-particulas.md`; `production/gate-checks/2026-12-25-technical-setup-to-pre-production.md` (concern 3, recomendação 4).

## Revisão interna (não independente)

Feita pelo autor, nos dois papéis, porque nenhum agente revisor foi chamado nesta execução. As notas já estão aplicadas no texto.

**Papel unity-specialist (validação de API e de engine):**
- U1: o GPU Resident Drawer exige Forward+ e pode depender de manter as variantes de BatchRendererGroup no build. Aplicado no §1 e na V1.
- U2: `MaterialPropertyBlock` tira o renderizador do SRP Batcher. Aplicado como proibição (§10, regra 6) e conferido pela V12. O recorte passou a usar camada de renderização.
- U3: o SMAA é configuração da câmera, não do URP Asset. Aplicado no §9 e no Migration Plan.
- U4: buffer HDR de 32 bits pode deslocar o matiz de emissivos saturados no bloom. Aplicado em Risks e na V10.
- U5: o APV vaza em paredes finas. Aplicado em Risks.
- U6: o `DefaultVolumeProfile` do template traz componentes de teste e o Surface Cache GI ligado. Aplicado no Migration Plan e na V4.
- U7: renderer criado por script sem `postProcessData` (achado do spike). Aplicado no §1 e na regra 2.
- Nenhuma API depreciada. Nenhum bloqueio encontrado; todas as dúvidas sobre o comportamento do 6.7 viraram itens unverified.

**Papel technical-director (TD-ADR, coerência com a arquitetura):**
- T1: separar CPU da thread principal (os 8,0 ms da `architecture.md`) do orçamento de GPU, que a arquitetura não tinha. Aplicado no §8.
- T2: o perfil de qualidade não pode mudar a legibilidade. Aplicado como invariantes (§9, regra 11).
- T3: a recusa do Surface Cache GI precisa de gatilho de retorno. Aplicado: ADR do sistema 11 dinâmico, depois do spike de GI.
- T4: o banimento do Static Batching contradiz o texto do ADR-010 §1. Aplicado como emenda declarada, na aceitação.
- T5: a dessaturação de morte apagaria o âmbar. Aplicado com o `ProtectedEmissivePass` (§7), e a compensação foi recusada (Alternativa 7).
- T6: o perfil Baixo depende de upscaler e de uma ordem de passes não verificados. Aplicado: o Baixo só é liberado depois da V6 e da V7.
- T7: a simulação não pode tocar em Volume nem em luz. Aplicado no §5 e na regra 7 (princípio 2 da arquitetura).
- Veredito no papel: CONCERNS, todos tratados no texto; nenhum REJECT. **Não substitui a revisão independente.**

## Revisão TD independente (2026-12-25)

*(Revisão TD de 2026-12-25)* Gate TD-ADR, feita pelo technical-director como agente próprio, **independente** do autor. Conferido contra `architecture.md` v1.4 (orçamento de quadro consolidado), ADR-006 §3 e Performance Implications, ADR-010 §1, art bible §§ 2.1–2.3, 4.2–4.4, 4.6, 8.B, 8.C, `design/accessibility-requirements.md` (brilho/gama, limite de flashes, reduzir flashes, movimento reduzido) e `docs/engine-reference/unity/` (VERSION.md, § 6.6 → 6.7 de breaking-changes, deprecated-apis e current-best-practices).

**Veredito: CONCERNS.** O problema está bem formulado, as alternativas foram pesadas de verdade, o motor está carimbado e os riscos pós-corte estão marcados. A forma da decisão (Forward+, APV, pós por Volume, passes protegidos depois do pós) é sólida e coerente com os ADRs 003, 005, 006, 007 e 010 e com a `architecture.md`, cuja fatia "Render 8,0 ms" é de fato CPU da thread principal (a soma da tabela fecha em 16,6 ms só assim). As notas abaixo já estão aplicadas no texto, marcadas "(Revisão TD de 2026-12-25)".

- **TD-1** (art bible 2.2) O §5 permitia profundidade de campo em menus; a art bible pede menus sem pós de cena. Corrigido.
- **TD-2** (acessibilidade, "Reduzir flashes") Nada no pipeline baixava o bloom dos sinais. Entrou o Volume 7 e `PostFxLayer.ReducedFlashes`.
- **TD-3** (art bible 2.2, morte) O `ProtectedEmissivePass` deixava toda fonte âmbar sobreviver à morte; a art bible pede um único ponto quente, o santuário de retorno. Entrou a camada `ReturnShrine` e a troca de filtro pelo `PostFxDirector`.
- **TD-4** (art bible 4.2, chefe) A queda da arena âmbar para ≤ 40% não tinha mecanismo compatível com a proibição de MPB. Fixado: propriedade global de shader ou material compartilhado.
- **TD-5** (engine) Os shaders de substituição dos passes desenham objetos do GPU Resident Drawer e precisam da variante de instanciamento do BatchRendererGroup; o redesenho precisa se limitar à máscara emissiva e não pode brigar em profundidade com a superfície. Entrou no §7 e na V8. O passe ignora fumaça e névoa: registrado como consequência.
- **TD-6** (honestidade das garantias) O texto prometia faixas garantidas para todos os sinais com qualquer brilho; a garantia por construção vale só para glifos e âmbar protegido. O flash no corpo e o recorte são medidos (V10). Corrigido em Requirements e Negative.
- **TD-7** (suposição de engine errada) A V12 supunha `SkinnedMeshRenderer` no GPU Resident Drawer; na documentação do 6.0 ele cobre só `MeshRenderer` (6.7 não verificado). Corrigida a V12, e o §8 avisa que a armadura modular não ganha com o GPU Resident Drawer.
- **TD-8** (bloqueio circular) A V13 mede o pior caso do Nível 0, que depende deste ADR. Saiu do bloqueio e virou critério depois do aceite, com gatilho de volta a Proposed. A V2 foi dividida (V2s no spike, V2 completa no Nível 0). A V12 entrou no bloqueio porque decide o mecanismo do §7 e é barata no spike. O spike precisa estar em Linear para a V9 valer.
- **TD-9** (Migration Plan) O passo 6 rodava as verificações bloqueantes depois da migração, que acontece depois do aceite. Agora elas rodam no spike antes do aceite, e a migração só repete V1, V4, V8 e V9 no projeto real como confirmação.

**Verificações que bloqueiam a aceitação:** V1, V2s, V4, V6, V8, V9, V12, todas no spike com URP 17.7 em espaço Linear, com evidência em `production/qa/evidence/`.

**O que ainda impede o aceite:** (1) as sete verificações acima, com evidência; (2) a revisão do unity-specialist continua só interna (recomendável, não exigida por este gate); (3) a confirmação explícita de Victor, já que só o technical-director move o status para Accepted e só com essa confirmação. As emendas ao ADR-006 §3, ao ADR-010 §1, à `architecture.md` e ao `project.yaml` continuam valendo só na aceitação.
