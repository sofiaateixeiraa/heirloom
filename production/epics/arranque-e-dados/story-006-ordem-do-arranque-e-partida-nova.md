# Story 006: Ordem do arranque e partida nova

> **Epic**: Arranque do jogo e dados de jogo\
> **Status**: Complete\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2027-01-01\
> **Criado**: 2026-12-28\
> **Last Updated**: 2027-01-01\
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
- Engine Notes: a ordem do `_Ready` já foi vista no 4.7.2, em GDScript. Os testes desta história confirmaram-na em C#, e também que os sinais chegam pela ordem das ligações

### Regras a seguir

Valem as regras de implementação do ADR-0002 e do ADR-0003.

## Acceptance Criteria

Vêm do ADR-0002 e do ADR-0003, só com a parte desta história:

- [x] Ao abrir `Jogo.tscn`, os dados são carregados primeiro, depois cada sistema recebe um só `Iniciar`, e `NovaPartida` só é chamada no fim
- [x] Quem está à escuta de `PartidaNova` quando o jogo abre recebe-a uma só vez
- [x] Se `Carregar` devolver `false`, nenhum `Iniciar` é chamado e `PartidaNova` não sai
- [x] Uma pesquisa no projeto do jogo não encontra autoloads, nem uma `Instance` estática, nem chamadas para mudar de cena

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

- `src/Jogo/Jogo.cs`
- `src/Jogo/Jogo.tscn`
- `src/Dados/DadosDeJogo.cs`
- `src/Mundo/EstadoDoMundo.cs`
- `tests/integration/jogo/jogo_arranque_test.cs`
- `tests/integration/jogo/jogo_arranque_test.cs.uid`
- `tests/integration/jogo/DadosEspiao.cs`
- `tests/integration/jogo/DadosEspiao.cs.uid`
- `tests/integration/jogo/EstadoEspiao.cs`
- `tests/integration/jogo/EstadoEspiao.cs.uid`
- `production/qa/evidence/story-006-ordem-do-arranque-e-partida-nova/01-arranque.png`

## QA Test Cases

Cerca de 4 testes.

- Os dados carregam primeiro, cada sistema recebe um só `Iniciar` e a `NovaPartida` é a última chamada
- Quem está à escuta antes de a cena entrar na árvore recebe um só `PartidaNova`
- Com o `Carregar` a devolver `false`, nenhum `Iniciar` é chamado
- Com o `Carregar` a devolver `false`, o `PartidaNova` não sai

Verificação manual:

- [x] Não há autoloads, `Instance` estática nem chamadas para mudar de cena
- [x] O jogo abre `Jogo.tscn` sem erros nem avisos na consola

## Test Evidence

- Story Type: Integration
- Required evidence: `tests/integration/jogo/jogo_arranque_test.cs`, que tem de existir e passar
- Status: [x] Criado a 2027-01-01, com os 51 testes do projeto a passar

## Dependencies

- Depends on: `production/epics/arranque-e-dados/story-001-cena-janela-escala-e-camadas.md`, `production/epics/arranque-e-dados/story-005-dados-de-jogo-e-tabela-real.md` e `production/epics/estado-do-mundo/story-001-estado-inicial-epoca-e-partida-nova.md`
- Unlocks: `production/epics/arranque-e-dados/story-007-mensagem-de-erro-dos-dados.md`

## Completion Notes

- Completed: 2027-01-01
- Criteria: 4/4 passaram, nenhum adiado
- Deviations: nenhum
- Test Evidence: `tests/integration/jogo/jogo_arranque_test.cs`, com os 51 testes do projeto a passar, e a captura em `production/qa/evidence/story-006-ordem-do-arranque-e-partida-nova/`
- Manual checks: o jogo abriu `Jogo.tscn` sem erros nem avisos na consola. A pesquisa não encontrou autoloads, `Instance` estática nem chamadas para mudar de cena
- Reviewed by: `/code-review`, sem correções obrigatórias. Aplicaram-se as duas sugestões para os testes: não exigir uma ordem entre os `_Ready` dos sistemas e chamar o `_Ready` original nas classes de teste

## Calls beyond the design

Mantidas a 2027-01-01:

- `Carregar`, `Iniciar` e `NovaPartida` são `virtual` para os testes os poderem substituir, em `src/Dados/DadosDeJogo.cs` e `src/Mundo/EstadoDoMundo.cs`
- Cada sistema é um nó com o nome da classe, que o `Jogo` obtém com `GetNode`, em `src/Jogo/Jogo.cs` e `src/Jogo/Jogo.tscn`
