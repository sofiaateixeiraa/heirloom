# Protótipo de conceito: Heirloom

Protótipo descartável. Este código não é para o jogo final.

## Hipótese

Se o jogador mudar um objeto em 1962 e voltar ao presente, repara sozinho no que
mudou e liga-o ao que fez. Conta como sucesso se pelo menos 3 em cada 4 pessoas
o apontarem nos 2 minutos depois de voltarem, sem ajuda.

## O que tem

- Uma sala em duas épocas (hoje e 1962), em vista de cima.
- WASD ou setas para andar. O rato examina e usa os objetos quando a personagem está perto.
- A fotografia na mesa faz a viagem entre as épocas.
- Duas mudanças possíveis em 1962:
  - pôr a jarra na estante, longe da borda da mesa.
  - fechar a janela.
- Objetos que só se examinam (relógio, rádio) e diferenças naturais entre épocas
  (cores, caixas, relógio parado, sofá tapado).

## Como correr

1. Abrir `project.godot` desta pasta no Godot 4.7.2 .NET.
2. Carregar em Build e depois em F5.

Pela linha de comandos, a partir desta pasta:

```
dotnet build
godot --path .
```

Cada sessão escreve um registo das ações e dos tempos em
`%APPDATA%\Godot\app_userdata\Heirloom Concept\playtest_log.txt`. A linha
"examinou ... depois de voltar" dá o tempo até a pessoa ir ver um objeto que mudou.

## Como testar com outras pessoas

1. Dizer só isto: "Estás na casa da tua avó. A fotografia na mesa leva-te a 1962."
2. Não ajudar nem explicar. Observar em silêncio.
3. Quando a pessoa voltar ao presente pela primeira vez depois de mexer em algo,
   começar a contar 2 minutos.
4. No fim, perguntar: "O que mudou na sala? Porquê?" e depois "O que foi confuso?"
5. Guardar o ficheiro de registo de cada pessoa.

## Estado

Concluído com o veredicto avançar, a confirmar com testes a 3 a 5 pessoas
que não conheçam o jogo. O relatório completo está em [REPORT.md](REPORT.md).

## Resultados

- A hipótese confirmou-se no meu teste: reparei na jarra 4,4 segundos depois
  de voltar ao presente.
- Uma coisa que desaparece (a mancha) nota-se menos do que uma coisa que muda de
  estado (a jarra). Na primeira volta, a mancha passou despercebida.
- Faltava uma reação da personagem. Foi acrescentada uma frase na primeira
  pessoa, com dúvida, que só aparece depois de o jogador examinar um objeto que
  mudou.
- A vista de cima funciona com WASD e fica como a perspetiva do jogo.
