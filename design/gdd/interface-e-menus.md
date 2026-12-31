# Interface e menus

> **Estado**: Desenhado\
> **Criado**: 2026-12-27\
> **Atualizado**: 2026-12-30\
> **Pilares**: 4 (Pequeno e completo)

## Resumo

A interface define o estilo comum das folhas de papel e o menu de pausa. A pausa mostra o ano, deixa continuar ou sair e é feita depois do teste do MVP. Sem este sistema, cada ecrã teria o seu aspeto e a sua forma de escolher, e não haveria maneira de parar o jogo.

Camada: Presentation. Prioridade: MVP. Depende de: interação, inventário, movimento, viagem no tempo, estado do mundo, feedback de consequências.

## Visão geral

A interface e os menus são o sistema que dá a mesma cara a tudo o que abre por cima da casa: folhas de papel, a mesma letra, a mesma forma de mostrar o que está selecionado, com o rato ou com o teclado. O jogador quase não vê a interface enquanto anda, porque não há nada fixo no ecrã. Quando precisa de parar, carrega em Esc e abre a pausa, que mostra o ano em que a Inês está e deixa continuar ou sair do jogo. A sensação que se procura é a de pousar um papel sobre a mesa: a casa continua lá por baixo e volta-se a ela sem esforço. Por dentro, o sistema define o estilo comum que os outros ecrãs usam e, enquanto a pausa está aberta, bloqueia o andar, a interação e o inventário. No MVP há só esse estilo. A pausa é feita logo a seguir ao teste com jogadores e, até lá, o jogo fecha-se pela janela. O menu principal, a caixa de diálogo e o ecrã das percentagens chegam depois, e cada ecrã que tem um sistema próprio, como o inventário ou o caderno, continua a ser desse sistema.

## Desenho detalhado

### Regras principais

Estilo comum das folhas:

1. Tudo o que abre por cima da casa é uma folha de papel com a paleta da interface, igual em todas as épocas, desenhada por cima do flash. Abre e fecha em 0,15 a 0,2 s, sem saltos. A duração vem do ficheiro de dados. Se estiver fora do intervalo, usa-se o limite mais próximo e fica um aviso registado. O estilo (paleta, letra, marcador e duração) fica num tema partilhado, um recurso de dados que a interface define e os outros sistemas leem. Ler o tema não cria uma dependência da interface.
2. O texto usa uma só letra em pixel art, a Pixel Operator a 16 px, com os títulos a negrito. As maiúsculas têm 9 px de altura na resolução base.
3. Numa folha com opções há sempre uma só seleção, com um marcador ao lado além da cor. As setas e o rato movem o mesmo marcador, e o Enter ou o clique confirmam. Ao abrir, fica selecionada a opção que não altera nada. Enquanto a folha abre, os cliques e o Enter nas opções são ignorados, e o segundo clique de um duplo clique nunca confirma uma opção.
4. Enquanto uma folha está aberta, as teclas e os cliques que ela usa não chegam à casa.

Menu de pausa, feito depois do teste do MVP:

5. O Esc abre a pausa quando nenhum outro sistema o usa. Com o inventário ou uma confirmação abertos, fecha só essa folha, e durante uma viagem ou um reinício não faz nada. A pausa pode abrir com uma frase no ecrã e durante a cena parada, o flash ou o ano.
6. Com a pausa aberta, o tempo do jogo para, incluindo o das frases e o do feedback. Deixa de correr quando a folha começa a abrir e só volta a correr quando ela acaba de fechar.
7. A pausa pede o bloqueio do andar, da interação e do inventário, com o seu nome, e liberta-os ao fechar. Conta como aberta até a folha acabar de fechar.
8. A folha mostra o ano da época em que a Inês está e duas opções, "Continuar", já selecionada, e "Sair". "Continuar" ou o Esc fecham-na. A folha fica por cima da etiqueta da frase e do ano, e nenhum clique feito com a pausa aberta fecha a etiqueta.
9. "Sair" pede à interação a janela de confirmação, com a frase "Sair do jogo? O que fizeste não fica guardado." e as opções "Ficar", já selecionada, e "Sair". "Ficar" ou o Esc voltam à pausa. "Sair" fecha o jogo.
10. Mudar de janela não abre a pausa.

### Estados e transições

| Estado | Passa para | Quando |
| ---- | ---- | ---- |
| Fechada | Aberta | O jogador carrega em Esc, sem viagem nem reinício a decorrer e sem inventário ou confirmação abertos |
| Aberta | Fechada | Esc ou "Continuar" |
| Aberta | A confirmar a saída | "Sair" |
| A confirmar a saída | Aberta | "Ficar" ou Esc |
| A confirmar a saída | Jogo fechado | "Sair" |

### Interações com outros sistemas

| Sistema | A interface recebe | A interface dá |
| ---- | ---- | ---- |
| Movimento | Nada | Pedido de bloqueio e de libertação |
| Interação | Resposta à confirmação | Pedido de bloqueio, de libertação e de confirmação |
| Inventário | Aviso de aberto ou fechado | Pedido de bloqueio e de libertação |
| Viagem no tempo | Avisos de partida, de chegada e de reinício concluído | Nada. É o bloqueio do inventário que impede viajar com a pausa aberta |
| Feedback de consequências | O ano de cada época | Nada, os tempos param com o jogo |
| Estado do mundo | Época atual e aviso de partida nova | Pedido de partida nova (vertical slice) |
| Introdução | Nada | O estilo das folhas |
| Diálogo, caderno e estatísticas (provisório) | Nada | O estilo das folhas |

## Casos limite

- Se o jogador carrega em Esc durante uma viagem: é ignorado e a pausa não abre no fim.
- Se o jogador carrega em Esc com o inventário aberto ou a fechar: a pausa não abre.
- Se chega uma partida nova com a pausa ou a confirmação de saída abertas: fecham sem escolha, os bloqueios da pausa saem e o jogo deixa de estar parado. Tal como a viagem, a interface ignora a resposta "cancelado" que a interação dá ao fechar a confirmação, e a pausa não volta a abrir.
- Se começa uma partida nova durante uma viagem: não há aviso de chegada, e o Esc só volta a abrir a pausa depois do aviso de reinício concluído da viagem.
- Se o jogador carrega várias vezes em Esc enquanto a folha abre: o segundo Esc fecha-a e, enquanto ela fecha, os seguintes são ignorados.
- Se o jogador faz duplo clique em "Sair" ou carrega duas vezes no Enter: o jogo não fecha. O segundo clique não conta. Um segundo Enter é ignorado enquanto a confirmação abre e, depois disso, escolhe "Ficar".
- Se o jogador carrega em I ou Tab com a pausa aberta: é ignorado.
- Se uma tecla de andar continua carregada quando a pausa fecha: a Inês anda logo, como na regra 10 do movimento.
- Se o jogador clica fora da folha: nada acontece e a folha continua aberta.
- Se falta o ano da época nos dados: a pausa abre sem o ano e fica um erro registado.
- Se a janela do jogo é fechada no X: o jogo fecha sem pedir confirmação.

## Dependências

| Depende de | Tipo | O que a interface precisa | GDD |
| ---- | ---- | ---- | ---- |
| Movimento | Dura | Bloquear e libertar o andar | `movimento.md` |
| Interação | Dura | Bloquear, libertar e a janela de confirmação | `interacao.md` |
| Inventário | Dura | Saber se está aberto e bloqueá-lo | `inventario.md` |
| Viagem no tempo | Dura | Saber se há uma viagem ou um reinício a decorrer | `viagem-no-tempo.md` |
| Estado do mundo | Dura | A época atual e o aviso de partida nova | `estado-do-mundo.md` |
| Feedback de consequências | Suave | O ano de cada época | `feedback-de-consequencias.md` |
| Definições, diálogo, caderno, finais, gravação e estatísticas (provisório) | Suave | Ecrãs e opções que chegam depois | Por escrever |

| Dependem dela | Tipo | O que usam | GDD |
| ---- | ---- | ---- | ---- |
| Introdução | Suave | O estilo das folhas | `introducao.md` |

## Imagem e som

- Folha de papel com a paleta da interface e a letra em pixel art (guia de arte, secções 4 e 7).
- O ano na pausa aparece escrito à mão, como ao chegar a uma época.
- A casa continua visível à volta da folha.
- O marcador da seleção é um ícone ao lado, não só uma cor.
- O MVP não tem som. Mais tarde, um som de papel ao abrir e ao fechar.

## Sensação

- Calma: a folha desliza em 0,15 a 0,2 s, sem ressaltos. A duração fica no ficheiro de dados, com 0,15 s como valor de partida.
- A folha começa a abrir até 100 ms depois de o jogador carregar na tecla.

## Interface

- Pausa: o ano em cima, "Continuar" e "Sair" por baixo. Funciona com o rato, com as setas, o Enter e o Esc.
- Não há HUD nem botão de pausa no ecrã.
- O desenho está no Figma.

## Referências cruzadas

| Este documento refere | Documento alvo | Elemento específico | Natureza |
| ---- | ---- | ---- | ---- |
| Bloqueio do andar | `design/gdd/movimento.md` | Regras 9 e 10 | Contrato |
| Janela de confirmação e bloqueio | `design/gdd/interacao.md` | Regras 10 e 11 | Contrato |
| Bloqueio e aviso de aberto | `design/gdd/inventario.md` | Regra 6 | Contrato |
| Viagem ou reinício a decorrer | `design/gdd/viagem-no-tempo.md` | Regras 5, 6 e 10 | Contrato |
| Tempos parados na pausa | `design/gdd/feedback-de-consequencias.md` | Casos limite | Contrato |
| Época atual e partida nova | `design/gdd/estado-do-mundo.md` | Época atual e aviso de reinício | Contrato |
| Ano de cada época | `design/gdd/feedback-de-consequencias.md` | Regra 2 | Dados |
| Folhas, letra e marcador | `design/art/art-bible.md` | Secções 4 e 7 | Dados |

## Critérios de aceitação

No teste do MVP só se confirmam o critério 2 e, no 17, o fecho da janela sem a pausa. A paleta e a letra dos critérios 1 e 3 veem-se no inventário e na janela de confirmação. Os restantes, e as partes dos critérios dos outros GDD que falam da pausa, confirmam-se quando ela for feita.

1. Dado o jogo em 1962 e no presente, quando se abre a pausa, então a folha usa a mesma paleta nas duas épocas. Se for aberta durante o flash, no presente, fica por cima dele. Teste: captura de ecrã em `production/qa/evidence/`.
2. Dado a duração no ficheiro de dados, quando a folha abre e fecha, então dura o valor definido. Um valor de 0 ou 1 s passa a 0,15 ou 0,2 s e fica um aviso registado. Teste: automático.
3. Dado a janela a 1280x720, quando a pausa abre, então o ano aparece escrito à mão, as opções usam a letra do jogo e as maiúsculas têm 18 px de altura. Teste: captura de ecrã em `production/qa/evidence/`.
4. Dado a pausa aberta, quando o rato passa em "Sair" e depois se carrega numa seta, então há sempre um só marcador e é o último movimento que decide onde está. Teste: integração, com captura de ecrã em `production/qa/evidence/`.
5. Dado nenhuma folha aberta, quando se carrega em Esc, então a pausa abre com "Continuar" selecionado, mesmo com uma frase no ecrã. Teste: integração.
6. Dado o inventário aberto, uma confirmação aberta, uma viagem a decorrer ou uma partida nova antes do aviso de reinício concluído, quando se carrega em Esc, então a pausa não abre, nem depois. Teste: integração.
7. Dado a pausa aberta 1 s depois de a cena parar, quando se fecha ao fim de 10 s, então o flash vem 1 s depois de a folha acabar de fechar, com margem de 0,1 s. Teste: integração.
8. Dado uma frase ou o ano no ecrã, quando a pausa fica aberta 10 s, então o tempo que lhes faltava é o mesmo ao fechar, com margem de 0,1 s. Teste: integração.
9. Dado a pausa aberta, quando se carrega em WASD, I ou Tab, ou se clica fora da folha, então a Inês não se mexe, o inventário não abre e nenhum objeto reage. Teste: integração.
10. Dado a pausa aberta, quando se fecha com "Continuar" ou Esc, então os três bloqueios da pausa saem depois de a folha fechar e uma tecla de andar mantida faz a Inês andar logo. Teste: integração.
11. Dado a Inês em 1962 ou no presente, quando se abre a pausa, então aparece o ano dessa época. Sem o ano nos dados, a pausa abre sem ele e fica um erro registado. Teste: automático.
12. Dado a pausa aberta, quando se escolhe "Sair", então aparece a confirmação com "Ficar" selecionado. "Ficar" ou Esc voltam à pausa, que continua aberta. Teste: integração.
13. Dado a confirmação de saída, quando se escolhe "Sair", então o jogo fecha. Um duplo clique no "Sair" da pausa, ou Enter duas vezes, não o fecha. Teste: integração.
14. Dado a pausa ou a confirmação de saída abertas, quando começa uma partida nova, então fecham, os bloqueios saem, o tempo volta a correr e a pausa não volta a abrir com a resposta da interação. Teste: automático.
15. Dado o jogo a correr, quando se muda para outra janela, então a pausa não abre. Teste: manual.
16. Dado nenhuma folha aberta, quando se carrega em Esc, então a folha começa a abrir em 100 ms ou menos. Teste: automático.
17. Dado o jogo a correr, com ou sem a pausa aberta, quando se fecha a janela no X, então o jogo fecha sem pedir confirmação. Teste: manual.

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Como é que o jogador fica a saber do Esc? | Decidido no GDD da introdução: na folha de andar, no início | Decidido a 2026-12-27 |
| Como é o desenho da pausa e do estilo das folhas? | Decidido no Figma, com as regras no guia de arte, secção 7 | Decidido a 2026-12-29 |
| Que opções tem o menu principal? | Este GDD | No vertical slice |
| A pausa precisa de "Recomeçar" para os testes? No teste do MVP recomeça-se fechando e abrindo o jogo | Este GDD | Quando a pausa for feita |
