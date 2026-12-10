# Relatório do protótipo: Heirloom

- **Data:** 10 de dezembro de 2026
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
antes dos controlos.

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

Por agora só eu joguei, e já sabia o que ia mudar.

O registo da partida mostra:

- As duas mudanças foram feitas.
- Na primeira volta ao presente, só com a janela fechada, regressei a 1962 ao
  fim de 1 segundo. A falta da mancha passou despercebida e só a notei mais tarde.
- Na segunda volta, já com a jarra na estante, examinei a jarra 4,4 segundos
  depois de chegar e a janela 10,9 segundos depois.
- A jarra foi o primeiro objeto em que reparei.
- Houve muitos cliques seguidos no mesmo objeto (sofá, caixas, rádio).

Depois do teste, acrescentei uma reação da personagem ao examinar um objeto que
mudou, na primeira pessoa, com dúvida e a amarelo: "Tinha a certeza de que esta
jarra estava partida." e, na parede onde estava a mancha, "Não havia aqui uma
mancha?". A frase só aparece depois do clique, por isso a descoberta continua a
ser do jogador.  

| Medida | Valor |
| ---- | ---- |
| Pessoas que jogaram | 1 (eu) |
| Tempo até notar a jarra | 4,4 segundos |
| Tempo até ir à janela | 10,9 segundos |
| Mancha notada na primeira volta | Não |
| Hipótese | Confirmada, só com o meu teste |

---

## Veredicto: avançar

O momento que a hipótese previa aconteceu e foi o melhor do teste: voltar ao
presente, ver a jarra inteira e perceber que vinha do que tinha feito em 1962. A
mudança foi notada em menos de 5 segundos, muito abaixo do limite de 2 minutos.
Como só eu joguei, o veredicto fica dependente de um teste com 3 a 5 pessoas que
não conheçam o jogo. Se menos de 3 em cada 4 repararem na mudança sem ajuda, o
veredicto tem de ser revisto.

---

## O que isto muda no design

- **Confirmado:** uma mudança de estado visível (jarra colada para jarra inteira)
  chega para dar a sensação de "fui eu".
- **Confirmado:** a vista de cima funciona bem com WASD. Fica como a perspetiva
  do jogo.
- **Não confirmado:** nem todas as consequências visíveis se notam da mesma
  forma. Uma coisa que desaparece (a mancha) nota-se muito menos do que uma coisa
  que muda de estado. As consequências principais devem ser mudanças de estado ou
  objetos que aparecem.
- **Ideia nova:** a reação da personagem com dúvida confirma a ligação sem tirar
  a descoberta. Pode crescer para o pilar "curiosidade que vira culpa", por
  exemplo com a personagem a lembrar-se das duas versões.
- **Valores de partida:** alcance de interação de 110 px numa sala de 1000 x 520
  px, velocidade de 240 px/s (cerca de 4 segundos para atravessar a sala) e 0,4
  segundos de fade na viagem. Ninguém se queixou, mas ainda não foram afinados.

---

## O que aprendi

- Achava que qualquer mudança visível no cenário se notava. Só se notou logo a
  que mudou de estado. A que desapareceu precisou de outra volta.
- No conceito, a ideia era não explicar nada por texto, mas sem nenhuma reação o
  momento ficava mais fraco. Uma reação curta da personagem resolve isto sem
  explicar a mudança.
- Da próxima vez testo logo com alguém que não conheça o jogo, porque eu já sei
  onde olhar.

---

## Próximos passos

1. Testar com 3 a 5 pessoas que não conheçam o jogo, com o guião do README.
2. Atualizar o documento de conceito com estes resultados.
3. Definir a identidade visual e dividir o jogo em sistemas.
4. Escrever o design de cada sistema, a começar pelo estado do mundo e pela
   viagem no tempo.

O código deste protótipo serve só para testar a ideia. O jogo final é escrito
de raiz.
