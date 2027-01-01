# Story 005: DadosDeJogo e tabela de consequências real

> **Epic**: Arranque do jogo e dados de jogo\
> **Status**: Complete\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2027-01-01\
> **Criado**: 2026-12-28\
> **Last Updated**: 2027-01-01\
> **Type**: Integration

## Context

O validador já sabe recusar uma tabela, mas ninguém a lê. Esta história cria o
nó que lê os ficheiros de dados, escreve os erros na consola e guarda o que foi
aceite, e cria a tabela de consequências do MVP.

- GDD: não tem. O requisito vem de `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-002 (tabela de consequências num ficheiro de dados)
- ADR Governing Implementation: ADR-0003: Formato dos ficheiros de dados e validação ao carregar
- ADR Decision Summary: o `DadosDeJogo` é o único que lê `assets/data/`. O `Carregar` lê e valida, e o `Usar` guarda o resultado e devolve `false` se um ficheiro essencial foi recusado
- ADR Version: 2026-12-28
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: ficheiros em falta e a mesma instância em duas leituras já foram vistos no 4.7.2 em C#. Falta confirmar as classes reais no inspetor e no jogo exportado

### Regras a seguir

Valem as regras de implementação do ADR-0003.

## Acceptance Criteria

Vêm do ADR-0003, só com a parte desta história:

- [x] A `tabela_de_consequencias.tres` do MVP carrega sem erros nem avisos, e o `Carregar` devolve `true`
- [x] Se o ficheiro da tabela faltar ou tiver a classe errada, o resultado é `false`, com um erro na consola e sem exceção
- [x] Cada mudança da tabela existe como `IdEscolha` em `database/dados_iniciais.sql`, com as opções 1 e 2 iguais às do enum `ValorMudanca`
- [x] Uma pesquisa no código e nas cenas do jogo só encontra `assets/data/` no `DadosDeJogo`

## Implementation Notes

Do ADR-0003:

- O `Carregar` é chamado uma só vez, pelo Jogo, e acaba a chamar o `Usar`. Fora dele, só os testes chamam o `Usar`, uma vez por cada `DadosDeJogo`.
- Os dados aceites ficam disponíveis mesmo quando o `Usar` devolve `false`.
- O `Usar` escreve na consola as duas listas de erros do resultado, `Erros` e `ErrosSemRecusa`, e os avisos. Só os `Erros` o fazem devolver `false`.
- A leitura usa `ResourceLoader.Load(caminho) as Tipo` e testa `null`. A forma genérica lança uma exceção quando o tipo é outro.
- O caminho é uma constante. O código não usa `FileAccess` nem percorre a pasta, e nenhuma cena aponta para o ficheiro.
- O `.tres` edita-se no inspetor, depois de compilar o projeto.
- No MVP só a mudança 1 está ativa. As linhas dela são a jarra e a fotografia da Teresa e do Rui na sala do presente, e a jarra na sala de 1962. As linhas das outras mudanças entram com elas. Os nomes internos são `jarra` e `fotografia_da_teresa_e_do_rui`.
- O `ValorMudanca` é o do `architecture.md`: `PorDecidir = 0`, `Mudou = 1` e `Manteve = 2`.
- O teste do catálogo lê o ficheiro SQL. O jogo nunca o lê.
- Nesta altura, a tabela é o único ficheiro pedido. Os outros entram com o sistema que os lê.

Decididas nesta história:

- Para os testes, o `Carregar()` chama um método `internal` que recebe o caminho da tabela. No jogo, o `Carregar()` passa sempre a constante, e só os testes chamam o outro método diretamente.
- Se a leitura devolver `null`, o `DadosDeJogo` não chama o `Validar`, que não aceita `null`. Cria um resultado recusado, com um erro que diz o ficheiro, e passa-o ao `Usar`.
- Com um recurso de outra classe em `Linhas`, o Godot 4.7.2 escreve um erro na consola e deixa a lista vazia, sem lançar uma exceção. O validador recusa a tabela por ter a lista vazia, por isso não precisa de mudanças. Visto a 2027-01-01 numa cópia do projeto.
- A tabela desse teste fica em `tests/integration/dados/`, fora de `assets/data/`.

## Out of Scope

- Story 006: chamar o `Carregar` no arranque
- Story 007: a mensagem de erro para o jogador
- Épico do estado do mundo: responder às perguntas sobre a tabela, incluindo o teste com as quatro mudanças ativas
- Jogo exportado: confirmar os dados logo que haja a primeira versão exportada, que tem de incluir `assets/data/`

## Files

- `src/Dados/DadosDeJogo.cs`
- `src/Dados/DadosDeJogo.cs.uid`
- `src/Dados/ValorMudanca.cs`
- `src/Dados/ValorMudanca.cs.uid`
- `src/Jogo/Jogo.tscn`
- `assets/data/tabela_de_consequencias.tres`
- `tests/integration/dados/dados_tabela_real_test.cs`
- `tests/integration/dados/dados_tabela_real_test.cs.uid`
- `tests/integration/dados/tabela_com_outra_classe.tres`

## QA Test Cases

Cerca de 5 testes.

- A tabela do MVP carrega sem erros nem avisos e o `Carregar` devolve `true`
- Um caminho que não existe devolve `false` sem exceção
- Um caminho para um recurso de outra classe, `res://src/Jogo/Jogo.tscn`, devolve `false` sem exceção
- Uma tabela de teste com um recurso de outra classe em `Linhas` devolve `false` sem exceção
- Cada mudança da tabela existe em `database/dados_iniciais.sql` como `IdEscolha`, com as opções 1 e 2 iguais às de `ValorMudanca`

Os testes de ficheiro em falta ou errado não podem alterar a tabela real.

Verificação manual:

- [x] Com o ficheiro da tabela em falta aparece um erro na consola
- [x] Uma pesquisa no código e nas cenas do jogo só encontra `assets/data/` no `DadosDeJogo`

## Test Evidence

- Story Type: Integration
- Required evidence: `tests/integration/dados/dados_tabela_real_test.cs`, que tem de existir e passar
- Status: [x] Criado a 2027-01-01, com os 38 testes do projeto a passar

## Dependencies

- Depends on: `production/epics/arranque-e-dados/story-004-validador-restantes-regras-da-tabela.md`
- Unlocks: `production/epics/arranque-e-dados/story-006-ordem-do-arranque-e-partida-nova.md` e `production/epics/estado-do-mundo/story-001-estado-inicial-epoca-e-partida-nova.md`

## Completion Notes

- Completed: 2027-01-01
- Criteria: 4/4 passaram, nenhum adiado
- Deviations: a tabela foi gravada pelo Godot a partir de um script e não no inspetor. Falta abri-la lá para confirmar as classes. Um recurso de outra classe em `Linhas` deixa a lista vazia e a tabela é recusada sem `InvalidCastException`, o que fecha a dúvida deixada na story 004
- Test Evidence: `tests/integration/dados/dados_tabela_real_test.cs`, com os 38 testes do projeto a passar
- Manual checks: sem o ficheiro da tabela, numa cópia do projeto, o `Carregar` devolveu `false` e o erro apareceu na consola. A pesquisa por `assets/data/` só encontrou o `DadosDeJogo`
- Reviewed by: `/code-review`, sem correções obrigatórias. Depois da revisão, juntou-se um teste que confirma que a tabela com um recurso de outra classe abre e fica com as linhas vazias

## Calls beyond the design

Mantidas a 2027-01-01:

- O texto do erro quando a tabela não se consegue ler, em `src/Dados/DadosDeJogo.cs`: `Ficheiro <nome>: não foi possível ler uma tabela de consequências`
