# Game Concept: Heirloom

*Criado: 2026-12-08*
*Atualizado: 2026-12-14, com os resultados do protótipo*
*Estado: Rascunho*

Sobre o título: um *heirloom* é um objeto de família que passa de geração em
geração. Aqui são as fotografias da avó, e com elas passa também a culpa.
Nome de trabalho anterior: "A Casa dos Ecos". Nome de reserva: "Revelada".
Ainda falta confirmar se o nome está livre no Steam e no itch.io.

---

## Elevator Pitch

> Uma aventura narrativa 2D passada na casa da avó da protagonista, em 1962,
> em 1994 e nos dias de hoje. Ao mudar pequenos detalhes do passado, ela
> tenta perceber porque é que a família se desfez, e acaba por descobrir que a
> culpa foi dela.

---

## Core Identity

| Aspect | Detail |
| ---- | ---- |
| **Genre** | Aventura narrativa com puzzles de investigação leves, em vista de cima. A personagem anda com o teclado (WASD) e o rato serve para interagir com os objetos, como em *The Walking Dead* da Telltale Games |
| **Platform** | PC |
| **Target Audience** | Jogadores que gostam de explorar e de boas histórias (ver Target Player Profile) |
| **Player Count** | Single-player |
| **Session Length** | 20 a 40 minutos por sessão. O jogo completo dura entre 1h30 e 2h |
| **Monetization** | Nenhuma, é um projeto final de curso |
| **Estimated Scope** | Pequeno (cerca de 3 meses, uma pessoa) |
| **Comparable Titles** | *Gone Home*, *Life is Strange*, *The Walking Dead* (Telltale Games), *What Remains of Edith Finch* |

---

## Core Fantasy

Investigar a história da própria família e poder reescrevê-la. Mexer no
passado começa por ser curiosidade, mas transforma-se em culpa quando a
protagonista percebe o que cada mudança custou a quem lá vivia.

---

## Unique Hook

Parte da ideia de *Gone Home*, mas aqui a casa funciona como máquina do tempo.
Cada divisão existe em três épocas e guarda as marcas das escolhas feitas no
passado. As mudanças veem-se no cenário, não são explicadas por texto.

---

## Player Experience Analysis (MDA Framework)

### Target Aesthetics (What the player FEELS)

| Aesthetic | Priority | How We Deliver It |
| ---- | ---- | ---- |
| **Sensation** (sensory pleasure) | 4 | Cada época tem a sua paleta e a sua música, e há um flash de cor quando aparece uma consequência |
| **Fantasy** (make-believe, role-playing) | 3 | Ser a neta que reescreve a história da família |
| **Narrative** (drama, story arc) | 1 | Um mistério familiar com uma revelação a meio (a protagonista é a causa) e 2 ou 3 finais |
| **Challenge** (obstacle course, mastery) | 6 | Puzzles de dedução leves, que ligam pistas de épocas diferentes |
| **Fellowship** (social connection) | N/A | Jogo para uma pessoa |
| **Discovery** (exploration, secrets) | 2 | Explorar a mesma casa em três épocas e reparar no que mudou |
| **Expression** (self-expression, creativity) | N/A | Não se aplica |
| **Submission** (relaxation, comfort zone) | 5 | Sem limites de tempo nem game over, com um ritmo calmo |

### Key Dynamics (Emergent player behaviors)

- Depois de cada mudança, o jogador volta ao presente para ver o que ficou diferente.
- Compara a mesma divisão em épocas diferentes à procura de diferenças.
- Hesita antes de mudar alguma coisa, porque já percebeu que nenhuma mudança é só boa.
- Volta a jogar para ver outro final ou outra combinação de mudanças.
- Compara as suas escolhas com as de outras pessoas e questiona a decisão que tomou.

### Core Mechanics (Systems we build)

1. **Exploração e interação**: a protagonista anda pelas divisões com WASD e o rato serve para examinar, apanhar e usar objetos. É o mesmo esquema de *The Walking Dead* da Telltale Games, com movimento pelo teclado e point-and-click para os objetos. Quando o jogador examina um objeto que mudou, a protagonista reage com uma frase curta, com dúvida, por exemplo "Tinha a certeza de que esta jarra estava partida". A frase confirma que algo mudou sem dizer o quê nem porquê.
2. **Viagem no tempo através de fotografias**: cada fotografia leva a uma divisão numa época.
3. **Estado do mundo**: 3 ou 4 mudanças principais ficam guardadas como flags, e cada cena escolhe a versão a mostrar a partir delas. As consequências principais são objetos que mudam de estado ou que aparecem, porque se notam muito mais do que objetos que desaparecem.
4. **Caderno de pistas**: regista o que o jogador descobre e mostra a ligação entre pistas de épocas diferentes.
5. **Diálogos com escolhas**, que dependem das flags. O final depende das mudanças feitas e de uma última escolha.
6. **Estatísticas de escolhas**: as mudanças principais e a escolha final são enviadas para uma API (ASP.NET Core Web API), que as guarda numa base de dados central em SQL Server. No fim de cada capítulo aparece a percentagem de jogadores que escolheu cada opção, como em *Life is Strange*. Se não houver ligação ao servidor, as escolhas dessa partida não ficam registadas, o ecrã mostra "estatísticas indisponíveis" e o jogo continua. Se sobrar tempo, acrescenta-se uma cache local em SQLite que envia as escolhas pendentes mais tarde.

---

## Player Motivation Profile

### Primary Psychological Needs Served

| Need | How This Game Satisfies It | Strength |
| ---- | ---- | ---- |
| **Autonomy** (freedom, meaningful choice) | Escolhe que mudanças faz, por que ordem, e qual o final | Core |
| **Competence** (mastery, skill growth) | Deduz a mudança certa a partir de pistas de várias épocas | Supporting |
| **Relatedness** (connection, belonging) | Acompanha as mesmas pessoas em 1962, em 1994 e hoje | Core |

### Player Type Appeal (Bartle Taxonomy)

- [x] **Achievers**: ver todos os finais e encontrar todas as pistas (público secundário)
- [x] **Explorers**: perceber como as épocas se ligam e o que cada mudança provoca (público principal)
- [ ] **Socializers**: não é o foco, porque o jogo é para uma pessoa. A ligação é com as personagens
- [ ] **Killers/Competitors**: não se aplica

Não é um jogo para quem procura desafio mecânico, combate ou competição. Quem
gosta de *Life is Strange*, *The Walking Dead* da Telltale Games, *Gone Home*,
*What Remains of Edith Finch* ou *Unpacking* é o público certo.

### Flow State Design

- **Onboarding curve**: os primeiros 10 minutos passam-se só no presente, numa divisão. A primeira divisão ensina a andar com WASD e a interagir com o rato, a primeira fotografia ensina a viajar e a primeira mudança é guiada. O teste do protótipo mostrou que esta parte é essencial: 3 das 5 pessoas ainda estavam a habituar-se aos comandos e à viagem quando voltaram ao presente, e só perceberam a consequência com uma dica.
- **Difficulty scaling**: no início as pistas estão numa só época, depois ligam duas épocas e no fim as três.
- **Feedback clarity**: o caderno marca as pistas que já foram ligadas, e o presente muda de forma visível depois de cada mudança. Na primeira volta ao presente, a protagonista para um momento a olhar para a sala, sem dizer o que mudou. Ao examinar um objeto que mudou, reage com uma frase curta e com dúvida.
- **Recovery from failure**: não há game over. Uma dedução errada simplesmente não leva a lado nenhum, e o caderno dá uma dica de onde procurar.

---

## Core Loop

### Moment-to-Moment (30 seconds)

O jogador anda pela divisão, aproxima-se de um objeto e examina-o com o rato,
ou lê uma nota, e encontra uma pista que aponta para outra época. O que dá gosto é fazer a ligação: o caderno guarda a pista e
liga-a a outra.

### Short-Term (5-15 minutes)

Investigar uma divisão numa época, perceber o que lá aconteceu, viajar através
de uma fotografia, fazer a mudança e voltar ao presente para ver o que mudou. A
vontade de continuar vem desse regresso, porque é aí que está a descoberta.

### Session-Level (30-120 minutes)

Uma sessão de 20 a 40 minutos acompanha uma mudança principal, desde o mistério
até à consequência. O sítio natural para parar é depois de ver o novo presente,
e a razão para voltar é a mudança ter tido um custo que ninguém esperava.

### Long-Term Progression

Não há níveis nem números a subir. O que avança é a compreensão da história da
família. As 3 ou 4 mudanças principais juntam-se num presente final, e uma
última escolha leva a um de 2 ou 3 finais. O jogo acaba aí, ao fim de 1h30 a 2h.

### Retention Hooks

- **Curiosity**: o que mudou no presente, porque é que a família se separou, como são os outros finais.
- **Investment**: as personagens que se acompanham ao longo das três épocas.
- **Social**: não se aplica.
- **Mastery**: encontrar todas as pistas e experimentar todas as combinações de mudanças.

---

## Game Pillars

### Pillar 1: Cada mudança deixa marca

Tudo o que se altera no passado tem de se ver no presente, seja num objeto,
numa divisão ou numa pessoa. No protótipo, a jarra que passou de colada a
inteira foi notada por toda a gente, e a mancha que desapareceu passou
despercebida. Por isso as consequências principais mudam o estado de um objeto
ou fazem aparecer algo novo.

*Design test*: se for preciso escolher entre acrescentar conteúdo novo ou
mostrar melhor uma consequência que já existe, ganha a consequência.

### Pillar 2: A casa conta a história

A história conta-se através dos objetos e do espaço, não de explicações longas.

*Design test*: se uma informação pode ser dada por diálogo ou por um objeto no
cenário, usa-se o objeto.

### Pillar 3: Curiosidade que vira culpa

Nenhuma mudança importante é só boa. Tudo o que se ganha tem um preço, e esse
preço só aparece mais tarde.

*Design test*: entre uma mudança com resultado limpo e uma com resultado misto,
fica a mista.

### Pillar 4: Pequeno e completo

4 ou 5 divisões em 3 épocas, acabadas e polidas, em vez de muita coisa a meio.

*Design test*: entre criar uma localização nova e aprofundar uma que já existe,
aprofunda-se a que existe.

Há tensões de propósito entre os pilares. O 1 puxa contra o 4, porque cada
consequência visível custa arte. O 2 puxa contra o 3, porque a culpa precisa de
alguns momentos ditos às claras.

### Anti-Pillars (What This Game Is NOT)

- **Sem combate, sem morte e sem game over.** Quebrava o ritmo da investigação (pilar 2).
- **Sem dezenas de pequenas escolhas com ramificações.** O número de estados tornava-se impossível de gerir (pilar 4).
- **Sem limites de tempo.** A curiosidade precisa de calma para se tornar culpa (pilar 3).
- **Nada fora da casa nesta versão** (rua, vila, mapa aberto). Pelo pilar 4, fica para depois do curso.

---

## Visual Identity Anchor

**Direção: "Uma casa, três luzes"**, em pixel art.

**Regra visual**: a planta da casa é sempre a mesma e o que distingue as épocas
são as cores e os objetos.

**Princípios**

1. **A paleta marca o tempo.** *Design test*: se não for possível adivinhar a época só pelas cores, a paleta não está a funcionar.
2. **As consequências são objetos.** *Design test*: uma mudança mostra-se por um objeto que muda de estado ou que aparece no cenário, e não por texto. Uma coisa que só desaparece não chega.
3. **A geometria não muda.** *Design test*: uma divisão numa época nova aproveita a mesma planta e só muda a decoração.

**Cores por época**

- **1962**: tons quentes, sépia e âmbar.
- **1994**: cores saturadas, verdes e laranjas.
- **Presente**: tons frios, azul acinzentado, uma casa quase vazia.
- Quando uma consequência aparece no presente, há um flash rápido com a cor da época que a causou.

---

## Inspiration and References

| Reference | What We Take From It | What We Do Differently | Why It Matters |
| ---- | ---- | ---- | ---- |
| *Life is Strange* | Escolhas com peso e uma escolha final que custa | Tudo se passa numa só casa e as consequências veem-se no espaço | Mostra que reescrever o tempo pode ter peso emocional |
| *In Stars and Time* | A revelação do motivo do loop (não querer perder os amigos) | Aqui a revelação é que a protagonista causou a separação da família | Mostra que uma revelação a meio pode carregar a história |
| *Gone Home* | Contar a história através de uma casa | A casa existe em três épocas e reage às mudanças | Mostra que uma casa chega como mundo de jogo |
| *The Walking Dead* (Telltale Games) | Andar com o teclado e interagir com os objetos através do cursor, e escolhas de que as personagens se lembram | Sem ação, sem escolhas com tempo limite, e as escolhas mudam o passado da casa | Mostra que controlar a personagem diretamente torna a exploração mais imersiva do que só clicar no cenário |

**Fora dos jogos**: o filme *O Efeito Borboleta* (2004), sobretudo o
sacrifício de Evan para que as pessoas de quem gosta tenham uma vida melhor, e
a ideia de que pequenas mudanças trazem consequências inesperadas.

**Ponto de partida da história (provisório)**: depois da morte da avó, a
protagonista volta à casa dela para a esvaziar. As fotografias levam-na ao
passado. Quer perceber porque é que a família se separou e acaba por descobrir
que foi ela a causa. A história completa fica para o GDD de narrativa.

---

## Target Player Profile

| Attribute | Detail |
| ---- | ---- |
| **Age range** | 16 a 35 anos |
| **Gaming experience** | Casual a mid-core |
| **Time availability** | Sessões de 20 a 40 minutos, e uma ou duas noites para acabar o jogo |
| **Platform preference** | PC |
| **Current games they play** | *Life is Strange*, *The Walking Dead* (Telltale Games), *Gone Home*, *What Remains of Edith Finch* |
| **What they're looking for** | Uma história curta e intensa em que as escolhas mudam o mundo de forma visível |
| **What would turn them away** | Combate, morte, puzzles sem pistas, demasiado texto |

---

## Technical Considerations

| Consideration | Assessment |
| ---- | ---- |
| **Recommended Engine** | Godot 4.7.2 com C#. É um jogo 2D para PC e já tenho experiência em C# |
| **Key Technical Challenges** | O movimento da personagem com o teclado combinado com a interação pelo rato, o estado do mundo (as flags decidem que versão de cada cena aparece em cada época), diálogos com condições, guardar e carregar o jogo, e a comunicação com a API, incluindo o que acontece sem ligação |
| **Art Style** | Pixel art 2D em tiles de 32x32. A base da casa é o pack da Graduation Cat e o complemento é o MetroCity (ver `CREDITS.md`) |
| **Art Pipeline Complexity** | Baixa a média. A base vem de assets gratuitos com licença compatível (de preferência CC0 ou CC-BY), recoloridos com a paleta de cada época. Os objetos da história, como as fotografias e o que muda com as consequências, são feitos à mão ou adaptados. Todos os assets usados ficam registados num ficheiro de créditos com autor, link e licença |
| **Audio Needs** | Moderadas: um tema musical por época, som ambiente e efeitos de interação |
| **Networking** | Cliente-servidor opcional, só para as estatísticas de escolhas. O jogo comunica com uma API em ASP.NET Core (C#), e a API com a base de dados central em SQL Server. O servidor corre no meu PC (localhost ou rede local) para os testes e para a defesa. Fica uma arquitetura de 3 camadas: o jogo é a apresentação, a API é a lógica de negócio e a base de dados são os dados. As credenciais da base de dados nunca ficam no jogo |
| **Content Volume** | 4 ou 5 divisões em 3 épocas, 3 ou 4 mudanças principais, 2 ou 3 finais, cerca de 6 personagens, 1h30 a 2h de jogo |
| **Procedural Systems** | Nenhum |

---

## Risks and Open Questions

### Design Risks

- Os puzzles podem ficar demasiado óbvios ou impossíveis. Pistas entre épocas têm de ser testadas com pessoas.
- Algumas combinações de mudanças podem dar presentes que não fazem sentido. É preciso uma tabela fechada de consequências.
- Quem não está habituado aos comandos ou à viagem no tempo pode não reparar na consequência, ou não a ligar ao que fez. Aconteceu a 3 das 5 pessoas no teste do protótipo. A introdução aos comandos e o sinal na primeira volta ao presente servem para isto, e são testados outra vez na primeira versão jogável.

### Technical Risks

- É o meu primeiro projeto em Godot, e o estado do mundo tem de controlar as várias versões de cada cena.
- Os addons de diálogo mais usados em Godot são feitos em GDScript e ainda não sei se funcionam bem com C#. Se não funcionarem, faço um sistema de diálogo simples.
- O servidor das estatísticas só funciona enquanto está ligado. Sem ligação, as escolhas dessa partida perdem-se. A cache local em SQLite resolvia isto, se houver tempo.
- Privacidade: o jogo só guarda um ID anónimo, sem dados pessoais (RGPD).

### Market Risks

- Não se aplica, é um projeto de curso.

### Scope Risks

- Arte: cada divisão aparece em três versões. Recolorir o mesmo pack para cada época reduz muito este trabalho.
- Mistura de estilos: packs de autores diferentes podem ter tamanhos de pixel, contornos e perspetivas que não combinam. A ideia é usar um pack principal para a casa e só juntar outros com a mesma resolução e perspetiva.
- Licenças: um asset com licença não comercial impede vender o jogo mais tarde, e um asset CC-BY sem crédito não cumpre a licença. Cada asset é verificado antes de entrar no projeto.
- Texto: ter diálogos diferentes para cada estado do mundo multiplica a escrita.
- A API e a base de dados central acrescentam 1 a 2 semanas. A cache local em SQLite acrescenta 3 a 4 dias e só entra se sobrar tempo.

### Open Questions

- Se dá para usar um addon de diálogo com C#. O protótipo não tinha diálogos, por isso fica decidido quando se fizer o sistema de diálogos.
- Quem é a avó e qual é o segredo da família. Fica para o GDD de narrativa.
- Quantas fotografias há por divisão. O protótipo só tinha uma divisão com uma fotografia, por isso continua em aberto até ao vertical slice.
- Que pack usar como base da casa e com que resolução de sprites. Fica decidido na identidade visual, agora que a perspetiva é a vista de cima.

A perspetiva ficou decidida no protótipo: vista de cima, que funciona bem com o
movimento por WASD.

---

## MVP Definition

**Core hypothesis**: encontrar uma pista no passado, mudar alguma coisa e ver o
presente transformado é satisfatório.

O protótipo de dezembro testou esta hipótese com 5 pessoas. Todas repararam na
mudança em menos de 2 minutos, mas só 2 perceberam sozinhas que vinha do que
tinham feito no passado. As outras ainda estavam a aprender os comandos. Os
resultados completos estão em `prototypes/heirloom-concept/REPORT.md`.

**Required for MVP**:
1. Uma divisão em duas épocas (o presente e uma do passado), onde se anda com WASD e se interage com o rato.
2. Viajar no tempo através de uma fotografia.
3. Uma mudança principal que altera o presente de forma visível.
4. Uma introdução curta aos comandos e à viagem no tempo, para repetir o teste do protótipo com a mesma pergunta.

**Explicitly NOT in MVP** (defer to later):
- Caderno de pistas, diálogos com escolhas e finais.
- API e estatísticas de escolhas.
- Arte final e som.

### Scope Tiers (if budget/time shrinks)

| Tier | Content | Features | Timeline |
| ---- | ---- | ---- | ---- |
| **MVP** | 1 divisão em 2 épocas | Viagem e 1 mudança | Semana 3 (fim de dezembro) |
| **Vertical Slice** | 2 divisões em 3 épocas | 2 mudanças e o caderno de pistas | Semana 6 (meados de janeiro) |
| **Alpha** | 4 divisões em 3 épocas, arte provisória | 3 ou 4 mudanças, 2 ou 3 finais, ecrã de percentagens (a API é feita em paralelo durante janeiro) | Semana 9 (início de fevereiro) |
| **Full Vision** | Arte final, som e polimento | Tudo acabado e polido | Semana 12 (fim de fevereiro) |

Se o tempo apertar, entrego o Alpha com 3 divisões e 2 finais, que continua a
ser um jogo completo. Se sobrar tempo, acrescento a cache local em SQLite.
Depois do curso ficam mais divisões, o jardim e a rua, mais finais e pôr a API
online.

---

## Next Steps

- [x] Configurar o motor (Godot 4.7.2, C#)
- [x] Fazer um protótipo da ideia central: viajar, mudar algo e ver o presente transformado
- [x] Testar o protótipo com 3 a 5 pessoas e registar os resultados
- [ ] Definir a identidade visual (art bible)
- [ ] Identificar os sistemas do jogo e as dependências entre eles
- [ ] Escrever um GDD para cada sistema
- [ ] Definir a arquitetura e registar as decisões mais importantes em ADR, a começar pela base de dados em SQL Server e pela arquitetura em três camadas
- [ ] Vertical slice
- [ ] Planear o primeiro sprint
