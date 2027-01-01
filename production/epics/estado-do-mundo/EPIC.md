# Epic: Estado do mundo

> **Layer**: Foundation\
> **GDD**: `design/gdd/estado-do-mundo.md`\
> **Architecture Module**: Estado do mundo\
> **Status**: Ready\
> **Criado**: 2026-12-28\
> **Atualizado**: 2027-01-01\
> **Stories**: 7 stories

## Visão geral

O estado do mundo guarda a época em que a Inês está, o que ela mudou no passado,
as visitas, os exames, os marcos e a tabela de consequências. Não desenha nada.
Responde a perguntas, aceita pedidos de escrita dos sistemas autorizados e emite
um sinal por cada alteração, para as divisões, a viagem no tempo e os outros
concordarem sobre o que mudou.

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
| ---- | ---- | ---- |
| ADR-0001: Arquitetura de três camadas para as estatísticas de escolhas | O jogo, a API e a base de dados ficam separados, e os números das escolhas são os do catálogo da base de dados | HIGH |
| ADR-0002: Cena raiz fixa, arranque e troca de divisões | A cena `Jogo.tscn` nunca se muda, liga os sistemas por ordem fixa e só a divisão é trocada | HIGH |
| ADR-0003: Formato dos ficheiros de dados e validação ao carregar | Ficheiros `.tres` com classes `[GlobalClass]`, lidos e validados no primeiro passo do arranque | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
| ---- | ---- | ---- |
| TR-mundo-001 | Época, 4 mudanças com 3 valores, visitas, exames e marcos, que sobrevivem à troca de divisão | ADR-0002 |
| TR-mundo-003 | Um aviso por cada valor alterado, um só aviso de reinício e nenhum aviso num pedido recusado | ADR-0002, parcial (resto no `architecture.md`) |
| TR-mundo-005 | Cópia e restauração atómicas do estado, com inteiros validados (Alpha) | Sem ADR (ADR-0006 por escrever) |
| TR-mundo-006 | O número de cada mudança é o `IdEscolha` do catálogo da base de dados | ADR-0001 e ADR-0003 |

O TR-mundo-002 e o TR-mundo-004 estão no épico `arranque-e-dados`. O
TR-mundo-005 só é preciso no Alpha.

## Stories

| # | Story | Type | Status | ADR |
| ---- | ---- | ---- | ---- | ---- |
| 001 | [Estado inicial, época e partida nova](story-001-estado-inicial-epoca-e-partida-nova.md) | Logic | Complete | ADR-0002 |
| 002 | [Mudanças ativas e fixar mudou](story-002-mudancas-ativas-e-fixar-mudou.md) | Logic | Ready | ADR-0003 |
| 003 | [Visitas, exames e regresso ao presente](story-003-visitas-exames-e-regresso.md) | Logic | Ready | ADR-0002 |
| 004 | [Marcos de progresso](story-004-marcos-de-progresso.md) | Integration | Ready | ADR-0002 |
| 005 | [Versão de cada objeto](story-005-versao-de-cada-objeto.md) | Logic | Ready | ADR-0003 |
| 006 | [Mudança de cada objeto e as 16 combinações](story-006-mudanca-de-cada-objeto-e-combinacoes.md) | Logic | Ready | ADR-0003 |
| 007 | [Avisos e reinício completo](story-007-avisos-e-reinicio-completo.md) | Logic | Ready | ADR-0002 |

## Critérios de fecho

- Todas as histórias estão implementadas, revistas e fechadas
- Todos os critérios de aceitação de `design/gdd/estado-do-mundo.md` estão confirmados, menos o 17 e o 19. O 17 precisa das divisões e da interação e confirma-se no épico `interacao`. O 19 é do Alpha e confirma-se com a gravação
- As histórias de lógica e de integração têm testes a passar em `tests/unit/` ou `tests/integration/`
- As histórias visuais e de interface têm capturas de ecrã guardadas em `production/qa/evidence/`, e as visuais têm também a minha aprovação
