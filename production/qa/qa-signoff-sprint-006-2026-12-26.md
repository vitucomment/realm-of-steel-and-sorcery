## QA Sign-Off Report: Sprint 006
**Date**: 2026-12-26

Sprint de fundações do Core: o catálogo ganha dados de módulo, verificação de integridade e validador no Editor; nascem o núcleo do DevTools e os primeiros assemblies do Core (Damage, Attributes com Writing, FrameData com Authoring, Input). Sete stories de lógica com evidência em EditMode e uma de integração (input-001) com teste EditMode sobre o asset real. Regressão: suíte completa dos sprints 1 a 5. Implementação e revisão pelo Igris no Claude Code, em modo autônomo; não houve revisor independente neste sprint.

### Test Coverage Summary

| Story | Type | Auto Test | Manual QA | Result |
|---|---|---|---|---|
| catalogo-006 | Logic | DataCatalogTests 7/7 | — | PASS |
| catalogo-007 | Logic | DefinitionIntegrityTests 5/5 | — | PASS |
| catalogo-008 | Logic | ContentValidatorDuplicateIdTests 6/6 | Menu "Realm/Catálogo/Gerar manifesto" nunca executado | PASS WITH NOTES |
| debug-001 | Logic | DevToolsInstallerTests 5/5 | — | PASS |
| dano-001 | Logic | DamageTypesTests 6/6 | — | PASS |
| atributos-001 | Logic | AttributesAssemblyTests 5/5 + Test-CheckAssemblies (fixtures regra-1-escrita e regra-1-escrita-ok) | — | PASS |
| frame-data-001 | Logic | FrameSheetBuilderTests 8/8 | — | PASS |
| input-001 | Integration | InputActionAssetTests 7/7 | — | PASS |

[EditMode](evidence/sprint-006-editmode.xml) 437/437 (49 casos novos) e [PlayMode](evidence/sprint-006-playmode.xml) 18 aprovados + 1 inconclusivo de 19 (o mesmo caso de áudio do sprint 5, sem dispositivo no batchmode). [Test-CheckAssemblies](evidence/sprint-006-check-assemblies-fixtures.txt) tudo passou. Check-Assemblies OK com 23 asmdefs; avisos só para Defense e Posture, ainda não criados. Verificação do Input System em [sprint-006-input-system-verificacao.md](evidence/sprint-006-input-system-verificacao.md).

### Bugs Found

Nenhum bug aberto. Achados durante o sprint, todos corrigidos antes do fechamento:
- Regressão no PlayMode causada pela debug-001: o `DevToolsInstaller`, agora real, loga `DevInstall` no boot, e dois testes de ordem de inicialização com `NoUnexpectedReceived` não esperavam a linha (commit fec9d99).
- O `Dispose` da classe gerada do Input System chama `Destroy`, recusado no modo de edição; o teste libera com `DestroyImmediate`.
- Ferramenta: o `close.py` não aceitava épico com hífen (`frame-data`); corrigido, e o yaml daquela story foi atualizado à mão.

### Verdict: APPROVED WITH CONDITIONS

Condições: (1) `AttributeService` é esqueleto que lança `NotImplementedException` até a atributos-003; nada o instala ainda; (2) `ActionDefinition` projeta só `ActionFrameData`; a projeção `ActionAnimationData` entra com `Realm.Foundation.Animation`; (3) disputa LB+X (Slot1) com X (Fraco) no Controle fica para a input-003; (4) seguem dos sprints anteriores: URP e VFX Graph (instalação autorizada, próxima tarefa), `GameTimeBridgeTests` no Editor com áudio, fumaça manual da bootstrap-013, SampleScene como Arena provisória.

### Next Step

Instalar URP e VFX Graph no projeto principal (ADR-016, configuração do spike) e depois planejar o sprint 7: comportamento da ficha (atributos-002/003), resolvedor do lote (dano-002), validação das fichas e leitura do relógio (frame-data), buffer de bordas do Input (input-002/003), registro de passos de módulo na composição.

### Adendo (2026-12-26, depois do fechamento)

- O VFX Graph (`com.unity.visualeffectgraph` 17.7.0) foi instalado no projeto principal; EditMode 437/437 e PlayMode 18 + 1 inconclusivo depois da instalação.
- Correção do sign-off do sprint 5: o projeto principal **já tinha** o URP 17.7.0, com `PC_RPAsset` e `Mobile_RPAsset` nos níveis de qualidade (template URP). O que faltava era só o VFX Graph. A migração da renderização do ADR-016 (Forward+, APV, perfis, Surface Cache GI desligado) continua marcada para o primeiro sprint de arte, como o próprio ADR manda.
- O adaptador real de `VisualEffect` sobre `IPlayRateTarget` (condição da bootstrap-024) fica para o épico de VFX, agora desbloqueado.
