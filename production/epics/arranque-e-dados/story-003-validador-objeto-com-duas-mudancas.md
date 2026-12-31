# Story 003: Validador recusa um objeto com duas mudanças

> **Epic**: Arranque do jogo e dados de jogo\
> **Status**: Ready\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2026-12-30\
> **Criado**: 2026-12-28\
> **Last Updated**: 2026-12-31\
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

- [ ] Uma tabela em que um objeto depende de duas mudanças é recusada, e o erro diz o nome do objeto
- [ ] Uma tabela e uma linha criadas sem valores são sempre assinaladas pelo validador
- [ ] Com dois problemas diferentes na mesma tabela, ficam os dois erros registados, e cada um diz o ficheiro, o elemento, o campo e o valor
- [ ] Depois de validar, os recursos recebidos têm os mesmos valores que tinham antes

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

Lista prevista, a corrigir no fim com os ficheiros alterados:

- `src/Dados/Epoca.cs`
- `src/Dados/TabelaDeConsequencias.cs`
- `src/Dados/LinhaDeConsequencia.cs`
- `src/Dados/ValidadorDeDados.cs`
- `src/Dados/ResultadoDaValidacao.cs`
- `tests/unit/dados/dados_objeto_com_duas_mudancas_test.cs`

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
- Status: [ ] Por criar

## Dependencies

- Depends on: `production/epics/arranque-e-dados/story-001-cena-janela-escala-e-camadas.md`. Precisa também da issue #18, que cria a pasta `tests/` e instala o gdUnit4
- Unlocks: `production/epics/arranque-e-dados/story-004-validador-restantes-regras-da-tabela.md`
