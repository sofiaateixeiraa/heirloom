# ADR-0001: Arquitetura de três camadas para as estatísticas de escolhas

> **Estado**: Aceite\
> **Criado**: 2026-12-20\
> **Atualizado**: 2027-01-01\
> **Conceito**: `design/gdd/game-concept.md`

## Resumo

O jogo mostra no fim de cada capítulo a percentagem de jogadores que fez cada
escolha, e para isso as escolhas de todos têm de ficar num sítio central. Decidi
usar três camadas: o jogo em Godot só fala com uma API em ASP.NET Core, e só a
API fala com a base de dados em SQL Server.

## Contexto

### O problema

O Heirloom mostra a percentagem de jogadores que fez cada escolha, como o *Life
is Strange*. Isto só funciona se as escolhas de todos os jogadores ficarem num
sítio central, e é preciso decidir já como o jogo, o servidor e a base de dados
falam entre si. O modelo de dados está feito, e os GDD da API e das estatísticas
dependem desta decisão.

### Limitações

- O jogo é feito em Godot 4.7.2 com C# e a API em ASP.NET Core, por isso partilham a linguagem.
- O servidor corre no meu computador (localhost ou rede local) nos testes e na defesa. O alojamento online é um extra, só se sobrar tempo.
- As credenciais da base de dados nunca podem ficar no jogo, porque o jogo vai para as mãos de quem joga.
- Do jogador só se guarda um ID anónimo, sem dados pessoais (RGPD).
- O projeto é individual e acaba no fim de fevereiro de 2027. A API e a base de dados acrescentam 1 a 2 semanas ao âmbito.
- Tenho o SQL Server instalado e os scripts da base de dados já estão escritos e testados nele.

### Requisitos

- Guardar as 4 mudanças principais e a escolha final de cada jogador.
- Devolver a percentagem de jogadores por opção, contando cada jogador uma só vez, pela primeira partida em que respondeu.
- Sem ligação ao servidor, a partida continua, o ecrã mostra "estatísticas indisponíveis" e as escolhas feitas nesse momento são enviadas quando voltar a haver ligação.
- Um pedido à API nunca pode bloquear a imagem do jogo.

## Decisão

Uso uma arquitetura de três camadas. O jogo é a apresentação, a API em ASP.NET
Core Web API é a lógica de negócio e a base de dados em SQL Server são os dados.
O jogo só fala com a API, por HTTP e com JSON. Só a API fala com a base de
dados, e só ela tem a cadeia de ligação. As percentagens são calculadas na base
de dados, pela consulta de `database/percentagens.sql`, e o jogo só as mostra.

O jogo envia cada escolha logo que ela é feita, uma chamada por escolha. O ID
anónimo é um GUID aleatório que o jogo cria na primeira vez que abre. Fica num
ficheiro à parte dos saves, para ser o mesmo quando se começa um jogo novo, senão
a mesma pessoa contava duas vezes nas percentagens. O ID da partida também é um
GUID criado pelo jogo e fica no save, para a partida ser a mesma quando se
continua noutro dia.

Não há autenticação. A API aceita só escolhas e opções que existem no catálogo,
uma resposta por escolha em cada partida, e limita o número de pedidos por
origem.

Cada pedido que grava dados fica escrito num ficheiro local em JSON antes de ser
enviado, e só sai de lá quando a API lhe responde. Isto vale para o registo da
partida, para as escolhas e para o fim da partida. Se a API não responder dentro
do tempo limite, o jogo continua e tenta outra vez na escolha seguinte e quando
o jogo abre. Os pedidos seguem sempre pela ordem em que foram feitos, para a
primeira partida de cada jogador ser registada primeiro.

As datas guardadas na base de dados são as de quando o servidor recebe os
pedidos. Numa partida feita sem ligação, ficam mais tarde do que a hora a que a
pessoa jogou.

### Diagrama

```text
+------------------+   HTTP + JSON   +--------------------+   SQL   +-----------+
| Jogo (Godot, C#) | --------------> | API (ASP.NET Core) | ------> |    SQL    |
| mostra e envia   | <-------------- | valida e calcula   | <------ |  Server   |
+------------------+  percentagens   +--------------------+         +-----------+
   Apresentação                         Lógica de negócio               Dados
```

O jogo nunca liga à base de dados, e nenhuma credencial passa pelo jogo.

### Pedidos da API

Estes são os quatro pedidos que a API tem de oferecer. O formato exato do JSON
fica no GDD da API.

| Pedido | O que faz |
| ---- | ---- |
| `POST /api/partidas` | O jogo envia o ID do jogador e o ID da partida, ambos criados por ele. A API regista o jogador, se for novo, e a partida. Responde 201, e repetir o pedido não cria outra partida |
| `POST /api/partidas/{idPartida}/respostas` | Envia `idEscolha` e `numOpcao`. Responde 201 se ficou registada, 409 se essa escolha já tinha resposta nessa partida, 400 se a escolha ou a opção não existem e 404 se a partida não está registada |
| `POST /api/partidas/{idPartida}/fim` | Marca o fim da partida |
| `GET /api/escolhas/{idEscolha}/percentagens` | Devolve, para cada opção, o número, a descrição, o número de jogadores e a percentagem |

Os números das escolhas e das opções são os de `database/dados_iniciais.sql`.

### Regras de implementação

- O jogo nunca deve abrir uma ligação à base de dados nem conter uma cadeia de ligação, um utilizador ou uma palavra-passe.
- A cadeia de ligação da API deve ficar fora do repositório, em `dotnet user-secrets` ou numa variável de ambiente.
- Os pedidos HTTP do jogo devem ser assíncronos, com tempo limite, e nunca podem bloquear o ciclo do jogo. O valor inicial do tempo limite é 3 segundos e é um valor de configuração.
- Uma falha da API nunca deve interromper o jogo nem mostrar um erro ao jogador, só "estatísticas indisponíveis".
- Um pedido só deve sair do ficheiro local quando a API responde 200, 201, 409 ou 400. O 409 quer dizer que a escolha já estava guardada, e o 400 nunca vai ser aceite, por isso não vale a pena repetir. Com um 404, o jogo deve registar a partida e repetir. Em todos os outros casos o pedido fica no ficheiro.
- O ficheiro dos pedidos por enviar deve ficar à parte dos saves. Se estiver estragado, o jogo deve começar um novo e continuar.
- O endereço da API deve estar num ficheiro de configuração, nunca no código.
- O jogo deve usar uma só instância de `System.Net.Http.HttpClient` para todos os pedidos, com `PooledConnectionLifetime` definido.
- Os pedidos devem começar na thread principal, com `await` simples. Assim o código a seguir ao `await` volta à thread principal e pode mexer em nós e sinais. Com `ConfigureAwait(false)` ou `Task.Run` isso deixa de ser verdade, e é preciso usar `CallDeferred`.
- O cliente deve tratar `HttpRequestException` (servidor desligado) e `OperationCanceledException` (tempo limite), e nenhuma exceção pode ficar por tratar.
- Os pedidos a meio devem ser cancelados quando o jogo fecha, e uma resposta atrasada nunca deve mexer num nó que já foi libertado.
- O cálculo das percentagens deve ser feito na base de dados e nunca no jogo.
- A API nunca deve confiar no que recebe e deve validar todos os pedidos.
- O ID do jogador deve ser um GUID aleatório, sem qualquer dado pessoal, e a API não deve gravar endereços IP.
- O acesso aos dados deve ficar atrás de interfaces na API, para a lógica se poder testar sem a base de dados.

### Alojamento online

A API e a base de dados começam no meu computador. Se sobrar tempo depois de
tudo funcionar, passam para o plano gratuito do MonsterASP.NET, e o jogo deixa de
depender do meu computador e da minha rede. Escolhi este serviço porque aceita
ASP.NET Core e SQL Server no mesmo sítio, não pede cartão e tem os servidores na
União Europeia. No jogo só muda o endereço da API.

1. Criar o site e a base de dados SQL Server no painel do MonsterASP.NET.
2. Correr lá os scripts de `database/`, sem as linhas `CREATE DATABASE` e `USE`, porque a base de dados é criada no painel.
3. Publicar a API a partir do Visual Studio e pôr a cadeia de ligação nas variáveis de ambiente do site.
4. Pedir ao suporte que ative o HTTPS, que no plano gratuito só é ativado depois de a API estar publicada.
5. Mudar o endereço da API no ficheiro de configuração do jogo, antes de o dar a outras pessoas. As cópias já entregues ficam com o endereço antigo.

O plano gratuito tem limites. O site para quando não é usado, por isso o primeiro
pedido pode passar do tempo limite, mas a escolha fica no ficheiro local e segue
depois. Ao fim de 6 meses sem uso, o site e a base de dados são arquivados. Não há
cópias de segurança, por isso tenho de as fazer eu. O serviço também não dá
garantias e não aceita projetos comerciais. Na defesa levo a versão local, para o
caso de a internet ou o serviço falharem.

## Alternativas consideradas

### Alternativa 1. O jogo liga-se diretamente à base de dados

- Como seria: o jogo usava um pacote de SQL Server em C# e fazia ele próprio as consultas.
- Vantagens: havia uma camada a menos para construir e manter.
- Desvantagens: a cadeia de ligação, com utilizador e palavra-passe, ia dentro do jogo. Quem o descarregasse conseguia lê-la e alterar ou apagar os dados de todos. O SQL Server também teria de estar aberto à rede.
- Motivo da rejeição: contraria a regra de nunca pôr credenciais no jogo e deixa de ser uma arquitetura de três camadas.

### Alternativa 2. Só um ficheiro SQLite local

- Como seria: cada jogo guardava as suas escolhas num ficheiro no computador de quem joga.
- Vantagens: funcionava sempre, sem servidor nem ligação.
- Desvantagens: cada jogador só via as suas escolhas, por isso a percentagem de jogadores deixava de existir, e é isso que dá sentido às estatísticas. Também deixava de haver API e SQL Server.
- Motivo da rejeição: não resolve o problema. O ficheiro local serve só para guardar os pedidos até haver ligação.

### Alternativa 3. PostgreSQL em vez de SQL Server

- Como seria: a mesma arquitetura, com outra base de dados.
- Vantagens: é gratuita e de código aberto, e funciona bem com ASP.NET Core.
- Desvantagens: os scripts da base de dados já estão escritos e testados em SQL Server, e mudar obrigava a reescrevê-los e a testá-los outra vez.
- Motivo da rejeição: não tem nenhuma vantagem que compense o trabalho extra, com o prazo que há.

### Alternativa 4. Nó HTTPRequest do Godot para os pedidos do jogo

- Como seria: o jogo fazia os pedidos com o nó `HTTPRequest`, que avisa por sinais quando chega a resposta.
- Vantagens: é a forma mais simples segundo a documentação do Godot e não precisa de código assíncrono.
- Desvantagens: cada nó só trata um pedido de cada vez e o código fica preso à árvore de cenas, o que o torna mais difícil de testar.
- Motivo da rejeição: o `HttpClient` usa-se como em qualquer projeto de C# e testa-se sem abrir o jogo.

### Alternativa 5. SQLite para os pedidos por enviar

- Como seria: em vez do ficheiro JSON, o jogo guardava os pedidos por enviar numa base de dados SQLite.
- Vantagens: aguenta muitos dados e permite consultas.
- Desvantagens: são mais 3 a 4 dias de trabalho e mais uma biblioteca no jogo, para guardar poucas linhas de cada vez.
- Motivo da rejeição: um ficheiro JSON chega para uma dúzia de pedidos por partida. Se sobrar tempo, pode ser trocado por SQLite sem mudar a API.

## Consequências

### Vantagens

- As credenciais só existem na API, nunca no jogo.
- As regras e o cálculo das percentagens ficam num só sítio e mudam-se sem atualizar o jogo.
- O jogo funciona sem servidor, e as escolhas feitas sem ligação são enviadas mais tarde.
- Cada camada testa-se à parte, a API com uma base de dados de teste e o jogo com uma API simulada.

### Desvantagens

- O servidor tem de estar a correr para haver estatísticas, e corre no meu computador. Na defesa tenho de o ligar antes.
- É mais uma peça para construir e manter, com 1 a 2 semanas de trabalho.
- As escolhas de quem nunca mais abrir o jogo com ligação ao servidor não chegam às estatísticas.
- Com o servidor no meu computador, só contam os jogadores que estão nele ou na mesma rede. Para contar os outros, é preciso o alojamento online.
- Sem autenticação, qualquer pessoa pode enviar dados falsos à API.

## Riscos

- Um pedido HTTP mal feito pode bloquear o jogo. Mitigação: pedidos assíncronos com tempo limite, testados com a API desligada e com a API lenta.
- Dados falsos nas percentagens. Mitigação: a API valida tudo, limita os pedidos e só conta a primeira partida de cada jogador. Aceito este risco porque é um projeto de curso.
- O ficheiro dos pedidos por enviar perder-se ou ficar estragado. Mitigação: o jogo começa um novo e continua, e só se perdem as escolhas que lá estavam.
- O servidor estar desligado na defesa. Mitigação: ligá-lo antes e ter dados de exemplo carregados.
- O catálogo da base de dados e o do jogo ficarem diferentes. Mitigação: os números das escolhas estão num ficheiro de dados do jogo e os das opções no enum `ValorMudanca` (ADR-0003). Só se mudam juntamente com `database/dados_iniciais.sql`.
- O ID é persistente. Mitigação: não se guarda mais nada que identifique a pessoa, e apagar um jogador apaga as suas partidas e respostas.
- Uma resposta chegar depois de a cena mudar e mexer num nó que já não existe. Mitigação: cancelar os pedidos e confirmar que o nó ainda existe.
- O pedido funcionar no editor e falhar no jogo exportado. Mitigação: testar também a versão exportada para Windows.

## GDD Requirements Addressed

| Documento | Requisito | Como esta decisão o cumpre |
| ---- | ---- | ---- |
| `game-concept.md` (Mecânicas principais, ponto 6) | Enviar as mudanças principais e a escolha final para uma API que as guarda em SQL Server e mostrar a percentagem de jogadores no fim de cada capítulo | O jogo envia cada escolha à API, que as guarda e devolve as percentagens calculadas na base de dados |
| `game-concept.md` (Questões técnicas, Rede) | Três camadas, servidor no meu computador e credenciais nunca no jogo | É a decisão tomada, com as regras de implementação |
| `game-concept.md` (Riscos técnicos) | Sem ligação o jogo continua, e só se guarda um ID anónimo | Tempo limite com "estatísticas indisponíveis", pedidos guardados até haver ligação e ID aleatório criado pelo jogo |
| `systems-index.md` (sistemas 15, 16 e 17) | A base de dados guarda a escolha, a opção e o ID, a API recebe e guarda, e as estatísticas enviam e mostram | Cada sistema fica numa camada, com os pedidos definidos em Pedidos da API |

Ainda não existem GDD da base de dados, da API nem das estatísticas de
escolhas, por isso os requisitos vêm do conceito e do índice de sistemas.

## Impacto no desempenho

- CPU: o jogo só cria e lê JSON pequeno, sem impacto na imagem se os pedidos forem assíncronos.
- Memória: sem impacto relevante.
- Tempo de carregamento: sem impacto, porque o jogo não espera pela API para começar nem para mudar de cena.
- Rede: cerca de 12 pedidos pequenos por partida, que são criar a partida, 5 respostas, 5 pedidos de percentagens e fechar a partida, com as quatro mudanças. Depois de jogar sem ligação, os pedidos guardados seguem juntos.

## Ordem de construção

Não há código para migrar. A ordem de construção é a base de dados, que já está
feita, depois a API, depois o cliente no jogo e por fim o ecrã das percentagens.
A API é feita em paralelo com o jogo, até ao Alpha, como diz o conceito.

## Como confirmar que funciona

- Com a API desligada, uma partida inteira corre sem erros e o ecrã mostra "estatísticas indisponíveis".
- Com a API ligada, jogar o jogo todo grava todas as respostas (4 no Alpha, 5 com a quarta mudança) e as percentagens batem com as de `database/percentagens.sql`.
- Jogar uma partida inteira com a API desligada, ligá-la e abrir o jogo outra vez grava todas as respostas (4 no Alpha, 5 com a quarta mudança), pela ordem certa e sem repetidos.
- Fechar o jogo logo a seguir a uma escolha, com a API desligada, não perde essa escolha.
- Com a API a responder devagar, o jogo continua a responder aos comandos enquanto espera.
- Enviar a mesma escolha duas vezes na mesma partida devolve 409 e não muda as percentagens.
- Pesquisar no projeto do jogo não encontra nenhuma cadeia de ligação, utilizador ou palavra-passe da base de dados.

## Referências

- Modelo de dados (issue 7): `docs/architecture/modelo-dados.png` e os scripts em `database/`
- `design/gdd/game-concept.md` (Mecânicas principais, Questões técnicas e Riscos técnicos)
- `design/gdd/systems-index.md` (sistemas 14 a 17 e 19)
- Documentação do Godot: [nó HTTPRequest](https://docs.godotengine.org/en/stable/tutorials/networking/http_request_class.html) e [threads](https://docs.godotengine.org/en/stable/tutorials/performance/thread_safe_apis.html)
- Código-fonte do Godot 4.7: `GodotSynchronizationContext.cs`, que faz o código depois do `await` voltar à thread principal
- Documentação da Microsoft: [regras de uso do HttpClient](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines) e [limite de pedidos no ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)
- Documentação do MonsterASP.NET: [diferenças entre o plano gratuito e o pago](https://help.monsterasp.net/getting-started/first-steps/free-vs-premium), [ativar o HTTPS](https://help.monsterasp.net/domains-https/https/lets-encrypt) e [termos de utilização](https://www.monsterasp.net/Terms)
- `docs/architecture/adr-0003-formato-e-validacao-dos-dados.md`, que diz onde ficam os números das escolhas e das opções no jogo

## Status

Accepted

## Date

2026-12-20

## Last Verified

2026-12-20

## Engine Compatibility

| Field | Value |
| ---- | ---- |
| **Engine** | Godot 4.7.2 (C#, .NET 8) |
| **Domain** | Networking |
| **Layer** | Foundation |
| **Knowledge Risk** | HIGH, porque o 4.7 é recente e várias APIs mudaram desde o 4.3 (VERSION.md). O módulo de rede da referência não lista alterações, mas só cobre o multiplayer do Godot (ENet e RPC), que este jogo não usa |
| **References Consulted** | `docs/engine-reference/godot/VERSION.md`, `breaking-changes.md`, `deprecated-apis.md` e `modules/networking.md`. Fora da referência, a documentação do Godot, o código-fonte do 4.7 e a documentação da Microsoft (ligações em Referências) |
| **Post-Cutoff APIs Used** | Nenhuma. O `HttpClient` faz parte do .NET 8. A referência do projeto não cobre pedidos HTTP em C#, por isso foi confirmado na documentação oficial, e os guias de migração do 4.5, 4.6 e 4.7 não indicam alterações que o afetem |
| **Verification Required** | Chamar uma API local a partir do jogo em C# sem bloquear a imagem. Confirmar que funciona no jogo exportado para Windows. Ver o que acontece com a API desligada e com a API lenta |

## ADR Dependencies

| Field | Value |
| ---- | ---- |
| **Depends On** | None. É o primeiro ADR do projeto |
| **Enables** | Nenhum ADR. Desbloqueia os GDD da base de dados, da API e das estatísticas de escolhas |
| **Blocks** | As histórias e os épicos da base de dados, da API e das estatísticas de escolhas (Alpha), quando existirem |
| **Ordering Note** | A base de dados e os scripts já existem (issue 7). A API só se começa depois de este ADR estar Accepted |
