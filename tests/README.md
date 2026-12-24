# Infraestrutura de testes

**Engine**: Unity 6000.7.1f1 (6.7 LTS)
**Framework de testes**: Unity Test Framework 1.9.0 (builtin), Performance Testing 6.7.0 (builtin), NUnit 2.1.1 (builtin)
**CI**: `.github/workflows/tests.yml`
**Data da configuração**: 2026-12-24 (`/test-setup`, layout do ADR-007)

## Layout de pastas

O Unity compila só `Assets/` e `Packages/`. Um teste em `tests/` nunca é compilado, e a execução relata "0 testes, Passed": uma falsa aprovação. Por isso os testes unitários e de integração ficam no projeto Unity:

```
realm-of-steel-and-sorcery/Assets/Tests/
  EditMode/<Camada>/<Módulo>/   Realm.Tests.EditMode.<Camada>  (Foundation, Core, Feature, Presentation)
  PlayMode/<Sistema>/           Realm.Tests.PlayMode           (integração, desempenho)
  Support/                      Realm.Tests.Support            (relógio falso, SceneContext de teste, fábricas)

tests/
  README.md                     este arquivo
  smoke/critical-paths.md       roteiro do /smoke-check

production/qa/
  evidence/                     capturas de tela e assinaturas de testes manuais
```

> **A evidência manual fica em `production/qa/evidence/`, não em `tests/`.** É onde todos os consumidores leem.

Em todo o estúdio, `tests/unit/[sistema]/` deve ser lido como `Assets/Tests/EditMode/<Camada>/<Módulo>/`, e `tests/integration/[sistema]/` como `Assets/Tests/PlayMode/<Sistema>/`.

### Regras dos asmdefs de teste (ADR-007, seção 6)

- `overrideReferences: true` com `precompiledReferences: ["nunit.framework.dll"]`, `defineConstraints: ["UNITY_INCLUDE_TESTS"]`, `autoReferenced: false`. Os de Edit Mode têm `includePlatforms: ["Editor"]`.
- A opção legada `optionalUnityReferences: ["TestAssemblies"]` é proibida.
- **As referências aos módulos de jogo entram quando os asmdefs dos módulos forem criados** (primeira story de Foundation). Hoje os asmdefs de teste referenciam só os assemblies do runner, porque uma referência a um assembly que ainda não existe quebra a compilação no editor.
- Cada módulo testado declara `[assembly: InternalsVisibleTo("Realm.Tests.EditMode.<Camada>")]`.
- Os asmdefs foram escritos à mão a partir da tabela do ADR-007, e não gerados pelo menu do 6.7 (Create > Testing > Tests Assembly Folder), como o ADR pedia: o editor estava aberto e não foi operado. Na primeira abertura, compare um asmdef gerado pelo menu com estes e alinhe o que divergir.

## Rodando os testes

Use o executável do editor (um `Unity` no `PATH` pode ser o CLI separado da Unity, e não o editor). **Feche o editor deste projeto antes**: o batchmode não abre um projeto já aberto.

```bash
U="C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe"
rm -f test-results/editmode.xml test-results/playmode.xml
"$U" -batchmode -runTests -projectPath realm-of-steel-and-sorcery -testPlatform EditMode -testResults "$(pwd)/test-results/editmode.xml"
"$U" -batchmode -runTests -projectPath realm-of-steel-and-sorcery -testPlatform PlayMode -testResults "$(pwd)/test-results/playmode.xml"
```

Como ler o resultado:

| Código de saída | Significado |
|---|---|
| 0 | Todos os testes passaram |
| 2 | Algum teste falhou |
| 1 | Erro de compilação (nenhum arquivo de resultado é escrito) |
| 3 | Execução falhou |
| 4 | `-testPlatform` desconhecido |

Qualquer outro código diferente de zero também é falha. Apague os XML antes de cada execução, para que um arquivo velho nunca seja lido como resultado novo. Leia o elemento `<test-run>`: `testcasecount="0"` significa que nada foi compilado ou encontrado, e deve ser relatado como **não avaliado**, nunca como aprovação. Não acrescente `-quit`, porque `-runTests` sai sozinho. Uma execução de Edit Mode não roda os testes de Play Mode, então o `/smoke-check` roda as duas.

## Nomes dos testes

Seguem `.claude/rules/test-standards.md`: classe `[Sistema]Tests` em `[Sistema]Tests.cs`, método `[Cenário]_[Esperado]`. Exemplo: `DamageTests.cs` → `StrongHitAgainstDefense4_Returns36()`.

**Testes de determinismo** são o tipo principal no combate (ADR-007 e ADR-001). Eles montam o `SimulationLoop` com relógio falso, entradas gravadas em código e passo de 1/60 s, e comparam vida, postura, eventos e próxima ação depois de N passos, com 100 repetições de entradas permutadas. Nada de `Time`, `WaitForSeconds` ou cena nos testes de combate.

## Tipo de story → evidência de teste

| Tipo de story | Evidência exigida | Local |
|---|---|---|
| Logic | Teste unitário automatizado, que precisa passar | `Assets/Tests/EditMode/<Camada>/<Módulo>/` |
| Integration | Teste de integração OU documento de playtest | `Assets/Tests/PlayMode/<Sistema>/` |
| Visual/Feel | Captura de tela + aprovação do líder | `production/qa/evidence/` |
| UI | Captura retida de cada tela alterada | `production/qa/evidence/` |
| Config/Data | Smoke check aprovado | `production/qa/smoke-*.md` |

## CI

Os testes rodam automaticamente a cada push em `main` e em todo pull request, e uma suíte falhando bloqueia o merge. O CI precisa do segredo `UNITY_LICENSE` configurado no repositório do GitHub, e isso é feito à mão, fora deste projeto.
