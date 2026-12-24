# Teste de fumaça: caminhos críticos

**Objetivo**: rodar estas 10–15 checagens em menos de 15 minutos antes de qualquer entrega ao QA.
**Executar com**: `/smoke-check` (que lê este arquivo)
**Atualizar**: acrescentar entradas quando novos sistemas centrais forem implementados.

## Estabilidade (sempre rodar)

0. Suítes automatizadas de Edit Mode e Play Mode com `testcasecount > 0` e código de saída 0 (ver `tests/README.md`)
1. O jogo abre no menu principal sem travar
2. Uma nova partida pode ser iniciada pelo menu principal
3. O menu principal responde a todas as entradas sem congelar

## Mecânica central (atualizar a cada sprint)

<!-- Acrescentar aqui a mecânica principal de cada sprint quando for implementada -->
4. [Mecânica principal: atualizar quando o primeiro sistema central for implementado. Candidato do Nível 0: o jogador anda, ataca e acerta um boneco, com hit-stop e reação]

## Integridade de dados

5. Salvar o jogo termina sem erro (quando o sistema de save existir; fora do MVP)
6. Carregar restaura o estado correto (quando o sistema de load existir; fora do MVP)

## Desempenho

7. Sem quedas visíveis de taxa de quadros no hardware-alvo (meta de 60 fps)
8. Sem crescimento de memória em 5 minutos de jogo (quando o laço central existir)
