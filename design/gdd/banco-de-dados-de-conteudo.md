# Banco de dados de conteúdo

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 1 (O mundo é a fonte do poder) e anti-pilar "sem loot aleatório nem afixos", indiretamente: todo item é uma definição feita à mão, com identidade estável
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (aplicado por Igris na própria sessão; Pilar 1 e anti-pilar "sem loot aleatório" cumpridos por definições únicas com ID estável; Pilar 4 pela tabela de apelidos)

## Summary

O Banco de dados de conteúdo guarda tudo o que o jogo é (itens, inimigos, golpes, magias, eventos) como definições feitas à mão, cada uma com um ID estável que nunca muda. Ele monta no boot um catálogo de consulta instantânea, valida os dados antes de todo build e mantém a tabela de apelidos que deixa saves antigos abrirem depois de atualizações. Existe para cumprir o padrão "valores vêm de dados" e a promessa de que cada conquista tem identidade própria (Pilar 1, sem loot aleatório). Os campos de cada tipo são dos GDDs donos, não dele.

> **Quick reference** — Layer: `Foundation` · Priority: `MVP` · Key deps: `None` (inicializado pelo Bootstrap, 59)

## Overview

O Banco de dados de conteúdo é a fonte única de tudo o que o jogo **é**, separado do que o jogo **está fazendo**. Cada item, peça de armadura, inimigo, chefe, golpe, magia, efeito de estado e evento do mundo existe como uma **definição**: um registro de dados feito à mão, com um **ID estável** que nunca muda e nunca é reaproveitado. Ao iniciar, o Bootstrap (59) sobe o banco como primeiro serviço. Ele monta um **catálogo** que responde "me dê a definição `item.espada_longa_ferro`" na hora, e os outros sistemas só leem desse catálogo.

O banco é infraestrutura com regras, não uma planilha central. Ele define o que toda definição tem em comum: ID, tipo, chave de nome localizado, tags e versão de dados. Também define as regras de ID, a validação que impede um build com dados quebrados e a forma de carregar. **Os campos de cada tipo pertencem ao sistema dono:** o dano de uma arma é do Ataque (12) e do Equipamento (36), a vida base de um inimigo é dos Atributos (58), as janelas de um golpe são do Frame data (5). Cada GDD dono descreve o seu esquema, e o banco garante que todos sigam as mesmas regras.

O jogador nunca vê o banco. Ele sente o banco em três coisas. A espada do chefe é sempre a mesma espada, com o mesmo nome e os mesmos números, porque não há loot aleatório. O save de meses atrás continua abrindo depois de uma atualização, porque o save guarda IDs e não objetos. E o balanceamento muda sem tocar em código, que é o padrão do projeto: "valores de jogo vêm de dados, nunca fixos no código". Detalhes de implementação (ScriptableObjects, catálogo por Addressables, validação no Editor e no build) → viram ADR.

## Player Fantasy

**Indireta: o que você conquistou é seu, tem nome e não muda pelas suas costas.**

O momento-âncora é o drop do chefe. O jogador derruba o primeiro chefe da arena, vê a arma dele no chão e a pega. É uma arma específica, com nome, aparência e números desenhados para aquele chefe, e não uma variação sorteada. Se morrer e vencer de novo, cai a mesma arma. Se um amigo derrotar o mesmo chefe, cai a mesma arma. Isso cumpre o **Pilar 1 (O mundo é a fonte do poder)**: "Todo poder novo tem um lugar, uma pessoa ou uma história na Strada". Cumpre também o anti-pilar "NÃO tem loot aleatório nem afixos: cada item é desenhado à mão e é uma conquista com identidade". O banco é o que torna essa promessa verificável: cada coisa conquistada é uma definição única, com um ID que a identifica para sempre.

O segundo momento é voltar ao jogo depois de uma atualização. O save abre, a espada ainda está lá e a vila libertada continua libertada. Isso serve o **Pilar 4 (A Strada lembra)**: a memória do mundo só vale se sobreviver ao tempo.

O que essa fantasia exige do resto do design: IDs que nunca mudam (Core Rules 2 e 3), uma tabela de apelidos para quando algo for renomeado (regra 9) e validação que impeça dois itens com o mesmo ID (regra 7).

*Alternativas consideradas e descartadas:* "balanceamento vivo" (ajustar números sem reiniciar) é real, mas é uma fantasia do desenvolvedor, não do jogador, e foi para Tuning Knobs e Debug (56). "Mundo enorme e variado" foi descartada porque o banco não cria variedade: ele guarda o que foi desenhado à mão.

## Detailed Design

### Core Rules

**Visão das lentes (aplicadas por Igris, sem agentes):**
- *systems-designer:* o perigo de um banco central é virar um "deus-objeto" que todos editam e que conhece todos os sistemas. Solução: o banco conhece só o **contrato comum** e cada sistema registra o seu tipo de definição. Os IDs precisam ser legíveis por pessoas, porque aparecem em logs, eventos do mundo (8) e saves (9).
- *gameplay-programmer:* consulta por ID em tempo constante, sem busca linear, porque combate e IA perguntam ao banco durante a luta. Definições **somente leitura** em tempo de jogo: se um sistema pudesse alterar a definição da espada, todas as espadas mudariam juntas. O estado de uma instância (a memória de uma arma, sistema 40) mora no sistema dono, nunca na definição.
- *engine-programmer:* separar **metadados** (leves, todos carregados no boot) de **assets pesados** (malha, textura, som, referenciados e carregados sob demanda pelo dono ou pelas zonas). A referência da engine recomenda Addressables, não Resources. No Editor, alterar uma definição durante o Play Mode grava no asset, o que é bom para ajuste fino e perigoso se ninguém perceber.
- *Tensão decidida (delegada a Igris):* **esquema descentralizado** (cada sistema dono define os campos do seu tipo) em vez de um esquema central único. Assim o banco não precisa mudar a cada sistema novo, e cada GDD dono continua sendo a fonte da verdade dos seus números.

**Regras:**

1. **Definição.** Todo conteúdo nomeado do jogo é uma definição: um registro de dados feito à mão, versionado no Git como asset de texto. Ele carrega o **contrato comum**:
   - `id`: identificador estável (regra 2);
   - `tipo`: um dos tipos registrados (regra 5);
   - `chave_nome`: chave de localização do nome exibido; o texto fica na tabela de localização, não na definição;
   - `tags`: lista de rótulos usados por regras sistêmicas (ex.: `arma.espada`, `elemento.fogo`), também registrados como IDs;
   - `versao_dados`: inteiro que sobe quando a definição muda de forma que afete saves;
   - campos específicos do tipo, definidos pelo GDD dono.
2. **Formato do ID.** Minúsculas, sem acento, `tipo.nome` com `_` entre palavras e `.` entre níveis. Exemplos: `item.espada_longa_ferro`, `ator.chefe_arena`, `acao.guerreiro.fraco_1`, `evento.vila_libertada.pedravelha`. O prefixo é sempre o tipo. Tamanho máximo: 64 caracteres.
3. **ID nunca muda e nunca é reaproveitado.** Corrigir um nome exibido muda só a chave de localização. Se for preciso trocar o ID (mudança de conceito), cria-se uma definição nova e o ID antigo entra na **tabela de apelidos** (regra 9). Um ID apagado entra na lista de **IDs aposentados** e nunca volta a ser usado.
4. **Somente leitura em tempo de jogo.** Nenhum sistema altera uma definição durante o jogo. O que varia por instância (memória de arma, munição, estado de missão) mora no sistema dono, que referencia a definição pelo ID.
5. **Tipos registrados.** Cada sistema dono registra o seu tipo: prefixo de ID, campos e regras de validação próprias. **Tipos do MVP:** `item` (35, 36, 37), `ator` (identidade, 20, 21, 58), `arquetipo` (IA 20), `chefe` (fases e drops, 21), `locomocao` (3), `golpes` (conjunto armado ou desarmado, 12), `atributos` (ficha de jogador ou inimigo, 58, com inventário inicial do 35), `acao` (4 para os campos de reprodução; 5 para as janelas; 12 e 13 para os golpes), `atributo` (chave individual, 58), `tag` (comum), `som` e `vfx` (52, 10: IDs de evento de áudio e efeito, não os arquivos), `config` (configurações de sistemas de jogo). Exceção: a configuração do Bootstrap (59) e a do próprio banco são lidas por referência direta, fora do catálogo, porque são necessárias antes de o banco existir (decisão do GDD do 59). **A partir do Vertical Slice:** `magia` (22), `efeito` (17), `evento` (8), `npc` e `dialogo` (47), `missao` (46), `receita` (38), `zona` (7).
6. **Referências por ID.** Uma definição que aponta para outra (o chefe que deixa cair uma arma, a arma que usa um conjunto de golpes) guarda o ID da outra, nunca uma cópia dos dados dela. Chaves locais como `arma.espada` em listas de tags ou `impacto.metal.ponto_fraco` no pedido do Impacto (18) são expandidas uma única vez pelo sistema dono antes de validar ou consultar. Exemplos de IDs completos são `tag.arma.espada`, `vfx.impacto.metal.ponto_fraco` e `som.impacto.metal.ponto_fraco`.
7. **Validação bloqueia o build.** Antes de todo build, e sob demanda no Editor, o banco valida todas as definições. Qualquer **erro** bloqueia o build: ID duplicado, ID fora do formato, ID aposentado reutilizado, referência para um ID inexistente, tipo não registrado, campo obrigatório vazio, valor fora da faixa que o GDD dono declarou. **Avisos** não bloqueiam: chave de localização sem texto, tag registrada que ninguém usa, definição que nenhuma outra referencia.
8. **Catálogo no boot.** O Bootstrap (59) inicializa o banco primeiro. O banco carrega os **metadados** de todas as definições e monta o catálogo indexado por ID. Depois disso, qualquer consulta por ID responde na hora, sem carregar nada do disco. **Assets pesados** (malha, textura, áudio, animação) não entram no catálogo: a definição guarda uma referência a eles, e quem carrega e descarrega é o sistema dono ou o Carregamento de zonas (7).
9. **Tabela de apelidos.** Para cada ID que mudou, um registro `id_antigo → id_novo`. Toda consulta e todo save carregado passam por ela antes do catálogo. Apelidos encadeados (A → B → C) são resolvidos até o fim, com no máximo `max_cadeia_apelidos` saltos.
10. **Consulta segura.** Pedir um ID que não existe nunca derruba o jogo. A consulta devolve "ausente", registra um erro no log com o ID e quem pediu, e o sistema dono decide o substituto (ver Edge Cases). Em build de desenvolvimento, o Debug (56) mostra o erro na tela.
11. **Consulta por tag e por tipo.** Além do ID, o catálogo responde "todas as definições do tipo X" e "todas com a tag Y". Essas listas são montadas no boot, não a cada pergunta.
12. **Ajuste no Editor.** O asset editável é separado da cópia imutável usada pelo jogo. Durante o Play Mode, o Debug (56) avisa sobre alterações. `recarregar` constrói e valida um catálogo candidato com seus índices e apelidos. Se houver erros, mantém a versão ativa e lista os erros. Se passar, publica a nova versão entre dois passos. Ações em curso retêm a ficha antiga até terminar e as próximas usam a nova. A versão final do jogo não oferece recarga.

### States and Transitions

| Estado | Entra quando | Sai para | Gatilho | O que responde |
|---|---|---|---|---|
| **Não iniciado** | Processo aberto | Pronto | Bootstrap inicia o serviço (primeiro da ordem) e o catálogo é montado | Nada (consulta antes do boot devolve inválido e registra "consulta antes do boot") |
| | | Falhou | Erro de carga, manifesto ausente, catálogo corrompido ou vazio | — |
| **Pronto** | Catálogo montado | (permanente até fechar o jogo) | — | Consultas por ID, tipo e tag |
| **Falhou** | Erro na carga | — | — | Nada; o Bootstrap vai para o estado Erro ("Falha ao iniciar: Banco de dados") |

São três estados (ADR-004 §5b); a montagem do catálogo acontece dentro da transição Não iniciado → Pronto, sem estado "Carregando" observável *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.

A validação (regra 7) não é um estado em tempo de jogo: roda no Editor e no build. Um build que passou pela validação nunca chega ao jogador com um ID duplicado.

### Interactions with Other Systems

| Sistema | O que entra no banco | O que sai do banco | Dono da interface |
|---|---|---|---|
| Bootstrap (59) | Ordem de inicialização (primeiro serviço); asset de configuração do banco, por referência direta | Estado Pronto ou Falhou | 59 (ordem); 6 (contrato do serviço) |
| Atributos (58) | Tipo `atributo`; campos de atributos base em `ator` | Definições por ID | 58 (esquema); 6 (regras) |
| Inventário (35), Equipamento (36), Loot (37) | Tipo `item` e os seus campos | Definição do item por ID; listas por tag (ex.: todas as armaduras de peito) | 35/36 (esquema); 6 (regras) |
| Controlador de animação (4) | Campos de reprodução de `acao` (clipe, mistura, eventos de quadro, root motion) | Definição da ação por ID | 4 (esquema de reprodução); 6 (regras) |
| Frame data (5), Ataque (12), Defesa (13) | Tipo `acao` (janelas, cancelamentos, dano base) | Definição da ação por ID | 5 (esquema); 6 (regras) |
| IA (20), Chefes (21) | Campos de comportamento em `ator` | Definição do ator por ID | 20/21 (esquema) |
| VFX (10), Áudio (52) | Tipos `vfx` e `som` (IDs de evento) | Referência do asset pesado para o dono carregar | 10/52 |
| Debug (56) | — | Listas por tipo para spawn; aviso de definição alterada no Play Mode | 6 |
| Estado do mundo (8, VS) | Tipo `evento` | IDs de evento válidos (TD B1: chaves de evento são IDs em dados) | 8 (esquema); 6 (regras) |
| Save/load (9, VS) | — | Tabela de apelidos e lista de aposentados para migrar saves antigos | 6 (tabela); 9 (migração) |
| Localização (via Configurações 53, VS) | Tabela de textos por `chave_nome` | — | 6 (chaves); localização (textos) |

## Formulas

O banco não tem regras de balanceamento: os números de cada tipo são dos GDDs donos. As fórmulas aqui são **orçamentos** que mantêm o catálogo barato à medida que o conteúdo cresce, região por região.

### F1. Memória dos metadados do catálogo

The mem_catalogo formula is defined as:

`mem_catalogo = n_defs × tam_medio_def × (1 + fator_indices)`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| n_defs | int | 1–20 000 | calculated | Número de definições no catálogo |
| tam_medio_def | float (KB) | 0.5–16 | calculated (medido no build) | Tamanho médio dos metadados de uma definição, sem assets pesados |
| fator_indices | float | 0.1–0.5 | calculated | Custo extra dos índices por ID, tipo e tag |
| teto_mem_catalogo | float (MB) | 64 | data file | Orçamento de memória do catálogo |

**Output Range:** MVP ≈ 150 definições × 4 KB × 1.3 ≈ **0.8 MB**. Vertical Slice ≈ 2 000 × 4 KB × 1.3 ≈ **10 MB**. Visão completa, estimativa ≈ 10 000 × 4 KB × 1.3 ≈ **52 MB**, ainda abaixo do teto. Por que 64 MB: é pouco diante da RAM de um notebook de jogo, e acima disso o sinal é de que assets pesados vazaram para os metadados.
**Example:** 2 000 definições, 4 KB cada, índices em 30% → 2 000 × 4 × 1.3 = 10 400 KB ≈ **10.2 MB** ≤ 64 MB.
**Boundaries checados:** n_defs = 0 → o banco trata um catálogo vazio como corrompido e vai para Falhou (um jogo sem nenhuma definição não tem o que jogar). tam_medio_def alto (16 KB) com 20 000 definições dá 416 MB: estoura o teto e é exatamente o caso que o aviso de build pega.

### F2. Tempo de montagem do catálogo no boot

The t_catalogo formula is defined as:

`t_catalogo = t_fixo + n_defs × t_por_def`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| t_fixo | float (ms) | 10–200 | calculated (medido) | Custo de abrir o catálogo, independente do tamanho |
| t_por_def | float (ms) | 0.05–1.0 | calculated (medido) | Carga e indexação de uma definição |
| meta_t_catalogo | float (s) | 1.0 | data file | Orçamento do boot do banco |

**Output Range:** MVP ≈ 50 + 150 × 0.2 = **80 ms**. Vertical Slice ≈ 50 + 2 000 × 0.2 = **450 ms**. Visão completa ≈ 2.05 s, acima da meta, o que sinaliza a hora de carregar os metadados por região em vez de todos no boot (questão aberta).
**Example:** 2 000 definições a 0.2 ms → 0.05 + 0.4 = **0.45 s** ≤ 1.0 s.

### F3. Custo de consulta por quadro

The custo_consultas formula is defined as:

`custo_consultas = n_consultas_quadro × t_consulta`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| n_consultas_quadro | int | 0–500 | calculated | Consultas por ID num quadro (pico: luta em grupo) |
| t_consulta | float (µs) | 0.1–2 | calculated (medido) | Uma consulta por ID ou apelido, já em memória |
| teto_consultas_quadro | float (ms) | 0.1 | data file | Orçamento do banco por quadro, de 16.7 ms a 60 fps |

**Output Range:** pico de 500 consultas × 1 µs = **0.5 ms**, acima do teto. Por isso os sistemas devem **guardar a definição** ao criar a instância, e não consultar a cada quadro. Com esse cuidado, o normal fica abaixo de 50 consultas × 1 µs = 0.05 ms.
**Example:** 8 inimigos com guarda da definição → só consultas de eventos (~20 por quadro) × 1 µs = **0.02 ms**.

### F4. Cadeia de apelidos

`saltos(id) ≤ max_cadeia_apelidos`; ciclo na cadeia = erro de validação

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| saltos(id) | int | 0–max | calculated | Quantos apelidos até chegar a um ID vivo |
| max_cadeia_apelidos | int | 8 | constant | Teto. Uma cadeia longa assim indica que algo devia ter sido consolidado |

**Output Range:** 0 (o ID está vivo) até 8. **Example:** `item.espada_ferro → item.espada_longa_ferro` → 1 salto.

*Lente systems-designer aplicada:* nenhum laço de realimentação; nenhum valor ilimitado; o único limite perigoso (F1 com assets vazando para os metadados) é pego pelo aviso de build.

## Edge Cases

**IDs e validação**
- **Se duas definições têm o mesmo ID**: erro de validação, build bloqueado, e a mensagem lista os dois caminhos de arquivo. Nunca vale "o último carregado vence".
- **Se uma definição reutiliza um ID aposentado**: erro de validação, build bloqueado. Um ID aposentado pode estar num save antigo, e reaproveitá-lo faria o save abrir com o item errado.
- **Se uma definição referencia um ID que não existe**: erro de validação, build bloqueado, com o caminho de quem referencia e o ID faltante.
- **Se a tabela de apelidos tem um ciclo (A → B → A)**: erro de validação, build bloqueado.
- **Se um apelido aponta para um ID aposentado**: erro de validação. O apelido precisa apontar para um ID vivo.
- **Se o GDD dono não declarou faixa para um campo**: a validação só checa o tipo do campo, e o aviso "campo sem faixa declarada" fica no relatório.

**Em tempo de jogo**
- **Se um sistema pede um ID inexistente** (só possível se a validação foi pulada, por exemplo num ajuste no Editor): a consulta devolve "ausente" e o log registra o ID e quem pediu. O dono decide o substituto. Regra por tipo no MVP: `item` → não aparece (o drop some, com log); `ator` → não nasce; `acao` → a ação não executa e o ator volta ao estado neutro; `som`/`vfx` → silêncio ou nada visível. Nunca um objeto genérico no lugar, que poderia ser confundido com conteúdo real.
- **Se alguém consulta antes do banco ficar Pronto**: devolve "ausente" e registra "consulta antes do boot", sempre um erro de programação. A ordem do Bootstrap (59) existe para isso não acontecer.
- **Se um sistema tenta alterar uma definição em tempo de jogo**: em build de desenvolvimento, erro no log e a alteração é recusada. Em release, as definições já são somente leitura.
- **Se uma definição é alterada durante o Play Mode no Editor**: o Debug mantém o aviso de edição até o fim do Play Mode. O jogo só usa a mudança após recarga validada (regra 12).

**Saves e versões (a partir do Vertical Slice)**
- **Se um save traz um ID com apelido**: o apelido é resolvido ao carregar e o save passa a usar o ID novo na próxima gravação.
- **Se um save traz um ID aposentado sem apelido**: o item ou registro é removido ao carregar, com registro no log de migração. O Save/load (9) decide se o jogador é avisado e se recebe compensação. O banco só informa "aposentado".
- **Se um save traz `versao_dados` maior que a do jogo** (save de uma versão mais nova num jogo mais velho): o banco informa a diferença e o Save/load (9) recusa o save com uma mensagem clara. Nunca carrega pela metade.

**Localização**
- **Se a chave de nome não tem texto no idioma ativo**: mostra o texto em português do Brasil (idioma base). Se nem o pt-BR existe, mostra a própria chave entre colchetes, só em build de desenvolvimento. A validação já avisa disso antes.

## Dependencies

**Upstream (este sistema depende de):** nenhum. É inicializado pelo Bootstrap (59) como primeiro serviço. A relação é de inicialização, não de dados: a configuração do Bootstrap e a do banco são lidas por referência direta, fora do catálogo.

**Downstream (dependem deste sistema):**

| Sistema | Tipo | Interface |
|---|---|---|
| Bootstrap (59) | Obrigatória (inversa) | O banco é o primeiro serviço que o Bootstrap inicializa; a configuração do Bootstrap não passa pelo banco |
| Atributos (58) | Obrigatória | Tipo `atributo`; atributos base dos atores |
| Inventário (35) | Obrigatória | Definições de `item` |
| Equipamento modular (36) | Obrigatória | Definições de `item` (peças, espaços, referências de malha) |
| Loot (37) | Obrigatória | Definição do drop do chefe (ID do item) |
| Controlador de animação (4) | Obrigatória | Campos de reprodução de `acao` |
| Frame data (5), Ataque (12), Defesa (13) | Obrigatória | Tipo `acao` |
| IA (20), Chefes (21) | Obrigatória | Tipo `ator` |
| VFX (10), Áudio (52) | Obrigatória | Tipos `vfx` e `som` (IDs de evento) |
| Debug (56) | Obrigatória | Listas por tipo; aviso de alteração no Play Mode |
| Estado do mundo (8, VS) | Obrigatória | Tipo `evento` |
| Save/load (9, VS) | Obrigatória | Tabela de apelidos, IDs aposentados, `versao_dados` |
| Efeitos de estado (17), Magia (22), Interação (27), XP (28), Diálogo (47) e demais do VS | Obrigatória | Tipos próprios registrados |

**Bidirecionalidade:** o índice já lista o Banco de dados em "Depends On" para 58, 35, 56, 36, 12, 8, 27, 22, 17, 28 e 47. Faltam 5, 10, 13, 20, 21, 37, 52 e 9, que devem citá-lo nos seus GDDs. O Bootstrap (59) já cita o 6 como dependência suave.

## Tuning Knobs

O banco quase não tem knobs de jogo: os números do jogo moram nas definições, e quem os ajusta são os GDDs donos. Os knobs aqui são orçamentos e limites técnicos, todos no asset de configuração do banco (lido por referência direta, regra 5).

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| teto_mem_catalogo | 64 MB | 32–128 MB | Esconde assets pesados vazando para os metadados | Aviso de build falso com conteúdo legítimo | F1 |
| meta_t_catalogo | 1.0 s | 0.5–2.0 s | Boot lento sem aviso | Aviso de build falso | F2; tempo de Inicialização do Bootstrap (59) |
| teto_consultas_quadro | 0.1 ms | 0.05–0.5 ms | Consultas a cada quadro passam despercebidas | Aviso falso em luta de grupo | F3 |
| tamanho_max_id | 64 caracteres | 32–128 | IDs ilegíveis em logs | IDs truncados e pouco descritivos | Regra 2 |
| idioma_base | pt-BR | id de idioma | — | — | Localização (53). **Só documental:** a fonte única do idioma base é o `FallbackCode` dos locales (ADR-013); este knob não é lido pelo código *(alinhado em 2026-12-25 às decisões do lote pós-stories)* |

`max_cadeia_apelidos` (8) é constante, não knob: aumentá-lo só esconderia uma tabela de apelidos que precisa de limpeza.

## Visual/Audio Requirements

Categoria Core, sem retorno visual próprio ao jogador: **nenhum requisito visual ou sonoro**. O banco só guarda IDs de eventos de áudio e de efeito. O que cada um parece e soa é do Áudio (52) e do VFX (10).

## Game Feel

Não se aplica diretamente. O efeito indireto no feel é a regra de guardar a definição ao criar a instância (F3), para que nenhuma consulta ao banco custe quadros no meio de uma luta.

## UI Requirements

Nenhuma interface para o jogador. **Ferramenta interna (Editor):** relatório de validação com erros e avisos, cada um com o caminho do arquivo e um clique que abre a definição. Fica no assembly só de Editor, como a ferramenta de frame data (TD A5). Em build de desenvolvimento, o Debug (56) mostra os erros de "ID ausente" na tela.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Inicialização como primeiro serviço; configuração do 59 fora do catálogo | Bootstrap e estados de jogo (59) | Ordem de serviços, estado Erro | Designed (2026-12-24) |
| Esquemas de `item` | Inventário (35), Equipamento (36), Loot (37) | Campos do item | 35, 36 e 37 Designed (2026-12-24) |
| Esquema de `acao` | Frame data (5) | Janelas e cancelamentos | Designed (2026-12-24) |
| Esquema de `atributo` e atributos base | Atributos (58) | Campos | Designed (2026-12-24); tipos novos usados pelos GDDs do MVP: `atributo`, `atributos`, `arquetipo`, `chefe`, `golpes`, `locomocao`, `controle`, `som` |
| Chaves de evento como IDs em dados | Estado do mundo (8); nota TD B1 no índice | Tipo `evento` | GDD não escrito |
| Migração de save | Save/load (9) | Apelidos e aposentados | GDD não escrito |
| "Sem loot aleatório nem afixos" | Conceito, Anti-Pillars | Itens feitos à mão | Aprovado |
| Valores data-driven | `.claude/docs/coding-standards.md` | Padrão do projeto | Vigente |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = teste automatizado; **[Build]** = verificado no pipeline de build. Não há critério visual: o banco não tem tela para o jogador.

**Validação (regras 2, 3, 6, 7, 9)**
1. **[Auto]** **GIVEN** duas definições com `item.espada_longa_ferro`, **WHEN** a validação roda, **THEN** ela retorna erro "ID duplicado" com os dois caminhos de arquivo.
2. **[Auto]** **GIVEN** os IDs `Item.Espada`, `item.espada longa`, `item.espáda` e um ID de 65 caracteres, **WHEN** a validação roda, **THEN** cada um gera erro de formato. `item.espada_longa_ferro` passa.
3. **[Auto]** **GIVEN** um ID na lista de aposentados, **WHEN** uma definição nova usa esse ID, **THEN** a validação retorna erro "ID aposentado reutilizado".
4. **[Auto]** **GIVEN** `ator.chefe_arena` cujo drop aponta para `item.inexistente`, **WHEN** a validação roda, **THEN** ela retorna erro de referência com o caminho do chefe e o ID faltante.
5. **[Auto]** **GIVEN** os apelidos A → B e B → A, **WHEN** a validação roda, **THEN** ela retorna erro de ciclo. **GIVEN** uma cadeia de 9 saltos, **THEN** erro de cadeia longa (F4). **GIVEN** uma de 8, **THEN** passa.
6. **[Build]** **GIVEN** qualquer erro de validação, **WHEN** o build é iniciado, **THEN** o build falha antes de compilar o player e o relatório lista os erros. **GIVEN** só avisos, **THEN** o build continua.

**Catálogo e consulta (regras 4, 5, 8, 10, 11)**
7. **[Auto]** **GIVEN** o catálogo Pronto, **WHEN** se consulta `item.espada_longa_ferro`, **THEN** volta a definição com todos os campos do contrato comum preenchidos.
8. **[Auto]** **GIVEN** o catálogo Pronto, **WHEN** se consulta `item.nao_existe`, **THEN** volta "ausente", o jogo não lança exceção e o log registra o ID e quem pediu.
9. **[Auto]** **GIVEN** o banco ainda não inicializado, **WHEN** um sistema consulta qualquer ID, **THEN** volta "ausente" com o log "consulta antes do boot".
10. **[Auto]** **GIVEN** o apelido `item.espada_ferro → item.espada_longa_ferro`, **WHEN** se consulta `item.espada_ferro`, **THEN** volta a definição de `item.espada_longa_ferro`.
11. **[Auto]** **GIVEN** 3 itens com a tag `arma.espada` e 2 sem, **WHEN** se consulta pela tag, **THEN** voltam exatamente os 3. **WHEN** se consulta pelo tipo `item`, **THEN** voltam os 5.
12. **[Auto]** **GIVEN** um build de desenvolvimento, **WHEN** um sistema tenta alterar um campo de uma definição em tempo de jogo, **THEN** a alteração é recusada e há erro no log.
13. **[Auto]** **GIVEN** o carregamento do catálogo configurado para falhar, **WHEN** o Bootstrap inicia, **THEN** o banco vai para Falhou e o Bootstrap (59) entra em Erro com "Falha ao iniciar: Banco de dados" (entre sistemas, 6 → 59).

**Orçamentos (F1, F2, F3)**
14. **[Build]** (F1) **GIVEN** o catálogo do MVP, **WHEN** o build mede a memória dos metadados, **THEN** ela fica ≤ 64 MB e o valor aparece no relatório. **GIVEN** um catálogo de teste com 20 000 definições de 16 KB, **THEN** o build emite o aviso de teto.
15. **[Auto]** (F2) **GIVEN** um catálogo de teste com 2 000 definições, **WHEN** o banco monta o catálogo na máquina de referência (RTX 4050 Laptop), **THEN** t_catalogo ≤ 1.0 s, registrado no log de boot.
16. **[Auto]** (F3) **GIVEN** 1 000 consultas por ID seguidas, **WHEN** medidas, **THEN** o tempo médio por consulta ≤ 2 µs.

**Localização**
17. **[Auto]** **GIVEN** uma definição cuja `chave_nome` não tem texto em inglês, **WHEN** o idioma ativo é inglês, **THEN** o nome aparece em pt-BR. **GIVEN** que nem pt-BR existe, **THEN** a validação já tinha emitido o aviso e o build de desenvolvimento mostra `[chave]`.

**Integração e recarga**
18. **[Build]** Validar `atributos.jogador.guerreiro` com `item.espada`, `golpes.espada`, `golpes.desarmado` e respectivas ações `acao.*`, um `chefe.*` ligado a `arquetipo.*`, ficha e `locomocao.*`, e eventos `vfx.*` e `som.*` de impacto. Todos devem resolver com esquemas válidos. Trocar o prefixo de um conjunto para um tipo desconhecido deve bloquear o build.
19. **[Auto]** Alterar uma ação durante um golpe. Uma recarga inválida mantém a ficha e os índices anteriores. Corrigir e recarregar preserva o golpe em curso e muda a próxima execução.

*Lacunas apontadas pela lente QA:* a migração de save (apelidos e aposentados num save real) só é testável com o Save/load (9) no Vertical Slice; o comportamento de substituição por tipo (Edge Cases) é verificado nos GDDs donos.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Formato físico das definições (ScriptableObject por definição, tabelas, ou os dois) e catálogo via Addressables. | `/architecture-decision` (ADR do banco) | Antes do código do MVP |
| Carregar os metadados por região em vez de todos no boot, quando F2 passar da meta (estimado só na visão completa). | technical-director | Quando o catálogo passar de ~4 000 definições |
| Ferramenta de edição em massa (planilha ↔ definições) para balanceamento: vale o custo? | Victor + Igris | Depois do Nível 0, se ajustar uma a uma ficar lento |
| A referência da engine não tem `modules/core.md`: o comportamento de ScriptableObject alterado no Play Mode e a API de Addressables no 6.7 não foram confirmados contra a versão fixada. | technical-director | No ADR do banco |
| Prefixos de tipo do Vertical Slice (`magia`, `efeito`, `evento`...) são provisórios até os GDDs donos. | GDDs donos | Ao escrever cada um |
