# Spike de verificação dos ADRs 001–010

Projeto Unity 6000.7.1f1 descartável. Ele testa as premissas de engine dos ADRs antes da aceitação. Não é código de jogo e nada daqui vai para `realm-of-steel-and-sorcery/`.

- **Plano:** `production/spike-verificacao-adrs.md`
- **Resultado:** `production/qa/evidence/spike-adrs-2026-12-25.md` (logs e XMLs na pasta de mesmo nome)
- **Testes:** `Assets/Tests/EditMode` (assemblies, alocação, entrada) e `Assets/Tests/PlayMode` (passo fixo, física, CharacterController)
- **Sondas de player:** `Assets/Spike/Runtime` (`PlayerProbe`, `LeakProbe`). Builds em `Builds/`, fora do Git.

Ainda faltam os blocos 3 (animação Humanoid) e 5 (URP, VFX Graph, Addressables): o projeto ainda não tem rig, URP nem conteúdo.
