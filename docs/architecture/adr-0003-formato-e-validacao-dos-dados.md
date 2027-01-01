# ADR-0003: Formato dos ficheiros de dados e validação ao carregar

> **Estado**: Aceite\
> **Criado**: 2026-12-28\
> **Atualizado**: 2027-01-01\
> **Arquitetura**: `docs/architecture/architecture.md`

## Resumo

As regras e os valores do jogo ficam em ficheiros de dados, e um erro num deles
não se pode espalhar pelos sistemas. Decidi usar ficheiros `.tres` com classes
`[GlobalClass]`, lidos e validados todos no primeiro passo do arranque. Se um
dos cinco ficheiros essenciais for recusado, a partida não começa.

## Contexto

### O problema

Os GDD põem em ficheiros de dados a tabela de consequências, os destinos das
fotografias, os objetos, as divisões, as frases e os tempos. É preciso decidir
em que formato ficam, que ficheiros existem, quem os lê e o que acontece quando
um valor está errado. Todos os sistemas do MVP recebem estes dados no arranque,
por isso a decisão vem antes do código.

### Limitações

- O jogo é feito em Godot 4.7.2 com C#.
- O ADR-0002 põe os dados no primeiro passo do arranque, antes de qualquer outro sistema, e os dados nunca se alteram em execução.
- O Godot guarda em memória cada recurso que lê e entrega sempre a mesma instância. Alterá-la muda-a para todos.
- Os números das mudanças são os do catálogo em `database/dados_iniciais.sql`, mas o jogo não fala com a base de dados (ADR-0001).
- Sou eu que escrevo todos os dados, e no MVP são poucas dezenas de linhas.

### Requisitos

- A tabela de consequências é recusada se um objeto depender de duas mudanças, e o erro diz qual é o objeto.
- O número de cada mudança é o `IdEscolha` do catálogo.
- Um destino cuja época não é a da sua mudança é recusado.
- O inventário tem o nome, a descrição, o ícone e o tipo de cada objeto.
- Um número fora do intervalo passa ao limite mais próximo e fica um aviso registado.
- As regras de validação podem ser testadas sem escrever ficheiros errados no projeto.

## Decisão

Cada ficheiro de dados é um `.tres` em `assets/data/`, com uma classe C# própria
que herda de `Resource` e tem `[GlobalClass]`. Edita-se no inspetor do Godot. Os
ícones, as cenas das divisões e o tema são referências diretas e não caminhos em
texto.

O nó `DadosDeJogo` é o único que lê estes ficheiros. O `Carregar` lê-os todos,
valida-os e guarda só o que foi aceite. Os outros sistemas recebem o
`DadosDeJogo` no seu `Iniciar`, como diz o ADR-0002, e só leem.

O Godot não valida os dados sozinho. Num teste no 4.7.2, um `.tres` com um campo
em falta, com o nome errado ou com uma época que não existe foi lido sem nenhum
erro. O campo em falta ficou com o valor por omissão da classe. Por isso, o
valor por omissão de cada campo obrigatório é inválido de propósito: -1 nos
números e nas épocas, e vazio nos nomes, nos textos e nas referências. Um campo
esquecido é apanhado pela validação em vez de passar por um valor verdadeiro.
Isto também obriga o Godot a escrever no ficheiro todos os valores, porque ele
não guarda os que são iguais ao valor por omissão.

A validação está separada da leitura. O `ValidadorDeDados` é uma classe C# sem
`Node`, que recebe os recursos já lidos e devolve os dados aceites, os erros e
os avisos. Os testes criam os recursos no código e dão-lhos diretamente. Quem
escreve na consola é o `DadosDeJogo`. O resultado entra no `DadosDeJogo` pelo
método `Usar`, que o `Carregar` chama no fim. Um teste chama o `Usar`
diretamente, com o resultado do validador, e depois passa o `DadosDeJogo` ao
`Iniciar` do sistema que quer testar.

### Diagrama

```text
assets/data/*.tres
      |  ResourceLoader.Load
      v
DadosDeJogo.Carregar() ----> ValidadorDeDados.Validar(recursos)
      |                            |
      |<--- dados aceites, erros e avisos
      |
      +-- true ---> Jogo continua: Estado.Iniciar(dados), Inventario.Iniciar(...), ...
      |
      +-- false --> Jogo mostra a mensagem de erro e para aqui
```

### Ficheiros

| Ficheiro | Essencial | O que tem | Quem o lê |
| ---- | ---- | ---- | ---- |
| `tabela_de_consequencias.tres` | Sim | As mudanças ativas e as linhas: objeto, mudança, época e divisão | Estado do mundo |
| `destinos.tres` | Sim | Por fotografia: divisão, época, ponto de chegada e mudança | Viagem no tempo |
| `objetos.tres` | Sim | Por objeto que se apanha: nome interno, nome, descrição, ícone e tipo | Inventário |
| `divisoes.tres` | Sim | A divisão e o ponto de início e, por divisão: cena, pontos de chegada e os objetos em cada época e versão | Divisões |
| `interacao.tres` | Sim | Por objeto e época: ação, frases e pergunta da confirmação. Tem também as frases gerais, como "Tenho de chegar mais perto.", e os textos das confirmações do regresso e da saída. Sem ele não seria possível apanhar a fotografia nem começar a viagem | Interação, viagem no tempo e interface |
| `valores.tres` | Não | Velocidade, alcance, tempos da etiqueta, fades e tempos do feedback | Movimento, interação, viagem no tempo e feedback |
| `epocas.tres` | Não | Por época: ano, cor e ícone | Feedback e interface |
| `introducao.tres` | Não | As folhas de ajuda, por ordem, com o texto, os ícones e os tempos | Introdução |
| `estilo.tres` | Não | O tema do Godot, a cor do papel, o marcador e a duração das folhas | Interface, inventário, interação, introdução e viagem no tempo |

A tabela de consequências só é lida pelo estado do mundo. Os outros sistemas
fazem-lhe perguntas. Junta as duas tabelas do `estado-do-mundo.md`: as linhas do
presente e as dos objetos que a Inês mexe no passado. A linha do passado é que
dá a época e a divisão de cada mudança.

A forma como o `divisoes.tres` descreve o desenho de cada época fica no
ADR-0005. Aqui fica só decidido que é um `.tres` e que passa por esta validação.

### Quando um valor é inválido

| Caso | O que acontece |
| ---- | ---- |
| Um ficheiro essencial falta, não abre, tem a classe errada ou uma lista obrigatória vazia | O ficheiro é recusado e a partida não começa |
| Um ficheiro essencial aponta para um ícone, uma cena, um desenho ou uma textura que já não existe | O Godot não o abre, por isso aplica-se a regra da linha anterior |
| A tabela tem um objeto que depende de duas mudanças | A tabela é recusada, o erro diz o objeto e a partida não começa |
| A tabela tem uma mudança fora de 1 a 4, uma época que não existe, um nome vazio, uma linha vazia ou duas linhas iguais para o mesmo objeto e época | A tabela é recusada e a partida não começa |
| Uma mudança ativa não tem exatamente uma linha no passado | A tabela é recusada e a partida não começa, porque não se sabe a época da mudança |
| Uma mudança ativa não tem linhas no presente | Fica um erro registado e o jogo continua, como diz o `feedback-de-consequencias.md` |
| Falta a divisão inicial ou o ponto de início dela | As divisões são recusadas e a partida não começa, porque todas as partidas começam lá |
| Outra divisão tem dados inválidos | Só essa divisão é recusada, com um erro registado. A porta dela fica fechada |
| Um objeto não tem nome, descrição, ícone ou tipo, ou repete um nome interno | Só esse objeto é recusado, com um erro registado, e não se pode apanhar |
| Um destino tem uma época diferente da mudança, ou uma fotografia, divisão, ponto ou mudança que não existe | Só esse destino é recusado, com um erro registado. A fotografia não começa a viagem |
| Um objeto da tabela de consequências não está no `interacao.tres` | Fica um erro registado com o nome do objeto e a partida começa. Esse objeto não responde ao rato |
| Um número está fora do intervalo do GDD | Usa-se o limite mais próximo e fica um aviso registado com o valor lido e o usado. Um número esquecido vale -1 e segue a mesma regra |
| Uma das outras listas tem um elemento vazio | Só esse elemento é ignorado, com um erro registado |
| Falta um texto, um ano, uma cor, um ícone de época ou um desenho | Fica um erro registado e o jogo segue sem esse elemento, como diz o GDD de cada sistema |
| Um ficheiro que não é essencial falta ou não abre | Conta como vazio, fica um erro registado e aplicam-se as regras dos números e dos elementos em falta |

Um destino ou um objeto recusado sozinho não impede a partida, mesmo que seja o
único da lista. É o que pedem os GDD da viagem e do inventário.

O validador nunca para no primeiro problema. Junta todos os erros e avisos, e
cada um diz o ficheiro, o elemento, o campo e o valor. Quando a partida não
começa, o jogador vê uma mensagem simples, "Não foi possível abrir os dados do
jogo.", e fecha a janela. Os detalhes ficam só na consola.

Nem todos os erros recusam os dados. Uma mudança ativa sem linhas no presente,
por exemplo, é um erro e a tabela é aceite na mesma. Por isso, o resultado tem
duas listas de erros: `Erros`, com os que recusam os dados, e `ErrosSemRecusa`,
com os que só ficam registados. As duas são escritas na consola como erros.

### Contratos

```csharp
[GlobalClass]
public partial class Destino : Resource
{
    [Export] public StringName Fotografia { get; private set; }
    [Export] public StringName Divisao { get; private set; }
    [Export] public Epoca Epoca { get; private set; } = (Epoca)(-1);
    [Export] public StringName Ponto { get; private set; }
    [Export] public int Mudanca { get; private set; } = -1;

    public Destino() { }                      // o Godot precisa deste
    public Destino(StringName fotografia, StringName divisao, Epoca epoca,
                   StringName ponto, int mudanca) { /* para os testes */ }
}
```

| Contrato | O que garante |
| ---- | ---- |
| `DadosDeJogo.Carregar()` | É chamado uma só vez, pelo Jogo. Devolve `false` se um ficheiro essencial foi recusado |
| `DadosDeJogo.Usar(resultado)` | Guarda os dados aceites, escreve na consola os `Erros`, os `ErrosSemRecusa` e os avisos e devolve `false` se um ficheiro essencial foi recusado. Não lê ficheiros. Os dados aceites ficam disponíveis mesmo quando devolve `false`, para um teste poder dar só os que o sistema usa |
| `ValidadorDeDados.Validar(recursos)` | Não lê ficheiros, não escreve na consola e não altera o que recebe. Devolve os dados aceites, os `Erros`, que recusam os dados, os `ErrosSemRecusa`, que não os recusam, e os avisos |
| Dados expostos pelo `DadosDeJogo` | Já validados, só para leitura e iguais durante toda a execução. As listas são `IReadOnlyList` |

### Regras de implementação

- Só o `DadosDeJogo` deve ler ficheiros de `assets/data/`, e só dentro do `Carregar`.
- No jogo, só o `Carregar` deve chamar `Usar`. Fora dele, só os testes, e uma só vez por cada `DadosDeJogo`.
- Se o `Carregar` devolver `false`, o Jogo nunca deve chamar o `Iniciar` de nenhum sistema nem `NovaPartida`.
- A mensagem de erro deve ser um nó simples de `Jogo.tscn`, sem usar o `estilo.tres`, que também pode ter falhado.
- Cada campo obrigatório deve ter um valor por omissão inválido. Um valor de partida do GDD nunca deve ficar escrito na classe, só no ficheiro.
- As propriedades devem ter `private set`, e os dados nunca devem ser alterados depois de validados.
- As listas devem ser copiadas para coleções do .NET e expostas como `IReadOnlyList`. Um `Godot.Collections.Array` exposto deixa acrescentar elementos.
- Um valor corrigido deve ficar numa instância nova, nunca no recurso que o Godot guardou em memória.
- As épocas e os tipos devem ser confirmados com `Enum.IsDefined`, porque o Godot aceita qualquer número.
- O validador deve contar com elementos `null` nas listas e com nomes `null` ou vazios. Um `StringName` por preencher é `null` em C#, e uma exceção a meio do `Carregar` impediria a mensagem de erro.
- As referências entre ficheiros devem ser confirmadas depois de todos serem lidos, por esta ordem: objetos, divisões, tabela, destinos e interação.
- A leitura deve usar `ResourceLoader.Load(caminho) as Tipo` e testar `null`. A forma genérica lança uma exceção quando o tipo é outro.
- Os caminhos devem ser constantes. O código nunca deve ler um `.tres` com `FileAccess` nem percorrer a pasta, porque a exportação converte por omissão os ficheiros para binário.
- Cada classe deve ter um ficheiro com o mesmo nome, em maiúsculas e minúsculas. Os ficheiros de dados usam minúsculas e `_`.
- Os `.tres` devem ser editados no inspetor e não num editor de texto, depois de compilar o projeto, porque os campos novos só aparecem depois disso.
- Nenhuma cena deve apontar diretamente para um `.tres` de `assets/data/`, porque assim os dados não passavam pela validação.
- A exportação deve incluir a pasta `assets/data/`. Os caminhos só existem no código, e o Godot não sabe que são precisos.
- Os limites de cada número devem ficar no validador, com o nome do GDD de onde vêm.
- O número de uma mudança só deve mudar juntamente com `database/dados_iniciais.sql`.

## Alternativas consideradas

### Alternativa 1. JSON com System.Text.Json

- Como seria: cada ficheiro era um `.json`, lido como texto e convertido para classes C# normais.
- Vantagens: no mesmo teste, recusou campos em falta, com o nome errado, do tipo errado e épocas que não existem, e disse qual era o campo. Testa-se sem o Godot, e as alterações leem-se bem no Git.
- Desvantagens: escreve-se à mão, sem ajuda do editor. Os ícones e as cenas passavam a caminhos em texto, com mais código para os ler e confirmar, e as posições tinham de ser partidas em números. O tema continuava a ser um `.tres`, por isso ficavam dois formatos.
- Motivo da rejeição: a leitura mais rigorosa não dispensa a validação das regras do jogo, que é a maior parte do trabalho. Para poucos ficheiros escritos por uma só pessoa, o inspetor e as referências diretas valem mais.

### Alternativa 2. JSON com a classe Json do Godot

- Como seria: os mesmos ficheiros, lidos com a classe `Json` do motor para dicionários.
- Vantagens: já vem no Godot.
- Desvantagens: tem as da alternativa 1, devolve os inteiros como decimais e obriga a converter cada campo à mão.
- Motivo da rejeição: é pior do que a alternativa 1 em tudo o que importa aqui.

### Alternativa 3. Valores no código

- Como seria: a tabela, os destinos e os tempos eram constantes em C#.
- Vantagens: o compilador apanhava os tipos errados, e não havia nada para carregar.
- Desvantagens: cada ajuste obrigava a compilar, e os textos ficavam misturados com o código.
- Motivo da rejeição: as normas do projeto e os GDD pedem ficheiros de dados.

## Consequências

### Vantagens

- Os dados editam-se no Godot, com listas para as épocas e os tipos, e veem-se os ícones.
- Um ícone ou uma cena que já não existe dá erro no arranque, e não a meio do jogo.
- Há um só sítio que lê e valida, por isso nenhum sistema tem de desconfiar dos dados que recebe.
- As regras testam-se com recursos criados no código, sem ficheiros errados no projeto. Os testes correm dentro do Godot, porque um `Resource` precisa do motor.
- Um erro grave vê-se logo ao abrir o jogo.

### Desvantagens

- O Godot aceita dados errados sem avisar, por isso toda a validação é código meu, e cada campo novo precisa da sua regra.
- Um ícone, uma cena ou um PNG apagado faz falhar o ficheiro inteiro. Nos cinco essenciais, isso impede a partida.
- As cenas de todas as divisões são lidas no arranque, porque o `divisoes.tres` aponta para elas.
- Mudar o nome de uma propriedade numa classe faz perder o valor dela nos ficheiros. O valor por omissão inválido faz com que isso se note.
- As alterações a um `.tres` leem-se pior no Git do que as de um JSON.

## Riscos

- Um valor do tipo errado, escrito à mão, ser convertido sem aviso. No teste, um texto num campo numérico passou a 0, que na época quer dizer presente, e 1,7 passou a 1. Mitigação: editar só no inspetor, que não deixa escrever outro tipo. A validação apanha os casos em que 0 não é aceite.
- Um campo novo ficar com um valor por omissão que parece válido. Mitigação: um teste que cria cada classe vazia e confirma que o validador a assinala.
- O número de uma mudança ficar diferente do catálogo. Mitigação: um teste de integração compara a tabela com `database/dados_iniciais.sql`. O jogo não lê esse ficheiro.
- Os dados funcionarem no editor e falharem no jogo exportado. Mitigação: abrir a versão exportada para Windows logo que haja a primeira.
- Um sistema alterar um dado partilhado. Mitigação: `private set`, listas só de leitura e a revisão do código.

## GDD Requirements Addressed

| Documento | Requisito | Como esta decisão o cumpre |
| ---- | ---- | ---- |
| `estado-do-mundo.md` (TR-mundo-002) | Tabela de consequências num ficheiro de dados, recusada ao carregar se um objeto depender de duas mudanças | Fica em `tabela_de_consequencias.tres`. O validador recusa a tabela inteira e o erro diz o objeto |
| `estado-do-mundo.md` (TR-mundo-006) | O número de cada mudança é o `IdEscolha` do catálogo da base de dados | O campo `Mudanca` tem esse número, só aceita 1 a 4, e um teste compara-o com o catálogo. A escolha 5 é a final e não entra aqui |
| `viagem-no-tempo.md` (TR-viagem-001) | Destinos num ficheiro de dados, validados contra o estado do mundo | Ficam em `destinos.tres`. A época é comparada com a da mudança na tabela que o estado do mundo recebe |
| `inventario.md` (TR-inventario-001) | Lista ordenada e dados dos objetos num ficheiro | Os dados ficam em `objetos.tres`. A lista do que foi apanhado, pela ordem, é do inventário e nunca se escreve nos dados |

Os números das opções, 1 para mudou e 2 para manteve, são iguais em todas as
mudanças e ficam no enum `ValorMudanca`, como na regra 3 do
`estado-do-mundo.md`. O mesmo teste compara-os com o catálogo.

## Impacto no desempenho

- CPU: a validação corre uma só vez, no arranque, sobre poucas dezenas de linhas.
- Memória: os dados, os ícones e as cenas das divisões ficam em memória até o jogo fechar. São quatro divisões no máximo.
- Tempo de carregamento: soma-se ao arranque, antes da primeira sala. Em troca, passar uma porta já não lê a cena do disco.
- Rede: sem impacto.

## Ordem de construção

Não há código para migrar. Primeiro fazem-se o `DadosDeJogo`, o validador e a
tabela de consequências, juntamente com o estado do mundo. A mensagem de erro
faz-se depois do teste do MVP. Até lá, com dados recusados, a partida não começa
e os erros só aparecem na consola. Cada um dos outros ficheiros entra com o
sistema que o lê. Enquanto um sistema não existe, o ficheiro dele ainda não é
pedido.

## Como confirmar que funciona

- Os ficheiros do MVP carregam sem erros nem avisos.
- Uma tabela com um objeto em duas mudanças é recusada, e o erro diz o nome do objeto.
- Um teste cria uma tabela com as quatro mudanças ativas, dá-a ao `DadosDeJogo` com `Usar` e o estado do mundo responde que as quatro estão ativas, sem ler nenhum ficheiro.
- Um destino para 1994 com a mudança 1 é recusado, e os outros destinos ficam.
- Um fade de 0 ou de 5 s passa a 0,2 ou 1,0 s, com um aviso, e o recurso lido não muda.
- Uma classe de dados criada sem valores é sempre assinalada pelo validador.
- Com dois erros em ficheiros diferentes, ficam os dois registados.
- Sem um dos ficheiros essenciais, nenhum `Iniciar` é chamado e `PartidaNova` não sai. Depois do teste do MVP, aparece também a mensagem.
- Com a lista de objetos do `interacao.tres` vazia, a partida não começa.
- Sem o `epocas.tres`, o jogo abre, não mostra o ano e fica um erro registado.
- As mudanças da tabela existem como `IdEscolha` em `database/dados_iniciais.sql`, com as opções 1 e 2.
- Uma tabela com uma linha vazia é recusada com um erro, sem exceção.
- Uma pesquisa no código e nas cenas só encontra `assets/data/` no `DadosDeJogo`.
- O jogo exportado para Windows abre com os mesmos dados.

## Referências

- `docs/architecture/architecture.md` (Donos de cada módulo, Arranque e Fronteiras entre módulos)
- `docs/architecture/adr-0001-arquitetura-tres-camadas.md`, que trata do catálogo e do envio das escolhas
- `docs/architecture/adr-0002-cena-raiz-e-troca-de-divisoes.md`, que fixa a ordem do arranque
- `database/dados_iniciais.sql`
- `design/gdd/estado-do-mundo.md`, `design/gdd/viagem-no-tempo.md`, `design/gdd/inventario.md`, `design/gdd/divisoes-e-variantes-por-epoca.md`, `design/gdd/interacao.md`, `design/gdd/feedback-de-consequencias.md`, `design/gdd/interface-e-menus.md`, `design/gdd/introducao.md` e `design/gdd/movimento.md`
- Documentação do Godot 4.7: [recursos](https://docs.godotengine.org/en/4.7/tutorials/scripting/resources.html) e [classes globais em C#](https://docs.godotengine.org/en/4.7/tutorials/scripting/c_sharp/c_sharp_global_classes.html)
- Teste em C# no Godot 4.7.2 a 2026-12-28, num projeto à parte: leitura de `.tres` e de JSON com campos em falta, com o nome errado, do tipo errado e com épocas que não existem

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
| **Knowledge Risk** | HIGH, porque o 4.7 é recente (VERSION.md). A alteração do `Duplicate(true)` no 4.5 não afeta esta decisão, porque os recursos nunca são duplicados assim |
| **References Consulted** | `docs/engine-reference/godot/VERSION.md`, `breaking-changes.md`, `deprecated-apis.md`, `modules/core.md` e `modules/scripting.md` |
| **Post-Cutoff APIs Used** | Nenhuma |
| **Verification Required** | Já visto no 4.7.2 em C#: campos em falta, com o nome errado e do tipo errado, épocas que não existem, ficheiros em falta, a mesma instância em duas leituras e `[Export]` com `private set`. Falta confirmar no jogo exportado, e com as classes reais no inspetor |

## ADR Dependencies

| Field | Value |
| ---- | ---- |
| **Depends On** | ADR-0002 (Accepted), que põe os dados no primeiro passo do arranque |
| **Enables** | ADR-0004 (entrada, foco, pausa e camadas de desenho), que usa os tempos e a mensagem de erro, e ADR-0005 (versões das divisões por época), que define o desenho dentro do `divisoes.tres` |
| **Blocks** | As histórias e os épicos de todos os sistemas do MVP, quando existirem, porque todos recebem os dados no `Iniciar` |
| **Ordering Note** | Este ADR não muda a ordem do arranque, só a interrompe a seguir ao passo 1 quando os dados são recusados |
