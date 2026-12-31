# Story 004: Marcos de progresso

> **Epic**: Estado do mundo\
> **Status**: Ready\
> **Layer**: Foundation\
> **Estimate**: S\
> **Manifest Version**: 2026-12-30\
> **Criado**: 2026-12-28\
> **Last Updated**: 2026-12-31\
> **Type**: Integration

## Context

Os marcos são acontecimentos que não são escolhas. No MVP há dois, a primeira
viagem e o primeiro regresso, e servem a sistemas que precisam de saber se a
Inês já viajou.

- GDD: `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-001 (marcos de progresso)
- ADR Governing Implementation: ADR-0002: Cena raiz fixa, arranque e troca de divisões
- ADR Decision Summary: cada sistema recebe a referência do estado do mundo no `Iniciar` e faz-lhe perguntas por chamada direta
- ADR Version: 2026-12-28
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: não usa nenhuma API criada depois do Godot 4.3

### Regras a seguir

Valem as regras de implementação do ADR-0002.

## Acceptance Criteria

Vêm de `design/gdd/estado-do-mundo.md` (critérios 9 e 18):

- [ ] Dado os marcos por atingir, quando a Inês faz a primeira viagem e depois o primeiro regresso, então cada marco passa a atingido uma só vez
- [ ] Dado um marco já atingido, quando se pede para o atingir outra vez, então é recusado, continua atingido e não há aviso
- [ ] Dado o primeiro regresso por atingir, quando um sistema pergunta se já aconteceu, então a resposta é não antes do regresso e sim depois

## Implementation Notes

Do GDD e das fronteiras do `architecture.md`:

- `AtingirMarco(marco)` é só para a viagem no tempo, e `TemMarco(marco)` responde a qualquer sistema. O sinal é `MarcoAtingido`.
- Não há nenhuma operação para voltar a não atingido. É assim que esse pedido, que o GDD manda recusar, fica impossível. Só a partida nova repõe os marcos.
- Um marco que não existe no enum é recusado, como qualquer valor inválido.
- A viagem no tempo ainda não existe. O teste usa um sistema simples no lugar dela, que recebe o estado do mundo e lhe faz os pedidos e as perguntas.

## Out of Scope

- Viagem no tempo: decidir quando é a primeira viagem e o primeiro regresso
- Vertical slice: os marcos do diálogo e dos capítulos

## Files

Lista prevista, a corrigir no fim com os ficheiros alterados:

- `src/Mundo/EstadoDoMundo.cs`
- `tests/integration/mundo/mundo_marcos_test.cs`

## QA Test Cases

Cerca de 5 testes, com um sistema simples no lugar da viagem.

- Cada marco passa a atingido uma só vez e emite um `MarcoAtingido`
- Atingir outra vez é recusado, sem sinal
- `TemMarco` do primeiro regresso é falso antes e verdadeiro depois
- Um marco que não existe é recusado
- Uma partida nova repõe os dois marcos

## Test Evidence

- Story Type: Integration
- Required evidence: `tests/integration/mundo/mundo_marcos_test.cs`, que tem de existir e passar
- Status: [ ] Por criar

## Dependencies

- Depends on: `production/epics/estado-do-mundo/story-001-estado-inicial-epoca-e-partida-nova.md`
- Unlocks: `production/epics/estado-do-mundo/story-007-avisos-e-reinicio-completo.md`
