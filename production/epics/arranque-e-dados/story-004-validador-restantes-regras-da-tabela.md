# Story 004: Restantes regras da tabela de consequências

> **Epic**: Arranque do jogo e dados de jogo\
> **Status**: Complete\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2027-01-01\
> **Criado**: 2026-12-28\
> **Last Updated**: 2027-01-01\
> **Type**: Logic

## Context

A linha do passado é que dá a época e a divisão de cada mudança, por isso uma
tabela incompleta deixaria o estado do mundo sem resposta. Esta história junta
ao validador as outras regras da tabela, incluindo o caso que só fica registado.

- GDD: não tem. O requisito vem de `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-002 (tabela de consequências num ficheiro de dados, validada ao carregar)
- ADR Governing Implementation: ADR-0003: Formato dos ficheiros de dados e validação ao carregar
- ADR Decision Summary: uma tabela com valores inválidos é recusada inteira. Uma mudança ativa sem linhas no presente só dá um erro registado
- ADR Version: 2026-12-28
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: o Godot aceita uma época que não existe e deixa a `null` um `StringName` por preencher, como se viu no 4.7.2

### Regras a seguir

Valem as regras de implementação do ADR-0003.

## Acceptance Criteria

Vêm do ADR-0003, só com a parte desta história:

- [x] A tabela é recusada, com um erro para cada caso, se tiver uma mudança fora de 1 a 4, uma época que não existe, um nome vazio ou duas linhas iguais para o mesmo objeto e época
- [x] Uma tabela com uma linha vazia, ou com uma das listas obrigatórias vazia, é recusada com um erro e sem exceção
- [x] A tabela é recusada se uma mudança ativa não tiver exatamente uma linha no passado, tanto com nenhuma como com duas
- [x] Se uma mudança ativa não tiver linhas no presente, fica um erro registado e a tabela é aceite

## Implementation Notes

Do ADR-0003:

- As épocas confirmam-se com `Enum.IsDefined`, porque o Godot aceita qualquer número.
- O validador conta com elementos `null` nas listas e com nomes `null` ou vazios. Uma exceção a meio do carregamento impediria a mensagem de erro.
- O passado é 1994 ou 1962. O presente é só `Epoca.Presente`.
- Os limites 1 e 4 ficam no validador, com o nome do GDD de onde vêm, `estado-do-mundo.md`.
- Um erro que não recusa a tabela tem de se distinguir dos que a recusam, para o carregamento saber se pode continuar.

## Out of Scope

- Story 005: ler o ficheiro real e comparar as mudanças com o catálogo
- Épico das divisões: confirmar que a divisão de cada linha existe no `divisoes.tres`
- Épico da interação: confirmar que cada objeto da tabela existe no `interacao.tres`

## Files

- `src/Dados/ValidadorDeDados.cs`
- `src/Dados/ResultadoDaValidacao.cs`
- `tests/unit/dados/dados_regras_da_tabela_test.cs`
- `tests/unit/dados/dados_regras_da_tabela_test.cs.uid`
- `tests/unit/dados/dados_objeto_com_duas_mudancas_test.cs`

## QA Test Cases

Cerca de 14 testes. Cada caso inválido dá um erro.

- Mudança 0 e 5 recusadas, 1 e 4 aceites
- Época -1 e 3 recusadas
- Nome vazio e nome `null`
- Duas linhas iguais para o mesmo objeto e época
- Linha `null`, lista de linhas vazia e lista de mudanças ativas vazia, sem exceção
- Mudança ativa sem linha no passado
- Mudança ativa com duas linhas no passado, incluindo uma em 1994 e outra em 1962
- Mudança ativa sem linhas no presente, em que fica um erro registado e a tabela é aceite

## Test Evidence

- Story Type: Logic
- Required evidence: `tests/unit/dados/dados_regras_da_tabela_test.cs`, que tem de existir e passar
- Status: [x] Criado a 2027-01-01, com os 31 testes do projeto a passar

## Dependencies

- Depends on: `production/epics/arranque-e-dados/story-003-validador-objeto-com-duas-mudancas.md`
- Unlocks: `production/epics/arranque-e-dados/story-005-dados-de-jogo-e-tabela-real.md`

## Completion Notes

- Completed: 2027-01-01
- Criteria: 4/4 passaram, nenhum adiado
- Deviations: o resultado tem também a lista `ErrosSemRecusa`, que não estava no contrato do ADR-0003. O ADR foi atualizado. Fica por confirmar na story 005 se um `.tres` com um recurso de outra classe em `Linhas` faz o `Validar` lançar `InvalidCastException`
- Test Evidence: `tests/unit/dados/dados_regras_da_tabela_test.cs`, com os 31 testes do projeto a passar
- Reviewed by: `/code-review`, sem correções obrigatórias. Depois da revisão, a contagem das linhas passou para um método próprio, uma mudança fora dos limites deixou de dar dois erros e juntaram-se os testes em falta

## Calls beyond the design

Mantidas a 2027-01-01, todas em `src/Dados/ValidadorDeDados.cs`:

- O limite de 1 a 4 vale também para a lista `MudancasAtivas`
- Uma mudança repetida em `MudancasAtivas` é aceite
- Duas linhas são iguais se tiverem o mesmo objeto e época, mesmo com mudança ou divisão diferente, com um erro por par
- Uma mudança -1 numa linha só dá o erro de estar por preencher
- Uma lista de linhas vazia ou uma mudança fora dos limites não dão também erros de passado ou presente
- Os textos das mensagens de erro
