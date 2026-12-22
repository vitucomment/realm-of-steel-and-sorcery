# Análise 04 — Inimigos, IA e Chefes (Skyrim)

Frente: famílias de inimigos, escalonamento de nível, IA, encontros no mundo aberto, chefes e dragões.
Objetivo: extrair MECÂNICAS de gênero para "Realm of Steel and Sorcery". Nada do mundo ou do IP do Skyrim.

---

## 1. Como funciona

### 1.1 Famílias de inimigos
- **Humanoides**: bandidos, magos renegados, caçadores de recompensa, soldados de facção. Usam as mesmas regras do jogador (armas, magias, poções, arco). Dominam o início e o meio do jogo.
- **Bestas**: lobos, ursos, felinos, aranhas gigantes. IA simples: perseguir, atacar, às vezes fugir com pouca vida. Ótimas como "professores" de esquiva e posicionamento.
- **Mortos-vivos**: esqueletos, espectros, criaturas de tumba. Atmosfera de masmorra, resistências e fraquezas elementares (fogo/luz fortes, gelo/veneno fracos).
- **Criaturas grandes**: gigantes, mamutes, trolls, golens. Poucos golpes, muito dano, muita vida. Gigantes ficam em acampamentos e "lançam" o jogador para o alto.
- **Dragões**: o topo da cadeia. Voam, cospem, pousam, são encontro dinâmico (ver 1.6).

### 1.2 Escalonamento por nível (leveled lists)
- **Leveled lists** são tabelas de sorteio. Cada entrada tem um nível mínimo; ao gerar o inimigo, o jogo filtra pelo nível do jogador e sorteia (ex.: bandido novato, bandido com armadura média, chefe bandido).
- **Zonas** têm nível mínimo e, em alguns casos, teto. O inimigo é fixado quando a célula é gerada pela primeira vez e depois "reseta" em intervalos. Isso evita o escalonamento infinito do Oblivion, mas tem teto próprio: tudo converge para o mesmo equipamento no fim.
- **Escalonamento do dano e da vida** é indireto: o nível sobe a *tabela* (adversário melhor), não só números. Dificuldade global (slider) multiplica dano dado e recebido.
- Resultado: o mundo parece "justo" nos primeiros níveis, mas se achata depois do nível 30–40 (tudo é igualmente fraco ou igualmente esponja de dano).

### 1.3 IA: percepção e detecção
- **Visão**: cone de ~85–90° a distância longa, com teste de linha de visada (raycast) até pontos do corpo. Luz do ambiente e a posição do jogador modificam o valor de "visibilidade".
- **Audição**: ruído de armadura pesada, sprint, combate próximo. Esquivar-se de tocha ou magia luminosa piora a ocultação.
- **Detecção furtiva** é um *valor contínuo* (não binário): oculto → "procurando" → "alerta" → combate. Cada NPC tem um tempo de detecção que depende da distância, luz, movimento e skill de furtividade do jogador. O ícone do olho no HUD é a telegrafia disso.
- **Memória**: o NPC guarda a **última posição conhecida** do jogador, vai até lá, procura por alguns segundos e então volta ao posto (rotina). Esse trio "ver → investigar → desistir" cria o jogo de gato e rato.

### 1.4 IA: combate, fuga, aliados
- Um **pacote de IA** (AI package) por NPC define tarefas: patrulhar, dormir, sentar, comer, guardar, seguir. Combate é um pacote de prioridade mais alta.
- **Parâmetros de combate** por NPC: agressividade, confiança (decide fuga), moral, assistência a aliados e estilo (corpo a corpo, arqueiro, mago, "mago de proteção").
- **Fuga**: NPCs com vida baixa e confiança baixa correm, bebem poção ou pedem ajuda. Muitos voltam depois de curar.
- **Aliados e facções**: inimigos têm relações (aliado, neutro, inimigo). Combate "contagia" aliados em raio próximo, mas não todos: só quem tem *assistência*.
- **Grupo em combate**: não há coordenação real. Cada NPC escolhe alvo e se aproxima. Existe um mecanismo de "círculo de ataque" fraco: só alguns corpo a corpo atacam ao mesmo tempo, os outros rodeiam/esperam. Arqueiros e magos mantêm distância dentro de um raio preferido.
- **Reações a magia**: NPCs tentam fugir de chamas no chão, usam escudos de proteção, invocam criaturas e desarmam armadilhas apenas em scripts específicos.

### 1.5 Pathfinding e seus limites
- **NavMesh** pré-calculada (baked), com triângulos por célula e conexões entre células. Usa A* sobre a malha, com custos por área e *edges* especiais (portas, escadas, "teleport doors").
- **Limites conhecidos**: obstáculos dinâmicos mal respeitados (a malha não é refeita em runtime, só ajustada), criaturas grandes usam a mesma malha de humanoides (colam em paredes e travam), inimigos não atravessam penhascos que o jogador sobe de formas "emergentes" (cavalo saltando, magia de queda), e perdem o alvo se ele fica fora da malha (cume, telhado). Isso gera os clássicos exploits: subir num pedregulho e bombardear o inimigo.
- **Fallback**: quando não há caminho, o NPC fica parado, anda em círculos ou recua ao ponto inicial (reset), e não "desiste" de forma legível.

### 1.6 Encontros no mundo aberto
- **Encontros estáticos**: acampamento, ruína, covil. Posicionados à mão com patrulhas e rotinas. Sempre têm uma história ambiental (corpos, cartas, restos de fogueira).
- **Encontros aleatórios**: tabela por zona, com chance por hora de jogo e distância das cidades. Frequentemente combinam bestas + bandidos + dragão para quebrar monotonia.
- **Dragões como encontro dinâmico**: aparecem do céu a partir de um nível mínimo, em zonas abertas, com cooldown. Fases: voo circular (orbitar), investida/sopro, pouso para melee e cauda, ciclo com decolagem. Papel: *evento de punição e recompensa* que quebra a rotina de exploração e reforça a fantasia do herói (alma de dragão como progressão). Para nós: não copiar o dragão, copiar o **papel** de "evento dinâmico de escala maior que o jogador".

### 1.7 Chefes de masmorra
- Padrão: sala final com um humanoide ou morto-vivo "líder" (um *draugr overlord*, mago sênior, chefe de bandidos) com mais vida/dano e uma lista de encantamentos aleatórios. Sem fases, sem telegrafia específica, sem mecânica própria.
- Recompensa: baú com loot escalonado (leveled item list) mais uma peça de "tesouro nomeado".
- Efeito prático: o chefe é um inimigo normal com números maiores. A tensão vem da sala e da atmosfera, não do combate.

---

## 2. Por que funciona (intenção de design)

- **Mundo "vivo" barato**: pacotes de IA simples (patrulhar, dormir, comer) geram a ilusão de rotina com custo mínimo. O jogador *lê* o mundo antes de lutar.
- **Furtividade contínua** transforma "entrar na área" em decisão tática: o jogador escolhe quando o combate começa. Isso dá poder ao build de ladino e valor às ferramentas de oclusão (sombra, magia de invisibilidade).
- **Leveled lists** garantem que cada região tenha "algo para você" e preservam a sensação de liberdade de ordem (jogar qualquer masmorra em qualquer momento).
- **Famílias com vulnerabilidades** (morto-vivo vs. fogo) ensinam o sistema de magia e recompensam diversificar o equipamento.
- **Encontros dinâmicos** (dragões, bandidos de emboscada, caçadores) quebram o ritmo "andar → loot → andar" e geram histórias emergentes.
- **IA pouco ótima** é intencional: deixar o inimigo previsível e explorável faz o jogador se sentir poderoso (fantasia de poder, não de desafio), coerente com um RPG de sandbox.
- **Dragão como evento**: o jogador "ouve" antes de ver (rugido, sombra), há telegrafia clara (fase de investida, pouso) e o combate é desacoplado do terreno, funcionando em qualquer lugar do mapa.

---

## 3. Problemas conhecidos

- **Escalonamento achatado**: depois do nível ~30 todo inimigo vira "esponja" ou "papel"; a progressão do jogador perde significado. Mods populares: sistemas de escalonamento customizados, caps de zona e overhauls de dificuldade que reescrevem as leveled lists com tiers distintos de inimigo.
- **Chefes genéricos**: sem mecânica própria, sem fases, sem pontos fracos. Mods de "combate real" (reações a golpes, bloqueio ativo, hitboxes) e *boss overhauls* adicionam padrões de ataque, ataque em área e fases.
- **IA de grupo burra**: inimigos se amontoam, bloqueiam corredores ou ficam "dançando" ao redor. Mods de IA acrescentam flanqueio, retiradas táticas e cobertura.
- **Pathfinding frágil**: inimigos travam em quinas, não seguem ao subir terreno, perdem o jogador em telhados. Mods e patches não oficiais tapam buracos pontuais, mas o limite estrutural permanece (NavMesh estática).
- **Dragões repetitivos**: o ciclo voa/pousa/voa se repete, o sopro tem poucos padrões, o terreno vira obstáculo. Mods adicionam novos padrões (mergulho, fogo em área, dragões de tipos diferentes).
- **Furtividade overpowered**: valor de detecção generoso demais, "sneak attack x15" quebra qualquer chefe. Mods rebalanceiam e acrescentam consciência de grupo (alarme, guardas reagindo a corpos).
- **Telegrafia pobre em bestas e humanoides**: golpes iniciam sem aviso visível; mods acrescentam animações de preparação.
- **Níveis de inimigos "zonais" reiniciam**: matar tudo e depois voltar a uma masmorra reaparece o mesmo conteúdo. Sensação de vazio em "limpa total".

---

## 4. Lições para Realm of Steel and Sorcery

### 4.1 Comparação com outros jogos
| Jogo | O que faz bem | O que levar |
|---|---|---|
| Elden Ring / Souls | Telegrafia clara, fases com mudança de comportamento, chefes com identidade | Padrões de ataque legíveis; fase 2 muda regra do jogo |
| Monster Hunter | Partes do corpo com dano diferente, quebra de parte, derrubada, ecologia | **Partes quebráveis** e recompensa por parte; monstro reage a dano localizado |
| Shadow of the Colossus | O chefe É o cenário: escalar, achar ponto fraco, agarrar | **Escalada e pontos fracos como quebra-cabeça**, vulnerabilidade dependente de posição |
| Dragon's Dogma | Escalar monstros em combate, pontos fracos por parte, grupo de peões | Agarrar/escalar com stamina, golpe focado em ponto fraco, grande + pequenos juntos |
| Skyrim | Mundo vivo, furtividade contínua, escala de encontros | Leitura de rotinas, detecção gradual, encontros dinâmicos |

### 4.2 Manter
- **Detecção furtiva contínua** com telegrafia (ícone ou som), memória de última posição e rotinas simples.
- **Famílias com vulnerabilidades elementares** ligadas à magia por combinação de elementos (valoriza o sistema).
- **Encontros dinâmicos de escala grande** como evento de mundo (nosso "dragão" pode ser um colosso, uma besta ancestral ou um elemental).
- **IA que perde o alvo e desiste**: dá espaço ao jogador (fuga, reposicionamento).

### 4.3 Melhorar
- **Chefes com mecânica**: cada chefe grande tem 3–4 *partes* com vida/estado próprios, um **ponto fraco condicional** (só exposto se o jogador faz algo: congelar a perna, derrubar com fogo, acertar o olho com flecha após agarrar) e **fases** que mudam o padrão.
- **Escalonamento por zonas fixas com faixa estreita** (poucas regiões densas, como já aprovado): cada região tem tiers de inimigos definidos à mão; evita o achatamento. Complementar com *variantes* (elite, afixos elementares) em vez de escalar números globais.
- **Grupo com papéis**: "atacantes" (limite de 2–3 simultâneos), "flanqueadores", "à distância". Um token de ataque simples já cria combate legível.
- **Telegrafia**: todo ataque forte tem pose de preparação (0,4–0,8 s) e som/efeito. Facilita o aprendizado e ajuda o build de tanque.
- **Reação a combinações elementares**: inimigo molhado + raio = dano extra; inimigo em chamas foge para água. A IA *usa* o sistema (também justifica o uso do mundo).

### 4.4 Evitar
- Chefe "esponja" com loot aleatório e sem identidade.
- Escalonamento global que nivela tudo com o jogador.
- Dragão/colosso que depende de terreno aberto perfeito; testar em todos os cenários.
- IA de grupo que depende de física frágil ou de NavMesh dinâmica pesada.
- Inimigos grandes na mesma malha de humanoides sem ajustes (travam).

### 4.5 Arquitetura de IA viável no Unity 6 (dev solo)
**Recomendação: máquina de estados hierárquica (HFSM) para inimigos comuns + máquina de estados com "fases" e "partes" para chefes. Evitar behavior tree completo no início.**

- **Por quê**: o dev solo precisa depurar rápido. HFSM é simples, legível, pode ser feita em ~500 linhas e serializada em ScriptableObjects. Behavior tree traz vantagem quando há muitos comportamentos reutilizáveis; aqui, poucos tipos de inimigo (poucas regiões densas) tornam o custo de um framework desnecessário. Migração futura é possível porque os estados ficam encapsulados.
- **Estrutura sugerida**:
  1. `Perception` (componente): cone de visão + raycast, audição por evento de ruído (broadcast com raio), memória de última posição. Expõe `AwarenessLevel` (0–1) e `LastKnownPosition`. Os estados *leem* a percepção, nunca fazem raycast direto.
  2. `EnemyBrain` (HFSM): estados `Idle/Patrol` → `Suspicious` → `Chase` → `Combat` → `Flee` → `Return`. Dentro de `Combat`, subestados por arquétipo (melee, ranged, caster).
  3. `AttackTokenManager` (singleton leve ou serviço): limita atacantes simultâneos por alvo; os demais ficam em anel de espera.
  4. `ScriptableObject EnemyDef`: vida, resistências elementares, alcance de visão, agressividade, ataques, tiers por região (dados, não código).
  5. **Chefes**: `BossController` com lista de `BossPart` (vida, multiplicador de dano, estado: intacta/quebrada/exposta) e `BossPhase` (conjunto de ataques + condições de transição). Pontos fracos = `Collider` marcado com `WeakPoint` + condição de exposição.
- **Navegação**: **Unity AI Navigation (NavMeshSurface/NavMeshAgent)** com um Agent Type por tamanho (humano, grande). Criaturas muito grandes: *não* usar agente padrão; mover por waypoints/âncoras de arena ou por root motion com raycasts simples. `NavMeshObstacle` com carving só em poucos obstáculos (custo alto). Para escalada de chefes: IK + âncoras de agarre, não física pura.
- **Orçamento**: IA < 2 ms/quadro. Tick de percepção escalonado (a cada 0,1–0,2 s por agente, com offset), pathfinding recalculado a cada 0,25–0,5 s, e *LOD de IA* (longe: sem percepção; perto: completa). Máximo de 8–12 agentes ativos em combate.
- **Debug**: `OnDrawGizmos` para cone, última posição conhecida e estado atual; log de decisões em tela (F-key). Essencial para solo.
- **Dados**: ataques, limiares de fase e tiers por região em ScriptableObjects/JSON, tunáveis sem recompilar.

---

## 5. Perguntas de design para o dono decidir

1. **Escalonamento**: as regiões terão nível fixo (você escolhe a ordem, mas o mundo não muda) ou nível dinâmico leve (variantes que se adaptam)? Fixo é mais simples e dá identidade; dinâmico evita áreas "vazias" depois do nível alto.
2. **Pontos fracos dos chefes**: o ponto fraco é revelado por *observação do jogador* (aprender o padrão) ou por *sistema* (marcador visual/magia de análise)? Isso muda dificuldade, UI e quanto ensinar.
3. **Escalada de chefes**: escalar é uma mecânica central (estilo Colossus, com stamina e agarre) ou um evento ocasional (estilo Dragon's Dogma, apenas em alguns chefes)? Define o custo de animação e IK.
4. **Furtividade**: ela será um caminho de build completo (assassinar, evitar chefes) ou apenas uma ferramenta de abertura de combate? Impacta detecção, loot e inimigos que não podem ser "dormidos".
5. **Evento dinâmico estilo "dragão"**: queremos um encontro no mundo aberto de escala colossal que aparece por região (ex.: besta ancestral que cruza o mapa)? Se sim, ele é opcional ou obrigatório na progressão, e quais recompensas justificam o risco?
