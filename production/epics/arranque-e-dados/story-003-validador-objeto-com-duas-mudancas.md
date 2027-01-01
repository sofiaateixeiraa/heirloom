# Story 003: Validador recusa um objeto com duas mudanças

> **Epic**: Arranque do jogo e dados de jogo\
> **Status**: Complete\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2027-01-01\
> **Criado**: 2026-12-28\
> **Last Updated**: 2027-01-01\
> **Type**: Logic

## Context

Cada objeto depende de uma só mudança, e é isso que garante que todas as
combinações dão um presente possível. O Godot lê um `.tres` errado sem avisar,
por isso a regra tem de ser confirmada em código. Esta história cria as classes
da tabela de consequências e o validador, com a primeira regra.

- GDD: não tem. O requisito vem de `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-002 (tabela de consequências recusada se um objeto depender de duas mudanças)
- ADR Governing Implementation: ADR-0003: Formato dos ficheiros de dados e validação ao carregar
- ADR Decision Summary: os dados são `.tres` com classes `[GlobalClass]`. O `ValidadorDeDados` recebe os recursos já lidos e devolve os dados aceites, os erros e os avisos
- ADR Version: 2026-12-28
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: não usa nenhuma API criada depois do Godot 4.3. `[Export]` com `private set` já foi visto no 4.7.2 em C#. Falta confirmar as classes reais no inspetor

### Regras a seguir

Valem as regras de implementação do ADR-0003.

## Acceptance Criteria

Vêm do ADR-0003, só com a parte desta história:

- [x] Uma tabela em que um objeto depende de duas mudanças é recusada, e o erro diz o nome do objeto
- [x] Uma tabela e uma linha criadas sem valores são sempre assinaladas pelo validador
- [x] Com dois problemas diferentes na mesma tabela, ficam os dois erros registados, e cada um diz o ficheiro, o elemento, o campo e o valor
- [x] Depois de validar, os recursos recebidos têm os mesmos valores que tinham antes

## Implementation Notes

Do ADR-0003:

- As classes herdam de `Resource`, têm `[GlobalClass]`, propriedades com `private set`, um construtor vazio para o Godot e outro com os campos para os testes. Cada uma fica num ficheiro com o mesmo nome.
- O valor por omissão de cada campo obrigatório é inválido de propósito: -1 nos números e nas épocas, e vazio nos nomes.
- A tabela tem a lista das mudanças ativas e as linhas. Cada linha tem o objeto, a mudança, a época e a divisão.
- `Epoca` é o enum do `architecture.md`: `Presente = 0`, `Ano1994 = 1` e `Ano1962 = 2`.
- O `ValidadorDeDados` é uma classe C# sem `Node`. Não lê ficheiros, não escreve na consola e nunca para no primeiro problema.
- Os dados aceites são copiados para coleções do .NET e expostos como `IReadOnlyList`.
- Os testes criam os recursos no código. Correm dentro do Godot, porque um `Resource` precisa do motor.

## Out of Scope

- Story 004: as restantes regras da tabela
- Story 005: ler o ficheiro e escrever os erros na consola
- Épicos dos outros sistemas: as classes e as regras dos outros ficheiros de dados. Dois erros em ficheiros diferentes confirmam-se quando houver o segundo ficheiro

## Files

- `src/Dados/Epoca.cs`
- `src/Dados/Epoca.cs.uid`
- `src/Dados/TabelaDeConsequencias.cs`
- `src/Dados/TabelaDeConsequencias.cs.uid`
- `src/Dados/LinhaDeConsequencia.cs`
- `src/Dados/LinhaDeConsequencia.cs.uid`
- `src/Dados/ValidadorDeDados.cs`
- `src/Dados/ValidadorDeDados.cs.uid`
- `src/Dados/ResultadoDaValidacao.cs`
- `src/Dados/ResultadoDaValidacao.cs.uid`
- `tests/unit/dados/dados_objeto_com_duas_mudancas_test.cs`
- `tests/unit/dados/dados_objeto_com_duas_mudancas_test.cs.uid`

## QA Test Cases

Cerca de 5 testes.

- Um objeto com linhas de duas mudanças é recusado e o erro tem o nome do objeto
- Um objeto com várias linhas da mesma mudança é aceite
- Uma tabela e uma linha sem valores são assinaladas
- Dois problemas diferentes dão dois erros, cada um com ficheiro, elemento, campo e valor
- Os recursos recebidos ficam iguais depois de validar

## Test Evidence

- Story Type: Logic
- Required evidence: `tests/unit/dados/dados_objeto_com_duas_mudancas_test.cs`, que tem de existir e passar
- Status: [x] Criado a 2027-01-01, com 7 testes a passar

## Dependencies

- Depends on: `production/epics/arranque-e-dados/story-001-cena-janela-escala-e-camadas.md`. Precisa também da issue #18, que cria a pasta `tests/` e instala o gdUnit4
- Unlocks: `production/epics/arranque-e-dados/story-004-validador-restantes-regras-da-tabela.md`

## Completion Notes

- Completed: 2027-01-01
- Criteria: 4/4 passaram, nenhum adiado
- Deviations: nenhum. Gravar e voltar a ler um `.tres` com uma linha em `Presente` foi confirmado numa cópia do projeto. Falta só ver as classes no inspetor do Godot
- Test Evidence: `tests/unit/dados/dados_objeto_com_duas_mudancas_test.cs`, com 7 testes a passar
- Reviewed by: `/code-review`, sem correções obrigatórias. O método `Validar` foi dividido e o teste da cópia reforçado, como a revisão sugeriu

## Calls beyond the design

Mantidas a 2027-01-01, todas em `src/Dados/ValidadorDeDados.cs`:

- Os erros têm o texto "Ficheiro X, elemento Y, campo Z, valor W: problema". As linhas contam-se a partir de 0, e cada objeto dá um só erro com todas as mudanças
- Qualquer erro recusa a tabela inteira, e uma tabela recusada devolve listas vazias
- Os nomes dos objetos distinguem maiúsculas de minúsculas. As linhas sem objeto ou sem mudança ficam fora da regra de uma só mudança, e um -1 nas mudanças ativas ainda não é assinalado
- O `ValidadorDeDados` é `static`, com `Validar(tabela, ficheiro)`. Não trata uma tabela `null`, copia a lista de linhas mas não cada linha, e devolve uma lista de avisos ainda vazia
