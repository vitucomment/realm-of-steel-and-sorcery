# ADR 001 · Resolução de acertos em um passo de simulação

2026-12-24 · Decisão de projeto para o MVP · Implementação pendente

## Contexto

Dois combatentes podem se matar no mesmo passo. Uma lâmina pode tocar o tronco e o ponto fraco na mesma varredura. Aplicar dano diretamente na ordem de retorno da física tornaria o resultado dependente da ordem das consultas.

## Decisão

O sistema [Dano 15](../../design/gdd/dano-e-pipeline-de-acerto.md) resolve um lote síncrono por passo, depois da coleta de contatos da [regra 15 do Frame data](../../design/gdd/frame-data-e-arbitragem.md). A física fornece contatos e os emissores produzem pacotes. Só o resolvedor aplica o pipeline.

1. Obter IDs estáveis do registro de atores da arena. Atribuir IDs de golpe antes das consultas, percorrendo atores por ID e janelas pela ordem na ficha. Ambiente usa atacante 0. Para fontes simultâneas de ambiente, usar ordem de cadastro na cena.
2. Agrupar os contatos de cada golpe e alvo. Preferir ponto fraco ativo, depois menor instante de contato e, em empate, menor índice da hurtbox na ficha. Manter o conjunto de alvos consumidos até fechar a janela, inclusive para invencíveis.
3. Ordenar os pacotes pela chave da regra 9 do GDD 15. Resolver estágios na ordem da regra 5. Um parry ainda resolve postura e impacto. Para um chefe protegido, aplicar o piso antes de publicar a perda efetiva de vida. Guardar a fase no sistema 21.
4. Atualizar morte no lote imediatamente, preservando os golpes já emitidos por quem morreu. Entregar os resultados para apresentação uma vez por acerto. Adiar transições de cena até fechar o lote. Na morte simultânea de jogador e chefe prevalece Derrota.
5. Consumir soltura de guarda depois dos contatos. Arbitragem dos pedidos forçados no passo seguinte. Nenhum assinante de apresentação pode inserir dano no lote corrente.

## Consequências e verificação

Reutilizar armazenamento entre passos. Medir pico de contatos e alocações no Nível 0. Um lote cheio deve gerar diagnóstico e preservar os contatos, sem perda silenciosa. A ordenação estabiliza a resolução para os mesmos pacotes. Reprodutibilidade da física entre máquinas continua fora desta garantia.

Testes de integração previstos com entradas permutadas, 100 repetições por cenário. Comparar ordem, vida, postura, eventos e próxima ação.

| Caso | Resultado observável |
|---|---|
| Tronco e costas vulneráveis, mesmo golpe | Um dano com bônus de ponto fraco |
| Dois golpes distintos, mesmo atacante e alvo | Desempate por golpe_id. Se o primeiro matar, descartar o segundo |
| Esquiva na primeira amostra, contato mantido | Sem dano tardio na mesma janela |
| Capitão a 420, impactos de 60 e 900 | Vida 401, uma transição, perda total 19 |
| Troca letal na fase final | Duas mortes, uma Derrota e nenhuma recompensa persistida |
