# Epic: Inventário

> **Layer**: Core\
> **GDD**: `design/gdd/inventario.md`\
> **Architecture Module**: Inventário\
> **Status**: Ready\
> **Criado**: 2026-12-28\
> **Atualizado**: 2026-12-28\
> **Stories**: Not yet created

## Visão geral

O inventário guarda o que a Inês apanha, sobretudo as fotografias, e deixa
usá-las mais tarde. Mantém a lista da partida, os bloqueios e a folha do
inventário. No MVP há um só objeto, a fotografia da sala em 1962.

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
| ---- | ---- | ---- |
| ADR-0002: Cena raiz fixa, arranque e troca de divisões | A cena `Jogo.tscn` nunca se muda, liga os sistemas por ordem fixa e só a divisão é trocada | HIGH |
| ADR-0003: Formato dos ficheiros de dados e validação ao carregar | Ficheiros `.tres` com classes `[GlobalClass]`, lidos e validados no primeiro passo do arranque | HIGH |
| ADR-0004: Entrada, foco, pausa e camadas de desenho | Ordem fixa de quem recebe cada tecla, folhas sem foco, pausa por `SceneTree.Paused` e camadas 0 a 8 | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
| ---- | ---- | ---- |
| TR-inventario-001 | Lista ordenada e dados dos objetos num ficheiro | ADR-0003 |
| TR-inventario-002 | Bloqueios com nome, contados uma vez por nome | Sem ADR (só no `architecture.md`) |
| TR-inventario-003 | I e Tab tratadas antes da navegação de foco do Godot | ADR-0004 |
| TR-inventario-004 | O aviso de uso só sai depois de a folha fechar e é cancelado por um bloqueio ou um reinício | Sem ADR (só no `architecture.md`) |

A classe `ConjuntoDeBloqueios`, partilhada com o movimento e a interação, é
criada neste épico.

## Critérios de fecho

- Todas as histórias estão implementadas, revistas e fechadas
- Todos os critérios de aceitação de `design/gdd/inventario.md` estão confirmados
- As histórias de lógica e de integração têm testes a passar em `tests/unit/` ou `tests/integration/`
- As histórias visuais e de interface têm capturas de ecrã guardadas em `production/qa/evidence/`, e as visuais têm também a minha aprovação
