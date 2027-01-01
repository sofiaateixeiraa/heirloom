# Story 001: Estado inicial, época e partida nova

> **Epic**: Estado do mundo\
> **Status**: Complete\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2027-01-01\
> **Criado**: 2026-12-28\
> **Last Updated**: 2027-01-01\
> **Type**: Logic

## Context

Esta história cria o `EstadoDoMundo` com o estado inicial completo, a época e a
partida nova. É o mínimo de que o arranque do jogo precisa para chamar `Iniciar`
e `NovaPartida`.

- GDD: `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-001 (época, 4 mudanças com 3 valores, visitas, exames e marcos)
- ADR Governing Implementation: ADR-0002: Cena raiz fixa, arranque e troca de divisões
- ADR Decision Summary: o estado do mundo é filho da cena raiz e nunca sai da árvore. `NovaPartida` repõe o estado inicial e emite um só `PartidaNova`
- ADR Version: 2026-12-28
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: não usa nenhuma API criada depois do Godot 4.3. `[Signal]` com enums existe no 4.7 sem alterações de assinatura

### Regras a seguir

Valem as regras de implementação do ADR-0002.

## Acceptance Criteria

Vêm de `design/gdd/estado-do-mundo.md` (critérios 1, 2 e a parte do aviso do
16):

- [x] Dado uma partida nova, quando se lê o estado, então a época é presente, as quatro mudanças estão por decidir, nenhuma divisão está visitada, nenhum objeto está examinado e os dois marcos estão por atingir
- [x] Dado a época presente, quando a viagem pede 1962, então a época guardada é 1962 e é emitido um aviso
- [x] Dado a época presente, quando se pede um valor que não existe, então é recusado e a época continua a mesma, sem aviso
- [x] Dado um ouvinte registado e a época em 1962, quando começa uma partida nova, então a época volta a presente e o ouvinte recebe só um `PartidaNova`

## Implementation Notes

Do ADR-0002 e das fronteiras do `architecture.md`:

- O `EstadoDoMundo` é um `Node` que se cria nos testes sem estar na árvore. Não é um autoload nem tem uma `Instance` estática.
- Recebe os dados em `Iniciar(dados)`, chamado uma só vez. O `_Ready` nunca usa outro sistema.
- As perguntas desta história são `Epoca`, `ValorDe`, `TemVisita`, `TemExame` e `TemMarco`. As operações são `DefinirEpoca` e `NovaPartida`.
- Os sinais são `EpocaMudou` e `PartidaNova`. Em C#, o delegate acaba em `EventHandler`, e um método nunca tem o nome de um sinal da mesma classe.
- A época confirma-se com `Enum.IsDefined`. Um pedido recusado devolve `false`, não muda nada e não emite sinal.
- Pedir a época em que a Inês já está também é recusado, como diz o GDD.
- `DefinirEpoca` é só para a viagem no tempo. Qualquer das três épocas pode ser guardada, e quem decide que viagens são permitidas é a viagem.
- A partida nova repõe os valores sem emitir os sinais de cada um.

## Out of Scope

- Story 002: fixar uma mudança
- Story 003: visitas, exames e regresso ao presente
- Story 004: atingir marcos
- Story 007: a partida nova com tudo alterado
- Gravação (Alpha): a interface `IGuardavel`
- Épico das divisões: confirmar que o estado sobrevive à troca de divisão

## Files

- `src/Mundo/EstadoDoMundo.cs`
- `src/Mundo/EstadoDoMundo.cs.uid`
- `src/Mundo/Marco.cs`
- `src/Mundo/Marco.cs.uid`
- `tests/unit/mundo/mundo_estado_inicial_test.cs`
- `tests/unit/mundo/mundo_estado_inicial_test.cs.uid`

## QA Test Cases

Cerca de 7 testes.

- Numa partida nova a época é presente, as quatro mudanças estão por decidir, não há visitas nem exames e os dois marcos estão por atingir
- Pedir 1962 guarda 1962 e emite um `EpocaMudou`
- Pedir 1994 e voltar ao presente também é aceite
- Um valor que não existe devolve `false`, não muda a época e não emite sinal
- Pedir a época atual devolve `false` e não emite sinal
- Partida nova com a época em 1962 volta ao presente e emite um só `PartidaNova`
- A partida nova não emite `EpocaMudou`

## Test Evidence

- Story Type: Logic
- Required evidence: `tests/unit/mundo/mundo_estado_inicial_test.cs`, que tem de existir e passar
- Status: [x] Criado a 2027-01-01, com os 46 testes do projeto a passar

## Dependencies

- Depends on: `production/epics/arranque-e-dados/story-005-dados-de-jogo-e-tabela-real.md`
- Unlocks: `production/epics/estado-do-mundo/story-002-mudancas-ativas-e-fixar-mudou.md`, `production/epics/estado-do-mundo/story-004-marcos-de-progresso.md` e `production/epics/arranque-e-dados/story-006-ordem-do-arranque-e-partida-nova.md`

## Completion Notes

- Completed: 2027-01-01
- Criteria: 4/4 passaram, nenhum adiado
- Deviations: nenhum. Antes de programar, decidiu-se que pedir a época atual é recusado, e isso ficou no GDD do estado do mundo e no plano de testes do sprint 1
- Test Evidence: `tests/unit/mundo/mundo_estado_inicial_test.cs`, com os 46 testes do projeto a passar
- Por testar: a partida nova já limpa as mudanças, as visitas, os exames e os marcos, mas ainda nada os altera. A story 007 testa isso
- Reviewed by: `/code-review`, sem correções obrigatórias. Aplicaram-se as duas sugestões para os testes: ler a época dentro dos avisos e percorrer todos os marcos

## Calls beyond the design

Mantidas a 2027-01-01:

- O aviso `EpocaMudou` leva a época nova, como no `architecture.md`
- As mudanças são identificadas pelo seu número, como no `architecture.md`
- Os marcos têm os valores `PrimeiraViagem` 0 e `PrimeiroRegresso` 1
- Perguntar por uma mudança fora de 1 a 4 devolve `PorDecidir` ou `false`, sem erro registado
- Uma segunda chamada a `Iniciar` troca os dados sem avisar, porque o jogo só o chama uma vez
