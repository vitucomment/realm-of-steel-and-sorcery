# Epics Index

Last Updated: 2026-12-25
Engine: Unity 6000.7.1f1

| Epic | Layer | System | GDD | Stories | Status |
|------|-------|--------|-----|---------|--------|
| Estrutura de código, contratos e testes | Foundation | Esqueleto do ADR-007 | — | Not yet created | Ready |
| Bootstrap e estados de jogo | Foundation | 59 Bootstrap | bootstrap-e-estados-de-jogo.md | Not yet created | Ready |
| Banco de dados de conteúdo (catálogo) | Foundation | 6 Catálogo | banco-de-dados-de-conteudo.md | Not yet created | Ready |
| Registro de atores e spawner da arena | Foundation | Registro de atores | — | Not yet created | Ready |
| Controlador de animação (ActionPlayer) | Foundation | 4 Animação | controlador-de-animacao.md | Not yet created | Ready |
| Debug e balanceamento | Foundation | 56 Debug | debug-e-balanceamento.md | Not yet created | Ready |
| Frame data e arbitragem | Core | 5 Frame data | frame-data-e-arbitragem.md | Not yet created | Ready |
| Input e controlador do jogador | Core | 1 Input | input-e-controlador-do-jogador.md | Not yet created | Ready |
| Locomoção | Core | 3 Locomoção | locomocao.md | Not yet created | Ready |
| Câmera de terceira pessoa e lock-on | Core | 2 Câmera | camera-e-lock-on.md | Not yet created | Ready |
| Atributos, modificadores e recursos | Core | 58 Atributos | atributos-modificadores-e-recursos.md | Not yet created | Ready |
| Dano e pipeline de acerto | Core | 15 Dano | dano-e-pipeline-de-acerto.md | Not yet created | Ready |

## Ordem de entrega (PR-EPIC, 2026-12-25)

Segue as setas da `architecture.md`. Foundation: `estrutura` → `catalogo` → `bootstrap` → `atores` → `animacao`; o núcleo do `debug` corre em paralelo depois do `catalogo`. Core: `atributos` e `frame-data` (sem engine) podem começar logo depois de `estrutura` e `catalogo`, sobrepostos à Foundation; depois `locomocao`, `input`, `dano` e, por último, `camera`.

**Marco M1 "primeiro golpe"** (aceito por Victor em 2026-12-25; `production/milestones/m1-primeiro-golpe.md`): o guerreiro anda, ataca e um boneco recebe dano. Exige puxar o épico do Ataque (12, Feature) assim que `frame-data` e `locomocao` fecharem, sem esperar o Core inteiro.

**Fora destes épicos:** TR-camera-005 (fade do jogador por dither) vai para a Presentation, com decisão de shader no ADR-016; TR-input-004 e TR-atributos-004 ficam para o Vertical Slice.

**Revisão PR-EPIC:** CONCERNS na 1ª passada (épico 0, separar atores, debug só núcleo, fade fora da câmera) → revisado → **REALISTIC** na 2ª passada (producer, 2026-12-25).
