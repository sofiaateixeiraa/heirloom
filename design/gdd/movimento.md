# Movimento

> **Estado**: Desenhado\
> **Criado**: 2026-12-27\
> **Atualizado**: 2026-12-28\
> **Pilares**: 2 (A casa conta a história)

## Resumo

O movimento deixa o jogador andar com a Inês pela casa com WASD ou as setas, com colisões iguais nas três épocas e a câmara fixa. É a forma de explorar a casa e chegar perto do que mudou. Sem ele, o jogo seria um cenário onde só se clicava.

Camada: Core. Prioridade: MVP. Depende de: divisões e variantes por época e, de forma suave, inventário.

## Visão geral

O movimento é o sistema que deixa o jogador andar com a Inês pela casa, com as teclas WASD ou as setas, sempre visto de cima e com a câmara fixa em cada divisão. Trata das colisões com as paredes e os móveis, da passagem pelas portas entre divisões e de colocar a Inês no sítio certo quando o jogo começa, quando ela passa uma porta ou quando viaja no tempo. Também a faz parar quando outro sistema o pede, por exemplo durante uma viagem ou com o inventário aberto. Para o jogador, é a forma de percorrer a casa ao seu ritmo, chegar perto das coisas e reparar no que mudou. Como as colisões são as mesmas nas três épocas, os caminhos são sempre conhecidos, e o que fica diferente salta à vista. Sem ele, a casa seria um cenário parado onde só se clicava. No MVP há uma divisão, a sala, e a porta que dá para fora dela está fechada.

## Desenho detalhado

### Regras principais

1. A Inês anda com WASD ou com as setas. O que conta é a posição das teclas, para funcionarem em qualquer disposição de teclado. O rato não a faz andar.
2. Anda em 8 direções, e na diagonal à mesma velocidade que a direito. Duas teclas opostas anulam-se nesse eixo. Arranca e para logo, sem aceleração nem corrida.
3. O desenho dela olha para 4 lados. Na diagonal olha para a esquerda ou para a direita, mas, se estiver a deslizar ao longo de um obstáculo, olha para onde se move de facto. Parada, fica a olhar para onde andou por último. Se anda a direito contra um obstáculo, vira-se para lá, mas não faz a animação de andar.
4. Só a área dos pés colide, e a posição da Inês é o centro dessa área. Se a Inês anda na diagonal contra uma parede ou um móvel, desliza ao longo do obstáculo. O corpo pode tapar um móvel ou ficar tapado por ele: o que está mais abaixo no ecrã desenha-se à frente.
5. As colisões vêm da planta da divisão e são iguais nas três épocas. Todos os caminhos têm pelo menos 1 tile de largura.
6. A Inês passa uma porta quando os pés tocam na porta e o jogador está a carregar na direção dela, ou seja, para a parede onde a porta está. O movimento pergunta às divisões se o destino existe. Se não existe, nada acontece.
7. Se o destino existe, ela para, o movimento pede a divisão na mesma época e, quando está pronta, coloca-a no ponto de chegada da porta, virada para dentro, ou seja, de costas para a porta por onde entra. Se o pedido for recusado, fica onde estava.
8. O movimento coloca a Inês num ponto quando as divisões o dão (início e partida nova) e quando a viagem o pede. No ponto de chegada fica virada para baixo. No regresso ao mesmo sítio mantém a direção que tinha. A quem pergunta, diz onde ela está e se um sítio está livre.
9. Quem precisa de a parar pede um bloqueio com o seu nome. Cada nome conta uma só vez, só quem o pediu o liberta, e a Inês só anda quando não há nenhum. O inventário aberto conta como um bloqueio.
10. Quando o último bloqueio sai, uma tecla que continue carregada volta a fazê-la andar logo.
11. A câmara não a segue: cada divisão cabe no ecrã.

### Estados e transições

| Estado | Passa para | Quando |
| ---- | ---- | ---- |
| Parada | A andar | Há uma direção carregada e nenhum bloqueio |
| A andar | Parada | Sem direção, ou contra um obstáculo |
| Parada ou A andar | Bloqueada | Alguém pede um bloqueio |
| Bloqueada | Parada | O último bloqueio sai |
| A andar | A mudar de divisão | Passa uma porta com destino |
| A mudar de divisão | Parada | A divisão está pronta ou o pedido é recusado, sem nenhum bloqueio |
| A mudar de divisão | Bloqueada | A divisão está pronta ou o pedido é recusado, com um bloqueio ativo |

### Interações com outros sistemas

| Sistema | O movimento recebe | O movimento dá |
| ---- | ---- | ---- |
| Divisões e variantes por época | Colisões, portas, pontos de chegada, se o destino existe e aviso de divisão pronta | Pergunta sobre o destino e pedido de carregamento |
| Viagem no tempo | Bloqueio, libertação e onde a colocar | Onde ela está e se o sítio está livre |
| Inventário | Aviso de aberto ou fechado | Nada |
| Interação | Pedido de bloqueio do andar e de libertação | Posição da Inês |
| Feedback de consequências | Pedido de bloqueio do andar e de libertação | Nada |
| Interface e menus | Bloqueio no diálogo, na pausa e nas confirmações | Nada |
| Introdução | Nada | Aviso de que começou a andar |

## Fórmulas

A única conta deste sistema é o deslocamento da Inês em cada passo da física:

`deslocamento = direcao × velocidade × passo`

| Variável | Tipo | Intervalo | Origem | Descrição |
| ---- | ---- | ---- | ---- | ---- |
| `direcao` | vetor | comprimento 0 ou 1 | calculado | As teclas carregadas. Na diagonal é reduzida para comprimento 1 |
| `velocidade` | decimal | 80 a 160 px/s | ficheiro de dados | Começa em 120 px/s |
| `passo` | decimal | 1/60 s | constante | Duração de um passo da física |

Resultado: 0 px parada e 2 px por passo a 120 px/s (1,3 a 80 e 2,7 a 160). Exemplo: 120 × 1/60 = 2 px, e 576 px de chão livre atravessam-se em 4,8 s. Contra um obstáculo, o deslocamento real é menor.

Os 120 px/s vêm do protótipo (240 px/s num ecrã com o dobro do tamanho) e ainda não foram afinados. Abaixo de 80, atravessar a casa várias vezes começa a cansar. Acima de 160, a divisão parece pequena. Os dois limites são uma estimativa por testar.

A área dos pés tem 16x8 px, para caber com folga nos caminhos de 32 px.

## Casos limite

- Se o jogador carrega em duas teclas opostas: a Inês não anda nesse eixo, mas anda no outro se houver uma tecla carregada.
- Se o jogador carrega em WASD e nas setas na mesma direção: conta uma vez e a velocidade não soma.
- Se a janela perde o foco com uma tecla carregada: a Inês para, e a tecla não fica presa.
- Se chega um bloqueio a meio de um passo: a Inês para logo.
- Se o mesmo sistema bloqueia duas vezes: basta libertar uma vez. Um pedido de libertação de quem não bloqueou é ignorado.
- Se começa uma partida nova: os bloqueios mantêm-se até quem os pediu os libertar, e ela é colocada no ponto de chegada de início.
- Se o destino da porta não existe ou o pedido é recusado: a Inês fica onde está, e só se volta a tentar depois de o jogador soltar a tecla ou de os pés deixarem a porta.
- Se a Inês chega a uma porta na diagonal: passa se uma das duas teclas for na direção da porta.
- Se um sistema pede um bloqueio ao receber o aviso de divisão pronta: a mudança acaba e ela fica bloqueada na divisão nova.
- Se a Inês chega a uma porta com a sala de uma partida nova ainda por carregar: o pedido é recusado e, quando a sala fica pronta, ela vai para o ponto de chegada de início e não para o da porta.
- Se pedem para colocar a Inês num sítio fora do chão ou em cima de um móvel: vai para o primeiro ponto de chegada livre da divisão e fica um erro registado.
- Se a velocidade no ficheiro de dados está fora de 80 a 160 px/s: usa o limite mais próximo e fica um aviso registado.

## Dependências

| Depende de | Tipo | O que o movimento precisa | GDD |
| ---- | ---- | ---- | ---- |
| Divisões e variantes por época | Dura | Colisões, portas, pontos de chegada, se o destino existe e aviso de divisão pronta | `divisoes-e-variantes-por-epoca.md` |
| Inventário | Suave | O aviso de aberto ou fechado. Sem ele, ela anda na mesma | `inventario.md` |

| Dependem dele | Tipo | O que usam | GDD |
| ---- | ---- | ---- | ---- |
| Viagem no tempo | Dura | Bloquear o andar, saber onde ela está, se um sítio está livre e colocá-la num ponto | `viagem-no-tempo.md` |
| Interação | Dura | Posição da Inês e bloqueio do andar | `interacao.md` |
| Feedback de consequências | Dura | Bloquear e libertar o andar | `feedback-de-consequencias.md` |
| Interface e menus | Dura | O bloqueio no diálogo, na pausa e nas confirmações | `interface-e-menus.md` |
| Introdução | Dura | O aviso de que começou a andar | `introducao.md` |

## Imagem e som

- A Inês usa frames de 32x32, com as cores originais em todas as épocas, parada e a andar, nas 4 direções. A silhueta segue o guia de arte (secção 3).
- A animação de andar para quando ela para.
- O MVP não tem som. Mais tarde, passos.

## Sensação

- Direto e calmo: começa a andar e para no passo seguinte à tecla, sem inércia nem deslize.
- Não há corrida: o ritmo é o de quem explora.

## Referências cruzadas

| Este documento refere | Documento alvo | Elemento específico | Natureza |
| ---- | ---- | ---- | ---- |
| Colisões, portas, pontos de chegada e carregamento | `design/gdd/divisoes-e-variantes-por-epoca.md` | Regras 2, 3, 8 e 12 | Contrato |
| Bloqueio e posição na viagem | `design/gdd/viagem-no-tempo.md` | Regras 5, 6 e 10 | Contrato |
| Inventário aberto | `design/gdd/inventario.md` | Regras 6 e 7 | Contrato |
| Bloqueio no diálogo, pausa e confirmações | `design/gdd/interface-e-menus.md` | Pedido de bloqueio | Contrato |
| Posição | `design/gdd/interacao.md` | Alcance dos objetos | Dados |
| Silhueta e resolução | `design/art/art-bible.md` | Secções 3 e 8 | Dados |

## Critérios de aceitação

1. Dado a Inês na sala, quando se carrega em cada tecla de WASD e nas setas, então ela anda nessa direção, e um clique do rato não a move. Num teclado AZERTY, a tecla na posição do W (com a letra Z) também a faz subir. Teste: integração.
2. Dado a velocidade a 120 px/s e chão livre, quando a Inês anda 1 s simulado a direito ou na diagonal, então percorre 120 px, com 2 px de margem. Teste: automático.
3. Dado a Inês parada, quando se carrega numa tecla de direção e depois se solta, então ela anda 2 px logo no primeiro passo e 0 px no passo a seguir a soltar. Teste: automático.
4. Dado A e D carregadas com W, então a Inês só sobe. Dado D e a seta direita, então anda à velocidade normal. Teste: automático.
5. Dado a Inês a andar na diagonal, então olha para a esquerda ou para a direita, com a animação de andar, e mantém essa direção quando para, já sem a animação. Se anda a direito contra uma parede, vira-se para ela sem a animação de andar. Se anda na diagonal contra uma parede lateral, olha para cima ou para baixo, conforme o lado para onde desliza. Teste: automático.
6. Dado uma parede, quando a Inês anda na diagonal contra ela, então desliza ao longo dela e não a atravessa. Um corredor de teste de 32 px deixa-a passar. Teste: automático.
7. Dado um móvel, quando a Inês passa por trás e pela frente dele, então fica tapada atrás e tapa-o à frente. Teste: captura de ecrã em `production/qa/evidence/`.
8. Dado a sala do MVP, quando a Inês anda contra a porta, então fica onde está, sem erro, e o destino é perguntado uma só vez enquanto a tecla continuar carregada. Se o jogador soltar a tecla e voltar a carregar, é perguntado outra vez. Teste: integração.
9. Dado o início, uma partida nova ou a chegada de uma viagem, então a Inês está no ponto de chegada, virada para baixo. Dado um regresso ao mesmo sítio, mantém a direção. Teste: integração.
10. Dado um pedido para colocar a Inês em cima de um móvel, então vai para um ponto de chegada livre e fica um erro registado. Teste: automático.
11. Dado um sítio livre e um ocupado, quando a viagem pergunta, então a resposta é sim para o livre e não para o ocupado, e a posição devolvida é o centro da área dos pés da Inês. Teste: automático.
12. Dado dois bloqueios de nomes diferentes, então a Inês só anda depois de saírem os dois. Dado dois pedidos do mesmo nome, basta uma libertação, e a libertação de quem não bloqueou é ignorada. Teste: automático.
13. Dado o inventário aberto ou uma viagem a decorrer, quando se carrega em WASD ou nas setas, então a Inês não se mexe. Teste: integração.
14. Dado uma tecla mantida durante um bloqueio, quando o bloqueio sai, então a Inês anda no passo seguinte. Teste: automático.
15. Dado uma tecla carregada, quando a janela perde o foco e volta a ganhá-lo já com a tecla solta, então a Inês está parada. Teste: integração.
16. Dado uma velocidade de 0 ou de 999 no ficheiro de dados, então usa 80 ou 160 e fica um aviso registado. Teste: automático.
17. Dado um bloqueio ativo, quando começa uma partida nova, então o bloqueio mantém-se e a Inês está no ponto de chegada de início. Teste: automático.
18. Dado a Inês parada, quando começa a andar, então há um só aviso de que começou. Teste: automático.
19. Vertical Slice. Dado duas divisões ligadas, quando a Inês passa a porta a direito ou na diagonal em 1962, então aparece no ponto de chegada da porta, de costas para ela, em 1962, sem voltar logo para trás. Teste: integração.
20. Vertical Slice. Dado um sistema que pede um bloqueio ao receber o aviso de divisão pronta, quando a Inês passa uma porta, então a mudança acaba e a Inês fica parada na divisão nova. Teste: automático.
21. Vertical Slice. Dado um pedido de divisão recusado, quando a Inês passa a porta, então fica onde estava, pode voltar a andar e o pedido só se repete depois de o jogador soltar a tecla ou de os pés deixarem a porta. Teste: automático.
22. Vertical Slice. Dado uma partida nova com a sala ainda por carregar, quando a Inês chega a uma porta, então o pedido é recusado e, quando a sala fica pronta, ela está no ponto de chegada de início, virada para baixo. Teste: automático.

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Os 120 px/s parecem bem a quem joga? | Teste com jogadores | Na primeira versão jogável |
| O movimento na diagonal treme no ecrã? | Implementação | No MVP |
| Passar uma porta a andar contra ela percebe-se sem explicação? | Teste com jogadores | No vertical slice |
| As personagens do passado bloqueiam o caminho? | GDD do diálogo | No vertical slice |
