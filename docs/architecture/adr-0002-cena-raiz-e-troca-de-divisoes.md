# ADR-0002: Cena raiz fixa, arranque e troca de divisões

> **Estado**: Aceite\
> **Criado**: 2026-12-28\
> **Atualizado**: 2027-01-01\
> **Arquitetura**: `docs/architecture/architecture.md`

## Resumo

O Godot liberta a cena atual quando se muda de cena, e o estado do mundo tem de
sobreviver à passagem de uma divisão para outra. Decidi nunca mudar de cena: a
cena raiz `Jogo.tscn` fica aberta até o jogo fechar, liga os sistemas por uma
ordem fixa no arranque, e só a divisão é trocada debaixo dela.

## Contexto

### O problema

A época, as mudanças, as visitas, os exames e os marcos valem para a partida
toda, mas as divisões entram e saem. É preciso decidir onde vive esse estado,
quem liga os sistemas uns aos outros, por que ordem arrancam e como se troca de
divisão. Todos os sistemas do MVP dependem disto, por isso a decisão vem antes
do código.

### Limitações

- O jogo é feito em Godot 4.7.2 com C#.
- As normas de código pedem que as referências sejam passadas a cada sistema, em vez de singletons, para os métodos públicos se poderem testar.
- Os GDD contam com avisos entre sistemas, que no Godot são sinais.
- Em C#, um sinal próprio ligado com `+=` não se desliga sozinho quando quem ouve é libertado.
- O projeto é individual e acaba no fim de fevereiro de 2027, por isso a solução tem de ser simples.

### Requisitos

- O estado do mundo sobrevive à troca de divisão.
- O aviso de reinício só sai depois de todos os sistemas estarem à escuta, incluindo quando o jogo abre.
- Uma divisão nunca se vê a meio, um segundo pedido de carregamento é recusado e há um aviso quando ela está pronta.
- No reinício, a sala só carrega depois de todos os sistemas receberem o aviso, já com o inventário vazio.
- Uma partida nova a meio de uma viagem cancela tudo e dá um só aviso de reinício concluído.

## Decisão

A cena `Jogo.tscn` é a cena principal do projeto e a única permanente. Os
sistemas são nós filhos dela e nunca saem da árvore. A divisão aberta é filha de
um nó próprio, e só o sistema das divisões a troca. Não se usa
`ChangeSceneToFile` nem nenhuma das outras formas de mudar de cena.

No arranque, o `_Ready` do Jogo chama o `Iniciar` de cada sistema, de baixo para
cima nas camadas, e passa-lhe as referências de que ele precisa. É no `Iniciar`
que cada sistema se liga aos sinais que ouve. Só no fim o Jogo pede a partida
nova. O Godot corre o `_Ready` dos filhos antes do `_Ready` do pai, o que garante
que os sistemas já existem. O que garante que já estão à escuta é a ordem dos
passos.

Os sinais são diretos. Cada sistema declara os seus, e quem ouve liga-se a quem
os emite. As chamadas vão para baixo nas camadas e os sinais vão para cima. Não
há barramento de eventos.

A troca de divisão é síncrona. A divisão antiga sai da árvore, a nova é montada
por completo e só então entra, tudo na mesma chamada, por isso nunca se vê uma
divisão a meio. Nas viagens isto acontece com o ecrã tapado. Nas portas acontece
com o ecrã à vista e tem de caber num frame.

As colisões da planta ficam em nós `StaticBody2D`, e o `TileMapLayer` serve só
para o desenho. Num teste no Godot 4.7.2, as colisões de um `TileMapLayer` só
apareceram nas consultas à física no frame seguinte, e as de um `StaticBody2D`
apareceram logo. Sem isto, quando a viagem perguntasse se um sítio está livre,
logo a seguir à troca, a resposta seria sempre que sim.

Numa partida nova, o aviso de reinício marca um carregamento pendente, e as
divisões carregam a sala no próximo `SceneTree.ProcessFrame`. O aviso de divisão
pronta diz se o carregamento foi pedido por um reinício. É assim que o movimento
sabe que tem de pôr a Inês no ponto de início, e que a viagem sabe que aquela é a
sala de que estava à espera.

### Diagrama

```text
Jogo (Jogo.tscn, permanente, liga tudo no arranque)
|-- Dados de jogo
|-- Estado do mundo             a época, as mudanças e os marcos vivem aqui
|-- Inventário
|-- Divisões
|   +-- nó da divisão aberta
|       +-- Sala                a única parte que é trocada
|-- Movimento
|-- Interação
|-- Viagem no tempo
+-- Interface, Feedback e Introdução
```

O esquema mostra quem é dono de quê. A posição exata dos nós que se desenham
depende das camadas de desenho, que ficam no ADR-0004.

### Arranque

```text
Godot abre Jogo.tscn (os filhos fazem _Ready sem dependências)
Jogo._Ready:
  1. Dados.Carregar()
  2. Estado.Iniciar(dados)
  3. Inventario.Iniciar(estado, dados)
  4. Divisoes.Iniciar(estado, inventario, dados)
  5. Movimento.Iniciar(divisoes, inventario, dados)
  6. Interacao.Iniciar(movimento, divisoes, inventario, estado, dados)
  7. Viagem.Iniciar(estado, divisoes, inventario, interacao, movimento, dados)
  8. Interface, Feedback e Introducao .Iniciar(...)
  9. Estado.NovaPartida()  -> sinal PartidaNova, com todos já à escuta
```

### Reinício

```text
Estado --PartidaNova--> Inventario esvazia
                        Divisoes marca o carregamento pendente (PodeCarregar = false)
                        Viagem cancela o que estava a fazer
ProcessFrame seguinte:  Divisoes carrega a sala no presente
Divisoes --DivisaoPronta(sala, Presente, reinicio = true)-->
                        Movimento coloca a Inês no ponto de início
                        Viagem destapa o ecrã, se estava tapado, e liberta os bloqueios
Viagem --ReinicioConcluido--> Introducao, Interface
```

Abrir o jogo segue o mesmo caminho, a partir do passo 9 do arranque.

### Contratos

| Contrato | O que garante |
| ---- | ---- |
| `Iniciar(...)` em cada sistema | Recebe as referências e liga os sinais. É chamado uma só vez, pelo Jogo ou por um teste |
| `EstadoDoMundo.NovaPartida()` | Repõe o estado inicial e emite um só `PartidaNova` |
| `Divisoes.PodeCarregar(divisao)` | `true` se a divisão existe e não há nenhum carregamento pendente nem a decorrer |
| `Divisoes.Carregar(divisao, epoca)` | Devolve `false` e não muda nada se o pedido é recusado. Se é aceite, `DivisaoPronta` sai antes de a chamada acabar. Se a época pedida for diferente da do estado do mundo, carrega a do estado do mundo e regista um erro |
| `DivisaoPronta(divisao, epoca, reinicio)` | Sai uma só vez por carregamento, com a época, as versões e as colisões já no sítio. `reinicio` é `true` só no carregamento pedido por uma partida nova |
| `ViagemNoTempo.ReinicioConcluido` | Sai uma só vez por reinício, depois de a sala estar pronta e de os bloqueios da viagem saírem |

### Regras de implementação

- `Jogo.tscn` deve ser a cena principal do projeto, e o código nunca deve chamar `ChangeSceneToFile`, `ChangeSceneToPacked`, `ChangeSceneToNode` nem `ReloadCurrentScene`.
- Nenhum sistema deve ser um autoload nem ter uma `Instance` estática.
- O `_Ready` de um sistema nunca deve usar outro sistema. Tudo o que depende de outros fica no `Iniciar`.
- A ordem dos passos do arranque nunca deve mudar sem rever este ADR. O Godot chama quem ouve um sinal pela ordem das ligações, e o movimento tem de colocar a Inês antes de a viagem dar o reinício por concluído.
- Nenhum estado da partida deve ficar num nó de dentro de uma divisão.
- Os nós de dentro de uma divisão nunca devem ligar-se a sinais dos sistemas permanentes. É o sistema das divisões que ouve o estado do mundo e atualiza os objetos da divisão aberta.
- A divisão antiga deve sair com `RemoveChild` e só depois `QueueFree`. Só com `QueueFree` continua na árvore e a colidir até ao fim do frame.
- A divisão nova deve entrar na árvore só depois de ter a época, as versões e os objetos já apanhados aplicados.
- As colisões da planta devem ficar em `StaticBody2D`, nunca na camada de física de um `TileMapLayer`.
- O carregamento do reinício deve usar uma ligação única a `SceneTree.ProcessFrame`, nunca `CallDeferred`, que ainda corre no mesmo frame. Se chegar outro reinício antes disso, o carregamento pendente continua a ser um só.
- Há um carregamento a decorrer desde `PartidaNova` até ao `DivisaoPronta` desse reinício, e durante a própria chamada a `Carregar`. O estado deve passar a pronto antes de o aviso sair.
- Um carregamento interrompido por uma partida nova nunca deve emitir `DivisaoPronta`.
- `Carregar` nunca deve ser chamado de dentro de um sinal de colisão, como `body_entered`, porque o Godot não deixa mudar a física nesse momento. O movimento deteta as portas no `_PhysicsProcess`.
- Quem chama `Carregar` deve já estar à espera de `DivisaoPronta`, porque o aviso sai durante a chamada.
- Ao receber `PartidaNova`, a viagem deve parar os seus `Tween` e nunca mais escrever no estado do mundo nem emitir `Chegada` por essa viagem.

## Alternativas consideradas

### Alternativa 1. Autoloads

- Como seria: o estado do mundo e os outros sistemas eram autoloads, que o Godot cria antes da cena principal e que ficam sempre na árvore.
- Vantagens: é a solução que a documentação do Godot indica para guardar estado entre cenas, e qualquer código chega a eles sem receber referências.
- Desvantagens: são globais, por isso as dependências ficam escondidas e os testes não podem criar cada sistema sozinho com facilidade. O aviso de reinício também teria de esperar pela cena principal, que só entra depois deles.
- Motivo da rejeição: contraria a norma de passar as referências em vez de usar singletons, e complica o arranque que o estado do mundo exige.

### Alternativa 2. Mudar de cena com ChangeSceneToFile

- Como seria: cada divisão era uma cena principal, e passar uma porta ou viajar mudava de cena.
- Vantagens: já vem no motor, e o Godot trata de libertar a cena antiga.
- Desvantagens: tudo o que está na cena é libertado, por isso o estado, o inventário e a cobertura do ecrã teriam de viver noutro sítio, ou seja, em autoloads. A cena nova só entra no fim do frame, e os sinais teriam de ser ligados outra vez em cada troca.
- Motivo da rejeição: não resolve o problema do estado e leva de volta à alternativa 1.

### Alternativa 3. Classes C# sem Node

- Como seria: o estado do mundo era uma classe C# normal, com eventos de C#, guardada por quem precisasse dela.
- Vantagens: testa-se sem o motor e não depende da árvore de cenas.
- Desvantagens: ficavam duas formas de avisar no mesmo jogo, os eventos de C# e os sinais do Godot, e os GDD contam com sinais.
- Motivo da rejeição: a vantagem é pequena, porque um `Node` também se cria nos testes sem estar na árvore. Uma peça sem sinais para outros sistemas, como o `ConjuntoDeBloqueios`, pode continuar a ser uma classe normal.

### Alternativa 4. Barramento de eventos

- Como seria: um objeto central recebia todos os avisos, e cada sistema ouvia os que lhe interessavam sem conhecer quem os emite.
- Vantagens: os sistemas ficavam menos ligados entre si, e era fácil acrescentar quem ouve.
- Desvantagens: deixava de se ver no código quem ouve o quê e por que ordem, e o barramento seria mais um objeto global.
- Motivo da rejeição: são cerca de dez sistemas com ligações conhecidas, e a ordem dos avisos importa no arranque e no reinício.

## Consequências

### Vantagens

- O estado sobrevive à troca de divisão sem código próprio para isso.
- As dependências de cada sistema veem-se na assinatura do `Iniciar`.
- Os testes podem criar cada sistema sozinho e dar-lhe só o que ele usa.
- Abrir o jogo e começar uma partida nova seguem o mesmo caminho, por isso há um só para testar.
- Como a troca é síncrona, não há estados intermédios para tratar durante o carregamento.

### Desvantagens

- O Jogo conhece todos os sistemas, e cada sistema novo obriga a mexer no arranque.
- As referências têm de ser passadas à mão, e a ordem do arranque tem de ser respeitada.
- Um carregamento lento faz parar a imagem, e nas portas isso nota-se.
- As colisões são desenhadas à parte do `TileMapLayer`, o que dá mais trabalho em cada divisão. É feito uma só vez por divisão, porque as colisões são iguais nas três épocas.
- Uma divisão não funciona sozinha quando se corre só a cena dela no editor. Para a testar, é preciso correr `Jogo.tscn`.

## Riscos

- A troca numa porta não caber num frame. Mitigação: medir quando houver duas divisões, no vertical slice. As cenas já são lidas no arranque (ADR-0003), por isso na porta só se instanciam. Se mesmo assim não couber, as divisões passam a ser instanciadas no arranque e ficam fora da árvore até serem precisas.
- Um sistema ligar-se a um sinal fora do `Iniciar` e perder o primeiro aviso. Mitigação: um teste de arranque que confirma que todos receberam `PartidaNova`.
- Um nó de uma divisão ligar-se a um sistema permanente e ser chamado depois de libertado. Mitigação: a regra de implementação e a revisão do código.
- As colisões e o desenho de uma divisão ficarem desencontrados. Mitigação: ver a divisão com as formas de colisão visíveis antes de a dar por terminada.
- Alguém chamar `Carregar` durante um reinício pendente. Mitigação: o pedido é recusado, e quem o fez recebe `false`.
- Começar uma partida nova durante o fade de entrada de outro reinício. Mitigação: a viagem volta a tapar o ecrã e espera pela sala nova, e só dá um aviso de reinício concluído.

## GDD Requirements Addressed

| Documento | Requisito | Como esta decisão o cumpre |
| ---- | ---- | ---- |
| `estado-do-mundo.md` (TR-mundo-001) | A época, as 4 mudanças com 3 valores, as visitas, os exames e os marcos sobrevivem à troca de divisão | O estado do mundo é filho da cena raiz e nunca sai da árvore |
| `estado-do-mundo.md` (TR-mundo-004) | O aviso de reinício só sai depois de todos os sistemas estarem à escuta | `NovaPartida` é o último passo do arranque, depois de todos os `Iniciar` |
| `divisoes-e-variantes-por-epoca.md` (TR-divisoes-002) | Carregar sem se ver a meio, recusar um segundo pedido e avisar quando está pronta | A troca é síncrona, `Carregar` devolve `false` com outro carregamento pendente ou a decorrer, e `DivisaoPronta` só sai no fim |
| `divisoes-e-variantes-por-epoca.md` (TR-divisoes-004) | No reinício, carregar a sala só depois de todos receberem o aviso | O carregamento fica pendente até ao próximo `SceneTree.ProcessFrame`, que pode ainda ser no mesmo frame |
| `viagem-no-tempo.md` (TR-viagem-004) | Uma partida nova a meio de uma viagem cancela tudo e dá um só reinício concluído | A viagem cancela ao receber `PartidaNova`, espera pelo `DivisaoPronta` com `reinicio` a `true` e só então emite `ReinicioConcluido` |

O parâmetro `reinicio` cumpre também a regra 8 do `movimento.md`, em que são as
divisões que dão o ponto de início numa partida nova.

## Impacto no desempenho

- CPU: os sinais e as chamadas diretas têm um custo irrelevante. O único pico é a troca de divisão.
- Memória: há uma só divisão na árvore de cada vez. Os sistemas permanentes ocupam pouco.
- Tempo de carregamento: nas viagens, o ecrã fica tapado até a divisão estar pronta. Nas portas, a troca tem de caber num frame, ou seja, 16,6 ms a 60 imagens por segundo.
- Rede: sem impacto.

## Ordem de construção

Não há código para migrar. Primeiro faz-se `Jogo.tscn` com o estado do mundo e o
arranque, depois as divisões com a sala, depois o movimento e a interação e por
fim a viagem no tempo. Cada sistema entra no arranque quando é feito, na posição
indicada na lista.

## Como confirmar que funciona

- Um teste muda o estado, troca de divisão e confirma que a época, as mudanças, as visitas, os exames e os marcos são os mesmos.
- Um teste abre `Jogo.tscn` e confirma que todos os sistemas que ouvem `PartidaNova` a receberam uma vez, e que sai um só `ReinicioConcluido`.
- Um pedido de carregamento entre `PartidaNova` e `DivisaoPronta` devolve `false`, e a sala do reinício carrega na mesma.
- No reinício, o inventário já está vazio quando a sala começa a carregar, e a fotografia volta a estar no lugar.
- Duas partidas novas seguidas no mesmo frame dão um só carregamento.
- Logo a seguir a `DivisaoPronta`, perguntar se um sítio em cima de um móvel está livre devolve que não.
- Num regresso à sala do presente a Inês fica no mesmo sítio, e numa partida nova vai para o ponto de início.
- Uma partida nova em cada fase de uma viagem, incluindo os dois fades, não dá aviso de chegada e dá um só reinício concluído.
- Uma pesquisa no projeto do jogo não encontra autoloads nem chamadas para mudar de cena.
- No vertical slice, medir a troca numa porta e confirmar que cabe em 16,6 ms.

## Referências

- `docs/architecture/architecture.md` (Estado entre divisões, Arranque e Comunicação entre sistemas)
- `docs/architecture/adr-0001-arquitetura-tres-camadas.md`, que trata dos pedidos HTTP e do regresso à thread principal
- `design/gdd/estado-do-mundo.md`, `design/gdd/divisoes-e-variantes-por-epoca.md`, `design/gdd/viagem-no-tempo.md`, `design/gdd/movimento.md` e `design/gdd/inventario.md`
- Documentação do Godot 4.7: [autoloads](https://docs.godotengine.org/en/4.7/tutorials/scripting/singletons_autoload.html), [SceneTree](https://docs.godotengine.org/en/4.7/classes/class_scenetree.html) e [sinais em C#](https://docs.godotengine.org/en/4.7/tutorials/scripting/c_sharp/c_sharp_signals.html)
- Teste no Godot 4.7.2 a 2026-12-28, num projeto à parte: ordem do `_Ready`, momento do `CallDeferred` e do `ProcessFrame`, e colisões logo a seguir a trocar nós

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
| **Domain** | Core |
| **Layer** | Foundation |
| **Knowledge Risk** | HIGH, porque o 4.7 é recente (VERSION.md). As APIs usadas aqui não têm alterações listadas nos guias de migração do 4.4 ao 4.7 |
| **References Consulted** | `docs/engine-reference/godot/VERSION.md`, `breaking-changes.md`, `deprecated-apis.md`, `modules/core.md` e `modules/scripting.md` |
| **Post-Cutoff APIs Used** | Nenhuma |
| **Verification Required** | Já visto no 4.7.2, com um teste em GDScript: a ordem do `_Ready`, o `CallDeferred` no mesmo frame, o `ProcessFrame` com o jogo em pausa e as colisões logo a seguir à troca. Falta repetir em C# com a sala real, confirmar que os sinais chegam pela ordem das ligações e medir a troca numa porta |

## ADR Dependencies

| Field | Value |
| ---- | ---- |
| **Depends On** | None |
| **Enables** | ADR-0003 (formato dos dados), ADR-0004 (entrada, foco, pausa e camadas de desenho), ADR-0005 (versões das divisões por época) e ADR-0006 (gravação) |
| **Blocks** | As histórias e os épicos de todos os sistemas do MVP, quando existirem |
| **Ordering Note** | O ADR-0005 tem de respeitar a regra das colisões em `StaticBody2D` |
