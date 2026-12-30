# Interação

> **Estado**: Desenhado\
> **Criado**: 2026-12-27\
> **Atualizado**: 2026-12-30\
> **Pilares**: 2 (A casa conta a história)

## Resumo

A interação deixa o jogador examinar, apanhar e usar com o rato os objetos que a Inês tem perto, e é por ela que se fazem as mudanças no passado. É a forma de descobrir o que a casa guarda. Sem ela, só se podia andar pela casa.

Camada: Core. Prioridade: MVP. Depende de: movimento, divisões e variantes por época, inventário e estado do mundo.

## Visão geral

A interação é o sistema que deixa o jogador mexer nas coisas da casa com o rato, enquanto anda com o teclado. Quando a Inês está perto de um objeto, um contorno amarelo mostra que está ao alcance e o cursor diz o que vai acontecer: uma lupa para examinar e uma mão para apanhar ou usar. Um clique faz a ação. O sistema decide que objetos respondem e quais estão ao alcance, pede ao inventário para guardar o que ela apanha, e é aqui que a Inês faz as mudanças no passado, sempre depois de o jogador confirmar. Também mostra as janelas de confirmação e avisa os outros sistemas do que aconteceu, sem precisar de saber quem está a ouvir. Para o jogador, é o momento de curiosidade: chegar perto, olhar e descobrir o que cada coisa guarda da família. Sem ele, a casa só se atravessava, e não havia pistas para encontrar nem nada para mudar.

## Desenho detalhado

### Regras principais

1. Um ficheiro de dados diz que objetos respondem ao rato e, para cada época, a ação (examinar, apanhar ou mudar), as frases e, nos que se mudam, a pergunta da confirmação. O lugar e o tamanho de cada um vêm das divisões. O que não estiver no ficheiro é cenário. Todos os objetos da tabela de consequências estão no ficheiro e têm uma frase de dúvida para a versão alterada, incluindo os que só mostram o custo.
2. Um objeto está ao alcance quando a distância entre a posição da Inês e a área do objeto não passa o alcance definido. A direção para onde ela olha não conta. Cada objeto do ficheiro tem de ter um sítio livre no chão de onde fique ao alcance, em cada época e versão em que responde.
3. O rato está sobre um objeto quando está dentro da área do desenho dele, o mesmo retângulo que conta para o alcance. Se o rato está sobre dois objetos, conta o que se desenha à frente.
4. Com o rato sobre um objeto ao alcance, aparece o contorno amarelo e o cursor mostra a ação do próximo clique: lupa para examinar e mão para apanhar ou mudar. Num objeto que se muda, é a lupa até ele ser examinado nessa época, e continua a ser a lupa se a mudança não está ativa ou já está fixa. Fora do alcance, o cursor é o normal e não há contorno.
5. Só o botão esquerdo atua. Um clique num objeto ao alcance faz a ação. Num objeto longe, a Inês diz "Tenho de chegar mais perto." No vazio, não acontece nada.
6. Examinar mostra a frase do objeto nessa época. Se o objeto está alterado, mostra a frase de dúvida. A exceção é a época em que a ação do objeto é mudar: aí mostra uma frase própria para depois da mudança, por exemplo "Pronto. Daqui já não cai."
7. Para apanhar um objeto, a interação pede-o ao inventário. Se ele aceitar, o objeto sai da divisão e não volta a aparecer em nenhuma época.
8. Um objeto que se muda começa por ser examinado. Depois disso, o cursor passa a ser a mão e o clique seguinte abre a confirmação. A interação lembra o que já foi examinado em cada época, até à partida nova. Examinar um objeto numa época não conta nas outras. Quando a Inês examina o objeto de uma mudança ativa e por decidir, na época em que se muda, a interação marca o exame no estado do mundo, e é isso que deixa o regresso fixar o manteve. Se a mudança não está ativa ou já está fixa, o objeto só se examina.
9. Confirmar escreve "mudou" no estado do mundo, e as divisões trocam o objeto. Cancelar não altera nada.
10. A janela de confirmação é uma folha de papel com uma frase e duas opções. Usa-se com o rato, ou com as setas e o Enter, e o Esc cancela. Abre com a opção que não altera nada já selecionada: "Cancelar" numa mudança e "Ficar aqui" no regresso. A viagem no tempo usa a mesma janela no regresso. A pausa usa-a para confirmar a saída do jogo, com "Ficar" já selecionado, e nesse caso funciona com o jogo parado. As teclas que a janela usa não passam para o resto do jogo, por isso o Esc que cancela não abre a pausa.
11. Enquanto uma janela de confirmação está aberta, seja quem for a pedi-la, a interação bloqueia o andar e o inventário, e os cliques não chegam à casa. Ao fechar, liberta os seus bloqueios.
12. A frase aparece numa etiqueta de papel por cima da Inês, uma de cada vez, e uma nova substitui a anterior. A etiqueta acompanha a Inês. Fecha quando o jogador clica ou quando a Inês se afasta do sítio onde a frase apareceu, mas nunca antes de um tempo mínimo. O clique que a fecha atua também no que estiver por baixo. Quando uma janela de confirmação abre, a etiqueta fecha logo, mesmo antes do tempo mínimo. Outros sistemas podem pedir uma frase.
13. Quem precisa de parar a interação pede um bloqueio com o seu nome, como no movimento. Bloqueada, ou com o inventário aberto, não há contorno, o cursor é o normal e os cliques não fazem nada.
14. A interação avisa que um objeto foi examinado, apanhado ou mudado, com o nome do objeto, sem saber quem ouve.

### Estados e transições

| Estado | Passa para | Quando |
| ---- | ---- | ---- |
| Livre | Sobre um objeto | O rato está sobre um objeto ao alcance |
| Sobre um objeto | Livre | O rato sai ou o objeto deixa de estar ao alcance |
| Sobre um objeto | A confirmar | O jogador clica num objeto que se pode mudar, já examinado nessa época |
| Livre, Sobre um objeto ou Bloqueada | A confirmar | A viagem pede a confirmação do regresso ou a pausa pede a da saída |
| A confirmar | Livre ou Bloqueada | Confirma ou cancela. Fica bloqueada se houver um bloqueio ou o inventário estiver aberto |
| Livre ou Sobre um objeto | Bloqueada | Há um bloqueio ou o inventário abre |
| Bloqueada | Livre | Não há bloqueios e o inventário está fechado |

### Interações com outros sistemas

| Sistema | A interação recebe | A interação dá |
| ---- | ---- | ---- |
| Movimento | Posição da Inês | Pedido de bloqueio do andar |
| Divisões e variantes por época | Lugar e tamanho dos objetos, época e aviso de divisão pronta | Nada |
| Inventário | Se um objeto já foi apanhado e o aviso de aberto ou fechado | Pedido para apanhar, de bloqueio e de libertação |
| Estado do mundo | Se um objeto está alterado, a mudança, o valor, se está ativa e o aviso de partida nova | "Mudou" e o exame |
| Viagem no tempo | Pedido de confirmação, de frase e de bloqueio | Resposta à confirmação |
| Feedback de consequências | Pedido de bloqueio e de libertação | Nada |
| Introdução | Nada | Avisos de examinado, apanhado e mudado |
| Caderno e áudio (provisório) | Nada | Avisos de examinado, apanhado e mudado |
| Interface e menus | Estilo das folhas, pedido de confirmação da saída e bloqueio no diálogo e na pausa | Resposta à confirmação |

## Fórmulas

Há duas contas, em píxeis da resolução base (640x360).

O alcance:

`ao_alcance = distancia(posicao_ines, area_objeto) ≤ alcance`

| Variável | Tipo | Intervalo | Origem | Descrição |
| ---- | ---- | ---- | ---- | ---- |
| `posicao_ines` | vetor | dentro da divisão | calculado | O centro da área dos pés, dado pelo movimento |
| `area_objeto` | retângulo | dentro da divisão | dados das divisões | A área do desenho do objeto |
| `alcance` | decimal | 32 a 80 px | ficheiro de dados | Começa em 48 px |

A distância mede-se até ao ponto mais próximo da área, e o resultado é sim ou não. Exemplo: com alcance 48, um objeto a 40 px responde e a 60 px não. O protótipo usava 110 px num ecrã com o dobro do tamanho (55 px aqui). Abaixo de 32 há objetos em cima de móveis que ficam impossíveis de alcançar, e acima de 80 quase não é preciso aproximar.

O tempo mínimo da frase:

`tempo_minimo = min(base + letras × por_letra, maximo)`

| Variável | Tipo | Intervalo | Origem | Descrição |
| ---- | ---- | ---- | ---- | ---- |
| `base` | decimal | 0,5 a 2 s | ficheiro de dados | Tempo para reparar na etiqueta, começa em 1 s |
| `letras` | inteiro | 1 ou mais | calculado | Caracteres da frase |
| `por_letra` | decimal | 0,03 a 0,08 s | ficheiro de dados | Começa em 0,05 s |
| `maximo` | decimal | 4 a 10 s | ficheiro de dados | Começa em 6 s |

Exemplo: "Tinha a certeza de que esta jarra estava partida." tem 49 caracteres, o que dá 3,45 s. Uma frase de 200 caracteres fica nos 6 s. Passado o tempo mínimo, a etiqueta fecha quando o jogador clica ou quando a Inês anda mais do que o `alcance` desde o sítio onde a frase apareceu.

## Casos limite

- Se o objeto debaixo do rato deixa de estar ao alcance ou muda de versão: o contorno e o cursor atualizam-se logo.
- Se o jogador clica enquanto a Inês anda: conta a posição da Inês no momento do clique.
- Se o rato sai da janela do jogo ou a janela perde o foco: o contorno desaparece.
- Se o jogador clica num objeto que se muda e a Inês está longe: ela diz a frase de chegar mais perto e o objeto não conta como examinado.
- Se chega um bloqueio com a confirmação aberta: a janela fica e continua a responder, porque a viagem pode pedir o bloqueio para a própria janela. O bloqueio só afeta a casa.
- Se chega um pedido de confirmação com outra aberta: é recusado e quem pede fica a saber.
- Se começa uma partida nova ou a divisão volta a carregar com a confirmação aberta: fecha sem escrever nada, liberta os bloqueios e responde "cancelado".
- Se começa uma partida nova: esquece o que foi examinado e fecha a etiqueta.
- Se o estado do mundo recusa o "mudou": a janela fecha, nada muda e fica um erro registado.
- Se o jogador faz duplo clique ou repete o Enter na confirmação: conta uma vez, e o clique não passa para a casa.
- Se o inventário recusa apanhar: o objeto fica como estava e não há frase.
- Se um objeto do ficheiro não tem lugar na divisão nessa época: não responde. Se os dados das divisões dizem que devia existir, fica um erro registado.
- Se falta a frase de um objeto numa época: não aparece etiqueta e fica um erro registado. O exame conta na mesma.
- Se a divisão volta a carregar com uma frase no ecrã: a frase fecha.
- Se parte da etiqueta fica fora do ecrã: é empurrada para dentro.
- Se o alcance ou os tempos no ficheiro estão fora do intervalo: usa-se o limite mais próximo e fica um aviso registado.

## Dependências

| Depende de | Tipo | O que a interação precisa | GDD |
| ---- | ---- | ---- | ---- |
| Movimento | Dura | A posição da Inês e o bloqueio do andar | `movimento.md` |
| Divisões e variantes por época | Dura | O lugar e o tamanho dos objetos, a época e o aviso de divisão pronta | `divisoes-e-variantes-por-epoca.md` |
| Inventário | Dura | Apanhar, saber o que já foi apanhado, saber se está aberto e bloqueá-lo | `inventario.md` |
| Estado do mundo | Dura | Saber se um objeto está alterado, a mudança, o valor e se está ativa, receber o aviso de partida nova e escrever o "mudou" e o exame | `estado-do-mundo.md` |

| Dependem dela | Tipo | O que usam | GDD |
| ---- | ---- | ---- | ---- |
| Viagem no tempo | Dura | Apanhar a fotografia, a confirmação do regresso e a frase sobre outra fotografia | `viagem-no-tempo.md` |
| Feedback de consequências | Dura | Bloquear e libertar os cliques | `feedback-de-consequencias.md` |
| Interface e menus | Dura | A janela de confirmação para a saída. O estilo das folhas vem do tema partilhado | `interface-e-menus.md` |
| Introdução | Dura | Os avisos de examinado, apanhado e mudado | `introducao.md` |
| Diálogo (Vertical Slice) | Dura | Começar uma conversa a partir de um clique | Por escrever |
| Caderno de pistas (Vertical Slice) | Dura | O aviso de examinado | Por escrever |
| Áudio (Full Vision) | Suave | Os avisos, para os efeitos de interação | Por escrever |

## Imagem e som

- Contorno de 1 px em #fff0a0 à volta do objeto, a pulsar devagar.
- Três cursores em pixel art: o normal, a lupa e a mão.
- Etiqueta de papel pequena por cima da Inês, sem caixa grande.
- A janela de confirmação é uma folha de papel com a paleta da interface, igual em todas as épocas.
- O MVP não tem som. Mais tarde, um efeito para examinar, apanhar e mudar.

## Sensação

- O contorno e o cursor respondem no mesmo instante em que o rato chega ao objeto.
- O clique age logo, sem a Inês andar nem esperar.
- A única pausa a sério é a confirmação, porque a mudança não se desfaz.

## Interface

- Confirmação de uma mudança: a frase diz o que a Inês vai fazer ("Tiro a jarra da ponta da mesa?"), com "Cancelar", já selecionada, e "Sim".
- Confirmação do regresso: "Voltar ao presente?", sem revelar o que há para mudar, com "Ficar aqui", já selecionada, e "Voltar", pela ordem do GDD da viagem.
- Confirmação da saída, pedida pela pausa: "Sair do jogo? O que fizeste não fica guardado.", com "Ficar", já selecionada, e "Sair".
- A opção selecionada leva um marcador além da cor.
- Não há HUD: fora disto, só o contorno, o cursor e a etiqueta.

## Referências cruzadas

| Este documento refere | Documento alvo | Elemento específico | Natureza |
| ---- | ---- | ---- | ---- |
| Posição da Inês e bloqueio do andar | `design/gdd/movimento.md` | Regras 4 e 9 | Contrato |
| Lugar e tamanho dos objetos e época | `design/gdd/divisoes-e-variantes-por-epoca.md` | Regras 4 e 5 | Dados |
| Apanhar e bloqueio do inventário | `design/gdd/inventario.md` | Regras 3 e 6 | Contrato |
| Versão do objeto e "mudou" | `design/gdd/estado-do-mundo.md` | Regras 4 e 7 | Regra de estado |
| Confirmação do regresso e outra fotografia | `design/gdd/viagem-no-tempo.md` | Regras 4 e 7 | Contrato |
| Contorno, cursor, etiqueta e folhas | `design/art/art-bible.md` | Secções 4 e 7 | Dados |

## Critérios de aceitação

1. Dado um objeto que não está no ficheiro de dados, quando o rato passa por cima e se clica nele, então não há contorno nem reação. Teste: automático.
2. Dado o alcance a 48 px, então um objeto a 48 px da Inês responde e a 49 px não, qualquer que seja a direção para onde ela olha. Teste: automático.
3. Dado dois objetos sobrepostos, então um clique atua só no que se desenha à frente. Teste: automático.
4. Dado o rato sobre um objeto ao alcance, então há contorno #fff0a0 a pulsar e o cursor é a lupa num objeto para examinar e a mão num objeto para apanhar. Num objeto que se muda, é a lupa antes do exame e a mão depois. Longe, não há contorno e o cursor é o normal. Teste: captura de ecrã em `production/qa/evidence/`, em 1962 e no presente.
5. Dado um objeto longe, então um clique esquerdo mostra "Tenho de chegar mais perto." e um clique direito, ou um clique no vazio, não faz nada. Teste: integração.
6. Dado a mudança 1 mudou, quando se examina a jarra no presente, então aparece a frase de dúvida. Em 1962, aparece a frase para depois da mudança. Com manteve, aparece a frase normal. Teste: integração.
7. Dado a fotografia da sala ao alcance, quando se clica, então é apanhada, sai da divisão e não volta depois de uma viagem. Se o inventário recusar, continua à vista. Teste: integração.
8. Dado a jarra examinada no presente e a mudança 1 por decidir, quando se chega a 1962, então o primeiro clique só a examina, o cursor passa a ser a mão e o segundo abre a confirmação. Com a mudança fixa ou não ativa, o cursor continua a ser a lupa e o clique só a examina. Teste: integração.
9. Dado a confirmação aberta, quando se confirma, mesmo com duplo clique, então "mudou" é escrito uma só vez e a jarra muda. Cancelar, com o rato ou com o Esc, não altera nada. Teste: automático.
10. Dado a janela a abrir, então a opção que não altera nada está selecionada ("Cancelar" numa mudança e "Ficar aqui" no regresso). O Enter é ignorado enquanto a janela abre e, logo depois disso, cancela. As setas mudam a seleção. Teste: integração.
11. Dado a confirmação de uma mudança ou do regresso aberta, quando se carrega nas setas, então a seleção muda e a Inês não anda. O inventário não abre e os cliques não chegam à casa. Ao fechar, os bloqueios da interação saem. O Esc fecha só a janela e não chega ao resto do jogo. Teste: integração.
12. Dado a viagem a pedir a confirmação do regresso e o bloqueio, então a janela fica aberta e devolve a resposta. Um segundo pedido é recusado. Teste: integração.
13. Dado uma partida nova com a confirmação aberta, então a janela fecha sem escrever, os bloqueios da interação saem e o que foi examinado é esquecido. Teste: automático.
14. Dado um bloqueio ou o inventário aberto, então não há contorno, o cursor é o normal e os cliques não fazem nada. Teste: integração.
15. Dado frases de 49 e de 200 caracteres, então o tempo mínimo é 3,45 s e 6 s, e um clique antes disso não fecha a etiqueta. Teste: automático.
16. Dado o tempo mínimo passado, então a etiqueta fecha com um clique ou quando a Inês anda mais de 48 px. Se o clique for num objeto ao alcance, a ação faz-se na mesma. A etiqueta acompanha a Inês e outra frase substitui-a logo. Teste: automático.
17. Dado um alcance de 0 ou de 999 no ficheiro de dados, então usa 32 ou 80 e fica um aviso registado. Teste: automático.
18. Dado um objeto examinado, um apanhado e um mudado, então cada ação dá um só aviso, mesmo sem ninguém à escuta. Teste: automático.
19. Dado a etiqueta por cima da Inês junto à borda de cima, então o texto lê-se todo dentro do ecrã. Teste: captura de ecrã em `production/qa/evidence/`.
20. Dado o ficheiro de dados do MVP e a planta da sala, então cada objeto tem, em cada época e versão em que responde, um sítio livre a 48 px ou menos. Teste: automático.
21. Dado que o estado do mundo recusa o "mudou", quando se confirma, então a janela fecha, a jarra fica como estava, os bloqueios saem e fica um erro registado. Teste: automático.
22. Dado um objeto sem frase numa época, quando é examinado, então não há etiqueta, fica um erro registado e o exame conta. Teste: automático.
23. Dado o contorno visível, quando o rato sai da janela do jogo ou a janela perde o foco, então o contorno desaparece. Teste: integração.
24. Dado um objeto ao alcance, quando o rato está num píxel transparente dentro da área do desenho, então o contorno aparece. Num píxel fora da área, não aparece. Teste: automático.
25. Dado uma etiqueta que ainda não chegou ao tempo mínimo, quando a janela de confirmação abre, então a etiqueta fecha. Teste: automático.
26. Dado a mudança 1 ativa e por decidir, quando a jarra é examinada em 1962, então o exame fica marcado no estado do mundo uma só vez. Quando é examinada no presente, ou com a mudança já fixa, o exame não é marcado. Teste: automático.
27. Dado o ficheiro de dados do MVP e a mudança 1 mudou, então no presente a jarra e a fotografia da Teresa e do Rui respondem ao rato e cada uma tem uma frase de dúvida. Teste: automático.

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Quanto tempo dura cada pulsação do contorno? | Este GDD | Antes de implementar |
| O alcance de 48 px parece natural? | Teste com jogadores | No teste do MVP |
| Percebe-se que é preciso examinar antes de mudar? | Teste com jogadores | No teste do MVP |
| Um objeto apanhado no passado desaparece só dessa época ou de todas? | Decidido neste GDD: de todas | Decidido a 2026-12-27 |
| Quem impede uma mudança sem a visita marcada? | Este GDD | No vertical slice |
| Que outros objetos se apanham nos capítulos seguintes? | Planeamento dos capítulos | No vertical slice |
| Clicar numa personagem precisa de uma ação nova? | GDD do diálogo | No vertical slice |
| A mão espera por uma pista ligada à mudança, para a mudança se deduzir em vez de se encontrar pelo cursor? | GDD do caderno de pistas | No vertical slice |
| Quem não usa o rato consegue jogar? | GDD das definições e acessibilidade | No vertical slice |
