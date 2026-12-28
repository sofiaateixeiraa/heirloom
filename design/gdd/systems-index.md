# Índice de sistemas: Heirloom

> **Estado**: Rascunho\
> **Criado**: 2026-12-19\
> **Atualizado**: 2026-12-28\
> **Conceito**: `design/gdd/game-concept.md`

## Resumo

O jogador investiga uma divisão da casa, viaja através de uma fotografia, muda um
detalhe do passado e volta ao presente para ver o que ficou diferente. Para isto
funcionar dividi o jogo em 19 sistemas. Os dois mais importantes são o estado do
mundo, que guarda as mudanças, e a viagem no tempo, que permite fazê-las. Quase
todos os outros consultam o estado do mundo para saber o que mostrar.

Cinco destes sistemas não têm nome próprio no conceito, mas fazem falta aos que
lá estão: as divisões e variantes por época, o inventário, o feedback de
consequências, a interface e as definições.

## Lista de sistemas

A numeração segue a ordem em que vou escrever os GDD.

| # | System Name | Category | Priority | Status | Design Doc | Depends On |
| ---- | ---- | ---- | ---- | ---- | ---- | ---- |
| 1 | Estado do mundo | Core | MVP | Approved | `design/gdd/estado-do-mundo.md` | - |
| 2 | Viagem no tempo | Gameplay | MVP | Approved | `design/gdd/viagem-no-tempo.md` | Estado do mundo, Divisões e variantes por época, Inventário, Movimento, Interação |
| 3 | Divisões e variantes por época | Core | MVP | Approved | `design/gdd/divisoes-e-variantes-por-epoca.md` | Estado do mundo, Inventário |
| 4 | Inventário | Gameplay | MVP | Approved | `design/gdd/inventario.md` | Estado do mundo |
| 5 | Movimento | Core | MVP | Approved | `design/gdd/movimento.md` | Divisões e variantes por época, Inventário |
| 6 | Interação | Core | MVP | Approved | `design/gdd/interacao.md` | Movimento, Divisões e variantes por época, Inventário, Estado do mundo |
| 7 | Feedback de consequências | Gameplay | MVP | Approved | `design/gdd/feedback-de-consequencias.md` | Estado do mundo, Viagem no tempo, Divisões e variantes por época, Movimento, Interação, Inventário, Definições e acessibilidade |
| 8 | Interface e menus | UI | MVP | Approved | `design/gdd/interface-e-menus.md` | Interação, Inventário, Movimento, Viagem no tempo, Estado do mundo, Diálogo, Caderno de pistas, Finais, Gravação, Estatísticas de escolhas, Definições e acessibilidade, Feedback de consequências |
| 9 | Introdução | Meta | MVP | Approved | `design/gdd/introducao.md` | Movimento, Interação, Viagem no tempo, Estado do mundo, Interface e menus |
| 10 | Diálogo | Narrative | Vertical Slice | Not Started | - | Estado do mundo, Interação |
| 11 | Caderno de pistas | Progression | Vertical Slice | Not Started | - | Interação, Diálogo, Estado do mundo |
| 12 | Definições e acessibilidade | Meta | Vertical Slice | Not Started | - | - |
| 13 | Finais | Narrative | Alpha | Not Started | - | Estado do mundo, Diálogo |
| 14 | Gravação | Persistence | Alpha | Not Started | - | Estado do mundo, Divisões e variantes por época, Inventário, Caderno de pistas, Feedback de consequências |
| 15 | Base de dados | Persistence | Alpha | Not Started | - | - |
| 16 | API | Meta | Alpha | Not Started | - | Base de dados, Estado do mundo |
| 17 | Estatísticas de escolhas | Meta | Alpha | Not Started | - | API, Estado do mundo, Finais, Gravação |
| 18 | Áudio | Audio | Full Vision | Not Started | - | Estado do mundo, Viagem no tempo, Interação, Definições e acessibilidade |
| 19 | Cache local SQLite | Persistence | Full Vision | Not Started | - | Estatísticas de escolhas |

## O que faz cada sistema

O estado do mundo guarda a época atual, as flags das 3 ou 4 mudanças principais
e a tabela de consequências. As divisões e variantes por época leem esse estado
para carregar a divisão na época certa e trocar os objetos de acordo com as
flags. O movimento trata de andar com WASD, das colisões e da câmara fixa de
cada divisão. O inventário guarda o que o jogador apanha, sobretudo as
fotografias, e no MVP só tem de permitir apanhar e usar.

A viagem no tempo leva a protagonista, através de uma fotografia, para uma
divisão noutra época, com um fade pela cor do papel. A interação serve para
examinar, apanhar e usar objetos com o rato. O cursor muda conforme a ação, com
uma lupa para examinar e uma mão para apanhar e usar, e o contorno amarelo
mostra o que está ao alcance. É a interação que mostra as frases da
protagonista, incluindo a de dúvida, numa etiqueta de papel por cima dela. O
feedback de consequências ajuda o jogador a reparar no que mudou: o ano que
aparece ao chegar, o flash e a pausa na primeira consequência. A introdução
ensina os comandos e a viagem no tempo nos primeiros minutos.

A interface e os menus incluem o menu principal, a pausa com o ano da época, a
caixa de texto e o ecrã das percentagens, e todos funcionam com o rato e com o
teclado. Os ecrãs do inventário e do caderno são dos próprios sistemas, e a
interface só define o estilo comum das folhas. No MVP ficam só esse estilo e a
pausa. O ecrã do inventário ainda não tem desenho no guia de arte, por isso fica
para o Figma. O diálogo trata das conversas com escolhas que dependem
das flags. O caderno de pistas regista as pistas, mostra as ligações entre
épocas e avisa num canto quando uma pista nova fica guardada. As definições e a
acessibilidade juntam o volume, a escala da janela, o texto maior e a opção para
desligar o flash. Os reforços sem cor, como ícones, marcadores e contornos, não
são uma definição e estão sempre ativos. Os finais tratam da última escolha e
dos 2 ou 3 finais.

A gravação guarda e carrega a partida. O ID anónimo do jogador fica num ficheiro
à parte, a cargo do cliente da API. A base de dados é em SQL Server e guarda a
escolha, a opção e o ID anónimo. A API é uma ASP.NET Core Web API que recebe as
escolhas do jogo e as guarda na base de dados. As estatísticas de escolhas são a
parte do jogo que envia as escolhas e mostra as percentagens no fim de cada
capítulo. Sem ligação aparece "estatísticas indisponíveis" e o jogo continua, e
as escolhas ficam num ficheiro local até poderem ser enviadas. O áudio tem um
tema por época, som ambiente e efeitos de interação. A cache local em SQLite
troca esse ficheiro por uma base de dados, e só a faço se sobrar tempo.

Um capítulo segue uma mudança principal, do mistério até à consequência. São 4
capítulos e um final, descritos em `design/narrative/historia.md`.

## Prioridades

| Nível | O que inclui | Prazo |
| ---- | ---- | ---- |
| MVP | 1 divisão em 2 épocas, 1 mudança e a introdução aos comandos | Semana 3 (fim de dezembro) |
| Vertical Slice | 2 divisões em 3 épocas, 2 mudanças, o caderno e os primeiros diálogos | Semana 6 (meados de janeiro) |
| Alpha | 4 divisões em 3 épocas, 3 ou 4 mudanças, os finais e o ecrã das percentagens, com arte provisória | Semana 9 (início de fevereiro) |
| Full Vision | Arte final, som e polimento | Semana 12 (fim de fevereiro) |

O vertical slice só tinha o caderno no conceito, e acrescentei-lhe o diálogo
porque ainda não sei se os addons de diálogo funcionam com C# e prefiro descobrir
isso em janeiro. Há também pistas que vêm das conversas. Já atualizei o conceito.
Se o tempo apertar, o diálogo volta para o Alpha.

## Dependências

Catorze sistemas dependem do estado do mundo, por isso é o primeiro que vou
desenhar. A seguir vêm a interação e o inventário, com sete cada um. Da
interação precisam a viagem, o diálogo, o caderno, o feedback, a interface, o
áudio e a introdução. Do inventário precisam a viagem, as divisões, o movimento,
a interação, o feedback, a interface e a gravação.

A época atual fica guardada no estado do mundo. A viagem no tempo altera-a e as
divisões leem-na para saber que versão carregar. Desta forma as divisões não
precisam de conhecer a viagem.

Não encontrei dependências circulares, mas há dois casos em que era fácil
criá-las. O primeiro é entre as estatísticas e a API: o jogo e a API têm de
concordar nas escolhas que são enviadas, por isso o formato em JSON fica
definido no GDD da API, a partir das flags do estado do mundo. O segundo é a
interação e os sistemas que reagem a ela: a interação emite sinais do Godot e o
caderno, a viagem e a interface ficam à escuta, por isso a interação não precisa
de saber quem os recebe.

Dois sistemas do MVP dependem de outros que só chegam depois. O flash do
feedback ainda não se pode desligar no MVP, porque essa opção vem com as
definições no vertical slice. A interface começa com o mínimo e cresce à medida
que os outros sistemas ficam prontos.

## Ordem de design

A viagem no tempo depende das divisões, do inventário, do movimento e da
interação, mas vou desenhá-la antes deles. É a ideia que o MVP tem de testar, e
o GDD dela vai definir o que os outros quatro têm de lhe dar: a fotografia, a
época de destino, o ponto de chegada e o sinal de que o jogador usou a
fotografia.

| Ordem | Sistema | Prioridade | Camada | Esforço |
| ---- | ---- | ---- | ---- | ---- |
| 1 | Estado do mundo | MVP | Foundation | L |
| 2 | Viagem no tempo | MVP | Feature | M |
| 3 | Divisões e variantes por época | MVP | Core | M |
| 4 | Inventário | MVP | Core | S |
| 5 | Movimento | MVP | Core | S |
| 6 | Interação | MVP | Core | M |
| 7 | Feedback de consequências | MVP | Presentation | M |
| 8 | Interface e menus | MVP | Presentation | M |
| 9 | Introdução | MVP | Presentation | S |
| 10 | Diálogo | Vertical Slice | Feature | M |
| 11 | Caderno de pistas | Vertical Slice | Feature | M |
| 12 | Definições e acessibilidade | Vertical Slice | Foundation | S |
| 13 | Finais | Alpha | Feature | M |
| 14 | Gravação | Alpha | Foundation | M |
| 15 | Base de dados | Alpha | Fora do jogo | S |
| 16 | API | Alpha | Fora do jogo | M |
| 17 | Estatísticas de escolhas | Alpha | Feature | M |
| 18 | Áudio | Full Vision | Presentation | S |
| 19 | Cache local SQLite | Full Vision | Foundation | S |

O esforço é só para escrever o GDD: S é uma sessão de trabalho, M são 2 ou 3 e L
são 4 ou mais.

Somados, os 9 GDD do MVP dão 17 a 22 sessões, e o MVP está marcado para o fim de
dezembro. Por isso estes GDD ficam curtos, só com as 5 secções obrigatórias e só
com o que o MVP usa, e cada um é completado quando o sistema for implementado.

## Sistemas com mais risco

| Sistema | Risco | O que vou fazer |
| ---- | ---- | ---- |
| Estado do mundo | Algumas combinações de mudanças podem dar um presente que não faz sentido. É também o meu primeiro projeto em Godot. | Fechar a tabela de consequências no GDD e pensar já na gravação ao desenhar as flags |
| Viagem no tempo e feedback | No teste do protótipo só 2 das 5 pessoas perceberam sozinhas que a mudança vinha do que tinham feito | Pausa na primeira consequência, frase de dúvida e repetir o teste no MVP com a mesma pergunta |
| Divisões e variantes por época | Cada divisão tem três versões para desenhar | Manter a planta e recolorir os mesmos packs, como está no guia de arte |
| Diálogo | Os addons mais usados são em GDScript e podem não funcionar bem com C#. Cada flag também acrescenta texto para escrever. | Testar um addon e, se falhar, fazer um sistema simples. Limitar as falas que mudam com as flags |
| Caderno de pistas | As deduções podem ser óbvias ou impossíveis | Testar com pessoas e dar dicas no caderno |
| API, base de dados e estatísticas | São mais 1 a 2 semanas de trabalho, o servidor tem de estar ligado e há o RGPD | Definir primeiro o formato dos dados, guardar só um ID anónimo, deixar o jogo funcionar sem ligação e enviar mais tarde as escolhas em falta |

## Progresso

| | Total |
| ---- | ---- |
| Sistemas identificados | 19 |
| GDD começados | 9 |
| GDD revistos | 9 |
| GDD aprovados | 9 |
| GDD do MVP | 9/9 |
| GDD do vertical slice | 0/3 |

## Próximos passos

- [x] Escrever o GDD do estado do mundo
- [x] Escrever o GDD da viagem no tempo
- [ ] Escrever e rever os restantes GDD do MVP
- [x] Definir a arquitetura quando os GDD do MVP estiverem prontos
