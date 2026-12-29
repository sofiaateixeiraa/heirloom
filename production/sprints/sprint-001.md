# Sprint 1: 8 a 21 de janeiro de 2027

> **Estado**: Planeado\
> **Criado**: 2026-12-29\
> **Atualizado**: 2026-12-29\
> **Motor**: Godot 4.7.2

## Objetivo

O jogo abre em `Jogo.tscn` com a janela certa, lê e valida a tabela de
consequências e começa uma partida nova, com testes a correr em cada pull
request.

## Pré-requisitos do objetivo

| Necessário para mostrar o objetivo | Situação |
| ---- | ---- |
| Projeto C#, gdUnit4, pasta `tests/` e CI | Faz-se na issue #18, antes do sprint |
| `Jogo.tscn` como cena principal | Faz-se na história 1-1 |
| `assets/data/tabela_de_consequencias.tres` | Faz-se na história 1-5 |
| `EstadoDoMundo` com partida nova | Faz-se na história 2-1 |
| `database/dados_iniciais.sql` | Já existe |

## Capacidade

Conta com uma pessoa e dez dias úteis. Uma história S vale meio dia e uma M vale
um dia. Ainda não há um sprint anterior para confirmar estes valores.

- Total: 10 dias
- Margem (20%): 2 dias para trabalho não planeado
- Disponível: 8 dias

## Tarefas

Os números 1-x são do épico `arranque-e-dados` e os 2-x são do épico
`estado-do-mundo`. Os critérios completos estão no ficheiro de cada história.

### Obrigatórias

Fazem-se por esta ordem e somam 6 dias. A
[issue #18](https://github.com/sofiaateixeiraa/heirloom/issues/18), dos testes e
do CI, é da pré-produção e tem de estar feita antes do sprint.

| ID | Tarefa | Responsável | Dias | Depende de | Critérios de aceitação |
| ---- | ---- | ---- | ---- | ---- | ---- |
| 1-1 | [Cena Jogo.tscn, janela, escala e camadas](../epics/arranque-e-dados/story-001-cena-janela-escala-e-camadas.md) | Sofia | 1 | #18 | Capturas com 2x2 a 1280x720 e 3x3 a 1920x1080, faixa de 8 px, ordem por Y e camadas de 0 a 8 |
| 1-3 | [Validador recusa um objeto com duas mudanças](../epics/arranque-e-dados/story-003-validador-objeto-com-duas-mudancas.md) | Sofia | 1 | 1-1 e #18 | A tabela é recusada com o nome do objeto, e ficam registados todos os erros |
| 1-4 | [Restantes regras da tabela](../epics/arranque-e-dados/story-004-validador-restantes-regras-da-tabela.md) | Sofia | 1 | 1-3 | Cada caso inválido dá um erro, sem exceções |
| 1-5 | [DadosDeJogo e tabela real](../epics/arranque-e-dados/story-005-dados-de-jogo-e-tabela-real.md) | Sofia | 1 | 1-4 | A tabela do MVP carrega sem erros nem avisos e coincide com o catálogo |
| 2-1 | [Estado inicial, época e partida nova](../epics/estado-do-mundo/story-001-estado-inicial-epoca-e-partida-nova.md) | Sofia | 1 | 1-5 | Os critérios da história têm testes a passar |
| 1-6 | [Ordem do arranque e partida nova](../epics/arranque-e-dados/story-006-ordem-do-arranque-e-partida-nova.md) | Sofia | 1 | 1-1, 1-5 e 2-1 | Os dados carregam primeiro, a partida nova é o último passo e nada arranca com dados recusados |

### Desejáveis

Fazem-se por esta ordem, somam 2 dias e completam os 8 dias disponíveis.

| ID | Tarefa | Responsável | Dias | Depende de | Critérios de aceitação |
| ---- | ---- | ---- | ---- | ---- | ---- |
| 1-7 | [Mensagem de erro dos dados](../epics/arranque-e-dados/story-007-mensagem-de-erro-dos-dados.md) | Sofia | 0,5 | 1-6 | A mensagem aparece na camada 8 só quando os dados são recusados, com captura guardada |
| 1-2 | [Mapa das teclas](../epics/arranque-e-dados/story-002-mapa-das-teclas.md) | Sofia | 0,5 | 1-1 | Teclas de andar pela posição física, as outras pela tecla, e nenhuma ação do jogo é uma `ui_*` |
| 2-2 | [Mudanças ativas e fixar mudou](../epics/estado-do-mundo/story-002-mudancas-ativas-e-fixar-mudou.md) | Sofia | 0,5 | 2-1 | Os critérios da história têm testes a passar |
| 2-4 | [Marcos de progresso](../epics/estado-do-mundo/story-004-marcos-de-progresso.md) | Sofia | 0,5 | 2-1 | Os critérios da história têm testes a passar |

### Se houver tempo

Se sobrar margem, a história seguinte é a 2-3,
[Visitas, exames e regresso ao presente](../epics/estado-do-mundo/story-003-visitas-exames-e-regresso.md).
Vale 1 dia e depende da 2-2.

## Transitado do sprint anterior

Nada. Este é o primeiro sprint.

## Riscos

| Risco | Probabilidade | Impacto | Mitigação |
| ---- | ---- | ---- | ---- |
| O calendário está atrasado. O conceito previa o MVP para o fim de dezembro e o vertical slice para meados de janeiro, e este sprint acaba só com o arranque do jogo | Alta | Alto, porque a entrega é no fim de fevereiro | Começar as histórias antes de dia 8, se a pré-produção acabar mais cedo. No fim do sprint, rever os prazos e o âmbito. O conceito já prevê entregar o Alpha com 3 divisões e 2 finais |
| O gdUnit4 ou o CI com o Godot .NET não funcionarem à primeira | Média | Alto, porque bloqueia a 1-3 e as seguintes | Fazer a #18 antes do sprint e usar a margem, se for preciso |
| O comando previsto para correr os testes não servir para C# | Média | Médio | Confirmar na #18 e corrigir o comando |
| As obrigatórias dependem quase todas umas das outras, e um atraso empurra o resto | Média | Alto | Cumprir a ordem da tabela e adiar primeiro as desejáveis |

## Dependências externas

- Uma versão do gdUnit4 compatível com o Godot 4.7.2
- GitHub Actions com o Godot 4.7.2 .NET

## Plano de testes

Ainda não existe. Faz-se antes de começar a implementação e fica em
`production/qa/`.

## Critérios de fecho

- [ ] Todas as tarefas obrigatórias estão feitas
- [ ] Todas as tarefas feitas cumprem os critérios de aceitação
- [ ] O plano de testes existe em `production/qa/`
- [ ] As histórias de lógica e de integração têm testes a passar
- [ ] As histórias visuais e de interface têm capturas em `production/qa/evidence/`
- [ ] A verificação rápida do jogo passou
- [ ] A minha aprovação dos testes está registada em `production/qa/`
- [ ] Não há erros graves no que foi entregue
- [ ] Os documentos de design estão atualizados com os desvios
- [ ] O código está revisto e tem o merge feito para o `main`
