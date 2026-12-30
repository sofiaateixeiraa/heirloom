# Story 007: Avisos e reinício completo

> **Epic**: Estado do mundo\
> **Status**: Ready\
> **Layer**: Foundation\
> **Estimate**: S\
> **Manifest Version**: 2026-12-30\
> **Criado**: 2026-12-28\
> **Last Updated**: 2026-12-30\
> **Type**: Logic

## Context

Os outros sistemas só sabem que alguma coisa mudou pelos avisos. Um aviso a mais
mostraria uma consequência duas vezes, e um a menos deixaria a casa
desatualizada. Esta história confirma a regra em todas as operações, já com o
sistema completo.

- GDD: `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-003 (um aviso por cada valor alterado, um só aviso de reinício e nenhum aviso num pedido recusado)
- ADR Governing Implementation: ADR-0002: Cena raiz fixa, arranque e troca de divisões
- ADR Decision Summary: os sinais são diretos, sem barramento de eventos, e `NovaPartida` emite um só `PartidaNova`. A regra de um aviso por valor não tem um ADR próprio e está nas fronteiras do `architecture.md`
- ADR Version: 2026-12-28
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: em C#, um sinal próprio ligado com `+=` não se desliga sozinho quando quem ouve é libertado

### Regras a seguir

Valem as regras de implementação do ADR-0002.

## Acceptance Criteria

Vêm de `design/gdd/estado-do-mundo.md` (critérios 15 e 16):

- [ ] Dado um ouvinte registado, quando a época, uma mudança, uma visita, um exame ou um marco muda, então o ouvinte recebe um aviso por cada alteração
- [ ] Dado um ouvinte registado, quando um pedido é recusado, então não recebe nenhum aviso
- [ ] Dado um estado com a mudança 1 mudou, época 1962 e o primeiro regresso atingido, quando começa uma partida nova, então o estado volta ao inicial e os ouvintes recebem um só aviso, o de reinício

## Implementation Notes

Do ADR-0002 e das fronteiras do `architecture.md`:

- Os sinais são `EpocaMudou`, `MudancaFixada`, `VisitaMarcada`, `ExameMarcado`, `MarcoAtingido` e `PartidaNova`.
- O regresso ao presente pode dar vários avisos, um por cada valor que muda. Quando a época já é o presente, não há aviso de época.
- O valor já está guardado quando o aviso sai, para quem ouve poder perguntar logo.
- O ouvinte do teste conta os seis sinais, para apanhar um aviso a mais de outro tipo.
- As operações já emitem os seus sinais desde as histórias anteriores. O que falta aqui é o que os testes mostrarem.

## Out of Scope

- `production/epics/arranque-e-dados/story-006-ordem-do-arranque-e-partida-nova.md`: garantir que todos já estão à escuta quando o jogo abre
- Gravação (Alpha): o aviso depois de restaurar uma cópia

## Files

Lista prevista, a corrigir no fim com os ficheiros alterados:

- `src/Mundo/EstadoDoMundo.cs`
- `tests/unit/mundo/mundo_avisos_test.cs`

## QA Test Cases

N/A. Não há casos de teste escritos à parte. A história testa-se pelos critérios
de aceitação acima.

## Test Evidence

- Story Type: Logic
- Required evidence: `tests/unit/mundo/mundo_avisos_test.cs`, que tem de existir e passar
- Status: [ ] Por criar

## Dependencies

- Depends on: `production/epics/estado-do-mundo/story-003-visitas-exames-e-regresso.md` e `production/epics/estado-do-mundo/story-004-marcos-de-progresso.md`
- Unlocks: None
