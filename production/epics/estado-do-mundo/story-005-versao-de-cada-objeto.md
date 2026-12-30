# Story 005: Versão de cada objeto

> **Epic**: Estado do mundo\
> **Status**: Ready\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2026-12-30\
> **Criado**: 2026-12-28\
> **Last Updated**: 2026-12-30\
> **Type**: Logic

## Context

As divisões não leem as mudanças. Perguntam que versão de um objeto mostrar numa
época, e a resposta é só original ou alterada. O que muda em 1962 vê-se também
em 1994, mas o que muda em 1994 não se vê em 1962.

- GDD: `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-001 (as mudanças e a tabela dão a versão de cada objeto)
- ADR Governing Implementation: ADR-0003: Formato dos ficheiros de dados e validação ao carregar
- ADR Decision Summary: a tabela de consequências chega já validada e só o estado do mundo a lê. Os outros sistemas fazem-lhe perguntas
- ADR Version: 2026-12-28
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: não usa nenhuma API criada depois do Godot 4.3

### Regras a seguir

Valem as regras de implementação do ADR-0003.

## Acceptance Criteria

Vêm de `design/gdd/estado-do-mundo.md` (critérios 10, 11, 14 e 20):

- [ ] Dado a mudança 1 por decidir ou manteve, quando se pergunta a versão da jarra no presente, então devolve original (colada). Dado mudou, devolve alterada (inteira)
- [ ] Dado a mudança 1 mudou, quando a interação pergunta se a jarra está alterada, então a resposta é sim. Com por decidir ou manteve é não
- [ ] Dado um objeto que não está na tabela, quando se pede a sua versão, então devolve a versão original e fica um erro registado
- [ ] Dado a mudança 1 mudou, quando se pede a versão da jarra em 1994, então devolve alterada (inteira). Dado a mudança 3 mudou, quando se pede a versão do telefone em 1962, então devolve a original, sem erro

## Implementation Notes

Do GDD, do ADR-0003 e das fronteiras do `architecture.md`:

- A pergunta é `VersaoDe(objeto, epoca)`. Serve também para saber se um objeto está alterado, porque só há duas versões.
- A versão só é alterada quando a mudança do objeto é mudou e há uma linha que se aplica a essa época.
- Para os objetos das mudanças 1 e 2, a resposta em 1994 é a do presente, sem linhas de 1994 na tabela. A regra sai da época da mudança, que é 1962, e não de números escritos no código.
- Um objeto da tabela sem linha para a época pedida devolve original, sem erro. Só um objeto que não está na tabela dá erro.
- O caso do telefone precisa de uma tabela com a mudança 3 ativa, criada no teste e dada com `Usar`.
- O desenho de cada versão é da divisão. O estado do mundo só diz qual é.

## Out of Scope

- Story 006: de que mudança depende um objeto e as 16 combinações
- Épico das divisões: mostrar o desenho de cada versão
- Épico da interação: a frase de dúvida da Inês

## Files

Lista prevista, a corrigir no fim com os ficheiros alterados:

- `src/Mundo/EstadoDoMundo.cs`
- `src/Mundo/Versao.cs`
- `tests/unit/mundo/mundo_versao_dos_objetos_test.cs`

## QA Test Cases

N/A. Não há casos de teste escritos à parte. A história testa-se pelos critérios
de aceitação acima.

## Test Evidence

- Story Type: Logic
- Required evidence: `tests/unit/mundo/mundo_versao_dos_objetos_test.cs`, que tem de existir e passar
- Status: [ ] Por criar

## Dependencies

- Depends on: `production/epics/estado-do-mundo/story-003-visitas-exames-e-regresso.md`
- Unlocks: `production/epics/estado-do-mundo/story-006-mudanca-de-cada-objeto-e-combinacoes.md`
