# Revisão individual do MVP · 2026-12-24

Base local 506f348. Os 22 GDDs receberam NEEDS REVISION em modo lean. São 25 apontamentos bloqueantes e 22 recomendações. Uma mesma causa pode aparecer em mais de um parecer, como no combo de Frame data e Impacto. Revisão documental, sem execução na Unity. Correções aplicadas em 2026-12-24. Os pareceres abaixo preservam os achados originais. Consulte a [revisão global](../gdd-cross-review-2026-12-24.md) para as decisões atuais.

## Sequência de validação

1. Alinhar Chefes e Dano sobre a vida na transição e testar golpes letais e não letais. Resolver a origem dos multiplicadores de Força e postura antes de recalibrar o dano.
2. Verificar a linha do tempo do combo, parry, execução e reação no mesmo cenário. Repetir com a velocidade alterada e durante hit-stop.
3. Validar o catálogo, a coleta e a troca de equipamento enquanto o jogador bloqueia. Conferir a pausa de debug e a carga curta.
4. Revisar os critérios restantes por sistema, repetir a revisão dos documentos afetados e só então consolidar a revisão global e a consistência.

## Pareceres

| Documento | Bloqueios | Resumo |
|---|---:|---|
| [Ataque corpo a corpo](ataque-corpo-a-corpo-review-log.md) | 1 | A seleção por contexto preserva a intenção do jogador. Falta garantir que uma execução iniciada no fim da quebra funcione. |
| [Atributos, modificadores e recursos](atributos-modificadores-e-recursos-review-log.md) | 1 | Os primários geram 200 de vida e 124 de postura como previsto. A aplicação do bônus de Força tem duas interpretações. |
| [Áudio](audio-review-log.md) | 2 | A prioridade dos sinais preserva a leitura do combate. O limite de fontes e o disparo do alerta de postura precisam de regras reproduzíveis. |
| [Banco de dados de conteúdo](banco-de-dados-de-conteudo-review-log.md) | 1 | O catálogo valida referências antes do build. O contrato de tipos ainda rejeita definições necessárias ao jogador. |
| [Bootstrap e estados de jogo](bootstrap-e-estados-de-jogo-review-log.md) | 1 | A hierarquia de transições é explícita. O tempo mínimo de exibição diverge do cálculo de espera. |
| [Câmera de terceira pessoa e lock-on](camera-e-lock-on-review-log.md) | 1 | A troca de fase do chefe deixa ambígua a escolha do alvo. O exemplo de F1 confirma a preferência pelo centro da tela (0,762 contra 0,488). |
| [Chefes: fases, ponto fraco e golpe perigoso](chefes-review-log.md) | 1 | O Capitão pode permanecer na primeira fase após a transição. O marco de vida precisa ter o mesmo significado no pipeline de dano. |
| [Controlador de animação e estados de ação](controlador-de-animacao-review-log.md) | 1 | O primeiro quadro está coberto pelo índice inicial −1. Falta garantir que eventos de passos sobrevivam à repetição do clipe. |
| [Dano e pipeline de acerto](dano-e-pipeline-de-acerto-review-log.md) | 1 | Os exemplos de dano 36 e 68 conferem. A origem ambiental ainda não pode fornecer todos os dados consumidos. |
| [Debug e balanceamento](debug-e-balanceamento-review-log.md) | 1 | O isolamento no build final está previsto. O avanço manual requer um contrato de tempo com o Bootstrap. |
| [Defesa: esquiva, parry e bloqueio](defesa-esquiva-parry-e-bloqueio-review-log.md) | 1 | As janelas de esquiva cobrem 17 de 36 quadros. A recuperação do parry tem dois inícios incompatíveis. |
| [Equipamento modular visível](equipamento-modular-visivel-review-log.md) | 1 | O adiamento preserva o compromisso do golpe. A aplicação precisa verificar novamente a posse da peça. |
| [Frame data e arbitragem de ações](frame-data-e-arbitragem-review-log.md) | 1 | A vantagem de recuperação de +6 está correta. Ela não garante uma ligação em qualquer ponto da janela. |
| [HUD de combate](hud-de-combate-review-log.md) | 2 | Os cinco blocos respeitam o HUD mínimo. Dois critérios numéricos divergem das fórmulas. |
| [IA de inimigos, navegação, percepção e arquétipos reutilizáveis](ia-de-inimigos-review-log.md) | 1 | A percepção atrasada preserva a possibilidade de enganar a IA. O exemplo defensivo exige distinguir a observação histórica do instante de resposta. |
| [Impacto: hit-stop e reação ao golpe](impacto-hit-stop-e-reacao-review-log.md) | 1 | O hit-stop de 0,104 s no ponto fraco confere. A promessa de combo garantido excede a duração sem defesa. |
| [Input e controlador do jogador](input-e-controlador-do-jogador-review-log.md) | 1 | O contrato de defesa por aperto coincide com Defesa 13 e CA5. O roteiro de playtest ainda mede o gesto antigo. |
| [Inventário](inventario-review-log.md) | 1 | A origem por instância sustenta a conquista de equipamento. A coleta direta exige separar descoberta e uso. |
| [Locomoção com root motion](locomocao-review-log.md) | 1 | A curva de trote confere em 0,75 (2,7 m/s). A inversão e o recuo têm resultados diferentes dos exemplos. |
| [Loot desenhado ("o que veste deixa cair")](loot-desenhado-review-log.md) | 1 | A ordem de morte evita duplicatas no mesmo passo. A confirmação ao jogador precisa acompanhar o resultado da troca. |
| [Postura](postura-review-log.md) | 1 | A recuperação de 50 a 124 em cerca de 4,5 s confere. O parry usa fontes diferentes na regra e no exemplo. |
| [VFX e partículas](vfx-e-particulas-review-log.md) | 2 | Os exemplos de projeção a 55° conferem. O descarte por prioridade ainda deixa casos sem resposta e o alcance precisa acompanhar a câmera. |
