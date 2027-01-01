# Prova da história 1-1: cena, janela, escala e camadas

> **História**: `production/epics/arranque-e-dados/story-001-cena-janela-escala-e-camadas.md`\
> **Tipo**: Visual/Feel\
> **Criado**: 2027-01-01\
> **Atualizado**: 2027-01-01\
> **Versão**: Branch `feat/main-scene`, a partir do commit `1c96540`

## O que foi verificado

A escala da janela, a faixa por baixo da divisão, a ordem de desenho dentro da
`Casa` e os números das camadas. As capturas foram feitas com a cena de teste
`tests/integration/jogo/CenaDeEscala.tscn`, que abre `Jogo.tscn` e lhe junta uma
divisão de teste.

## Resultados

| # | Critério | Resultado | Notas |
| ---- | ---- | ---- | ---- |
| 1 | Cada pixel ocupa 2x2 a 1280x720 e 3x3 a 1920x1080 | Passou | A imagem de teste de 64x64 foi medida pixel a pixel nas duas capturas, sem diferenças |
| 2 | Faixa de 8 px em `#3a2c35` por baixo da divisão de 352 px | Passou | 16 px na captura a 2x e 24 px na captura a 3x |
| 3 | Na `Casa`, um nó mais acima fica atrás de um nó mais abaixo, com um dentro da divisão aberta e o outro fora | Passou | Dois pares de quadrados, um com o de baixo fora da divisão e outro com o de baixo dentro |
| 4 | `CamadasDeDesenho` tem as camadas de 0 a 8 do ADR-0004 | Passou | Confirmado no código |

A imagem e os nós de teste não estão em `Jogo.tscn`.

## Capturas

| # | Ficheiro | O que mostra | Critérios |
| ---- | ---- | ---- | ---- |
| 1 | `story-001-cena-janela-escala-e-camadas/01-escala-1280x720.png` | A cena de teste numa janela de 1280x720 | 1, 2 e 3 |
| 2 | `story-001-cena-janela-escala-e-camadas/02-escala-1920x1080.png` | A cena de teste em ecrã inteiro a 1920x1080 | 1, 2 e 3 |

## Condições

- Godot 4.7.2 .NET, no Windows 11, com uma NVIDIA GeForce RTX 4050 Laptop
- O projeto compila sem avisos e `Jogo.tscn` abre sem erros na consola

## Observações

Os cantos arredondados na captura a 1280x720 são da janela do Windows 11.

## Aprovação

| Papel | Nome | Data | Assinatura |
| ---- | ---- | ---- | ---- |
| Responsável | Sofia | 2027-01-01 | [x] Approved |
