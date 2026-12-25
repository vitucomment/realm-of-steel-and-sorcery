# Epic: Frame data e arbitragem

> **Layer**: Core
> **GDD**: design/gdd/frame-data-e-arbitragem.md
> **Architecture Module**: 5 Frame data (`Realm.Core.FrameData`, `noEngineReferences`)
> **Status**: Ready
> **Stories**: Not yet created — run `/create-stories frame-data`
> **Manifest Version**: 2026-12-25

## Overview

O Frame data é o juiz do combate. Toda ação jogável tem uma ficha de quadros na definição `acao`, que marca as fases (preparação, ativa, recuperação) e as janelas: acerto, cancelamento, invencibilidade, super armor, giro e sinal de perigo, em quadros de referência de 60 Hz. O épico entrega a leitura dessas janelas a cada passo, pelo tempo de ação do ActionPlayer, e a API de consulta usada por todos ("está invencível?", "o golpe está ativo?", "posso cancelar?"), com intervalos (prev,cur]. A outra metade é a **arbitragem**: jogador (Input) e inimigos (IA) mandam pedidos ao mesmo buffer por ator, e o juiz decide o que entra, na ordem, inclusive pedidos forçados de Dano, Postura e Impacto. As ordens saem ao ActionPlayer só por `IActionCommandSink`.

**Por que assim (ADR-009).** Um juiz único e sem engine (`noEngineReferences`) garante que jogador e IA obedecem às mesmas regras e permite testar a arbitragem inteira em EditMode, sem cena.

**Riscos.** O módulo é LOW por si só (C# puro); o risco HIGH vem dos ADRs de animação, bootstrap e catálogo de que depende. O buffer de 10 quadros e a defesa num botão (toque = parry) são hipóteses a validar no Nível 0.


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-002: Execução de ações e animação por PlayableGraph manual | Janelas avaliadas pelo quadro de referência do relógio de ação do ator | HIGH |
| ADR-003: Bootstrap, passo fixo de simulação e estados de jogo | Ordem fixa do passo de combate (pedidos, animação, locomoção, varredura, pipeline) pelo orquestrador | HIGH |
| ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables | Fichas de quadros (janelas, fases, ligações) validadas no build | HIGH |
| ADR-009: Runtime de arbitragem do Frame data e registro de atores | Buffer de pedidos por ator, aceitação, prioridade no mesmo passo, `forcedNext`/`forcedNow`, API de consulta e canal `CombatStateChanged` | LOW |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-framedata-001 | Janelas avaliadas pelo quadro de referência do relógio de ação, em tempo de ação do ator | ADR-002 ✅ |
| TR-framedata-002 | Ordem fixa do passo de combate (pedidos, animação, locomoção, varredura, pipeline) por orquestrador | ADR-003 ✅ |
| TR-framedata-003 | Validação das fichas de quadros (janelas, fases, ligações) no build | ADR-004 ✅ |
| TR-framedata-004 | Runtime de arbitragem por ator: buffer único, aceitação, prioridade no mesmo passo, pedidos forçados e API de consulta (estado, janelas, quadros restantes) | ADR-009, ADR-002 (C2 resolvido: `IActionCommandSink`) ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/frame-data-e-arbitragem.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`
