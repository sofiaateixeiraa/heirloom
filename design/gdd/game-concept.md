# Conceito do jogo: Heirloom

> **Estado**: Rascunho\
> **Criado**: 2026-12-08\
> **Atualizado**: 2026-12-30

Sobre o título: um *heirloom* é um objeto de família que passa de geração em
geração. Aqui são as fotografias da avó, e com elas passa também a culpa.
Nome de trabalho anterior: "A Casa dos Ecos". Nome de reserva: "Revelada".
Ainda falta confirmar se o nome está livre no Steam e no itch.io.

## Resumo

> Uma aventura narrativa 2D passada na casa da avó da protagonista, em 1962,
> em 1994 e nos dias de hoje. Ao mudar pequenos detalhes do passado, ela
> tenta perceber porque é que a família se desfez, e acaba por descobrir que a
> culpa foi dela.

## Identidade

| Aspeto | Descrição |
| ---- | ---- |
| Género | Aventura narrativa com puzzles de investigação leves, em vista de cima. A personagem anda com o teclado (WASD) e o rato serve para interagir com os objetos, como em *The Walking Dead* da Telltale Games |
| Plataforma | PC |
| Público-alvo | Jogadores que gostam de explorar e de boas histórias (ver a secção Público-alvo) |
| Número de jogadores | Um |
| Duração das sessões | 20 a 40 minutos por sessão. O jogo completo dura entre 1h30 e 2h |
| Monetização | Nenhuma, é um projeto final de curso |
| Âmbito estimado | Pequeno (cerca de 3 meses, uma pessoa) |
| Jogos parecidos | *Gone Home*, *Life is Strange*, *The Walking Dead* (Telltale Games), *What Remains of Edith Finch* |

## Fantasia principal

Investigar a história da própria família e poder reescrevê-la. Mexer no
passado começa por ser curiosidade, mas transforma-se em culpa quando a
protagonista percebe o que cada mudança custou a quem lá vivia.

## O que o torna diferente

Parte da ideia de *Gone Home*, mas aqui a casa funciona como máquina do tempo.
Cada divisão existe em três épocas e guarda as marcas das escolhas feitas no
passado. As mudanças veem-se no cenário, não são explicadas por texto.

## Experiência do jogador (modelo MDA)

### O que o jogador sente

| Sensação | Prioridade | Como o jogo a transmite |
| ---- | ---- | ---- |
| Prazer sensorial | 4 | Cada época tem a sua paleta e a sua música, e há um flash de cor quando aparece uma consequência |
| Fantasia (assumir um papel) | 3 | Ser a neta que reescreve a história da família |
| Narrativa (drama, história) | 1 | Um mistério familiar com uma revelação a meio (a protagonista é a causa) e 2 ou 3 finais |
| Desafio (obstáculos, mestria) | 6 | Puzzles de dedução leves, que ligam pistas de épocas diferentes |
| Companhia (ligação a outros jogadores) | - | Jogo para uma pessoa |
| Descoberta (exploração, segredos) | 2 | Explorar a mesma casa em três épocas e reparar no que mudou |
| Expressão (criatividade) | - | Não se aplica |
| Descontração (relaxar, sentir conforto) | 5 | Sem limites de tempo nem game over, com um ritmo calmo |

### O que o jogador faz

- Depois de cada mudança, o jogador volta ao presente para ver o que ficou diferente.
- Compara a mesma divisão em épocas diferentes à procura de diferenças.
- Hesita antes de mudar alguma coisa, porque já percebeu que nenhuma mudança é só boa.
- Volta a jogar para ver outro final ou outra combinação de mudanças.
- Compara as suas escolhas com as de outras pessoas e questiona a decisão que tomou.

### Mecânicas principais

1. Exploração e interação: a protagonista anda pelas divisões com WASD e o rato serve para examinar, apanhar e usar objetos. É o mesmo esquema de *The Walking Dead* da Telltale Games, com movimento pelo teclado e point-and-click para os objetos. Quando o jogador examina um objeto que mudou, a protagonista reage com uma frase curta, com dúvida, por exemplo "Tinha a certeza de que esta jarra estava partida". A frase confirma que algo mudou sem dizer o quê nem porquê.
2. Viagem no tempo através de fotografias: cada fotografia leva a uma divisão numa época.
3. Estado do mundo: 3 ou 4 mudanças principais ficam guardadas como flags, e cada cena escolhe a versão a mostrar a partir delas. As consequências principais são objetos que mudam de estado ou que aparecem, porque se notam muito mais do que objetos que desaparecem.
4. Caderno de pistas: regista o que o jogador descobre e mostra a ligação entre pistas de épocas diferentes.
5. Diálogos com escolhas, que dependem das flags. O final depende das mudanças feitas e de uma última escolha.
6. Estatísticas de escolhas: as mudanças principais e a escolha final são enviadas para uma API (ASP.NET Core Web API), que as guarda numa base de dados central em SQL Server. No fim de cada capítulo aparece a percentagem de jogadores que escolheu cada opção, como em *Life is Strange*. Se não houver ligação ao servidor, o ecrã mostra "estatísticas indisponíveis" e o jogo continua. As escolhas feitas nesse momento ficam num ficheiro local e são enviadas quando voltar a haver ligação.

## Motivação do jogador

### Necessidades que o jogo satisfaz

| Necessidade | Como o jogo a satisfaz | Peso |
| ---- | ---- | ---- |
| Autonomia (liberdade, escolhas com significado) | Escolhe que mudanças faz, por que ordem, e qual o final | Principal |
| Competência (mestria, evolução) | Deduz a mudança certa a partir de pistas de várias épocas | Secundário |
| Relação (ligação, pertença) | Acompanha as mesmas pessoas em 1962, em 1994 e hoje | Principal |

### Tipos de jogador (Bartle)

- [x] Colecionadores (*achievers*): ver todos os finais e encontrar todas as pistas (público secundário)
- [x] Exploradores (*explorers*): perceber como as épocas se ligam e o que cada mudança provoca (público principal)
- [ ] Sociais (*socializers*): não é o foco, porque o jogo é para uma pessoa. A ligação é com as personagens
- [ ] Competidores (*killers*): não se aplica

Não é um jogo para quem procura desafio mecânico, combate ou competição. Quem
gosta de *Life is Strange*, *The Walking Dead* da Telltale Games, *Gone Home*,
*What Remains of Edith Finch* ou *Unpacking* é o público certo.

### Flow

- Aprendizagem inicial: os primeiros 10 minutos passam-se só no presente, numa divisão. A primeira divisão ensina a andar com WASD e a interagir com o rato, a primeira fotografia ensina a viajar e a primeira mudança ensina o gesto, sem apontar o objeto. O teste do protótipo mostrou que esta parte é essencial: 3 das 5 pessoas ainda estavam a habituar-se aos comandos e à viagem quando voltaram ao presente, e só perceberam a consequência com uma dica.
- Aumento da dificuldade: no início as pistas estão numa só época, depois ligam duas épocas e no fim as três.
- Clareza do feedback: o caderno marca as pistas que já foram ligadas, e o presente muda de forma visível depois de cada mudança. Na primeira vez que o presente aparece mudado, a protagonista para um momento a olhar para a sala, sem dizer o que mudou. Ao examinar um objeto que mudou, reage com uma frase curta e com dúvida.
- Recuperar de um erro: não há game over. Uma dedução errada simplesmente não leva a lado nenhum, e o caderno dá uma dica de onde procurar.

## Ciclo de jogo

### Momento a momento (30 segundos)

O jogador anda pela divisão, aproxima-se de um objeto e examina-o com o rato,
ou lê uma nota, e encontra uma pista que aponta para outra época. O que dá gosto é fazer a ligação: o caderno guarda a pista e
liga-a a outra.

### Curto prazo (5 a 15 minutos)

Investigar uma divisão numa época, perceber o que lá aconteceu, viajar através
de uma fotografia, fazer a mudança e voltar ao presente para ver o que mudou. A
vontade de continuar vem desse regresso, porque é aí que está a descoberta.

### Uma sessão (30 a 120 minutos)

Uma sessão de 20 a 40 minutos acompanha uma mudança principal, desde o mistério
até à consequência. O sítio natural para parar é depois de ver o novo presente,
e a razão para voltar é a mudança ter tido um custo que ninguém esperava.

### Progressão

Não há níveis nem números a subir. O que avança é a compreensão da história da
família. As 3 ou 4 mudanças principais juntam-se num presente final, e uma
última escolha leva a um de 2 ou 3 finais. O jogo acaba aí, ao fim de 1h30 a 2h.

### O que faz o jogador voltar

- Curiosidade: o que mudou no presente, porque é que a família se separou, como são os outros finais.
- Ligação às personagens: acompanham-se as mesmas pessoas ao longo das três épocas.
- Ligação a outros jogadores: não se aplica.
- Mestria: encontrar todas as pistas e experimentar todas as combinações de mudanças.

## Pilares

### Pilar 1: Cada mudança deixa marca

Tudo o que se altera no passado tem de se ver no presente, seja num objeto,
numa divisão ou numa pessoa. No protótipo, a jarra que passou de colada a
inteira foi notada por toda a gente, e a mancha que desapareceu passou
despercebida. Por isso as consequências principais mudam o estado de um objeto
ou fazem aparecer algo novo.

*Teste*: se for preciso escolher entre acrescentar conteúdo novo ou
mostrar melhor uma consequência que já existe, ganha a consequência.

### Pilar 2: A casa conta a história

A história conta-se através dos objetos e do espaço, não de explicações longas.

*Teste*: se uma informação pode ser dada por diálogo ou por um objeto no
cenário, usa-se o objeto.

### Pilar 3: Curiosidade que vira culpa

Nenhuma mudança importante é só boa. Tudo o que se ganha tem um preço, e esse
preço só aparece mais tarde.

*Teste*: entre uma mudança com resultado limpo e uma com resultado misto,
fica a mista.

### Pilar 4: Pequeno e completo

4 ou 5 divisões em 3 épocas, acabadas e polidas, em vez de muita coisa a meio.

*Teste*: entre criar uma localização nova e aprofundar uma que já existe,
aprofunda-se a que existe.

Há tensões de propósito entre os pilares. O 1 puxa contra o 4, porque cada
consequência visível custa arte. O 2 puxa contra o 3, porque a culpa precisa de
alguns momentos ditos às claras.

Numa primeira partida, mudar parece sempre mais interessante, porque manter não
deixa marca no presente. Aceito que seja assim, porque o peso de manter vem dos
finais, de jogar outra vez e do ecrã das percentagens.

### O que o jogo não é

- Sem combate, sem morte e sem game over. Quebrava o ritmo da investigação (pilar 2).
- Sem dezenas de pequenas escolhas com ramificações. O número de estados tornava-se impossível de gerir (pilar 4).
- Sem limites de tempo. A curiosidade precisa de calma para se tornar culpa (pilar 3).
- Nada fora da casa nesta versão (rua, vila, mapa aberto). Pelo pilar 4, fica para depois do curso.

## Identidade visual

Direção: "Uma casa, três luzes", em pixel art.

Regra visual: a planta da casa é sempre a mesma e o que distingue as épocas
são as cores e os objetos.

### Princípios

1. A paleta marca o tempo. *Teste*: se não for possível adivinhar a época só pelas cores, a paleta não está a funcionar.
2. As consequências são objetos. *Teste*: uma mudança mostra-se por um objeto que muda de estado ou que aparece no cenário, e não por texto. Uma coisa que só desaparece não chega.
3. A geometria não muda. *Teste*: uma divisão numa época nova aproveita a mesma planta e só muda a decoração.

### Cores por época

- 1962: tons quentes, sépia e âmbar.
- 1994: cores saturadas, verdes e laranjas.
- Presente: tons frios, azul acinzentado, uma casa quase vazia.
- Quando uma consequência aparece no presente, há um flash rápido com a cor da época que a causou.

## Inspiração e referências

| Referência | O que aproveito | O que faço de diferente | Porque é importante |
| ---- | ---- | ---- | ---- |
| *Life is Strange* | Escolhas com peso e uma escolha final que custa | Tudo se passa numa só casa e as consequências veem-se no espaço | Mostra que reescrever o tempo pode ter peso emocional |
| *In Stars and Time* | A revelação do motivo do loop (não querer perder os amigos) | Aqui a revelação é que a protagonista causou a separação da família | Mostra que uma revelação a meio pode carregar a história |
| *Gone Home* | Contar a história através de uma casa | A casa existe em três épocas e reage às mudanças | Mostra que uma casa chega como mundo de jogo |
| *The Walking Dead* (Telltale Games) | Andar com o teclado e interagir com os objetos através do cursor, e escolhas de que as personagens se lembram | Sem ação, sem escolhas com tempo limite, e as escolhas mudam o passado da casa | Mostra que controlar a personagem diretamente torna a exploração mais imersiva do que só clicar no cenário |

Fora dos jogos: o filme *O Efeito Borboleta* (2004), sobretudo o
sacrifício de Evan para que as pessoas de quem gosta tenham uma vida melhor, e
a ideia de que pequenas mudanças trazem consequências inesperadas.

Ponto de partida da história: depois da morte da avó, a
protagonista volta à casa dela para a esvaziar. As fotografias levam-na ao
passado. Quer perceber porque é que a família se separou e acaba por descobrir
que foi ela a causa. A história completa está em
`design/narrative/historia.md`.

## Público-alvo

| Característica | Descrição |
| ---- | ---- |
| Idade | 16 a 35 anos |
| Experiência com jogos | De casual a intermédia |
| Tempo disponível | Sessões de 20 a 40 minutos, e uma ou duas noites para acabar o jogo |
| Plataforma preferida | PC |
| Jogos que costuma jogar | *Life is Strange*, *The Walking Dead* (Telltale Games), *Gone Home*, *What Remains of Edith Finch* |
| O que procura | Uma história curta e intensa em que as escolhas mudam o mundo de forma visível |
| O que afasta este público | Combate, morte, puzzles sem pistas, demasiado texto |

## Questões técnicas

| Questão | Avaliação |
| ---- | ---- |
| Motor | Godot 4.7.2 com C#. É um jogo 2D para PC e já tenho experiência em C# |
| Principais desafios técnicos | O movimento da personagem com o teclado combinado com a interação pelo rato, o estado do mundo (as flags decidem que versão de cada cena aparece em cada época), diálogos com condições, guardar e carregar o jogo, e a comunicação com a API, incluindo o que acontece sem ligação |
| Estilo de arte | Pixel art 2D em tiles de 32x32. A base da casa é o pack da Graduation Cat e o complemento é o MetroCity (ver `CREDITS.md`) |
| Complexidade da produção de arte | Baixa a média. A base vem de assets gratuitos com licença compatível (de preferência CC0 ou CC-BY), recoloridos com a paleta de cada época. Os objetos da história, como as fotografias e o que muda com as consequências, são feitos à mão ou adaptados. Todos os assets usados ficam registados num ficheiro de créditos com autor, link e licença |
| Áudio | Necessidades moderadas: um tema musical por época, som ambiente e efeitos de interação |
| Rede | Cliente-servidor opcional, só para as estatísticas de escolhas. O jogo comunica com uma API em ASP.NET Core (C#), e a API com a base de dados central em SQL Server. O servidor corre no meu PC (localhost ou rede local) para os testes e para a defesa. Se sobrar tempo, a API e a base de dados passam para a internet, no plano gratuito do MonsterASP.NET. Fica uma arquitetura de 3 camadas: o jogo é a apresentação, a API é a lógica de negócio e a base de dados são os dados. As credenciais da base de dados nunca ficam no jogo |
| Quantidade de conteúdo | 4 ou 5 divisões em 3 épocas, 3 ou 4 mudanças principais, 2 ou 3 finais, cerca de 6 personagens, 1h30 a 2h de jogo |
| Sistemas procedimentais | Nenhum |

## Riscos e questões em aberto

### Riscos de design

- Os puzzles podem ficar demasiado óbvios ou impossíveis. Pistas entre épocas têm de ser testadas com pessoas.
- Algumas combinações de mudanças podem dar presentes que não fazem sentido. É preciso uma tabela fechada de consequências.
- Quem não está habituado aos comandos ou à viagem no tempo pode não reparar na consequência, ou não a ligar ao que fez. Aconteceu a 3 das 5 pessoas no teste do protótipo. A introdução aos comandos e o sinal na primeira consequência servem para isto, e são testados outra vez na primeira versão jogável.

### Riscos técnicos

- É o meu primeiro projeto em Godot, e o estado do mundo tem de controlar as várias versões de cada cena.
- Os addons de diálogo mais usados em Godot são feitos em GDScript e ainda não sei se funcionam bem com C#. Se não funcionarem, faço um sistema de diálogo simples.
- O servidor das estatísticas só funciona enquanto está ligado. As escolhas feitas sem ligação ficam num ficheiro local e seguem mais tarde, mas perdem-se se a pessoa nunca mais abrir o jogo com ligação.
- Privacidade: o jogo só guarda um ID anónimo, sem dados pessoais (RGPD).

### Riscos de mercado

- Não se aplica, é um projeto de curso.

### Riscos de âmbito

- Arte: cada divisão aparece em três versões. Recolorir o mesmo pack para cada época reduz muito este trabalho.
- Mistura de estilos: packs de autores diferentes podem ter tamanhos de pixel, contornos e perspetivas que não combinam. A ideia é usar um pack principal para a casa e só juntar outros com a mesma resolução e perspetiva.
- Licenças: um asset com licença não comercial impede vender o jogo mais tarde, e um asset CC-BY sem crédito não cumpre a licença. Cada asset é verificado antes de entrar no projeto.
- Texto: ter diálogos diferentes para cada estado do mundo multiplica a escrita.
- A API e a base de dados central acrescentam 1 a 2 semanas. Trocar o ficheiro das escolhas por enviar por uma cache em SQLite acrescenta 3 a 4 dias e só entra se sobrar tempo.

### Questões em aberto

- Se dá para usar um addon de diálogo com C#. O protótipo não tinha diálogos, por isso fica decidido quando se fizer o sistema de diálogos.
- Quantas fotografias há por divisão. O protótipo só tinha uma divisão com uma fotografia, por isso continua em aberto até ao vertical slice.

A perspetiva ficou decidida no protótipo: vista de cima, que funciona bem com o
movimento por WASD. O pack base e a resolução ficaram decididos na identidade
visual: Graduation Cat, em tiles de 32x32.

## MVP

Hipótese central: encontrar uma pista no passado, mudar alguma coisa e ver o
presente transformado é satisfatório.

O protótipo de dezembro testou esta hipótese com 5 pessoas. Todas repararam na
mudança em menos de 2 minutos, mas só 2 perceberam sozinhas que vinha do que
tinham feito no passado. As outras ainda estavam a aprender os comandos. Os
resultados completos estão em `prototypes/heirloom-concept/REPORT.md`.

O que o MVP tem de ter:
1. Uma divisão em duas épocas (o presente e uma do passado), onde se anda com WASD e se interage com o rato.
2. Viajar no tempo através de uma fotografia.
3. Uma mudança principal que altera o presente de forma visível.
4. Uma introdução curta aos comandos e à viagem no tempo, para repetir o teste do protótipo com a mesma pergunta.

O que fica para depois do MVP:
- Caderno de pistas, diálogos com escolhas e finais.
- API e estatísticas de escolhas.
- Arte final e som.
- Menu de pausa e mensagem de erro dos dados, logo a seguir ao teste com
  jogadores. Até lá, o jogo fecha-se pela janela.

### Níveis de âmbito (se faltar tempo)

| Nível | Conteúdo | Funcionalidades | Prazo |
| ---- | ---- | ---- | ---- |
| MVP | 1 divisão em 2 épocas | Viagem e 1 mudança | 4 de fevereiro |
| Vertical Slice | 2 divisões em 3 épocas | 2 mudanças, o menu de pausa, o caderno de pistas e os primeiros diálogos | 11 de fevereiro |
| Alpha | 3 divisões em 3 épocas, arte provisória | 3 mudanças, 2 finais, ecrã de percentagens (a API é feita em paralelo, até ao Alpha) | 18 de fevereiro |
| Full Vision | Arte final, som e polimento | Tudo acabado e polido, com a 4.ª divisão e a 4.ª mudança se sobrar tempo | Fim de fevereiro |

Revi os prazos a 29 de dezembro, porque os primeiros já não se cumpriam. O Alpha
passou a ter 3 divisões, 3 mudanças e 2 finais, e continua a ser um jogo
completo. Volto a confirmar os prazos no fim do primeiro sprint, a 21 de
janeiro.

Se sobrar tempo, faço a 4.ª divisão e a 4.ª mudança, ponho a API e a base de
dados online e, depois disso, acrescento a cache local em SQLite. Depois do curso
ficam mais divisões, o jardim e a rua, e mais finais.

## Próximos passos

- [x] Configurar o motor (Godot 4.7.2, C#)
- [x] Fazer um protótipo da ideia central: viajar, mudar algo e ver o presente transformado
- [x] Testar o protótipo com 3 a 5 pessoas e registar os resultados
- [x] Definir a identidade visual (art bible)
- [x] Identificar os sistemas do jogo e as dependências entre eles
- [ ] Escrever um GDD para cada sistema
- [x] Definir a arquitetura e registar as decisões mais importantes em ADR, a começar pela base de dados em SQL Server e pela arquitetura em três camadas
- [ ] Vertical slice
