# Divisões e variantes por época

> **Estado**: Desenhado\
> **Criado**: 2026-12-27\
> **Atualizado**: 2026-12-27\
> **Pilares**: 1 (Cada mudança deixa marca) e 4 (Pequeno e completo)

## Resumo

As divisões e variantes por época mostram a divisão da casa onde a Inês está, em 1962, 1994 ou no presente, com os objetos como o passado os deixou. A planta não muda, por isso o jogador compara as épocas e repara no que está diferente. Sem este sistema, a viagem no tempo não teria para onde ir.

Camada: Core. Prioridade: MVP. Depende de: estado do mundo e, de forma suave, inventário.

## Visão geral

As divisões e variantes por época são o sistema que põe no ecrã a divisão da casa em que a Inês está, na época certa e com os objetos como o passado os deixou. Cada divisão tem uma só planta, com as mesmas paredes e colisões e os móveis no mesmo sítio, e três versões de decoração: presente, 1994 e 1962. Ao carregar, o sistema lê a época no estado do mundo, pergunta-lhe se cada objeto da divisão está original ou alterado, mostra o desenho certo e avisa que a divisão está pronta. O jogador não o usa diretamente, mas é por ele que reconhece a sala de sempre e estranha o que já não está igual, e é essa comparação que o leva a procurar. Não decide o que muda nem quando se viaja, apenas mostra. Sem ele, a viagem no tempo não teria para onde ir e as mudanças não se veriam. No MVP há uma divisão, a sala, no presente e em 1962, com a mudança 1, que mexe na jarra e na fotografia da Teresa e do Rui.

## Desenho detalhado

### Regras principais

1. A casa tem quatro divisões: sala, quarto, cozinha e escritório. No MVP só existe a sala.
2. Cada divisão tem uma só planta: paredes, portas, colisões, posição dos móveis e pontos de chegada com nome. Cabe em 20x11 tiles, com a câmara fixa.
3. Cada divisão tem três versões: presente, 1994 e 1962. De uma época para outra, um objeto pode mudar de desenho ou não existir, mas os caminhos e as colisões não mudam.
4. O que aparece em cada divisão e época fica num ficheiro de dados.
5. Carregar segue esta ordem: ler a época, montar a planta, aplicar o desenho da época, perguntar a versão de cada objeto da tabela de consequências, colocar a Inês e avisar que a divisão está pronta. A divisão nunca se vê a meio.
6. As divisões não leem as flags. Recebem "original" ou "alterada" e escolhem o desenho da sua época.
7. Se uma mudança se fixa com a divisão aberta, os objetos trocam nesse momento.
8. Em qualquer época, passa-se entre divisões pelas portas, e a época mantém-se. A troca não usa o fade da viagem. A porta de uma divisão que ainda não existe está fechada.
9. A visita conta quando a Inês entra, por uma fotografia ou por uma porta, na divisão da mudança do destino da viagem. As outras divisões não contam.
10. A caixa com as fotografias está na sala. Um objeto apanhado deixa de aparecer.
11. Os objetos que a história não situava ficam assim: fotografia da Teresa e do Rui na sala, ferramentas do Artur no escritório, marcas da altura na porta da cozinha e caderno da Amélia no quarto.

### Estados e transições

| Estado | Passa para | Quando |
| ---- | ---- | ---- |
| Sem divisão | A carregar | O jogo começa |
| A carregar | Pronta | A época e as versões estão aplicadas |
| Pronta | A carregar | A viagem pede outra época ou a Inês passa uma porta |
| Pronta | Pronta | Um valor muda e o objeto troca |

### Interações com outros sistemas

| Sistema | As divisões recebem | As divisões dão |
| ---- | ---- | ---- |
| Estado do mundo | Época, versão de cada objeto e avisos de mudança | Nada |
| Viagem no tempo | Divisão, época e ponto de chegada a carregar | Aviso de divisão pronta |
| Movimento (provisório) | Nada | Colisões, portas e posições |
| Interação (provisório) | Nada | Objetos que se podem examinar e onde estão |
| Inventário (provisório) | Que objetos já foram apanhados | Nada |
| Gravação (Alpha) | Divisão a carregar | Divisão atual |

## Casos limite

- Se a divisão ou o ponto de chegada pedidos não existem nos dados: nada carrega, a Inês fica onde está e fica um erro registado. As divisões respondem se existem antes de a viagem escrever no estado do mundo.
- Se falta o desenho da versão alterada numa época: mostra-se a original e fica um erro registado.
- Se falta o desenho original de um objeto: o objeto não aparece, a colisão mantém-se e fica um erro registado.
- Se um objeto da divisão não está na tabela de consequências: é decoração e não se pergunta a versão dele.
- Se o aviso de mudança é de um objeto de outra divisão: é ignorado. A versão certa é lida quando essa divisão carregar.
- Se um valor muda durante o carregamento: as versões são confirmadas antes do aviso de divisão pronta.
- Se chega um pedido para carregar enquanto outro decorre: é ignorado.
- Se começa uma partida nova: a sala volta a carregar no presente, com a caixa e as fotografias no lugar.
- Se a Inês passa por portas no passado e depois regressa: aparece no presente na divisão onde estava, no mesmo sítio.
- Se entra por uma porta numa divisão cuja mudança não é a do destino: a visita não conta e essa mudança não se pode fazer.

## Dependências

| Depende de | Tipo | O que as divisões precisam | GDD |
| ---- | ---- | ---- | ---- |
| Estado do mundo | Dura | Época, versão de cada objeto e avisos de mudança | `estado-do-mundo.md` |
| Inventário | Suave | Saber que objetos já foram apanhados. Sem ele, a fotografia continua à vista | Por escrever |

| Dependem delas | Tipo | O que usam | GDD |
| ---- | ---- | ---- | ---- |
| Viagem no tempo | Dura | Carregar uma divisão numa época, aviso de divisão pronta e ponto de chegada | `viagem-no-tempo.md` |
| Movimento | Dura | Colisões, portas e posições | Por escrever |
| Interação | Dura | Objetos que se podem examinar e onde estão | Por escrever |
| Gravação (Alpha) | Dura | Divisão atual | Por escrever |

## Imagem e som

- Cada época usa os mesmos tiles nas mesmas posições, e só muda a textura, com as transformações do guia de arte (secção 8). A protagonista não passa por elas.
- Um objeto alterado segue o guia de arte: muda de estado ou aparece, com silhueta nova ou uma marca diagonal, e nunca apenas desaparece.
- O MVP não tem som. Mais tarde, um som de porta na passagem entre divisões.

## Referências cruzadas

| Este documento refere | Documento alvo | Elemento específico | Natureza |
| ---- | ---- | ---- | ---- |
| Época, versão dos objetos e avisos de mudança | `design/gdd/estado-do-mundo.md` | Regras 7, 8 e 9 | Regra de estado |
| Carregar a divisão, ponto de chegada e visita | `design/gdd/viagem-no-tempo.md` | Regras 5 e 6 | Contrato |
| Colisões, portas e posições | `design/gdd/movimento.md` (por escrever) | Passagem pelas portas | Contrato |
| Objetos que se podem examinar | `design/gdd/interacao.md` (por escrever) | Lugar de cada objeto | Dados |
| Objetos já apanhados | `design/gdd/inventario.md` (por escrever) | A fotografia deixa de aparecer | Dados |
| Transformações por época | `design/art/art-bible.md` | Secção 8 | Dados |

## Critérios de aceitação

1. Dado o ficheiro de dados do MVP, quando o jogo o carrega, então existe a sala com as versões presente e 1962 e o ponto de chegada da fotografia, e nenhuma outra divisão. Teste: automático.
2. Dado a sala, quando se comparam as versões de cada época, então os caminhos, as colisões e os pontos de chegada são iguais. Teste: automático.
3. Dado uma divisão dos dados, quando carrega, então cabe em 20x11 tiles e a câmara não se mexe quando a Inês anda. Teste: integração, com captura de ecrã em `production/qa/evidence/`.
4. Dado a mudança 1 por decidir ou manteve, quando a sala carrega no presente, então a jarra está colada e a fotografia mostra a Teresa e o Rui. Dado mudou, a jarra está inteira e a fotografia mostra só o Rui. Teste: integração, com captura de cada versão.
5. Dado a sala em 1962 e a mudança 1 por decidir, quando a mudança se fixa como mudou, então a jarra troca sem a divisão voltar a carregar. Teste: integração.
6. Dado um pedido de carregamento, quando a divisão avisa que está pronta, então a época e as versões já estão aplicadas, e há um só aviso. Teste: automático.
7. Dado um valor que muda durante o carregamento, quando chega o aviso de divisão pronta, então o objeto mostra o valor novo. Teste: automático.
8. Dado uma divisão ou um ponto de chegada que não existe, quando é pedido, então a resposta é que não existe, a divisão atual mantém-se e fica um erro registado. Teste: automático.
9. Dado um objeto sem o desenho alterado numa época, quando a versão pedida é alterada, então mostra-se o original e fica um erro registado. Sem o desenho original, o objeto não aparece, a colisão mantém-se e fica um erro registado. Teste: automático.
10. Dado um carregamento a decorrer, quando chega outro pedido, então é ignorado. Teste: automático.
11. Dado a fotografia apanhada, quando a sala volta a carregar, então não está à vista. Numa partida nova, volta a estar. Teste: integração.
12. Dado a mudança 1 mudou e a época 1962, quando começa uma partida nova, então a sala carrega no presente com os objetos originais. Teste: integração.
13. Vertical Slice. Dado duas divisões ligadas por uma porta, quando a Inês a passa em 1962, então a outra divisão carrega em 1962 sem o fade pela cor do papel. Uma porta para uma divisão sem dados não abre. Teste: integração.
14. Vertical Slice. Dado um destino com a mudança 2, quando a Inês entra por uma porta na divisão da mudança 1, então a visita não conta e essa mudança não se pode fazer. Quando entra na divisão da mudança 2, a visita conta. Teste: automático.
15. Vertical Slice. Dado a Inês numa divisão do passado a que chegou por uma porta, quando regressa, então aparece na mesma divisão e no mesmo sítio no presente. Teste: integração.

Os objetos das outras divisões (regra 11) só se podem testar quando essas divisões existirem: a segunda no vertical slice e as outras duas no Alpha.

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Passa-se uma porta a andar contra ela ou com um clique? | GDD do movimento e da interação | Na sua escrita |
| Que aspeto tem a troca de divisão por porta? | Guia de arte | No vertical slice |
| Onde se guarda o candeeiro aceso ou apagado na sala de 1962? | GDD da introdução | No vertical slice |
| Que divisões entram no vertical slice? Proposta: sala e quarto, por causa da mudança 2 | Planeamento | Antes do vertical slice |
| Como se garante que quem exporta o jogo tem o pack Graduation Cat, se ele não está no repositório? | Arquitetura | Na arquitetura |
