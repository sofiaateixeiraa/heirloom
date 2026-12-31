# Story 002: Mudanças ativas e fixar mudou

> **Epic**: Estado do mundo\
> **Status**: Ready\
> **Layer**: Foundation\
> **Estimate**: S\
> **Manifest Version**: 2026-12-30\
> **Criado**: 2026-12-28\
> **Last Updated**: 2026-12-31\
> **Type**: Logic

## Context

Uma mudança fixa-se uma só vez e nunca se desfaz nessa partida. No MVP só a
mudança 1, a da jarra, está ativa. O número de cada uma é o da base de dados,
para as estatísticas não precisarem de tradução.

- GDD: `design/gdd/estado-do-mundo.md`
- Requirement: TR-mundo-001 (4 mudanças com 3 valores) e TR-mundo-006 (o número de cada mudança é o `IdEscolha` do catálogo)
- ADR Governing Implementation: ADR-0003: Formato dos ficheiros de dados e validação ao carregar
- ADR secundário: ADR-0001: Arquitetura de três camadas para as estatísticas de escolhas
- ADR Decision Summary: a lista das mudanças ativas vem da tabela de consequências. Os números são os do catálogo, de 1 a 4, e o jogo nunca lê a base de dados
- ADR Version: 2026-12-28 (ADR-0003) e 2026-12-20 (ADR-0001)
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: não usa nenhuma API criada depois do Godot 4.3

### Regras a seguir

Valem as regras de implementação do ADR-0001 e do ADR-0003.

## Acceptance Criteria

Vêm de `design/gdd/estado-do-mundo.md` (critérios 3, 4 e 7):

- [ ] Dado uma partida nova com a lista de mudanças ativas do MVP, quando se pede para fixar a mudança 2, 3 ou 4, então é recusado e a mudança continua por decidir
- [ ] Dado a lista de mudanças ativas do MVP, quando se pergunta se uma mudança está ativa, então a resposta é sim para a 1 e não para a 2, 3 e 4
- [ ] Dado a mudança 1 por decidir, quando a interação a fixa como mudou, então o valor passa a mudou (opção 1 do catálogo) e é emitido um aviso com o número 1
- [ ] Dado a mudança 1 já fixa em mudou, quando alguém pede para a fixar outra vez, então é recusado, o valor não muda e não há aviso

## Implementation Notes

Do ADR-0003, do ADR-0001 e das fronteiras do `architecture.md`:

- `FixarMudou(mudanca)` é só para a interação, depois de o jogador confirmar. `EstaAtiva(mudanca)` responde a partir dos dados.
- O sinal é `MudancaFixada(mudanca, valor)`.
- Um número fora de 1 a 4 é recusado como qualquer outro pedido inválido.
- Não há nenhuma operação que ponha uma mudança em manteve ou por decidir. O manteve só sai do regresso ao presente, e o por decidir só volta com uma partida nova.
- O envio da escolha à API é das estatísticas. O estado guarda a mudança mesmo sem ligação.
- A comparação dos números com o catálogo já é feita pelo teste da tabela real, no épico `arranque-e-dados`.
- Os testes dão os dados com `Usar`, sem ler ficheiros.

## Out of Scope

- Story 003: fixar o manteve
- Story 006: as quatro mudanças ativas ao mesmo tempo
- Épico da interação: a janela de confirmação
- Estatísticas (Alpha): o envio da escolha

## Files

Lista prevista, a corrigir no fim com os ficheiros alterados:

- `src/Mundo/EstadoDoMundo.cs`
- `tests/unit/mundo/mundo_fixar_mudou_test.cs`

## QA Test Cases

Cerca de 7 testes, com os dados entregues por `Usar`.

- Fixar a mudança 2, 3 ou 4 é recusado e continua por decidir
- `EstaAtiva` é verdadeiro para a 1 e falso para a 2, 3 e 4
- Fixar a mudança 1 passa a mudou e emite `MudancaFixada` com o número 1
- Fixar a mudança 1 outra vez é recusado, sem sinal
- Os números 0 e 5 são recusados, sem sinal

## Test Evidence

- Story Type: Logic
- Required evidence: `tests/unit/mundo/mundo_fixar_mudou_test.cs`, que tem de existir e passar
- Status: [ ] Por criar

## Dependencies

- Depends on: `production/epics/estado-do-mundo/story-001-estado-inicial-epoca-e-partida-nova.md`
- Unlocks: `production/epics/estado-do-mundo/story-003-visitas-exames-e-regresso.md`
