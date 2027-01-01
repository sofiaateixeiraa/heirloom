# Control Manifest

> **Engine**: Godot 4.7.2 (C#, .NET 8)\
> **Last Updated**: 2027-01-01\
> **Manifest Version**: 2027-01-01\
> **ADRs Covered**: ADR-0001, ADR-0002, ADR-0003, ADR-0004, ADR-0005\
> **Status**: Active

Regras rápidas para programar, tiradas dos ADR aceites, das preferências técnicas e da referência do motor. O porquê de cada regra está no ADR indicado. Quando um ADR mudar, este ficheiro também tem de ser atualizado.

## Foundation Layer Rules

Aplica-se a: estado do mundo, Jogo e arranque, dados de jogo, cliente da API.

### Required Patterns

- Três camadas: o jogo apresenta, a API em ASP.NET Core Web API tem a lógica de negócio e o SQL Server guarda os dados. O jogo só fala com a API, por HTTP e JSON, e só a API fala com a base de dados. (ADR-0001)
- As percentagens são calculadas pela consulta de `database/percentagens.sql` e o jogo só as mostra. (ADR-0001)
- Cada escolha é enviada logo que é feita, uma chamada por escolha. (ADR-0001)
- O ID anónimo é um GUID criado na primeira abertura e fica num ficheiro à parte dos saves. O ID da partida é um GUID criado pelo jogo e fica no save. (ADR-0001)
- Cada pedido que grava dados é escrito num ficheiro local em JSON antes de ser enviado. Os pedidos seguem pela ordem em que foram feitos, e o envio repete-se na escolha seguinte e quando o jogo abre. (ADR-0001)
- A API não tem autenticação. Aceita só escolhas e opções do catálogo, uma resposta por escolha em cada partida, e limita os pedidos por origem. (ADR-0001)
- A API oferece `POST /api/partidas`, `POST /api/partidas/{idPartida}/respostas`, `POST /api/partidas/{idPartida}/fim` e `GET /api/escolhas/{idEscolha}/percentagens`, com os números de `database/dados_iniciais.sql`. (ADR-0001)
- `Jogo.tscn` é a única cena permanente. Os sistemas são nós filhos dela e nunca saem da árvore. (ADR-0002)
- No arranque, o `_Ready` do Jogo chama o `Iniciar` de cada sistema, de baixo para cima nas camadas, liga os sinais aí e só no fim pede a partida nova. (ADR-0002)
- Sinais diretos: as chamadas descem nas camadas e os sinais sobem. (ADR-0002)
- Cada ficheiro de dados é um `.tres` em `assets/data/`, com uma classe C# própria que herda de `Resource` e tem `[GlobalClass]`. Ícones, cenas e tema são referências diretas, nunca caminhos em texto. (ADR-0003)
- `DadosDeJogo.Carregar` lê todos os ficheiros uma vez, no arranque, valida-os e guarda só o que foi aceite. `ValidadorDeDados` é uma classe C# sem `Node`, que não lê ficheiros nem escreve na consola. (ADR-0003)
- O validador junta todos os erros e avisos, cada um com ficheiro, elemento, campo e valor. Se a partida não começa, o jogador vê "Não foi possível abrir os dados do jogo.". O que fazer com cada valor inválido está na tabela dos ADR-0003 e ADR-0005. (ADR-0003)
- A cadeia de ligação da API deve ficar fora do repositório, em `dotnet user-secrets` ou numa variável de ambiente. (ADR-0001)
- Os pedidos HTTP do jogo devem ser assíncronos, com tempo limite, e nunca podem bloquear o ciclo do jogo. O valor inicial do tempo limite é 3 segundos e é um valor de configuração. (ADR-0001)
- Um pedido só deve sair do ficheiro local quando a API responde 200, 201, 409 ou 400. O 409 quer dizer que a escolha já estava guardada, e o 400 nunca vai ser aceite, por isso não vale a pena repetir. Com um 404, o jogo deve registar a partida e repetir. Em todos os outros casos o pedido fica no ficheiro. (ADR-0001)
- O ficheiro dos pedidos por enviar deve ficar à parte dos saves. Se estiver estragado, o jogo deve começar um novo e continuar. (ADR-0001)
- O endereço da API deve estar num ficheiro de configuração, nunca no código. (ADR-0001)
- O jogo deve usar uma só instância de `System.Net.Http.HttpClient` para todos os pedidos, com `PooledConnectionLifetime` definido. (ADR-0001)
- Os pedidos devem começar na thread principal, com `await` simples. Assim o código a seguir ao `await` volta à thread principal e pode mexer em nós e sinais. Com `ConfigureAwait(false)` ou `Task.Run` isso deixa de ser verdade, e é preciso usar `CallDeferred`. (ADR-0001)
- O cliente deve tratar `HttpRequestException` (servidor desligado) e `OperationCanceledException` (tempo limite), e nenhuma exceção pode ficar por tratar. (ADR-0001)
- Os pedidos a meio devem ser cancelados quando o jogo fecha, e uma resposta atrasada nunca deve mexer num nó que já foi libertado. (ADR-0001)
- O cálculo das percentagens deve ser feito na base de dados e nunca no jogo. (ADR-0001)
- O ID do jogador deve ser um GUID aleatório, sem qualquer dado pessoal, e a API não deve gravar endereços IP. (ADR-0001)
- O acesso aos dados deve ficar atrás de interfaces na API, para a lógica se poder testar sem a base de dados. (ADR-0001)
- No jogo, só o `Carregar` deve chamar `Usar`. Fora dele, só os testes, e uma só vez por cada `DadosDeJogo`. (ADR-0003)
- A mensagem de erro deve ser um nó simples de `Jogo.tscn`, sem usar o `estilo.tres`, que também pode ter falhado. (ADR-0003)
- A mensagem de erro faz-se depois do teste do MVP. Até lá, com dados recusados, a partida não começa e os erros só aparecem na consola. (ADR-0003)
- Cada campo obrigatório deve ter um valor por omissão inválido. Um valor de partida do GDD nunca deve ficar escrito na classe, só no ficheiro. (ADR-0003)
- As propriedades devem ter `private set`, e os dados nunca devem ser alterados depois de validados. (ADR-0003)
- As listas devem ser copiadas para coleções do .NET e expostas como `IReadOnlyList`. Um `Godot.Collections.Array` exposto deixa acrescentar elementos. (ADR-0003)
- Um valor corrigido deve ficar numa instância nova, nunca no recurso que o Godot guardou em memória. (ADR-0003)
- As épocas e os tipos devem ser confirmados com `Enum.IsDefined`, porque o Godot aceita qualquer número. (ADR-0003)
- O validador deve contar com elementos `null` nas listas e com nomes `null` ou vazios. Um `StringName` por preencher é `null` em C#, e uma exceção a meio do `Carregar` impediria a mensagem de erro. (ADR-0003)
- As referências entre ficheiros devem ser confirmadas depois de todos serem lidos, por esta ordem: objetos, divisões, tabela, destinos e interação. (ADR-0003)
- A leitura deve usar `ResourceLoader.Load(caminho) as Tipo` e testar `null`. A forma genérica lança uma exceção quando o tipo é outro. (ADR-0003)
- Cada classe deve ter um ficheiro com o mesmo nome, em maiúsculas e minúsculas. Os ficheiros de dados usam minúsculas e `_`. (ADR-0003)
- Os `.tres` devem ser editados no inspetor e não num editor de texto, depois de compilar o projeto, porque os campos novos só aparecem depois disso. (ADR-0003)
- A exportação deve incluir a pasta `assets/data/`. Os caminhos só existem no código, e o Godot não sabe que são precisos. (ADR-0003)
- Os limites de cada número devem ficar no validador, com o nome do GDD de onde vêm. (ADR-0003)
- O número de uma mudança só deve mudar juntamente com `database/dados_iniciais.sql`. (ADR-0003)
- As definições da janela devem ficar escritas no `project.godot`. Sem elas, o Godot 4.7.2 usa 1152x648 e não amplia a imagem. (ADR-0004)
- A casa desenha-se na camada 0 com ordenação por Y e o resto em `CanvasLayer` de 1 a 8, com os números em `CamadasDeDesenho`. A mensagem de erro fica na 8, por cima de tudo, e fica com os cliques. (ADR-0004)
- A `Casa`, o nó da divisão aberta e a raiz de cada divisão devem ser `Node2D` com `YSortEnabled`, sem nenhum `Node` simples pelo meio. (ADR-0004)
- W, A, S, D e setas identificam-se por `PhysicalKeycode`. I, Tab, Enter e Esc identificam-se por `Keycode`. (ADR-0004)
- As teclas de andar devem estar no mapa de entrada do projeto com `PhysicalKeycode`, e as setas devem estar nas mesmas ações que o WASD. As folhas devem ter ações próprias, e nunca usar as `ui_*` do Godot. (ADR-0004)
- Cada folha que fica com os cliques deve ter um fundo transparente do tamanho do ecrã com `MouseFilter` a `Stop`, para um clique fora dela não chegar à casa. (ADR-0004)
- O validador só deve comparar o `Marcado` e as linhas alteradas com a tabela de consequências depois de a tabela estar validada. O resto do `divisoes.tres` confirma-se antes, pela ordem do ADR-0003. (ADR-0005)

### Forbidden Approaches

- Nunca ligar o jogo diretamente à base de dados, porque a cadeia de ligação ia dentro do jogo. (ADR-0001)
- Nunca trocar a API por um SQLite local, porque deixa de haver percentagens de jogadores. (ADR-0001)
- Não usar PostgreSQL, porque obrigava a reescrever os scripts já testados. (ADR-0001)
- Não usar o nó `HTTPRequest`, porque trata um pedido de cada vez e prende o código à árvore. (ADR-0001)
- Não usar SQLite para os pedidos por enviar, porque um ficheiro JSON chega. (ADR-0001)
- Nunca usar autoloads para sistemas, porque escondem as dependências e complicam o arranque e os testes. (ADR-0002)
- Nunca mudar de cena com `ChangeSceneToFile`, porque liberta o estado e os sistemas. (ADR-0002)
- Não usar classes C# sem `Node` com eventos de C# para sistemas que avisam outros, porque ficavam duas formas de avisar. `ConjuntoDeBloqueios` pode ser uma classe normal. (ADR-0002)
- Nunca usar um barramento de eventos, porque deixa de se ver quem ouve o quê e por que ordem. (ADR-0002)
- Não usar JSON para os dados do jogo, nem com `System.Text.Json` nem com a classe `Json` do Godot. (ADR-0003)
- Nunca escrever valores de jogo como constantes no código, porque os dados ficam em ficheiros. (ADR-0003)
- O jogo nunca deve abrir uma ligação à base de dados nem conter uma cadeia de ligação, um utilizador ou uma palavra-passe. (ADR-0001)
- Uma falha da API nunca deve interromper o jogo nem mostrar um erro ao jogador, só "estatísticas indisponíveis". (ADR-0001)
- A API nunca deve confiar no que recebe e deve validar todos os pedidos. (ADR-0001)
- `Jogo.tscn` deve ser a cena principal do projeto, e o código nunca deve chamar `ChangeSceneToFile`, `ChangeSceneToPacked`, `ChangeSceneToNode` nem `ReloadCurrentScene`. (ADR-0002)
- Nenhum sistema deve ser um autoload nem ter uma `Instance` estática. (ADR-0002)
- O `_Ready` de um sistema nunca deve usar outro sistema. Tudo o que depende de outros fica no `Iniciar`. (ADR-0002)
- A ordem dos passos do arranque nunca deve mudar sem rever o ADR-0002. O Godot chama quem ouve um sinal pela ordem das ligações, e o movimento tem de colocar a Inês antes de a viagem dar o reinício por concluído. (ADR-0002)
- Nenhum estado da partida deve ficar num nó de dentro de uma divisão. (ADR-0002)
- Só o `DadosDeJogo` deve ler ficheiros de `assets/data/`, e só dentro do `Carregar`. (ADR-0003)
- Se o `Carregar` devolver `false`, o Jogo nunca deve chamar o `Iniciar` de nenhum sistema nem `NovaPartida`. (ADR-0003)
- Os caminhos devem ser constantes. O código nunca deve ler um `.tres` com `FileAccess` nem percorrer a pasta, porque a exportação converte por omissão os ficheiros para binário. (ADR-0003)
- Nenhuma cena deve apontar diretamente para um `.tres` de `assets/data/`, porque assim os dados não passavam pela validação. (ADR-0003)
- Nenhum `Control` do jogo deve ter `FocusMode` diferente de `None`, e o código nunca deve chamar `GrabFocus`. (ADR-0004)
- Os eventos devem ser distinguidos pelo tipo, como `InputEventKey`, e nunca por `Device == 0`. (ADR-0004)

### Performance Guardrails

- Pedidos HTTP com tempo limite inicial de 3 segundos, num valor de configuração. O jogo nunca espera pela API para começar nem para mudar de cena. (ADR-0001)
- A validação dos dados corre uma só vez, no arranque. Passar uma porta não lê a cena do disco. (ADR-0003)

## Core Layer Rules

Aplica-se a: divisões e variantes, movimento, interação, inventário.

### Required Patterns

- Os sistemas recebem o `DadosDeJogo` no `Iniciar` e só leem. (ADR-0003)
- A troca de divisão é síncrona, na mesma chamada, e nunca se vê uma divisão a meio. (ADR-0002)
- A entrada passa por `_Input` (confirmação e inventário), depois pela interface (`MouseFilter` a `Stop`) e por fim por `_UnhandledInput` (pausa e interação). (ADR-0004)
- O movimento lê as teclas com `Input.GetVector` no `_PhysicsProcess` e para com um bloqueio com nome. `Bloquear(quem)` e `Libertar(quem)` são a única forma de parar a Inês, os cliques na casa e a abertura do inventário. (ADR-0004)
- As folhas não usam o foco do Godot. A seleção é uma variável da folha. (ADR-0004)
- W, A, S, D e setas identificam-se por `PhysicalKeycode`. I, Tab, Enter e Esc identificam-se por `Keycode`. (ADR-0004)
- A casa desenha-se na camada 0 com ordenação por Y e o resto em `CanvasLayer` de 1 a 8, com os números em `CamadasDeDesenho`. Inventário 4, etiqueta 3, confirmação 6. (ADR-0004)
- Inventário e interação são `Pausable`. A janela de confirmação é `Always`. (ADR-0004)
- As cores de cada época vêm dos PNG. Há um só `TileSet`, e ao carregar muda só a textura das fontes, com a divisão nova fora da árvore. (ADR-0005)
- Cada objeto é um `Sprite2D` criado a partir dos dados, com o lugar no meio da base. A cena da divisão tem só os tiles e as colisões, iguais em todas as épocas. (ADR-0005)
- A divisão antiga deve sair com `RemoveChild` e só depois `QueueFree`. Só com `QueueFree` continua na árvore e a colidir até ao fim do frame. (ADR-0002)
- A divisão nova deve entrar na árvore só depois de ter a época, as versões e os objetos já apanhados aplicados. (ADR-0002)
- As colisões da planta devem ficar em `StaticBody2D`, nunca na camada de física de um `TileMapLayer`. (ADR-0002)
- O carregamento do reinício deve usar uma ligação única a `SceneTree.ProcessFrame`, nunca `CallDeferred`, que ainda corre no mesmo frame. Se chegar outro reinício antes disso, o carregamento pendente continua a ser um só. (ADR-0002)
- Há um carregamento a decorrer desde `PartidaNova` até ao `DivisaoPronta` desse reinício, e durante a própria chamada a `Carregar`. O estado deve passar a pronto antes de o aviso sair. (ADR-0002)
- `Divisoes.Carregar` deve usar a época do estado do mundo. Se a época pedida for diferente, deve carregar a do estado do mundo e registar um erro. (ADR-0002)
- Quem chama `Carregar` deve já estar à espera de `DivisaoPronta`, porque o aviso sai durante a chamada. (ADR-0002)
- A confirmação e o inventário devem tratar as teclas em `_Input` e marcá-las com `SetInputAsHandled`. A pausa e a interação devem usar só `_UnhandledInput`. (ADR-0004)
- O inventário deve marcar o I e o Tab como tratados mesmo quando está bloqueado e não abre. (ADR-0004)
- A interação deve ficar depois do inventário na árvore. O Godot entrega o `_Input` de baixo para cima na árvore, e o número da camada não conta para isso. (ADR-0004)
- Cada folha que fica com os cliques deve ter um fundo transparente do tamanho do ecrã com `MouseFilter` a `Stop`, para um clique fora dela não chegar à casa. (ADR-0004)
- Uma opção deve ser escolhida quando o botão do rato é carregado, e nunca com o segundo clique de um duplo clique (`DoubleClick`). (ADR-0004)
- As ações devem ser lidas com `IsActionPressed` no evento, que ignora as repetições de uma tecla mantida. (ADR-0004)
- As teclas de andar devem estar no mapa de entrada do projeto com `PhysicalKeycode`, e as setas devem estar nas mesmas ações que o WASD. As folhas devem ter ações próprias, e nunca usar as `ui_*` do Godot. (ADR-0004)
- Só a interface deve escrever em `SceneTree.Paused`. (ADR-0004)
- A interação deve apagar o contorno e repor o cursor no momento em que é bloqueada, e não no `_Process` seguinte, que já não corre com o jogo parado. (ADR-0004)
- Quando a confirmação abre, a etiqueta deve desaparecer logo, sem animação, porque um `Tween` dela não correria com a pausa aberta. (ADR-0004)
- Os `Tween` devem ser criados com o `CreateTween` do nó que animam, e nunca com o da `SceneTree`, porque esses param com a pausa mesmo quando animam um nó `Always`. (ADR-0004)
- As contagens de tempo devem usar um nó `Timer` ou o `_Process`. `SceneTree.CreateTimer` continua a contar com o jogo parado, se não se disser o contrário. (ADR-0004)
- A introdução e a interação devem ouvir `NotificationApplicationFocusOut` e `NotificationApplicationFocusIn`. Sem foco, o contorno não deve voltar a aparecer. (ADR-0004)
- A interação deve ouvir também `NotificationWMMouseExit`. Quando o rato sai da janela do jogo, deve apagar o contorno e repor o cursor. (ADR-0004)
- A interação deve ampliar as imagens do cursor e o ponto do clique pela escala inteira da janela, com `Image.Resize` e `Nearest`, antes de chamar `Input.SetCustomMouseCursor`. Deve repetir isto quando a janela muda de tamanho (`SizeChanged`). A escala é o menor valor entre a largura a dividir por 640 e a altura a dividir por 360, arredondado para baixo e nunca menor do que 1. (ADR-0004)
- A `Casa`, o nó da divisão aberta e a raiz de cada divisão devem ser `Node2D` com `YSortEnabled`, sem nenhum `Node` simples pelo meio. (ADR-0004)
- As Divisões e o Movimento devem receber os seus nós da `Casa` por `[Export]`, ligados em `Jogo.tscn`. A assinatura do `Iniciar` do ADR-0002 não muda. (ADR-0004)
- Só o sistema das divisões deve escrever na `Texture` das fontes do `TileSet`, e só com a divisão nova ainda fora da árvore e a antiga já retirada. (ADR-0005)
- O `TileSet` deve ficar fora de `assets/data/`. É um recurso das cenas, e a textura dele não conta como dado de jogo. (ADR-0005)
- Todos os `TileMapLayer` da casa devem usar o mesmo `TileSet`, e nenhum deve ter colisões nele. (ADR-0005)
- As versões de um PNG devem ter o mesmo tamanho e as mesmas posições de tiles em todas as épocas. (ADR-0005)
- Os `Sprite2D` dos objetos devem ser criados pela ordem da lista, com `Centered` a `false`, a `Position` no lugar e o desenho deslocado com `Offset`. (ADR-0005)
- Um objeto em cima de outro deve ter a base 1 px abaixo da base do que o suporta. (ADR-0005)
- O `Chao` deve ter `ZIndex` -2 e os tapetes -1. Tudo o que pode tapar a Inês ou ficar tapado por ela deve ficar em 0, como a `Casa` e a Inês. (ADR-0005)
- A raiz da divisão deve ficar na posição (0, 0), para os lugares dos dados serem os da casa. (ADR-0005)
- Um objeto que não existe, sem desenho ou já apanhado deve ficar com `Visible` a `false`, e não ser libertado, porque pode aparecer quando uma mudança se fixa. (ADR-0005)
- Ao receber `MudancaFixada`, as divisões devem usar a época com que a divisão aberta foi carregada, e não a do estado do mundo, que já pode ser a do destino. (ADR-0005)
- O `Conjunto` deve ser o mesmo `TileSet` que as cenas usam. O validador só lê as fontes dele, e a troca da textura pelas divisões é a única exceção à regra de não alterar os dados. (ADR-0005)
- Uma porta que o validador fecha por falta do ponto deve ficar com o destino vazio, numa instância nova. (ADR-0005)
- A área de uma porta não é uma colisão. A parede por trás dela continua a ser uma forma em `StaticBody2D`. (ADR-0005)
- Os objetos devem apontar para os PNG da época a que a linha diz respeito, e nunca para os originais. (ADR-0005)

### Forbidden Approaches

- Nunca centralizar a entrada num gestor, porque a ordem de entrada do Godot já resolve os casos. (ADR-0004)
- Nunca usar o foco do Godot nas folhas, porque o rato e o teclado têm focos separados e o Tab é desviado. (ADR-0004)
- Nunca recolorir a casa com um shader, nem só os tiles, porque os retoques precisam de desenho próprio. (ADR-0005)
- Nunca criar um `TileSet` por época, porque três ficheiros iguais acabam diferentes. (ADR-0005)
- Nunca criar uma cena por época, porque a planta e as colisões ficavam repetidas. (ADR-0005)
- Nenhum sistema deve ser um autoload nem ter uma `Instance` estática. (ADR-0002)
- O `_Ready` de um sistema nunca deve usar outro sistema. Tudo o que depende de outros fica no `Iniciar`. (ADR-0002)
- Nenhum estado da partida deve ficar num nó de dentro de uma divisão. (ADR-0002)
- Os nós de dentro de uma divisão nunca devem ligar-se a sinais dos sistemas permanentes. É o sistema das divisões que ouve o estado do mundo e atualiza os objetos da divisão aberta. (ADR-0002)
- Um carregamento interrompido por uma partida nova nunca deve emitir `DivisaoPronta`. (ADR-0002)
- `Carregar` nunca deve ser chamado de dentro de um sinal de colisão, como `body_entered`, porque o Godot não deixa mudar a física nesse momento. O movimento deteta as portas no `_PhysicsProcess`. (ADR-0002)
- Nenhum sistema deve contar com o consumo de uma tecla para parar a Inês. Quem abre uma folha deve pedir o bloqueio do movimento. O inventário é a exceção, porque o movimento já pergunta se ele está aberto. (ADR-0004)
- Nenhum `Control` do jogo deve ter `FocusMode` diferente de `None`, e o código nunca deve chamar `GrabFocus`. (ADR-0004)
- Os eventos devem ser distinguidos pelo tipo, como `InputEventKey`, e nunca por `Device == 0`. (ADR-0004)
- Enquanto o `Iniciar` de um sistema não for chamado, ele não deve tratar a entrada nem contar tempo, porque o arranque pode parar no passo 1. (ADR-0004)
- As divisões nunca devem perguntar a versão de um objeto sem `Marcado`. (ADR-0005)
- As divisões só devem mexer no `Material` dos objetos quando a interação chama `DefinirContorno`. O shader e o momento em que aparece são da interação, que nunca recebe o `Sprite2D`. (ADR-0005)
- Nenhum dado deve descrever colisões. A cena deve ter uma forma com o nome de cada `Movel`. (ADR-0005)
- A Inês nunca deve usar o `MotionMode` `Floating`, porque a acelera ao deslizar nas paredes, de 85 para 118 px/s. Fica o valor por omissão do `CharacterBody2D`, `Grounded`. (`architecture.md`)

### Performance Guardrails

- A troca de divisão numa porta cabe num frame, 16,6 ms a 60 imagens por segundo. (ADR-0002)
- A textura da época só se troca quando a época muda. (ADR-0005)

## Feature Layer Rules

Aplica-se a: viagem no tempo.

### Required Patterns

- Os sistemas recebem o `DadosDeJogo` no `Iniciar` e só leem. (ADR-0003)
- Sinais diretos: as chamadas descem nas camadas e os sinais sobem. Nas viagens, a troca de divisão acontece com o ecrã tapado. (ADR-0002)
- A viagem no tempo é `Pausable` e expõe `ADecorrer`. Enquanto for `true`, a pausa ignora o Esc. A cobertura do ecrã fica na camada 7. (ADR-0004)
- Ao receber `PartidaNova`, a viagem deve parar os seus `Tween` e nunca mais escrever no estado do mundo nem emitir `Chegada` por essa viagem. (ADR-0002)
- Quem chama `Carregar` deve já estar à espera de `DivisaoPronta`, porque o aviso sai durante a chamada. (ADR-0002)
- O flash, o ícone da época, o ano, as folhas da introdução, a etiqueta e a cobertura devem ter `MouseFilter` a `Ignore` em todos os seus `Control`. Um `ColorRect` começa em `Stop` e fica com os cliques mesmo quando é transparente. (ADR-0004)
- Só a interface deve escrever em `SceneTree.Paused`. (ADR-0004)
- Os `Tween` devem ser criados com o `CreateTween` do nó que animam, e nunca com o da `SceneTree`, porque esses param com a pausa mesmo quando animam um nó `Always`. (ADR-0004)
- As contagens de tempo devem usar um nó `Timer` ou o `_Process`. `SceneTree.CreateTimer` continua a contar com o jogo parado, se não se disser o contrário. (ADR-0004)

### Forbidden Approaches

- Nenhum sistema deve ser um autoload nem ter uma `Instance` estática. (ADR-0002)
- O `_Ready` de um sistema nunca deve usar outro sistema. Tudo o que depende de outros fica no `Iniciar`. (ADR-0002)
- Nenhum `Control` do jogo deve ter `FocusMode` diferente de `None`, e o código nunca deve chamar `GrabFocus`. (ADR-0004)
- Enquanto o `Iniciar` de um sistema não for chamado, ele não deve tratar a entrada nem contar tempo, porque o arranque pode parar no passo 1. (ADR-0004)

## Presentation Layer Rules

Aplica-se a: interface e menus, feedback de consequências, introdução.

### Required Patterns

- Os sistemas recebem o `DadosDeJogo` no `Iniciar` e só leem. (ADR-0003)
- Sinais diretos: as chamadas descem nas camadas e os sinais sobem. (ADR-0002)
- As folhas não usam o foco do Godot. A seleção é uma variável da folha. (ADR-0004)
- A pausa é `SceneTree.Paused`. O menu de pausa é `Always`, e o feedback e a introdução são `Pausable`. (ADR-0004)
- Perder o foco da janela não abre a pausa. Só a Inês e os tempos da introdução param. (ADR-0004)
- Camadas: feedback 1, introdução 2, pausa 5 e mensagem de erro 8, com os números em `CamadasDeDesenho`. (ADR-0004)
- A pausa deve marcar como tratadas as teclas que usa em `_UnhandledInput`. (ADR-0004)
- Cada folha que fica com os cliques deve ter um fundo transparente do tamanho do ecrã com `MouseFilter` a `Stop`, para um clique fora dela não chegar à casa. (ADR-0004)
- O flash, o ícone da época, o ano, as folhas da introdução, a etiqueta e a cobertura devem ter `MouseFilter` a `Ignore` em todos os seus `Control`. Um `ColorRect` começa em `Stop` e fica com os cliques mesmo quando é transparente. (ADR-0004)
- Uma opção deve ser escolhida quando o botão do rato é carregado, e nunca com o segundo clique de um duplo clique (`DoubleClick`). (ADR-0004)
- As ações devem ser lidas com `IsActionPressed` no evento, que ignora as repetições de uma tecla mantida. (ADR-0004)
- A pausa deve pedir os seus bloqueios antes de pôr `Paused` a `true`. Ao acabar de fechar, deve pôr `Paused` a `false` e só depois libertá-los. (ADR-0004)
- Só a interface deve escrever em `SceneTree.Paused`. (ADR-0004)
- Ao receber `PartidaNova` com a pausa aberta, a interface deve fechar a folha, pôr `Paused` a `false` e libertar os seus bloqueios na mesma chamada. (ADR-0004)
- Os `Tween` devem ser criados com o `CreateTween` do nó que animam, e nunca com o da `SceneTree`, porque esses param com a pausa mesmo quando animam um nó `Always`. (ADR-0004)
- As contagens de tempo devem usar um nó `Timer` ou o `_Process`. `SceneTree.CreateTimer` continua a contar com o jogo parado, se não se disser o contrário. (ADR-0004)
- A introdução e a interação devem ouvir `NotificationApplicationFocusOut` e `NotificationApplicationFocusIn`. Sem foco, o contorno não deve voltar a aparecer. (ADR-0004)

### Forbidden Approaches

- Nunca centralizar a entrada num gestor, porque a ordem de entrada do Godot já resolve os casos. (ADR-0004)
- Nunca usar o foco do Godot nas folhas, porque o rato e o teclado têm focos separados e o Tab é desviado. (ADR-0004)
- Nunca fazer a pausa só com bloqueios, porque cada tempo e `Tween` precisava de código próprio. (ADR-0004)
- Nunca abrir a pausa automaticamente quando a janela perde o foco. (ADR-0004)
- Nenhum sistema deve ser um autoload nem ter uma `Instance` estática. (ADR-0002)
- O `_Ready` de um sistema nunca deve usar outro sistema. Tudo o que depende de outros fica no `Iniciar`. (ADR-0002)
- Nenhum `Control` do jogo deve ter `FocusMode` diferente de `None`, e o código nunca deve chamar `GrabFocus`. (ADR-0004)
- Os eventos devem ser distinguidos pelo tipo, como `InputEventKey`, e nunca por `Device == 0`. (ADR-0004)
- Enquanto o `Iniciar` de um sistema não for chamado, ele não deve tratar a entrada nem contar tempo, porque o arranque pode parar no passo 1. (ADR-0004)

## Global Rules (All Layers)

### Naming Conventions

| Element | Convention | Example | Source |
| ---- | ---- | ---- | ---- |
| Classes | PascalCase e `partial` | `PlayerController` | `naming.classes` e `technical-preferences.md` |
| Variables | Propriedades e métodos em PascalCase, campos privados em `_camelCase` | `MoveSpeed`, `_currentHealth` | `technical-preferences.md` |
| Signals/Events | PascalCase, com o delegado acabado em `EventHandler` | `HealthChangedEventHandler` | `technical-preferences.md` |
| Files | PascalCase igual à classe. Ficheiros de dados em minúsculas e `_` | `PlayerController.cs`, `divisoes.tres` | `naming.files`, ADR-0003 |
| Scenes | PascalCase igual ao nó raiz | `PlayerController.tscn` | `naming.scenes` |
| Constants | PascalCase | `MaxHealth` | `naming.constants` |

### Performance Budgets

| Target | Value | Source |
| ---- | ---- | ---- |
| Framerate | 60 fps | `technical-preferences.md` |
| Frame budget | 16,6 ms | `technical-preferences.md` |
| Draw calls | Por definir | `technical-preferences.md` |
| Memory ceiling | Por definir | `technical-preferences.md` |

### Approved Libraries / Addons

- gdUnit4, só para os testes. Entra na configuração Debug e nunca no jogo exportado. (`Heirloom.csproj`)

### Forbidden Patterns

- Nenhum registado ainda em `technical-preferences.md`.

### Forbidden APIs (Godot 4.7.2)

Fonte: `docs/engine-reference/godot/deprecated-apis.md`.

| Não usar | Usar | Desde |
| ---- | ---- | ---- |
| `TileMap` | `TileMapLayer` | 4.3 |
| `YSort` | `Node2D.YSortEnabled` | 4.0 |
| `VisibilityNotifier2D` | `VisibleOnScreenNotifier2D` | 4.0 |
| `Instance()` | `Instantiate()` | 4.0 |
| `OS.GetTicksMsec()` | `Time.GetTicksMsec()` | 4.0 |
| `Duplicate()` em recursos encaixados | `DuplicateDeep()` | 4.5 |
| `Connect` com o nome do sinal em texto | Ligações tipadas | 4.0 |
| `Device == 0` para reconhecer rato ou teclado | O tipo do evento, como `InputEventKey` | 4.7 |

### Cross-Cutting Constraints

- Nenhum ADR usa APIs criadas depois do Godot 4.3, mas o 4.7 é recente e várias mudaram. Confirmar em `docs/engine-reference/godot/` antes de usar uma API. (ADR-0001 a ADR-0005, `VERSION.md`)
- Falta confirmar no jogo exportado para Windows: os pedidos HTTP, a leitura dos dados e a troca das texturas. (ADR-0001, ADR-0003, ADR-0005)
- Falta confirmar com as classes e a sala reais: o inspetor dos dados, a ordem dos sinais, a troca numa porta e as folhas. (ADR-0002 a ADR-0005)
- Falta confirmar num teclado AZERTY, quando o rato sai da janela e se o clique que devolve o foco chega à casa. (ADR-0004)
