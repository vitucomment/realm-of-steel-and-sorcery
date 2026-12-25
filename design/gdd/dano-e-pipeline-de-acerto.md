# Dano e pipeline de acerto

> **Status**: Approved (revalidado 2026-12-24)
> **Author**: Victor + Igris (decisões delegadas a Igris em 2026-12-24)
> **Last Updated**: 2026-12-24
> **Last Verified**: 2026-12-24
> **Implements Pillar**: Pilar 2 (Golpe com peso): "Cada ataque e cada feitiço tem animação, compromisso e consequência"
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-12-24 (autoaplicado sob delegação; dano determinístico, sem crítico aleatório; o ponto fraco e o contra-ataque recompensam leitura, servindo a hierarquia maestria > build)

## Summary

Dono do **pipeline de acerto**: todo acerto, de qualquer origem, passa por estágios em ordem fixa (invencibilidade → defesa → dano → postura → efeitos de estado → impacto), cada um podendo encerrar ou modificar o acerto. Calcula o dano de forma determinística (dano do golpe, multiplicadores, defesa plana com piso, resistência, ponto fraco e contra-ataque), tira a vida pelos Atributos (58), decide a **morte** e publica o resultado para HUD, IA e Debug (VFX e áudio do impacto saem do Impacto 18) *(alinhado em 2026-12-25 às decisões do lote pós-stories)*. Genérico por ator; sem crítico aleatório.

> **Quick reference** — Layer: `Core` · Priority: `MVP` · Key deps: `Frame data (5); Atributos (58)` · ⚠ pede ADR crítico do pipeline

## Overview

O Dano e pipeline de acerto é o tribunal que recebe cada golpe que encostou em alguém. Quem detecta o contato é o sistema do golpe (Ataque 12, Magia 22, e no futuro projéteis e agarrões): ele monta um **pacote de acerto** e o entrega. A partir daí, o pacote passa por seis estágios, sempre na mesma ordem (índice de sistemas, nota TD A3):

1. **Invencibilidade** — pergunta ao Frame data (5) se o alvo está numa janela de invencibilidade. Se sim, o acerto acaba ali.
2. **Defesa** — pergunta à Defesa (13) (e, a partir do VS, à Contramágica 23) se o alvo bloqueou ou aparou. Parry encerra o dano; bloqueio reduz.
3. **Dano** — este sistema calcula o dano final e tira a vida do alvo pelos Atributos (58).
4. **Postura** — a Postura (16) aplica o dano de postura ao alvo (ou ao atacante, num parry).
5. **Efeitos de estado** — a partir do VS, os Efeitos de estado (17) aplicam o que o golpe carrega.
6. **Impacto** — o Impacto (18) decide hit-stop, reação e empurrão, e pede efeitos visuais e sonoros.

Depois do sexto estágio, este sistema verifica a **morte**: se a vida do alvo chegou a zero, publica a morte e manda ao Frame data (5) o pedido forçado de maior prioridade. O resultado completo (o "acerto resolvido") é publicado para quem precisa reagir: HUD (50), IA (20), Debug (56), e no futuro bestiário e Nêmesis; VFX (10) e Áudio (52) do impacto saem do Impacto (18) *(alinhado em 2026-12-25 às decisões do lote pós-stories)*.

O dano é **determinístico**: o mesmo golpe no mesmo alvo sob as mesmas condições tira sempre o mesmo valor. Não há crítico por sorte. O multiplicador extra vem de leitura: acertar o **ponto fraco** do chefe (amarelo-quente, art bible) ou acertar o inimigo **durante a preparação ou o golpe dele** (contra-ataque). É a regra que coloca maestria acima de build.

## Player Fantasy

O golpe dói o quanto parece. Um forte na nuca de um inimigo no meio da preparação tira visivelmente mais que um fraco no escudo. O jogador aprende o valor de cada golpe pela barra de vida do inimigo, e o número não mente: nada de "às vezes sai crítico". Quando o golpe largo do chefe acerta, o jogador sabe exatamente por que perdeu aquele pedaço de vida, e sabe o que faria diferente.

O momento de referência: Victor lê a preparação do golpe imbloqueável do chefe, esquiva para o lado e acerta o ponto fraco brilhando nas costas enquanto o chefe ainda se recupera. O hit-stop pesa, a barra cai um terço a mais que o normal, e ele sente que ganhou aquilo.

Serve o **Pilar 2 (Golpe com peso)**: "Cada ataque e cada feitiço tem animação, compromisso e consequência." E a hierarquia dos pilares: **maestria = domínio do combate > build**.

## Detailed Design

**Visão das lentes (aplicadas por Igris, sem agentes).** Linha Combat/damage/health:
- *game-designer:* dano previsível e legível. Recompensas extras só por leitura (ponto fraco, contra-ataque, postura quebrada). Sem crítico aleatório.
- *systems-designer:* um único pipeline, estágios com contrato claro (entra pacote, sai pacote ou "encerrado"); defesa plana com piso para que golpes fracos nunca virem zero; arredondamento único no fim.
- *ai-programmer:* o "acerto resolvido" carrega tudo o que a IA precisa para reagir e aprender (quem, com o quê, resultado da defesa), sem a IA consultar o pipeline.
- *art-director:* sem números flutuantes por padrão (a força se lê pelo corpo, pela barra e pelo hit-stop); números como opção de acessibilidade (Configurações 53, VS). Ponto fraco em amarelo-quente com forma e som (art bible 4.2).
- *Tensões decididas (delegadas a Igris):* (1) **Sem crítico aleatório**, respondendo à pergunta aberta dos Atributos (58). (2) **Morte simultânea do jogador e do chefe = Derrota**: sem vitória póstuma; mais simples e honesto (a troca é rara). (3) **Inimigos não ferem inimigos** no MVP (facções; fogo amigo de magia em área fica para o 22). (4) **Dano de ambiente e de efeito contínuo entra direto no estágio 3**, sem invencibilidade nem defesa.

### Core Rules
1. **Pacote de acerto.** Todo acerto é um pacote com: `atacante` (ator ou nenhum, para ambiente), `alvo`, `origem` (ID da ação e da janela de golpe), `golpe_id` (único por ativação da janela), `tipo_dano` (físico ou elemento), `mult_golpe` (da ficha da ação, ex.: fraco 1,0, forte 1,8), `dano_postura_golpe` (da ficha), `nivel_impacto` (0–3, da ficha), `flags` (`imbloqueavel`, `parryavel`, `sem_defesa`), `ponto_contato` e `normal`, `material_atingido`, `parte_atingida` (normal ou `ponto_fraco`), `quadro`. Com atacante ausente, exigir `dano_base` não negativo no pacote e usar `mult_tipo_atk = 1`.
2. **Quem emite.** Só sistemas de golpe emitem pacotes (12, 22, e futuros 24, 25, 57) e efeitos contínuos e ambiente (17, cenário). Nenhum emissor aplica dano por fora do pipeline.
3. **Um golpe, um acerto por alvo.** O mesmo `golpe_id` só resolve um acerto por alvo. Duplicatas no mesmo ou em passos seguintes são descartadas aqui (defesa em profundidade; o 12 também evita).
4. **Facções.** Cada ator tem uma facção (dados), consultada por `IFactionQuery` (registro de atores; slot 0, ambiente, é `Neutral` e acerta todos). O **filtro principal é do Ataque (12)**, que não gera pacote entre atores da mesma facção. O 15 mantém o descarte de acertos entre a mesma facção como defesa em profundidade, com diagnóstico (indica defeito no 12). Exceção futura: magias com flag `fogo_amigo` (22). *(alinhado em 2026-12-25 às decisões do lote pós-stories)*
5. **Ordem dos estágios.** Fixa e não configurável em jogo:
   1. **Invencibilidade (5):** se o alvo está invencível no intervalo avaliado (regra 15 do 5), resultado `invencivel`, fim.
   2. **Defesa (13/23):** o estágio devolve `nenhuma`, `bloqueio(fator)`, `parry` ou `contramagica` (VS). `parry` e `contramagica` encerram o dano ao alvo (mas seguem para os estágios 4 e 6, para a postura do atacante e o impacto do parry). `imbloqueavel` pula este estágio. `sem_defesa` pula os estágios 1 e 2.
   3. **Dano (15):** calcula F1, limita a perda conforme regra 13 antes de emitir qualquer evento e aplica `alterar(vida, −dano)` no alvo pelos Atributos (58).
   4. **Postura (16):** recebe o pacote e o resultado da defesa; aplica postura ao alvo ou ao atacante (parry). Pode pedir quebra de postura ao Frame data (5).
   5. **Efeitos de estado (17, VS):** aplica os efeitos do golpe se o dano não foi zerado pela defesa.
   6. **Impacto (18):** hit-stop, pedido de reação ao Frame data (5), empurrão à Locomoção (3), pedidos de VFX (10) e Áudio (52).
6. **Contrato dos estágios.** Cada estágio recebe o pacote e o resultado acumulado e devolve "seguir" (podendo anotar no resultado) ou "encerrar". Um estágio não altera o que um estágio anterior anotou. Os estágios rodam no mesmo passo, sem espera.
7. **Morte.** Depois do estágio 6, se o alvo publicou "vida zerou" (Atributos 58) neste acerto, o 15 marca o alvo como **morto**, envia ao Frame data (5) o pedido forçado **Morte** (prioridade máxima; substitui a reação pedida no estágio 6) e publica "ator morreu (alvo, atacante, origem)". Um ator morto não recebe mais acertos nem dano.
8. **Acerto resolvido.** Ao fim, publica "acerto resolvido" com: pacote, resultado de cada estágio, dano final, se matou. É a única fonte para HUD, IA, Debug e (futuro) bestiário e Nêmesis; VFX e Áudio do impacto saem do Impacto (18) pela fila de apresentação *(alinhado em 2026-12-25 às decisões do lote pós-stories)*. (ADR-001, 2026-12-24: o VFX e o som **do impacto** saem do Impacto 18 no estágio 6; quem assina "acerto resolvido" não pede efeito de impacto, para não duplicá-lo.)
9. **Ordem entre acertos no mesmo passo.** Acertos do mesmo passo são resolvidos em ordem determinística: por `quadro`, depois por ID do atacante, depois por ID do alvo e por `golpe_id`. Usar IDs estáveis de simulação, reservar 0 para o ambiente e atribuir `golpe_id` em ordem de ativação das janelas, antes das consultas físicas. Ver [ADR 001](../../docs/architecture/adr-001-resolucao-de-acertos.md). Um alvo que morre num acerto descarta os acertos seguintes contra ele naquele passo. O atacante que morre no mesmo passo ainda tem os seus acertos já emitidos resolvidos (troca).
10. **Morte do jogador.** "Ator morreu" com o jogador como alvo é o gatilho da Derrota (Bootstrap 59, regra 14), entregue ao 59 por `IGameOutcomeSink.ReportDefeat` ao fechar o lote (ADR-001). Se o jogador e o chefe morrem no mesmo passo, vale a Derrota (tensão 2).
11. **Dano sem atacante.** Pacotes de ambiente ou de efeito contínuo têm `atacante = nenhum` e `sem_defesa`: usam F1 sem os multiplicadores do atacante, com a resistência do alvo.
12. **Leitura no instante.** Todos os atributos (atacante e alvo) são lidos dos Atributos (58) no momento da resolução, nunca de cópias.
13. **Modo deus e imortalidade.** Debug (56) pode manter vida mínima 1. Em chefes, o 21 mantém a fase ativa e fornece o próximo limiar L enquanto houver transição obrigatória. Se vida − dano ≤ L, limitar a perda a max(0, vida − (L + 1)), inclusive para dano letal. Descartar excesso, ativar `imortal_ate_fase` e publicar "limiar de fase" uma vez. Durante a trava, perda de vida zero, sem morte prevista nem efeitos finais. O 21 avança a fase ao terminar a transição, libera a trava e fornece o próximo limiar, se houver.
14. **Genérico por ator.** O jogador e os inimigos usam o mesmo pipeline, as mesmas fórmulas e os mesmos estágios.
15. **Sem estado estático.** Serviço criado pelo Bootstrap; nada estático.

### States and Transitions

O pipeline não tem estado entre acertos. Cada ator tem dois estados que o 15 controla: **Vivo** e **Morto** (definitivo até a recarga da cena). Para chefes com fases, **Vivo (limiar de fase)** é um sub-estado em que a vida fica travada em L + 1 até o 21 liberar a fase seguinte.

### Interactions with Other Systems

| Sistema | Entra no 15 | Sai do 15 | Dono da interface |
|---|---|---|---|
| Ataque (12), Magia (22, VS) | Pacotes de acerto | — | 15 (formato do pacote) |
| Frame data (5) | Resposta "invencível?" (estágio 1) | Pedido forçado Morte | 15 pergunta; 5 responde |
| Defesa (13), Contramágica (23, VS) | Resultado da defesa (estágio 2) | Pacote para avaliar | 15 (contrato); 13 (decisão) |
| Atributos (58) | Atributos de atacante e alvo; "vida zerou" | `alterar(vida, −dano)` | 58 |
| Postura (16) | — (estágio 4) | Pacote + resultado da defesa | 15 (contrato); 16 (decisão) |
| Efeitos de estado (17, VS) | Pacotes de efeito contínuo | Pacote (estágio 5) | 15 (contrato) |
| Impacto (18) | — (estágio 6) | Pacote + resultado | 15 (contrato); 18 (decisão) |
| Bootstrap (59) | — | "Ator morreu" (jogador → Derrota) | 15 chama `IGameOutcomeSink.ReportDefeat` ao fechar o lote (ADR-001, 2026-12-24; o 59 não pode ler tipos do 15) |
| Câmera (2) | — | "Ator morreu" (sai da trava) | 15 |
| HUD (50), IA (20), Debug (56) | — | "Acerto resolvido" (VFX 10 e Áudio 52 recebem do Impacto 18) *(alinhado em 2026-12-25 às decisões do lote pós-stories)* | 15 |
| Chefes (21) | Próximo limiar e trava da fase ativa | "Limiar de fase" | 21 |
| Loot (37) | — | "Ator morreu" (dispara o drop) | 15 |
| Debug (56) | Imortalidade; acerto de teste | Log de acertos | 56 |

## Formulas

### F1. Dano final

The dano_final formula is defined as:

```
bruto      = dano_atk × mult_golpe × mult_tipo_atk × mult_situacao
apos_def   = max( bruto × piso_defesa , bruto − defesa_fisica_alvo )      (só tipo físico; outros tipos: apos_def = bruto)
apos_res   = apos_def × (1 − resist_alvo(tipo))                           (F3 dos Atributos 58)
apos_bloq  = apos_res × fator_bloqueio                                    (1 sem bloqueio; 0 em parry)
dano_final = (apos_bloq > 0 e mult de resistência > 0) ? max(1, arred(apos_bloq)) : 0
arred      = arredondamento ao inteiro mais próximo, meio para longe do zero (MidpointRounding.AwayFromZero, igual ao ADR-008)
mult_situacao = (ponto_fraco ? mult_ponto_fraco : 1) × (contra ? mult_contra : 1) × (alvo_quebrado ? mult_quebra : 1)
```

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| dano_atk | — | número | ≥ 0 | `dano_fisico` ou `dano_magico` do atacante (58). Ambiente: valor do pacote |
| mult_golpe | — | número | 0,2–5 | Da ficha da ação (12). Padrão fraco 1,0, forte 1,8 |
| mult_tipo_atk | — | número | ≥ 0 | `mult_dano_fisico` ou `mult_dano_magico` do atacante (58) |
| mult_ponto_fraco | — | número | 1–3 | Padrão 1,5 |
| mult_contra | — | número | 1–2 | Alvo na fase de preparação ou ativa de uma ação de ataque. Padrão 1,25 |
| mult_quebra | — | número | 1–3 | Alvo em postura quebrada (16). Padrão 1,5 |
| defesa_fisica_alvo | — | número | ≥ 0 | Atributo do alvo (58) |
| piso_defesa | — | fração | 0,1–0,5 | Fração mínima que passa pela defesa. Padrão 0,2 |
| resist_alvo | — | fração | −1 a 1 | Já limitada pelo 58 |
| fator_bloqueio | — | fração | 0–1 | Do estágio 2 (Defesa 13). Padrão do bloqueio: 0,2 |

*(Linha `arred` alinhada em 2026-12-25 às decisões do lote pós-stories.)* **Output Range:** 0 a sem teto (Pilar 3). Mínimo 1 se o golpe passou pela defesa e o alvo não é imune. **Example (MVP):** guerreiro com espada inicial (`dano_fisico` 20, +12% de Força → mult 1,12) dá um forte (1,8) no inimigo comum (defesa 4, resistência 0): bruto = 20 × 1,8 × 1,12 = 40,32; após defesa = 36,32; dano **36**. O mesmo forte no ponto fraco do chefe durante a preparação dele (× 1,5 × 1,25): bruto 75,6; chefe com defesa 8 → 67,6 → **68**.

### F2. Golpes para derrubar (ferramenta de balanceamento)

The golpes_para_matar formula is defined as:

`golpes = ceil( vida_max_alvo / dano_final_medio )` para média positiva. Se a média for zero, mostrar “sem dano neste padrão” e omitir a divisão.

**Variables:**
| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| vida_max_alvo | — | número | — | Do arquétipo (20/21) ou do jogador (58) |
| dano_final_medio | — | número | — | F1 com o padrão de golpes esperado |

**Output Range:** ≥ 1. **Metas do MVP (para os GDDs 12, 20, 21):** inimigo comum cai com **4–6 golpes fracos** do guerreiro inicial; o chefe com **25–40 golpes** sem ponto fraco (quebras de postura e pontos fracos encurtam a luta); o jogador (200 de vida) aguenta **4–6 golpes comuns** do inimigo comum e **3–4 golpes perigosos** do chefe. **Example:** fraco do guerreiro no comum: 20 × 1,0 × 1,12 = 22,4 − 4 = 18,4 → 18; comum com 100 de vida → **6 golpes**.

### F3. Contra-ataque

The contra formula is defined as:

`contra = (alvo.fase ∈ {preparacao, ativa}) e (alvo.acao.categoria ∈ {ataque, magia})`, avaliado no quadro do acerto pelo Frame data (5)

**Example:** o inimigo levanta o machado (preparação); o fraco do jogador entra antes → `contra` = verdadeiro → × 1,25. O incentivo é ler e interromper, não trocar golpe.

### F4. Custo do pipeline

The custo_pipeline formula is defined as:

`custo_passo = n_acertos × custo_estagios`; orçamento **≤ 0,3 ms** por passo com 20 acertos no mesmo passo (pior caso do MVP: golpe em área contra um grupo).

**Example:** 20 acertos × 6 estágios sem alocação → bem abaixo do orçamento; o orçamento protege efeitos em área do VS.

## Edge Cases

- **Se o golpe acerta o mesmo alvo com duas hitboxes no mesmo passo** (lâmina e cabo): mesmo `golpe_id` → só um acerto (regra 3). Se uma das hitboxes é `ponto_fraco`, o acerto usa a parte `ponto_fraco` (o melhor para o atacante).
- **Se dois golpes de atacantes diferentes acertam o mesmo alvo no mesmo passo**: ambos resolvem, em ordem (regra 9). Se o primeiro mata, o segundo é descartado.
- **Se o jogador e o inimigo se acertam no mesmo passo**: ambos os acertos resolvem; ambos reagem (Frame data, critério 11 do 5); ambos podem morrer.
- **Se o jogador e o chefe morrem no mesmo passo**: Derrota (regra 10). O drop do chefe não acontece (a arena recarrega).
- **Se o alvo é imune ao tipo** (resistência 1,0): dano 0, sem o mínimo de 1. O pipeline segue para postura e impacto (a imunidade é a vida, não a postura); o "acerto resolvido" marca `imune` para o HUD (VS: ícone de imune).
- **Se o golpe é parado com parry**: dano 0 no alvo; o estágio 4 aplica postura ao **atacante**; o estágio 6 aplica a reação de parry ao atacante.
- **Se um golpe `imbloqueavel` encontra um bloqueio**: estágio 2 pulado; dano total. A esquiva (invencibilidade, estágio 1) ainda funciona.
- **Se a vida chega a 0 por efeito contínuo** (VS): morte normal, `atacante` = quem aplicou o efeito, para bestiário e loot.
- **Se um chefe com `imortal_ate_fase` recebe dano letal**: vida permanece em L + 1, sem repetir o evento, e não morre; o excesso de dano é descartado.
- **Se o atacante é destruído antes do pacote ser resolvido** (morreu e a cena removeu): o pacote não guarda cópias (regra 12), mas o ator morto continua existindo até o fim do passo (Atributos 58, Edge Cases), então a leitura funciona.
- **Se `dano_atk` é 0** (arma sem dano, bug de dados): dano 0 (não há mínimo de 1 sem dano bruto); aviso no Debug.
- **Se um acerto chega com o jogo pausado**: impossível; o passo não roda em pausa (Bootstrap 59).
- **Se o mesmo ator é marcado `ponto_fraco` e `alvo_quebrado`**: multiplicadores se multiplicam (1,5 × 1,5 = 2,25). É intencional: é a maior recompensa de leitura do jogo.

## Dependencies

**Upstream:**
- *Obrigatória:* Frame data (5): estágio 1, fase do alvo para F3, recebe a Morte.
- *Obrigatória:* Atributos (58): atributos e recurso vida.
- *Obrigatória (contratos que este GDD define):* Defesa (13), Postura (16), Impacto (18) implementam os estágios 2, 4 e 6.

**Downstream:**
| Sistema | Tipo | O que usa |
|---|---|---|
| Ataque (12), Magia (22) | Obrigatória | Formato do pacote |
| Defesa (13), Postura (16), Impacto (18), Efeitos (17) | Obrigatória | Contrato de estágio |
| Bootstrap (59) | Obrigatória | "Ator morreu" do jogador |
| Câmera (2), Loot (37), IA (20), HUD (50), VFX (10), Áudio (52) | Obrigatória | "Ator morreu", "acerto resolvido" |
| Chefes (21) | Obrigatória | Limiar de fase |
| Debug (56) | Suave | Imortalidade, log |

**Bidirecionalidade:** o índice lista 12 → 15 e 15 → 5, 58. Já citam o 15: Frame data (5), VFX (10), Bootstrap (59), Câmera (2), Controlador (4), Atributos (58). 13, 16, 17, 18, 20, 21, 37, 50 e 52 devem citar o 15 e o contrato de estágio.

**ADR crítico:** o pipeline de acerto (ordem, contrato de estágio, ordem entre acertos no mesmo passo) precisa do ADR crítico apontado pelo TD (nota A3) antes da arquitetura de combate.

## Tuning Knobs

| Knob | Padrão | Faixa segura | Alto demais | Baixo demais | Interage com |
|---|---|---|---|---|---|
| mult_golpe (fraco / forte) | 1,0 / 1,8 | 0,5–1,5 / 1,3–3,0 | Forte domina | Forte não compensa o compromisso | F1; Ataque (12) |
| mult_ponto_fraco ★ | 1,5 | 1,2–3,0 | Luta de chefe vira só caçar o ponto | Ponto fraco ignorado | F1; Chefes (21) |
| mult_contra ★ | 1,25 | 1,0–2,0 | Trocar golpe vira estratégia dominante | Interromper não compensa | F3 |
| mult_quebra | 1,5 | 1,0–3,0 | Quebra vira morte instantânea | Quebra sem recompensa | Postura (16) |
| piso_defesa | 0,2 | 0,1–0,5 | Defesa inútil | Golpes fracos viram 1 | F1 |
| fator_bloqueio (padrão) | 0,2 | 0–0,5 | Bloquear ainda dói muito | Bloquear substitui o parry | Defesa (13) |
| Metas de golpes para matar | ver F2 | — | Lutas longas, repetitivas (anti-grind) | Sem tensão | F2; GDDs 12, 20, 21 |

## Visual/Audio Requirements

O 15 não desenha nem toca nada: o Impacto (18) pede VFX e Áudio a partir do "acerto resolvido". Requisitos de conteúdo que este sistema estabelece: o acerto no **ponto fraco** tem efeito e som próprios (amarelo-quente com forma, art bible 4.2); **imune** tem efeito próprio (faísca sem sangue, som abafado). Sem números flutuantes por padrão (lente de arte); opção de mostrar números nas Configurações (53, VS).

## Game Feel

- **Previsível:** mesmo golpe, mesmo dano (sem sorte). O jogador aprende a matemática pelo olho.
- **Leitura paga mais que build:** ponto fraco × contra × quebra chega a 2,8×; nenhum item comum chega perto disso.
- **Morte legível:** o golpe que mata tem hit-stop e reação de morte (18/4); o jogador nunca morre "do nada" (o "acerto resolvido" alimenta o bestiário, VS: "o golpe que te derrubou").
- *Playtest do Nível 0:* conferir as metas de F2 e o mult_contra (se trocar golpe virar a estratégia, baixar).

## UI Requirements

Sem interface própria. Fornece ao HUD (50) pelo "acerto resolvido": dano, se foi ponto fraco, contra, bloqueio, parry, imune e morte; o HUD decide o que mostrar (barra de vida do alvo travado e do chefe no MVP). **Debug (56):** log de acertos com cada estágio e os termos de F1.

## Cross-References

| Este documento cita | Sistema | O quê | Estado |
|---|---|---|---|
| Invencibilidade por intervalo, prioridade da Morte | Frame data (5) | Regras 5, 7; F3 | Designed (2026-12-24) |
| Atributos, resistência, "vida zerou" | Atributos (58) | F1; regras 7, 12 | Designed (2026-12-24); responde "crítico existe?" (não) |
| Derrota pela morte do jogador | Bootstrap (59) | Regra 10 | Designed (2026-12-24); contrato provisório do 59 confirmado |
| Saída da trava ao morrer | Câmera (2) | Interações | Designed (2026-12-24) |
| Efeitos de acerto por material | VFX (10) | Pacote (material_atingido, normal) | Designed (2026-12-24); o 18 faz o pedido |
| Ordem do pipeline | Índice de sistemas (nota TD A3) | Regra 5 | Aprovado; ADR-001 Accepted *(alinhado em 2026-12-25 às decisões do lote pós-stories)* |
| Estágios 2, 4, 5, 6 | Defesa (13), Postura (16), Efeitos (17), Impacto (18) | Contrato | 13, 16 e 18 Designed (2026-12-24); 17 é do VS |
| Ponto fraco, fases | Chefes (21) | F1; regra 13 | Designed (2026-12-24) |

## Acceptance Criteria

Lente qa-lead aplicada. **[Auto]** = EditMode com estágios falsos injetados e fichas de teste; **[Play]** = playtest.

1. **[Auto]** (F1) **GIVEN** dano_atk 20, mult 1,12, forte 1,8, defesa 4, resistência 0, **THEN** dano 36.
2. **[Auto]** (F1) **GIVEN** o caso 1 com ponto fraco e contra contra defesa 8, **THEN** dano 68.
3. **[Auto]** (F1) **GIVEN** bruto 5 e defesa 100, **THEN** dano = arred(5 × 0,2) = 1 (piso). **GIVEN** resistência 1,0, **THEN** dano 0.
4. **[Auto]** (regra 5) **GIVEN** um estágio 1 falso que responde "invencível", **THEN** nenhum dos estágios 2–6 é chamado e o resultado é `invencivel`.
5. **[Auto]** (regra 5) **GIVEN** estágio 2 devolvendo `parry`, **THEN** a vida do alvo não muda, o estágio 4 é chamado com o atacante como alvo da postura e o estágio 6 é chamado.
6. **[Auto]** (regra 5) **GIVEN** um pacote `imbloqueavel`, **THEN** o estágio 2 não é chamado. **GIVEN** `sem_defesa`, **THEN** nem o 1 nem o 2.
7. **[Auto]** (regra 3) **GIVEN** o mesmo `golpe_id` acertando o mesmo alvo em dois passos, **THEN** só o primeiro resolve.
8. **[Auto]** (regra 7) **GIVEN** um acerto que leva a vida a 0, **THEN** o Frame data recebe o pedido Morte, "ator morreu" é publicado uma vez, e acertos seguintes no alvo são descartados.
9. **[Auto]** (regra 9) **GIVEN** três acertos no mesmo passo em ordem aleatória de chegada, **THEN** a ordem de resolução é sempre a mesma (quadro, atacante, alvo, golpe_id) em 100 execuções. Incluir empate dos três primeiros campos e pacote ambiental.
10. **[Auto]** (regra 10) **GIVEN** jogador e chefe zerando a vida no mesmo passo, **THEN** o Bootstrap recebe a morte do jogador e entra em Derrota.
11. **[Auto]** (regra 13) **GIVEN** vida 450 e limiar 400, **WHEN** dano 50 ou 900 em testes separados, **THEN** vida 401, um evento de limiar, sem morte. Outro golpe durante a trava mantém 401 sem novo evento. Após o 21 ativar a última fase, 401 de dano mata.
11a. **[Auto]** **GIVEN** ambiente físico sem atacante, base 20, golpe 1, defesa 4 e resistência zero, **THEN** dano 16. Com imunidade, dano 0 e F2 sem divisão.
12. **[Auto]** (regra 4) **GIVEN** dois inimigos da mesma facção, **WHEN** um acerta o outro, **THEN** o acerto é descartado.
13. **[Auto]** (F3) **GIVEN** alvo na preparação de um ataque, **THEN** `contra` verdadeiro. **GIVEN** alvo na recuperação, **THEN** falso.
14. **[Auto]** (regra 14) **GIVEN** jogador e inimigo com fichas idênticas trocando o mesmo golpe, **THEN** danos idênticos.
15. **[Auto]** (F4) **GIVEN** 20 acertos no mesmo passo, **THEN** custo ≤ 0,3 ms e zero alocações.
16. **[Auto]** (regra 8) **GIVEN** qualquer acerto resolvido, **THEN** o evento traz o resultado de cada estágio e o dano final.
17. **[Play]** Nível 0: as metas de F2 se confirmam em jogo (comum em 4–6 fracos; jogador aguenta 4–6 golpes do comum). Victor descreve o dano como previsível e o ponto fraco como "valendo a pena".

## Open Questions

| Pergunta | Dono | Resolver até |
|---|---|---|
| Números de dano flutuantes como opção. | GDD das Configurações (53) / HUD (50) | VS |
| Fogo amigo de magia em área (inimigos e jogador). | GDD da Magia (22) | VS |
| Partes do corpo além de ponto fraco (cabeça, membros) em inimigos comuns? Recomendação: não no MVP. | GDD da IA (20) | Ao escrever o 20 |
| ~~ADR crítico do pipeline: eventos síncronos vs fila por passo.~~ Resolvida pelo ADR-001 (Accepted). *(alinhado em 2026-12-25 às decisões do lote pós-stories)* | technical-director | Fechada |
