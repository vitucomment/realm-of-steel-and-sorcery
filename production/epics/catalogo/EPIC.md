# Epic: Banco de dados de conteúdo (catálogo)

> **Layer**: Foundation
> **GDD**: design/gdd/banco-de-dados-de-conteudo.md
> **Architecture Module**: 6 Catálogo (`Realm.Foundation.Catalog`)
> **Status**: Ready
> **Stories**: 22 stories (ver tabela)
> **Manifest Version**: 2026-12-25

## Overview

O catálogo é a fonte única do que o jogo **é**: itens, armaduras, inimigos, chefes, golpes (`acao`), atributos e eventos existem como definições feitas à mão, cada uma com um ID estável que nunca muda nem é reaproveitado. O Bootstrap sobe o catálogo como primeiro serviço. Ele responde consultas por ID, tipo e tag em tempo constante e entrega handles resolvidos uma vez, sem alocação durante o combate. O épico entrega o contrato comum (ID, tipo, chave de nome localizada, tags, versão de dados), as regras de ID, a validação que bloqueia o build com dados quebrados, a recarga validada entre passos (usada pelo Debug) e a tabela de apelidos/aposentados. Os campos de cada tipo pertencem ao sistema dono; aqui só entram a infraestrutura e os tipos que o Core precisa para os primeiros testes.

**Por que assim (ADR-004).** Metadados carregados no boot e assets pesados fora do catálogo mantêm a consulta síncrona e barata no passo de simulação, e a validação no build pega erro de dado antes do jogo.

**Riscos.** HIGH: Addressables não foi reverificado para o 6.7. O ADR-004 admite referência direta em assets do MVP como débito registrado, se o Addressables falhar. `IPreprocessBuildWithReport` está marcado "verificar".


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables | Definições como ScriptableObjects com ID estável, catálogo síncrono indexado, handles, assets pesados por `AssetReferenceT<T>`, validação bloqueante no build | HIGH |
| ADR-013: UI de runtime: HUD, telas de sistema e inventário | `chave_nome` de localização por definição, texto na tabela de localização embutida do 6.7 | MEDIUM |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-catalogo-001 | Definições com ID estável, somente leitura em jogo, validadas antes do build com bloqueio | ADR-004 ✅ |
| TR-catalogo-002 | Consulta por ID, tipo e tag em tempo constante, handles resolvidos uma vez, sem alocação no combate | ADR-004 ✅ |
| TR-catalogo-003 | Assets pesados fora do catálogo (referência Addressables) e metadados carregados no boot | ADR-004 ✅ |
| TR-catalogo-004 | Recarga validada do catálogo entre passos e tabela de apelidos/aposentados para migrar saves | ADR-004 ✅ |
| TR-catalogo-005 | chave_nome de localização por definição, com textos em tabela de localização embutida do 6.7, fora da definição | ADR-004 (contrato comum) + ADR-013 (localização embutida do 6.7) ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/banco-de-dados-de-conteudo.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Consulta por ID no catálogo Pronto devolve a definição com o contrato comum preenchido | Logic | Ready | ADR-004 |
| 002 | Consulta por tag devolve exatamente os 3 itens marcados e consulta por tipo devolve os 5 | Logic | Ready | ADR-004 |
| 003 | Consulta por um ID com apelido devolve a definição do ID novo | Logic | Ready | ADR-004 |
| 004 | Consulta por ID inexistente devolve "ausente" sem exceção e registra o ID e quem pediu | Logic | Ready | ADR-004 |
| 005 | Consulta com o banco não inicializado devolve "ausente" com o log "consulta antes do boot" | Logic | Ready | ADR-004 |
| 006 | Módulo sem engine lê os dados da sua definição por IDataCatalog<T>, a partir de uma cópia imutável | Logic | Ready | ADR-004 |
| 007 | Em build de desenvolvimento, alterar um campo de definição em jogo é recusado com erro no log | Logic | Ready | ADR-004 |
| 008 | Validação retorna erro "ID duplicado" com os dois caminhos de arquivo | Logic | Ready | ADR-004 |
| 009 | Validação gera erro de formato para IDs com maiúscula, espaço, acento ou mais de 64 caracteres | Logic | Ready | ADR-004 |
| 010 | Validação retorna erro "ID aposentado reutilizado" | Logic | Ready | ADR-004 |
| 011 | Validação retorna erro de referência com o caminho de quem referencia e o ID faltante | Logic | Ready | ADR-004 |
| 012 | Validação de apelidos: erro de ciclo, erro com 9 saltos, passa com 8 | Logic | Ready | ADR-004 |
| 013 | Erro de validação faz o build falhar antes do player; só avisos deixam continuar | Integration | Ready | ADR-004 |
| 014 | Pré-build recusa o build quando o link.xml não lista um asmdef Realm.* pelo nome completo | Logic | Ready | ADR-007 |
| 015 | Build mede a memória dos metadados (≤ 64 MB) e avisa do teto com 20 000 × 16 KB | Integration | Ready | ADR-004 |
| 016 | Montar 2 000 definições leva t_catalogo ≤ 1,0 s, registrado no log de boot | Logic | Ready | ADR-004 |
| 017 | 1 000 consultas por ID seguidas com média ≤ 2 µs | Logic | Ready | ADR-004 |
| 018 | Carga do catálogo falha: banco em Falhou e Bootstrap em Erro "Falha ao iniciar: Banco de dados" | Integration | Ready | ADR-004 |
| 019 | Nome localizado: fallback para pt-BR; sem pt-BR, aviso na validação e [chave] em desenvolvimento | Integration | Ready | ADR-013 |
| 020 | Conjunto de definições do MVP valida no build; prefixo desconhecido bloqueia | Integration | Ready | ADR-004 |
| 021 | Recarga inválida mantém a versão; recarga corrigida preserva o golpe em curso e muda a próxima execução | Integration | Ready | ADR-004 |
| 022 | Extensão Realm.Foundation.Catalog.DevTools: recarregar, aviso de edição e ID ausente na tela | UI | Ready | ADR-007 |
