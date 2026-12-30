# Guia de arte: Heirloom

> **Estado**: Rascunho\
> **Criado**: 2026-12-14\
> **Atualizado**: 2026-12-30\
> **Conceito**: `design/gdd/game-concept.md`

## 1. Identidade visual

O Heirloom passa-se sempre na mesma casa, em pixel art vista de cima com tiles
de 32x32, em 1962, em 1994 e no presente. Como o jogo é feito só por mim em três
meses, precisava de uma regra simples para resolver dúvidas depressa. Parti da ideia "Uma casa, três luzes" e ficou assim:

> Uma casa, três luzes: a planta nunca muda, por isso a época e as consequências
> do que o jogador faz só se mostram pela cor e pelos objetos.

### Princípio 1. A paleta marca o tempo

Cada época tem a sua paleta, aplicada diretamente nos PNG editados. Em 1962 a
casa é sépia e âmbar. Em 1994 fica mais saturada e quente, com verdes e
laranjas. No presente é cinzenta com toques de azul. Quero que o presente pareça
melancólico mas ainda vivo, porque uma versão mais cinzenta que experimentei
ficou pesada demais. Os objetos do MetroCity, mais claros e alaranjados, são
ajustados à paleta base antes de entrarem no jogo.

Este princípio vem do pilar 2, A casa conta a história, porque o jogador deve
perceber em que época está só de olhar para a casa. Se tiver dúvidas sobre a cor
de um elemento, fico com a versão que deixa adivinhar a época sem mais nenhuma
pista.

### Princípio 2. As consequências são objetos

Uma mudança no passado aparece no presente como um objeto que muda de estado ou
que surge. No protótipo toda a gente reparou na jarra, que passou de colada a
inteira, mas ninguém deu pela mancha de humidade que desapareceu, por isso algo
que apenas desaparece não chega. Como 3 dos 5 jogadores do teste precisaram de
uma pista, no primeiro regresso ao presente a protagonista fica parada a olhar
para a divisão. Ao examinar um objeto alterado, diz uma frase curta e cheia de
dúvida.

É assim que se cumpre o pilar 1, Cada mudança deixa marca. Na dúvida, uma
consequência é sempre um objeto que muda de estado ou aparece, e nunca um que só
desaparece.

### Princípio 3. A geometria não muda

Por causa do pilar 4, Pequeno e completo, cada divisão usa a mesma planta nas
três épocas e só a decoração muda. Assim desenho 4 ou 5 divisões uma vez e
reaproveito-as, o que me deixa tempo para as acabar bem. Também ajuda o jogador a
comparar as épocas, porque reconhece sempre o espaço onde está. Se alguma época
parecer precisar de uma divisão diferente, mantenho a planta e mudo só os
objetos.

## 2. Ambiente

O Heirloom tem um ritmo calmo e não tem combate nem limites de tempo, por isso o ambiente vem quase todo da luz de cada época. Como a cor está pintada nos
PNG e a planta nunca muda, cada estado do jogo tem de se resolver com a paleta,
com os objetos e com poucos efeitos curtos. A direção das sombras segue sempre a
do pack Graduation Cat, para a casa continuar a parecer a mesma.

| Estado | Sensação | Luz | Contraste | Ritmo visual |
| ---- | ---- | ---- | ---- | ---- |
| Explorar o presente | Melancolia, silêncio, casa ainda habitada | Dia nublado, luz fria e difusa das janelas | Médio-baixo | Lento |
| Explorar 1962 | Aconchego, distância, lembrança | Fim de tarde, luz âmbar e suave | Baixo | Lento |
| Explorar 1994 | Vida, casa cheia, calor abafado | Sol de verão forte | Alto | Médio |
| Viagem no tempo | Suspensão, entrar numa fotografia | Fade de 0,4 s pela cor do papel | Nenhum | Instantâneo |
| Primeira consequência | Estranheza, dúvida | A do presente, com um flash curto | Médio-baixo | Pausa |
| Revelação e finais | Peso, aceitação | A do presente, sem efeitos novos | Médio | Muito lento |
| Menus, caderno e estatísticas | Intimidade, arrumação, leitura | Papel claro, fora do tempo | Alto no texto | Parado |

### Explorar as três épocas

O presente é onde o jogador passa mais tempo, por isso tem de ser calmo sem
cansar. A malva acinzentada dá a melancolia, e os poucos azuis, em janelas e
objetos de vidro, mostram que a casa ainda está viva. 1962 deve lembrar uma
fotografia antiga, com sombras suaves e pouco contraste. 1994 é a época mais
cheia de cor e de contraste, quase quente demais, porque quero que seja o
momento em que a casa parece mais viva. Assim, quando se volta ao presente, nota-se que a cor desaparece.

### Viagem e consequências

O fade de 0,4 s passa pela cor do papel das fotografias em vez de passar por
preto. O preto parece um corte, e a cor do papel dá a ideia de entrar na fotografia.

Na primeira vez que o presente aparece mudado, a cena fica parada enquanto a
protagonista olha para a divisão, sem nenhum efeito, para o jogador ter tempo de
comparar. Quando uma consequência aparece, há um único flash curto e com pouca
opacidade, na cor da época que a causou. Um flash único protege jogadores
sensíveis a luz intermitente, e mesmo assim há uma opção nas definições para o
desligar.

### Revelação, finais e ecrãs de leitura

Os finais usam a paleta do presente sem filtros novos. O que muda entre eles são
os objetos e as fontes de luz da divisão, como um candeeiro aceso ou apagado e
cortinas abertas ou fechadas. Isto respeita o Princípio 2 e não cria trabalho
extra. Os menus, o caderno de pistas e o ecrã de estatísticas ficam fora do
tempo, com a mesma aparência de papel em qualquer época, como explico na secção 4.

## 3. Formas

O pack Graduation Cat é feito de retângulos com cantos suaves, móveis
arredondados e linhas retas, e é daí que vem o aconchego da casa. Mantenho essa
base em tudo. O que interessa ao jogador destaca-se pelo contraste de claro e escuro, pelo
espaço livre à volta e, nas consequências, por uma marca na própria silhueta.

### Silhuetas das personagens

A protagonista tem de ser encontrada num segundo, mesmo numa divisão cheia de
móveis. Para isso tem uma silhueta fechada, um contorno escuro contínuo e um
elemento fixo que a define, o rabo de cavalo com a fita branca (ver secção 5).
Para confirmar, converte-se o ecrã para tons de cinzento e ela tem de continuar a
ver-se logo.

Cada familiar tem um marcador de forma que nunca muda entre épocas, a forma do
cabelo. A idade mostra-se pelo cabelo grisalho e pela postura, dentro da grelha de
32x32. Entre épocas mudam no máximo a cor do cabelo, a postura e uma peça de
roupa, e a forma do cabelo fica igual, porque com tão poucos pixels a cara quase
não ajuda a reconhecer alguém.

### Geometria do espaço

As divisões são retângulos com paredes ortogonais e a mesma planta nas três
épocas. Quando um móvel é trocado de uma época para outra, o novo ocupa a mesma
área no chão, para não mudar caminhos nem colisões. Antes de um objeto do
MetroCity entrar no jogo, verifico se a espessura e a cor do contorno e o
arredondamento dos cantos batem com os do pack base.

### Formas de destaque e formas de apoio

| Tipo | Exemplos | Como se lê |
| ---- | ---- | ---- |
| Apoio | Paredes, chão, móveis sem interação | Pouco contraste interno, encostados às paredes |
| Interativo | Gavetas, cartas, objetos a examinar | Mais contraste de claro e escuro, chão livre à volta quando possível, contorno quando está ao alcance |
| Alterado | Jarra inteira, objeto novo no presente | Silhueta nova ou com uma marca partida ou diagonal, e poucos pixels da cor da época que causou a mudança |
| Fotografia | As fotografias que levam a outra época | Retângulo com moldura clara, a única forma assim na casa. As fotografias de família têm moldura escura, para não se confundirem com elas |

Como a casa é feita de horizontais, verticais e cantos suaves, uma linha diagonal
ou partida salta à vista sem precisar de texto. Por isso os objetos alterados
levam uma marca deste tipo, como uma racha, um remendo ou uma peça a mais, ou
mudam de silhueta. A jarra é o caso contrário: a original é que está colada, e a
alterada nota-se por estar inteira e pelos pixels da cor de 1962. Isto serve o
pilar 3, Curiosidade que vira culpa, porque mesmo uma mudança boa deixa um sinal.

As fotografias de cada época têm um formato próprio. As de 1962 têm a borda
recortada típica da altura, e as de 1994 têm cantos redondos e a data impressa
num canto.

### Gramática da interface

A interface parece o papel do caderno da protagonista. Usa retângulos com cantos
cortados de um pixel e é desenhada à mesma escala de pixel do jogo. O formato das
fotografias serve de ícone de época no caderno, e no ecrã de estatísticas cada
escolha aparece num cartão com esse formato. Nos diálogos, a opção selecionada
tem um pequeno marcador ao lado, para não depender só da cor.

## 4. Cores

### Paleta principal

| Cor | Hex | Significado |
| ---- | ---- | ---- |
| Rosa empoeirado | #c47f78 | A casa e a família, a cor do pack base que liga as três épocas |
| Vinho escuro | #663543 | Sombras e contornos, o valor mais escuro da casa |
| Âmbar | #cda172 | 1962 e tudo o que vem de lá |
| Laranja coral | #ee7e5c | 1994 e tudo o que vem de lá |
| Malva cinzenta | #877880 | O presente, a casa como está hoje |
| Azul acinzentado | #596e8b | O que ainda está vivo no presente e as ligações do caderno |
| Amarelo claro | #fff0a0 | Só o alcance de interação, nunca usado nos cenários |

O azul acinzentado é o azul do pack (#577e9d) depois da transformação do
presente.

### Temperatura por época

| Época | Cores medidas | Regras |
| ---- | ---- | ---- |
| 1962 | #b37b4f, #ba7f57, #945938, #6c412c, #cda172, #895c2a | Quente e pouco saturada, contraste baixo, sem azuis puros, verdes puxados para azeitona |
| 1994 | #da7f4c, #ee7e5c, #7b273b, #eeb368, #a0492e, #d64039 | A mais quente e saturada, contraste alto, sombras em vinho #7b273b e nunca em preto |
| Presente | #877880, #907c88, #6b525e, #473845, #a69da5, #5f5948, #687b5d | Fria e neutra, saturação baixa, azul só em acentos |

Na sala de teste, o presente ficou mais malva do que azul, porque o pack base é
rosado, e 1994 não mostrou verdes. Por isso os azuis do presente e os verdes de
1994 têm de vir de objetos escolhidos para isso. No presente são janelas e
vidros. Em 1994 são plantas, tecidos e cortinas claramente verdes, presentes em
todas as divisões dessa época.

A protagonista fica fora das transformações e tem cores próprias, iguais em todas
as épocas: cabelo ruivo escuro e roupa azul (ver secção 5). Assim destaca-se em
qualquer divisão. É a única exceção ao Princípio 1.

### Cores com significado

| Uso | Cor | Reforço sem cor |
| ---- | ---- | ---- |
| Alcance de interação | Contorno de 1 px em #fff0a0 | Pulsa devagar e o cursor muda para uma lupa ou uma mão, conforme a ação |
| Objeto alterado no presente | Poucos pixels da cor da época que o causou | Silhueta nova ou marcada e a frase da protagonista |
| Flash de 1962 | #e8c890, claro e pouco saturado | Ícone da fotografia de borda recortada |
| Flash de 1994 | #e0603a, médio e saturado | Ícone da fotografia de cantos redondos |
| Ligações no caderno | #596e8b | Linha contínua para pista confirmada, tracejada para suspeita |

O amarelo do contorno é mais claro do que qualquer cor das três épocas, mas o
#cda172 de 1962 e o #eeb368 de 1994 ficam perto, por isso tenho de o testar nas
duas.

### Cores da interface

A interface usa a mesma paleta em todas as épocas, porque pertence ao caderno da
protagonista, que vive no presente. Também dá ao jogador uma referência fixa
enquanto a casa muda e evita fazer três versões de cada ecrã.

| Cor | Hex | Uso |
| ---- | ---- | ---- |
| Papel | #efe4d2 | Fundo dos menus, do caderno e das caixas de diálogo |
| Tinta | #3a2c35 | Texto principal, com um contraste de cerca de 10 para 1 sobre o papel |
| Tinta clara | #6f606a | Texto secundário e opções já escolhidas |
| Azul das ligações | #596e8b | Ligações entre pistas no caderno |
| Linhas do papel | #d9c9b0 | Linhas e margem das folhas, só para decorar |
| Papel claro | #faf3e6 | Borda das fotografias e parte clara dos ícones |

No ecrã de estatísticas, as percentagens aparecem sempre em número e a escolha do
jogador leva um marcador além da cor.

### Daltonismo

O par mais arriscado é o âmbar de 1962 e o coral de 1994, que se confundem com
deuteranopia. Por isso os flashes diferem muito em claridade e mostram o ícone da
época, e o som de cada época fica para a parte de áudio. Nenhuma informação
depende só da cor, e cada ecrã tem de passar no teste em tons de cinzento e num
simulador de daltonismo.

## 5. Personagens

As personagens são montadas com as peças do pack de personagens do MetroCity, de
32x32: um corpo, uma roupa e um cabelo, desenhados por esta ordem. Cada peça tem
6 frames por direção, para baixo, para a direita, para cima e para a esquerda, e
a sombra é uma imagem à parte.

### Protagonista

A Inês tem o cabelo ruivo escuro apanhado num rabo de cavalo, com uma fita
branca, e veste roupa azul. O elemento fixo que a define é o rabo de cavalo com a
fita, que se vê nas quatro direções. O ficheiro é o
`assets/art/characters/char_ines.png`, igual em todas as épocas.

Testei-a numa sala de cada época. No pior caso, 2% dos pixels dela ficam
parecidos com o chão, e em tons de cinzento continua a ver-se. O cabelo castanho
chegava aos 12% em 1962, por isso ficou de fora.

### Família

| Personagem | Época | Roupa | Cabelo, o marcador que não muda |
| ---- | ---- | ---- | ---- |
| Amélia | 1962, 22 anos | Vestido rosa empoeirado | Ondulado pelo queixo, castanho |
| Amélia | 1994, 54 anos | O mesmo vestido, em verde | A mesma forma, grisalho |
| Artur | 1962, 25 anos | Fato escuro e camisa branca | Curto com risco, quase preto |
| Artur | 1994, 57 anos | Camisa branca e calças escuras | A mesma forma, grisalho |
| Henrique | 1962, 20 anos | Camisa branca e calças escuras | Franja caída para o lado, castanho |
| Rui | 1994, 33 anos | Camisola vermelha e calças de ganga | Curto e liso, castanho |
| Teresa | 1994, 31 anos | Camisola rosa e saia azul | Liso pelo queixo, castanho |

A família passa pelas transformações da época, menos a pele, que ficava amarelada
em 1994. O pack só tem uma altura e uma postura, por isso a idade da Amélia e do
Artur em 1994 mostra-se com o cabelo grisalho e com a postura retocada à mão. Os
sprites da família fazem-se no vertical slice, com os diálogos.

### Retratos dos diálogos

A Amélia, o Artur, o Henrique, o Rui e a Teresa têm retrato na caixa de diálogo.
A Inês não tem, porque as frases dela aparecem por cima da cabeça.

| Regra | Valor |
| ---- | ---- |
| Tamanho | 64x64, dentro da caixa |
| Expressões | 3 por personagem: neutra, triste e zangada |
| Idades | A Amélia tem retratos de 1962 e de 1994. Os outros têm só os de uma época: o Artur e o Henrique de 1962, o Rui e a Teresa de 1994 |
| Total | 18 retratos |

Os retratos são desenhados de raiz e usam o mesmo cabelo e a mesma roupa do
sprite. Fazem-se no vertical slice. Se o tempo não chegar, a caixa de diálogo tem
de funcionar sem eles.

## 6. Cenários

Fica para depois. Escreve-se quando se desenharem as divisões da casa.

## 7. Interface

A interface imita o papel do caderno da protagonista e é igual em todas as épocas. Não há HUD
permanente durante a exploração. Enquanto se anda pela casa, só aparecem no ecrã
o contorno amarelo dos objetos ao alcance e o cursor, que muda conforme a ação:
lupa para examinar e mão para apanhar ou usar. Tudo o resto abre em papel por
cima do jogo: os diálogos, o caderno, os menus e as estatísticas. O jogo é de
muita leitura, por isso o texto é o elemento mais importante da interface.

### Ecrãs e elementos

| Elemento | Como é |
| ---- | ---- |
| Diálogos | Caixa de papel na parte de baixo do ecrã, com o retrato de quem fala à esquerda, de 64x64, e o nome por cima do texto. Sem retrato, o texto ocupa a largura toda. As opções de escolha aparecem na mesma caixa, uma por linha, com um marcador ao lado da selecionada |
| Frases da protagonista | Pequena etiqueta de papel por cima da cabeça dela, sem caixa grande, para se ler como um pensamento. Fica no ecrã até o jogador se afastar ou clicar, com um tempo mínimo que depende do tamanho da frase |
| Caderno | Ocupa o ecrã todo, como um caderno aberto em duas páginas. Cada pista é um recorte com o ícone da época, e as ligações são linhas azuis, contínuas para pistas confirmadas e tracejadas para suspeitas |
| Aviso de pista nova | Aviso curto num canto, com o ícone do caderno, quando uma pista fica guardada |
| Ano da época | Ao chegar a uma época, o ano aparece escrito à mão, como nas costas de uma fotografia, durante cerca de 3 s. Depois desaparece, e continua visível no menu de pausa e no caderno |
| Estatísticas | Um cartão por escolha, com o formato da fotografia da época, a percentagem em número e um marcador na opção do jogador |

O ano ao chegar existe porque a época não pode depender só da cor. Com isso, o
Princípio 1 continua a valer para a casa, e quem é daltónico ou ainda está
confuso com a viagem no tempo, como aconteceu no teste do protótipo, também sabe
onde está.

### Estilo das folhas

As folhas parecem arrancadas do caderno da protagonista e seguem todas as mesmas
regras.

| Elemento | Como é |
| ---- | ---- |
| Folha | Fundo de papel, contorno de 1 px e sombra de 3 px para a direita e para baixo, os dois na cor da tinta |
| Margem | Furos de 4x4 px à esquerda, de 16 em 16 px, e uma linha vertical fina a seguir |
| Opções | Uma por linha, sobre as linhas do papel. A selecionada tem uma seta à esquerda e a linha por baixo na cor da tinta |
| Ordem das opções | Nas confirmações, a primeira é a que não altera nada, e já aparece selecionada |
| Ano | Escrito à mão, na cor da tinta |

### Tipografia

A letra do jogo é a Pixel Operator, de Jayvee Enaguas, em pixel art e à mesma
escala de pixel do jogo. Os títulos usam o negrito e o texto usa a normal, os
dois a 16 px. As maiúsculas ficam com 9 px de altura na resolução base, o que dá
18 px numa janela de 1280x720.

A letra só fica nítida em múltiplos de 16 px. Por isso, a opção de texto maior
nas definições usa a mesma letra a 32 px, e em cada linha cabe metade do texto.
Com essa opção, o caderno mostra menos pistas por página e passa a ter mais
páginas.

Os ficheiros estão em `assets/fonts/pixel-operator/`, importados sem suavização,
sem hinting e sem posições entre pixels. A letra não tem os símbolos º e ª, por
isso os textos do jogo não os usam.

Os títulos do caderno podem usar uma letra com ar de escrita à mão, mas só em
palavras soltas. Os textos longos ficam sempre na letra normal. As duas letras
têm de ter todos os caracteres do português (á, à, â, ã, ç, é, ê, í, ó, ô, õ, ú)
e uma licença que permita usá-las no jogo, registada no `CREDITS.md`.

### Ícones e animação

Os ícones são pixel art de 16x16 na resolução base, com contorno na cor da tinta
e preenchimento em poucas cores da paleta da interface. Os ícones de época são
as duas fotografias, a de borda recortada para 1962 e a de cantos redondos para
1994.

As teclas (WASD, setas, I e Esc) e o rato vêm de um pack da CraftPix, com as
cores passadas para a paleta da interface. As teclas têm 16x16. O rato é a exceção
ao tamanho e tem 48x85, porque se estraga ao reduzir. Os ícones estão em
`assets/art/packs/craftpix-keyboard-mouse/edited/`, e o pack original fica fora
do repositório, como explica o `CREDITS.md`.

Há também ícones de comando, de outro pack da CraftPix e com as mesmas cores: o
comando inteiro, com 107x74, e os botões A, B, X e Y e o analógico, com 16x16.
Estão em `assets/art/packs/craftpix-gamepads/edited/`. O jogo ainda não funciona
com comando, por isso estes ícones não aparecem em nenhum ecrã.

As animações são curtas e suaves. As folhas de papel deslizam ou abrem em 0,15 a
0,2 s, sem saltos nem ressaltos. Nada pisca, a não ser o contorno de interação,
que pulsa devagar, e o flash das consequências, que se pode desligar (ver
secção 2).

### Comandos e acessibilidade

Os menus e as escolhas dos diálogos funcionam com o rato e também com o teclado,
com as setas ou os números e o Enter. Nenhuma informação depende só da cor, como
explica a secção 4.

### Figma

Os ecrãs da interface desenham-se no Figma, na equipa ISTEC Projects, com a
resolução base do jogo e a paleta da interface da secção 4. O que se decidir no
Figma tem de respeitar esta secção.

O ficheiro é o
[Heirloom - Ecrãs](https://www.figma.com/design/TzUi7R7ii0nWFDKEFFIvRm). Tem os
ecrãs do MVP, os que chegam depois e a planta de cada divisão em cada época.

## 8. Normas dos assets

### Resolução e janela

| O quê | Valor |
| ---- | ---- |
| Tiles | 32x32 |
| Objetos | Múltiplos de 32 px, por exemplo 32x64 para uma cama ou 64x32 para um sofá |
| Personagens | Frames de 32x32 (ver secção 3) |
| Resolução base | 640x360, onde cabem 20x11 tiles |
| Janela padrão | 1280x720 (escala ×2) |
| Ecrã cheio | 1920x1080 (escala ×3) |
| Tamanho máximo de uma divisão | 20x11 tiles, para caber num ecrã |
| Faixa por baixo da divisão | 8 px em #3a2c35, porque 11 tiles têm 352 px e o ecrã 360 |

A escala é sempre inteira, para os pixels ficarem todos do mesmo tamanho. O jogo é
desenhado a 640x360 e depois ampliado (modo `viewport`). Cada divisão cabe num
ecrã e a câmara fica fixa enquanto o jogador está nessa divisão. Com a câmara
parada, a arte fica com os pixels perfeitos sem o movimento aos saltos que este
modo dá a uma câmara que segue a personagem.

### Formato e nomes

Os ficheiros são PNG RGBA. A semi-transparência só se usa em sombras e vidros,
como já acontece nos dois packs.

Os ficheiros dos packs mantêm o nome original. As versões de cada época ficam em
`assets/art/packs/<pack>/edited/<época>/`, com as pastas `1962`, `1994` e
`presente`, e levam a época no fim do nome, por exemplo
`Bathroom-Sheet_1962.png`. Assim, quando há várias épocas abertas no editor,
percebe-se logo qual é qual, e as três versões do mesmo objeto ficam juntas numa
lista ordenada por nome.

Os assets feitos por mim seguem `[categoria]_[nome]_[época].png`, em minúsculas,
sem acentos nem espaços, por exemplo `obj_jarra_colada_presente.png`. As
categorias são `tile`, `obj`, `char`, `ui`, `icon` e `fx`. Um asset igual nas três
épocas, como os da interface, não leva época no nome.

### Processo por época

1. Parte-se sempre do ficheiro em `original/`, que nunca é alterado.
2. Só no MetroCity: ajustam-se as cores à paleta da Graduation Cat, porque os
   sprites são mais claros e mais alaranjados.
3. Aplica-se a transformação da época e guarda-se o resultado em
   `edited/<época>/`.
4. Correções à mão depois da transformação só usam cores da paleta dessa época
   (ver secção 4).

| Época | Transformação |
| ---- | ---- |
| 1962 | Gradient map sépia de (40, 22, 10) para (170, 110, 55) e para (250, 225, 175), misturado a 70% com o original |
| 1994 | Saturação ×1,45, contraste ×1,08 e tom RGB (1,06, 1,08, 0,88) |
| Presente | Saturação ×0,45, tom RGB (0,90, 0,95, 1,08) e brilho ×0,95 |

Estas transformações dão só a base de cada época, e a transparência original
mantém-se. As plantas, as janelas e os objetos que contam a história retocam-se
depois à mão.

A versão de cada época tem exatamente o mesmo tamanho e as mesmas posições de
tiles do original. Assim o mesmo `TileSet` serve para as três épocas e só muda a
textura.

A protagonista não passa por este processo e usa sempre as mesmas cores (ver
secção 4).

### Regras para misturar packs

- Só se usam packs de 32x32 vistos de cima. Nenhum pack de 16x16 é ampliado,
  porque os pixels ficavam com o dobro do tamanho dos outros.
- Os objetos têm um contorno escuro de 1 px e a mesma direção de luz da
  Graduation Cat.
- A Graduation Cat é a base da casa. Outro pack só entra para o que a base não
  tem, e passa primeiro pelo ajuste de cores.
- Cada pack fica registado no `CREDITS.md`, com o autor, o link e a licença. O
  original da Graduation Cat fica fora do repositório, como explica o
  `CREDITS.md`.

### Definições do Godot

| Definição | Valor |
| ---- | ---- |
| Filtro de textura por omissão | `Nearest`, para os sprites não ficarem desfocados |
| Mipmaps | Desligados |
| Compressão | `Lossless` |
| Viewport | 640x360 |
| Janela | 1280x720 |
| Modo de escala | `viewport`, com escala inteira |

Os `.import` atuais já estão sem mipmaps e em `Lossless`. O filtro `Nearest` e as
definições da janela ainda não estão no projeto. Os nomes destas definições no
Godot 4.7 estão no ADR-0004.

### Orçamento

O projeto só tem definido o objetivo de 60 fps. Não há orçamento de memória nem
de draw calls. Para referência, os dois packs ocupam cerca de 6,6 MB por época
quando carregados sem compressão, cerca de 20 MB nas três épocas. Se cada divisão
carregar só a época atual, fica em cerca de 7 MB, o que é pouco para um jogo de
PC.

## 9. Referências

Fica para depois. Escreve-se no fim, a partir das referências do documento de conceito.
