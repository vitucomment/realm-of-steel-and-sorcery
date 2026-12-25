<!-- PROTOTYPE - NOT FOR PRODUCTION -->
# Spike de verificação dos ADRs 001–010

**Hipótese:** as premissas de engine dos ADRs 001–010 valem no Unity 6.7 (passo fixo, CharacterController, assemblies, testes, entrada, custo).
**Como rodar:** Unity.exe -batchmode -projectPath prototypes/spike-adrs -runTests -testPlatform EditMode|PlayMode -testResults <xml>.
**Status:** em andamento (blocos 1, 2 e 4 concluídos em 2026-12-25).
**Achados:** física e entrada confirmadas; curinga em <assembly> no link.xml não preserva assemblies (ADR-007 §4 precisa listar por nome); consultas de física não veem a cápsula do CharacterController sem Physics.Simulate.

Projeto Unity 6000.7.1f1 descartável. Ele testa as premissas de engine dos ADRs antes da aceitação. Não é código de jogo e nada daqui vai para `realm-of-steel-and-sorcery/`.

- **Plano:** `production/spike-verificacao-adrs.md`
- **Resultado:** `production/qa/evidence/spike-adrs-2026-12-25.md` (logs e XMLs na pasta de mesmo nome)
- **Testes:** `Assets/Tests/EditMode` (assemblies, alocação, entrada) e `Assets/Tests/PlayMode` (passo fixo, física, CharacterController)
- **Sondas de player:** `Assets/Spike/Runtime` (`PlayerProbe`, `LeakProbe`). Builds em `Builds/`, fora do Git.

Ainda faltam os blocos 3 (animação Humanoid) e 5 (URP, VFX Graph, Addressables): o projeto ainda não tem rig, URP nem conteúdo.
