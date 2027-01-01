# Epic: Interação

> **Layer**: Core\
> **GDD**: `design/gdd/interacao.md`\
> **Architecture Module**: Interação\
> **Status**: Ready\
> **Criado**: 2026-12-28\
> **Atualizado**: 2027-01-01\
> **Stories**: Not yet created

## Visão geral

A interação deixa examinar, apanhar e usar com o rato os objetos que a Inês tem
perto, e é por ela que se fazem as mudanças no passado. Trata do contorno, do
cursor, da etiqueta da frase e da janela de confirmação, e avisa os outros
sistemas do que aconteceu.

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
| TR-interacao-001 | Alcance até à área do objeto, o objeto da frente ganha, contorno amarelo e cursor por ação | ADR-0004 e ADR-0005, parcial (resto no `interacao.md`) |
| TR-interacao-002 | Janela de confirmação partilhada, que consome as suas teclas e funciona com o jogo parado | ADR-0004 |
| TR-interacao-003 | Etiqueta da frase com tempo mínimo calculado | ADR-0003 e ADR-0004, parcial (resto no `interacao.md`) |
| TR-interacao-004 | Avisos de examinado, apanhado e mudado sem conhecer quem ouve | ADR-0002 |

## Critérios de fecho

- Todas as histórias estão implementadas, revistas e fechadas
- Todos os critérios de aceitação de `design/gdd/interacao.md` estão confirmados
- O critério 17 de `design/gdd/estado-do-mundo.md` está confirmado, com captura de ecrã guardada em `production/qa/evidence/`
- As histórias de lógica e de integração têm testes a passar em `tests/unit/` ou `tests/integration/`
- As histórias visuais e de interface têm capturas de ecrã guardadas em `production/qa/evidence/`, e as visuais têm também a minha aprovação
