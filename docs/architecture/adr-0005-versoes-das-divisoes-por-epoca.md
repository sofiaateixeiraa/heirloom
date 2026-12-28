# ADR-0005: Versões das divisões por época

> **Estado**: Aceite\
> **Criado**: 2026-12-28\
> **Atualizado**: 2026-12-28\
> **Arquitetura**: `docs/architecture/architecture.md`

## Resumo

Cada divisão tem uma só planta e aparece com três desenhos, um por época.
Decidi trocar a textura: há um só `TileSet`, e os tiles e os objetos usam os PNG
já preparados para cada época. O `divisoes.tres` diz o desenho e o lugar de cada
objeto em cada época e versão, e as colisões ficam na cena, fora dos dados.

## Contexto

### O problema

A sala de 1962 tem as mesmas paredes e os mesmos caminhos da sala do presente,
mas outras cores e outros objetos. Quando uma mudança se fixa, um objeto pode
trocar de desenho ou de lugar com a divisão aberta. É preciso decidir de onde
vêm as cores de cada época, como os dados descrevem os objetos e o que garante
que as colisões não mudam. O ADR-0003 criou o `divisoes.tres` e deixou a forma
dele para este ADR.

### Limitações

- O jogo é feito em Godot 4.7.2 com C#.
- O ADR-0002 põe as colisões em `StaticBody2D` e só deixa a divisão entrar na árvore já completa.
- O ADR-0003 obriga a que um campo esquecido seja apanhado pela validação e a que os dados nunca se alterem em execução.
- O ADR-0004 ordena a `Casa` por Y e pede o chão sempre por baixo da Inês.
- O guia de arte aplica a paleta de cada época nos PNG e prevê retoques à mão depois da transformação. As três versões têm o mesmo tamanho e as mesmas posições de tiles.
- A Inês usa as cores originais em todas as épocas.

### Requisitos

- Uma planta por divisão, três versões de desenho e as mesmas colisões.
- Um objeto pode mudar de desenho ou de lugar, ou não existir numa época ou versão. Um móvel com colisão fica sempre no mesmo sítio.
- Um objeto que não existe numa época não é um erro, mas um desenho em falta é.
- Quando uma mudança se fixa, os objetos trocam nesse momento, sem a divisão voltar a carregar.
- A interação recebe o lugar e o tamanho de cada objeto.
- Cada porta diz onde está, em que parede fica e a que divisão e ponto de chegada leva.
- A interação sabe que objeto está à frente debaixo do rato e consegue contorná-lo.

## Decisão

As cores de cada época vêm dos PNG, e nenhum shader recolore a casa. As
divisões partilham um só `TileSet`. Ao carregar, o sistema das divisões põe em
cada fonte desse `TileSet` a textura da época, com a divisão nova ainda fora da
árvore. Os tiles são os mesmos e só muda a imagem de onde saem. Num teste no
4.7.2, a textura nova apareceu logo no primeiro frame, sem perder tiles.

Cada objeto é um `Sprite2D`, criado pelo sistema das divisões a partir dos
dados. O desenho pode ser um PNG próprio ou um `AtlasTexture`, que aponta para
uma parte da folha dessa época. Quando uma mudança se fixa, o mesmo `Sprite2D`
recebe o desenho e o lugar da versão nova. No teste, a troca viu-se no mesmo
frame.

A cena de cada divisão tem o que nunca muda: os tiles do chão e das paredes e as
colisões. Como há um só conjunto de colisões por divisão e nenhum dado lhes
mexe, são sempre iguais nas três épocas.

O lugar de um objeto é o ponto do meio da sua base, no chão. É esse ponto que
conta para a ordenação por Y. A altura diz quantos pixels o desenho sobe a
partir dali, para um objeto poder estar em cima de uma mesa ou numa parede.

### Diagrama

```text
divisoes.tres ---> DadosDeJogo ---> Divisoes.Carregar(sala, época)
                                      |
   1. instancia a cena da sala        |  fora da árvore
   2. cria um Sprite2D por objeto
   3. pergunta a versão dos marcados ---> Estado.VersaoDe(objeto, época)
   4. esconde os já apanhados ----------> Inventario.JaApanhado(objeto)
   5. RemoveChild da sala antiga
   6. põe a textura da época em cada fonte do TileSet
   7. AddChild da sala nova, DivisaoPronta

Com a divisão aberta:
Estado --MudancaFixada--> Divisoes: repete o passo 3 só para os objetos
                          dessa mudança e troca o desenho e o lugar
```

```text
Sala (Node2D, ordenação por Y, na posição 0, 0)
|-- Chao (TileMapLayer, ZIndex -2)
|-- Paredes (TileMapLayer, ordenação por Y)
|-- Colisoes (StaticBody2D, uma forma por parede e por móvel)
+-- Objetos (Node2D, ordenação por Y)    vazio na cena, preenchido com os dados
```

### O que fica no divisoes.tres

| Classe | Campos | O que descreve |
| ---- | ---- | ---- |
| `DadosDasDivisoes` | `Conjunto`, `Tiles`, `Divisoes`, `DivisaoInicial`, `PontoInicial` | O ficheiro inteiro. `Conjunto` aponta para o `TileSet` da casa, para o validador conhecer as fontes. `DivisaoInicial` e `PontoInicial` dizem onde começa cada partida. No MVP são `sala` e `inicio` |
| `TexturaDosTiles` | `Epoca`, `Fonte`, `Textura` | A imagem que uma fonte do `TileSet` usa numa época. Vale para a casa toda |
| `DadosDaDivisao` | `Nome`, `Cena`, `Pontos`, `Portas`, `Objetos` | Uma divisão. Os pontos de chegada têm nome e lugar, e são os mesmos em todas as épocas |
| `PortaDaDivisao` | `Nome`, `Area`, `Parede`, `Destino`, `Ponto` | Uma porta. `Area` é a faixa de chão encostada à porta, e `Parede` é o lado para onde se anda para a passar. É igual em todas as épocas |
| `ObjetoDaDivisao` | `Nome`, `Especie`, `Marcado`, `Aparencias` | Um objeto. `Marcado` diz se a versão dele se pergunta ao estado do mundo |
| `AparenciaDoObjeto` | `Epoca`, `Versao`, `Presenca`, `Desenho`, `Lugar`, `Altura` | Como o objeto aparece numa época e numa versão |

As épocas disponíveis são as que têm textura para todas as fontes do `TileSet`.
No MVP são o presente e 1962. Cada objeto tem uma linha original para cada uma
delas. Se não existe nessa época, a linha diz `NaoExiste`. Assim, uma linha
esquecida é um erro e nunca passa por uma ausência.

A versão alterada só tem linha nas épocas em que a tabela de consequências a
pode pedir. São as épocas das linhas da tabela e ainda 1994, quando existir,
para o que se muda em 1962.

| Espécie | Colisão | Pode mudar de lugar ou não existir | Desenho |
| ---- | ---- | ---- | ---- |
| `Movel` | Sim, na cena | Não | Ordenado por Y |
| `Solto` | Não | Sim | Ordenado por Y |
| `Tapete` | Não | Sim | Por cima do chão e por baixo de tudo o resto, com `ZIndex` -1 |

### Exemplo: a jarra no MVP

Os números são só para mostrar a forma. Os verdadeiros escolhem-se quando se
desenhar a sala. A mesa tem a base em (320, 200).

| Época | Versão | Presença | Desenho | Lugar | Altura |
| ---- | ---- | ---- | ---- | ---- | ---- |
| Presente | Original | `Existe` | Jarra colada | (320, 201) | 21 |
| Presente | Alterada | `Existe` | Jarra inteira | (320, 201) | 21 |
| 1962 | Original | `Existe` | Jarra na ponta da mesa | (344, 201) | 21 |
| 1962 | Alterada | `Existe` | Jarra tirada da ponta | (320, 201) | 21 |

A fotografia da Teresa e do Rui tem duas linhas no presente e uma em 1962, com
`NaoExiste`.

A base da jarra fica 1 px abaixo da base da mesa, e a altura sobe também 1 px.
No teste, com as duas bases iguais, ficou à frente o que vinha depois na árvore.
Com 1 px de diferença, a jarra ficou sempre à frente da mesa.

### Quando um valor é inválido

Estas regras juntam-se às do ADR-0003, e o validador confirma-as no arranque.

| Caso | O que acontece |
| ---- | ---- |
| O presente não tem textura para uma das fontes do `TileSet` | O ficheiro é recusado e a partida não começa |
| Outra época não tem textura para uma das fontes | Essa época não fica disponível, com um erro registado. Um destino para ela é recusado |
| Falta a linha original de uma época disponível, ou a linha existe mas não tem desenho | O objeto não aparece nessa época, a colisão mantém-se e fica um erro registado |
| Falta a linha alterada que a tabela pode pedir, ou essa linha não tem desenho | Mostra-se a original e fica um erro registado |
| A linha diz `NaoExiste` | O objeto não aparece e não há erro |
| Um `Movel` tem `NaoExiste` ou lugares diferentes entre linhas | Vale o lugar da linha original do presente, o objeto existe sempre e fica um erro registado |
| Duas linhas têm a mesma época e versão | Vale a primeira e fica um erro registado |
| Uma época, versão, presença ou espécie não existe | A linha, ou o objeto, conta como em falta e fica um erro registado |
| Uma linha com `Existe` tem um lugar fora dos 640x352 px da divisão ou uma altura negativa | A linha conta como em falta e fica um erro registado. Numa linha com `NaoExiste`, o desenho, o lugar e a altura não se confirmam |
| `Marcado` não coincide com a tabela de consequências | Vale o que diz a tabela e fica um erro registado |
| Falta o `Conjunto` | O ficheiro é recusado e a partida não começa |
| Falta a `DivisaoInicial` ou o `PontoInicial`, a divisão não existe ou não tem esse ponto | O ficheiro é recusado e a partida não começa |
| O campo de um desenho aponta para um PNG que já não existe | O Godot não abre o `divisoes.tres`, por isso o ficheiro é recusado, como no ADR-0003. As regras do desenho em falta só valem para um campo vazio |
| Uma porta não tem nome, área, parede ou destino | A porta é ignorada, por isso fica fechada, e fica um erro registado |
| O destino de uma porta é uma divisão que não está nos dados | A porta fica fechada e não há erro |
| O destino existe, mas não tem o ponto de chegada da porta | A porta fica fechada e fica um erro registado |

### Contratos

```csharp
public enum Presenca { Existe = 0, NaoExiste = 1 }
public enum Especie { Movel = 0, Solto = 1, Tapete = 2 }
public enum Parede { Cima = 0, Baixo = 1, Esquerda = 2, Direita = 3 }

[GlobalClass]
public partial class AparenciaDoObjeto : Resource
{
    [Export] public Epoca Epoca { get; private set; } = (Epoca)(-1);
    [Export] public Versao Versao { get; private set; } = (Versao)(-1);
    [Export] public Presenca Presenca { get; private set; } = (Presenca)(-1);
    [Export] public Texture2D Desenho { get; private set; }
    [Export] public Vector2I Lugar { get; private set; } = new(-1, -1);
    [Export] public int Altura { get; private set; } = -1;

    public AparenciaDoObjeto() { }            // o Godot precisa deste
    // e um construtor com todos os campos, para os testes
}

[GlobalClass]
public partial class PortaDaDivisao : Resource
{
    [Export] public StringName Nome { get; private set; }
    [Export] public Rect2I Area { get; private set; } = new(-1, -1, 0, 0);
    [Export] public Parede Parede { get; private set; } = (Parede)(-1);
    [Export] public StringName Destino { get; private set; }
    [Export] public StringName Ponto { get; private set; }

    public PortaDaDivisao() { }               // o Godot precisa deste
    // e um construtor com todos os campos, para os testes
}
```

| Contrato | O que garante |
| ---- | ---- |
| `Divisoes.AreaDe(objeto)` | O retângulo do desenho que está à vista, já com a versão certa. É `null` se o objeto não existe nessa época, não tem desenho ou já foi apanhado |
| `Divisoes.PontoDeChegada(ponto)` | O mesmo lugar em todas as épocas |
| `Divisoes.PontoInicial()` | O lugar onde a Inês começa. O movimento usa-o quando `DivisaoPronta` chega com `reinicio` a `true` |
| `Divisoes.PontosDeChegada()` | Os lugares de todos os pontos da divisão aberta, pela ordem dos dados. O movimento usa o primeiro que estiver livre |
| `Divisoes.PortaEm(pes)` | A primeira porta cuja área toca no retângulo dos pés, ou `null`. Não diz se está aberta. Para isso, o movimento pergunta `Existe(porta.Destino)` |
| `Divisoes.ObjetoEm(ponto, candidatos)` | O candidato que se desenha à frente nesse ponto, ou `null`. Ganha o maior `ZIndex`, depois a base mais abaixo e por fim o último da lista. Só contam os objetos à vista |
| `Divisoes.DefinirContorno(objeto, material)` | Põe o material no objeto, ou retira-o com `null`. É ignorado se o objeto não está à vista |
| `DivisaoPronta` | Sai com as texturas, as versões e os objetos apanhados já aplicados |
| Troca com a divisão aberta | Acaba dentro da chamada de `MudancaFixada`. Não emite `DivisaoPronta` nem mexe nas colisões |

A área calcula-se com o lugar, a altura e o tamanho do desenho:

```text
área = (Lugar.X - largura / 2, Lugar.Y - Altura - altura do desenho,
        largura, altura do desenho)
```

### Regras de implementação

- Só o sistema das divisões deve escrever na `Texture` das fontes do `TileSet`, e só com a divisão nova ainda fora da árvore e a antiga já retirada.
- O `TileSet` deve ficar fora de `assets/data/`. É um recurso das cenas, e a textura dele não conta como dado de jogo.
- Todos os `TileMapLayer` da casa devem usar o mesmo `TileSet`, e nenhum deve ter colisões nele.
- As versões de um PNG devem ter o mesmo tamanho e as mesmas posições de tiles em todas as épocas.
- Os `Sprite2D` dos objetos devem ser criados pela ordem da lista, com `Centered` a `false`, a `Position` no lugar e o desenho deslocado com `Offset`.
- Um objeto em cima de outro deve ter a base 1 px abaixo da base do que o suporta.
- O `Chao` deve ter `ZIndex` -2 e os tapetes -1. Tudo o que pode tapar a Inês ou ficar tapado por ela deve ficar em 0, como a `Casa` e a Inês.
- A raiz da divisão deve ficar na posição (0, 0), para os lugares dos dados serem os da casa.
- Um objeto que não existe, sem desenho ou já apanhado deve ficar com `Visible` a `false`, e não ser libertado, porque pode aparecer quando uma mudança se fixa.
- Ao receber `MudancaFixada`, as divisões devem usar a época com que a divisão aberta foi carregada, e não a do estado do mundo, que já pode ser a do destino.
- As divisões nunca devem perguntar a versão de um objeto sem `Marcado`.
- As divisões só devem mexer no `Material` dos objetos quando a interação chama `DefinirContorno`. O shader e o momento em que aparece são da interação, que nunca recebe o `Sprite2D`.
- O `Conjunto` deve ser o mesmo `TileSet` que as cenas usam. O validador só lê as fontes dele, e a troca da textura pelas divisões é a única exceção à regra de não alterar os dados.
- Uma porta que o validador fecha por falta do ponto deve ficar com o destino vazio, numa instância nova.
- A área de uma porta não é uma colisão. A parede por trás dela continua a ser uma forma em `StaticBody2D`.
- O validador só deve comparar o `Marcado` e as linhas alteradas com a tabela de consequências depois de a tabela estar validada. O resto do `divisoes.tres` confirma-se antes, pela ordem do ADR-0003.
- Nenhum dado deve descrever colisões. A cena deve ter uma forma com o nome de cada `Movel`.
- Os objetos devem apontar para os PNG da época a que a linha diz respeito, e nunca para os originais.

## Alternativas consideradas

### Alternativa 1. Um shader que recolore a casa

- Como seria: os tiles e os objetos usavam os PNG originais, e um shader aplicava a transformação da época.
- Vantagens: havia um só PNG de cada folha, e as texturas ocupavam cerca de um terço da memória. Mudar de época era mudar um parâmetro.
- Desvantagens: só dá a base das cores. No teste, com as fórmulas do guia de arte, a diferença para os PNG foi de 2 níveis por canal no presente e em 1962 e de 6 em 1994. Os retoques à mão precisavam de máscaras ou de PNG à parte. Cada nó só tem um material, por isso o contorno amarelo tinha de ficar no mesmo shader. O material tinha de ser posto nó a nó, para não apanhar a Inês.
- Motivo da rejeição: os objetos alterados e os retocados precisam sempre de um desenho próprio. O shader só poupava memória, que não faz falta, e criava uma segunda versão das mesmas cores.

### Alternativa 2. Shader nos tiles e textura nos objetos

- Como seria: o chão e as paredes eram recoloridos pelo shader, e os objetos tinham um PNG por época.
- Vantagens: menos PNG de tiles, e o contorno ficava livre.
- Desvantagens: as mesmas cores vinham de dois sítios, e uma correção à paleta tinha de ser feita nos dois. As janelas são tiles e levam retoques à mão.
- Motivo da rejeição: tem o trabalho das duas soluções.

### Alternativa 3. Um TileSet por época

- Como seria: três ficheiros de `TileSet` iguais, cada um com as suas texturas, e a troca mudava o `TileSet` de cada camada.
- Vantagens: nenhum recurso partilhado mudava em execução.
- Desvantagens: um tile novo tinha de ser criado três vezes, pela mesma ordem. No teste, a troca demorou 1,6 ms em média, contra 1,1 ms da troca da textura.
- Motivo da rejeição: três ficheiros que têm de ser iguais acabam por ficar diferentes.

### Alternativa 4. Uma cena por época

- Como seria: cada divisão tinha três cenas, com os objetos já colocados.
- Vantagens: via-se cada época completa no editor, sem correr o jogo.
- Desvantagens: a planta e as colisões ficavam repetidas três vezes, e nada garantia que eram iguais. O desenho de cada objeto deixava de estar num ficheiro de dados.
- Motivo da rejeição: contraria as regras 2 e 4 do `divisoes-e-variantes-por-epoca.md`.

## Consequências

### Vantagens

- As cores do jogo são as dos PNG, com os retoques à mão, e o que se vê no editor de imagem é o que aparece.
- As colisões não podem mudar entre épocas, porque só há um conjunto.
- Uma época ou um objeto novo entra com linhas nos dados e sem código.
- O contorno da interação pode usar um shader sem chocar com as cores da época.
- A Inês mantém as cores originais sem nenhuma exceção no código.
- Uma linha esquecida distingue-se de um objeto que não existe.

### Desvantagens

- Cada folha tem três PNG, e corrigir o original obriga a gerar os três outra vez e a repetir os retoques.
- As texturas das épocas disponíveis ficam todas em memória, porque o `divisoes.tres` aponta para elas.
- Um objeto com várias épocas e versões tem várias linhas para preencher à mão.
- No editor, a cena da divisão mostra só os tiles do presente, sem objetos. Para ver a sala completa é preciso correr o jogo.
- O `TileSet` partilhado muda em execução, e isso é uma exceção que tem de ser respeitada.

## Riscos

- As três versões de um PNG ficarem com tamanhos diferentes e os tiles saírem trocados. Mitigação: um teste compara o tamanho das texturas de cada fonte em todas as épocas.
- Um móvel ser desenhado fora da sua forma de colisão. Mitigação: ver cada época com as formas de colisão visíveis, como já pede o ADR-0002.
- Um móvel de uma época ocupar outra área no chão. O validador só confirma o lugar, e não o que está desenhado. Mitigação: a mesma verificação à vista.
- Haver um `Movel` nos dados sem forma na cena, ou o contrário. Mitigação: um teste de integração compara os nomes.
- A troca da textura demorar mais numa máquina mais lenta. Mitigação: nas viagens o ecrã está tapado, e numa porta a época não muda, por isso a textura já é a certa e não se escreve outra vez.
- Alguém pôr um tapete como `Solto`, e ele tapar a Inês. No teste aconteceu com `ZIndex` 0. Mitigação: a espécie `Tapete` e uma captura de ecrã da sala.
- O contorno de 1 px ficar cortado na borda do desenho, ou apanhar o desenho vizinho num `AtlasTexture`. Mitigação: testar o contorno com a jarra antes de desenhar os outros objetos. Se falhar, cada desenho leva 1 px transparente à volta, que passa a contar para o tamanho que `AreaDe` devolve.

## GDD Requirements Addressed

| Documento | Requisito | Como esta decisão o cumpre |
| ---- | ---- | ---- |
| `divisoes-e-variantes-por-epoca.md` (TR-divisoes-001) | Uma planta por divisão, três versões de desenho e as mesmas colisões | Uma cena por divisão, com um só conjunto de colisões em `StaticBody2D`. As texturas dos tiles e as linhas dos objetos dão o desenho de cada época |
| `divisoes-e-variantes-por-epoca.md` (TR-divisoes-003) | Trocar objetos com a divisão aberta quando uma mudança se fixa | Ao receber `MudancaFixada`, as divisões mudam o desenho e o lugar dos `Sprite2D` dessa mudança, na mesma chamada |
| `movimento.md` (TR-movimento-005) | Passar uma porta quando os pés lhe tocam e o jogador anda na direção dela, se o destino existir | `PortaEm` dá a área, a parede e o destino. Sem destino nos dados, a porta fica fechada sem erro |
| `interacao.md` (TR-interacao-001) | O objeto da frente ganha e tem um contorno amarelo | `ObjetoEm` usa a ordem de desenho e `DefinirContorno` põe o material no objeto |

Esta decisão cumpre também o pedido do ADR-0004 de ter o chão sempre por baixo
da Inês.

## Impacto no desempenho

- CPU: no teste, trocar a textura e refazer 3 camadas de 20x11 tiles demorou 1,1 ms em média e 1,7 ms no máximo, no meu computador. Só acontece quando a época muda. A troca de um objeto é irrelevante.
- Memória: cerca de 20 MB com as três épocas, segundo o guia de arte. No MVP são duas.
- Tempo de carregamento: as texturas são lidas no arranque, com os outros dados.
- Rede: sem impacto.

## Ordem de construção

Não há código para migrar. Primeiro fazem-se as classes de dados e as regras do
validador, depois a cena da sala com os tiles e as colisões, depois os objetos
do presente e de 1962 e por fim a troca quando a mudança 1 se fixa. As linhas de
1994 entram com essa época.

O desenho e a parede de cada porta ficam na cena, e a área, a parede e o destino
ficam no `divisoes.tres`. No MVP, a porta da sala aponta para o `quarto`, que
ainda não está nos dados, por isso está fechada.

## Como confirmar que funciona

- A sala carrega no presente e em 1962 sem erros, e uma captura de cada época mostra as cores do guia de arte.
- Logo no primeiro frame a seguir a uma troca de época, os tiles já têm as cores novas.
- As formas de colisão são as mesmas antes e depois de uma viagem.
- Cada `Movel` dos dados tem uma forma com o mesmo nome na cena.
- Com a sala de 1962 aberta, fixar a mudança 1 muda o lugar da jarra no mesmo frame, sem `DivisaoPronta`, e `AreaDe` devolve a área nova.
- Fixar uma mudança sem objetos na divisão aberta não muda nada nem dá erro.
- Em 1962, a fotografia da Teresa e do Rui não aparece, `AreaDe` devolve `null` e não há erro.
- Um objeto sem a linha original de uma época disponível dá erro, e o mesmo objeto com `NaoExiste` não dá.
- Um objeto sem a linha alterada que a tabela pode pedir mostra a original, com um erro registado.
- Um destino para uma época sem texturas é recusado.
- A Inês nunca fica por baixo do chão nem de um tapete, e fica à frente ou atrás da mesa e da jarra ao mesmo tempo.
- Depois de duas idas e voltas, as texturas são outra vez as do presente.
- Na sala do MVP, `PortaEm` devolve a porta quando os pés lhe tocam, `Existe` responde que não e não há erro.
- Com o rato onde a jarra tapa a mesa, `ObjetoEm` devolve a jarra.
- O contorno vê-se inteiro num PNG próprio e num `AtlasTexture`, sem partes do desenho vizinho.
- Uma linha com `NaoExiste` e os outros campos por preencher não dá erro. Uma linha com `Existe` e a altura por preencher dá.
- Sem o `Conjunto`, a partida não começa.
- Sem a `DivisaoInicial`, ou com um `PontoInicial` que ela não tem, a partida não começa.
- O `TileSet` de cada cena é o `Conjunto` dos dados.

## Referências

- `docs/architecture/architecture.md` (Donos de cada módulo e Fronteiras entre módulos)
- `docs/architecture/adr-0002-cena-raiz-e-troca-de-divisoes.md`, que fixa a troca de divisões e as colisões
- `docs/architecture/adr-0003-formato-e-validacao-dos-dados.md`, que fixa o formato e a validação dos dados
- `docs/architecture/adr-0004-entrada-foco-pausa-e-camadas.md`, que fixa a `Casa` e a ordenação por Y
- `design/gdd/divisoes-e-variantes-por-epoca.md`, `design/gdd/estado-do-mundo.md`, `design/gdd/interacao.md` e `design/gdd/movimento.md`
- `design/art/art-bible.md` (secções 4 e 8)
- Documentação do Godot 4.7: [TileSetAtlasSource](https://docs.godotengine.org/en/4.7/classes/class_tilesetatlassource.html), [TileMapLayer](https://docs.godotengine.org/en/4.7/classes/class_tilemaplayer.html) e [CanvasItem](https://docs.godotengine.org/en/4.7/classes/class_canvasitem.html)
- Teste em C# no Godot 4.7.2 a 2026-12-28, num projeto à parte e com a janela aberta: troca da textura e do `TileSet`, shader comparado com os PNG, ordenação por Y, tapetes, objetos em cima de móveis e troca de um objeto à vista

## Status

Accepted

## Date

2026-12-28

## Last Verified

2026-12-28

## Engine Compatibility

| Field | Value |
| ---- | ---- |
| **Engine** | Godot 4.7.2 (C#, .NET 8) |
| **Domain** | Rendering |
| **Layer** | Core |
| **Knowledge Risk** | HIGH, porque o 4.7 é recente (VERSION.md). As alterações ao desenho registadas entre o 4.4 e o 4.7 não mexem no `TileSet` nem no `Sprite2D` |
| **References Consulted** | `docs/engine-reference/godot/VERSION.md`, `breaking-changes.md`, `deprecated-apis.md` e `modules/rendering.md` |
| **Post-Cutoff APIs Used** | Nenhuma |
| **Verification Required** | Já visto no 4.7.2 em C#: a textura trocada no primeiro frame, com a camada dentro e fora da árvore, o tempo da troca, a troca de um `Sprite2D` no mesmo frame, a ordenação por Y com tiles, tapetes e objetos sobre móveis, e um `.tres` com recursos dentro de recursos. Falta repetir com a sala real e no jogo exportado |

## ADR Dependencies

| Field | Value |
| ---- | ---- |
| **Depends On** | ADR-0002 (Accepted), que fixa a troca de divisões e as colisões, ADR-0003 (Accepted), que fixa o formato e a validação dos dados, e ADR-0004 (Accepted), que fixa a `Casa` e a ordenação por Y |
| **Enables** | None |
| **Blocks** | As histórias e os épicos das divisões, quando existirem, e a arte da sala, que precisa dos nomes e dos lugares dos objetos |
| **Ordering Note** | As linhas do `divisoes.tres` são validadas contra a tabela de consequências, por isso as duas têm de estar escritas antes de a sala carregar |
