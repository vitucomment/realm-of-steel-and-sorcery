# Player Journey Map: Realm of Steel and Sorcery

> **Status**: Draft (autoria autônoma por delegação de Victor, 2026-12-24; aguarda validação do dono)
> **Author**: ux-designer (com as lentes de game-designer aplicadas a partir dos documentos aprovados)
> **Last Updated**: 2026-12-24
> **Links To**: `design/gdd/game-concept.md` (os pilares estão nele, seção Game Pillars; não existe `game-pillars.md` separado), `design/gdd/systems-index.md`, `design/art/art-bible.md` (Seção 7), `design/accessibility-requirements.md`, `design/ux/hud.md`, `design/ux/interaction-patterns.md`

> **Como ler este documento**
> - Toda afirmação traz a fonte entre parênteses: arquivo abreviado e seção. Abreviações: **Conceito** = `design/gdd/game-concept.md`; **Índice** = `design/gdd/systems-index.md`; **Art bible** = `design/art/art-bible.md`; **Acess.** = `design/accessibility-requirements.md`; **Decisões** = `design/decisoes-pre-brainstorm.md`; **HUD** = `design/ux/hud.md`; **Padrões** = `design/ux/interaction-patterns.md`; GDDs pelo nome do sistema e número (ex.: Loot 37).
> - **Proposta (ux)** marca o que nenhuma fonte decide. Cada proposta também está em Open Questions. Nenhuma mecânica nova foi criada: as propostas tratam só de **ordem, momento e apresentação** de mecânicas que já existem nas fontes.
> - **Nível de escopo.** O jogo é construído em fases (Conceito, Scope Tiers): MVP (Nível 0, arena) → Vertical Slice (Nível 1A) → Nível 1B → Nível 2 (Alpha, Strada completa) → Nível 3. A jornada abaixo descreve o jogo completo e diz, em cada fase, a partir de qual nível ela existe. A tabela "Cobertura por nível de escopo", no fim das fases, resume isso.
> - **Acessibilidade.** O nível do projeto é **Basic** (Acess., This Project's Commitment, decisão de Victor em 2026-12-24). Onde a jornada depende de um item que virou opcional com o Basic, isso está marcado.

---

## Journey Overview

O jogador chega à Strada **confiante e desconfiado ao mesmo tempo**: conhece Sekiro, Elden Ring e Crimson Desert (Conceito, Target Player Profile) e quer saber logo se o golpe tem peso. O prólogo responde com o corpo, não com texto: o primeiro parry "na hora" e o primeiro golpe vermelho que ele aprende a não bloquear (Defesa 13, critério 13), e termina com ele vestindo o equipamento do inimigo que acabou de derrubar, a lei "o que veste é o que deixa cair" (Conceito, Flow State Design). Nas horas seguintes, o jogador descobre que **o perigo está escrito na silhueta** dos inimigos e que a força dele também se lê no próprio corpo (Art bible 1.2 B), que cada chefe é uma prova que ele aprende a ler (Chefes 21, Player Fantasy) e que libertar um lugar devolve cor ao mundo (Conceito, Pilar 4). O pico emocional é o momento em que uma vitória conquistada vira poder visível e o mundo responde: o chefe cai, a couraça dele está no chão, a vila renasce, e um general derrotado volta para acertar as contas (Conceito, Core Fantasy e Unique Hook). O que sustenta o jogador depois é a build que ele montou com o que aprendeu e a pergunta "qual fonte de poder no horizonte eu vou buscar agora", sem grind e sem escalonamento de nível (Conceito, Anti-Pillars).

---

## Target Player Archetype

Um jogador de ação **mid-core a hardcore** que já terminou pelo menos um jogo de parry e postura e chega com uma hipótese pronta sobre o combate (Conceito, Target Player Profile: "Jogos atuais: Crimson Desert, Elden Ring, Sekiro, Black Desert"). Ele **prefere aprender lutando a ler tutorial**: estuda o inimigo, testa o parry e procura o ponto fraco (Conceito, Key Dynamics). Persegue chefes específicos porque quer a arma ou a armadura deles ("vejo a armadura, quero a armadura", Conceito, Key Dynamics) e tem orgulho de sinergias que ele mesmo descobriu (Conceito, Pilar 3). Sai do jogo quando sente escalonamento de nível, loot aleatório, combate sem peso ou grind (Conceito, Target Player Profile, "O que afasta"). O primeiro jogador é o próprio Victor (Conceito, Target Player Profile).

---

## Journey Phases

> **Fases mantidas e removidas.** As fases 1 a 5 se aplicam: o jogo é um mundo aberto que cresce região por região, com sessões de 30–120 minutos e escopo de vários anos (Conceito, Core Identity e Long-Term Progression). A **Fase 6 (Long-Term Engagement, 50+ h) foi removida**: ela pressupõe comunidade, competição ou serviço contínuo, e o jogo é single player, sem PvP, sem Socializers e sem monetização (Conceito, Core Identity e Bartle Taxonomy). O que havia de válido nela (desafios opcionais para quem domina) já é previsto pelo Pilar 3 e foi incorporado à Fase 5.

---

### Phase 1: First Contact (0-5 minutos)

**Existe a partir de:** Vertical Slice (menu principal 55, configurações 53 e prólogo 54 são VS, Índice). No MVP, o jogo abre direto na arena (Bootstrap 59, regra 5).

**Emotional state on arrival**: expectativa cética. O jogador comprou (ou abriu) um RPG de ação com promessa de combate "estilo BDO/Crimson Desert com parry e postura estilo Sekiro" (Conceito, Core Identity) e quer saber, antes de qualquer menu longo, se o golpe tem peso.

**Primary question the player is asking**: "O combate tem peso de verdade, ou é só mais um hack and slash sem compromisso?"

**Key experience the game must deliver**:
- **Chegar ao primeiro golpe rápido.** A sequência de entrada é curta e sem paredes de texto:
  1. **Tela de primeira abertura** com o aviso de fotossensibilidade, que não some sozinha e tem atalho para "Reduzir flashes" (Acess., Visual, linha "Aviso de fotossensibilidade", **Basic**). **Proposta (ux):** a mesma tela oferece, em uma única página, as opções que pesam na primeira hora: reduzir flashes, escala de texto e predefinição de cor dos glifos (as três já existem: art bible 7.B/7.C; HUD, Tuning Knobs ★; VFX 10, regra 12). Isso responde à lacuna de HUD Open Questions 3 e Padrões, Gaps ("Tela de primeira abertura … depende de `design/player-journey.md`").
  2. Menu principal (55) → Novo jogo (Bootstrap 59, States and Transitions).
  3. Criação de personagem: sexo, aparência e raça (Decisões 7.2). No VS, a escolha mecânica real é a classe (guerreiro ou mago de cajado, Conceito, Scope Tiers); raças e origens só entram no Nível 2 (Índice, sistema 34). **Proposta (ux):** no VS, a criação de personagem se reduz à escolha de classe e aparência mínima, para que o primeiro golpe chegue dentro dos 5 minutos. Onde a escolha de classe acontece não está decidido (Open Questions).
- **O primeiro contato com o combate acontece no prólogo**, contra um inimigo humano, e ensina ataque fraco/forte, esquiva e parry (Conceito, Flow State Design, "Primeiros 10 minutos"). O momento que precisa acontecer nesta fase é o **primeiro parry bem-sucedido**, com hit-stop, som e reação do inimigo (Impacto 18; Áudio 52): é ali que o jogador sente o Pilar 2 ("Cada ataque … tem animação, compromisso e consequência", Conceito, Pilar 2).
- **Proposta (ux) sobre o HUD no prólogo:** o HUD de combate entra **inteiro** desde a primeira luta, sem introdução aos poucos. Motivo: ele já é mínimo (vida, postura, recurso de magia, slots, trava e barra do chefe, e "nada mais fixo em combate", Art bible 7.A), e introduzir três barras em etapas criaria passos de tutorial sem ganho. Isso responde à pergunta "o HUD é introduzido aos poucos no prólogo (54)?" de HUD Open Questions 3.
- **Pausa sempre disponível**, inclusive no meio de um golpe (Bootstrap 59, regra 8; Acess., Cognitive, "Pausar em qualquer lugar", **Basic**). Dicas do prólogo pausáveis e nunca somem sozinhas no meio do combate (Acess., Cognitive, "Persistência dos tutoriais" — **Standard, opcional desde o Basic**; ver Anti-Patterns).

**Emotional state on exit**: "O golpe tem peso. O parry é justo." O jogador já sente o compromisso da animação e quer testar o resto.

**Risk if this phase fails**: o jogador conclui que o combate é genérico ou que a entrada é lenta e burocrática, e fecha o jogo antes do prólogo terminar. Para o primeiro jogador (Victor), significa que a hipótese central do MVP ("o combate … é divertido o bastante para carregar o jogo", Conceito, MVP Definition) não se sustenta fora da arena.

---

### Phase 2: Orientation (5-30 minutos)

**Existe a partir de:** Vertical Slice para o arco completo (prólogo, vila, masmorra). No MVP, só a parte de combate e coleta, dentro da arena.

**Emotional state on arrival**: intrigado. O jogador confia no combate e começa a montar o modelo mental do que o jogo é.

**Primary question the player is asking**: "De onde vem o meu poder, e como eu sei qual luta eu aguento?"

**Key experience the game must deliver**:
- **O "aha" 1: o que veste é o que deixa cair.** O prólogo termina com o jogador pegando o equipamento do inimigo humano que derrotou (Conceito, Flow State Design). O gesto é o mesmo em todo o jogo: [E] Pegar e [segurar E] Pegar e equipar, com o objeto real no chão e o aviso "Equipado: …" no HUD (Loot 37, Overview e regras 6–8; HUD E8 e E9). A peça antiga não some: fica no inventário com a origem "equipamento inicial" (Inventário 35, Player Fantasy). Ver a própria silhueta mudar é a confirmação (Art bible 1.2 B).
- **O "aha" 2: o perigo está no corpo do inimigo.** Não há escalonamento de nível; o jogador lê o perigo pelo equipamento visível (Conceito, Flow State Design, "Crescimento da dificuldade"; Decisões 1). Um soldado a 50 m tem que ser classificável pela sombra (Conceito, Visual Identity Anchor, princípio 2).
- **O "aha" 3: os três sinais de combate.** Vermelho = imbloqueável, branco-frio = janela de parry, amarelo-quente = ponto fraco, sempre com forma e som além da cor (Conceito, Visual Identity Anchor; Art bible 4.2 e 4.7). O alvo de legibilidade já está escrito: identificar o tipo de cada sinal na primeira vez que o vê, sem explicação, em pelo menos 2 dos 3 (VFX 10, critério 20).
- **O mundo se apresenta pelo horizonte.** Ao sair do prólogo para a zona aberta, o jogador vê fontes de poder em âmbar-dourado (santuários, arenas de chefe, ruínas) e a região ocupada dessaturada (Art bible 1.2 A e C; Conceito, Visual Identity Anchor). O laço curto começa aqui: ver no horizonte → ir até lá → lutar → vencer → pegar → o lugar muda (Conceito, Short-Term Loop).
- **Proposta (ux) sobre o HUD fora de combate:** a bússola e o marcador de objetivo aparecem **pela primeira vez quando o jogador sai do prólogo e entra na primeira zona aberta**, junto com a primeira missão principal (Missões 46, VS). Antes disso, no prólogo, não há para onde navegar. Fonte do comportamento (aparece fora de combate, some ao entrar nele): Art bible 7.A, "HUD contextual"; HUD, States by Gameplay Context. Isso responde à pergunta "em que momento do VS o HUD fora de combate e a bússola aparecem pela primeira vez" (HUD Open Questions 3).
- **Os inimigos comuns não viram fazenda.** O primeiro soldado de couro deixa a espada, o segundo o gibão, o décimo nada (Loot 37, Overview). O jogador aprende cedo que repetir a mesma luta não rende, coerente com o anti-pilar "sem grind" (Conceito, Anti-Pillars) e com o retorno decrescente de inimigos repetidos (Índice, nota CD-SYSTEMS, a cargo do GDD de Experiência 28, ainda não escrito).
- **A primeira morte é curta e ensina.** No MVP, voltar a ter controle leva até 5 s no caminho automático (Bootstrap 59, F3). A partir do VS, o jogador volta ao santuário (Morte e retorno 26) e a tela de derrota mostra o golpe que o derrubou (Art bible 7.B; Acess., Cognitive, "Registro da causa da derrota"). O que o jogador perde ao morrer ainda não está definido (GDD 26 não escrito; Open Questions).

**Emotional state on exit**: o jogador tem um modelo mental funcional ("poder vem de quem eu derroto; perigo se lê na silhueta; os sinais dizem o que fazer") e um primeiro alvo escolhido no horizonte.

**Risk if this phase fails**: o jogador acha que o drop é aleatório ou que a dificuldade é arbitrária, culpa o jogo pela primeira morte e não forma um objetivo próprio. Se os sinais não forem lidos, o combate parece injusto, o que quebra a "leitura justa" do Pilar 2.

---

### Phase 3: First Mastery (30 minutos - 2 horas)

**Existe a partir de:** MVP para a luta contra o chefe e o drop (Capitão da Arena, Chefes 21). Vertical Slice para masmorra, árvore, forja, libertação da vila e missão principal curta (Conceito, Scope Tiers, Nível 1A).

**Emotional state on arrival**: o jogador entende o básico e quer ficar melhor, não só entender.

**Primary question the player is asking**: "Eu consigo vencer esse chefe? E o que eu ganho quando vencer?"

**Key experience the game must deliver**:
- **A primeira vitória de habilidade é contra um chefe.** O chefe "ensina uma prova": fases, padrões fixos que o jogador aprende, um golpe perigoso vermelho e um ponto fraco amarelo que aparece na recuperação dele (Chefes 21, Overview). A curva emocional já está escrita: na primeira tentativa parece rápido demais; na terceira, o jogador sabe que depois de dois cortes vem a investida e que as costas brilham amarelo no fim do giro (Chefes 21, Player Fantasy). Meta de duração: 2–4 minutos para quem joga bem (Chefes 21, Capitão da Arena, Metas).
- **Cada fase faz uma pergunta clara:** fase 1, "você sabe aparar e bloquear?"; fase 2, "você sabe esquivar o vermelho e punir?" (Chefes 21, lente game-designer). A troca de fase é visível (o Capitão arranca o elmo, Chefes 21, tabela).
- **A primeira quebra de postura e execução** é o momento em que o domínio vira dano grande (Postura 16; Chefes 21, regra 8).
- **A vitória vira poder visível no mesmo minuto:** câmera lenta no golpe final (Impacto 18), tela de evento "chefe derrotado" de ≈ 2,5 s (HUD E10; Art bible 7.A) e o equipamento do chefe no chão para pegar e vestir (Loot 37, regra 2). Isso fecha a hipótese central: "conquistar o equipamento … de um chefe dá vontade de enfrentar o próximo" (Conceito, MVP Definition).
- **VS: o mundo responde.** A masmorra termina em chefe; a vila é libertada e muda pelo menos 3 coisas visíveis e 1 sistêmica (Conceito, Pilar 4, Unidade mínima); a cor volta (Placar de cor 44, versão mínima: troca entre 2 perfis de Volume, Índice, nota PR-SCOPE); a forja mínima transforma a alma de um monstro em arma (1 receita de alma + 1 troféu, Índice, sistema 38); a primeira região da árvore abre por um feito no mundo, e os pontos de nível compram os nós dentro dela (Conceito, Pilar 1, Regra da árvore).
- **Primeira profundidade emergente (VS).** O guerreiro descobre que os combos fraco/forte soltam técnicas nos slots (Ataque 12 é dono das técnicas de arma; Índice, nota CD-SYSTEMS); o mago descobre a contramágica como o "parry do mago" (Índice, nota PR-SCOPE, divergência 23).

**Emotional state on exit**: orgulho de uma vitória específica ("eu li o Capitão"), o jogador vestindo algo que conquistou e com uma opinião sobre qual é o jeito certo de jogar.

**Risk if this phase fails**: o chefe vira parede, não portão (o jogador não sabe o que precisa aprender), ou a recompensa parece pequena demais para a luta. Em qualquer dos dois casos, a hipótese central do MVP falha.

---

### Phase 4: Depth Discovery (2-10 horas)

**Existe a partir de:** Nível 1B (Nêmesis roteirizado com 1 general, chefe errante, posto com chefe humano, criação de magia em 2 elementos × 2 formas, missões secundárias, arqueiro) e Nível 2 (totens, bestiário, mestres, eventos, gramática completa, 3 origens, raças) (Conceito, Scope Tiers; Índice, Priority Tiers).

**Emotional state on arrival**: o jogador tem uma estratégia que funciona e começa a ver o limite dela.

**Primary question the player is asking**: "Até onde isso vai? Que poder eu ainda não vi?"

**Key experience the game must deliver**:
- **O mundo lembra.** Um general derrotado volta como Nêmesis, mais corrompido, lembrando do golpe favorito do jogador (Conceito, Key Dynamics e Unique Hook). É a primeira prova de que as ações do jogador têm consequência pessoal, não só de mapa (Conceito, Pilar 4).
- **O poder tem mais fontes do que o drop.** Observar e aprender lutando (barra de compreensão, Aprendizado por observação 31), maestria das skills pelo uso (30), grimórios, tomos e mestres (32), armas com memória (40), conjuntos (39) (Conceito, Core Mechanics 2 e 3; Índice).
- **Criar a própria magia.** Combinar elemento + forma + modificadores e nomear o feitiço descoberto, que ganha tela de evento (Conceito, Core Fantasy 2; Art bible 7.A, "magia nova nomeada"). Os componentes passam por Desconhecido → Entrevisto → Compreendido → Dominado (Conceito, Long-Term Progression; dono: sistema 32, Índice, nota CD-SYSTEMS).
- **Descoberta a pé (Nível 2).** Totens revelam o mapa da área e os pontos de interesse ao redor, mas eventos únicos e alguns segredos ficam fora da revelação, para ainda haver descoberta andando (Decisões 6.6). Chefes errantes, mestres de duelo escondidos e eventos que acontecem uma vez só (Conceito, Target Aesthetics, Discovery; Decisões 4.5).
- **Auditoria de descoberta (exigência do template).** Cada camada de profundidade precisa ser achável sem guia. Fontes que já garantem parte disso: fontes de poder visíveis do horizonte (Art bible 1.2 A, teste "se um ponto de interesse com poder não é visível do horizonte, falha"); pistas para pontos fracos de chefes obscuros (Decisões 4.1). O que ainda não tem garantia: como o jogador descobre que observar ensina (barra de compreensão) e onde ficam os mestres escondidos. Ver Open Questions.

**Emotional state on exit**: o jogador já reconstruiu a build pelo menos uma vez, consegue imaginar mais de um jeito de vencer a mesma luta e tem um rival com nome.

**Risk if this phase fails**: o jogador esgota o conteúdo visível sem achar a profundidade escondida (observação, criação de magia, armas com memória) e conclui que "terminou" o jogo, ou sente o Nêmesis como mais um chefe genérico.

---

### Phase 5: Habitual Play (10-50 horas)

**Existe a partir de:** Nível 2 (Strada completa); a extensão para novas regiões é o Nível 3, "projeto vivo" (Conceito, Scope Tiers).

**Emotional state on arrival**: o jogador se considera competente e tem uma identidade de build.

**Primary question the player is asking**: "Qual é o meu próximo alvo? O que ainda falta devolver à Strada?"

**Key experience the game must deliver**:
- **Metas que o jogador escolhe.** Qual fortaleza libertar pelo que ela vai mudar no mundo (forja nova, mestre, serviço) (Conceito, Key Dynamics); libertação total da Strada; o chefe da região abre a próxima (Conceito, Long-Term Progression; Decisões 6.3).
- **Desafios para quem ficou forte demais (incorpora a Fase 6 removida).** Quando a build fica absurda, o mundo oferece desafios **locais e opcionais**: Nêmesis, revanche dos chefes, chefes errantes, masmorras de desafio, feitos de arquétipos reutilizáveis (resistências, contramágica, super armor), sem enfraquecer a sinergia (Conceito, Pilar 3, Teste de design). Revanche no Nível 1B (Chefes 21, regra 11); masmorras de desafio no Nível 2 (Índice, nota CD-SYSTEMS).
- **Marcos de colecionador.** Conjuntos completos, lendários únicos, maestria das skills, grimório de feitiços nomeados (Conceito, Bartle Taxonomy, Achievers; Retention Hooks, Investimento).
- **Fim de sessão com tensão.** O ciclo de sessão termina em "um Nêmesis aparece: o gancho da próxima sessão" (Conceito, Session-Level Loop).

**Emotional state on exit**: o jogador tem uma meta que atravessa várias sessões e vê, no horizonte, quanto da Strada já devolveu (Conceito, Visual Identity Anchor, princípio 3).

**Risk if this phase fails**: o jogador termina o conteúdo principal e para, porque não sobrou pergunta sobre o mundo nem sobre a build; ou a build fica tão forte que nada mais desafia e os desafios opcionais não existem ainda.

---

### Cobertura por nível de escopo

| Fase da jornada | MVP (Nível 0) | Vertical Slice (1A) | Nível 1B | Nível 2 (Alpha) |
|---|---|---|---|---|
| 1. First Contact | Parcial: abre direto na arena, sem menu, sem aviso (Bootstrap 59, regra 5; Acess., aviso de fotossensibilidade, "no MVP … sem menu") | Completa: aviso, menu, criação mínima, prólogo | — | Criação com raças e origens (sistema 34) |
| 2. Orientation | Parcial: combate, sinais, coleta, morte em ≤ 5 s | Completa: zona aberta, bússola, primeira missão, santuário | — | — |
| 3. First Mastery | Parcial: Capitão da Arena e drop | Completa: masmorra, árvore, forja mínima, libertação, cor | — | — |
| 4. Depth Discovery | — | — | Nêmesis (1 general), criação de magia mínima, errante, observação, maestria | Totens, bestiário, mestres, eventos, gramática completa |
| 5. Habitual Play | — | — | Revanche dos chefes | Strada completa, masmorras de desafio |

Se o projeto parar, cada nível a partir do 1A é jogável do começo ao fim (Conceito, Scope Tiers); a jornada de um build 1A termina na Fase 3.

---

## Critical Moments

| Moment | Phase | Emotional Target | If It Fails |
|--------|-------|-----------------|-------------|
| Tela de primeira abertura: aviso de fotossensibilidade com atalho para reduzir flashes (Acess., Basic) | First Contact | Cuidado sem burocracia: "o jogo me respeita e me deixa jogar logo" | Quem é sensível joga sem proteção; quem não é sente uma parede de opções antes do primeiro golpe |
| Primeiro parry bem-sucedido no prólogo, com hit-stop e som (Conceito, Flow State Design; Impacto 18) | First Contact | Clique mecânico: "foi na hora" (Defesa 13, critério 13: Victor descreve o parry como "na hora") | O combate parece sem peso ou o parry parece arbitrário; a hipótese central cai |
| Primeiro golpe vermelho (imbloqueável): o jogador tenta bloquear, apanha e entende (Defesa 13, critério 13: "nunca tenta bloquear o vermelho depois da primeira vez") | First Contact / Orientation | Surpresa seguida de compreensão: "vermelho é para sair do caminho" | O jogador sente o dano como injusto e perde a confiança na leitura do combate |
| Pegar e equipar o equipamento do inimigo do prólogo (Conceito, Flow State Design; Loot 37) | Orientation | Revelação da lei do mundo: "o que ele vestia agora é meu" | O jogador não liga o drop à roupa do inimigo e lê o loot como aleatório |
| Primeira vista do horizonte com fontes de poder em âmbar (Art bible 1.2 A) | Orientation | Fome de exploração: "quero ir até aquilo" | O jogador anda sem destino e depende só do marcador, e o Pilar 1 vira texto |
| Primeiro inimigo comum que não deixa nada porque o jogador já tem tudo o que ele vestia (Loot 37, regra 3) | Orientation | Confiança: "o mundo não me faz farmar" | O jogador acha que é azar e repete a luta tentando o drop (grind percebido) |
| Primeira morte: volta rápida e a tela de derrota mostra o golpe (Bootstrap 59, F3; Art bible 7.B) | Orientation | "A falha ensina": "agora eu sei o que me matou" (Conceito, Flow State Design) | Frustração com a espera ou com a perda, e o jogador desiste antes da segunda tentativa |
| Primeira quebra de postura e execução (Postura 16; Chefes 21, regra 8) | Orientation / First Mastery | Domínio convertido em poder: "pressionei certo e ele abriu" | Postura vira uma barra que o jogador ignora; o combate encolhe para esquiva e ataque |
| Transição de fase do Capitão: urro, elmo arrancado, luta mais rápida (Chefes 21) | First Mastery | Tensão renovada: "agora é sério" | A fase 2 parece só "mais vida", sem pergunta nova |
| Chefe derrotado: câmera lenta, tela de evento e o equipamento dele no chão (Impacto 18; HUD E10; Loot 37) | First Mastery | Orgulho conquistado: "eu li esse chefe e tomei a couraça dele" | A recompensa parece pequena demais para a luta e a vontade de enfrentar o próximo não aparece |
| Primeira região da árvore aberta por um feito (Conceito, Pilar 1, Regra da árvore) | First Mastery | "O meu poder veio de um lugar e de algo que eu fiz" | O jogador lê a árvore como desbloqueio por nível e o Pilar 1 some |
| Primeira libertação: a vila muda de cor e ganha 3 coisas visíveis e 1 sistêmica (Conceito, Pilar 4; Placar 44) | First Mastery | Esperança visível: "eu devolvi isso" | A libertação parece um contador de missão, sem mundo que reage |
| Primeira forja de alma: a alma do monstro vira arma (Índice, sistema 38) | First Mastery / Depth Discovery | "Todo poder tem uma história" (Conceito, Elevator Pitch) | A forja parece crafting genérico, e a fantasia "a alma vira arma" se perde |
| O primeiro Nêmesis volta lembrando do golpe favorito (Conceito, Key Dynamics) | Depth Discovery | Rivalidade pessoal: "ele lembra de mim" | O Nêmesis parece um chefe repetido; o Pilar 4 perde a parte pessoal |
| Primeira magia criada e nomeada, com tela de evento (Conceito, Core Fantasy 2; Art bible 7.A) | Depth Discovery | Autoria: "esse feitiço é meu, eu dei o nome" | A gramática parece um menu de combinações sem descoberta |

---

## Retention Hooks

| Hook Type | Hook Description | Systems That Deliver It |
|-----------|-----------------|------------------------|
| **Session Start** | Voltar para ver o que mudou: a vila evoluída (forja nova, NPC único, mestre de duelo) e o Nêmesis que apareceu no fim da sessão anterior (Conceito, Session-Level Loop) | Libertação e evolução da vila (43), Nêmesis (45, Nível 1B), Estado do mundo (8), Save/load (9) |
| **Session End** | Um alvo já visto no horizonte e uma build para montar com o que acabou de forjar ou aprender (Conceito, Session-Level Loop e Retention Hooks, Curiosidade) | Fontes de poder no horizonte (Art bible 1.2 A), Forja (38), Árvore (29), Menus (51); a partir do 1B, Nêmesis (45) |
| **Daily Return** | **N/A por design.** Não há recompensa diária, recurso por tempo nem evento por calendário: o jogo é single player, sem monetização e com anti-pilar "sem grind" (Conceito, Core Identity e Anti-Pillars). A volta é puxada pelos ganchos de sessão, não por calendário | — |
| **Long-Term** | Devolver a Strada inteira (o placar de cor no horizonte), completar conjuntos e o grimório, vencer as revanches e o Nêmesis, abrir a próxima região (Conceito, Long-Term Progression e Retention Hooks) | Placar de cor (44), Libertação (43), Conjuntos (39), Grimórios (32), Criação de magia (42), revanche dos Chefes (21), Exploração (48) |

---

## Player Progression Feel

**Sensação principal: ficar mais afiado e ver isso virar poder no corpo e no mundo.** A hierarquia dos pilares põe a maestria do combate acima da build e da libertação (Conceito, Game Pillars), e a fantasia central é "forte porque **aprendeu**" (Conceito, Core Fantasy). A progressão é, portanto, *skill improvement* que se converte em *power growth* visível, com *world expansion* pela cor como placar.

- **Começo (Fases 1–2).** O combate é tenso e medido. O jogador lê cada telégrafo, erra o vermelho uma vez e aprende (Defesa 13, critério 13). O poder vem em peças: a espada do soldado, o gibão do segundo (Loot 37). A silhueta do personagem ainda é de pano e couro (Art bible 1.2 B, escala pano → couro → cota → placa → lendário).
- **Meio (Fases 3–4).** Os padrões dos chefes viram leitura (Chefes 21, Player Fantasy); a postura vira ferramenta de abertura; a build ganha forma com forja, árvore por feitos, técnicas, observação e conjuntos (Conceito, Core Mechanics). A silhueta sobe para cota e placa, e o acabamento passa de fosco para polido e gravado (Conceito, Visual Identity Anchor, princípio 2). O mapa começa a voltar à cor (Art bible 1.2 C).
- **Fim (Fase 5).** Inimigos comuns caem rápido para uma build absurda, e isso é desejado (Decisões 5.4; Conceito, Pilar 3). O desafio fica nos desafios locais e opcionais: Nêmesis, revanches, errantes, masmorras de desafio (Conceito, Pilar 3). O personagem veste lendários de forma impossível e brilho emissivo (Art bible 1.2 B), e o horizonte mostra quanto da Strada já foi devolvida (Conceito, Visual Identity Anchor, princípio 3).

---

## Anti-Patterns to Avoid

- **Escalonamento disfarçado.** Inimigos que acompanham o nível do jogador matariam a sensação de poder conquistado. Guarda: sem nível de mundo nem escalonamento; o perigo é o equipamento visível do lugar (Conceito, Anti-Pillars; Flow State Design).
- **Grind para o drop.** Guarda: inimigo comum só deixa o que o jogador ainda não tem, e o décimo soldado igual não deixa nada (Loot 37, Overview); inimigos repetidos rendem cada vez menos experiência (Índice, nota CD-SYSTEMS, GDD 28 a escrever).
- **Morte que pune em vez de ensinar.** Guarda: volta à luta em até 5 s no MVP (Bootstrap 59, F3); tela de derrota com o golpe que derrubou o jogador a partir do VS (Art bible 7.B); "a barra de compreensão guarda progresso" (Conceito, Flow State Design). Risco aberto: o que se perde ao morrer no VS não está definido (GDD 26 não escrito).
- **Trava de região sem saber a chave.** As regiões só abrem depois de cumprir um objetivo (Decisões 6.3). Guarda necessária: objetivo ativo sempre consultável. A linha "Clareza de objetivo: ≤ 2 apertos" é **Standard e ficou opcional** com o Basic (Acess., Cognitive). **Proposta (ux):** manter esse critério como requisito de design das Missões (46), não de acessibilidade, porque é ele que transforma a trava em portão e não em parede.
- **Tutorial que some.** Dicas do prólogo dispensadas e esquecidas viram mecânica que o jogador nunca reencontra. A entrada "Ajuda" do menu de pausa (Acess., Cognitive, "Persistência dos tutoriais"; Padrões, "Ajuda sem entradas vistas") é **Standard e ficou opcional** com o Basic. **Proposta (ux):** manter no VS, pelo mesmo motivo acima.
- **Menu ornamentado sob pressão.** Trocar técnica, magia ou item no meio da luta não pode depender de menu pesado. Guarda: slots nas teclas numéricas e roda de atalho, sem painel acima de 150 ms (Art bible 7.B; Padrões, Gaps, "Roda de troca rápida").
- **Informação crítica só por cor ou só por som.** Guarda: sinais com forma, cor e som (Art bible 4.7, **Basic**). Risco: o sinal de inimigo fora do quadro hoje é só som; o indicador de borda (HUD E11) é opcional desde o Basic, mas o HUD o mantém ligado por padrão no VS (HUD E11; Acess., Auditory).
- **Poder de graça.** Um truque básico que vence tudo sem execução esvazia a maestria. Guarda: o corte é só do poder sem escolha ou execução (Conceito, Game Pillars e Pilar 3).
- **Glifos em excesso num grupo.** Com vários inimigos, os sinais de quem não está atacando competem com os de quem está. Guarda: prioridade de glifos (Art bible 7.B e 7.C).
- **Profundidade escondida demais.** Observação, mestres escondidos e armas com memória dormentes podem nunca ser achados. Guarda parcial: fontes de poder visíveis do horizonte (Art bible 1.2 A) e pistas para pontos fracos obscuros (Decisões 4.1). Lacuna em Open Questions.

---

## Validation Questions

**First Contact (0-5 min)**
- [ ] "Sem olhar menu nem dica, o que você acha que este jogo é?"
- [ ] "Como foi o primeiro golpe que você aparou? Descreva com uma palavra." (alvo: "na hora", Defesa 13, critério 13)
- [ ] "Quanto tempo pareceu até a primeira luta? Teve algo no caminho que você queria pular?"

**Orientation (5-30 min)**
- [ ] "De onde veio a arma que você está usando agora?" (alvo: o jogador nomeia o inimigo que a vestia; ver Inventário 35, critério 11)
- [ ] "O que significa vermelho, branco e amarelo nos inimigos?" (alvo: 2 de 3 sem explicação, VFX 10, critério 20)
- [ ] "Como você decide se uma luta está acima do seu nível?" (alvo: pela silhueta e pelo equipamento)
- [ ] "Tem algo que você sente que devia entender e não entende?"

**First Mastery (30 min - 2 h)**
- [ ] "O que você aprendeu sobre o chefe entre a primeira e a última tentativa?"
- [ ] "O que mudou na vila depois que você a libertou? Liste o que viu." (alvo: 3 visíveis e 1 sistêmica, Conceito, Pilar 4)
- [ ] "Qual foi a melhor decisão que você tomou até agora? Por quê?"

**Depth Discovery (2-10 h)**
- [ ] "O jogo te surpreendeu? Quando?"
- [ ] "Quantas formas de ganhar poder você conhece? Quais você ainda não testou?"
- [ ] "O general que voltou lembrava de algo que você fez? O quê?"

**Habitual Play (10-50 h)**
- [ ] "Qual é a sua meta agora? Há quantas sessões você trabalha nela?"
- [ ] "Sua build ficou forte demais em algum ponto? O que o jogo fez quando isso aconteceu?"

**General (any phase)**
- [ ] "Se tivesse que parar agora, o que mais te faria voltar?"
- [ ] "Tem algo que o jogo não deixa você fazer e você queria fazer?"
- [ ] "Alguma vez você ficou sem saber o que fazer em seguida? Onde?"

---

## Open Questions

Sem datas: as fases são ordem de construção, não prazos (Conceito, Core Identity). O prazo é o marco em que a resposta precisa existir.

| Question | Owner | Deadline | Resolution |
|----------|-------|----------|-----------|
| **Proposta (ux):** a tela de primeira abertura oferece, numa só página, reduzir flashes, escala de texto e predefinição de cor dos glifos, além do aviso de fotossensibilidade. Confirmar o conteúdo e se ela fica antes do menu principal | ux-designer + Victor | GDD de Configurações (53) | Proposto |
| **Proposta (ux):** o HUD de combate entra inteiro desde a primeira luta do prólogo, sem introdução aos poucos (responde HUD Open Questions 3) | ux-designer + game-designer | GDD do Prólogo (54) | Proposto |
| **Proposta (ux):** bússola e marcador de objetivo aparecem pela primeira vez ao sair do prólogo para a primeira zona aberta, junto com a primeira missão principal (responde HUD Open Questions 3) | ux-designer + game-designer | GDD do Prólogo (54) e de Missões (46) | Proposto |
| **Proposta (ux):** no VS, a criação de personagem se reduz a classe e aparência mínima, para o primeiro golpe chegar dentro de 5 minutos. Onde se escolhe a classe (antes do prólogo ou no fim dele)? | game-designer + Victor | GDD de Classes (33) e do Prólogo (54) | Unresolved |
| Qual prólogo existe no VS, se as três origens com prólogo próprio (Decisões 7) só entram no Nível 2 (Índice, sistema 34)? | game-designer + narrative-director | GDD do Prólogo (54) | Unresolved |
| Como o jogador descobre o indicador de sinal fora da tela (HUD E11) e as opções ★ fora da tela de primeira abertura? | ux-designer | GDD de Configurações (53) | Unresolved |
| O que o jogador perde ao morrer no VS (nada, recursos, drops não pegos)? Afeta o anti-padrão "morte que pune" | game-designer | GDD de Morte e retorno (26) | Unresolved |
| **Proposta (ux):** manter "Clareza de objetivo em ≤ 2 apertos" e a entrada "Ajuda" como requisitos de design de Missões (46) e Prólogo (54), já que deixaram de ser compromisso de acessibilidade com o Basic | ux-designer + Victor | GDDs 46 e 54 | Proposto |
| Como o jogador descobre que observar ensina (barra de compreensão, 31) e onde ficam os mestres escondidos (32) sem guia externo? | game-designer + ux-designer | GDDs 31 e 32 (Nível 1B / 2) | Unresolved |
| No 1A não há Nêmesis (Nível 1B); qual é o gancho de fim de sessão do Vertical Slice? | game-designer | GDD de Missões (46) | Unresolved |
| O menu principal (55) e as configurações (53) são "cortáveis se preciso" no 1A (Índice, nota PR-SCOPE), mas o aviso de fotossensibilidade (Basic) fica antes do menu principal. Onde ele mora se 55 for cortado? | producer + ux-designer | Planejamento do 1A | Unresolved |
| O momento de Phase 1 funciona para quem não vem de jogos de parry? O público-alvo é mid-core/hardcore (Conceito), então a pergunta é de baixa prioridade | game-designer | Playtest do VS | Unresolved |
