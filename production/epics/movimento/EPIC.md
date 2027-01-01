# Epic: Movimento

> **Layer**: Core\
> **GDD**: `design/gdd/movimento.md`\
> **Architecture Module**: Movimento\
> **Status**: Ready\
> **Criado**: 2026-12-28\
> **Atualizado**: 2027-01-01\
> **Stories**: Not yet created

## Visão geral

O movimento permite andar com a Inês pelas teclas WASD ou pelas setas, com a
câmara fixa. Trata das colisões, da passagem pelas portas, de colocar a Inês no
sítio certo e de a parar quando outro sistema o pede.

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
| ---- | ---- | ---- |
| ADR-0002: Cena raiz fixa, arranque e troca de divisões | A cena `Jogo.tscn` nunca se muda, liga os sistemas por ordem fixa e só a divisão é trocada | HIGH |
| ADR-0003: Formato dos ficheiros de dados e validação ao carregar | Ficheiros `.tres` com classes `[GlobalClass]`, lidos e validados no primeiro passo do arranque | HIGH |
| ADR-0004: Entrada, foco, pausa e camadas de desenho | Ordem fixa de quem recebe cada tecla, folhas sem foco, pausa por `SceneTree.Paused` e camadas 0 a 8 | HIGH |
| ADR-0005: Versões das divisões por época | Uma cena por divisão, com as mesmas colisões, e a textura e os objetos trocados por época | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
| ---- | ---- | ---- |
| TR-movimento-001 | 8 direções pela posição física das teclas, velocidade dos dados e passo de 1/60 s | ADR-0004 |
| TR-movimento-002 | Colisão só nos pés (16x8 px), deslizar e ordenar por Y | ADR-0002 e ADR-0004, parcial (resto no `movimento.md` e no `architecture.md`) |
| TR-movimento-003 | Bloqueios com nome, tecla mantida volta a andar e perda de foco para a Inês | ADR-0004 |
| TR-movimento-004 | Responder se um sítio está livre e colocar a Inês | ADR-0002 e ADR-0005, parcial (resto no `architecture.md`) |
| TR-movimento-005 | Passar uma porta com destino, e uma porta sem destino fica fechada sem erro | ADR-0005 |

## Critérios de fecho

- Todas as histórias estão implementadas, revistas e fechadas
- Todos os critérios de aceitação de `design/gdd/movimento.md` estão confirmados
- As histórias de lógica e de integração têm testes a passar em `tests/unit/` ou `tests/integration/`
- As histórias visuais e de interface têm capturas de ecrã guardadas em `production/qa/evidence/`, e as visuais têm também a minha aprovação
