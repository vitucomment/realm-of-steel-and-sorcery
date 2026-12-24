# Debug e balanceamento

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "A fluidez vem de cancelamentos desenhados" (desenhar exige ver os quadros)
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; ferramenta interna, fora do build final; é o que torna o playtest do Nível 0 produtivo)

## Summary

Ferramentas internas para testar e ajustar o combate. Só existe em build de desenvolvimento e no Editor. No MVP: **console** de comandos (criar inimigo, dar item, modo deus, imortalidade, câmera lenta, recarregar dados), **painéis** de leitura (linha do tempo do Frame data, ficha de atributos, log de acertos, input, locomoção) e **sobreposições** em cena (hitboxes, janelas, cápsulas, setas). Lê os sistemas pelas mesmas interfaces que o jogo usa e escreve só por canais declarados (fonte "debug", pedido de pausa "debug", multiplicador de debug do tempo).

> **Quick reference** — Layer: `Core` · Priority: `MVP` · Key deps: `Frame data (5); Banco de dados (6); Bootstrap (59)`

## Overview

O Debug e balanceamento é a bancada do Nível 0. A hipótese do MVP é que o combate é divertido; ela só se testa ajustando quadros, danos e velocidades enquanto se joga. Este sistema dá três coisas:

1. **Console.** Uma linha de comando aberta pela tecla ` (crase) ou F1, com o mapa de debug do Input (1). Comandos para criar e remover atores, dar itens, ligar modo deus, deixar um ator imortal, mudar a escala de tempo de debug, recarregar as definições do Banco (6) sem sair do Play Mode e teleportar.
2. **Painéis.** Janelas sobrepostas que leem os sistemas pelas suas interfaces públicas: linha do tempo de ações por ator (Frame data 5), ficha de atributos e modificadores (58), log do pipeline de acerto (15), estado do input (1), estado da locomoção (3), estado de jogo e pedidos de pausa (59), orçamento de VFX (10).
3. **Sobreposições em cena.** Desenhos no mundo: hitboxes ativas, janelas do ator selecionado, cápsulas de colisão, setas de intenção e velocidade, alvo travado, raios de lock-on.

O sistema não muda regras. Onde ele escreve em outros sistemas, usa canais que esses sistemas declararam: modificadores com fonte "debug" nos Atributos (58), pedido de pausa com motivo "debug" e o multiplicador de debug do tempo no Bootstrap (59), imortalidade no Dano (15), troca de alvo de seguimento na Câmera (2). Nada disso existe no build final: o código fica num assembly incluído só em builds de desenvolvimento e no Editor.

## Player Fantasy

O jogador final nunca vê este sistema. A fantasia é de **Victor como designer**: ver o golpe do chefe em câmera lenta, com a janela de parry desenhada sobre o corpo, mudar o início do cancelamento de defesa do forte de 32 para 28 quadros, recarregar e sentir a diferença na tentativa seguinte, sem parar o jogo. O ajuste fino do combate deixa de ser chute.

Serve o **Pilar 2 (Golpe com peso)** como ferramenta: "A fluidez vem de cancelamentos desenhados." Desenhar quadros exige vê-los.

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Lente Foundation:
- *systems-designer:* o Debug é um cliente comum das interfaces dos sistemas; nunca acessa campos internos. Se um painel precisa de um dado que não é público, o dono do dado acrescenta a leitura.
- *tools-programmer:* assembly só de desenvolvimento; painéis em UI Toolkit de runtime (sobreposição) e gizmos para cena; comandos registrados por atributo, com ajuda automática.
- *gameplay-programmer:* recarregar dados em Play Mode é o comando mais valioso. Fichas de ação recarregadas só valem para ações iniciadas depois da recarga.
- *Tensões decididas (delegadas a Igris):* (1) **Recarga a quente das definições** no MVP (essencial para o ajuste). (2) **Sem gravação e repetição de input no MVP** (útil para testes automatizados, mas é custo de ferramenta; entra se os testes de combate pedirem). (3) **Comandos de trapaça não existem no build final**, nem escondidos.

### Core Rules

1. **Só desenvolvimento.** Todo o código fica num assembly com restrição de definição de build de desenvolvimento e Editor. O build final não contém o console, os painéis nem os comandos.
2. **Mapa de debug.** O Input (1) tem o mapa `debug`, ligado pelo Bootstrap (59) em build de desenvolvimento junto do mapa ativo. Teclas: ` ou F1 abre o console; F2 alterna painéis; F3 alterna sobreposições; F4 pausa por debug; F5 avança um passo sob pausa exclusiva de debug.
3. **Console.** Abrir o console pede pausa com motivo "debug" ao Bootstrap (opção `pausar_no_console`, padrão ligada) e liga o mapa de interface para digitar. Comandos do MVP:

   | Comando | Efeito | Canal usado |
   |---|---|---|
   | `criar <ator_id> [n]` | Cria n atores pela definição, à frente do jogador | Fábrica de atores (20/21) |
   | `remover alvo` / `remover todos` | Remove o alvo travado ou todos os inimigos | Fábrica de atores |
   | `dar <item_id> [q]` | Adiciona ao inventário com origem "debug" | Inventário (35) |
   | `deus` | Jogador imortal (vida não desce de 1) | Dano (15), regra 13 |
   | `imortal alvo` | Alvo travado imortal | Dano (15) |
   | `mod <chave> <op> <valor>` | Modificador com fonte "debug" no jogador ou no alvo | Atributos (58) |
   | `tempo <0.05–4>` | Multiplicador de debug da escala de tempo | Bootstrap (59), F1 |
   | `recarregar` | Recarrega as definições do Banco a partir dos arquivos | Banco de dados (6) |
   | `ir <x> <y> <z>` | Teleporta o jogador | Locomoção (3) |
   | `ia <ligar/desligar>` | Congela a decisão da IA (atores parados em Livre) | IA (20) |
   | `recarregar_arena` | Recarrega a arena do zero | Bootstrap (59) |
   | `ajuda [comando]` | Lista comandos | — |

4. **Painéis.** Cada painel lê um sistema por uma interface de leitura que o próprio sistema publica (view model de debug). Painéis do MVP: Frame data (linha do tempo por ator, buffer, último pedido aceito ou descartado; UI Requirements do 5), Atributos (ficha com parcelas), Acertos (últimos 50 acertos com estágios e termos de F1 do 15), Input (esquema, intenção, gestos, pedidos), Locomoção (regime, velocidade), Estado de jogo (estado, pedidos de pausa, escala de tempo), VFX (custo e instâncias), Desempenho (ms por sistema).
5. **Sobreposições.** Gizmos desenhados no mundo: hitboxes ativas (magenta quando ativas, cinza quando fora da janela), janelas do ator selecionado como faixa sobre a cabeça, cápsulas, setas de intenção e velocidade, alvo travado e raio de lock-on. Cores fora da paleta reservada do combate (nada de vermelho de imbloqueável nem branco-frio de parry, para não confundir com sinais reais): hitbox em magenta, janelas em ciano.
6. **Selecionar ator.** Com as sobreposições ligadas, o alvo travado é o ator selecionado; sem trava, o jogador.
7. **Recarga a quente.** `recarregar` relê as definições, roda a validação do Banco (6) e, se passar, troca o catálogo. Ações em curso terminam com a ficha antiga; ações iniciadas depois usam a nova. Se a validação falha, nada muda e o console mostra os erros.
8. **Passo a passo.** F5 solicita ao Bootstrap (59) um passo de simulação de 1/60 s em Jogando sob pausa exclusiva de debug. A escala contínua permanece em zero e o input de gameplay continua bloqueado. Outro motivo de pausa ou mudança de estado descarta o pedido sem acumular passos.
9. **Log.** Erros e avisos que os outros sistemas mandam ao Debug (ID inexistente, intenção inválida, saída da área jogável) aparecem no console e no log do Unity, com o sistema de origem.
10. **Custo.** Com painéis e sobreposições desligados, o Debug não custa nada além da leitura do mapa de teclas. Ligados, até `teto_debug` ms por quadro (fora do orçamento do jogo).
11. **Sem estado estático.** Serviço criado pelo Bootstrap (último na ordem, só em desenvolvimento).

### States and Transitions

| Estado | Entra quando | Sai para | Efeito |
|---|---|---|---|
| Inativo | Nascimento; painéis e console fechados | Console aberto, Painéis, Sobreposições | Só escuta F1–F5 |
| Console aberto | ` ou F1 | Inativo (fechar) | Pausa "debug" (se ligada); mapa de interface |
| Painéis / Sobreposições | F2 / F3 | Inativo (alternar) | Leitura por quadro; podem ficar abertos juntos |
| Passo a passo | F4 (pausa debug) | Jogo normal (F4 de novo) | F5 solicita 1 passo sob pausa exclusiva de debug |

### Interactions with Other Systems

| Sistema | Entra no 56 | Sai do 56 | Dono da interface |
|---|---|---|---|
| Bootstrap (59) | Estado de jogo; mapa de debug ligado | Pausa "debug"; multiplicador de tempo; recarga da arena | 59 |
| Input (1) | Mapa de debug | — | 1 |
| Frame data (5) | View model de debug | Passo único | 5 |
| Banco de dados (6) | Validação | Recarga do catálogo | 6 |
| Atributos (58) | Ficha com parcelas | Modificadores fonte "debug" | 58 |
| Dano (15) | Log de acertos | Imortalidade | 15 |
| Inventário (35) | Lista | `dar` com origem "debug" | 35 |
| Locomoção (3) | Regime e velocidade | Teleporte | 3 |
| IA (20), Chefes (21) | Estado da IA | Criar/remover; congelar | 20/21 |
| Câmera (2) | Alvo travado | Troca do alvo de seguimento (câmera livre) | 2 |
| VFX (10) | Custo e instâncias | — | 10 |

## Formulas

### F1. Avanço por passo

The passo_debug formula is defined as:

`Δt_passo = 1 / taxa_referencia = 1/60 s` de tempo de jogo por pedido de F5 aceito pelo Bootstrap, zero quando recusado

**Example:** Sob pausa exclusiva de debug, sem hit-stop e com ação a 1×, F5 três vezes avança 3 quadros de referência; uma janela [30, 32] fica visível em exatamente 3 apertos a partir do quadro 29.

### F2. Teto de custo do Debug

The custo_debug formula is defined as:

`custo_debug ≤ teto_debug = 2,0 ms` por quadro com todos os painéis e sobreposições ligados e 20 atores; `0,01 ms` com tudo desligado.

**Example:** 20 atores com hitboxes, janelas e setas desenhadas → ≤ 2,0 ms. O Desempenho mede o jogo com o Debug desligado (o teto não entra no orçamento de 16,7 ms).

## Edge Cases

- **Se `criar` recebe um ID inexistente**: o console mostra "ID não encontrado" e sugere IDs próximos (busca por prefixo).
- **Se `recarregar` muda a duração de uma ação em curso**: a ação termina com a ficha antiga (regra 7). Nenhuma janela some no meio.
- **Se `recarregar` falha na validação**: catálogo antigo mantido; erros listados.
- **Se `tempo 0.05` e uma pausa estão ativos**: a pausa vence (F1 do Bootstrap: pausas > 0 → 0).
- **Se o console é aberto durante Derrota ou Carregando**: abre sem pedir pausa (pausa só em Jogando; regra 8 do 59); os comandos que dependem de Jogando respondem "indisponível neste estado".
- **Se `deus` está ligado e o jogador recebe dano letal**: vida 1, sem morte; o log marca "bloqueado por deus".
- **Se `ia desligar` congela um inimigo no meio de uma ação**: a ação termina normalmente; depois o inimigo fica em Livre sem novos pedidos.
- **Se o build final contém referências ao assembly de debug** (erro): a compilação do build final falha (verificação no CI), nunca embute o debug.

## Dependencies

**Upstream:**
- *Obrigatória:* Bootstrap (59), Input (1), Frame data (5), Banco de dados (6).
- *Suave:* Atributos (58), Dano (15), Inventário (35), Locomoção (3), Câmera (2), IA (20), Chefes (21), VFX (10): cada painel ou comando depende do seu sistema, e falta de um sistema desliga só aquele painel.

**Downstream:** nenhum sistema de jogo depende do Debug. Os testes automatizados podem usar os comandos (criar, recarregar) como utilitários.

**Bidirecionalidade:** o índice lista 56 dependendo de Frame data e Banco de dados; devem entrar Bootstrap e Input. Já citam o Debug: 59 (pausa "debug", multiplicador), 1 (mapa de debug), 5 (UI de linha do tempo), 2 (troca de alvo de seguimento), 58 (fonte "debug"), 15 (imortalidade), 35 (`dar`), 3 (teleporte), 10 (painel de custo).

## Tuning Knobs

| Knob | Padrão | Faixa | Efeito |
|---|---|---|---|
| pausar_no_console | ligado | ligado/desligado | Console pausa o jogo |
| teto_debug | 2,0 ms | 1–4 ms | Alerta se o debug passa disso |
| Tamanho do log de acertos | 50 | 10–500 | Memória do painel |
| Cores das sobreposições | magenta / ciano | fora da paleta reservada | Não confundir com sinais reais |

## Visual/Audio Requirements

Visual utilitário, sem seguir a art bible (ferramenta interna), exceto a regra 5: as cores de debug nunca usam as cores reservadas do combate. Sem sons.

## Game Feel

Não se aplica ao jogador final. Para Victor: abrir o console, mudar um número, recarregar e voltar a lutar em menos de 10 s.

## UI Requirements

Console (linha de entrada, histórico, autocompletar por Tab), painéis arrastáveis com transparência, sobreposições em cena. Tudo navegável por teclado. Não precisa de `/ux-design` (ferramenta interna).

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Pausa "debug", multiplicador de tempo | Bootstrap (59) | Regras 2, 3; F1 do 59 | Designed (2026-12-24) |
| Mapa de debug | Input (1) | Regra 2 | Designed (2026-12-24) |
| Linha do tempo, passo | Frame data (5) | Regras 4, 8 | Designed (2026-12-24) |
| Validação e recarga | Banco de dados (6) | Regra 7 | Designed (2026-12-24); recarga validada pela regra 12 do 6 |
| Fonte "debug", imortalidade, `dar`, teleporte | 58, 15, 35, 3 | Regra 3 | Designed (2026-12-24) |
| Fábrica de atores, congelar IA | IA (20), Chefes (21) | Regra 3 | Designed (2026-12-24) |

## Acceptance Criteria

**[Auto]** = PlayMode em build de desenvolvimento; **[Build]** = verificação no build final.

1. **[Build]** **GIVEN** um build final, **THEN** ele não contém o assembly de debug nem os comandos (inspeção do build e busca por símbolos).
2. **[Auto]** **GIVEN** `criar ator.inimigo_comum 3`, **THEN** três inimigos nascem à frente do jogador.
3. **[Auto]** **GIVEN** `deus` e dano letal no jogador, **THEN** vida 1 e nenhuma Derrota.
4. **[Auto]** **GIVEN** `tempo 0.5`, **THEN** a escala de tempo é 0,5; **GIVEN** uma pausa ativa, **THEN** 0.
5. **[Auto]** (regra 7) **GIVEN** uma ação em curso e `recarregar` com uma janela alterada, **THEN** a ação em curso usa a ficha antiga e a próxima ativação usa a nova.
6. **[Auto]** **GIVEN** `recarregar` com uma definição inválida, **THEN** o catálogo não muda e o erro aparece no console.
7. **[Auto]** (F1) **GIVEN** pausa exclusiva de debug no quadro 29, ação a 1× e sem hit-stop, **WHEN** F5 três vezes, **THEN** a ação chega ao quadro 32. Adicionar pausa por perda de foco e repetir mantém o quadro 32, inclusive ao recuperar o foco.
8. **[Auto]** (regra 3) **GIVEN** `mod dano_fisico plano 100` e depois `remover` da fonte "debug", **THEN** o valor volta ao original.
9. **[Auto]** (F2) **GIVEN** tudo desligado, **THEN** custo ≤ 0,01 ms. **GIVEN** tudo ligado com 20 atores, **THEN** ≤ 2,0 ms.
10. **[Play]** Nível 0: Victor muda um número de ficha pelo arquivo, recarrega pelo console e testa de novo em menos de 10 s, sem sair do Play Mode.
11. **[Play]** Inspecionar um ataque imbloqueável. Verificar hitbox magenta na janela ativa e cinza fora dela, com o vermelho reservado ao sinal de combate.

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Gravação e repetição de input para testes de combate. | tools-programmer | Se os testes de combate pedirem |
| Editor visual de linha do tempo das fichas (além do painel de leitura). | tools-programmer | Vertical Slice, se o Inspector ficar lento (Frame data 5) |
| Telemetria de playtest (onde o jogador morre, quanto dura a luta). | analytics-engineer | Antes do playtest externo |
