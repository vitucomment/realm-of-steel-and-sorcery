# Kimodo no Windows

1. [Crie a conta](https://huggingface.co/join) ou [entre](https://huggingface.co/login). Confirme o e-mail.
2. Abra [Meta-Llama-3-8B-Instruct](https://huggingface.co/meta-llama/Meta-Llama-3-8B-Instruct), confira os dados que serão compartilhados com a Meta e solicite acesso se concordar. Aguarde a liberação nessa mesma conta. O modelo base e o Llama 3.1 são diferentes.
3. Na raiz do RPG, execute o primeiro comando abaixo. A versão instalada do cliente Hugging Face permite autenticar pelo navegador. Abra o endereço oficial exibido no terminal, confira conta, código e permissões e autorize se concordar. Não compartilhe o código ou link de autorização. O cliente guarda a sessão no perfil local. O segundo comando confirma a conta.
4. Se a interface solicitar uma chave em vez do navegador, use [Access Tokens](https://huggingface.co/settings/tokens) com leitura e acesso aos modelos públicos restritos já autorizados. Não conceda escrita. Cole apenas no campo protegido. [Permissões](https://huggingface.co/docs/hub/security-tokens).

~~~powershell
.\.animation-lab\venv\Scripts\hf.exe auth login
.\.animation-lab\venv\Scripts\hf.exe auth whoami
~~~

5. Teste local em uma pasta nova. O primeiro uso baixa vários GB. A autenticação por si só não comprova acesso ao Llama.

~~~powershell
$env:TEXT_ENCODER_MODE = 'local'
$env:TEXT_ENCODER_DEVICE = 'cpu'
$destino = New-Item -ItemType Directory -Path ".animation-lab/teste-$(Get-Date -Format yyyyMMdd-HHmmss)"
.\.animation-lab\venv\Scripts\kimodo_gen.exe "A person takes two steps forward and stops." --model Kimodo-SOMA-RP-v1.2 --duration 3 --bvh --output "$($destino.FullName)\passos"
~~~

Verifique os arquivos NPZ e BVH e os contatos dos pés no Blender. Erro 403 requer conferir acesso à versão exata e permissões da conta. Com 6 GB de VRAM, mantenha o codificador na CPU e monitore também a RAM. Não há garantia de velocidade.

## Downloads automáticos e fontes

- [Kimodo SOMA RP 1.2](https://huggingface.co/nvidia/Kimodo-SOMA-RP-v1.2) e [licença NVIDIA](https://www.nvidia.com/en-us/agreements/enterprise-software/nvidia-open-model-license/)
- [LLM2Vec MNTP](https://huggingface.co/McGill-NLP/LLM2Vec-Meta-Llama-3-8B-Instruct-mntp) e [adaptador supervisionado](https://huggingface.co/McGill-NLP/LLM2Vec-Meta-Llama-3-8B-Instruct-mntp-supervised)
- [Instalação](https://github.com/nv-tlabs/kimodo/blob/main/docs/source/getting_started/installation.md) e [primeiros testes](https://github.com/nv-tlabs/kimodo/blob/main/docs/source/getting_started/quick_start.md)


## Primeira geração real (2026-12-22)

- Conta do Victor autenticada pelo `hf auth login`. O `auth_check` deu OK para o Llama 3 8B Instruct, o Kimodo SOMA RP 1.2 e o LLM2Vec. O primeiro download tem uns 16 GB e levou cerca de 55 min a ~5 MB/s. Os pesos ficam no cache `~/.cache/huggingface/hub`.
- Comando do passo 5 acima, com o codificador na CPU. A difusão de 100 passos rodou em ~6 s na RTX 4050. Saída em `.animation-lab/teste-20261222-004920/`: `passos.npz`, `passos.bvh` (90 quadros, 30 fps, esqueleto SOMA de 77 juntas em centímetros, com raiz `Root`) e `passos.blend` importado.
- Verificação:
  - o quadril andou 2,70 m, com pico de 2,2 m/s, e parou no fim (0,02 m/s nos últimos 15 quadros). Para "dois passos" isso é longo, e o texto precisa especificar ritmo e distância;
  - o NPZ traz `foot_contacts` com 6 colunas: calcanhar, base dos dedos e ponta dos dedos de cada pé;
  - deriva dentro do contato: 0,5–0,6 cm no calcanhar, 0,8 cm na base dos dedos e 1,3 cm na ponta.
- Falta: retarget do SOMA para o manequim e o Humanoid da Unity, limpeza da deriva com IK nos contatos e teste com pedidos de combate.

## Do Kimodo para a Unity (2026-12-22)

`.\tools\animation\Test-Kimodo.ps1 -Bvh <geração>.bvh` (o `.npz` precisa estar ao lado e o Pilot2 fechado):

- `kimodo_to_fbx.py`:
  - importa o BVH em metros;
  - a pose zero do SOMA enfileira todos os ossos num eixo, então ele cria um esqueleto gêmeo com repouso em T (pé do 1º quadro, braços abertos), copia o movimento em espaço de mundo e assa;
  - exporta `Kimodo.fbx` (animação, com uma malha mínima ligada aos ossos) e `KimodoRest.fbx` (só a pose em T).
- `KimodoCheck.cs`:
  - cria o Avatar a partir do `KimodoRest.fbx`, com mapa explícito de ossos (no SOMA, "Leg" é a coxa e "Shin" é a canela);
  - o clipe usa **Copy From Other Avatar**;
  - toca o clipe no manequim Fencer com root motion e Foot IK (padrão da Unity; desligado, o pé escorrega 15 cm).
- `kimodo_review.py` usa os contatos de calcanhar do próprio Kimodo e a escala Humanoid real da Unity.
- Armadilhas encontradas:
  - criar o Avatar direto do FBX animado fazia a Unity usar uma pose animada como T, e os braços andavam abertos na horizontal;
  - um `.meta` antigo reimpõe o esqueleto anterior, por isso o script apaga os `.meta` gerados.
- Resultado:
  - braços e pernas corretos;
  - deslocamento de 2,73 m contra 2,76 m esperados;
  - pé direito com 0,5 cm de deriva;
  - pé esquerdo escorregava 3,3 cm em dois apoios do meio da passada (quadros 11–17 e 36–47), com a perna do manequim esticada no limite. A causa é a diferença de proporção no retarget, não o Kimodo (na origem: 0,1–0,6 cm).
- **Travamento de pé** (`FootLockJob` em `KimodoCheck.cs`, um `IAnimationJob` reaproveitável no jogo):
  - 1ª passada sem trava, para registrar onde cada pé pousa;
  - 2ª passada: durante cada janela de contato do calcanhar (`contacts.json`, vindo do NPZ), desloca o alvo de IK do pé até esse ponto, com rampa de 3 quadros na entrada e na saída, e resolve o IK;
  - resultado: pé esquerdo com 1,1 cm, pé direito com 0,0 cm, deslocamento de 2,73 m contra 2,76 m, aceleração do pé na mesma faixa do movimento livre (sem trancos) e correção máxima de 4,9 cm;
  - **KIMODO PASS**. Os ensaios Step e TwoHand continuam passando.
- Para levar ao jogo: os contatos precisam viajar com o clipe, como curva ou evento de animação, para o job ler em tempo real. Ainda não foi feito.
- Espada: o clipe é uma caminhada desarmada, e a espada do manequim, presa à mão relaxada, apontava para trás (Victor notou). A prévia do Kimodo não desenha a espada. Para andar armado: pedir ao Kimodo uma caminhada segurando a espada ou usar uma camada de parte superior com a guarda (máscara de avatar) sobre as pernas do Kimodo. Ainda não foi feito.
