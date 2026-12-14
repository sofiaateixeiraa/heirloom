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

## Estado

Concluído. Testei com 5 pessoas e decidi avançar com algumas mudanças. O
relatório completo está em [REPORT.md](REPORT.md).

## Resultados

- Toda a gente reparou na jarra em menos de 2 minutos, mas só 2 das 5 pessoas
  perceberam sozinhas que a mudança vinha do que tinham feito em 1962.
- Quem precisou de ajuda ainda estava a habituar-se aos comandos e à viagem no
  tempo. O jogo vai ter uma introdução para isso.
- A jarra, que muda de estado, nota-se muito mais do que a mancha, que
  desaparece.
- A vista de cima com WASD fica.
