# ADR-0004: Entrada, foco, pausa e camadas de desenho

> **Estado**: Aceite\
> **Criado**: 2026-12-28\
> **Atualizado**: 2026-12-30\
> **Arquitetura**: `docs/architecture/architecture.md`

## Resumo

Vários sistemas usam as mesmas teclas e os mesmos cliques, e a pausa tem de
parar uns e deixar outros a funcionar. Decidi seguir a ordem de entrada do
Godot: as folhas abertas ficam com as teclas primeiro, os cliques param no
`Control` que está por cima, e a pausa e a casa só recebem o que sobra. O tempo
fica parado com `SceneTree.Paused`, e a ordem de desenho é fixa, em camadas
numeradas.

## Contexto

### O problema

O Esc fecha o inventário, cancela uma confirmação e abre a pausa. As setas
fazem a Inês andar e mudam a seleção numa folha. O Tab abre o inventário, mas o
Godot também o usa para passar o foco de um botão para outro. Um clique pode ser
numa opção ou num objeto da casa que está por trás dela. É preciso decidir quem
fica com cada tecla e cada clique, o que para com a pausa, o que acontece quando
a janela perde o foco e o que se desenha por cima de quê. Sete sistemas
dependem destas regras, por isso a decisão vem antes do código.

### Limitações

- O jogo é feito em Godot 4.7.2 com C#, para Windows, com teclado e rato.
- No Godot 4.6 o foco do rato separou-se do foco do teclado, e o GDD da interface pede um só marcador para os dois.
- No Godot 4.7 o teclado e o rato deixaram de ter o dispositivo `0`.
- O ADR-0002 fixa a cena raiz, a ordem do arranque e os sistemas como filhos permanentes dela. Deixou para este ADR a posição exata dos nós que se desenham.
- O ADR-0003 pede uma mensagem de erro que funcione sem nenhum sistema iniciado.

### Requisitos

- O I e o Tab são tratados antes da navegação de foco do Godot.
- A Inês anda em 8 direções pela posição física das teclas, num passo de 1/60 s.
- Uma tecla mantida durante um bloqueio volta a fazê-la andar quando ele sai, e nenhuma tecla fica presa quando a janela perde o foco.
- A janela de confirmação consome as suas teclas e funciona com o jogo parado.
- A pausa para o tempo do jogo, e a folha dela continua a funcionar.
- O Esc que fecha uma folha nunca abre a pausa.
- A ordem de desenho é casa, flash e ano, folhas da introdução, etiqueta, inventário, pausa e confirmação.
- O jogo desenha-se a 640x360 e amplia-se sempre por um número inteiro.

## Decisão

A entrada passa por três fases, pela ordem do Godot. Em `_Input`, a confirmação
e o inventário tratam as suas teclas e marcam-nas com `SetInputAsHandled`. Na
fase da interface, um `Control` com `MouseFilter` a `Stop` fica com os cliques.
Em `_UnhandledInput`, que só recebe o que ninguém usou, a pausa trata o Esc e a
interação trata os cliques na casa.

O movimento é a exceção. Lê o estado das teclas com `Input.GetVector` no
`_PhysicsProcess`, e esse estado não depende de alguém ter consumido o evento.
Num teste no 4.7.2, uma tecla consumida em `_Input` continuou a contar para o
`GetVector`. Por isso, o que faz a Inês parar com uma folha aberta é o bloqueio
com nome, e não o consumo da tecla. É também isto que a faz voltar a andar logo
que o último bloqueio sai, se a tecla continuar carregada.

As folhas não usam o foco do Godot. Todos os `Control` têm `FocusMode` a `None`,
e a seleção é uma variável da folha, que as setas e o rato mudam. Assim há um só
marcador, e o Tab, as setas e o Enter nunca são desviados pela navegação do
motor.

A pausa é `SceneTree.Paused`. Faz parar tudo o que é `Pausable` e deixa a
funcionar o que é `Always`: a folha da pausa e a janela de confirmação.

Perder o foco da janela não põe o jogo em pausa. Só a Inês e os tempos da
introdução é que param. A Inês deixa de andar sem código próprio, porque o Godot
solta as teclas sozinho.

A casa desenha-se na camada 0, com ordenação por Y, e tudo o resto fica em nós
`CanvasLayer` com números fixos, de 1 a 8. A Inês e a divisão aberta têm um pai
comum, a `Casa`, porque a ordenação por Y só funciona entre nós do mesmo ramo de
desenho.

### Diagrama

```text
Teclado e rato
   |
   v
_Input             confirmação aberta: setas, Enter, Esc
   |               inventário: I, Tab e, com a folha aberta, setas, Enter, Esc
   v
Interface (GUI)    Control com MouseFilter Stop: cliques nas folhas
   |
   v
_UnhandledInput    pausa: Esc e, com a folha aberta, setas e Enter
                   interação: clique esquerdo na casa

Estado das teclas ---> _PhysicsProcess do movimento: GetVector, se não há bloqueios
```

```text
Jogo (Jogo.tscn)
|-- Casa (Node2D, ordenação por Y, camada 0)
|   |-- nó da divisão aberta (Node2D, ordenação por Y)   só as Divisões o mudam
|   |   +-- Sala
|   +-- Inês (CharacterBody2D)                           só o Movimento a mexe
|-- Dados de jogo, Estado do mundo
|-- Inventário            camada 4
|-- Divisões, Movimento
|-- Interação             camada 3 (etiqueta) e camada 6 (confirmação)
|-- Viagem no tempo       camada 7
|-- Interface             camada 5
|-- Feedback              camada 1
|-- Introdução            camada 2
+-- Mensagem de erro      camada 8
```

Os sistemas continuam a ser filhos diretos do Jogo, como no ADR-0002, e cada um
continua a ser dono do que mostra. Só o corpo da Inês e o nó da divisão aberta é
que ficam debaixo da `Casa`.

### Quem fica com cada tecla e cada clique

| Situação | WASD | Setas | Enter | Esc | I e Tab | Clique esquerdo |
| ---- | ---- | ---- | ---- | ---- | ---- | ---- |
| Nada aberto | Movimento | Movimento | Ninguém | Abre a pausa | Abrem o inventário | Interação |
| Inventário aberto | Ninguém | Seleção | Usa o objeto | Fecha o inventário | Fecham o inventário | Folha do inventário |
| Confirmação aberta | Ninguém | Seleção | Escolhe | Cancela | Ninguém | Janela de confirmação |
| Pausa aberta | Ninguém | Seleção | Escolhe | Fecha a pausa | Ninguém | Folha da pausa |
| Confirmação da saída, por cima da pausa | Ninguém | Seleção | Escolhe | Volta à pausa | Ninguém | Janela de confirmação |
| Viagem ou reinício a decorrer | Ninguém | Ninguém | Ninguém | Ninguém | Ninguém | Ninguém |
| Cena parada da primeira consequência | Ninguém | Ninguém | Ninguém | Abre a pausa | Ninguém | Ninguém |

Uma folha conta como aberta desde que começa a abrir até acabar de fechar.
Enquanto abre, ignora o Enter e os cliques nas opções. Enquanto fecha, fica com
as suas teclas e os seus cliques sem fazer nada. O inventário vazio ou com um
objeto segue as mesmas regras.

### Teclas

| Teclas | Como se identificam | Porquê |
| ---- | ---- | ---- |
| W, A, S, D e setas | Pela posição física (`PhysicalKeycode`) | Num teclado AZERTY, a tecla na posição do W tem um Z e também faz subir |
| I | Pela letra (`Keycode`) | A folha da introdução diz ao jogador para carregar no I |
| Tab, Enter e Esc | Pela tecla (`Keycode`) | Não mudam de sítio com a disposição do teclado |

### O que para com a pausa

| Elemento | Modo | Com a pausa aberta |
| ---- | ---- | ---- |
| Casa, movimento, divisões e inventário | `Pausable` | Param |
| Interação, com o contorno, o cursor e a etiqueta da frase | `Pausable` | Param. O tempo que faltava à etiqueta mantém-se |
| Viagem no tempo | `Pausable` | A pausa nunca abre durante uma viagem |
| Feedback: ano, cena parada e flash | `Pausable` | Os tempos param e continuam ao fechar |
| Introdução: folhas e tempos | `Pausable` | Param |
| Menu de pausa | `Always` | Funciona |
| Janela de confirmação | `Always`, dentro da interação | Funciona, para confirmar a saída |
| Estado do mundo e dados de jogo | Sem efeito | Não têm nada que corra a cada frame |
| Sinais, chamadas diretas e `SceneTree.ProcessFrame` | Sem efeito | Funcionam, por isso uma partida nova pode começar com a pausa aberta |

### Quando a janela perde o foco

| Elemento | O que acontece |
| ---- | ---- |
| Inês | Para. O Godot solta todas as teclas, e o movimento não precisa de código para isso |
| Introdução | Os tempos param e continuam quando o foco volta |
| Interação | O contorno desaparece e o cursor volta ao normal. A etiqueta continua a contar |
| Feedback, viagem no tempo e folhas abertas | Continuam |
| Pausa | Não abre |

### Ordem de desenho

| Camada | O que se desenha | Dono | Cliques |
| ---- | ---- | ---- | ---- |
| 0 | Casa, com a divisão e a Inês ordenadas por Y | Divisões e movimento | Interação |
| 1 | Flash e, por cima dele, o ícone da época e o ano | Feedback | Atravessam |
| 2 | Folhas da introdução | Introdução | Atravessam |
| 3 | Etiqueta da frase | Interação | Atravessam |
| 4 | Inventário | Inventário | Ficam na folha |
| 5 | Menu de pausa | Interface | Ficam na folha |
| 6 | Janela de confirmação | Interação | Ficam na janela |
| 7 | Cobertura na cor do papel | Viagem no tempo | Atravessam. São os bloqueios que param os cliques |
| 8 | Mensagem de erro do ADR-0003 | Jogo | Ficam na mensagem |

A camada 8 só aparece quando os dados são recusados e a partida não começa. Fica
por cima de tudo para nunca ser tapada pela cobertura da viagem.

### Janela e escala

| Definição do projeto | Valor |
| ---- | ---- |
| `display/window/size/viewport_width` e `viewport_height` | 640 e 360 |
| `display/window/size/window_width_override` e `window_height_override` | 1280 e 720 |
| `display/window/stretch/mode` | `viewport` |
| `display/window/stretch/aspect` | `keep` |
| `display/window/stretch/scale_mode` | `integer` |
| `rendering/textures/canvas_textures/default_texture_filter` | `Nearest` |
| `rendering/environment/defaults/default_clear_color` | `#3a2c35` |

Os valores vêm do guia de arte (secção 8), menos o `keep`, que é decidido aqui.
Se o tamanho da janela não for múltiplo de 640x360, aparecem barras à volta, e
nunca mais casa do que a divisão mostra.

Uma divisão tem 352 px de altura e fica encostada ao topo. Nos 8 px que sobram em
baixo vê-se a cor de fundo do projeto, que é a cor da tinta do guia de arte e é
igual em todas as épocas.

O cursor do rato é desenhado pelo sistema e não aumenta com a escala do jogo. Por
isso, a interação amplia as três imagens do cursor pela mesma escala inteira.

### Contratos

| Contrato | O que garante |
| ---- | ---- |
| `Bloquear(quem)` e `Libertar(quem)` no movimento, na interação e no inventário | Cada nome conta uma vez. São a única forma de parar a Inês, os cliques na casa e a abertura do inventário |
| `Inventario.Aberto` | `true` até a folha acabar de fechar. Enquanto for `true`, o Esc não chega à pausa |
| `Interacao.PedirConfirmacao(...)` | Funciona com o jogo parado e devolve uma só resposta |
| `ViagemNoTempo.ADecorrer` | Enquanto for `true`, a pausa ignora o Esc |
| `CamadasDeDesenho` | Constantes com o número de cada camada, num só sítio |

### Regras de implementação

- A confirmação e o inventário devem tratar as teclas em `_Input` e marcá-las com `SetInputAsHandled`. A pausa e a interação devem usar só `_UnhandledInput`.
- A pausa deve marcar como tratadas as teclas que usa em `_UnhandledInput`.
- O inventário deve marcar o I e o Tab como tratados mesmo quando está bloqueado e não abre.
- A interação deve ficar depois do inventário na árvore. O Godot entrega o `_Input` de baixo para cima na árvore, e o número da camada não conta para isso.
- Nenhum sistema deve contar com o consumo de uma tecla para parar a Inês. Quem abre uma folha deve pedir o bloqueio do movimento. O inventário é a exceção, porque o movimento já pergunta se ele está aberto.
- Nenhum `Control` do jogo deve ter `FocusMode` diferente de `None`, e o código nunca deve chamar `GrabFocus`.
- Cada folha que fica com os cliques deve ter um fundo transparente do tamanho do ecrã com `MouseFilter` a `Stop`, para um clique fora dela não chegar à casa.
- O flash, o ícone da época, o ano, as folhas da introdução, a etiqueta e a cobertura devem ter `MouseFilter` a `Ignore` em todos os seus `Control`. Um `ColorRect` começa em `Stop` e fica com os cliques mesmo quando é transparente.
- Uma opção deve ser escolhida quando o botão do rato é carregado, e nunca com o segundo clique de um duplo clique (`DoubleClick`).
- As ações devem ser lidas com `IsActionPressed` no evento, que ignora as repetições de uma tecla mantida.
- Os eventos devem ser distinguidos pelo tipo, como `InputEventKey`, e nunca por `Device == 0`.
- As teclas de andar devem estar no mapa de entrada do projeto com `PhysicalKeycode`, e as setas devem estar nas mesmas ações que o WASD. As folhas devem ter ações próprias, e nunca usar as `ui_*` do Godot.
- A pausa deve pedir os seus bloqueios antes de pôr `Paused` a `true`. Ao acabar de fechar, deve pôr `Paused` a `false` e só depois libertá-los.
- Só a interface deve escrever em `SceneTree.Paused`.
- Ao receber `PartidaNova` com a pausa aberta, a interface deve fechar a folha, pôr `Paused` a `false` e libertar os seus bloqueios na mesma chamada.
- A interação deve apagar o contorno e repor o cursor no momento em que é bloqueada, e não no `_Process` seguinte, que já não corre com o jogo parado.
- Quando a confirmação abre, a etiqueta deve desaparecer logo, sem animação, porque um `Tween` dela não correria com a pausa aberta.
- Os `Tween` devem ser criados com o `CreateTween` do nó que animam, e nunca com o da `SceneTree`, porque esses param com a pausa mesmo quando animam um nó `Always`.
- As contagens de tempo devem usar um nó `Timer` ou o `_Process`. `SceneTree.CreateTimer` continua a contar com o jogo parado, se não se disser o contrário.
- A introdução e a interação devem ouvir `NotificationApplicationFocusOut` e `NotificationApplicationFocusIn`. Sem foco, o contorno não deve voltar a aparecer.
- A interação deve ouvir também `NotificationWMMouseExit`. Quando o rato sai da janela do jogo, deve apagar o contorno e repor o cursor.
- A interação deve ampliar as imagens do cursor e o ponto do clique pela escala inteira da janela, com `Image.Resize` e `Nearest`, antes de chamar `Input.SetCustomMouseCursor`. Deve repetir isto quando a janela muda de tamanho (`SizeChanged`). A escala é o menor valor entre a largura a dividir por 640 e a altura a dividir por 360, arredondado para baixo e nunca menor do que 1.
- A `Casa`, o nó da divisão aberta e a raiz de cada divisão devem ser `Node2D` com `YSortEnabled`, sem nenhum `Node` simples pelo meio.
- As Divisões e o Movimento devem receber os seus nós da `Casa` por `[Export]`, ligados em `Jogo.tscn`. A assinatura do `Iniciar` do ADR-0002 não muda.
- Enquanto o `Iniciar` de um sistema não for chamado, ele não deve tratar a entrada nem contar tempo, porque o arranque pode parar no passo 1.
- As definições da janela devem ficar escritas no `project.godot`. Sem elas, o Godot 4.7.2 usa 1152x648 e não amplia a imagem.

## Alternativas consideradas

### Alternativa 1. Um gestor de entrada central

- Como seria: um só nó recebia todas as teclas e cliques, sabia que folha estava aberta e chamava o sistema certo.
- Vantagens: as regras ficavam todas no mesmo ficheiro.
- Desvantagens: o gestor tinha de conhecer o estado de todas as folhas, e cada folha nova obrigava a mexer nele. Repetia o que a ordem de entrada do Godot já faz.
- Motivo da rejeição: são três folhas com teclas próprias, e a ordem do motor resolve todos os casos dos GDD.

### Alternativa 2. O foco do Godot nas folhas

- Como seria: as opções eram botões com foco, e o Tab, as setas e o Enter eram tratados pelo motor.
- Vantagens: a navegação com o teclado já vem feita e há menos código para escrever.
- Desvantagens: desde o 4.6, o rato e o teclado têm focos separados, por isso podia haver dois elementos realçados. No teste, com um botão focado, o Tab e as setas mudaram o foco e não chegaram a `_UnhandledInput`, e o Enter ativou o botão e chegou lá na mesma.
- Motivo da rejeição: os GDD pedem um só marcador e o Tab livre para o inventário.

### Alternativa 3. Pausa feita só com bloqueios

- Como seria: a pausa pedia os seus bloqueios, e cada sistema com tempos parava a sua contagem quando ela avisasse.
- Vantagens: não era preciso escolher o modo de cada nó.
- Desvantagens: o feedback, a etiqueta e a introdução precisavam todos de código para parar e continuar, incluindo os `Tween`. Um esquecimento só se notava a jogar.
- Motivo da rejeição: `SceneTree.Paused` faz parar tudo de uma vez, e só há duas exceções.

### Alternativa 4. Pausa automática quando a janela perde o foco

- Como seria: mudar de janela abria o menu de pausa.
- Vantagens: é comum noutros jogos, e nada passava sem o jogador ver.
- Desvantagens: não há perigo nem tempo limite no jogo, e o jogador encontrava um menu que não abriu.
- Motivo da rejeição: a regra 10 do `interface-e-menus.md` diz que mudar de janela não abre a pausa.

## Consequências

### Vantagens

- Cada tecla e cada clique têm um só destino, e vê-se na tabela qual é.
- O Esc que fecha uma folha não pode abrir a pausa, porque nunca lá chega.
- Um sistema novo com tempos fica parado durante a pausa sem código próprio.
- O marcador da seleção é o mesmo com o rato e com o teclado, sem depender do foco duplo do Godot.
- A ordem de desenho lê-se nos números das camadas, sem depender da ordem dos nós.

### Desvantagens

- As folhas têm de fazer a sua própria navegação com as setas, incluindo o deslocamento da lista do inventário.
- Sem o foco do Godot, os leitores de ecrã não sabem que opção está selecionada. O MVP não os suporta.
- Há duas ordens para respeitar: a da árvore, para as teclas, e a das camadas, para o desenho e os cliques.
- O corpo da Inês e a divisão aberta ficam fora do ramo do sistema que é dono deles.
- Quem abre uma folha tem de se lembrar dos bloqueios, porque consumir as teclas não chega.

## Riscos

- Um `ColorRect` ou um painel que só decora ficar com os cliques da casa. Mitigação: um teste que percorre as camadas 1, 2, 3 e 7 e confirma que todos os `Control` estão em `Ignore`.
- Alguém mudar a ordem dos sistemas na árvore e trocar a prioridade das teclas. Mitigação: o ADR-0002 já fixa essa ordem, e há um teste do Esc com cada folha aberta.
- O cursor de mão ou o contorno ficarem no ecrã durante a pausa. Mitigação: apagá-los ao receber o bloqueio, com um teste.
- Uma tecla mantida enquanto a janela perde e volta a ganhar o foco fazer a Inês andar outra vez. No teste, um evento de repetição criado no código, como os que o Windows envia de uma tecla mantida, bastou para a ação voltar a contar. É aceitável, porque a tecla está mesmo carregada.
- A posição física falhar num teclado verdadeiro com outra disposição. Mitigação: testar com a disposição AZERTY do Windows quando o movimento estiver feito.
- Um bloqueio ficar por libertar e a Inês nunca mais andar. Mitigação: nomes em constantes, e um teste que abre e fecha cada folha e confirma que não sobra nenhum.

## GDD Requirements Addressed

| Documento | Requisito | Como esta decisão o cumpre |
| ---- | ---- | ---- |
| `inventario.md` (TR-inventario-003) | I e Tab tratadas antes da navegação de foco do Godot | O inventário trata-as em `_Input`, que corre antes da interface do motor, e nenhum `Control` tem foco |
| `movimento.md` (TR-movimento-001) | 8 direções pela posição física das teclas, velocidade dos dados e passo de 1/60 s | As ações de andar usam `PhysicalKeycode`, e o movimento lê `GetVector` no `_PhysicsProcess`, a 60 por segundo. Na diagonal o vetor tem comprimento 1. A velocidade vem do `valores.tres` (ADR-0003) |
| `movimento.md` (TR-movimento-003) | Bloqueios com nome, tecla mantida volta a andar e perda de foco para a Inês | O movimento lê o estado das teclas em cada passo, por isso uma tecla mantida conta logo que o último bloqueio sai. O Godot solta as teclas quando a janela perde o foco |
| `interacao.md` (TR-interacao-002) | Janela de confirmação partilhada, que consome as suas teclas e funciona com o jogo parado | Trata as teclas em `_Input`, antes de todos os outros, fica com os cliques na camada 6 e o seu modo é `Always` |
| `interacao.md` (TR-interacao-001) | O cursor muda conforme a ação | A interação amplia as três imagens do cursor pela escala da janela, para terem os pixels do mesmo tamanho que os do jogo. O alcance, o objeto da frente e o contorno não são deste ADR |
| `interface-e-menus.md` (TR-interface-002) | A pausa para o tempo do jogo, e as folhas e a confirmação continuam a funcionar | `SceneTree.Paused` faz parar o que é `Pausable`. O menu de pausa e a confirmação são `Always` |
| `interface-e-menus.md` (TR-interface-003) | Ordem de desenho: casa, flash e ano, folhas da introdução, etiqueta, inventário, pausa e confirmação | Camadas 0 a 6, por esta ordem. A cobertura da viagem fica na 7 |
| `interface-e-menus.md` (TR-interface-004) | Resolução base de 640x360, com as maiúsculas a 18 px de altura numa janela de 1280x720 | A imagem é desenhada a 640x360 e ampliada por um número inteiro |

## Impacto no desempenho

- CPU: irrelevante. São poucos eventos por segundo e uma leitura das teclas em cada passo da física.
- Memória: oito nós `CanvasLayer` e os fundos transparentes das folhas.
- Tempo de carregamento: sem impacto.
- Rede: a pausa não para os pedidos HTTP, que correm fora da árvore.

## Ordem de construção

Não há código para migrar. As constantes das camadas, a `Casa` e o mapa de
entrada fazem-se com `Jogo.tscn`. O movimento entra com as teclas físicas e os
bloqueios, o inventário com o I e o Tab, a interação com a confirmação e, por
fim, a interface com a pausa. A viagem, o feedback e a introdução usam as
camadas que já têm número.

## Como confirmar que funciona

- Com o inventário, uma confirmação ou a confirmação da saída abertos, ou a fechar, o Esc nunca abre nem fecha a pausa por trás.
- Durante uma viagem ou um reinício, o Esc não faz nada, e a pausa não abre no fim.
- Com cada folha aberta, as setas mudam a seleção e a Inês não anda.
- Uma tecla de andar mantida enquanto uma folha abre e fecha faz a Inês andar logo a seguir.
- O Tab abre e fecha o inventário, e `GuiGetFocusOwner` devolve sempre `null`.
- Um clique fora de uma folha não chega à casa, e um clique numa folha da introdução ou na etiqueta chega.
- Uma tecla com a letra Z na posição do W faz a Inês subir. Falta repetir num teclado AZERTY.
- Com a pausa aberta 10 s durante o ano, o flash, a etiqueta ou uma folha da introdução, o tempo que faltava é o mesmo ao fechar.
- Com um objeto contornado, abrir a pausa apaga o contorno e repõe o cursor.
- Com um objeto contornado, tirar o rato da janela do jogo apaga o contorno e repõe o cursor.
- Mudar de janela com o W carregado faz a Inês parar, não abre a pausa e faz parar os tempos da introdução.
- Uma partida nova com a pausa aberta deixa o jogo a correr e sem bloqueios.
- Uma captura de ecrã com o flash, uma folha, a etiqueta e a pausa mostra a ordem das camadas.
- A Inês fica atrás de um móvel quando está mais acima no ecrã, e à frente quando está mais abaixo.
- Uma captura a 1280x720 mostra cada pixel com 2x2, e a 1920x1080 com 3x3.
- Um cursor de 16x16 aparece com 32x32 a 1280x720 e com 48x48 a 1920x1080, com o clique no mesmo ponto do desenho.
- Por baixo da divisão há uma faixa de 8 px em #3a2c35, igual em todas as épocas.

## Referências

- `docs/architecture/architecture.md` (Um frame, Donos de cada módulo e Fronteiras entre módulos)
- `docs/architecture/adr-0002-cena-raiz-e-troca-de-divisoes.md`, que fixa a árvore e o arranque
- `docs/architecture/adr-0003-formato-e-validacao-dos-dados.md`, que pede a mensagem de erro e guarda os tempos
- `design/gdd/movimento.md`, `design/gdd/inventario.md`, `design/gdd/interacao.md`, `design/gdd/interface-e-menus.md`, `design/gdd/feedback-de-consequencias.md`, `design/gdd/viagem-no-tempo.md` e `design/gdd/introducao.md`
- Documentação do Godot 4.7: [eventos de entrada](https://docs.godotengine.org/en/4.7/tutorials/inputs/inputevent.html), [pausa](https://docs.godotengine.org/en/4.7/tutorials/scripting/pausing_games.html) e [camadas](https://docs.godotengine.org/en/4.7/tutorials/2d/canvas_layers.html)
- Teste em C# no Godot 4.7.2 a 2026-12-28, num projeto à parte e com a janela aberta: ordem da entrada, foco dos botões, cliques em `Control`, teclas físicas, pausa, perda de foco, camadas e ordenação por Y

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
| **Domain** | Input |
| **Layer** | Core |
| **Knowledge Risk** | HIGH, porque o 4.7 é recente (VERSION.md). O foco duplo do 4.6 não afeta esta decisão, porque as folhas não usam foco. Os dispositivos do 4.7 também não, porque os eventos se distinguem pelo tipo |
| **References Consulted** | `docs/engine-reference/godot/VERSION.md`, `breaking-changes.md`, `deprecated-apis.md`, `modules/input.md`, `modules/ui.md` e `modules/core.md` |
| **Post-Cutoff APIs Used** | Nenhuma |
| **Verification Required** | Já visto no 4.7.2 em C#, com eventos criados no código: a ordem da entrada, o consumo das teclas e dos cliques, as teclas pela posição física, a pausa com `_Process`, `_PhysicsProcess`, `Tween` e `Timer`, a ordem das camadas e a ordenação por Y. A perda de foco foi vista com outra janela verdadeira. O tamanho do cursor foi medido em janelas de 640x360 e 1280x720, e a faixa de 8 px foi vista na imagem do jogo. Falta confirmar num teclado AZERTY, com as folhas reais, o que acontece quando o rato sai da janela e se o clique que devolve o foco à janela chega à casa |

## ADR Dependencies

| Field | Value |
| ---- | ---- |
| **Depends On** | ADR-0002 (Accepted), que fixa a árvore e o arranque, e ADR-0003 (Accepted), que dá os tempos e pede a mensagem de erro |
| **Enables** | ADR-0005 (versões das divisões por época) |
| **Blocks** | As histórias e os épicos do movimento, do inventário, da interação, da viagem no tempo, do feedback, da interface e da introdução, quando existirem |
| **Ordering Note** | O ADR-0005 tem de respeitar a ordenação por Y da `Casa` e deixar o chão sempre por baixo da Inês |
