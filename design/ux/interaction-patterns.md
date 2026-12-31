# Biblioteca de padrões de interação

> **Estado**: Desenhado\
> **Criado**: 2026-12-30\
> **Atualizado**: 2026-12-30\
> **Nível de acessibilidade**: Basic, com extras

## Visão geral

Esta biblioteca junta as formas de interagir que se repetem no Heirloom, para cada ecrã as reutilizar em vez de inventar as suas. O jogo joga-se com rato e teclado em PC, sem comando nem toque, e não tem HUD. As regras de cada sistema continuam nos GDD e o aspeto no guia de arte. Aqui fica o que é comum. Se um ecrã precisar de fugir a um padrão, a diferença fica escrita no GDD desse sistema.

## Catálogo de padrões

| Padrão | Categoria | Serve para |
| ---- | ---- | ---- |
| Folha de papel | Sobreposição | Abrir qualquer ecrã por cima da casa |
| Seleção de opções | Entrada | Escolher com rato ou teclado |
| Confirmação | Modal | Confirmar o que não se desfaz |
| Objeto ao alcance | Feedback e entrada | Mostrar o que responde ao rato |
| Etiqueta de frase | Feedback | Frases curtas da Inês |
| Lista do inventário | Apresentação de dados | Ver e usar objetos |
| Pausa | Modal | Parar o jogo |
| Folha de ajuda | Aviso | Ensinar os comandos |
| Ano à chegada | Feedback | Dizer a época |
| Flash de consequência | Feedback | Assinalar que o presente mudou |
| Transição da viagem | Transição | Passar de uma época para outra |

## Regras comuns

- O texto tem um contraste de pelo menos 4,5 para 1. Os ícones, os marcadores e as linhas que dão informação têm pelo menos 3 para 1. As linhas e a margem do papel são só decoração e ficam de fora.
- O texto usa a Pixel Operator a 16 px. A opção de texto maior, a 32 px, chega no vertical slice.
- Nenhuma informação depende só da cor, e nenhuma ação tem tempo limite.
- As camadas, as teclas e os cliques de cada padrão seguem o `docs/architecture/adr-0004-entrada-foco-pausa-e-camadas.md`.

## Padrões

### Folha de papel

| Campo | Valor |
| ---- | ---- |
| Categoria | Sobreposição |
| Usada em | Pausa, inventário e confirmações |
| Origem | `design/gdd/interface-e-menus.md`, regras 1 e 4, e guia de arte, secções 4 e 7 |
| Quando usar | Num ecrã com opções ou uma lista, que fica com as teclas e os cliques |
| Quando não usar | Numa frase curta (etiqueta) ou numa ajuda que não pode bloquear (folha de ajuda, com o mesmo aspeto mas sem este comportamento) |
| Acessibilidade | Texto a 16 px e aberturas sem saltos |
| Implementação | Fundo transparente do tamanho do ecrã com `MouseFilter` a `Stop` |

Tudo o que abre por cima da casa é uma folha de papel arrancada ao caderno da Inês.

- Abre e fecha em 0,15 a 0,2 s, sem ressaltos, e começa a abrir até 100 ms depois do comando.
- Usa a paleta da interface, igual em todas as épocas, com contorno de 1 px, sombra de 3 px e furos à esquerda. Fica por cima do flash.
- As teclas e os cliques que a folha usa não chegam à casa.
- Conta como aberta até acabar de fechar.
- Um clique fora da folha não faz nada, e a folha continua aberta.

### Seleção de opções

| Campo | Valor |
| ---- | ---- |
| Categoria | Entrada |
| Usada em | Pausa, confirmações e inventário |
| Origem | `design/gdd/interface-e-menus.md`, regra 3 |
| Quando usar | Sempre que há uma lista de opções ou de objetos |
| Quando não usar | Na casa, onde só o rato escolhe objetos |
| Acessibilidade | Funciona só com o teclado, e a seleção não depende da cor |
| Implementação | A folha trata da sua seleção, sem o foco do Godot (`FocusMode` a `None`) |

Escolher uma opção de uma lista, com o rato ou com o teclado.

- Há sempre uma só seleção, com seta à esquerda e linha por baixo, além da cor.
- O rato e as setas movem o mesmo marcador, e conta o último movimento.
- O Enter ou o clique confirmam.
- Enquanto a folha abre, os cliques e o Enter nas opções são ignorados.
- O segundo clique de um duplo clique nunca confirma nada.

### Confirmação

| Campo | Valor |
| ---- | ---- |
| Categoria | Modal |
| Usada em | Mudar um objeto, regressar ao presente com a mudança por decidir e sair do jogo |
| Origem | `design/gdd/interacao.md`, regras 10 e 11, e `design/gdd/viagem-no-tempo.md`, regra 7 |
| Quando usar | Quando a ação fixa uma escolha ou perde o que o jogador fez |
| Quando não usar | Em ações que não fixam nada, como abrir o inventário, examinar, apanhar ou viajar para o passado |
| Acessibilidade | Sem tempo limite e com a opção segura selecionada |
| Implementação | Camada 6, com o modo `Always` para funcionar com o jogo parado |

Uma folha com uma pergunta que diz o que vai acontecer e duas opções.

- A primeira opção não altera nada e abre selecionada: "Cancelar" antes de "Sim", "Ficar aqui" antes de "Voltar" e "Ficar" antes de "Sair".
- O Esc escolhe a opção que não altera nada.
- Só há uma aberta de cada vez, e um segundo pedido é recusado.
- Bloqueia o andar e o inventário enquanto está aberta.
- O regresso só pede confirmação quando a mudança desse destino está ativa, por decidir e já examinada. Nos outros casos, usar a fotografia começa logo a viagem.
- Se começa uma partida nova, fecha e responde "cancelado".

### Objeto ao alcance

| Campo | Valor |
| ---- | ---- |
| Categoria | Feedback e entrada |
| Usado em | Exploração da casa |
| Origem | `design/gdd/interacao.md`, regras 2 a 5, 8 e 13 |
| Quando usar | Em cada objeto do ficheiro de dados que responde ao rato |
| Quando não usar | No cenário e dentro das folhas |
| Acessibilidade | O cursor muda além da cor do contorno |
| Implementação | Só `_UnhandledInput`. O contorno apaga-se no momento do bloqueio |

Mostra que objeto responde ao rato e o que o clique vai fazer.

- Com o rato sobre um objeto ao alcance, aparece um contorno amarelo de 1 px (#fff0a0) a pulsar devagar.
- O cursor mostra a ação: lupa para examinar e mão para apanhar ou mudar. Um objeto que se muda fica com a lupa até ser examinado nessa época, e também quando a mudança não está ativa ou já está fixa.
- Fora do alcance, o cursor é o normal e não há contorno. Um clique faz a Inês dizer "Tenho de chegar mais perto."
- Só o botão esquerdo atua, e age logo.
- Com a interação bloqueada ou o inventário aberto, não há contorno e os cliques não fazem nada.
- Quem não usa o rato não tem alternativa no MVP. É uma questão em aberto nos requisitos de acessibilidade.

### Etiqueta de frase

| Campo | Valor |
| ---- | ---- |
| Categoria | Feedback |
| Usada em | Examinar, fotografia errada e objeto longe |
| Origem | `design/gdd/interacao.md`, regra 12 e fórmulas |
| Quando usar | Quando a Inês comenta algo e o jogador só tem de ler |
| Quando não usar | Quando o jogador tem de escolher (confirmação) ou num texto longo |
| Acessibilidade | Fica até o jogador clicar ou se afastar |
| Implementação | Camada 3, com `MouseFilter` a `Ignore` |

Uma frase curta da Inês, para se ler como um pensamento.

- Aparece numa pequena etiqueta de papel por cima da Inês e acompanha-a. Há só uma de cada vez, e a nova substitui a anterior.
- Fecha quando o jogador clica ou quando a Inês se afasta, mas nunca antes de um tempo mínimo que cresce com o tamanho da frase.
- Não bloqueia nada, e o clique que a fecha atua também no que está por baixo.
- Uma confirmação fecha-a logo. Nunca sai para fora do ecrã.

### Lista do inventário

| Campo | Valor |
| ---- | ---- |
| Categoria | Apresentação de dados |
| Usada em | Inventário |
| Origem | `design/gdd/inventario.md`, regras 5 a 7 |
| Quando usar | Para ver e usar o que a Inês apanhou |
| Quando não usar | Para opções de um menu (seleção de opções) |
| Acessibilidade | Funciona só com o teclado, e cada objeto tem nome além do ícone |
| Implementação | Camada 4, com as teclas tratadas em `_Input` |

Uma folha com os objetos que a Inês apanhou.

- Mostra o ícone e o nome de cada objeto, e a descrição do que está selecionado.
- Abre com I ou Tab e fecha com I, Tab ou Esc. Ao abrir, o primeiro objeto fica selecionado.
- Passar o rato ou usar as setas seleciona sem usar. O clique ou o Enter usa o objeto.
- O inventário fecha primeiro e só depois o objeto é usado.
- Se a lista não couber, desliza até mostrar o selecionado.
- Vazio, abre na mesma com a frase "Ainda não tenho nada."

### Pausa

| Campo | Valor |
| ---- | ---- |
| Categoria | Modal |
| Usada em | Toda a exploração |
| Origem | `design/gdd/interface-e-menus.md`, regras 5 a 10 |
| Quando usar | Quando o jogador quer parar durante a exploração |
| Quando não usar | Durante uma viagem ou um reinício |
| Acessibilidade | Para todos os tempos e mostra o ano em número |
| Implementação | Camada 5, com o modo `Always`. Só a interface escreve em `SceneTree.Paused` |

Parar o jogo para ver o ano, continuar ou sair. É feita depois do teste do MVP.

- O Esc abre a pausa quando nenhum outro ecrã o usa. Com o inventário ou uma confirmação abertos, fecha só essa folha, e durante uma viagem ou um reinício não faz nada.
- O tempo do jogo para, incluindo o das frases e o do feedback.
- Mostra o ano, "Continuar" já selecionado e "Sair". "Sair" pede confirmação.
- "Continuar" ou o Esc fecham a pausa.
- Mudar de janela não abre a pausa.
- Um clique com a pausa aberta não fecha a etiqueta da frase.

### Folha de ajuda

| Campo | Valor |
| ---- | ---- |
| Categoria | Aviso |
| Usada em | Introdução |
| Origem | `design/gdd/introducao.md`, regras 1 a 8 |
| Quando usar | Na primeira vez que um comando é preciso |
| Quando não usar | Para dar pistas sobre a história ou sobre o que mudou |
| Acessibilidade | O texto diz tudo, sem depender dos ícones |
| Implementação | Camada 2, com `MouseFilter` a `Ignore` |

Ensina um comando só a quem precisa.

- Aparece uma de cada vez, e só se o jogador ainda não fez a ação ao fim de um tempo de espera. A folha de andar aparece logo no início.
- Não tem botões nem seleção. Os cliques atravessam-na e não bloqueia nada.
- Sai quando a ação é feita ou deixa de fazer sentido. A folha de andar fica sempre um tempo mínimo, mesmo com a Inês já a andar.
- Fica em baixo ao centro, por baixo da etiqueta, da pausa e da confirmação, e continua à vista com o inventário aberto.
- Durante uma viagem ou um reinício não há folhas de ajuda.

### Ano à chegada

| Campo | Valor |
| ---- | ---- |
| Categoria | Feedback |
| Usado em | Chegadas por fotografia |
| Origem | `design/gdd/feedback-de-consequencias.md`, regra 2 |
| Quando usar | Em cada chegada por fotografia, na ida e no regresso |
| Quando não usar | Ao passar uma porta |
| Acessibilidade | Diz a época em número, sem depender da cor |
| Implementação | Camada 1, por cima do flash, com `MouseFilter` a `Ignore` |

Diz ao jogador em que época está sem depender da cor.

- O ano aparece escrito à mão numa etiqueta de papel, no canto inferior direito, durante cerca de 3 s, sem bloquear os comandos nem responder a cliques.
- Passar uma porta não o mostra. A época continua visível na pausa.

### Flash de consequência

| Campo | Valor |
| ---- | ---- |
| Categoria | Feedback |
| Usado em | Presente mudado pela primeira vez em cada mudança |
| Origem | `design/gdd/feedback-de-consequencias.md`, regras 3 a 10 |
| Quando usar | Na primeira vez que a Inês vê o efeito de uma mudança no presente |
| Quando não usar | Quando a mudança ficou em "manteve" ou já foi assinalada |
| Acessibilidade | Não pisca, tem o ícone da época e respeita os limites de fotossensibilidade |
| Implementação | Camada 1, com `MouseFilter` a `Ignore` |

Assinala que o presente mudou sem dizer o quê.

- Há um só flash na cor da época que causou a mudança, com o ícone da fotografia dessa época, no máximo com 0,3 de opacidade e 0,4 s. O ícone aparece em cima, ao centro, e fica cerca de 1,5 s.
- Na primeira consequência da partida, a cena para antes do flash, com o andar, a interação e o inventário bloqueados.
- Nunca há dois flashes ao mesmo tempo. Não há texto, seta nem contorno sobre o objeto.
- Desligar o flash tira só a cor. A pausa e o ícone mantêm-se (vertical slice).

### Transição da viagem

| Campo | Valor |
| ---- | ---- |
| Categoria | Transição |
| Usada em | Ida e regresso por fotografia, e partida nova a meio de uma viagem |
| Origem | `design/gdd/viagem-no-tempo.md`, regras 5, 6 e 10 e fórmulas |
| Quando usar | Sempre que a Inês muda de época |
| Quando não usar | Ao abrir uma folha |
| Acessibilidade | Mudança suave, sem passar por preto nem parecer um flash |
| Implementação | Camada 7, com `MouseFilter` a `Ignore`. São os bloqueios que param os cliques |

O ecrã passa pela cor do papel, como se a Inês entrasse na fotografia.

- Começa até 100 ms depois do aviso de uso do inventário, que só sai quando a folha acaba de fechar.
- Desvanece até à cor do papel, a divisão carrega e o ecrã volta a ver-se.
- O andar, a interação e o inventário ficam bloqueados até ao fim, e o Esc não abre a pausa.
- Se a divisão demorar a carregar, o ecrã fica na cor do papel, sem ecrã de carregamento.

## Animação

Os valores ficam nos ficheiros de dados de cada sistema.

| Elemento | Duração | Como é |
| ---- | ---- | ---- |
| Folhas de papel e de ajuda | 0,15 a 0,2 s | Deslizam ao abrir e ao fechar, sem ressaltos |
| Etiqueta com uma confirmação a abrir | Imediato | Desaparece sem animação |
| Contorno do objeto | Por definir | Pulsa devagar |
| Ano à chegada | 3 s, com entrada e saída de 0,3 s | Aparece e desaparece a desvanecer |
| Flash | 0,1 s a subir e 0,3 s a descer, no máximo | Um só, com opacidade até 0,3 |
| Ícone da época | 1,5 s | Acompanha o flash |
| Transição da viagem | 0,4 s a sair e 0,4 s a entrar | Desvanece pela cor do papel |

## Som

O MVP não tem som. Estes são os sons já previstos nos GDD, e cada um tem sempre um sinal no ecrã.

| Elemento | Som | Quando |
| ---- | ---- | ---- |
| Folhas da interface e do inventário | Papel ao abrir e ao fechar | Full Vision |
| Objetos | Um efeito para examinar, apanhar e mudar | Full Vision |
| Flash | Por definir no GDD do áudio | Full Vision |

## Lacunas e padrões em falta

| Padrão em falta | Quando |
| ---- | ---- |
| Caixa de diálogo com escolhas | Vertical slice |
| Caderno em duas páginas | Vertical slice |
| Aviso de pista nova | Vertical slice |
| Definições | Vertical slice |
| Menu principal | Vertical slice |
| Cartões de estatísticas | Alpha |
| Ecrã de final | Alpha |
| Indicação de gravação | Alpha |
| Botões de alternar e barras deslizantes | Com as definições |

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Quanto tempo dura cada pulsação do contorno? | GDD da interação | Antes de implementar |
| Há forma de mexer nos objetos sem rato? | GDD das definições e acessibilidade | Vertical slice |
