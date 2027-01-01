# Epic: Arranque do jogo e dados de jogo

> **Layer**: Foundation\
> **GDD**: Não tem (ADR-0002, ADR-0003 e ADR-0004)\
> **Architecture Module**: Jogo e Dados de jogo\
> **Status**: Ready\
> **Criado**: 2026-12-28\
> **Atualizado**: 2027-01-01\
> **Stories**: 7 stories

## Visão geral

Este épico cria a base de que todos os outros precisam. A cena `Jogo.tscn` abre
no início, fica até o jogo fechar, liga os sistemas por uma ordem fixa e pede a
partida nova. Os dados de jogo são carregados e validados no primeiro passo do
arranque, e um ficheiro essencial recusado mostra uma mensagem de erro e não
deixa começar.

Com a cena fazem-se também as constantes das camadas de desenho, a `Casa`, o
mapa das teclas e as definições da janela, como pede o ADR-0004. Quem trata cada
tecla e a pausa ficam para os épicos dos sistemas que as usam.

A mensagem de erro é a exceção à ordem de construção do ADR-0003 e só se faz
depois do teste do MVP. Até lá, com dados recusados o jogo não começa e os erros
aparecem na consola.

Não tem GDD porque não é uma mecânica. Faz-se em conjunto com o épico do estado
do mundo, como pede a ordem de construção do ADR-0002 e do ADR-0003.

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
| ---- | ---- | ---- |
| ADR-0002: Cena raiz fixa, arranque e troca de divisões | A cena `Jogo.tscn` nunca se muda, liga os sistemas por ordem fixa e só a divisão é trocada | HIGH |
| ADR-0003: Formato dos ficheiros de dados e validação ao carregar | Ficheiros `.tres` com classes `[GlobalClass]`, lidos e validados no primeiro passo do arranque | HIGH |
| ADR-0004: Entrada, foco, pausa e camadas de desenho | Ordem fixa de quem recebe cada tecla, folhas sem foco, pausa por `SceneTree.Paused` e camadas 0 a 8 | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
| ---- | ---- | ---- |
| TR-mundo-002 | Tabela de consequências num ficheiro de dados, recusada ao carregar se um objeto depender de duas mudanças | ADR-0003 |
| TR-mundo-004 | O aviso de reinício só sai depois de todos os sistemas estarem à escuta | ADR-0002 |
| TR-interface-004 | Resolução base de 640x360 com escala inteira | ADR-0004 |

Os dois primeiros requisitos vêm de `design/gdd/estado-do-mundo.md` e ficam aqui
porque são o arranque e o carregamento que os cumprem. O terceiro vem de
`design/gdd/interface-e-menus.md` e fica aqui porque a janela se define com a
cena. Cada um dos outros ficheiros de dados entra com o épico do sistema que o
lê.

## Stories

| # | Story | Type | Status | ADR |
| ---- | ---- | ---- | ---- | ---- |
| 001 | [Cena Jogo.tscn, janela, escala e camadas](story-001-cena-janela-escala-e-camadas.md) | Visual/Feel | Complete | ADR-0004 |
| 002 | [Mapa das teclas](story-002-mapa-das-teclas.md) | Integration | Complete | ADR-0004 |
| 003 | [Validador recusa um objeto com duas mudanças](story-003-validador-objeto-com-duas-mudancas.md) | Logic | Complete | ADR-0003 |
| 004 | [Restantes regras da tabela de consequências](story-004-validador-restantes-regras-da-tabela.md) | Logic | Complete | ADR-0003 |
| 005 | [DadosDeJogo e tabela de consequências real](story-005-dados-de-jogo-e-tabela-real.md) | Integration | Complete | ADR-0003 |
| 006 | [Ordem do arranque e partida nova](story-006-ordem-do-arranque-e-partida-nova.md) | Integration | Complete | ADR-0002 |
| 007 | [Mensagem de erro dos dados](story-007-mensagem-de-erro-dos-dados.md) | UI | Ready | ADR-0003 |

## Critérios de fecho

- Todas as histórias estão implementadas, revistas e fechadas
- Os pontos de "Como confirmar que funciona" do ADR-0002 e do ADR-0003 estão confirmados. Os que dependem de um sistema que ainda não existe confirmam-se no épico desse sistema
- As histórias de lógica e de integração têm testes a passar em `tests/unit/` ou `tests/integration/`
- Uma captura a 1280x720 mostra cada pixel com 2x2, e a 1920x1080 com 3x3, guardadas em `production/qa/evidence/`
- A mensagem de erro dos dados tem uma captura de ecrã guardada em `production/qa/evidence/`
