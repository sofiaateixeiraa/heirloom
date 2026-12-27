# Viagem no tempo

> **Estado**: Desenhado\
> **Criado**: 2026-12-27\
> **Atualizado**: 2026-12-27\
> **Pilares**: 1 (Cada mudança deixa marca) e 3 (Curiosidade que vira culpa)

## Resumo

A viagem no tempo leva a Inês, através das fotografias que a avó lhe deixou, a uma divisão da casa em 1962 ou 1994, e trá-la de volta com a mesma fotografia. Existe para que o jogador possa mudar um detalhe do passado e ver o presente diferente, que é o que o jogo tem de melhor.

Camada: Feature. Prioridade: MVP. Depende de: estado do mundo, divisões e variantes por época, inventário, movimento e interação.

## Visão geral

A viagem no tempo é o sistema que leva a Inês, através de uma fotografia, para uma divisão da casa noutra época, e que a traz de volta ao presente. O jogador escolhe quando entrar numa fotografia: o ecrã desvanece pela cor do papel, o ano aparece escrito à mão e a mesma divisão está ali, com outras cores e outros objetos. A sensação que se procura é a de suspensão, de entrar na fotografia, e no regresso a de estranheza, a olhar para a sala à procura do que ficou diferente. Por dentro, o sistema muda a época no estado do mundo, marca a visita à divisão do passado e chama o regresso ao presente, que é quando uma mudança por fazer se fixa como "manteve". Não desenha as divisões nem decide o que muda nelas. Sem ele não há forma de chegar ao passado, e a hipótese que o MVP testa (mudar um detalhe e ver o presente transformado) não existe. No MVP há uma fotografia, uma viagem entre o presente e a sala de 1962, e o caminho de volta.

## Desenho detalhado

### Regras principais

1. Cada fotografia de viagem leva a um destino: uma divisão, uma época (1962 ou 1994), um ponto de chegada e a mudança que se pode fazer lá. Estes dados ficam num ficheiro de dados. No MVP há uma só fotografia, a da sala em 1962, com a mudança 1.
2. Só levam ao passado as fotografias da caixa que a Amélia deixou com o nome da neta. No presente, a Inês apanha a fotografia e ela fica no inventário. Não se gasta nem se pode deitar fora.
3. A viagem começa quando a Inês usa no inventário uma fotografia, estando no presente. Funciona em qualquer divisão e leva-a ao destino dessa fotografia.
4. As viagens passam sempre pelo presente. No passado, só a fotografia que a levou a traz de volta. Outra fotografia não faz nada, e a Inês diz uma frase curta.
5. A ida segue esta ordem: os comandos e o inventário ficam bloqueados, o ecrã desvanece para a cor do papel, a época muda, a visita à divisão do passado fica marcada, o marco "primeira viagem" é escrito, a divisão carrega, o ecrã volta a ver-se, o aviso de chegada é emitido, os comandos regressam e o inventário é libertado. O aviso de partida é emitido quando a viagem começa, antes do fade. Ao chegar, o feedback de consequências mostra o ano, sem bloquear os comandos. Se a chegada for numa divisão que não é a da mudança do destino, a visita só se marca quando a Inês entra por uma porta na divisão dessa mudança.
6. O regresso segue a mesma ordem, com o regresso ao presente do estado do mundo (que fixa o "manteve") e o marco "primeiro regresso". A Inês aparece na mesma divisão e no mesmo sítio onde estava no passado, porque a planta não muda.
7. Se a mudança desse destino estiver ativa e ainda por decidir, o regresso pede confirmação antes. A frase não revela o que há para mudar. Enquanto a confirmação está aberta, o inventário fica bloqueado. Cancelar deixa a Inês no passado sem alterar nada.
8. A Inês pode voltar ao mesmo destino as vezes que quiser. Encontra o que lá deixou.
9. A viagem não começa durante outra viagem, um diálogo, o menu de pausa ou uma janela de confirmação.

### Estados e transições

| Estado | Passa para | Quando |
| ---- | ---- | ---- |
| No presente | A ir | Usa uma fotografia |
| A ir | No passado | A divisão carregou e o fade acabou |
| No passado | A confirmar | Usa a fotografia com a mudança ativa e por decidir |
| No passado | A voltar | Usa a fotografia com a mudança já fixa ou não ativa |
| A confirmar | A voltar ou No passado | Confirma ou cancela |
| A voltar | No presente | A divisão carregou e o fade acabou |

### Interações com outros sistemas

| Sistema | A viagem recebe | A viagem dá |
| ---- | ---- | ---- |
| Estado do mundo | Época, marcos, valor da mudança do destino e se ela está ativa | Época, visita, marcos e o pedido de regresso |
| Divisões e variantes por época | Aviso de divisão pronta e ponto de chegada | Divisão e época a carregar |
| Inventário | A fotografia usada | Pedido de bloqueio e de libertação |
| Interação | Resposta à confirmação | Pedido de confirmação e de frase, e bloqueio de comandos |
| Movimento | Onde a Inês está e se um sítio está livre | Pedido de bloqueio do andar e onde a colocar |
| Feedback de consequências | Nada | Avisos de partida e de chegada, com época e divisão |
| Interface e menus | Nada | Avisos de partida e de chegada |
| Introdução e áudio | Nada | Avisos de partida e de chegada |

## Fórmulas

A única conta deste sistema é o tempo sem comandos em cada viagem:

`tempo_bloqueado = fade_saida + tempo_carregamento + fade_entrada`

| Variável | Tipo | Intervalo | Origem | Descrição |
| ---- | ---- | ---- | ---- | ---- |
| `fade_saida` | decimal | 0,2 a 1,0 s | ficheiro de dados | Desvanecer até à cor do papel. Começa em 0,4 s |
| `fade_entrada` | decimal | 0,2 a 1,0 s | ficheiro de dados | Voltar a ver a divisão. Começa em 0,4 s |
| `tempo_carregamento` | decimal | 0 s ou mais | calculado | Tempo até a divisão estar pronta |

Resultado: cerca de 0,9 s em condições normais. Exemplo: 0,4 + 0,1 + 0,4 = 0,9 s.

Os 0,4 s vêm do guia de arte e do protótipo, que os usa em cada metade, e ainda não foram afinados. Abaixo de 0,2 s o ecrã passa de repente a uma cor clara, como um flash. Acima de 1,0 s, ir e voltar várias vezes começa a cansar, o que é uma estimativa por testar. O carregamento não tem limite: o ecrã fica na cor do papel até a divisão estar pronta.

A duração do ano que aparece ao chegar fica no GDD do feedback de consequências.

## Casos limite

- Se a Inês usa a fotografia durante uma viagem: é ignorado.
- Se o jogador pausa, clica ou tenta andar durante o fade: só volta a contar quando a viagem acaba.
- Se usa outra fotografia no passado: nada muda e a Inês diz uma frase curta.
- Se faz a mudança e regressa logo a seguir: não há confirmação e a mudança fica como "mudou".
- Se o destino tem uma mudança que não está ativa: não há confirmação, porque nunca se poderia decidir.
- Se falta o destino ou a divisão nos dados: a viagem não começa, nada é escrito no estado do mundo e fica um erro registado.
- Se o sítio onde a Inês estava está ocupado na época de chegada: aparece no ponto de chegada do destino.
- Se vai e volta muitas vezes: é permitido e não dá vantagem nenhuma.
- Se um fade no ficheiro de dados está fora de 0,2 a 1,0 s: usa-se o limite mais próximo e fica um aviso registado.
- Se o jogo fecha a meio: no MVP não há gravação. Quando houver, só se grava fora de uma viagem.

## Dependências

| Depende de | Tipo | O que a viagem precisa | GDD |
| ---- | ---- | ---- | ---- |
| Estado do mundo | Dura | Guardar época, visitas e marcos, ler o valor da mudança, saber se está ativa e fazer o regresso ao presente | `estado-do-mundo.md` |
| Divisões e variantes por época | Dura | Carregar uma divisão numa época, avisar quando está pronta e dar o ponto de chegada | `divisoes-e-variantes-por-epoca.md` |
| Inventário | Dura | Guardar a fotografia, avisar quando é usada e aceitar o bloqueio | `inventario.md` |
| Interação | Dura | Apanhar a fotografia, mostrar a confirmação e a frase da Inês, e bloquear os cliques | `interacao.md` |
| Movimento | Dura | Bloquear o andar, dizer onde a Inês está e se um sítio está livre, e colocá-la num ponto | `movimento.md` |

| Dependem dela | Tipo | O que usam | GDD |
| ---- | ---- | ---- | ---- |
| Feedback de consequências | Dura | Os avisos de partida e de chegada | `feedback-de-consequencias.md` |
| Interface e menus | Dura | Os avisos de partida e de chegada, para não abrir a pausa durante uma viagem | `interface-e-menus.md` |
| Introdução | Dura | Os avisos de partida e de chegada | `introducao.md` |
| Áudio (Full Vision) | Suave | Os avisos de partida e de chegada | Por escrever |

Os GDD por escrever têm de dar à viagem o que está na primeira tabela e listar a viagem quando dependerem dela.

## Imagem e som

- O fade passa pela cor do papel das fotografias e nunca por preto, para parecer que se entra na fotografia (guia de arte, secção 2).
- A fotografia é um retângulo de moldura clara, a única forma assim na casa. A de 1962 tem a borda recortada, e tem o contorno amarelo quando está ao alcance.
- A viagem não tem animação da protagonista nem outros efeitos. O flash e a pausa são do feedback de consequências.
- O MVP não tem som. Mais tarde: um som de papel na partida e a passagem do tema de uma época para o da outra.

## Sensação

- Calma e suspensão, como virar uma fotografia. Nunca um corte nem um ecrã de carregamento.
- O fade começa até 100 ms depois do clique.
- A entrada e a saída são suaves, sem saltos nem ressaltos.
- Os comandos voltam assim que a divisão se vê por completo.

## Interface

- A viagem começa no inventário, sem botão próprio nem elementos fixos no ecrã.
- A confirmação do regresso é uma folha de papel com a pergunta "Voltar ao presente?" e as opções "Ficar aqui", já selecionada, e "Voltar". Funciona com o rato e com as setas e o Enter.
- A frase ao usar a fotografia errada é "Esta agora não me leva a lado nenhum.", na etiqueta por cima da Inês.

## Referências cruzadas

| Este documento refere | GDD alvo | Elemento específico | Natureza |
| ---- | ---- | ---- | ---- |
| Época, visitas, marcos e regresso ao presente | `design/gdd/estado-do-mundo.md` | Regras 2, 4 e 5 | Regra de estado |
| Carregar a divisão e ponto de chegada | `design/gdd/divisoes-e-variantes-por-epoca.md` | Aviso de divisão pronta | Dados |
| Apanhar e usar a fotografia | `design/gdd/inventario.md` | Aviso de fotografia usada | Contrato |
| Bloqueio do andar e posição da Inês | `design/gdd/movimento.md` | Bloquear, ler e definir a posição, e saber se um sítio está livre | Contrato |
| Janela de confirmação e bloqueio de cliques | `design/gdd/interacao.md` | Resposta à confirmação | Contrato |
| Ano, pausa e flash à chegada | `design/gdd/feedback-de-consequencias.md` | Avisos de partida e de chegada | Contrato |

## Critérios de aceitação

1. Dado o ficheiro de dados do MVP, quando o jogo o carrega, então a fotografia tem divisão (sala), época (1962), ponto de chegada e mudança 1. Teste: automático.
2. Dado a fotografia na sala do presente, quando a Inês a apanha, vai a 1962 e volta, então continua no inventário. Teste: integração.
3. Dado a Inês no presente com a fotografia, quando a usa, então a época é 1962, a visita está marcada, o marco "primeira viagem" está atingido e ela aparece no ponto de chegada. Teste: integração.
4. Dado a Inês em 1962, quando usa outra fotografia (de teste), então a época continua 1962 e ela diz uma frase. Teste: integração.
5. Dado a mudança 1 por decidir, quando usa a fotografia em 1962, então aparece a confirmação e a época continua 1962. Teste: automático.
6. Dado a confirmação aberta, quando cancela, então o estado não muda. Quando confirma, então a época é presente, a mudança é "manteve" e o marco "primeiro regresso" está atingido. Teste: automático.
7. Dado a mudança 1 já fixa, ou um destino com uma mudança não ativa, quando usa a fotografia no passado, então volta sem confirmação. Teste: automático.
8. Dado a Inês num ponto livre da sala de 1962, quando regressa, então aparece no mesmo ponto da sala do presente. Se o ponto estiver ocupado, aparece no ponto de chegada. Teste: integração.
9. Dado a mudança 1 "mudou", quando a Inês volta à sala de 1962, então a jarra aparece tirada da ponta da mesa. Teste: integração.
10. Dado uma viagem a decorrer, o menu de pausa ou uma confirmação aberta, quando a fotografia é usada, então não começa outra viagem. Teste: automático.
11. Dado o fade a decorrer, quando se carrega em WASD, Esc ou no rato, então a Inês não se mexe e nada abre, nem o inventário com I ou Tab. No fim, os comandos voltam. Teste: integração.
12. Dado um destino sem divisão nos dados, quando a fotografia é usada, então a viagem não começa, o estado não muda e fica um erro registado. Teste: automático.
13. Dado um ouvinte registado, quando há uma ida ou um regresso, então recebe um aviso de partida e um de chegada, com a época e a divisão. O de chegada sai com o ecrã já visível e antes de os comandos regressarem. Teste: automático.
14. Dado os dois fades a 0,4 s e um carregamento de 0,1 s, quando se viaja, então os comandos ficam bloqueados 0,9 s, com margem de 0,05 s. Teste: automático.
15. Dado um fade de 0 ou de 5 s no ficheiro de dados, quando o jogo o carrega, então usa 0,2 ou 1,0 s e regista um aviso. Teste: automático.
16. Dado uma viagem, quando o ecrã está coberto, então mostra a cor do papel e não preto. Teste: captura de ecrã em `production/qa/evidence/`.

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| No capítulo 1, a Inês pode voltar antes de acender o candeeiro? | GDD da introdução | No vertical slice |
| Em que divisão fica a caixa com as fotografias? | Decidido no GDD das divisões: na sala | Decidido a 2026-12-27 |
| No passado, o inventário mostra o que ela apanhou no presente? | Decidido no GDD do inventário: mostra tudo | Decidido a 2026-12-27 |
| Os jogadores percebem sozinhos que se volta com a mesma fotografia? | Teste com jogadores | No teste do MVP |
| Os fades de 0,4 s estão bem? | Teste com jogadores | No teste do MVP |
| Como funciona a última fotografia, a da escolha final? | GDD dos finais | No Alpha |
