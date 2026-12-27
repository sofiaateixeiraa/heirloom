# Inventário

> **Estado**: Desenhado\
> **Criado**: 2026-12-27\
> **Atualizado**: 2026-12-27\
> **Pilares**: 4 (Pequeno e completo)

## Resumo

O inventário guarda o que a Inês apanha, sobretudo as fotografias da avó, e deixa-a usá-las quando quiser. No MVP tem só a fotografia da sala em 1962. Sem este sistema, ela não teria como levar a fotografia consigo para o passado e voltar.

Camada: Core. Prioridade: MVP. Depende de: estado do mundo.

## Visão geral

O inventário é o sistema que guarda o que a Inês apanha na casa, sobretudo as fotografias que a avó lhe deixou, e que lhe permite usá-las mais tarde. O jogador apanha um objeto com o rato, abre o inventário e escolhe o que quer usar. A sensação que se procura é a de levar consigo um pedaço da família, em que cada fotografia guardada é um lugar onde ainda se pode ir. Por dentro, o sistema mantém a lista do que foi apanhado na partida, diz às divisões o que já não deve aparecer e avisa a viagem no tempo quando uma fotografia é usada. Não decide o que uma fotografia faz nem para onde leva, apenas a guarda e a entrega. Sem ele, a Inês não teria como levar uma fotografia para o passado e regressar com ela. No MVP há um só objeto, a fotografia da sala em 1962, que se apanha no presente, se usa e nunca se gasta.

## Desenho detalhado

### Regras principais

1. O inventário guarda a lista dos objetos que a Inês apanhou na partida, pela ordem em que os apanhou. A lista é do inventário e não passa pelo estado do mundo.
2. Os dados de cada objeto (nome, descrição curta, ícone e tipo) ficam num ficheiro de dados. No MVP há um só objeto, a fotografia da sala em 1962, do tipo fotografia de viagem.
3. Um objeto entra quando a interação pede para o apanhar. Entra na lista uma vez, deixa de estar à vista na divisão e não volta a aparecer nessa partida.
4. Não há limite de objetos. Os objetos não se combinam, não se gastam nem se deitam fora.
5. A tecla I ou Tab abre o inventário, numa folha de papel por cima do jogo, e volta a fechá-lo. Esc também o fecha. As teclas, a folha e a seleção são deste sistema, e as teclas são tratadas antes da navegação de foco do Godot, que também usa o Tab.
6. Com o inventário aberto, a Inês não anda e os cliques não chegam à casa. A viagem no tempo pede o bloqueio do inventário durante uma viagem e enquanto a confirmação do regresso está aberta. A interação pede-o enquanto uma das suas janelas de confirmação está aberta, seja de uma mudança ou do regresso. O sistema de interface e menus pede-o durante um diálogo, o menu de pausa e as restantes janelas de confirmação. Cada bloqueio tem o nome de quem o pede, conta uma só vez por nome e só quem o pediu o liberta. O inventário só abre quando ninguém o está a bloquear.
7. Um objeto usa-se com um clique, ou escolhendo-o com as setas e carregando no Enter. O inventário fecha primeiro e só depois avisa qual foi o objeto usado. Conta como aberto até a folha acabar de fechar, e durante o fecho fica com os cliques e as teclas, para não chegarem à casa nem à pausa. Se durante o fecho chegar um bloqueio ou começar uma partida nova, não há aviso de uso. Quem decide o que acontece é o sistema que recebe o aviso. Passar o rato por cima de um objeto seleciona-o sem o usar. Enquanto a folha abre, I, Tab e Esc fecham-na, e os cliques e o Enter nos objetos são ignorados. Ao abrir, fica selecionado o primeiro objeto, e, se a lista não couber na folha, desliza para mostrar o selecionado.
8. O inventário é o mesmo no presente e no passado. No passado, usar outra fotografia que não a da viagem segue a regra 4 do GDD da viagem no tempo.
9. Numa partida nova, o inventário fica vazio ao receber o aviso, mas os bloqueios mantêm-se até quem os pediu os libertar. A sala só começa a carregar no frame seguinte, já com o inventário vazio.

### Estados e transições

| Estado | Passa para | Quando |
| ---- | ---- | ---- |
| Fechado | Aberto | I ou Tab, sem nenhum bloqueio |
| Aberto | Fechado | I, Tab ou Esc, uso de um objeto, pedido de bloqueio ou partida nova |

### Interações com outros sistemas

| Sistema | O inventário recebe | O inventário dá |
| ---- | ---- | ---- |
| Estado do mundo | Aviso de partida nova | Nada |
| Interação | Pedido para apanhar um objeto, pedido de bloqueio e de libertação | Se o objeto já foi apanhado e aviso de inventário aberto ou fechado |
| Divisões e variantes por época | Nada | Que objetos foram apanhados e aviso quando um é apanhado |
| Viagem no tempo | Pedido de bloqueio e de libertação | Aviso do objeto usado |
| Feedback de consequências | Pedido de bloqueio e de libertação | Nada |
| Movimento | Nada | Aviso de inventário aberto ou fechado |
| Interface e menus | Pedido de bloqueio e de libertação | Nada |
| Gravação (Alpha) | Lista guardada | Cópia da lista |

## Casos limite

- Se chega um pedido para apanhar um objeto que já está na lista: é recusado, a lista não muda e ninguém é avisado.
- Se chega um pedido para apanhar um objeto sem dados no ficheiro: não entra, o objeto continua à vista e fica um erro registado.
- Se o jogador carrega em I ou Tab quando o inventário não pode abrir: é ignorado e não fica em espera.
- Se há dois bloqueios e só um é libertado: o inventário continua sem abrir.
- Se o mesmo sistema pede o bloqueio duas vezes: conta uma só vez e basta libertá-lo uma vez.
- Se chega um pedido de libertação de quem não tem bloqueio: é ignorado.
- Se chega um pedido de bloqueio com o inventário aberto, mesmo durante o fecho depois de um uso: fecha sem usar nada.
- Se o inventário está vazio: abre na mesma, com a frase "Ainda não tenho nada."
- Se o jogador carrega em Esc com o inventário aberto: fecha só o inventário e não abre a pausa.
- Se o jogador faz duplo clique ou repete o Enter: o objeto é usado uma só vez, porque o segundo é ignorado enquanto a folha fecha.
- Se ninguém reage ao objeto usado: o inventário fecha e não acontece nada. Cada objeto novo com uso tem de ter um sistema que o receba.
- Se começa uma partida nova com o inventário aberto: fecha e esvazia.
- Se uma lista guardada (Alpha) tem um objeto que já não existe nos dados: esse objeto é ignorado, os outros voltam e fica um erro registado.

## Dependências

| Depende de | Tipo | O que o inventário precisa | GDD |
| ---- | ---- | ---- | ---- |
| Estado do mundo | Dura | O aviso de partida nova | `estado-do-mundo.md` |

| Dependem dele | Tipo | O que usam | GDD |
| ---- | ---- | ---- | ---- |
| Viagem no tempo | Dura | O aviso do objeto usado e o bloqueio | `viagem-no-tempo.md` |
| Divisões e variantes por época | Suave | Os objetos apanhados e o aviso quando um é apanhado | `divisoes-e-variantes-por-epoca.md` |
| Interação | Dura | Pedir para apanhar, saber se um objeto já foi apanhado, saber se o inventário está aberto e bloqueá-lo | `interacao.md` |
| Feedback de consequências | Dura | Bloquear e libertar o inventário | `feedback-de-consequencias.md` |
| Movimento | Suave | O aviso de inventário aberto ou fechado, para bloquear o andar | `movimento.md` |
| Interface e menus | Dura | O bloqueio durante o diálogo, a pausa e as confirmações | `interface-e-menus.md` |
| Gravação (Alpha) | Dura | Copiar e restaurar a lista | Por escrever |

## Imagem e som

- O inventário é uma folha de papel por cima do jogo, igual em todas as épocas, com a paleta da interface (guia de arte, secções 4 e 7).
- Cada objeto tem um ícone de 16x16. A fotografia de 1962 usa a borda recortada.
- O objeto escolhido tem um marcador ao lado, para não depender só da cor.
- Um objeto apanhado desaparece da divisão sem mais efeitos.
- O MVP não tem som. Mais tarde, um som de papel ao abrir e ao fechar.

## Sensação

- Calmo, como tirar uma coisa do bolso. A folha desliza ao abrir e ao fechar em 0,15 a 0,2 s, sem saltos nem ressaltos. A duração fica no ficheiro de dados e começa em 0,15 s. Um valor fora do intervalo passa ao limite mais próximo e fica um aviso registado.
- Começa a abrir até 100 ms depois da tecla.

## Interface

- Uma lista com o ícone e o nome de cada objeto, e a descrição do que está escolhido.
- Funciona com o rato e com as setas e o Enter. Com o rato, passar por cima seleciona e o clique usa.
- O desenho do ecrã faz-se no Figma. O ecrã é deste sistema, e o GDD da interface e menus só define o estilo comum das folhas.

## Referências cruzadas

| Este documento refere | Documento alvo | Elemento específico | Natureza |
| ---- | ---- | ---- | ---- |
| Aviso de partida nova | `design/gdd/estado-do-mundo.md` | Aviso de reinício | Contrato |
| Objetos apanhados | `design/gdd/divisoes-e-variantes-por-epoca.md` | Regras 5 e 10 | Dados |
| Uso da fotografia e bloqueio | `design/gdd/viagem-no-tempo.md` | Regras 3, 4, 5 e 7 | Contrato |
| Bloqueio e estilo das folhas | `design/gdd/interface-e-menus.md` | Pedido de bloqueio | Contrato |
| Apanhar um objeto | `design/gdd/interacao.md` | Pedido de apanhar | Contrato |
| Bloqueio do andar | `design/gdd/movimento.md` | Aviso de aberto ou fechado | Contrato |
| Folha, ícones e animação | `design/art/art-bible.md` | Secção 7 | Dados |

## Critérios de aceitação

1. Dado o ficheiro de dados do MVP, quando o jogo o carrega, então há um só objeto, a fotografia da sala em 1962, com nome, descrição, ícone e tipo fotografia de viagem. Teste: automático.
2. Dado o inventário vazio e a fotografia na sala, quando há o pedido para a apanhar, então fica na lista, deixa de estar à vista e continua assim quando a sala volta a carregar. Teste: integração.
3. Dado dois objetos de teste, quando são apanhados um a seguir ao outro, então a lista tem-nos por essa ordem e o estado do mundo não muda. Teste: automático.
4. Dado um objeto já na lista, quando há um segundo pedido para o apanhar, então a lista não muda e não há aviso. Teste: automático.
5. Dado um objeto sem dados no ficheiro, quando há o pedido para o apanhar, então não entra e fica um erro registado. Teste: automático.
6. Dado 20 objetos de teste, quando são apanhados e um deles é usado, então os 20 continuam na lista. Teste: automático.
7. Dado o inventário fechado, quando se carrega em I ou em Tab, então abre. Com ele aberto, mesmo com o foco na lista, I, Tab ou Esc fecham-no, e o Esc não abre a pausa. Teste: integração.
8. Dado o inventário aberto, quando se carrega em WASD ou se clica na casa, então a Inês não se mexe e nenhum objeto da divisão reage. Teste: integração.
9. Dado um bloqueio pedido, quando se carrega em I ou Tab, então o inventário não abre, e essa tecla também não o abre depois de o bloqueio ser libertado. Dado dois bloqueios de sistemas diferentes, só abre depois de os dois serem libertados. Dado dois pedidos do mesmo sistema, basta uma libertação. Teste: automático.
10. Dado o inventário aberto com um objeto, quando se faz duplo clique nele, ou Enter duas vezes, então o inventário fecha, há um só aviso de uso, depois de a folha acabar de fechar, e o segundo clique não chega à casa. Teste: integração.
11. Dado a Inês no presente com a fotografia, quando a usa no inventário, então a viagem para 1962 começa. Teste: integração.
12. Dado a Inês em 1962, quando abre o inventário, então vê a mesma lista do presente. Se usar outra fotografia (de teste), continua em 1962 e diz uma frase. Teste: integração.
13. Dado o inventário aberto com a fotografia, quando começa uma partida nova, então fecha, fica vazio e a fotografia volta a estar na sala. Teste: integração.
14. Dado o inventário vazio, quando abre, então mostra "Ainda não tenho nada." Teste: captura de ecrã em `production/qa/evidence/`.
15. Dado o inventário com a fotografia, quando o rato passa por cima do objeto ou se escolhe com as setas, então vê-se o marcador e a descrição nos dois casos e o objeto não é usado. Teste: captura de ecrã em `production/qa/evidence/`.
16. Dado o inventário aberto, quando chega um pedido de bloqueio, então fecha e não há aviso de uso. Teste: automático.
17. Dado 20 objetos de teste, quando o inventário abre, então o primeiro está selecionado, e, quando se desce até ao último com as setas, ele fica à vista. Teste: integração, com captura de ecrã em `production/qa/evidence/`.
18. Dado a duração no ficheiro de dados, quando se carrega em I, então a animação começa sem atraso programado e fica configurada com essa duração, verificada ao avançar o tempo de forma simulada. Um valor de 0 ou 1 s passa a 0,15 ou 0,2 s e fica um aviso registado. Teste: automático.
19. Dado um objeto de teste sem sistema que o receba, quando é usado, então o inventário fecha, a lista não muda e nada mais acontece. Teste: automático.
20. Dado um objeto usado e a folha a fechar, quando chega um bloqueio ou começa uma partida nova, então não há aviso de uso. Teste: automático.
21. Dado a folha a fechar depois de um uso, quando se carrega em Esc, então a pausa não abre. Dado a folha a abrir, quando se carrega em I, Tab ou Esc, então fecha sem usar nada. Teste: integração.

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Como é que o jogador fica a saber da tecla I? | Decidido no GDD da introdução: numa folha, depois de apanhar a fotografia | Decidido a 2026-12-27 |
| Um objeto apanhado no passado desaparece só dessa época ou de todas? | Decidido no GDD da interação: de todas | Decidido a 2026-12-27 |
| É preciso um aviso quando um objeto é apanhado? | Teste com jogadores | No teste do MVP |
| Que outros objetos se apanham nos capítulos seguintes? | Planeamento dos capítulos | No vertical slice |
| Como é o desenho da folha do inventário? | Figma | Antes de implementar a interface |
