# Relatório do protótipo: Heirloom

- **Data:** 10 de dezembro de 2026
- **Testes com outras pessoas:** dezembro de 2026
- **Ferramenta:** Godot 4.7.2 com C#
- **Documento de conceito:** `design/gdd/game-concept.md`

---

## Hipótese

Se o jogador mudar um objeto em 1962 e voltar ao presente, repara sozinho no que
mudou e sente que foi ele que causou a diferença. Conta como confirmado se pelo
menos 3 em cada 4 pessoas apontarem a mudança nos 2 minutos depois de voltarem
e a ligarem ao que fizeram no passado, sem ajuda.

---

## O que estava a ser testado

Ver a consequência. Todo o jogo assenta na ideia de que mudar algo no passado e
encontrar o resultado no cenário do presente é satisfatório. Se esta parte não
resultar, o caderno de pistas, os finais e as estatísticas também não salvam o
jogo. Por isso foi a primeira coisa a testar, antes das pistas entre épocas e
antes dos comandos.

---

## O que foi construído

Uma sala da casa em duas épocas (hoje e 1962), em vista de cima, feita e jogada
numa sessão de trabalho.

- WASD ou setas para andar. O rato examina e usa os objetos quando a personagem
  está perto, com um contorno amarelo a indicar o alcance.
- A fotografia na mesa faz a viagem entre as épocas, com um fade de 0,4 segundos.
- Duas mudanças possíveis em 1962:
  - pôr a jarra na estante, longe da borda da mesa (no presente aparece inteira
    em vez de colada aos bocados).
  - fechar a janela (no presente deixa de haver uma mancha de humidade na parede).
- Para a mudança não ser óbvia, o presente tem diferenças que vêm só da passagem
  do tempo (cores, caixas de mudanças, relógio parado, sofá tapado), e em 1962 há
  objetos que só se examinam (relógio e rádio).
- Cada partida escreve um registo das ações com tempos, para medir os 2 minutos.

Fiz o protótipo no próprio Godot porque a pergunta é se o jogador repara numa
mudança visual no cenário, o que não se testa em papel. Serviu também para
decidir a perspetiva e como primeiro contacto com o Godot em C#.

Simplificações feitas de propósito:

- Arte feita só com retângulos e círculos desenhados por código, com o nome do
  objeto ao passar o rato.
- Tudo num único script, com valores fixos no código.
- Sem 1994, caderno de pistas, diálogos, menus, som, API, gravação do jogo ou
  outras divisões.

---

## Resultados

### O meu teste

Primeiro joguei eu, já a saber o que ia mudar. O registo da partida mostra:

- As duas mudanças foram feitas.
- Na primeira volta ao presente, só com a janela fechada, regressei a 1962 ao
  fim de 1 segundo. A falta da mancha passou despercebida e só a notei mais tarde.
- Na segunda volta, já com a jarra na estante, examinei a jarra 4,4 segundos
  depois de chegar e a janela 10,9 segundos depois.
- A jarra foi o primeiro objeto em que reparei.
- Houve muitos cliques seguidos no mesmo objeto (sofá, caixas, rádio).

Depois deste teste, acrescentei uma reação da personagem ao examinar um objeto
que mudou, na primeira pessoa, com dúvida e a amarelo: "Tinha a certeza de que
esta jarra estava partida." e, na parede onde estava a mancha, "Não havia aqui
uma mancha?". A frase só aparece depois do clique, por isso a descoberta
continua a ser do jogador.

### Testes com outras pessoas

Depois testei o protótipo com 5 pessoas da família e amigos que nunca o tinham
visto, com o guião do README.

| Pessoa | Idade | Comandos e viagem no tempo | Reparou na mudança | Percebeu a causa sozinha |
| ---- | ---- | ---- | ---- | ---- |
| 1 | 21 | Percebeu logo | Sim, sem demora | Sim |
| 2 | 20 | Percebeu logo | Sim, sem demora | Sim |
| 3 | 54 | Demorou a habituar-se | Sim, em menos de 2 minutos | Não, precisou de uma dica |
| 4 | 30 | Demorou a habituar-se | Sim, em menos de 2 minutos | Não, precisou de uma dica |
| 5 | 29 | Demorou a habituar-se | Sim, em menos de 2 minutos | Não, precisou de uma dica |

As duas pessoas mais novas perceberam logo como se jogava, viram o que tinha
mudado e perceberam que era por causa do que tinham feito em 1962. As outras
três demoraram a habituar-se aos comandos e à viagem no tempo. Também repararam
na jarra antes dos 2 minutos, mas só ligaram a mudança ao que tinham feito
depois de eu lhes dar uma dica. A jarra foi sempre a primeira coisa em que
repararam.

Não guardei os registos destas partidas (o protótipo escreve sempre por cima do
anterior) nem apontei as dicas que dei, por isso estes resultados vêm do que fui
vendo enquanto jogavam.

---

## Veredicto: avançar com mudanças

Pelo critério que defini, a hipótese não se confirmou. Só 2 das 5 pessoas
fizeram a ligação sozinhas, e eu queria pelo menos 3 em cada 4.

Mesmo assim vou avançar com a ideia. Toda a gente reparou na jarra, e quem
precisou de ajuda ainda estava a perceber os comandos. Antes de mexer no
conceito quero ver se uma introdução mais calma resolve isto, e vou voltar a
testar na primeira versão jogável do jogo.

---

## O que isto muda no design

- A jarra resultou muito melhor do que a mancha. Uma coisa que muda de estado
  nota-se mais do que uma coisa que desaparece, por isso as consequências
  principais do jogo vão ser deste tipo.
- A vista de cima com WASD fica.
- O jogo vai ter uma introdução curta para aprender a andar, a examinar objetos e
  a viajar no tempo antes da primeira mudança importante.
- Na primeira vez que se volta ao presente, a personagem pode parar um momento a
  olhar para a sala, sem dizer o que mudou.
- A frase da personagem quando examina um objeto que mudou fica. Pode crescer
  para o pilar "curiosidade que vira culpa", com a personagem a lembrar-se das
  duas versões.
- Os valores do protótipo (alcance de 110 px, velocidade de 240 px/s e fade de
  0,4 segundos) servem de ponto de partida, mas ainda não foram afinados.

---

## O que aprendi

- Achava que qualquer mudança no cenário se notava, mas a mancha passou
  despercebida e a jarra não.
- No conceito a ideia era não explicar nada por texto, mas sem uma reação da
  personagem o momento ficava fraco.
- O meu teste não conta muito, porque eu já sabia onde olhar. O problema dos
  comandos só apareceu quando testei com outras pessoas, sobretudo as mais
  velhas.
- Da próxima vez guardo os registos e aponto as dicas que dou.

---

## Próximos passos

A seguir vou atualizar o documento de conceito com estas conclusões e continuar
a pré-produção. O código deste protótipo serve só para testar a ideia. O jogo
final é escrito de raiz.
