# M1 — Caminho mínimo até o primeiro golpe visível

> Decidido por Victor em 2026-12-26, por voz, por recomendação do Igris. Em vez de fechar cada épico quase por
> inteiro, os sprints seguintes puxam só o que a cadeia do M1 exige (entrada → arbitragem → animação → locomoção →
> varredura → dano → painel). O resto dos épicos (painéis de debug extras, orçamentos de desempenho, casos de
> borda fora da cadeia) volta depois do M1. Estimativa, não medição: 5 a 7 sprints, contra cerca de 18 na ordem
> anterior.

## Arte do M1

Cápsula com espada de primitivas e clipe de teste feito no próprio Unity. Ferramenta externa paga (Meshy, Higgsfield)
só com confirmação de Victor.

## Trechos, em ordem

| Trecho | Stories | Sprint alvo |
|---|---|---|
| 1. Relógio de ação, eventos de quadro, movimento básico, intenção e dano base | animacao-001, 002; locomocao-006, 007; input-009, 010; atributos-013; dano-008 | 10 |
| 2. Mistura, fim de ação, cápsula e passo de locomoção | animacao-005, 006, 007, 008; catalogo-013; locomocao-001, 002, 003, 004 | 11 |
| 3. Root motion e ação na locomoção | animacao-010, 011; locomocao-010, 011, 012; frame-data-008, 027 | 12 |
| 4. Ataque: golpe fraco 1 e varredura da lâmina | épico Ataque 12 (a criar, com /create-epics e /create-stories) | 12–13 |
| 5. Dano na arena | atributos-015, 016, 018, 021, 022; dano-006, 020, 022, 023 | 13 |
| 6. Composição, câmera de teste, painel e fumaça | registro de passos de módulo; câmera fixa ou seguindo (camera, mínimo); painel de linha do tempo e vida (debug); teste PlayMode golpe → dano; screenshot | 14 |

Os trechos 4 a 6 serão refinados quando o épico do Ataque existir e as dependências de cada story forem conferidas
uma a uma.
