# Pesquisa: animação a partir de vídeo (base do agente animador)

Pesquisa de 2026-12-21, pedida por Victor depois dos pareceres de viabilidade (diretor técnico: animação é o bloqueio principal). Fontes de qualidade mista: muitas páginas de fornecedor e comparativos de afiliado. Confirmar licença, preço e exportação antes de adotar.

## O problema

O combate "golpe com peso" (estilo BDO/Crimson Desert) precisa de muitas animações autorais: antecipação, contato e recuperação; root motion; janelas de cancelamento. O Meshy (animate, text-to-motion) entrega locomoção e ações genéricas, não golpes com peso. Não temos animador.

## Caminhos encontrados

### Abertos (rodam neste PC, RTX 4050)
| Projeto | O que faz | Licença | Nota |
|---|---|---|---|
| [MoCapAnything](https://github.com/phongdaot/MocapAnything) ([site](https://animotionlab.github.io/MoCapAnything/), [artigo CVPR 2026](https://openaccess.thecvf.com/content/CVPR2026/papers/Gong_MoCapAnything_Unified_3D_Motion_Capture_for_Arbitrary_Skeletons_from_Monocular_CVPR_2026_paper.pdf)) | Vídeo de uma câmera → rotações de junta para **qualquer esqueleto**, saída BVH | MIT | Melhor candidato: mira direto no nosso esqueleto. |
| [AIMoCap Video2Motion](https://github.com/animate-x/aimocap-video2motion) | Clipe curto → FBX pronto para animação; usa WHAM/GVHMR por baixo | conferir | Interface, não biblioteca. |
| [OpenCap Monocular](https://arxiv.org/pdf/2603.24733) ([site](https://www.opencap.ai/)) | Vídeo de celular → cinemática 3D | Apache 2.0 | Foco clínico/biomecânico, não exporta para jogo. |
| WHAM, GVHMR, FreeMoCap | Captura monocular clássica | não conferido | Licença e exportação a conferir nos repositórios. |

### Serviços (pagos ou com plano grátis)
- **Rokoko Vision** (Rokoko Create/Studio): captura por vídeo, integra com Unity e Blender. Versão 3.0 citada em julho de 2026 ([Rokoko](https://www.rokoko.com/insights/will-generative-ai-replace-motion-capture-in-2026)).
- **DeepMotion Animate 3D**: navegador, exporta FBX/BVH/GLB, **tem API** (bom para um agente automatizar) ([alternativas](https://wavespeed.ai/blog/3d-model-access/deepmotion-alternatives/), [comparativo](https://www.itechguides.com/compare/deepmotion-animate-3d-vs-rokoko-create/)).
- **Move.ai**: vídeo comum → esqueleto redirecionável.
- RADiCAL: tecnologia foi para a Autodesk; conferir se ainda existe.
- Panorama: [MCO, ferramentas de IA 2026](https://mocaponline.com/blogs/mocap-news/ai-game-animation-tools-2026), [Xsens, mocap para indie 2026](https://www.xsens.com/resources/best-motion-capture-solutions-for-indie-game-developers-in-2026).

### Redirecionamento na Unity
- Humanoid do Mecanim redireciona entre esqueletos humanoides; quanto mais parecidos os esqueletos, melhor ([Retarget Pro, avaliações](https://assetstore.unity.com/packages/tools/animation/retarget-pro-240061/reviews)).

## Cuidados

- **Direito autoral:** vídeo de terceiros (YouTube etc.) não pode virar animação do jogo sem licença. Fonte segura: **vídeos gravados por Victor** ou material licenciado.
- Captura por vídeo sai com ruído (pé deslizando, mão tremendo). Precisa de limpeza no Blender e de ajuste de timing para dar peso (antecipação e impacto exagerados à mão).
- Golpe com arma: o vídeo captura o corpo, não a arma. A arma é presa ao osso da mão e o arco do golpe é conferido à mão.

## Proposta de pipeline do agente animador (a testar no teste de animação de 1–2 semanas)

1. **Fonte:** Victor grava o movimento (celular, fundo limpo, corpo inteiro) ou usamos pacote licenciado.
2. **Captura:** MoCapAnything local (grátis), com DeepMotion via API como alternativa paga.
3. **Limpeza no Blender (via Blender MCP):** filtro de ruído, travar pés, cortar em clipes, exagerar antecipação e impacto, ajustar root motion.
4. **Exportar FBX → Unity:** importar como Humanoid, marcar eventos (hitbox, janela de cancelamento, invencibilidade, super armor, hit-stop) na ferramenta de dados de golpe.
5. **Validação:** Victor joga e diz se tem peso.

**Agente:** `technical-artist` especializado (ou agente novo "animation-pipeline") que executa os passos 2 a 4 e entrega os clipes com os eventos marcados. Instalar MoCapAnything exige Python/CUDA e confirmação de Victor.
