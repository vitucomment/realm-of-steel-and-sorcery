# Revisão global do MVP · 2026-12-24

**Veredito CONCERNS** · 22 de 22 GDDs cobertos. Nenhum documento ausente. Revisão documental de consistência e design com consultas por seção e cenários. Unity 6000.7.1f1. As verificações de jogabilidade e desempenho continuam pendentes.

## Consistência e decisões

O [índice dos pareceres](reviews/README.md) preserva a avaliação da versão anterior. Foram aplicados os ajustes dos 25 apontamentos bloqueantes e das 22 recomendações. O status In Review indica que a nova versão aguarda validação independente.

| Sistemas | Decisão aplicada | Caso de regressão |
|---|---|---|
| 58, 15, 16 | Força entra uma vez. O defensor determina o multiplicador de postura no parry | Espada 20 e Força 14 dão 22,4 brutos. Parry de 30 dá 81 antes do limite. Cinco bloqueios de 30 quebram 124 |
| 12, 13, 5, 18 | Reservar execução, cancelar sucesso de parry a partir de 6 e separar ligação antecipada da tardia | Com contato em 12 e defesa disponível em 32, ligação em 26 acerta em 36 e admite resposta |
| 1, 13, 5 | Soltar a guarda após os contatos sem consumir a vaga do buffer | Soltar no impacto, pausar e retomar sem guarda presa |
| 2, 3, 4, 20, 21 | Fase persistida, limite na preparação perigosa, ação explícita no padrão, projeção da amostra da IA e eventos de loop | Capitão passa à fase 2 com 401. A preparação de 33 quadros dura pelo menos 0,55 s de jogo. Verificar eventos 47, 0 e 2 e recuo a 30/60 Hz |
| 6, 56, 59 | Catálogo validado, pausa exclusiva de debug para passo único, tela de carga com duração mínima | Com carga de 0,6 s e exibição em 0,5 s, esperar até 1,5 s. A volta automática totaliza 4,85 s com fades padrão |
| 35, 36, 37, 58 | Novidade independente de equipado, revalidação da instância e atributos em lote | Coletar em guarda e morrer antes da aplicação não pode mostrar Equipado. Guerreiro desarmado com Força 14 causa 9 em alvo neutro |
| 10, 50, 52 | Reservar capacidade dos sinais, separar emissão e latência, manter piso tipográfico | Saturar partículas e vozes, verificar HUD de 720p a 1440p e alerta sonoro ao cruzar o limiar do chefe |

## Consistência do registro

O [registro](../registry/entities.yaml) contém uma fórmula de tempo e 44 constantes. As listas de entidades e itens estão vazias. Incluí a IA como consumidora da janela de parry. O passo único de debug é uma autorização isolada sob pausa exclusiva. A escala global continua zero durante a pausa.

Executar `powershell -NoProfile -File tools/Test-Gdd.ps1` na raiz. O teste confere estrutura, fontes, presença numérica, referências e exemplos selecionados. A presença de um número no arquivo não garante seu significado. O teste não executa o jogo.

## Cenários de jogo e riscos em aberto

1. **Leitura e atenção.** Durante a troca de fase, soltar a trava com outro alvo próximo. Medir se o jogador reenquadra o Capitão antes do primeiro giro. Repetir com som desligado e chefe fora da tela. Se a preparação ficar invisível, ajustar a abertura da fase antes de reduzir o tempo de reação.
2. **Estratégia dominante.** Repetir o mesmo padrão com guarda mantida, apertos repetidos e parry deliberado. Registrar dano, quebras e tempo. Se repetir sem leitura superar o parry deliberado, revisar recuperação e janela de reentrada.
3. **Dificuldade.** Comparar execução a 420 de vida e logo após a transição. Registrar excesso descartado, clareza da mudança e duração da luta frente à meta de 2–4 minutos. O piso pode ocultar a recompensa de uma boa execução.
4. **Economia e progressão.** Coletar espada curta e gibão sucessivamente. O terceiro soldado não deixa duplicata. Segurar E durante esquiva e derrota verifica se coletar compete com sobreviver. Repetir um confronto equivalente antes e depois de vestir a couraça. Isolar a espada para comparar o ganho de 30% mantendo o resto fixo.
5. **Pilares.** A troca visível e o compromisso dos golpes sustentam os pilares 1 e 2. O ganho da arma testa parte do terceiro. A memória da Strada exige conteúdo além da arena. Não aprovar esse pilar com base apenas no Nível 0.

## Próxima validação

Priorizar os casos do [ADR 001](../../docs/architecture/adr-001-resolucao-de-acertos.md) e validar os sistemas modificados em nova revisão. Manter o gate técnico aberto até verificar as demais decisões de arquitetura e o fluxo de interface.
