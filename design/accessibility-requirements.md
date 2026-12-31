# Requisitos de acessibilidade

> **Estado**: Aprovado\
> **Criado**: 2026-12-30\
> **Atualizado**: 2026-12-30\
> **Nível**: Basic, com extras

## Nível de acessibilidade

O nível do Heirloom é o Basic, com alguns extras.

| Nível | O que garante |
| ---- | ---- |
| Basic | Texto legível, nada só por cor, volumes separados e sem risco de fotossensibilidade |
| Standard | Basic, mais remapeamento de comandos, legendas com orador, tamanho de texto ajustável, modo para daltonismo e sem tempos obrigatórios |
| Comprehensive | Standard, mais leitor de ecrã nos menus, áudio mono, redução de movimento e sinais visuais para o som |
| Exemplary | Comprehensive, mais legendas personalizáveis, alto contraste e auditoria externa |

O jogo não tem combate nem reflexos, joga-se com rato e teclado e tem muita leitura. A maior barreira está no texto, por isso é aí que gasto o esforço. O Basic cabe no tamanho do projeto, e os extras são coisas que os GDD e o guia de arte já preveem.

| Extra | Porquê | Quando |
| ---- | ---- | ---- |
| Texto maior, a 32 px | O jogo é de muita leitura | Vertical slice |
| Desligar o flash | Há jogadores sensíveis a mudanças bruscas de luz | Vertical slice |
| Menus e escolhas com o teclado | Ajuda quem tem dificuldade em usar o rato | MVP e vertical slice |

De fora ficam o remapeamento de teclas, o leitor de ecrã e o suporte a comando.

## Visual

| Requisito | Regra | Quando | Estado |
| ---- | ---- | ---- | ---- |
| Tamanho do texto | 16 px na resolução base, com maiúsculas de 18 px a 1280x720 e de 27 px a 1920x1080 | MVP | Previsto |
| Texto maior | A mesma letra a 32 px, ligada nas definições | Vertical slice | Por fazer |
| Contraste | Pelo menos 4,5 para 1 no texto e 3 para 1 em ícones, marcadores e linhas que dão informação. As linhas e a margem do papel são só decoração | MVP | Por fazer |
| Nada só por cor | Cada informação com cor tem um segundo sinal (tabela abaixo) | MVP | Previsto |
| Fotossensibilidade | Um só flash, com opacidade máxima de 0,3 e 0,4 s, sem piscar nem sobrepor outro | MVP | Previsto |
| Desligar o flash | Tira a cor e mantém a pausa e o ícone | Vertical slice | Por fazer |
| Movimento no ecrã | Sem tremer o ecrã nem saltos, e folhas que abrem em 0,15 a 0,2 s | MVP | Previsto |

| Onde há cor | O que diz | Segundo sinal |
| ---- | ---- | ---- |
| Contorno amarelo | Objeto ao alcance | Pulsa devagar e o cursor muda |
| Objeto alterado | Época que causou a mudança | Silhueta nova ou marcada e frase da Inês |
| Flash | Época que causou a mudança | Ícone da fotografia dessa época |
| Casa | Época atual | Ano à chegada e no menu de pausa |
| Menus e diálogos | Opção selecionada | Seta ou marcador ao lado |
| Ligações do caderno | Pista confirmada ou suspeita | Linha contínua ou tracejada |
| Estatísticas | Escolha do jogador | Marcador e percentagem em número |

Os testes são em tons de cinzento e num simulador de daltonismo. Não há aviso de fotossensibilidade ao arrancar, porque o único flash é suave e não se repete em série.

## Motora

| Requisito | Regra | Quando | Estado |
| ---- | ---- | ---- | ---- |
| Sem reflexos | Nenhuma ação tem tempo limite nem pede carregar depressa ou várias vezes | MVP | Previsto |
| Andar | WASD ou setas, pela posição das teclas, sem precisar de duas teclas ao mesmo tempo | MVP | Previsto |
| Menus e escolhas | Funcionam só com o teclado, com setas, números nos diálogos, Enter e Esc | MVP e vertical slice | Previsto |
| Cliques repetidos | O segundo clique de um duplo clique nunca confirma nada | MVP | Previsto |

Para andar é preciso manter a tecla carregada e para mexer nas coisas da casa é preciso o rato. No MVP não há alternativa a nenhuma das duas, e a do rato fica por decidir no vertical slice.

## Cognitiva

| Requisito | Regra | Quando | Estado |
| ---- | ---- | ---- | ---- |
| Pausa | O Esc para o jogo e os tempos, exceto durante uma viagem ou um reinício, que duram pouco | Depois do teste do MVP | Previsto |
| Texto ao ritmo do jogador | As frases ficam até o jogador se afastar ou clicar, e os diálogos esperam por ele | MVP e vertical slice | Previsto |
| Escolhas sem tempo | Nenhuma escolha tem contagem, e as confirmações abrem na opção que não altera nada | MVP | Previsto |
| Ajudas | Cada folha de ajuda aparece quando é precisa e não bloqueia o jogo | MVP | Previsto |
| Onde estou | O ano aparece à chegada e, depois do teste do MVP, também no menu de pausa | MVP | Previsto |

## Auditiva

O MVP não tem som e o jogo não tem voz. Quando houver som:

| Requisito | Regra | Quando | Estado |
| ---- | ---- | ---- | ---- |
| Volumes | Música e efeitos com volume separado, nas definições e na pausa | Full Vision | Por fazer |
| Nada só pelo som | Tudo o que um som diz também se vê no ecrã | Full Vision | Por fazer |

## Plataforma

O jogo é só para PC com Windows, com rato e teclado, e não tem comando. Não usa as APIs de acessibilidade do sistema nem leitor de ecrã.

## Matriz por sistema

Cada sistema novo no índice de sistemas ganha uma linha aqui.

| Sistema | Barreira principal | O que a resolve | Estado |
| ---- | ---- | ---- | ---- |
| Estado do mundo | Nenhuma, não tem ecrã | Não se aplica | Resolvido |
| Viagem no tempo | Mudança de cor no ecrã | Transição suave e ano à chegada | Previsto |
| Divisões e variantes por época | Época e mudanças dadas pela cor | Ano, silhuetas e frases | Previsto |
| Inventário | Uso do rato | Setas e Enter | Previsto |
| Movimento | Tecla mantida | Sem alternativa | Limitação |
| Interação | Precisa do rato | Questão em aberto | Por decidir |
| Feedback de consequências | Flash e cor | Flash suave, ícone e opção de desligar | Previsto |
| Interface e menus | Texto pequeno e contraste | Letra em múltiplos de 16 px e contraste mínimo | Previsto |
| Introdução | A ajuda não se volta a ver | Sem alternativa | Limitação |
| Diálogo | Muito texto e escolhas | Sem tempo limite, teclado e texto maior | Por fazer |
| Caderno de pistas | Muito texto e muitas pistas | Texto maior, ícones de época e tipos de linha | Por fazer |
| Definições e acessibilidade | Encontrar as opções | Acessíveis pela pausa | Por fazer |
| Finais | Muito texto | Ritmo do jogador e texto maior | Por fazer |
| Gravação | Perder o progresso | Por definir no GDD | Por fazer |
| Base de dados | Nenhuma, não tem ecrã | Não se aplica | Resolvido |
| API | Nenhuma, não tem ecrã | Não se aplica | Resolvido |
| Estatísticas de escolhas | Escolha marcada pela cor | Marcador e percentagem em número | Por fazer |
| Áudio | Informação só pelo som | Sinal no ecrã e volumes separados | Por fazer |
| Cache local SQLite | Nenhuma, não tem ecrã | Não se aplica | Resolvido |

## Plano de testes

As capturas ficam em `production/qa/evidence/`. Todos os testes estão por fazer.

| Teste | Como | Passa quando |
| ---- | ---- | ---- |
| Contraste | Medir as cores finais | 4,5 para 1 no texto e 3 para 1 em ícones, marcadores e linhas que dão informação |
| Cor | Capturas em tons de cinzento e num simulador de daltonismo | Não se perde informação |
| Tamanho do texto | Capturas a 1280x720 e 1920x1080, a 16 e 32 px | Tudo se lê e nada fica cortado |
| Teclado | Percorrer os menus e as escolhas sem rato | Tudo se alcança e confirma |
| Flash | Ver a primeira consequência com o flash ligado e desligado | Há um só flash, e sem cor quando está desligado |

## Limitações assumidas

| O que fica de fora | Quem é afetado | O que atenua |
| ---- | ---- | ---- |
| Remapeamento de teclas | Quem precisa de outras teclas | WASD e setas, pela posição das teclas |
| Andar sem manter a tecla | Quem não consegue manter uma tecla carregada | Nada é contra o tempo |
| Leitor de ecrã | Jogadores cegos ou com pouca visão | Texto maior e contraste |
| Comando | Quem só joga com comando | Nada |
| Modos para daltonismo | Jogadores daltónicos | Nada depende só da cor |
| Escala livre da interface | Quem precisa de outros tamanhos | Texto a 32 px |
| Controlo de brilho | Quem vê mal em cenas escuras | O brilho do próprio ecrã |
| Rever as ajudas | Quem se esquece dos comandos | Cada ajuda espera até ser precisa |

## Histórico de auditorias

Ainda não houve nenhuma auditoria.

## Recursos externos

| Recurso | Ligação | Para quê |
| ---- | ---- | ---- |
| WCAG 2.1 | https://www.w3.org/TR/WCAG21/ | Contraste e tamanho do texto |
| Game Accessibility Guidelines | https://gameaccessibilityguidelines.com | Lista de verificação para jogos |
| Coblis | https://www.color-blindness.com/coblis-color-blindness-simulator/ | Simular daltonismo nas capturas |

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| Há uma tecla para mexer nos objetos sem rato? | GDD das definições e acessibilidade | Vertical slice |
| As folhas e as ajudas cabem no ecrã com o texto a 32 px? | GDD das definições e acessibilidade | Vertical slice |
| O contorno amarelo vê-se bem em 1962 e em 1994? | Guia de arte | MVP |
