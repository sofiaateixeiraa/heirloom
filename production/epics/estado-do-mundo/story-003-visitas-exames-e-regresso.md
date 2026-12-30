# Story 003: Visitas, exames e regresso ao presente

> **Epic**: Estado do mundo\
> **Status**: Ready\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2026-12-30\
> **Criado**: 2026-12-28\
> **Last Updated**: 2026-12-30\
> **Type**: Logic

## Context

Regressar sem mexer no objeto também é uma escolha, mas só se a Inês o tiver
examinado. Um jogador perdido, que chegou e voltou logo, não pode perder a
mudança sem saber que ela existia.

- GDD: `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-001 (mudanças com 3 valores, visitas e exames)
- ADR Governing Implementation: ADR-0002: Cena raiz fixa, arranque e troca de divisões
- ADR Decision Summary: o estado da partida vive todo no estado do mundo, fora das divisões, e os outros sistemas escrevem nele por chamadas diretas
- ADR Version: 2026-12-28
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: não usa nenhuma API criada depois do Godot 4.3

### Regras a seguir

Valem as regras de implementação do ADR-0002.

## Acceptance Criteria

Vêm de `design/gdd/estado-do-mundo.md` (critérios 5, 6, 7 e 8):

- [ ] Dado a mudança 1 por decidir, a visita à sala de 1962 marcada e a jarra examinada, quando se pede o regresso ao presente sem a mudança ter sido feita, então a mudança passa a manteve (opção 2 do catálogo)
- [ ] Dado a mudança 1 por decidir e a visita à sala de 1962 por marcar, ou marcada com a jarra por examinar, quando se pede o regresso ao presente, então a mudança continua por decidir
- [ ] Dado a mudança 1 já fixa em manteve, quando alguém pede para a fixar como mudou, então é recusado, o valor não muda e não há aviso
- [ ] Dado a Inês na sala de 1962, quando faz a mudança e regressa ao presente no mesmo instante, então o valor final é mudou

## Implementation Notes

Do GDD e das fronteiras do `architecture.md`:

- `MarcarVisita` e `RegressarAoPresente` são só para a viagem no tempo. `MarcarExame` é só para a interação.
- `RegressarAoPresente` muda a época para presente e fixa como manteve as mudanças ativas, visitadas, examinadas e ainda por decidir. Não há outra forma de fixar o manteve.
- O exame só se marca com a mudança ativa e por decidir, e na época em que ela se faz. Essa época vem da linha do passado da tabela.
- A visita e o exame têm uma marca por mudança e só voltam atrás numa partida nova.
- Os sinais são `VisitaMarcada`, `ExameMarcado`, `MudancaFixada` e `EpocaMudou`, um por cada valor que muda.

## Out of Scope

- Story 004: o marco do primeiro regresso, que a viagem no tempo pede à parte
- Story 007: contar os avisos de todas as operações
- Viagem no tempo: decidir quando a Inês entrou na divisão da mudança
- Épico da interação: decidir quando o objeto foi examinado

## Files

Lista prevista, a corrigir no fim com os ficheiros alterados:

- `src/Mundo/EstadoDoMundo.cs`
- `tests/unit/mundo/mundo_regresso_ao_presente_test.cs`

## QA Test Cases

N/A. Não há casos de teste escritos à parte. A história testa-se pelos critérios
de aceitação acima.

## Test Evidence

- Story Type: Logic
- Required evidence: `tests/unit/mundo/mundo_regresso_ao_presente_test.cs`, que tem de existir e passar
- Status: [ ] Por criar

## Dependencies

- Depends on: `production/epics/estado-do-mundo/story-002-mudancas-ativas-e-fixar-mudou.md`
- Unlocks: `production/epics/estado-do-mundo/story-005-versao-de-cada-objeto.md`, `production/epics/estado-do-mundo/story-006-mudanca-de-cada-objeto-e-combinacoes.md` e `production/epics/estado-do-mundo/story-007-avisos-e-reinicio-completo.md`
