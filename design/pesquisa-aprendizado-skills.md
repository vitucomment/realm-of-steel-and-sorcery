# Pesquisa: sistemas de aprendizado de skills e magias

Projeto: Realm of Steel and Sorcery (RPG de ação single player, Unity, dev solo).
Data da pesquisa: 2026-12-21. Fontes listadas no fim. Tudo que não achei em fonte está marcado "(não confirmado)".
Fontes de wiki e guia são comunitárias e mudam por patch; onde há conflito, eu aponto.

## Resumo

1. O Crimson Desert tem "Observation Learning" (Watch and Learn): segurando um botão de observação enquanto um NPC, inimigo ou chefe executa um golpe, uma barra de aprendizado enche (ex.: 1/3) e a skill é desbloqueada sem gastar Abyss Artifacts. É o análogo mais próximo do que o dono quer.
2. Quase todo jogo que "ensina pelo mundo" mistura uma fonte de mundo (observar, derrotar, achar livro, mestre) com um limitador de uso (slots, custo de anima, pontos). Sem o limitador, o jogador vira colecionador de tudo.
3. Os piores problemas recorrentes são: RNG (Blue Mage, lampejos do SaGa), skills perdidas para sempre (mestre morto no KCD2, chefes de ponto sem volta no Blue Mage) e grind de repetição de chefe.
4. Aprendizado por observação é divertido quando o jogador precisa fazer algo ativo e arriscado (sobreviver, estar perto, responder ao golpe) e fraco quando é só "ficar assistindo".
5. A proposta "o parry ensina" é mais forte que o Crimson Desert (observação passiva com botão) porque amarra aprendizado à habilidade do jogador, que é o núcleo do combate estilo Sekiro; precisa de salvaguardas contra grind e exploits.

## Crimson Desert (Pearl Abyss), prioridade

### Visão geral do sistema de skills
- O jogo (lançado em março de 2026, matérias do PC Gamer datam de 2026-03-19) tem uma árvore de skills por personagem jogável (Kliff, Damiane e outros). Não há classe fixa; a build vem das skills escolhidas (finalboss.io).
- Skills normalmente custam Abyss Artifacts (recurso raro de exploração). Um respec usa Faded Abyss Artifacts.
- Alguns nós da árvore podem ser desbloqueados de três formas: gastar Artifact, subir o nível de uma skill pré-requisito, ou observar a skill sendo usada. Exemplo da gameguidesbox: "Swift Stab: Raise Stab Lv.2 or Observe Reed Devil"; "Pump Kick: Observe Matthias boss fight" (só observação).

### Como se observa
- Botão de observação (L1 no PlayStation, LB no Xbox, Ctrl no PC) segurado enquanto o golpe "ensinável" acontece por perto. Aparece uma barra "Learning in Progress" com nome da skill e contagem (ex.: 1/3). O jogo desacelera durante a janela, segundo uma síntese do PC Gamer (a página completa não carregou; informação via resumo de busca).
- Número de observações: fontes divergem. Uma diz três observações bem-sucedidas; a gameguidesbox diz que nenhuma contagem é publicada. Dano sofrido durante a observação interrompe e pode resetar o progresso.
- Ensinar pode vir de NPCs treinando (soldados em Hernand ensinam Counter), inimigos comuns (Black Bears no Capítulo 6 ensinam Clothesline), chefes (Matthias, Kailok, Reed Devil), figuras de roteiro (Fort Commander em Hernand: Multishot e Explosive Evasive Shot), e até crianças pulando (Double Jump, Pororin Forest).
- Cerca de 15 nós dizem "ou observe" sem nomear professor; a recomendação é não caçar esses.
- Alguns nós exigem também quest (ex.: Force Palm: quest do Capítulo 1 mais observar um NPC).
- A skill de personagem secundária (Damiane) também aprende assim (Tornado Kick, observando um aprendiz).

### O que se aprende e permanência
- Aprende-se skills do próprio personagem (golpes, esquivas, tiros), não copia-se literalmente a ação do inimigo. As skills observáveis já existem na árvore; a observação é uma via de desbloqueio alternativa, não um sistema aberto de cópia (inferência minha a partir das listas).
- Skills observadas são permanentes: respec reembolsa as compradas com Artifact e mantém as observadas.
- Conflito de fontes: um relato diz que a skill observada fica cinza até gastar 1 Artifact; um changelog de wiki de 2026-03-20 diz que, após patch, a observação desbloqueia direto e de graça (reembolsa Artifact já gasto). Estado atual: não confirmado.

### Mecânica paralela: assinatura de chefe
- Derrotar um chefe e equipar o equipamento que ele solta concede a "Signature Ability" dele mais bônus; trocar o equipamento remove a habilidade (gamingbolt e síntese de busca). É um modelo "skill ligada ao item", distinto da observação.

### Interface
- Nós observáveis são marcados na árvore de skills. A barra aparece em combate. Não achei detalhes de ícone, som ou distância/linha de visão mínima (não confirmado).

### Críticas e problemas
- Poucas críticas diretas à observação encontradas. Relatos de que a economia de Artifacts é apertada e de que dá para "ignorar a árvore" se parecer complexa (gamingnexus).
- Interrupção por dano torna a observação em chefe tensa (parte do charme, mas pode frustrar).
- Falta de dica clara de onde observar os nós "ou observe" sem professor; guias recomendam cautela (gameguidesbox).
- Risco de sobrecarga: muitos skills empilhados e jogador atrapalhado nos botões (guia citado em busca, não confirmado qual).

## Tabela comparativa

| Jogo | Mecânica de aprendizado | O que funciona | Problema |
|---|---|---|---|
| Crimson Desert | Observar golpe segurando botão; barra 1/3; alternativa: gastar Artifact | Aprende no mundo, permanente, mistura NPC/inimigo/chefe | Contagem e custo pouco claros; "caçar" professores; dano interrompe |
| FFXIV Blue Mage | Sobreviver a um inimigo que usou o golpe e matá-lo dá chance de aprender; livro de magias com dicas; slots limitados | Fantasia forte de "copiar"; limitador de slots | RNG, grind de chance; alguns golpes só em duties instanciados; 24 slots ativos de ~124 (contagens variam por fonte) |
| FF clássicos (V, X) | Blue Mage do FFV e Lancet do Kimahri no FFX: usar a habilidade no alvo | Direto e legível | Conteúdo específico das versões: não confirmado nesta pesquisa; skills perdidas se o inimigo for pulado (clássico, não confirmado em fonte) |
| SaGa (Romancing SaGa 2 RotS) | Lampejo (glimmer): ícone de lâmpada em skill; usar skill marcada pode disparar nova técnica; magias lampejam após o combate; inimigos fortes ajudam; afinidade por classe | Surpresa e descoberta durante a luta; classe importa | Aleatório; guias mandam enfrentar inimigos fortes e repetir |
| FFIX | Aprender skills de equipamento ganhando AP equipado (da memória; não confirmado em fonte desta pesquisa) | Equipamento é fonte de skill | Grind de AP |
| Elden Ring / Nightreign | Cinzas de Guerra trocáveis em armas (fonte parcial); lembranças de chefe em Nightreign: não confirmado | Skill atrelada à arma, fácil de trocar | Cinzas: custo de troca não confirmado nas fontes |
| Nioh 2 | Soul Core cai do yokai (chance); purificar no santuário sem morrer; equipar ao espírito guardião com limite de attunement; fusão de duplicatas | Troféu de chefe vira skill; limitador claro | Drop RNG; perde-se o núcleo se morrer antes do santuário |
| Black Myth: Wukong | Derrotar elites captura espírito; skill de espírito equipável (gasta Qi); transformações em painel separado | Chefe vira ferramenta; troca livre | Detalhe de obtenção de transformações: não confirmado |
| Dragon's Dogma 2 | Skills por nível de vocação com pontos de disciplina; mestres de vocação dão pergaminhos e tomos; skills finais após derrotar sombra (Dark Arisen) | Mestres no mundo, escolha de vocação | Pontos e rank (grind); progressão por nível em parte |
| Avowed | Grimórios encontrados; detalhes não confirmados | Grimório como descoberta | Não confirmado |
| Outward / Divinity OS2 | Mestres e livros de skill (conhecimento geral; não confirmado em fonte desta pesquisa) | Skill como loot/compra | Não confirmado |
| Mega Man | Derrotar chefe dá a arma dele | Troféu direto, clássico | Ordem fixa/fraquezas lineares |
| Path of Exile 2 | Gemas de skill (conhecimento geral; não confirmado em fonte) | Skill vira item moldável | Complexidade de build |
| Kingdom Come: Deliverance 2 | Mestres de combate ensinam Master Strike e combos; precisa vencer o mestre (Tomcat) e quest Combat Training 2 | Mestre com personalidade, requisito de habilidade real | Matar o mestre perde a técnica para sempre |
| Lies of P / Wuchang / Where Winds Meet / Monster Hunter Wilds | Não pesquisados a fundo; resultados de busca não cobriram aprendizado | n/a | n/a (não confirmado) |
| Phantom Blade Zero | Lança em 2026-09-08; skills expandem opções (pegar arma, saltar em chefes); origem do aprendizado: não confirmado | Referência de combate, não de aprendizado | Não confirmado |

## Padrões de design que emergem

1. Observação: assistir ou sobreviver ao golpe (Crimson Desert, Blue Mage). Funciona melhor com risco e atenção do jogador.
2. Aprender por uso: lampejo do SaGa, AP do FFIX. Dá surpresa, mas é recompensa passiva.
3. Troféu de chefe: Mega Man, Nioh 2, Wukong, Crimson Desert (assinatura em equipamento). Memorável; precisa ligação clara chefe, skill.
4. Mestres: Dragon's Dogma 2, KCD2. Dão narrativa e estrutura; a skill vem de uma pessoa com condição (vencer, favor, quest).
5. Itens que carregam skill: grimórios, tomos, Cinzas de Guerra, gemas, armas únicas. Descoberta por exploração, trocáveis.
6. Limitador de equipado: slots (Blue Mage), attunement (Nioh 2), Qi. Evita que "conhecer tudo" quebre o equilíbrio.
7. Via dupla: Crimson Desert permite pagar Artifact em vez de observar. Reduz frustração de perder oportunidade.
8. Afinidade de classe: SaGa tem tabela de quem aprende o quê, base direta para a regra "se for compatível com a classe".

## Armadilhas a evitar

- RNG puro de aprendizado (Blue Mage, drop de Soul Core): frustra; use progresso determinístico (barra) com acelerador.
- Skills perdidas para sempre (mestre morto no KCD2, chefe sem retorno): ofereça segunda chance (o professor reaparece, grimório alternativo, repetição de chefe).
- Grind de repetição de chefe: coloque teto de ganho por encontro e variedade (ver ideia 3).
- Exploit de farm: aprender por parry contra inimigo fraco repetido. Exija inimigo "relevante" para a skill e rendimento decrescente.
- Observação passiva: se bastar segurar um botão, vira tarefa de checklist; exija risco, posição ou habilidade.
- Excesso de skills sem limite: o guia do Crimson Desert já aponta botões atrapalhados; use slots.
- Professor escondido sem dica: caçar "nós ocultos" vira consulta a wiki; dê pistas no jogo (diário, NPC, ícone).
- Dependência de tutorial: se o jogador não percebe que está aprendendo, a mecânica some; precisa feedback claro (barra, som, câmera).

## 5 ideias para melhorar "o parry ensina" (viável para dev solo em Unity)

1. Barra de Compreensão por skill inimiga (ScriptableObject por skill)
   - Cada skill aprendível tem `compreensaoMax`, `classesCompativeis`, `tags` (marcial, mágica, etc.) e tabela de eventos que dão pontos: parry perfeito (muito), esquiva no tempo (médio), bloqueio (pouco), sobreviver ao golpe sem reagir (quase nada).
   - Barra aparece só para skills compatíveis com a classe; a UI é uma barra pequena no inimigo. Implementação: evento de combate (OnParry, OnDodge, OnHit) alimentando um dicionário no jogador. Simples e determinística.

2. Dois caminhos por skill: Prática e Estudo
   - Prática: a barra enche no combate. Estudo: grimório, mestre ou pagamento (como o Artifact do Crimson Desert) enche o resto. Perder um evento nunca bloqueia para sempre.
   - Dados: lista de `FontesDeAprendizado` por skill (observação, grimório, mestre, loot de arma). Reaproveita o mesmo sistema de itens e NPCs.

3. Rendimento decrescente e "inimigo-fonte" contável
   - Cada encontro (inimigo individual) entrega pontos limitados à skill; repetir contra o mesmo tipo reduz o ganho; chefes dão ganho alto mas único por vida.
   - Evita grind de parry. Um contador por skill e por tipo de inimigo basta.

4. Classe define o verbo de aprender
   - Mago aprende por "compreender": barra enche também observando e usando contra-magia ou dissipação no tempo; classes marciais aprendem por parry e esquiva (posture break). A mesma barra, eventos diferentes por classe via ScriptableObject de afinidade (inspirado na tabela de afinidade do SaGa).
   - Perks da árvore aumentam o ganho por tipo de evento (ex.: "Olhar Treinado": +50% de compreensão por esquiva, "Mente Aberta": barra visível de longe).

5. Skills de chefe: assinatura vs. domínio
   - Chefe derrotado deixa um troféu (arma ou grimório). Equipar concede a skill como "assinatura" temporária (modelo Crimson Desert); dominá-la com uso e eventos (ideia 1) a torna permanente e equipável a um slot.
   - Limite de slots de skill aprendidas ativas (modelo Blue Mage e Nioh 2) preserva o equilíbrio. Armas únicas com skill exclusiva reaproveitam o mesmo componente.

Ordem sugerida de implementação: ideia 1, depois 3, depois 2, 4 e 5.

## Fontes (URLs)

Crimson Desert:
- https://www.pcgamer.com/games/action/crimson-desert-observe-this-skill-in-action-to-learn-it (página não carregou inteira; usado o resumo de busca)
- https://www.pcgamer.com/games/action/crimson-desert-respec-faded-abyss-artifacts
- https://gameguidesbox.com/crimson-desert/crimson-desert-skill-observation-boss-learnable-skills-list/
- https://nintendosmash.com/crimson-desert-how-to-learn-skills-by-observing-npcs-and-enemies/ (via resumo de busca; 403 ao abrir)
- https://thegameswiki.com/crimson-desert/wiki/observation-learning (429 ao abrir; via resumo)
- https://consolepulse.com/multiplatform/crimson-desert/guides/13-watch-and-learn-free-skill-locations-crimson-desert
- https://vulkk.com/2026/04/10/all-observe-skill-locations-in-crimson-desert/
- https://www.gamingnexus.com/News/72184/If-you-find-Crimson-Deserts-skills-too-complex2c-just-ignore-the-skill-tree
- https://finalboss.io/you-dont-actually-pick-a-class-in-crimson
- https://gamingbolt.com/?p=636413

Outros jogos:
- https://www.siliconera.com/how-to-unlock-glimmer-skills-in-romancing-saga-2-revenge-of-the-seven/
- https://square-enix-games.com/news/making-romancing-saga-2-revenge-of-the-seven
- https://www.gematsu.com/2024/10/romancing-saga-2-revenge-of-the-seven-details-more-character-classes-supporting-characters-and-post-game-content
- https://na.finalfantasyxiv.com/jobguide/bluemage/
- https://ffxiv.consolegameswiki.com/wiki/Blue_Magic_Spellbook
- https://www.icy-veins.com/ffxiv/blue-mage-pve-dps-spell-summary
- https://nioh2.wiki.fextralife.com/Soul+Core
- https://www.gamesradar.com/nioh-2-anima-soul-cores-yokai-burst-counters
- https://www.digitaltrends.com/gaming/black-myth-wukong-transformations/
- https://www.gamesradar.com/uk/elden-ring-ashes-of-war/
- https://www.windowscentral.com/gaming/dragons-dogma-2-vocations-guide-skill-list-augments-list-tips-and-tricks
- https://www.gamespot.com/gallery/dragons-dogma-2-maister-locations-skills-guide/2900-5195/
- https://www.method.gg/kcd2/how-to-defeat-tomcat-and-learn-Master-Strike-in-kingdom-come-deliverance-2
- https://www.pcgamesn.com/kingdom-come-deliverance-2/combat-combos
- https://dotesports.com/general/guides/top-5-new-action-rpgs-to-play (Phantom Blade Zero e lançamentos de 2026)
