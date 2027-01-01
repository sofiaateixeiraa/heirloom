# Story 006: Mudança de cada objeto e as 16 combinações

> **Epic**: Estado do mundo\
> **Status**: Ready\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2027-01-01\
> **Criado**: 2026-12-28\
> **Last Updated**: 2027-01-01\
> **Type**: Logic

## Context

Qualquer combinação das quatro mudanças tem de dar um presente possível, mesmo
que o MVP só use uma. A interação, a viagem e o feedback precisam também de
saber de que mudança depende um objeto e onde é que ela se faz.

- GDD: `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-001 (4 mudanças com 3 valores) e TR-mundo-006 (o número de cada mudança é o `IdEscolha` do catálogo)
- ADR Governing Implementation: ADR-0003: Formato dos ficheiros de dados e validação ao carregar
- ADR Decision Summary: a linha do passado dá a época e a divisão de cada mudança. Os testes criam a tabela no código e dão-na ao `DadosDeJogo` com `Usar`
- ADR Version: 2026-12-28
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: não usa nenhuma API criada depois do Godot 4.3

### Regras a seguir

Valem as regras de implementação do ADR-0003.

## Acceptance Criteria

Vêm de `design/gdd/estado-do-mundo.md` (critérios 12 e 21, e as duas
tabelas do desenho detalhado) e das fronteiras do `architecture.md`:

- [ ] Dado as quatro mudanças ativas e cada uma das 16 combinações de mudou ou manteve, quando se pede a versão de cada objeto da tabela em cada época, então cada objeto depende só da sua mudança e nenhuma combinação dá erro
- [ ] Dado a mudança 1 manteve, quando a interação pergunta pela mudança da jarra, então recebe o número 1 e o valor manteve, e a jarra não está alterada
- [ ] Dado as quatro mudanças ativas, quando se pergunta a época e a divisão do passado de cada uma, então as respostas são 1962 e sala, 1962 e quarto, 1994 e cozinha, 1994 e escritório
- [ ] Dado as quatro mudanças ativas, quando se pergunta se a mudança 1 tem consequências numa divisão do presente, então a resposta é sim para a sala e não para a cozinha. Quando se pergunta de que mudança depende um objeto que não está na tabela, então a resposta é 0

## Implementation Notes

Do ADR-0003 e das fronteiras do `architecture.md`:

- As perguntas são `MudancaDe(objeto)`, que devolve 0 se o objeto não depende de nenhuma, `EpocaDaMudanca`, `DivisaoDaMudanca` e `TemConsequencia(mudanca, divisao)`, que diz se há objetos dessa mudança no presente dessa divisão.
- A tabela completa do teste segue as duas tabelas do GDD, com os nomes internos `jarra`, `fotografia_da_teresa_e_do_rui`, `carta_do_henrique`, `ferramentas_do_artur`, `telefone`, `frigorifico`, `marcas_da_altura_da_ines`, `fotografia_da_desconhecida`, `album` e `caderno_da_amelia`. Fica numa função que cria os dados, para outros testes a usarem.
- O teste confirma também, sem ler nenhum ficheiro, que as quatro mudanças respondem que estão ativas, como pede o ADR-0003.
- Para chegar ao manteve, o teste marca a visita e o exame e pede o regresso ao presente. Não há atalho para o fixar.
- A época e a divisão de cada mudança nunca ficam escritas no código do jogo. Vêm só da tabela.

## Out of Scope

- `production/epics/arranque-e-dados/story-003-validador-objeto-com-duas-mudancas.md`: recusar a tabela com um objeto em duas mudanças
- Conteúdo das mudanças 2 a 4 na tabela real, que entra com cada uma
- Feedback de consequências: o que se mostra quando há uma consequência na divisão

## Files

Lista prevista, a corrigir no fim com os ficheiros alterados:

- `src/Mundo/EstadoDoMundo.cs`
- `tests/unit/mundo/TabelaDeTeste.cs`
- `tests/unit/mundo/mundo_combinacoes_test.cs`

## QA Test Cases

N/A. Não há casos de teste escritos à parte. A história testa-se pelos critérios
de aceitação acima.

## Test Evidence

- Story Type: Logic
- Required evidence: `tests/unit/mundo/mundo_combinacoes_test.cs`, que tem de existir e passar
- Status: [ ] Por criar

## Dependencies

- Depends on: `production/epics/estado-do-mundo/story-003-visitas-exames-e-regresso.md` e `production/epics/estado-do-mundo/story-005-versao-de-cada-objeto.md`
- Unlocks: os épicos das divisões e da interação
