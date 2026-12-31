# Story 006: Ordem do arranque e partida nova

> **Epic**: Arranque do jogo e dados de jogo\
> **Status**: Ready\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2026-12-30\
> **Criado**: 2026-12-28\
> **Last Updated**: 2026-12-31\
> **Type**: Integration

## Context

Um sistema que se ligue tarde perde o aviso de reinício e fica com um estado
antigo. O Jogo resolve isto com uma ordem fixa: lê os dados, inicia cada sistema
e só no fim pede a partida nova. Se os dados forem recusados, para no primeiro
passo.

- GDD: não tem. O requisito vem de `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-004 (o aviso de reinício só sai depois de todos os sistemas estarem à escuta)
- ADR Governing Implementation: ADR-0002: Cena raiz fixa, arranque e troca de divisões
- ADR secundário: ADR-0003: Formato dos ficheiros de dados e validação ao carregar
- ADR Decision Summary: o `_Ready` do Jogo chama o `Iniciar` de cada sistema por ordem e passa-lhe as referências. `NovaPartida` é o último passo
- ADR Version: 2026-12-28 (os dois)
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: a ordem do `_Ready` já foi vista no 4.7.2, em GDScript. Falta repetir em C# e confirmar que os sinais chegam pela ordem das ligações

### Regras a seguir

Valem as regras de implementação do ADR-0002 e do ADR-0003.

## Acceptance Criteria

Vêm do ADR-0002 e do ADR-0003, só com a parte desta história:

- [ ] Ao abrir `Jogo.tscn`, os dados são carregados primeiro, depois cada sistema recebe um só `Iniciar`, e `NovaPartida` só é chamada no fim
- [ ] Quem está à escuta de `PartidaNova` quando o jogo abre recebe-a uma só vez
- [ ] Se `Carregar` devolver `false`, nenhum `Iniciar` é chamado e `PartidaNova` não sai
- [ ] Uma pesquisa no projeto do jogo não encontra autoloads, nem uma `Instance` estática, nem chamadas para mudar de cena

## Implementation Notes

Do ADR-0002 e do ADR-0003:

- Nesta história o arranque tem três passos: `Dados.Carregar()`, `Estado.Iniciar(dados)` e `Estado.NovaPartida()`. Cada sistema seguinte entra quando é feito, na posição da lista "Arranque" do ADR-0002, sempre antes de `NovaPartida`.
- O `_Ready` de um sistema nunca usa outro sistema. Tudo o que depende de outros fica no `Iniciar`.
- Os sistemas são filhos diretos do Jogo e nunca saem da árvore.
- O código nunca chama `ChangeSceneToFile`, `ChangeSceneToPacked`, `ChangeSceneToNode` nem `ReloadCurrentScene`.
- Um teste pode ligar-se a `PartidaNova` depois de instanciar a cena e antes de a pôr na árvore, porque os filhos já existem nesse momento.
- O teste dos dados recusados não pode apagar nem alterar o ficheiro real. A forma de simular a recusa escolhe-se na implementação, sem mudar os contratos dos ADR.

## Out of Scope

- Story 007: a mensagem que aparece quando os dados são recusados
- Épico do estado do mundo: o que `Iniciar` e `NovaPartida` fazem por dentro
- Épico das divisões: carregar a sala depois do aviso e trocar de divisão
- Viagem no tempo: o aviso `ReinicioConcluido`

## Files

Lista prevista, a corrigir no fim com os ficheiros alterados:

- `src/Jogo/Jogo.cs`
- `src/Jogo/Jogo.tscn`
- `tests/integration/jogo/jogo_arranque_test.cs`

## QA Test Cases

Cerca de 4 testes.

- Os dados carregam primeiro, cada sistema recebe um só `Iniciar` e a `NovaPartida` é a última chamada
- Quem está à escuta antes de a cena entrar na árvore recebe um só `PartidaNova`
- Com o `Carregar` a devolver `false`, nenhum `Iniciar` é chamado
- Com o `Carregar` a devolver `false`, o `PartidaNova` não sai

Verificação manual:

- [ ] Não há autoloads, `Instance` estática nem chamadas para mudar de cena
- [ ] O jogo abre `Jogo.tscn` sem erros nem avisos na consola

## Test Evidence

- Story Type: Integration
- Required evidence: `tests/integration/jogo/jogo_arranque_test.cs`, que tem de existir e passar
- Status: [ ] Por criar

## Dependencies

- Depends on: `production/epics/arranque-e-dados/story-001-cena-janela-escala-e-camadas.md`, `production/epics/arranque-e-dados/story-005-dados-de-jogo-e-tabela-real.md` e `production/epics/estado-do-mundo/story-001-estado-inicial-epoca-e-partida-nova.md`
- Unlocks: `production/epics/arranque-e-dados/story-007-mensagem-de-erro-dos-dados.md`
