# Epic: Divisões e variantes por época

> **Layer**: Core\
> **GDD**: `design/gdd/divisoes-e-variantes-por-epoca.md`\
> **Architecture Module**: Divisões\
> **Status**: Ready\
> **Criado**: 2026-12-28\
> **Atualizado**: 2026-12-28\
> **Stories**: Not yet created

## Visão geral

Este sistema põe no ecrã a divisão onde a Inês está, na época certa e com os
objetos como o passado os deixou. Cada divisão tem uma só planta e três versões
de decoração. No MVP há a sala, no presente e em 1962, com a mudança 1.

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
| ---- | ---- | ---- |
| ADR-0002: Cena raiz fixa, arranque e troca de divisões | A cena `Jogo.tscn` nunca se muda, liga os sistemas por ordem fixa e só a divisão é trocada | HIGH |
| ADR-0003: Formato dos ficheiros de dados e validação ao carregar | Ficheiros `.tres` com classes `[GlobalClass]`, lidos e validados no primeiro passo do arranque | HIGH |
| ADR-0005: Versões das divisões por época | Uma cena por divisão, com as mesmas colisões, e a textura e os objetos trocados por época | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
| ---- | ---- | ---- |
| TR-divisoes-001 | Uma planta por divisão, três versões de desenho e as mesmas colisões | ADR-0005 |
| TR-divisoes-002 | Carregar sem se ver a meio, recusar um segundo pedido e avisar quando está pronta | ADR-0002 |
| TR-divisoes-003 | Trocar objetos com a divisão aberta quando uma mudança se fixa | ADR-0005 |
| TR-divisoes-004 | No reinício, carregar a sala só depois de todos receberem o aviso | ADR-0002 |

## Critérios de fecho

- Todas as histórias estão implementadas, revistas e fechadas
- Todos os critérios de aceitação de `design/gdd/divisoes-e-variantes-por-epoca.md` estão confirmados
- As histórias de lógica e de integração têm testes a passar em `tests/unit/` ou `tests/integration/`
- As histórias visuais e de interface têm capturas de ecrã guardadas em `production/qa/evidence/`, e as visuais têm também a minha aprovação
