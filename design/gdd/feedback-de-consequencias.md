# Feedback de consequências

> **Estado**: Desenhado\
> **Criado**: 2026-12-27\
> **Atualizado**: 2026-12-30\
> **Pilares**: 1 (Cada mudança deixa marca) e 3 (Curiosidade que vira culpa)

## Resumo

O feedback de consequências mostra o ano quando a Inês chega a uma época e, quando ela vê no presente o efeito do que mudou, assinala-o com um flash na cor da época que o causou. Na primeira vez, a cena fica parada para o jogador comparar.

Camada: Presentation. Prioridade: MVP. Depende de: viagem no tempo, estado do mundo, divisões e variantes por época, movimento, interação, inventário e, mais tarde, definições e acessibilidade.

## Visão geral

O feedback de consequências é o que ajuda o jogador a reparar no que mudou. Quando a Inês chega a uma época, o ano aparece escrito à mão, como nas costas de uma fotografia. Na primeira vez que o presente aparece mudado, a cena fica parada enquanto a Inês olha para a sala, e um único flash na cor da época que causou a mudança acompanha a consequência. A sensação que se procura é a de estranheza e dúvida: o jogador percebe que algo está diferente e desconfia de que foi ele, sem que o jogo diga o quê nem porquê. Por dentro, o sistema ouve os avisos de chegada e de divisão pronta, lê no estado do mundo o valor de cada mudança e a tabela de consequências, e nunca escreve nada. Não desenha os objetos, que são das divisões, nem escreve a frase de dúvida, que é da interação. Sem ele o presente muda na mesma, mas é mais fácil não dar por isso: no teste do protótipo, só 2 das 5 pessoas ligaram sozinhas a mudança ao que tinham feito.

## Desenho detalhado

### Regras principais

1. O feedback faz três coisas: mostra o ano em cada chegada por fotografia, faz parar a cena na primeira consequência da partida e dá um flash por cada consequência nova.
2. O ano aparece escrito à mão em todas as chegadas, sem bloquear os comandos, e desaparece sozinho. Os anos de cada época (1962, 1994 e 2026) ficam num ficheiro de dados. Passar uma porta não o mostra.
3. Há uma consequência nova quando a Inês vê no presente, pela primeira vez, uma divisão com um objeto de uma mudança que está em "mudou". "Manteve" não é consequência, porque o presente fica igual.
4. A Inês vê a divisão quando a viagem avisa a chegada ou, se entrar por uma porta, quando a divisão fica pronta. Entre o aviso de partida e o de chegada, o feedback ignora o aviso de divisão pronta, porque o ecrã ainda está tapado pela cor do papel. Se começar uma partida nova entretanto, o feedback deixa de o ignorar. O aviso de chegada sai com o ecrã já visível e antes de a viagem libertar os comandos, por isso não há intervalo entre os dois bloqueios.
5. Na primeira consequência da partida, o feedback bloqueia o andar, a interação e o inventário. A cena fica parada, sem efeitos, enquanto a Inês olha para a sala. No fim vem o flash e, quando ele acaba, os bloqueios saem.
6. Nas consequências seguintes há só o flash, sem pausa nem bloqueios.
7. O flash é único, curto e pouco opaco, na cor da época que causou a mudança, com o ícone da fotografia dessa época. As mudanças 1 e 2 são de 1962 e as 3 e 4 de 1994, e o feedback lê a época de cada uma no estado do mundo. Se houver duas consequências novas na mesma divisão, há um só flash, da que foi feita por último. O estado do mundo não guarda essa ordem, por isso o feedback regista a ordem em que chegam os avisos de mudança.
8. Cada mudança só é assinalada uma vez por partida. O feedback lembra quais já assinalou e esquece tudo numa partida nova.
9. O feedback não diz o que mudou: não há texto, seta nem contorno sobre o objeto. A frase de dúvida continua a ser da interação.
10. A opção de desligar o flash (definições, provisório) tira só a cor. A pausa e o ícone mantêm-se.

### Estados e transições

| Estado | Passa para | Quando |
| ---- | ---- | ---- |
| Em repouso | Em pausa | A Inês vê a primeira consequência da partida |
| Em repouso | Em flash | A Inês vê uma consequência nova, já depois da primeira |
| Em pausa | Em flash | Acaba o tempo da pausa |
| Em flash | Em repouso | O ícone sai ou começa outra viagem |

O ano corre à parte e pode estar no ecrã em qualquer destes estados.

### Interações com outros sistemas

| Sistema | O feedback recebe | O feedback dá |
| ---- | ---- | ---- |
| Viagem no tempo | Avisos de partida e de chegada, com época e divisão | Nada |
| Divisões e variantes por época | Aviso de divisão pronta | Nada |
| Estado do mundo | Valor de cada mudança, avisos de mudança e de partida nova, a tabela de consequências e a época de cada mudança | Nada |
| Movimento, interação e inventário | Nada | Pedido de bloqueio e de libertação |
| Definições e acessibilidade (provisório) | Se o flash está desligado | Nada |

## Fórmulas

Há duas contas. A opacidade do flash sobe e depois desce:

`opacidade(t) = pico × t / subida`, se `t ≤ subida`

`opacidade(t) = pico × (1 − (t − subida) / descida)`, se `subida < t ≤ subida + descida`

Na primeira consequência da partida, o tempo sem comandos é:

`tempo_bloqueado = duracao_pausa + subida + descida`

| Variável | Tipo | Intervalo | Origem | Descrição |
| ---- | ---- | ---- | ---- | ---- |
| `t` | decimal | 0 a 0,4 s | calculado | Tempo desde o início do flash |
| `duracao_ano` | decimal | 2 a 5 s | ficheiro de dados | Tempo do ano no ecrã. Começa em 3 s |
| `duracao_pausa` | decimal | 1 a 4 s | ficheiro de dados | Cena parada antes do flash. Começa em 2 s |
| `pico` | decimal | 0,15 a 0,3 | ficheiro de dados | Opacidade máxima. Começa em 0,3 |
| `subida` | decimal | 0,05 a 0,1 s | ficheiro de dados | Começa em 0,1 s |
| `descida` | decimal | 0,2 a 0,3 s | ficheiro de dados | Começa em 0,3 s |
| `duracao_icone` | decimal | 1 a 3 s | ficheiro de dados | Tempo do ícone da época no ecrã. Começa em 1,5 s |
| `desvanecer_ano` | decimal | 0,1 a 0,5 s | ficheiro de dados | Entrada e saída do ano. Começa em 0,3 s |

Resultado: com os valores de partida, o flash dura 0,4 s e os comandos ficam bloqueados 2,4 s. Nos extremos dos intervalos, o bloqueio vai de 1,25 a 4,4 s. Exemplo: aos 0,05 s a opacidade é 0,15, aos 0,1 s é 0,3 e aos 0,25 s volta a 0,15.

Os 3 s do ano vêm do guia de arte. Os outros valores ainda não foram testados. Um ano com menos de 2 s lê-se mal e com mais de 5 s parece um elemento fixo do ecrã. Uma pausa com menos de 1 s quase não se nota e com mais de 4 s pode parecer que o jogo encravou. A subida nunca é 0, porque a conta dividiria por zero. Os máximos do pico, da subida e da descida são os valores de partida, para o flash nunca passar da opacidade de 0,3 e dos 0,4 s de `design/accessibility-requirements.md`.

## Casos limite

- Se o primeiro regresso é com "manteve": não há pausa nem flash, só o ano. A pausa fica para a primeira consequência que houver.
- Se a mudança tem os objetos noutra divisão (capítulos seguintes): o sinal espera até a Inês ver essa divisão.
- Se o jogador volta a ir e a regressar, ou sai e entra na divisão: o flash não se repete.
- Se o jogador carrega em WASD ou no rato durante a pausa: é ignorado. Uma tecla que continue carregada no fim faz a Inês andar logo.
- Se o jogador abre o menu de pausa durante a cena parada, o flash ou o ano: os tempos param e continuam ao fechar.
- Se começa outra viagem com o ano no ecrã: o ano desaparece logo.
- Se começa outra viagem com o flash ou o ícone no ecrã: desaparecem logo e a mudança conta como assinalada. Um flash que estava à espera é cancelado, e a mudança dele só é assinalada quando a Inês a voltar a ver.
- Se a Inês sai da divisão por uma porta durante o flash: o flash e o ícone acabam normalmente.
- Se uma consequência nova aparece enquanto há um flash ou um ícone no ecrã: o segundo flash começa quando o primeiro ícone sair. Nunca há dois flashes nem dois ícones sobrepostos.
- Se começa uma partida nova a meio da pausa ou do flash: tudo é cancelado, os bloqueios saem e o feedback esquece o que assinalou.
- Se o flash está desligado: a pausa e o tempo sem comandos mantêm-se, e o ícone aparece sem a cor por cima da sala.
- Se falta o ano de uma época nos dados: não aparece ano e fica um erro registado.
- Se falta a cor ou o ícone de uma época: não há flash nem ícone, a mudança conta como assinalada e fica um erro registado. Na primeira consequência, a pausa e os bloqueios mantêm-se, com a mesma duração.
- Se uma mudança ativa não tem objetos no presente na tabela: nunca é assinalada e fica um erro registado.
- Se um valor está fora do intervalo: usa-se o limite mais próximo e fica um aviso registado.
- Se há gravação (Alpha): a lista do que já foi assinalado e a ordem das mudanças são guardadas, para os flashes não se repetirem nem mudarem ao carregar.

## Dependências

| Depende de | Tipo | O que o feedback precisa | GDD |
| ---- | ---- | ---- | ---- |
| Viagem no tempo | Dura | Os avisos de partida e de chegada | `viagem-no-tempo.md` |
| Estado do mundo | Dura | O valor de cada mudança, os avisos, a tabela de consequências e a época de cada mudança | `estado-do-mundo.md` |
| Divisões e variantes por época | Dura | O aviso de divisão pronta | `divisoes-e-variantes-por-epoca.md` |
| Movimento | Dura | Bloquear e libertar o andar | `movimento.md` |
| Interação | Dura | Bloquear e libertar os cliques | `interacao.md` |
| Inventário | Dura | Bloquear e libertar o inventário | `inventario.md` |
| Definições e acessibilidade (provisório) | Suave | Saber se o flash está desligado | Por escrever |

| Dependem dele | Tipo | O que usam | GDD |
| ---- | ---- | ---- | ---- |
| Interface e menus | Suave | Os anos de cada época, para o menu de pausa | `interface-e-menus.md` |
| Gravação (Alpha) | Suave | A lista das mudanças já assinaladas e a ordem das mudanças | Por escrever |

## Imagem e som

- O ano aparece escrito à mão, a tinta (#3a2c35) numa etiqueta de papel (#efe4d2), no canto inferior direito, para se ler em qualquer época.
- O flash cobre o ecrã inteiro, por cima da casa e por baixo das etiquetas e folhas de papel, sem piscar.
- O ícone da fotografia da época (16x16) aparece ao centro, em cima, ao mesmo tempo que o flash, e fica mais tempo do que ele para se conseguir ver.
- A cena parada não tem efeitos, zoom nem animação nova.
- O MVP não tem som.

## Sensação

- Estranheza e calma. A pausa parece a Inês a olhar e não o jogo encravado.
- O flash não assusta: entra depressa e sai suavemente.
- O ano entra e sai a desvanecer. Cada um desses momentos dura `desvanecer_ano` e está incluído em `duracao_ano`.
- Fora da primeira consequência, o sistema nunca tira os comandos.

## Interface

- Não há HUD permanente. O ano e o ícone desaparecem sozinhos e não respondem a cliques.
- O ano no menu de pausa é da interface e o do caderno é do caderno.

## Referências cruzadas

| Este documento refere | Documento alvo | Elemento específico | Natureza |
| ---- | ---- | ---- | ---- |
| Avisos de partida e de chegada | `design/gdd/viagem-no-tempo.md` | Regras 5 e 6 | Contrato |
| Mudanças e tabela de consequências | `design/gdd/estado-do-mundo.md` | Regras 3, 4 e 6 | Dados |
| Aviso de divisão pronta | `design/gdd/divisoes-e-variantes-por-epoca.md` | Regra 5 | Contrato |
| Bloqueio do andar | `design/gdd/movimento.md` | Bloqueios com nome | Contrato |
| Bloqueio dos cliques | `design/gdd/interacao.md` | Regra 13 | Contrato |
| Bloqueio do inventário | `design/gdd/inventario.md` | Regra 6 | Contrato |
| Cores, ícones e ano | `design/art/art-bible.md` | Secções 2, 4 e 7 | Dados |

## Critérios de aceitação

1. Dado uma ida a 1962 ou um regresso sem consequências novas, quando a Inês chega, então aparece "1962" ou "2026", ela pode andar logo e o ano sai ao fim de 3 s, com margem de 0,1 s. Teste: integração.
2. Dado o ano no ecrã, quando começa outra viagem, então o ano desaparece logo. Passar uma porta não mostra o ano. Teste: automático.
3. Dado a mudança 1 "mudou" e nada assinalado, quando a Inês regressa, então a contagem da pausa começa no aviso de chegada, com o ecrã já visível, e não no aviso de divisão pronta. Durante 2 s ela não anda, os cliques não fazem nada e o inventário não abre. Depois vem o flash, e os comandos voltam aos 2,4 s, com margem de 0,1 s. Teste: integração.
4. Dado a cena parada, então não há texto, seta, contorno nem cursor de ação sobre os objetos. Teste: captura de ecrã em `production/qa/evidence/`.
5. Dado a mudança 1 "manteve", quando a Inês regressa, então não há pausa nem flash. Teste: automático.
6. Dado a mudança 1 já assinalada, quando a Inês vai e volta outra vez, então não há pausa nem flash. Teste: automático.
7. Dado uma primeira consequência já vista e as quatro mudanças ativas (dados de teste), quando a Inês vê outra consequência nova, então há flash sem bloqueios. Teste: automático.
8. Dado uma mudança cujos objetos estão noutra divisão (dados de teste), quando a Inês regressa à sala, então nada acontece, e o sinal surge quando entra nessa divisão. Teste: automático.
9. Dado uma consequência de 1962 ou de 1994, então o flash é #e8c890 com o ícone da fotografia de borda recortada, ou #e0603a com o da fotografia de cantos redondos. Teste: captura de ecrã em `production/qa/evidence/`. O ícone sai ao fim de 1,5 s, com margem de 0,1 s. Teste: automático.
10. Dado duas consequências novas na mesma divisão, então há um só flash, o da mais recente. Teste: automático.
11. Dado um flash ou um ícone no ecrã, quando surge outra consequência, então o segundo flash só começa quando o primeiro ícone sai. Teste: automático.
12. Dado os valores de partida, então a opacidade é 0,15 aos 0,05 s, 0,3 aos 0,1 s, 0,15 aos 0,25 s e 0 aos 0,4 s. Teste: automático.
13. Dado uma subida de 0 s e uma pausa de 10 s no ficheiro de dados, quando o jogo o carrega, então usa 0,05 s e 4 s e regista um aviso. Teste: automático.
14. Dado o flash desligado, quando há a primeira consequência, então não há cor, o ícone aparece e os bloqueios duram 2,4 s. Teste: automático e captura de ecrã.
15. Dado uma partida nova a meio da pausa, então os bloqueios saem, não há flash e a mudança pode voltar a ser assinalada. Teste: automático.
16. Dado um ano, uma cor ou um ícone em falta nos dados, então o jogo continua e fica um erro registado. Teste: automático.
17. Dado a primeira consequência, quando o flash acaba e os bloqueios saem, aos 2,4 s, então uma tecla WASD que continue carregada faz a Inês andar logo. No fim da pausa, aos 2 s, ela ainda não anda. Teste: integração.
18. Dado o teste do MVP com pelo menos 5 pessoas que nunca jogaram, observadas em silêncio e sem ajuda, então, quando cada pessoa regressa pela primeira vez depois de mudar a jarra, contam-se 2 minutos e no fim pergunta-se "O que mudou na sala? Porquê?" e depois "O que foi confuso?", como no protótipo. Dica é tudo o que quem conduz o teste diz ou mostra, e as folhas da introdução não contam. A sessão acaba quando a pessoa diz que terminou ou ao fim de 15 minutos. Passa se pelo menos 75% das pessoas que mudaram a jarra, arredondado para cima (3 de 4, 4 de 5), dizem por palavras suas que a jarra ou a fotografia mudou e que foi por causa do que fizeram em 1962, sem dica, e se pelo menos metade de todas as pessoas, arredondado para cima, mudou a jarra. Se menos de metade a mudar, o teste falha e regista-se porquê. Quem não mudou a jarra fica registado à parte. Guardam-se as respostas palavra por palavra, as folhas vistas e as dicas dadas. Teste: com jogadores.
19. Dado um flash no ecrã e outro à espera, quando começa outra viagem, então o flash e o ícone desaparecem logo e só a mudança que estava à espera é assinalada mais tarde. Teste: automático.
20. Dado a cor ou o ícone em falta na primeira consequência, então não há flash nem ícone e os bloqueios duram 2,4 s. Teste: automático.
21. Dado uma partida nova entre o aviso de partida e o de chegada, quando a Inês vê depois uma consequência nova ao passar uma porta, então é assinalada. Teste: automático.
22. Dado duas mudanças feitas pela ordem contrária à dos seus números (dados de teste), quando a Inês vê as duas na mesma divisão, então o flash é o da que foi feita por último. Teste: automático.
23. Dado um flash no ecrã, quando a Inês sai da divisão por uma porta, então o flash e o ícone acabam normalmente. Teste: automático.

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Com a pausa e o flash, os jogadores ligam a mudança ao que fizeram? | Teste com jogadores | No teste do MVP |
| Os 2 s de cena parada chegam para quem ainda se está a habituar? | Teste com jogadores | No teste do MVP |
| Uma mudança de 1962 vista em 1994 também tem flash? | Este GDD | Antes do vertical slice |
| A Inês precisa de uma animação para olhar a sala? | Guia de arte, personagens | No vertical slice |
| Que som acompanha o flash? | GDD do áudio | Na Full Vision |
