# Divisões e variantes por época

> **Estado**: Desenhado\
> **Criado**: 2026-12-27\
> **Atualizado**: 2026-12-28\
> **Pilares**: 1 (Cada mudança deixa marca) e 4 (Pequeno e completo)

## Resumo

As divisões e variantes por época mostram a divisão da casa onde a Inês está, em 1962, 1994 ou no presente, com os objetos como o passado os deixou. A planta não muda, por isso o jogador compara as épocas e repara no que está diferente. Sem este sistema, a viagem no tempo não teria para onde ir.

Camada: Core. Prioridade: MVP. Depende de: estado do mundo e, de forma suave, inventário.

## Visão geral

As divisões e variantes por época são o sistema que põe no ecrã a divisão da casa em que a Inês está, na época certa e com os objetos como o passado os deixou. Cada divisão tem uma só planta, com as mesmas paredes e colisões e os móveis no mesmo sítio, e três versões de decoração: presente, 1994 e 1962. Ao carregar, o sistema lê a época no estado do mundo, pergunta-lhe se cada objeto da divisão está original ou alterado, mostra o desenho certo e avisa que a divisão está pronta. O jogador não o usa diretamente, mas é por ele que reconhece a sala de sempre e estranha o que já não está igual, e é essa comparação que o leva a procurar. Não decide o que muda nem quando se viaja, apenas mostra. Sem ele, a viagem no tempo não teria para onde ir e as mudanças não se veriam. No MVP há uma divisão, a sala, no presente e em 1962, com a mudança 1, que mexe na jarra e na fotografia da Teresa e do Rui. O candeeiro de 1962 não se acende no MVP e fica para o vertical slice.

## Desenho detalhado

### Regras principais

1. A casa tem quatro divisões: sala, quarto, cozinha e escritório. No MVP só existe a sala.
2. Cada divisão tem uma só planta: paredes, portas, colisões, posição dos móveis e pontos de chegada com nome. Cada porta diz a que divisão e ponto de chegada leva. A planta cabe em 20x11 tiles, com a câmara fixa. Todos os caminhos têm pelo menos 1 tile de largura.
3. Cada divisão tem três versões: presente, 1994 e 1962. De uma época para outra, os caminhos e as colisões não mudam. Um móvel com colisão pode ser trocado por outro que ocupe a mesma área no chão. Só um objeto sem colisão pode mudar de lugar ou não existir numa época ou versão.
4. O que aparece em cada divisão e época fica num ficheiro de dados. Para cada objeto, o ficheiro diz o desenho e o lugar em cada época e versão, ou que ele não existe, e marca os que dependem do estado do mundo: os da tabela de consequências e os que a Inês mexe no passado, como o telefone e a fotografia da desconhecida. Um objeto que não existe não é um erro. Em 1962, por exemplo, a fotografia da Teresa e do Rui não existe, porque a Teresa só nasce em 1963.
5. Carregar segue esta ordem: ler a época no estado do mundo, montar a planta, aplicar o desenho da época, perguntar a versão de cada objeto marcado, retirar os objetos já apanhados e avisar que a divisão está pronta, com a divisão, a época e se o carregamento foi pedido por uma partida nova. A divisão nunca se vê a meio.
6. As divisões não leem as flags. Recebem "original" ou "alterada" e escolhem o desenho da sua época.
7. Se uma mudança se fixa com a divisão aberta, os objetos trocam nesse momento.
8. Em qualquer época, passa-se entre divisões pelas portas, a andar contra elas, e a época mantém-se. A troca não usa o fade da viagem. A porta de uma divisão que ainda não existe está fechada: não abre e não há erro. No MVP, a porta da sala dá para o quarto, que ainda não existe, por isso está fechada. As outras ligações entre divisões escolhem-se no vertical slice. Antes de pedir o carregamento, o movimento pergunta às divisões se o destino existe e, se não existe, não faz o pedido.
9. A visita conta quando a Inês entra, por uma fotografia ou por uma porta, na divisão da mudança do destino da viagem. As outras divisões não contam. Quem a marca é a viagem no tempo. Numa chegada por fotografia, marca-a antes de a divisão carregar, pela ordem da regra 5 do GDD da viagem. Numa entrada por uma porta, marca-a a partir do aviso de divisão pronta.
10. A caixa com as fotografias está na sala, em cima da mesa da jarra e ao lado dela, para o primeiro clique ser perto da jarra. Tanto a caixa como as fotografias de viagem só existem no presente. Um objeto apanhado deixa de aparecer nesse momento e não volta a aparecer nessa partida.
11. Os objetos que a história não situava ficam assim: fotografia da Teresa e do Rui na sala, ferramentas do Artur no escritório, marcas da altura na porta da cozinha e caderno da Amélia no quarto. As fotografias de família e a carta emoldurada da mudança 2 têm moldura escura. A moldura clara fica só para as fotografias de viagem, que continuam a ser a única forma assim na casa.
12. O pedido de carregamento diz a divisão e a época, e não coloca a Inês. O sítio é decidido por quem pede: a viagem dá ao movimento um ponto de chegada ou o sítio onde a Inês estava, e, quando ela passa uma porta, é o próprio movimento que a coloca. A época que vale é a do estado do mundo. Numa partida nova, incluindo a que começa quando o jogo abre, ninguém faz o pedido: ao receber o aviso de reinício, as divisões carregam a sala no presente e dão ao movimento o ponto de chegada de início.

### Estados e transições

| Estado | Passa para | Quando |
| ---- | ---- | ---- |
| Sem divisão | A carregar | O jogo começa |
| A carregar | Pronta | A época e as versões estão aplicadas |
| Pronta | A carregar | A viagem pede outra época, a Inês passa uma porta ou começa uma partida nova |
| Pronta | Pronta | Um valor muda e o objeto troca |

### Interações com outros sistemas

| Sistema | As divisões recebem | As divisões dão |
| ---- | ---- | ---- |
| Estado do mundo | Época, versão de cada objeto, avisos de mudança e aviso de partida nova | Nada |
| Viagem no tempo | Divisão e época a carregar | Se pode carregar, aviso de divisão pronta e posição dos pontos de chegada |
| Movimento | Pergunta se o destino de uma porta existe e pedido de carregamento quando a Inês a passa | Colisões, posições, o destino de cada porta, se ele existe e aviso de divisão pronta |
| Interação | Nada | Lugar e tamanho dos objetos, época e aviso de divisão pronta |
| Feedback de consequências | Nada | Aviso de divisão pronta |
| Inventário | Que objetos já foram apanhados e aviso quando um é apanhado | Nada |
| Gravação (Alpha) | Divisão a carregar | Divisão atual |

## Casos limite

- Se a divisão ou o ponto de chegada pedidos não existem nos dados: nada carrega, a Inês fica onde está e fica um erro registado. As divisões respondem se existem antes de a viagem escrever no estado do mundo.
- Se o desenho da versão alterada numa época está por preencher nos dados: mostra-se a original e fica um erro registado.
- Se está por preencher o desenho original de um objeto que os dados dizem existir nessa época: o objeto não aparece, a colisão mantém-se e fica um erro registado.
- Se os dados apontam para um ficheiro de desenho que já não existe: os dados são recusados e a partida não começa.
- Se os dados dizem que um objeto não existe numa época: não aparece e não há erro.
- Se um objeto da divisão não está marcado nos dados: é decoração e não se pergunta a versão dele.
- Se o aviso de mudança é de um objeto de outra divisão: é ignorado. A versão certa é lida quando essa divisão carregar.
- Se um valor muda entre o aviso de reinício e o carregamento da sala: a sala lê o estado do mundo quando carrega, por isso mostra o valor novo.
- Se a época do pedido é diferente da do estado do mundo: carrega a do estado do mundo e fica um erro registado.
- Se chega um pedido para carregar enquanto outro decorre: é recusado e quem pede fica a saber. A viagem confirma que pode carregar antes de escrever no estado do mundo.
- Se começa uma partida nova: o aviso de reinício do estado do mundo faz a sala voltar a carregar no presente, com a caixa e as fotografias no lugar. A sala só começa a carregar depois de todos os sistemas receberem o aviso, para o inventário já estar vazio. Se já houver um carregamento por fazer, continua a ser um só, no presente, com um só aviso de divisão pronta.
- Se a Inês passa por portas no passado e depois regressa: aparece no presente na divisão onde estava, no mesmo sítio. Como as colisões são iguais nas três épocas, os móveis nunca ocupam esse sítio. Só uma personagem o pode ocupar, e as personagens não são deste sistema.
- Se entra por uma porta numa divisão cuja mudança não é a do destino: a visita não conta.

## Dependências

| Depende de | Tipo | O que as divisões precisam | GDD |
| ---- | ---- | ---- | ---- |
| Estado do mundo | Dura | Época, versão de cada objeto, avisos de mudança e aviso de partida nova | `estado-do-mundo.md` |
| Inventário | Suave | Saber que objetos já foram apanhados e quando um é apanhado. Sem ele, a fotografia continua à vista | `inventario.md` |

| Dependem delas | Tipo | O que usam | GDD |
| ---- | ---- | ---- | ---- |
| Viagem no tempo | Dura | Carregar uma divisão numa época, aviso de divisão pronta e ponto de chegada | `viagem-no-tempo.md` |
| Movimento | Dura | Colisões, posições, destino das portas, pedido de carregamento ao passar uma porta e aviso de divisão pronta | `movimento.md` |
| Interação | Dura | Lugar e tamanho dos objetos, época e aviso de divisão pronta | `interacao.md` |
| Feedback de consequências | Dura | Aviso de divisão pronta | `feedback-de-consequencias.md` |
| Gravação (Alpha) | Dura | Divisão atual | Por escrever |

## Imagem e som

- Os tiles de base, como o chão, as paredes e as janelas, ficam nas mesmas posições em todas as épocas e só muda a textura, com as transformações do guia de arte (secção 8). Os objetos são desenhados à parte, para poderem mudar de desenho ou de lugar, ou não existir. A protagonista não passa pelas transformações.
- Um objeto alterado segue o guia de arte: muda de estado ou aparece, e nunca apenas desaparece. A silhueta nova ou a marca diagonal aplica-se onde a mudança é uma consequência, no presente e em 1994. Em 1962, a jarra só muda de lugar.
- O MVP não tem som. Mais tarde, um som de porta na passagem entre divisões.

## Referências cruzadas

| Este documento refere | Documento alvo | Elemento específico | Natureza |
| ---- | ---- | ---- | ---- |
| Época, versão dos objetos e avisos de mudança | `design/gdd/estado-do-mundo.md` | Regras 7, 8 e 9 | Regra de estado |
| Carregar a divisão, ponto de chegada e visita | `design/gdd/viagem-no-tempo.md` | Regras 5 e 6 | Contrato |
| Colisões, portas e posições | `design/gdd/movimento.md` | Passagem pelas portas | Contrato |
| Lugar e tamanho dos objetos | `design/gdd/interacao.md` | Regras 1 e 2 | Dados |
| Objetos já apanhados | `design/gdd/inventario.md` | A fotografia deixa de aparecer | Dados |
| Transformações por época | `design/art/art-bible.md` | Secção 8 | Dados |

## Critérios de aceitação

1. Dado o ficheiro de dados do MVP, quando o jogo o carrega, então existe a sala com as versões presente e 1962 e o ponto de chegada da fotografia, e nenhuma outra divisão. Teste: automático.
2. Dado a sala, quando se comparam as versões de cada época, então os caminhos, as colisões e os pontos de chegada são iguais. Teste: automático.
3. Dado uma divisão dos dados, quando carrega, então cabe em 20x11 tiles e a câmara não se mexe quando a Inês anda. Teste: integração, com captura de ecrã em `production/qa/evidence/`.
4. Dado a mudança 1 por decidir ou manteve, quando a sala carrega no presente, então a jarra está colada e a fotografia mostra a Teresa e o Rui. Dado mudou, a jarra está inteira e a fotografia mostra só o Rui. Teste: integração, com captura de cada versão.
5. Dado a sala em 1962 e a mudança 1 por decidir, quando a mudança se fixa como mudou, então a jarra troca sem a divisão voltar a carregar. Teste: integração.
6. Dado um pedido de carregamento, quando a divisão avisa que está pronta, então a época e as versões já estão aplicadas, e há um só aviso, com a divisão, a época e se o carregamento foi pedido por uma partida nova. Teste: automático.
7. Dado uma partida nova com a sala ainda por carregar, quando um valor muda antes do aviso de divisão pronta, então o objeto mostra o valor novo. Teste: automático.
8. Dado uma divisão ou um ponto de chegada que não existe, quando é pedido, então a resposta é que não existe, a divisão atual mantém-se e fica um erro registado. Teste: automático.
9. Dado um objeto sem o desenho alterado numa época, quando a versão pedida é alterada, então mostra-se o original e fica um erro registado. Sem o desenho original, o objeto não aparece, a colisão mantém-se e fica um erro registado. Um objeto que os dados dizem não existir não aparece e não fica nenhum erro. Teste: automático.
10. Dado um carregamento a decorrer, quando chega outro pedido, então é recusado, quem pede recebe a recusa e o carregamento em curso continua. Teste: automático.
11. Dado a fotografia na sala, quando é apanhada, então deixa de estar à vista nesse momento e continua assim quando a sala volta a carregar. Numa partida nova, volta a estar. Teste: integração.
12. Dado a mudança 1 mudou e a época 1962, quando começa uma partida nova, então a sala carrega no presente com os objetos originais. Teste: integração.
13. Dado a sala do MVP, quando a Inês tenta passar uma porta, então a porta não abre e não há erro. Teste: integração.
14. Dado a sala em 1962, quando carrega, então a fotografia da Teresa e do Rui, a caixa e as fotografias de viagem não estão à vista e não há erro. Teste: integração.
15. Dado o ficheiro de dados do MVP, quando o jogo o carrega, então a jarra e a fotografia da Teresa e do Rui estão marcadas como objetos da tabela de consequências. Teste: automático.
16. Dado o início do jogo ou uma partida nova, quando a sala fica pronta, então a época é presente e a Inês aparece no ponto de chegada de início. Teste: integração.
17. Dado o estado do mundo em 1962, quando se pede a sala no presente, então carrega 1962 e fica um erro registado. Teste: automático.
18. Vertical Slice. Dado duas divisões ligadas por uma porta, quando a Inês a passa em 1962, então a outra divisão carrega em 1962 sem o fade pela cor do papel. Uma porta para uma divisão sem dados não abre. Teste: integração.
19. Vertical Slice. Dado um destino com a mudança 2, quando a Inês entra por uma porta na divisão da mudança 1, então a visita não conta. Quando entra na divisão da mudança 2, a visita conta. Teste: automático.
20. Vertical Slice. Dado a Inês numa divisão do passado a que chegou por uma porta, quando regressa, então aparece na mesma divisão e no mesmo sítio no presente. Teste: integração.
21. Dado a sala do MVP no presente, então há um sítio livre no chão de onde a caixa e a jarra estão as duas ao alcance da interação. Teste: automático.
22. Dado a sala do MVP no presente, então a fotografia da Teresa e do Rui tem moldura escura e a fotografia de viagem é o único retângulo de moldura clara à vista. Teste: captura de ecrã em `production/qa/evidence/`.

Os objetos das outras divisões (regra 11) só se podem testar quando essas divisões existirem: a segunda no vertical slice e as outras duas no Alpha.

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Passa-se uma porta a andar contra ela ou com um clique? | Decidido no GDD do movimento: a andar contra ela | Decidido a 2026-12-27 |
| Que aspeto tem a troca de divisão por porta? | Guia de arte | No vertical slice |
| Onde se guarda o candeeiro aceso ou apagado na sala de 1962? O MVP não o acende (decidido a 2026-12-27) | GDD da introdução | No vertical slice |
| Quem impede fazer uma mudança sem a visita marcada? | GDD da interação | No vertical slice |
| Quem põe as personagens nas divisões do passado? | GDD do diálogo | No vertical slice |
| Que exemplo de objeto alterado deve dar o guia de arte? | Decidido no guia de arte: a jarra inteira, porque no estado do mundo a colada é a original | Decidido a 2026-12-28 |
| Que divisões entram no vertical slice? Proposta: sala e quarto, por causa da mudança 2 | Planeamento | Antes do vertical slice |
| Como se garante que quem exporta o jogo tem o pack Graduation Cat, se ele não está no repositório? | Decidido: as versões por época estão no repositório, e só o pack original fica de fora | Decidido a 2026-12-28 |
