# Estado do mundo

> **Estado**: Desenhado\
> **Criado**: 2026-12-21\
> **Atualizado**: 2027-01-01\
> **Pilares**: 1 (Cada mudança deixa marca) e 3 (Curiosidade que vira culpa)

## Resumo

O estado do mundo guarda a época em que a Inês está, o que ela mudou no passado e a tabela que diz como cada objeto da casa deve aparecer por causa disso. Existe para que as divisões, a viagem no tempo, os diálogos e os finais concordem sobre o que mudou, sem cada um ter de adivinhar. O jogador não o vê, mas é por ele que cada mudança deixa marca na casa.

Camada: Foundation. Prioridade: MVP. Depende de: nenhum sistema.

## Visão geral

O estado do mundo é a camada de dados que guarda aquilo que o jogador mudou no passado e a época em que a protagonista está. Guarda a época atual, uma flag para cada uma das quatro mudanças principais (três, se o tempo apertar), as divisões do passado já visitadas, os marcos de progresso e a tabela de consequências, que diz que versão de cada objeto mostrar em cada época para cada combinação de flags. Não desenha nada e não decide nada sozinho. As divisões leem-no para saber que versão de cada objeto carregar. A viagem no tempo altera a época, e as mudanças feitas no passado ativam as flags. Mais tarde, os diálogos, os finais e as frases de dúvida da Inês leem as flags para saber o que dizer.

O jogador nunca o usa diretamente, só vê o efeito na casa. Sem ele, cada divisão teria de adivinhar o que já mudou e o Pilar 1 (Cada mudança deixa marca) não se cumpria. Como cada mudança mexe em objetos só seus, qualquer combinação de flags dá um presente possível, por isso basta guardar um valor por mudança e não o estado de cada objeto. No MVP só existe uma mudança e duas épocas.

## Desenho detalhado

### Regras principais

1. O estado do mundo guarda a época atual, o valor das quatro mudanças principais, uma marca de visita e uma de exame por mudança e uma lista de marcos de progresso. A marca de visita diz se a Inês já entrou na divisão do passado dessa mudança, e a de exame se já examinou lá o objeto que se muda. Cada partida nova começa no estado inicial: época presente, todas as mudanças por decidir, nenhuma divisão visitada, nenhum objeto examinado e nenhum marco atingido. No MVP, uma partida nova só começa quando o jogo abre, e os testes automáticos pedem-na diretamente. Quando o jogo abre, o estado do mundo dá o aviso de reinício depois de todos os sistemas estarem à escuta, como em qualquer partida nova. A partir do vertical slice, é a interface que a pede, no menu principal.
2. A época tem três valores possíveis: presente, 1994 e 1962. Só a viagem no tempo a altera. No MVP só existem o presente e 1962.
3. As mudanças principais são quatro e levam o número da escolha correspondente na base de dados: 1 a jarra, 2 a carta, 3 o telefone e 4 a fotografia. Cada uma tem três valores: por decidir, mudou ou manteve. Mudou corresponde à opção 1 do catálogo e manteve à opção 2. As mudanças ativas são uma lista no ficheiro de dados. No MVP a lista só tem a 1, e as outras ficam por decidir. Os testes podem ativar as quatro. O estado do mundo responde se uma mudança está ativa.
4. Uma mudança fixa-se uma só vez e nunca se desfaz nessa partida. Mudou fixa-se no momento em que a Inês faz a mudança. Cada viagem tem um destino, com a sua mudança. Quando a Inês entra na divisão do passado onde essa mudança se faz, a viagem no tempo marca a visita. As outras divisões não contam. Quando a Inês examina lá o objeto que se muda, a interação marca o exame. Manteve fixa-se no regresso ao presente. O estado do mundo tem uma operação de regresso ao presente, que a viagem no tempo chama sempre que a Inês volta: muda a época para presente e fixa como manteve as mudanças ativas, visitadas, examinadas e ainda por decidir. Uma mudança visitada mas não examinada continua por decidir. Não há outra forma de fixar o manteve. Qualquer pedido para alterar uma mudança já fixa é recusado e não altera nada.
5. Os marcos de progresso são acontecimentos que não são escolhas. Cada um tem dois valores, não atingido e atingido, e nunca volta atrás. No MVP são dois: primeira viagem e primeiro regresso. Servem a sistemas que precisam de saber se a Inês já viajou. No MVP, só a viagem no tempo os lê.
6. A tabela de consequências é um ficheiro de dados e não código. Cada linha diz que objeto muda, em que época e divisão e de que mudança depende. A versão é sempre uma de duas, original ou alterada, e as tabelas abaixo descrevem o aspeto de cada uma. Um objeto pode ter linhas em várias épocas, mas todas dependem da mesma mudança. Cada objeto depende de uma só mudança, e é isto que garante que as 16 combinações dão sempre um presente possível. A versão alterada só aparece com o valor mudou. Com por decidir ou manteve a versão é a original.
7. As divisões não leem as flags para escolher versões, perguntam ao estado do mundo qual a versão de um objeto numa época. A resposta é só original ou alterada, e é cada divisão que escolhe o desenho da sua época. O estado responde também se um objeto está alterado numa época, para a interação poder mostrar a frase de dúvida da Inês, de que mudança o objeto depende e que valor essa mudança tem. Assim a interação sabe que uma mudança está fixa, mesmo quando é manteve e o objeto continua na versão original.
8. Sempre que a época, uma mudança, uma visita, um exame ou um marco muda, o estado do mundo avisa quem estiver interessado, com um aviso por cada valor alterado. A exceção é a partida nova, que dá um só aviso de reinício, e quem o recebe volta a ler tudo.
9. O que foi mudado em 1962 vê-se também em 1994: para os objetos das mudanças 1 e 2, o estado do mundo responde em 1994 o mesmo que no presente, sem precisar de linhas de 1994 na tabela. O que é mudado em 1994 não se vê em 1962. Nos outros casos, se a tabela não tiver linha para o objeto nessa época, a resposta é original.

#### Tabela de consequências

A tabela vem da história e fecha o risco do índice. A história não diz onde estão quatro dos objetos, por isso as divisões deles foram escolhidas no GDD das divisões. Cada objeto desta tabela tem uma frase de dúvida na interação, para o custo se notar mesmo quando o objeto só perde alguma coisa.

| Mudança | Objeto | Divisão no presente | Versão original | Versão alterada |
| ---- | ---- | ---- | ---- | ---- |
| 1 Jarra | Jarra | Sala | Colada | Inteira |
| 1 Jarra | Fotografia da Teresa e do Rui | Sala | Aparecem os dois | Só o Rui |
| 2 Carta | Carta do Henrique | Quarto | Escondida atrás de uma gaveta | Emoldurada |
| 2 Carta | Ferramentas do Artur | Escritório | Inteiras | Partidas |
| 3 Telefone | Frigorífico | Cozinha | Vazio | Com postais do Rui |
| 3 Telefone | Marcas da altura da Inês | Cozinha | Até aos 15 anos | Param aos 6 anos |
| 4 Fotografia | Álbum | Escritório | Com uma página arrancada | Completo e cuidado |
| 4 Fotografia | Caderno da Amélia | Quarto | "Eu vi-a" | "Devo ter sonhado" |

#### Objetos que a Inês mexe no passado

Quando a Inês volta a uma divisão do passado, cada um destes objetos aparece na versão que o valor da mudança pede. Os textos são os das opções do catálogo da base de dados. Esta tabela é a única fonte da época e da divisão de cada mudança, e os outros sistemas pedem-nas ao estado do mundo.

| Mudança | Objeto | Época e divisão | Versão original | Versão alterada |
| ---- | ---- | ---- | ---- | ---- |
| 1 Jarra | Jarra | 1962, sala | Na ponta da mesa | Tirada da ponta |
| 2 Carta | Carta do Henrique | 1962, quarto | Escondida | Onde a Amélia a encontra |
| 3 Telefone | Telefone | 1994, cozinha | Fora do descanso | No descanso |
| 4 Fotografia | Fotografia da desconhecida | 1994, escritório | No álbum | Tirada do álbum |

### Estados e transições

| Mudança: de | Para | Quando | Quem escreve |
| ---- | ---- | ---- | ---- |
| Por decidir | Mudou | A Inês faz a mudança | Interação |
| Por decidir | Manteve | A Inês regressa ao presente com a visita e o exame marcados e sem ter feito a mudança | Regresso ao presente, chamado pela viagem no tempo |
| Mudou ou manteve | Qualquer outro | Nunca | Pedido recusado |

- Época: qualquer das três pode ser guardada. As viagens permitidas, por exemplo de 1962 diretamente para 1994, decide-as a viagem no tempo e não este sistema.
- Visitas: passam de por visitar a visitada quando a Inês entra na divisão do passado da mudança, e só voltam atrás numa partida nova.
- Exames: passam de por examinar a examinado quando a Inês examina o objeto da mudança na época em que se muda, com a mudança ativa e por decidir. Só voltam atrás numa partida nova. Quem os escreve é a interação.
- Marcos: passam de não atingido a atingido uma só vez. A primeira viagem e o primeiro regresso são escritos pela viagem no tempo.

### Interações com outros sistemas

| Sistema | Lê | Escreve |
| ---- | ---- | ---- |
| Viagem no tempo | Época, marcos, o valor da mudança do destino, se ela está ativa, a marca de exame dessa mudança e o aviso de partida nova | Época, marcos e visitas. Chama o regresso ao presente |
| Divisões e variantes por época | Época, versão de cada objeto, avisos de mudança e aviso de partida nova | Nada |
| Interação | Se um objeto está alterado, de que mudança depende, o valor dela, se está ativa e o aviso de partida nova | Mudou e o exame |
| Feedback de consequências | Valor de cada mudança, avisos de mudança e de partida nova, a tabela de consequências e a época de cada mudança | Nada |
| Inventário | O aviso de partida nova | Nada |
| Interface e menus | Época e aviso de partida nova | Pede a partida nova (vertical slice) |
| Introdução | Época, valor da mudança, se está ativa e aviso de partida nova | Nada |
| Diálogo, caderno de pistas e finais | Valor de cada mudança | Nada |
| Gravação (Alpha) | Cópia completa do estado | Restaura a cópia |
| API e estatísticas (Alpha) | Número e valor de cada mudança quando se fixa | Nada |
| Áudio (Full Vision) | Época | Nada |

Antes de uma mudança principal, a interação pede confirmação ao jogador. O estado do mundo só recebe a mudança depois de confirmada, e a janela de confirmação é desenhada na interação e na interface.

A escolha final (a 5 do catálogo) fica no GDD dos finais e não aqui.

## Casos limite

- Se um pedido tenta fixar uma mudança que já está fixa: é recusado, o valor não muda e ninguém é avisado. Isto evita enviar a mesma escolha duas vezes à API.
- Se um pedido tenta fixar uma mudança que não está ativa no MVP (2 a 4): é recusado e a mudança fica por decidir.
- Se o jogador cancela a janela de confirmação: o estado do mundo não recebe nada e a mudança continua por decidir.
- Se a Inês faz a mudança e regressa ao presente no mesmo instante: a mudança fixa-se como mudou, e o regresso não a muda para manteve.
- Se a Inês chega à divisão da mudança e regressa sem examinar o objeto que se muda: a mudança continua por decidir e a Inês pode voltar. Assim, um jogador perdido não perde a mudança sem saber que ela existia.
- Se a Inês regressa ao presente sem ter entrado na divisão da mudança: continua por decidir.
- Se a Inês volta a uma divisão do passado depois de a mudança estar fixa, como mudou ou como manteve: o objeto aparece como ela o deixou e já não responde à ação de mudar.
- Se alguém pede a versão de um objeto da tabela numa época sem versão definida: devolve a original, sem erro.
- Se alguém pede a versão de um objeto que não está na tabela: devolve a versão original e regista um erro, para a falha se ver nos testes.
- Se a tabela tem um objeto que depende de mais do que uma mudança: a tabela é recusada ao carregar e o erro diz qual é o objeto. Sem isto, as 16 combinações deixavam de estar garantidas.
- Se alguém pede uma época ou um valor que não existe: é recusado e o estado fica como estava.
- Se alguém pede a época em que a Inês já está: é recusado, o estado fica como estava e não há aviso. É a mesma regra das mudanças fixas e dos marcos já atingidos.
- Se a ligação cai ou o jogador sai quando uma mudança se fixa: o estado guarda-a na mesma. O envio à API é tratado pelas estatísticas, como diz o ADR-0001.
- Se começa uma partida nova: o estado volta ao inicial, sem nada da anterior, e quem estiver interessado é avisado uma vez.
- Se uma cópia guardada (Alpha) tem um valor que não existe, por exemplo uma mudança com valor 3: a restauração falha por inteiro e o estado atual não muda. Os valores guardam-se como números inteiros, porque o JSON do Godot devolve inteiros como decimais.

## Dependências

Depende de: nenhum sistema.

Dependem dele, os 14 sistemas do índice:

| Sistema | Prioridade | Tipo | O que usa |
| ---- | ---- | ---- | ---- |
| Viagem no tempo | MVP | Dura | Escreve a época, os marcos e as visitas, e chama o regresso ao presente. Lê a época, os marcos, o valor da mudança do destino, se ela está ativa, a marca de exame dessa mudança e o aviso de partida nova |
| Divisões e variantes por época | MVP | Dura | Lê a época, a versão de cada objeto, os avisos de mudança e o aviso de partida nova |
| Interação | MVP | Dura | Escreve o mudou e o exame. Lê se um objeto está alterado, de que mudança depende, o valor dela, se está ativa e o aviso de partida nova |
| Feedback de consequências | MVP | Dura | Lê o valor de cada mudança, os avisos, a tabela de consequências e a época de cada mudança |
| Inventário | MVP | Dura | O aviso de partida nova, para ficar vazio |
| Interface e menus | MVP | Dura | Depois do teste do MVP, lê a época, para mostrar o ano na pausa, e o aviso de partida nova, para a fechar. A partir do vertical slice, pede a partida nova no menu principal |
| Introdução | MVP | Dura | Lê a época, o valor da mudança, se está ativa e o aviso de partida nova |
| Diálogo | Vertical Slice | Dura | Lê o valor de cada mudança para escolher as falas |
| Caderno de pistas | Vertical Slice | Suave | Lê as mudanças para ligar as pistas. Funciona sem elas, com menos ligações |
| Finais | Alpha | Dura | Lê todas as mudanças para escolher o final |
| Gravação | Alpha | Dura | Lê uma cópia completa do estado e restaura-a |
| API | Alpha | Dura | Lê o número e o valor de cada mudança quando se fixa |
| Estatísticas de escolhas | Alpha | Dura | Lê o número e o valor de cada mudança quando se fixa |
| Áudio | Full Vision | Suave | Lê a época |

Contratos fora deste GDD:

- O número de cada mudança (1 a 4) é o `IdEscolha` do catálogo em `database/dados_iniciais.sql`. Se o catálogo mudar, este GDD muda também.
- O formato JSON que a API recebe não é definido aqui. Fica no GDD da API, a partir dos valores desta tabela.

Os 7 GDD do MVP que dependem dele já o listam. Os outros 7 têm de o listar quando forem escritos.

## Referências cruzadas

Alguns GDD alvo ainda não existem. Ficam declarados já, para os verificar quando forem escritos.

| Este documento refere | GDD alvo | Elemento específico | Natureza |
| ---- | ---- | ---- | ---- |
| Quem escreve a época e chama o regresso | `design/gdd/viagem-no-tempo.md` | Viagens permitidas entre épocas e o regresso ao presente | Regra de estado |
| Divisão dos objetos da tabela de consequências | `design/gdd/divisoes-e-variantes-por-epoca.md` | Divisão de cada objeto da tabela de consequências | Dados |
| Janela de confirmação antes de uma mudança | `design/gdd/interacao.md` | Pedir confirmação e só então escrever o mudou | Regra de estado |
| A pausa e o flash das consequências | `design/gdd/feedback-de-consequencias.md` | Valor de cada mudança e tabela de consequências | Dados |
| A escolha final (a 5 do catálogo) | `design/gdd/finais.md` | Quem a guarda e como se lê | Dados |
| Formato JSON das mudanças | `design/gdd/api.md` | Corpo do pedido a partir do número e do valor | Contrato |

## Critérios de aceitação

O sistema não tem fórmulas, por isso os critérios vêm do desenho detalhado e dos casos limite.

1. Dado uma partida nova, quando se lê o estado, então a época é presente, as quatro mudanças estão por decidir, nenhuma divisão está visitada, nenhum objeto está examinado e os dois marcos estão por atingir. Teste: automático.
2. Dado a época presente, quando a viagem pede 1962, então a época guardada é 1962 e é emitido um aviso. Quando pede um valor que não existe, então é recusado e a época continua a mesma, sem aviso. Teste: automático.
3. Dado uma partida nova com a lista de mudanças ativas do MVP, quando se pede para fixar a mudança 2, 3 ou 4, então é recusado e a mudança continua por decidir. Quando se pergunta se uma mudança está ativa, a resposta é sim para a 1 e não para a 2, 3 e 4. Teste: automático.
4. Dado a mudança 1 por decidir, quando a interação a fixa como mudou, então o valor passa a mudou (opção 1 do catálogo) e é emitido um aviso com o número 1. Teste: automático.
5. Dado a mudança 1 por decidir, a visita à sala de 1962 marcada e a jarra examinada, quando se pede o regresso ao presente sem a mudança ter sido feita, então a mudança passa a manteve (opção 2 do catálogo). Teste: automático.
6. Dado a mudança 1 por decidir e a visita à sala de 1962 por marcar, ou marcada com a jarra por examinar, quando se pede o regresso ao presente, então a mudança continua por decidir. Teste: automático.
7. Dado a mudança 1 já fixa, quando alguém pede para a fixar com outro valor, então é recusado, o valor não muda e não há aviso. Vale para mudou e para manteve. Teste: automático.
8. Dado a Inês na sala de 1962, quando faz a mudança e regressa ao presente no mesmo instante, então o valor final é mudou. Teste: automático.
9. Dado os marcos por atingir, quando a Inês faz a primeira viagem e depois o primeiro regresso, então cada marco passa a atingido uma só vez. Um pedido para voltar a não atingido é recusado. Teste: automático.
10. Dado a mudança 1 por decidir ou manteve, quando se pergunta a versão da jarra no presente, então devolve original (colada). Dado mudou, devolve alterada (inteira). Teste: automático.
11. Dado a mudança 1 mudou, quando a interação pergunta se a jarra está alterada, então a resposta é sim. Com por decidir ou manteve é não. Teste: automático.
12. Dado as quatro mudanças ativas e cada uma das 16 combinações de mudou ou manteve, quando se pede a versão de cada objeto da tabela em cada época, então cada objeto depende só da sua mudança e nenhuma combinação dá erro. Teste: automático.
13. Dado uma tabela com um objeto cujas linhas dependem de duas mudanças diferentes, quando o jogo a carrega, então a tabela é recusada e o erro diz o nome do objeto. Teste: automático.
14. Dado um objeto que não está na tabela, quando se pede a sua versão, então devolve a versão original e fica um erro registado. Teste: automático.
15. Dado um ouvinte registado, quando a época, uma mudança, uma visita, um exame ou um marco muda, então o ouvinte recebe um aviso por cada alteração. Quando o pedido é recusado, não recebe nenhum. Teste: automático.
16. Dado um estado com a mudança 1 mudou, época 1962 e o primeiro regresso atingido, quando começa uma partida nova, então o estado volta ao do critério 1 e os ouvintes recebem um só aviso, o de reinício. Teste: automático.
17. Dado a mudança 1 mudou e a Inês de regresso à sala de 1962, quando a divisão carrega, então a jarra aparece tirada da ponta da mesa e a mudança não se deixa repetir. Teste: integração, com captura de ecrã guardada em `production/qa/evidence/`. Só se corre quando existirem as divisões e a interação.
18. Dado o primeiro regresso por atingir, quando um sistema pergunta se já aconteceu, então a resposta é não antes do regresso e sim depois. Teste: integração.
19. Alpha. Dado uma cópia guardada com uma mudança de valor 3, quando se restaura, então a restauração falha e o estado atual não muda. Teste: automático, quando a gravação existir.
20. Dado a mudança 1 mudou, quando se pede a versão da jarra em 1994, então devolve alterada (inteira). Dado a mudança 3 mudou, quando se pede a versão do telefone em 1962, então devolve a original, sem erro. Teste: automático.
21. Dado a mudança 1 manteve, quando a interação pergunta pela mudança da jarra, então recebe o número 1 e o valor manteve, e a jarra não está alterada. Teste: automático.

Ficam sem critério aqui o inventário (os critérios estão no GDD do inventário), o cancelar da janela de confirmação (da interação) e a ligação que cai (das estatísticas e do ADR-0001).

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Chegar à divisão e regressar logo conta como manteve, ou só se examinou o objeto? | Decidido na revisão cruzada: só se examinou o objeto | Decidido a 2026-12-28 |
| O inventário lê ou escreve o estado? | Decidido no GDD do inventário: não, só recebe o aviso de partida nova | Decidido a 2026-12-27 |
| Em que divisão estão a fotografia da Teresa e do Rui, as ferramentas do Artur, as marcas da porta e o caderno da Amélia? | Decidido no GDD das divisões: sala, escritório, cozinha e quarto | Decidido a 2026-12-27 |
| A escolha final guarda-se aqui ou nos finais? | GDD dos finais | Na sua escrita |
| A janela de confirmação aparece também no regresso sem ter feito a mudança, para evitar um manteve por engano? | Decidido no GDD da viagem no tempo: sim. O desenho da janela fica no GDD da interação | Decidido a 2026-12-27 |
| Se a Inês puder andar entre divisões no passado (cozinha e escritório em 1994), quem marca a visita? | Decidido no GDD das divisões: a viagem no tempo, e só na divisão da mudança do destino | Decidido a 2026-12-27 |
| Que marcos há além dos dois do MVP (por exemplo o candeeiro e a pasta)? | GDD do diálogo e capítulos | No vertical slice |
| Onde vive o estado entre cenas? O Godot liberta a cena ao mudar de cena, por isso tem de ficar fora dela (ver `core.md`) | Decidido na arquitetura: numa cena raiz fixa, `Jogo.tscn`, que nunca sai da árvore. Só a divisão é trocada (`docs/architecture/architecture.md`) | Decidido a 2026-12-28 |
