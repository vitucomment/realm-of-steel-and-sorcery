# Animação híbrida de Realm of Steel and Sorcery

## Como produzir um clipe

1. Leia o conceito e procure ações reutilizáveis. Defina intenção, duração, equipamento, alvo, câmera, escala, FPS, contato e se o movimento da raiz pertence ao clipe ou ao jogo.
2. Registre hierarquia, eixos locais, pose de repouso, alcance e limites das articulações. Trabalhe em cópia versionada. Preserve o rig original.
3. Escolha técnicas por trecho. Poses manuais para silhueta, antecipação e impacto. Kimodo para base humana quando disponível. IK para contatos e física para inércia. Para criaturas, planeje a cadeia de apoio própria. Vídeo é opcional. Pesquise referências quando úteis, sem exigir gravações. Só extraia movimentos de material autorizado. Registre origem e licença.
4. Faça primeiro guarda, preparação, contato, continuidade e recuperação. Confira o arco da arma e o centro de massa antes de interpolar. Transfira a animação ao rig alvo, refine curvas e grave os ajustes nos quadros do clipe.
5. Gere prévias frontal e lateral. Meça deriva dos apoios, distância das mãos ao cabo, alcance e continuidade. Registre quadros problemáticos, corrija e repita. Separe o resultado por teste em aprovado, revisar, bloqueado ou não observado. Guarde evidências e identifique autor e revisor.
6. Exporte FBX, teste reimportação e valide Avatar, escala, raiz e transições na Unity. Marque janelas de dano e cancelamento conforme os dados de combate. Registre o que só o jogador pode julgar. Catalogue versão, parâmetros, fonte e pendências. Primeiro teste de gameplay previsto no GDD é um combo fraco/forte.

## Pesquisa local

Clones isolados em `.animation-lab`, fora do versionamento. Nenhum código desses projetos foi incorporado ao jogo.

| Fonte e revisão | Técnica a aproveitar | Limite |
|---|---|---|
| [Kimodo](https://github.com/nv-tlabs/kimodo/tree/e1c219c) | Texto, trajetórias e poses para SOMA, exportação BVH | Código Apache 2.0. Pesos SOMA-RP v1.2 sob NVIDIA Open Model. Conferir termos dos modelos auxiliares separadamente. |
| [Blender Agent](https://github.com/hotspoons/blender-agent/tree/2ad2691) | Diagnóstico do rig antes e depois da execução em auto_rig.py | GPL-3.0-or-later. Manter separado e usar nosso controle do Blender. |
| [Animato](https://github.com/otdnnc/Animato/tree/a73bc4e) | Descrever ossos e eixos ao planejar poses | README declara MIT, licença encontrada no frontend. Evitar sobrescrita do upload e execução de código sem revisão. |
| [Procedural Animation Skill](https://github.com/remi-kailli/blender-procedural-animation-skill/tree/0b13fe9) | Revisão por evidências com escopo explícito | MIT para código e habilidades, exclui ativos gráficos e marca. Adaptação de filmes para clipes interativos requer teste na engine. |

## Ensaio reproduzível sem IA

Na raiz do projeto, execute em PowerShell. O gerador substitui somente as saídas de teste Strike em .animation-lab. Preserve edições manuais sob outro nome.

~~~powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 -P tools/animation/strike.py
~~~

No projeto Unity temporário, copie Strike.fbx para Assets e tools/animation/Check.cs para Assets/Editor. Rode o editor com -batchmode -nographics -quit -projectPath CAMINHO_ABSOLUTO -executeMethod Check.Run -logFile CAMINHO_DO_LOG. Confira STRIKE PASS no log e código de saída 0.

Resultado em Blender 5.3.1 e Unity 6000.7.1f1 no projeto .animation-lab/Pilot2, log .animation-lab/pilot2.log. O teste Generic amostrou 49 poses a 30 fps em 1,6 s. Deslocamento máximo da origem da espada em relação ao início de 0,900 m, deriva do pé monitorado de 0 m e retorno da origem da espada com erro inferior a 0,001 mm. Manequim de peças rígidas com pés fixos. O teste cobre transporte de curvas e escala aproximada. Faltam rig Humanoid, skinning, combo, avaliação visual e teste em jogo.

## Combo Humanoid sem vídeo

Para verificar o ambiente ou alterações no manequim, execute `.\tools\animation\Test-Combo.ps1` no PowerShell da raiz. Use Blender 5.3, Unity 6000.7.1f1 e Python 3.12. O ensaio substitui os arquivos gerados de mesmo nome em `.animation-lab/combo` e os arquivos do teste em `.animation-lab/Pilot2`. Guarde ajustes manuais em cópias separadas.

- `combo.py` cria uma malha com pesos rígidos por peça e esqueleto em T. Interpola poses autorais e usa curvas de aceleração antes dos contatos e desaceleração depois deles. O clipe é estacionário para isolar a transferência de movimento.
- `ComboCheck.cs` importa o FBX como Humanoid, inclui Chest se necessário e amostra os 73 quadros com Playables. Confere Avatar, duração, movimento da mão em ambos os golpes, deriva dos dois pés e retorno à guarda. Em modo sem câmera use AlwaysAnimate. Confira o log de importação.
- `review.py` compara em metros a ponta da espada de 86 cm no Blender e na Unity, convertendo os eixos. Gera `review.html` com vistas frontal e lateral das articulações da Unity. Os botões vão aos quadros 13 e 51. Ajuste também o visualizador e os testes ao mudar duração, arma ou contatos.
- Critérios provisórios para este manequim em particular — 2,4 s a 30 fps, mão a mais de 15 cm da guarda nos contatos, deriva dos pés abaixo de 3 cm, retorno da mão abaixo de 1,5 cm e desvio da ponta abaixo de 4 cm. Não extrapolar esses limites para outros clipes.
- Em 2026-12-22 a execução passou. Maior diferença da ponta de 2,71 cm no quadro 21. Mão a 31,6 e 34,0 cm da guarda. Deriva dos pés inferior a 0,01 mm e retorno da mão à origem. A prévia é esquemática. Os pés foram mantidos fixos por construção. O teste não mede impacto real, colisões ou resposta ao controle.
- Próxima revisão em gameplay — testar transferência de peso com passo e root motion, alvo, janelas de dano e cancelamento e hit-stop. Os quadros planejados ainda não são eventos de dano.

## Combo com passo e root motion

Variante do combo acima com transferência de peso. Execute `.\tools\animation\Test-Step.ps1` no PowerShell da raiz, com o Pilot2 fechado no editor. O ensaio substitui as saídas de mesmo nome em `.animation-lab/step` e `Pilot2/Assets/Step.fbx`. O combo estacionário fica intacto como referência.

- `step.py` reaproveita o manequim e as poses de braço. O golpe fraco traz um passo curto com o pé direito e o forte, um avanço com o pé esquerdo recolhendo depois. O personagem termina em guarda 60 cm à frente. O quadril é animado à parte. Cada pé segue um alvo de IK com polo de joelho (−90°) e fica plano por Copy Rotation. O IK é assado em rotações antes do FBX. O próprio script recusa alvo fora de alcance (> 5 mm), joelho dobrando para trás e joelho abrindo mais de 6 cm. Os botões de ajuste ficam no topo do arquivo: poses, trajetória do quadril, chaves dos pés, altura do passo.
- As janelas de contato saem das chaves dos pés (valores iguais em seguida = pé plantado) e vão para `motion.json`.
- `StepCheck.cs` importa como Humanoid com Root Transform Position XZ **não** assada e baseada no centro de massa. Altura e rotação continuam assadas. Ele avança o PlayableGraph com deltas reais de 1/30 s para o Animator acumular o root motion e grava `Pilot2/step-samples.json` com as articulações e a raiz do GameObject.
- `step_review.py` julga tudo em espaço de mundo:
  - deriva de cada pé só dentro das janelas de contato (< 1 cm);
  - deslocamento da raiz igual ao do quadril no Blender (< 3 cm, e pelo menos 50 cm para a frente);
  - quadril, pés e ponta iguais ao Blender quadro a quadro, depois de remover o deslocamento inicial (< 4 cm);
  - mão a mais de 15 cm da guarda nos contatos e de volta à guarda (< 2 cm) relativa ao quadril.
  
  Gera `review.html` a partir de `step_preview.html`, com chão em réguas de 25 cm, pegadas plantadas e no ar, a raiz do GameObject e a opção de câmera que segue.
- Em 2026-12-22 a execução passou. Raiz avançou 0,600 m contra 0,600 m do quadril no Blender. Deriva dos pés plantados de 0,03 mm. Quadril e pés iguais ao Blender (< 0,01 mm). Ponta com desvio máximo de 2,71 cm no quadro 21, o mesmo resíduo do combo estacionário. Mão a 31,6 e 33,7 cm da guarda. Victor aprovou como boa para protótipo.
- Ainda não validado: peso visual em gameplay (julgamento do Victor), arma de duas mãos, colisão e alvo, janelas de dano, cancelamento, hit-stop e personagem com malha deformável real.

## Montante de duas mãos

Execute `.\tools\animation\Test-Step.ps1 -Clip TwoHand -Tip 1.15`. Sem parâmetros, o mesmo script roda o combo de uma mão com passo. As saídas vão para `.animation-lab/twohand`.

- `twohand.py` reaproveita os pés e o quadril aprovados do `step.py`. O golpe fraco é um corte diagonal com a lâmina armada sobre o ombro direito. O forte é uma varrida horizontal da direita para a esquerda. A **arma é a fonte da animação**: o script define o ponto de pegada da mão da frente e a direção da lâmina. Os dois braços alcançam o cabo por IK, e as mãos copiam a orientação da arma. A mão da frente fica logo abaixo da guarda e a de trás perto do pomo, com 19 cm entre os centros (eram 12 cm no começo, e as mãos se encostavam; Victor apontou). Os pulsos ficam a 5,5 cm do eixo, voltados para o peito. A prévia desenha cabo, guarda, pomo e mãos fechando no cabo. Tudo é assado antes do FBX.
- Dois pontos que aprendi no caminho:
  - o cotovelo precisa de 3 cm de dobra no repouso, porque o IK do Blender não dobra uma cadeia perfeitamente reta;
  - os braços são espelhados, então o polo do cotovelo é 180° no direito e 0° no esquerdo.
- O script recusa:
  - alvo fora de alcance (> 5 mm);
  - cotovelo mais de 2 cm acima da linha ombro–pulso;
  - lâmina fora da direção definida;
  - joelho invertido ou abrindo mais de 6 cm.
- `StepCheck.cs` aceita `-clip` e `-tip` e imprime as mensagens do importador. `step_review.py twohand` também confere as duas mãos no cabo da Unity, com distância ao eixo e posição ao longo dele (< 2 cm), e compara as mãos com o Blender.
- Em 2026-12-22 a execução passou. A pegada se manteve na Unity com erro máximo de 0,07 mm. Mãos, pés, quadril e ponta ficaram iguais ao Blender (< 0,02 mm). Raiz avançou 0,600 m e os pés plantados derivaram 0,03 mm. A mão se afastou 16,9 e 19,6 cm da guarda, menos que na espada de uma mão porque a pegada dupla prende o tronco. O combo de uma mão continua passando depois da generalização.
- Avisos de importação: aparecem só na primeira importação de um FBX novo. Na reimportação com a configuração final, o importador não deixa nenhuma mensagem.
- Ainda não validado: peso visual (julgamento do Victor), colisão e alvo, janelas de dano, cancelamento, hit-stop e malha deformável real.
