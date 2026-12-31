# Introdução

> **Estado**: Desenhado\
> **Criado**: 2026-12-27\
> **Atualizado**: 2026-12-30\
> **Pilares**: 1 (Cada mudança deixa marca) e 2 (A casa conta a história)

## Resumo

A introdução ensina a mexer na casa e a viajar no tempo com folhas curtas que só aparecem quando o jogador precisa delas. Nunca explica o que mudou, para que seja ele a ligar a consequência ao que fez. Sem ela, quem não está habituado aos comandos pode perder essa ligação.

Camada: Presentation. Prioridade: MVP. Depende de: movimento, interação, viagem no tempo, estado do mundo e, de forma suave, interface e menus.

## Visão geral

A introdução é o sistema que acompanha os primeiros minutos da partida e ensina a andar, a examinar e apanhar objetos, a usar o inventário, a viajar no tempo e a fazer uma mudança. Não é um nível à parte: o jogador começa logo na sala, e a introdução fica à escuta dos avisos dos outros sistemas para saber o que ele já fez. Quando uma ajuda faz falta, mostra uma folha curta com a tecla ou o gesto, que desaparece quando o jogador faz a ação. Não bloqueia os comandos, não altera o estado do mundo e nunca explica o que mudou nem porquê. A sensação que se procura é a de aprender a mexer na casa sem parecer que se está numa aula. No MVP serve também para repetir o teste do protótipo, em que só 2 das 5 pessoas ligaram sozinhas a mudança ao que tinham feito, e as outras 3 ainda estavam a aprender os comandos. Sem ela, um jogador pouco habituado pode reparar na jarra e não perceber que foi ele. No MVP passa-se na sala, no presente e em 1962, com a mudança 1.

## Desenho detalhado

### Regras principais

1. A introdução mostra folhas de ajuda, uma de cada vez. Os textos, os tempos e a ordem ficam num ficheiro de dados.
2. São estas as folhas do MVP:

| # | Folha | Texto | Pode aparecer quando | Fica feita quando |
| ---- | ---- | ---- | ---- | ---- |
| 1 | Andar | "WASD ou setas para andar." Com a pausa feita, junta-se "Esc para a pausa." | Começa a partida | A folha sai, depois de a Inês começar a andar |
| 2 | Rato | "Aproxima-te e clica. A lupa examina, a mão apanha." | A folha 1 está feita | Primeiro aviso de examinado ou apanhado |
| 3 | Fotografia | "I abre o inventário. Clica na fotografia para a usar." | Aviso de apanhado da fotografia da sala | Aviso de partida |
| 4 | Mudar | "Há coisas que podes mudar. Examina e clica outra vez." | A Inês está em 1962 e a mudança está por decidir | Aviso de mudado |
| 5 | Voltar | "A mesma fotografia leva-te de volta." | A Inês está em 1962 | Regresso com a mudança fixa |

3. Cada folha só aparece se, passado o seu tempo de espera, o jogador ainda não tiver feito a ação. Se a fizer antes, a folha fica feita e nunca se vê.
4. A folha 1 é a exceção: aparece logo no início e fica um tempo mínimo, mesmo que a Inês já esteja a andar, para haver tempo de a ler e de ver o Esc quando ele lá estiver. Só fica feita quando sai, no instante `fim_andar`.
5. A folha 5 tem dois tempos: um curto depois da mudança e um longo se o jogador ainda não mudou nada. O tempo longo só conta enquanto não houver mudança. Quando o jogador faz a mudança, a folha 5, se estiver visível, sai e volta depois do tempo curto.
6. A folha não bloqueia nada e não se clica. Os cliques passam para a casa.
7. Se há mais do que uma folha pronta, aparece a primeira da tabela. A folha visível sai quando fica feita ou quando deixa de fazer sentido (por exemplo a 4 depois do regresso). A exceção é o tempo longo da folha 5: a 5 substitui a 4, que volta ao estado "Por mostrar" e não aparece mais nessa visita. Depois de um regresso com a mudança por decidir, a folha 3 volta a "À espera" na chegada ao presente e aparece se, passado o seu tempo de espera, a fotografia ainda não tiver sido usada.
8. Os tempos só contam com o jogo a correr e fora das viagens. Em cada partida nova, incluindo a que começa quando o jogo abre, só começam a contar com o aviso de reinício concluído da viagem. Durante uma viagem ou um reinício não há folhas.
9. A introdução termina na chegada do primeiro regresso com a mudança fixa, tanto com "mudou" como com "manteve". Um regresso com a mudança ainda por decidir não a termina. Daí em diante não há mais folhas até haver uma partida nova.
10. Nenhuma folha fala da jarra, do que mudou ou da causa.

### Estados e transições

| Estado de uma folha | Passa para | Quando |
| ---- | ---- | ---- |
| Por mostrar | À espera | A folha já pode aparecer |
| À espera | Visível | Acaba o tempo de espera e não há outra visível |
| À espera ou Visível | Por mostrar | Deixa de fazer sentido antes de ser feita |
| Por mostrar, À espera ou Visível | Feita | O jogador faz a ação (a folha 1 segue a regra 4) |
| Visível (folha 4) | Por mostrar | Acaba o tempo longo da folha 5 |
| Visível (folha 5) | À espera | O jogador faz a mudança |
| Feita (folha 3) | À espera | Chegada de um regresso com a mudança por decidir |

A introdução está Ativa desde o início da partida e passa a Terminada no primeiro regresso com a mudança fixa. Uma partida nova repõe tudo como no início.

### Interações com outros sistemas

| Sistema | A introdução recebe | A introdução dá |
| ---- | ---- | ---- |
| Movimento | Aviso de que começou a andar | Nada |
| Interação | Avisos de examinado, apanhado e mudado, com o objeto | Nada |
| Viagem no tempo | Avisos de partida, de chegada e de reinício concluído | Nada |
| Estado do mundo | Época, valor da mudança, se está ativa e partida nova | Nada |
| Interface e menus | Estilo das folhas | Nada |

## Fórmulas

Os tempos são a única conta deste sistema. Uma folha por fazer, que já pode aparecer, fica visível quando:

`visivel = t_espera ≥ espera`

A folha de andar sai no instante:

`fim_andar = max(t_andar, espera_andar + minimo_andar)`

A folha de voltar usa dois tempos:

`visivel_voltar = t_1962 ≥ espera_voltar_sem`, enquanto o jogador não fizer a mudança

`visivel_voltar = t_mudado ≥ espera_voltar_depois`, depois de a fazer

| Variável | Tipo | Intervalo | Origem | Descrição |
| ---- | ---- | ---- | ---- | ---- |
| `t_espera` | decimal | 0 s ou mais | calculado | Tempo desde que a folha pode aparecer |
| `espera` (rato) | decimal | 3 a 15 s | ficheiro de dados | Começa em 5 s |
| `espera` (fotografia) | decimal | 2 a 15 s | ficheiro de dados | Começa em 5 s |
| `espera` (mudar) | decimal | 10 a 30 s | ficheiro de dados | Começa em 20 s |
| `espera_andar` | decimal | 0 a 3 s | ficheiro de dados | Começa em 1 s |
| `minimo_andar` | decimal | 3 a 10 s | ficheiro de dados | Começa em 5 s |
| `t_andar` | decimal | 0 s ou mais | calculado | Instante em que a Inês começa a andar |
| `espera_voltar_depois` | decimal | 3 a 20 s | ficheiro de dados | Começa em 8 s |
| `espera_voltar_sem` | decimal | 40 a 180 s | ficheiro de dados | Começa em 60 s |
| `t_1962`, `t_mudado` | decimal | 0 s ou mais | calculado | Tempo desde a chegada a 1962 e desde a mudança |

Todos os tempos seguem a regra 8. Exemplo: a Inês começa a andar aos 0,5 s, a folha aparece a 1 s e sai aos 6 s. Se só andar aos 9 s, sai aos 9 s.

Os valores ainda não foram testados. Os 5 s do rato e da fotografia dão tempo a quem já sabe de agir sozinho sem deixar os outros parados. Os 20 s da mudança deixam olhar primeiro para a sala de 1962. Depois de mudar, os 8 s deixam ver o que se fez antes de sair. Os 60 s sem mudar só servem quem está perdido, e o intervalo mantém este tempo sempre maior do que a espera da folha de mudar.

## Casos limite

- Se o jogador faz a ação antes de a folha aparecer: a folha fica feita e nunca aparece. A folha de andar é a exceção e segue a regra 4.
- Se o jogador nunca anda: a folha de andar fica no ecrã e as que dependem dela esperam.
- Se o jogador fecha o inventário sem usar a fotografia: a folha 3 continua.
- Se o jogador apanha outro objeto: a folha 3 não aparece. No MVP só a fotografia se apanha.
- Se o jogador cancela a confirmação do regresso: a folha 5 continua.
- Se a Inês volta sem mudar nada: a folha 4 sai. Se examinou a jarra, a mudança fica como manteve e a introdução termina. Se não a examinou, a mudança continua por decidir, a introdução continua, a folha 3 pode voltar no presente e as folhas 4 e 5 na visita seguinte.
- Se o jogo está em pausa ou a janela perde o foco: os tempos param.
- Se começa uma partida nova: a folha visível sai e tudo volta ao início.
- Se falta o texto de uma folha nos dados: não aparece, conta como feita e fica um erro registado.
- Se um tempo no ficheiro de dados está fora do intervalo: usa-se o limite mais próximo e fica um aviso registado.
- Se a mudança não está ativa: a folha 4 não aparece e a 5 usa só o tempo longo.
- Se a Inês está na parte de baixo do ecrã e a etiqueta tapa a folha: a etiqueta fica por cima e a folha continua igual.

## Dependências

| Depende de | Tipo | O que a introdução precisa | GDD |
| ---- | ---- | ---- | ---- |
| Movimento | Dura | O aviso de que começou a andar | `movimento.md` |
| Interação | Dura | Os avisos de examinado, apanhado e mudado, com o objeto | `interacao.md` |
| Viagem no tempo | Dura | Os avisos de partida, de chegada e de reinício concluído | `viagem-no-tempo.md` |
| Estado do mundo | Dura | A época, o valor da mudança, se está ativa e a partida nova | `estado-do-mundo.md` |
| Interface e menus | Suave | O estilo das folhas | `interface-e-menus.md` |

Nenhum sistema depende da introdução.

## Imagem e som

- Folhas de papel no estilo comum da interface, iguais em todas as épocas, em baixo ao centro, com o texto e, ao lado, os ícones das teclas e do rato (guia de arte, secção 7). O texto diz sempre tudo, para a folha não depender dos ícones.
- Ficam por baixo da pausa e das confirmações e continuam visíveis com o inventário aberto.
- A etiqueta da frase da Inês fica por cima da folha quando se sobrepõem.
- O MVP não tem som.

## Sensação

- As folhas soam a lembrete, sem dar ordens.
- Abrem e fecham em 0,15 a 0,2 s, sem saltos e sem piscar. A duração é a das folhas da interface e começa em 0,15 s.

## Interface

- Uma folha de cada vez, sem botões e sem seleção.
- Os cliques atravessam-na.
- O texto usa a letra do jogo a 16 px na resolução base.

## Referências cruzadas

| Este documento refere | Documento alvo | Elemento específico | Natureza |
| ---- | ---- | ---- | ---- |
| Aviso de que começou a andar | `design/gdd/movimento.md` | Interações com outros sistemas e critério 18 | Contrato |
| Avisos de examinado, apanhado e mudado, com o objeto | `design/gdd/interacao.md` | Regra 14 | Contrato |
| Avisos de partida, de chegada e de reinício concluído | `design/gdd/viagem-no-tempo.md` | Regras 5, 6 e 10 | Contrato |
| Aviso de partida nova | `design/gdd/estado-do-mundo.md` | Regra 8 | Dados |
| Estilo das folhas | `design/gdd/interface-e-menus.md` | Regras 1 e 2 | Dados |

## Critérios de aceitação

Os critérios usam os tempos de partida.

1. Dado uma partida nova, quando passa 1 s depois do aviso de reinício concluído, então aparece a folha de andar, com o texto das teclas e, com a pausa feita, do Esc. Teste: automático e captura de ecrã em `production/qa/evidence/`.
2. Dado uma partida nova, quando a Inês começa a andar aos 0,5 s, então a folha aparece a 1 s e sai aos 6 s. Quando só começa a andar aos 9 s, a folha sai aos 9 s. Teste: automático.
3. Dado a folha de andar feita, quando passam 5 s sem o jogador examinar nem apanhar nada, então aparece a folha do rato. Quando o jogador examina um objeto aos 4 s, a folha nunca aparece. Teste: automático e captura de ecrã.
4. Dado a fotografia apanhada, quando passam 5 s sem o jogador a usar, então aparece a folha da fotografia, que continua se ele abrir e fechar o inventário sem a usar. Sai no aviso de partida. Teste: integração e captura de ecrã.
5. Dado a Inês em 1962 com a mudança por decidir, quando passam 20 s sem o jogador a fazer, então aparece a folha de mudar. Quando ele a faz antes, a folha nunca aparece. Teste: automático e captura de ecrã.
6. Dado a mudança feita em 1962, quando passam 8 s, então aparece a folha de voltar, e sai no aviso de partida do regresso. Quando a mudança é feita com a folha de voltar já visível, ou aos 59 s em 1962, a folha só se vê 8 s depois da mudança. Teste: integração e captura de ecrã.
7. Dado a Inês em 1962 sem mudar nada, quando passam 60 s, então a folha de voltar substitui a de mudar, e a de mudar não volta. Com a jarra examinada, cancelar a confirmação do regresso mantém a de voltar. Teste: integração.
8. Dado uma folha visível, quando o jogador carrega numa tecla de direção ou clica num objeto por trás dela, então a Inês anda e a interação responde. Teste: integração.
9. Dado duas folhas prontas ao mesmo tempo, então só se vê a primeira da tabela. Teste: automático.
10. Dado um tempo a contar, quando o jogo está em pausa, a janela perde o foco ou há uma viagem, então o tempo não avança, e durante a viagem não há folhas. Dado uma partida nova a meio de uma viagem, então a folha de andar só aparece 1 s depois do aviso de reinício concluído. Teste: automático.
11. Dado o primeiro regresso, com "mudou" e com "manteve", quando a Inês chega, então não há mais folhas, mesmo que volte a 1962. Numa partida nova, voltam do início. Dado um regresso com a mudança por decidir, quando a Inês volta a 1962, então as folhas 4 e 5 voltam a poder aparecer. Teste: integração.
12. Dado o ficheiro de dados, quando se leem os textos, então nenhum fala da jarra, do que mudou ou da causa. Teste: revisão dos textos.
13. Dado um texto em falta, então essa folha conta como feita, as seguintes aparecem e fica um erro registado. Dado um tempo de 0 ou de 999 s na folha do rato, então usa 3 ou 15 s e fica um aviso registado. Dado a mudança não ativa, então a folha de mudar não aparece. Teste: automático.
14. Dado o teste do MVP descrito no critério 18 do feedback de consequências, então anota-se para cada pessoa que folhas viu e se fez sem dica cada uma das cinco ações: andar, examinar, apanhar a fotografia, viajar e voltar. Passa se pelo menos 80% das pessoas, arredondado para cima, fazem as cinco. Mudar a jarra é uma escolha e não conta. A ligação da mudança ao que a pessoa fez mede-se no critério 18 do feedback. Teste: com jogadores.
15. Dado uma folha visível no presente e em 1962, então está em baixo ao centro, igual nas duas épocas, com o texto na letra do jogo a 16 px. Abre e fecha na duração das folhas da interface. Fica por baixo da pausa e da confirmação, à vista com o inventário aberto, e por baixo da etiqueta da Inês. Teste: captura de ecrã em `production/qa/evidence/` e automático para a duração.
16. Dado um regresso com a mudança por decidir, quando passam 5 s no presente sem a fotografia ser usada, então aparece a folha da fotografia, que sai no aviso de partida. Teste: integração.

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Os tempos de espera parecem bem a quem joga? | Teste com jogadores | No teste do MVP |
| Quem nunca apanha a fotografia precisa de uma ajuda própria? | Teste com jogadores | No teste do MVP |
| Depois de voltar sem mudar, faz falta a folha de mudar numa segunda ida? | Decidido na revisão cruzada: sim, se a jarra não foi examinada, porque a mudança continua por decidir | Decidido a 2026-12-28 |
| Onde se guarda o candeeiro aceso ou apagado, e pode a Inês voltar sem o acender? | Este GDD | No vertical slice |
| O jogador pode desligar as ajudas? | GDD das definições e acessibilidade | No vertical slice |
