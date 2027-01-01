# Arquitetura do Heirloom

> **Estado**: Aceite\
> **Criado**: 2026-12-28\
> **Atualizado**: 2027-01-01

## Resumo

Este documento diz como o jogo se organiza por dentro: em que camada fica cada
sistema, quem é dono de cada estado, como os sistemas comunicam e que decisões
ainda precisam de um ADR. Baseia-se nos 9 GDD do MVP e no ADR-0001. A decisão
central é que só a cena raiz do jogo é permanente: as divisões trocam-se por
baixo dela, e o estado do mundo e os outros sistemas nunca saem da árvore.

## Estado do documento

| Campo | Valor |
| ---- | ---- |
| Versão | 1 |
| Motor | Godot 4.7.2 com C# (.NET 8) |
| GDD cobertos | `estado-do-mundo.md`, `viagem-no-tempo.md`, `divisoes-e-variantes-por-epoca.md`, `inventario.md`, `movimento.md`, `interacao.md`, `feedback-de-consequencias.md`, `interface-e-menus.md`, `introducao.md`, mais `game-concept.md` e `systems-index.md` |
| ADR referidos | ADR-0001, ADR-0002, ADR-0003, ADR-0004, ADR-0005 |
| Workflow | `standard`: só os ADR críticos são obrigatórios |

## Riscos do motor

O Godot 4.7 é recente, e várias APIs mudaram desde o 4.3
(`docs/engine-reference/godot/VERSION.md`). Cada recomendação nos domínios de
risco alto tem de ser confirmada na documentação do motor antes de se escrever o
código.

| Domínio | Risco | O que muda para este jogo | Sistemas afetados |
| ---- | ---- | ---- | ---- |
| UI | Alto | No 4.6 o foco do rato e o do teclado separaram-se. As folhas não dependem de `grab_focus`, o marcador da seleção é do próprio sistema e segue o rato e as setas | Interface, inventário, interação |
| Input | Alto | No 4.7 o rato e o teclado deixaram de ter o dispositivo `0`. Os eventos identificam-se pelo tipo. As teclas de andar usam a posição física, já vista num teste e a confirmar num teclado AZERTY | Movimento, inventário, interface |
| Core | Alto | `ChangeSceneToFile` liberta a cena no fim do frame, e `Duplicate(true)` deixou de copiar recursos externos no 4.5. O JSON devolve os inteiros como decimais | Estado do mundo, divisões, dados de jogo, gravação |
| Rendering 2D | Alto | No 4.7 as linhas de `CanvasItem` deixaram de ter antialiasing. O contorno amarelo é um shader posto no objeto (ADR-0005), nunca uma linha desenhada | Interação |
| Physics 2D | Baixo | Sem alterações para 2D depois do 4.3 | Movimento |
| Rede | Baixo | Usa o `HttpClient` do .NET, fora do motor (ADR-0001) | Cliente da API |

## Camadas

Cada camada só chama as que estão abaixo dela. Para cima só vão sinais. Há duas
exceções: os sistemas de Core também se chamam entre si, sempre no mesmo sentido
e sem ciclos, e o Jogo conhece todos os sistemas, porque é ele que os liga no
arranque. A plataforma é o motor e o sistema operativo, e não tem código do
projeto. No esquema, VS é o vertical slice e FV é a Full Vision.

```text
Fora do jogo (ADR-0001)     API (ASP.NET Core)  ->  Base de dados (SQL Server)
                                 ^ HTTP + JSON
+--------------------------------------------------------------------------+
| APRESENTAÇÃO  Interface e menus, Feedback de consequências, Introdução,  |
|               Áudio (FV), ecrã das percentagens (Alpha)                  |
+--------------------------------------------------------------------------+
| FEATURE       Viagem no tempo, Diálogo (VS), Caderno de pistas (VS),     |
|               Finais (Alpha), Estatísticas de escolhas (Alpha)           |
+--------------------------------------------------------------------------+
| CORE          Divisões e variantes, Movimento, Interação, Inventário     |
+--------------------------------------------------------------------------+
| FOUNDATION    Estado do mundo, Jogo (raiz e arranque), Dados de jogo,    |
|               Gravação (Alpha), Definições (VS), Cliente da API (Alpha), |
|               Cache SQLite (FV)                                          |
+--------------------------------------------------------------------------+
| PLATAFORMA    Godot 4.7.2 (.NET 8), Windows                              |
+--------------------------------------------------------------------------+
```

A primeira versão do índice de sistemas tinha outras camadas. Esta arquitetura
mudou cinco coisas:

- O movimento e a interação passam para Core. A viagem no tempo depende dos dois, e na mesma camada essa dependência ficava sem direção.
- A introdução passa para Apresentação. Só ouve avisos e mostra folhas, e nenhum sistema depende dela.
- A gravação passa para Foundation. Cada sistema que guarda dados implementa a interface `IGuardavel`, por isso a gravação não depende de quem está acima dela.
- A cache SQLite passa para Foundation, porque só troca o ficheiro que o Cliente da API usa.
- A base de dados e a API saem do jogo. São as outras duas camadas do ADR-0001.

Há três módulos novos que não têm GDD, porque não são mecânicas:

- Jogo: a cena raiz `Jogo.tscn`, que liga os sistemas e faz o arranque.
- Dados de jogo: carrega e valida todos os ficheiros de dados no arranque.
- Cliente da API: o `HttpClient`, o ficheiro dos pedidos por enviar e o ficheiro do ID anónimo do ADR-0001.

## Estado entre divisões

Esta era uma questão em aberto do GDD do estado do mundo. O Godot liberta a cena
atual quando se muda de cena (`modules/core.md`), por isso o estado não pode
viver dentro de uma divisão.

A decisão é nunca mudar de cena. A cena `Jogo.tscn` abre no início e fica até o
jogo fechar. Os sistemas são filhos dela, e só a divisão é trocada, debaixo de um
nó próprio, pelo sistema das divisões. Não se usa `ChangeSceneToFile`.

Esta solução foi escolhida em vez dos autoloads por duas razões:

- Não há singletons. O Jogo passa a cada sistema as referências de que ele precisa, como pedem as normas de código, e os testes podem criar cada sistema sozinho.
- O arranque tem uma ordem fixa. O `_Ready` dos filhos corre antes do `_Ready` do pai, por isso os sistemas já existem quando o Jogo os liga. O Jogo só pede a partida nova depois de chamar o `Iniciar` de todos, e nesse momento já estão à escuta. É isto que o estado do mundo exige para o aviso de reinício. Com autoloads, o aviso teria de esperar pela cena principal.

A alternativa de escrever o estado em classes C# sem `Node`, com eventos de C#,
foi rejeitada porque os GDD contam com sinais do Godot. O estado do mundo é um
`Node`, e um `Node` cria-se nos testes sem estar na árvore.

## Donos de cada módulo

Há uma peça comum a três sistemas. O movimento, a interação e o inventário têm
bloqueios com nome, contados uma vez por nome e libertados só por quem os pediu.
Essa regra fica numa classe C# sem `Node`, `ConjuntoDeBloqueios`, e
cada um desses sistemas tem a sua instância. O dono continua a ser o sistema.

### Foundation

| Módulo | É dono de | Expõe | Consome | APIs do motor |
| ---- | ---- | ---- | ---- | ---- |
| Jogo | A árvore de `Jogo.tscn`, a ligação entre sistemas e a ordem do arranque | Nada | Todos os sistemas | `Node._Ready`, `ProcessMode` |
| Estado do mundo | A época, o valor das 4 mudanças, as visitas, os exames, os marcos e a tabela de consequências carregada | Perguntas, operações de escrita e um sinal por cada alteração | Dados de jogo | `Node`, `[Signal]` |
| Dados de jogo | Carregar e validar a tabela, os destinos, os objetos, as divisões, os tempos, as frases, as folhas, os anos e o tema | Os dados validados, só para leitura | Nada | `ResourceLoader`, `Resource` ⚠️ |
| Gravação (Alpha) | O ficheiro do save em `user://` e a lista de quem guarda dados | `IGuardavel`, guardar e carregar | Os `IGuardavel` | `FileAccess`, `Json` ⚠️ |
| Definições (VS) | As opções, em `user://` | Os valores e um sinal de alteração | Nada | `ConfigFile` |
| Cliente da API (Alpha) | O `HttpClient`, o ficheiro dos pedidos por enviar e o do ID anónimo | `IClienteApi` | Nada | `System.Net.Http`, `FileAccess` |

O ID anónimo não faz parte da gravação. Como diz o ADR-0001, vive num ficheiro à
parte dos saves, a cargo do Cliente da API, para continuar igual quando se começa
um jogo novo.

### Core

| Módulo | É dono de | Expõe | Consome | APIs do motor |
| ---- | ---- | ---- | ---- | ---- |
| Divisões | A divisão aberta, o estado do carregamento e as versões aplicadas | Se uma divisão existe, carregar, pontos de chegada, portas, área de cada objeto, o objeto da frente num ponto, o contorno e o sinal de divisão pronta | Estado do mundo, inventário, dados | `PackedScene.Instantiate`, `TileMapLayer` (só o desenho), `TileSetAtlasSource` (a textura da época), `StaticBody2D` (as colisões), `Sprite2D`, `SceneTree.ProcessFrame` |
| Movimento | O corpo da Inês, a posição, a direção e os bloqueios do andar | Posição, colocar, se um sítio está livre, bloquear e libertar, e o sinal de começou a andar | Divisões, inventário, dados | `CharacterBody2D.MoveAndSlide`, `Input.GetVector` ⚠️, `PhysicsDirectSpaceState2D`, `YSortEnabled` |
| Inventário | A lista, os bloqueios e a folha do inventário | Apanhar, se já foi apanhado, se está aberto, bloquear e libertar, e os sinais de apanhado, usado e aberto | Estado do mundo, dados | `_Input`, `SetInputAsHandled`, `Control` ⚠️, `Tween` |
| Interação | Os objetos examinados por época, a etiqueta da frase, a janela de confirmação e os bloqueios dos cliques | Pedir uma frase, pedir confirmação, bloquear e libertar, e os sinais de examinado, apanhado e mudado | Movimento, divisões, inventário, estado do mundo, dados | `Input.SetCustomMouseCursor`, `ShaderMaterial` ⚠️, `Control` ⚠️ |

### Feature

| Módulo | É dono de | Expõe | Consome | APIs do motor |
| ---- | ---- | ---- | ---- | ---- |
| Viagem no tempo | A máquina de estados, o destino atual e a cobertura na cor do papel | Se há viagem ou reinício a decorrer, e os sinais de partida, chegada e reinício concluído | Estado do mundo, divisões, inventário, interação, movimento, dados | `CanvasLayer`, `ColorRect`, `Tween` |
| Estatísticas (Alpha) | O que já foi enviado nesta partida | Pedir as percentagens de uma escolha | Estado do mundo, Cliente da API | Nenhuma |
| Diálogo, caderno e finais | Ficam definidos nos seus GDD | | | |

### Apresentação

| Módulo | É dono de | Expõe | Consome | APIs do motor |
| ---- | ---- | ---- | ---- | ---- |
| Interface e menus | O tema partilhado, o menu de pausa e o tempo parado | O recurso do tema e se a pausa está aberta | Movimento, interação, inventário, viagem, estado do mundo, dados | `Theme`, `SceneTree.Paused`, `ProcessMode` ⚠️ |
| Feedback | O ano, a cena parada, o flash, as mudanças assinaladas e a ordem dos avisos | Nada | Viagem, divisões, estado do mundo, movimento, interação, inventário, dados | `CanvasLayer`, `ColorRect`, `Tween` |
| Introdução | O estado de cada folha e os seus tempos | Nada | Movimento, interação, viagem, estado do mundo, dados | `Control`, `Timer` |

### Dependências

```text
              Interface   Feedback   Introdução          (Apresentação)
                   \          |          /
                    v         v         v
                         Viagem no tempo                 (Feature)
                 /        |        |        \
                v         v        v         v
          Interação -> Movimento -> Divisões -> Inventário  (Core)
              |  \__________|__________/         |
              v             v                    v
         Estado do mundo  ---->  Dados de jogo           (Foundation)
                           Jogo liga tudo
```

As setas são chamadas diretas. Vão para baixo, exceto as que ligam sistemas da
mesma camada. A interação também chama o inventário, para apanhar e para o
bloquear, e o movimento pergunta-lhe se está aberto. A interface e o feedback
também chamam os sistemas de Core para os bloquear. A introdução não bloqueia
nada, só ouve os avisos deles.

### Avisos do motor

```text
⚠️ Control (foco e seleção nas folhas): Godot 4.6, foco duplo, ALTO
   Confirmado em: modules/ui.md e num teste no 4.7.2. As folhas não usam foco (ADR-0004)
⚠️ Input.GetVector com teclas físicas: Godot 4.7, IDs de dispositivo, ALTO
   Confirmado em: modules/input.md e num teste no 4.7.2. Falta um teclado AZERTY (ADR-0004)
⚠️ Contorno amarelo: Godot 4.7, linhas de CanvasItem sem antialiasing, ALTO
   Confirmado em: breaking-changes.md. O contorno é um shader (ADR-0005)
⚠️ Resource dos dados: Godot 4.5, Duplicate(true), ALTO
   Confirmado em: modules/core.md. Os dados nunca se alteram em execução
⚠️ Json no save: os inteiros voltam como decimais
   Confirmado em: modules/core.md. Converter ao ler e validar antes de aplicar
```

## Comunicação entre sistemas

### Regras

- Os sinais são diretos e não há barramento de eventos. Cada sistema declara os seus `[Signal]`, e quem ouve liga-se a quem os emite, com as referências que o Jogo lhe passa. Assim vê-se no código quem ouve o quê.
- Só os sistemas que nunca saem da árvore se ligam a sinais. Os nós de dentro de uma divisão são libertados a cada troca, e em C# um `+=` não se desliga sozinho (`modules/scripting.md`). É o sistema das divisões que ouve o estado do mundo e atualiza os objetos da divisão aberta.
- Tudo corre na thread principal. A exceção é o HTTP do ADR-0001, que volta à thread principal com um `await` simples. O carregamento de uma divisão é síncrono, por isso ela nunca se vê a meio. Nas viagens acontece com o ecrã tapado. Nas portas, que não têm fade, acontece com o ecrã à vista e tem de caber num frame.

### Arranque

```text
Godot abre Jogo.tscn (os filhos fazem _Ready sem dependências)
Jogo._Ready:
  1. Dados.Carregar()            valida tudo e, se um ficheiro essencial é recusado,
                                 mostra a mensagem de erro e para aqui (ADR-0003).
                                 Até ao teste do MVP, o erro fica só na consola
  2. Estado.Iniciar(dados)
  3. Inventario.Iniciar(estado, dados)
  4. Divisoes.Iniciar(estado, inventario, dados)
  5. Movimento.Iniciar(divisoes, inventario, dados)
  6. Interacao.Iniciar(movimento, divisoes, inventario, estado, dados)
  7. Viagem.Iniciar(estado, divisoes, inventario, interacao, movimento, dados)
  8. Interface, Feedback e Introducao .Iniciar(...)
  9. Estado.NovaPartida()  -> sinal PartidaNova, com todos já à escuta
       Inventario esvazia
       Divisoes, no ProcessFrame seguinte, carrega a sala no presente
         -> DivisaoPronta(sala, Presente, reinicio = true)
       Movimento coloca a Inês no ponto de início
       Viagem emite ReinicioConcluido -> Introducao começa a contar
```

### Um frame

```text
Teclado e rato -> _Input: as folhas abertas (confirmação, inventário) consomem as suas teclas
               -> GUI: um Control com MouseFilter Stop come os cliques nas folhas
               -> _UnhandledInput: a pausa (Esc) e a interação (clique na casa)
_PhysicsProcess (60 por segundo): o movimento lê Input.GetVector e, sem bloqueios, MoveAndSlide
_Process: a interação atualiza o contorno e o cursor, o feedback e a introdução contam o tempo
Desenho por CanvasLayer, de baixo para cima:
  0 casa (YSort)  1 flash e ano  2 folhas da introdução  3 etiqueta da frase
  4 inventário  5 pausa  6 confirmação  7 cobertura do papel da viagem
  8 mensagem de erro, só se os dados forem recusados no arranque
```

A ordem da entrada resolve quem fica com cada tecla. O inventário trata o I e o
Tab em `_Input`, antes da navegação de foco do Godot, que também usa o Tab. A
janela de confirmação e o inventário tratam o Esc em `_Input` e marcam-no como
tratado, e a pausa só o recebe em `_UnhandledInput`. Assim, o Esc que fecha uma
folha nunca abre a pausa.

A pausa usa `SceneTree.Paused`. A casa, o feedback e a introdução ficam
`Pausable`. A folha da pausa e a janela de confirmação ficam `Always`, porque a
confirmação da saída funciona com o jogo parado. Os `Tween` criados por um nó
param com ele. Quando a janela perde o foco, o jogo não entra em pausa: só a
Inês e os tempos da introdução é que param.

As regras completas estão no ADR-0004: quem fica com cada tecla em cada
situação, o modo de cada sistema na pausa e o nó `Casa`, que junta a Inês e a
divisão aberta para a ordenação por Y funcionar.

### Uma ida ao passado

```text
Inventario --ObjetoUsado(foto)--> Viagem
Viagem: Divisoes.PodeCarregar(sala)? sim
Viagem -> Movimento, Interacao e Inventario .Bloquear("viagem")
Viagem --Partida(1962, sala)--> Feedback, Interface, Introducao
Viagem: fade de saída
Viagem -> Estado.DefinirEpoca(1962)  --EpocaMudou-->
Viagem -> Estado.MarcarVisita(1)     --VisitaMarcada-->
Viagem -> Estado.AtingirMarco(PrimeiraViagem)
Viagem -> Divisoes.Carregar(sala, 1962) ... --DivisaoPronta-->
Viagem -> Movimento.Colocar(ponto de chegada)
Viagem: fade de entrada
Viagem --Chegada(1962, sala)--> Feedback (mostra o ano), Introducao
Viagem -> Libertar("viagem")
```

### A mudança e o regresso com a primeira consequência

```text
Interacao (segundo clique na jarra) -> confirmação -> Estado.FixarMudou(1)
Estado --MudancaFixada(1, Mudou)--> Divisoes (troca a jarra), Feedback (regista a ordem),
                                    Estatisticas (Alpha: guarda e envia)
Interacao --ObjetoMudado(jarra)--> Introducao
Regresso: a mesma sequência da ida, com Estado.RegressarAoPresente()
Viagem --Chegada(presente, sala)--> Feedback: primeira consequência
   Feedback -> Bloquear("feedback") antes de a viagem libertar, sem intervalo
   cena parada -> flash -> Libertar("feedback")
```

### Gravação (Alpha)

Cada sistema com estado implementa `IGuardavel`: o estado do mundo (a cópia
completa), o inventário (a lista), as divisões (a divisão atual), o feedback (as
mudanças assinaladas e a ordem) e, mais tarde, o caderno. A gravação junta tudo
num só JSON em `user://`, e só grava fora de uma viagem. Ao carregar, valida tudo
antes de aplicar, e um valor inválido faz falhar a restauração inteira. Depois de
restaurar, o estado do mundo emite um só aviso, como numa partida nova, para quem
ouve voltar a ler tudo. Os pedidos por enviar e o ID anónimo ficam em ficheiros à
parte, como diz o ADR-0001.

## Fronteiras entre módulos

Os contratos ficam em C#, com nomes em português, como nos GDD. O `project.yaml`
tem `signals: PascalCase`, a convenção do C#. O Godot obriga a que o delegate de
um sinal acabe em `EventHandler`, por isso o sinal é `MudancaFixadaEventHandler`
e quem o recebe tem um método `OnMudancaFixada`.

```csharp
// Tipos partilhados (Foundation)
public enum Epoca { Presente = 0, Ano1994 = 1, Ano1962 = 2 }
public enum ValorMudanca { PorDecidir = 0, Mudou = 1, Manteve = 2 } // = NumOpcao do catálogo
public enum Versao { Original, Alterada }
public enum Marco { PrimeiraViagem, PrimeiroRegresso }
public enum RespostaConfirmacao { Confirmou, Cancelou }

/// Bloqueios com nome: cada nome conta uma vez e só quem pediu liberta.
public sealed class ConjuntoDeBloqueios
{
    public event Action<bool> Mudou;          // true quando passa a bloqueado
    public bool Bloqueado { get; }
    public void Pedir(StringName quem);
    public void Libertar(StringName quem);    // ignorado se quem chama não o pediu
}

public partial class EstadoDoMundo : Node, IGuardavel
{
    [Signal] public delegate void EpocaMudouEventHandler(Epoca epoca);
    [Signal] public delegate void MudancaFixadaEventHandler(int mudanca, ValorMudanca valor);
    [Signal] public delegate void VisitaMarcadaEventHandler(int mudanca);
    [Signal] public delegate void ExameMarcadoEventHandler(int mudanca);
    [Signal] public delegate void MarcoAtingidoEventHandler(Marco marco);
    [Signal] public delegate void PartidaNovaEventHandler();

    public Epoca Epoca { get; }
    public ValorMudanca ValorDe(int mudanca);
    public bool EstaAtiva(int mudanca);
    public bool TemVisita(int mudanca);
    public bool TemExame(int mudanca);
    public bool TemMarco(Marco marco);
    public Versao VersaoDe(StringName objeto, Epoca epoca);
    public int MudancaDe(StringName objeto);        // 0 se o objeto não depende de nenhuma
    public Epoca EpocaDaMudanca(int mudanca);
    public StringName DivisaoDaMudanca(int mudanca);  // a do passado, onde a mudança se faz
    public bool TemConsequencia(int mudanca, StringName divisao); // há objetos dela no presente

    public bool DefinirEpoca(Epoca epoca);          // só a viagem
    public bool MarcarVisita(int mudanca);          // só a viagem
    public bool AtingirMarco(Marco marco);          // só a viagem
    public void RegressarAoPresente();              // só a viagem
    public bool FixarMudou(int mudanca);            // só a interação
    public bool MarcarExame(int mudanca);           // só a interação
    public void NovaPartida();                      // o Jogo, os testes e, no VS, a interface
}

public partial class Divisoes : Node, IGuardavel
{
    [Signal] public delegate void DivisaoProntaEventHandler(StringName divisao, Epoca epoca, bool reinicio);
    public StringName DivisaoAtual { get; }
    public bool Existe(StringName divisao);
    public bool PodeCarregar(StringName divisao);   // existe e não há carregamento a decorrer
    public bool Carregar(StringName divisao, Epoca epoca);
    public Vector2? PontoDeChegada(StringName ponto);
    public Vector2 PontoInicial();   // o de início da partida, só na divisão inicial
    public Rect2? AreaDe(StringName objeto);
    public IReadOnlyList<Vector2> PontosDeChegada();   // pela ordem dos dados
    public PortaDaDivisao PortaEm(Rect2 pes);           // null se não há porta
    public StringName ObjetoEm(Vector2 ponto, IReadOnlyCollection<StringName> candidatos);
    public void DefinirContorno(StringName objeto, Material material); // só a interação
}

public partial class Movimento : Node
{
    [Signal] public delegate void ComecouAAndarEventHandler();
    public Vector2 Posicao { get; }                 // centro da área dos pés
    public bool SitioLivre(Vector2 posicao);
    public void Colocar(Vector2 posicao, bool manterDirecao);
    public void Bloquear(StringName quem);
    public void Libertar(StringName quem);
}

public partial class Inventario : Node, IGuardavel
{
    [Signal] public delegate void ObjetoApanhadoEventHandler(StringName objeto);
    [Signal] public delegate void ObjetoUsadoEventHandler(StringName objeto);
    [Signal] public delegate void AbertoMudouEventHandler(bool aberto);
    public bool Aberto { get; }                     // true até a folha acabar de fechar
    public bool Apanhar(StringName objeto);
    public bool JaApanhado(StringName objeto);
    public void Bloquear(StringName quem);
    public void Libertar(StringName quem);
}

public partial class Interacao : Node
{
    [Signal] public delegate void ObjetoExaminadoEventHandler(StringName objeto);
    [Signal] public delegate void ObjetoApanhadoEventHandler(StringName objeto);
    [Signal] public delegate void ObjetoMudadoEventHandler(StringName objeto);
    public void MostrarFrase(string texto);
    /// false se já há uma confirmação aberta. A resposta chega uma só vez,
    /// e chega Cancelou numa partida nova ou numa divisão que volta a carregar.
    public bool PedirConfirmacao(string pergunta, string opcaoSegura, string opcaoAcao,
                                 Action<RespostaConfirmacao> resposta);
    public void Bloquear(StringName quem);
    public void Libertar(StringName quem);
}

public partial class ViagemNoTempo : Node
{
    [Signal] public delegate void PartidaEventHandler(Epoca destino, StringName divisao);
    [Signal] public delegate void ChegadaEventHandler(Epoca epoca, StringName divisao);
    [Signal] public delegate void ReinicioConcluidoEventHandler();
    public bool ADecorrer { get; }                  // viagem ou reinício
}

public interface IGuardavel                         // Alpha
{
    StringName Chave { get; }
    Godot.Collections.Dictionary Copiar();
    bool Validar(Godot.Collections.Dictionary copia);
    void Restaurar(Godot.Collections.Dictionary copia);  // só depois de todos validarem
}

public interface IClienteApi                        // Alpha, ADR-0001
{
    void GuardarResposta(Guid partida, int escolha, int opcao); // grava no ficheiro e tenta enviar
    Task<Percentagens> PedirPercentagens(int escolha, CancellationToken cancelar); // null sem ligação
}
```

### O que quem chama tem de respeitar

- Cada operação de escrita do estado do mundo só é chamada pelo sistema indicado no comentário. Os testes e a revisão de código confirmam isto.
- Quem pede um bloqueio liberta-o com o mesmo nome. Os nomes são constantes numa classe `Bloqueadores`: `viagem`, `feedback`, `pausa` e `interacao`.
- A viagem chama `Divisoes.PodeCarregar` antes de escrever no estado do mundo.
- Ninguém altera os dados de jogo em execução.
- Um método nunca deve ter o nome de um sinal da mesma classe, porque o Godot cria um evento com esse nome e o código não compila.

### O que cada módulo garante

- Um pedido recusado devolve `false`, não muda nada e não emite sinal.
- Cada valor que muda dá um só sinal. A partida nova dá só `PartidaNova`.
- `DivisaoPronta` só sai com a divisão completa e nunca sai de um carregamento interrompido.
- `Divisoes.Carregar` usa a época do estado do mundo. Se a época pedida for diferente, carrega a do estado do mundo e regista um erro.
- A Inês desliza nas paredes com o `MotionMode` por omissão, `Grounded`. O `Floating` nunca deve ser usado, porque a acelera ao deslizar, de 85 para 118 px/s (visto no 4.7.2).
- `Chegada` sai com o ecrã visível e antes de a viagem libertar os bloqueios.

`Node`, `StringName`, `Vector2`, `Rect2`, `Theme`, `[Signal]` com enums e
`Godot.Collections.Dictionary` existem no 4.7 sem alterações de assinatura
(`modules/scripting.md` e `modules/core.md`). Nenhum contrato usa APIs
criadas depois do 4.3.

## Requisitos técnicos e rastreabilidade

Os requisitos foram tirados dos 9 GDD do MVP e do conceito. Os IDs são fixos, e
um requisito novo recebe sempre um número novo.

| ID | GDD | Requisito | Domínio | Cobertura |
| ---- | ---- | ---- | ---- | ---- |
| TR-mundo-001 | `estado-do-mundo.md` | Época, 4 mudanças com 3 valores, visitas, exames e marcos, que sobrevivem à troca de divisão | Core | ADR-0002 |
| TR-mundo-002 | `estado-do-mundo.md` | Tabela de consequências num ficheiro de dados, recusada ao carregar se um objeto depender de duas mudanças | Core | ADR-0003 |
| TR-mundo-003 | `estado-do-mundo.md` | Um aviso por cada valor alterado, um só aviso de reinício e nenhum aviso num pedido recusado | Core | Esta arquitetura (fronteiras) |
| TR-mundo-004 | `estado-do-mundo.md` | O aviso de reinício só sai depois de todos os sistemas estarem à escuta | Core | ADR-0002 |
| TR-mundo-005 | `estado-do-mundo.md` | Cópia e restauração atómicas do estado, com inteiros validados (Alpha) | Gravação | ADR-0006, por escrever |
| TR-mundo-006 | `estado-do-mundo.md` | O número de cada mudança é o `IdEscolha` do catálogo da base de dados | Dados | ADR-0001 e ADR-0003 |
| TR-viagem-001 | `viagem-no-tempo.md` | Destinos num ficheiro de dados, validados contra o estado do mundo | Core | ADR-0003 |
| TR-viagem-002 | `viagem-no-tempo.md` | Máquina de estados com a sequência ordenada de bloqueios, fade, escrita, carregamento e avisos | Core | Esta arquitetura (fluxo) |
| TR-viagem-003 | `viagem-no-tempo.md` | Fade pela cor do papel por cima da casa, entre 0,2 e 1,0 s | Rendering | Esta arquitetura (camadas de desenho) |
| TR-viagem-004 | `viagem-no-tempo.md` | Uma partida nova a meio de uma viagem cancela tudo e dá um só reinício concluído | Core | ADR-0002 |
| TR-divisoes-001 | `divisoes-e-variantes-por-epoca.md` | Uma planta por divisão, três versões de desenho e as mesmas colisões | Rendering, Physics | ADR-0005 |
| TR-divisoes-002 | `divisoes-e-variantes-por-epoca.md` | Carregar sem se ver a meio, recusar um segundo pedido e avisar quando está pronta | Core | ADR-0002 |
| TR-divisoes-003 | `divisoes-e-variantes-por-epoca.md` | Trocar objetos com a divisão aberta quando uma mudança se fixa | Rendering | ADR-0005 |
| TR-divisoes-004 | `divisoes-e-variantes-por-epoca.md` | No reinício, carregar a sala só depois de todos receberem o aviso | Core | ADR-0002 |
| TR-inventario-001 | `inventario.md` | Lista ordenada e dados dos objetos num ficheiro | Core | ADR-0003 |
| TR-inventario-002 | `inventario.md` | Bloqueios com nome, contados uma vez por nome | Core | Esta arquitetura (`ConjuntoDeBloqueios`) |
| TR-inventario-003 | `inventario.md` | I e Tab tratadas antes da navegação de foco do Godot | Input, UI | ADR-0004 |
| TR-inventario-004 | `inventario.md` | O aviso de uso só sai depois de a folha fechar e é cancelado por um bloqueio ou um reinício | UI | Esta arquitetura (fronteiras) |
| TR-movimento-001 | `movimento.md` | 8 direções pela posição física das teclas, velocidade dos dados e passo de 1/60 s | Input, Physics | ADR-0004 |
| TR-movimento-002 | `movimento.md` | Colisão só nos pés (16x8 px), deslizar e ordenar por Y | Physics, Rendering | Esta arquitetura (donos) |
| TR-movimento-003 | `movimento.md` | Bloqueios com nome, tecla mantida volta a andar e perda de foco para a Inês | Input | ADR-0004 |
| TR-movimento-004 | `movimento.md` | Responder se um sítio está livre e colocar a Inês | Physics | Esta arquitetura (fronteiras) |
| TR-movimento-005 | `movimento.md` | Passar uma porta com destino, e uma porta sem destino fica fechada sem erro | Physics, Core | ADR-0005 |
| TR-interacao-001 | `interacao.md` | Alcance até à área do objeto, o objeto da frente ganha, contorno amarelo e cursor por ação | Input, Rendering | ADR-0004, ADR-0005 e esta arquitetura (riscos do motor) |
| TR-interacao-002 | `interacao.md` | Janela de confirmação partilhada, que consome as suas teclas e funciona com o jogo parado | UI | ADR-0004 |
| TR-interacao-003 | `interacao.md` | Etiqueta da frase com tempo mínimo calculado | UI | Esta arquitetura (donos) |
| TR-interacao-004 | `interacao.md` | Avisos de examinado, apanhado e mudado sem conhecer quem ouve | Core | Esta arquitetura (comunicação) |
| TR-feedback-001 | `feedback-de-consequencias.md` | Ano, cena parada e flash com tempos dos dados, que param com a pausa | UI, Rendering | Esta arquitetura (um frame) |
| TR-feedback-002 | `feedback-de-consequencias.md` | Guardar a ordem dos avisos de mudança e as mudanças assinaladas (Alpha) | Core | ADR-0006, por escrever |
| TR-interface-001 | `interface-e-menus.md` | Tema partilhado com paleta, letra, marcador e duração, lido por todos | UI | Esta arquitetura (donos) |
| TR-interface-002 | `interface-e-menus.md` | A pausa para o tempo do jogo, e as folhas e a confirmação continuam a funcionar | Core, UI | ADR-0004 |
| TR-interface-003 | `interface-e-menus.md` | Ordem de desenho: casa, flash e ano, folhas da introdução, etiqueta, inventário, pausa e confirmação | Rendering | ADR-0004 |
| TR-interface-004 | `interface-e-menus.md` | Resolução base de 640x360 com escala inteira | Rendering | ADR-0004 |
| TR-introducao-001 | `introducao.md` | Folhas de ajuda dirigidas por avisos e tempos que só contam fora das viagens e da pausa | Core | Esta arquitetura (comunicação) |
| TR-conceito-001 | `game-concept.md` | Enviar as escolhas à API sem bloquear e sem precisar de ligação | Networking | ADR-0001 |

Resultado: 33 requisitos cobertos e 2 à espera de 1 ADR. Nenhum GDD
ficou sem requisitos.

## Auditoria dos ADR

| ADR | Compatibilidade com o motor | Versão | Ligação aos GDD | Conflitos | Válido |
| ---- | ---- | ---- | ---- | ---- | ---- |
| ADR-0001: Arquitetura de três camadas | Sim | Sim (4.7.2) | Parcial: só o conceito e o índice, porque os GDD do MVP vieram depois | Nenhum. O ID anónimo fica num ficheiro à parte, como o ADR diz | Sim |
| ADR-0002: Cena raiz fixa, arranque e troca de divisões | Sim | Sim (4.7.2) | Sim: estado do mundo, divisões e viagem no tempo | Nenhum | Sim |
| ADR-0003: Formato dos ficheiros de dados e validação ao carregar | Sim | Sim (4.7.2) | Sim: estado do mundo, viagem no tempo e inventário | Nenhum | Sim |
| ADR-0004: Entrada, foco, pausa e camadas de desenho | Sim | Sim (4.7.2) | Sim: inventário, movimento, interação e interface | Nenhum. Põe a Inês e a divisão aberta debaixo da `Casa`, como o ADR-0002 deixou em aberto | Sim |
| ADR-0005: Versões das divisões por época | Sim | Sim (4.7.2) | Sim: divisões, movimento e interação | Nenhum. Define a forma do `divisoes.tres`, como o ADR-0003 deixou em aberto | Sim |

## ADR que faltam

No workflow `standard` só os ADR críticos são obrigatórios. Os da Foundation e
do Core escrevem-se antes do código. O ADR-0002, o ADR-0003, o ADR-0004 e o
ADR-0005 já estão escritos.

### Antes de começar o código

Não falta nenhum.

### Antes do sistema correspondente

| ADR | Decisão | Cobre | Quando |
| ---- | ---- | ---- | ---- |
| ADR-0006 | Gravação e formato do save | TR-mundo-005, TR-feedback-002 | Alpha |
| ADR-0007 | Addon de diálogo com C# ou sistema próprio | GDD do diálogo | Vertical slice |

### Pode ficar para a implementação

- O shader do contorno amarelo. O ADR-0005 já decide como é posto no objeto.
- O fade da viagem e o flash do feedback.
- A cache SQLite, que só entra na Full Vision.

## Princípios

1. Só a cena raiz é permanente. Nenhum estado vive dentro de uma divisão.
2. Cada estado tem um só dono, e só os sistemas indicados nas fronteiras escrevem nele.
3. As chamadas vão para baixo e os sinais vão para cima.
4. Os dados de jogo vivem em ficheiros, são validados ao carregar e nunca se alteram em execução.
5. Nada bloqueia o jogo: a rede é assíncrona, e os carregamentos acontecem com o ecrã tapado ou, nas portas, num só frame.

## Questões em aberto

| Questão | Onde se decide | Quando |
| ---- | ---- | ---- |
| As teclas físicas funcionam num teclado AZERTY no 4.7? | Implementação do movimento | No MVP |
| O que aparece nos 8 px que sobram por baixo da divisão, que tem 352 px de altura num ecrã de 360? | Decidido no ADR-0004: a cor de fundo do projeto, #3a2c35 | Decidido a 2026-12-28 |
| O cursor do rato aumenta com a escala do jogo? | Decidido no ADR-0004: não, por isso a interação amplia as imagens | Decidido a 2026-12-28 |
| Com duas divisões no passado, o regresso fixa só a mudança do destino? | GDD da viagem e do estado do mundo | No vertical slice |
| Para que lado fica virada a Inês ao entrar por uma porta, se as duas portas não estiverem em paredes opostas? | ADR-0005 | No vertical slice |
| Que aviso sai ao carregar um save, para o inventário não esvaziar e a sala não voltar ao presente? | ADR-0006 | No Alpha |
| O save guarda também o ID da partida, a posição da Inês, os objetos examinados e o estado da introdução? | ADR-0006 | No Alpha |
| Como é que o `IClienteApi` regista o início e o fim de uma partida, como pede o ADR-0001? | Implementação do Cliente da API | No Alpha |
| Onde se guarda a escolha final? | GDD dos finais | No Alpha |

## Referências

- `design/gdd/systems-index.md` e os 9 GDD do MVP em `design/gdd/`
- `docs/architecture/adr-0001-arquitetura-tres-camadas.md`, `docs/architecture/adr-0002-cena-raiz-e-troca-de-divisoes.md`, `docs/architecture/adr-0003-formato-e-validacao-dos-dados.md`, `docs/architecture/adr-0004-entrada-foco-pausa-e-camadas.md` e `docs/architecture/adr-0005-versoes-das-divisoes-por-epoca.md`
- `docs/engine-reference/godot/` (`VERSION.md`, `breaking-changes.md`, `deprecated-apis.md`, `current-best-practices.md` e os módulos `core`, `scripting`, `input`, `ui` e `physics`)

## Document Status

| Field | Value |
| ---- | ---- |
| Version | 1 |
| Last Updated | 2026-12-28 |
| Engine | Godot 4.7.2 (C#, .NET 8) |
| GDDs Covered | estado-do-mundo, viagem-no-tempo, divisoes-e-variantes-por-epoca, inventario, movimento, interacao, feedback-de-consequencias, interface-e-menus, introducao |
| ADRs Referenced | ADR-0001, ADR-0002, ADR-0003, ADR-0004, ADR-0005 |

## Required ADRs

| ADR | Title | Layer | Priority |
| ---- | ---- | ---- | ---- |
| ADR-0002 | Cena raiz fixa, arranque e troca de divisões | Foundation | Before coding |
| ADR-0003 | Formato dos ficheiros de dados | Foundation | Before coding |
| ADR-0004 | Entrada, foco, pausa e camadas de desenho | Core | Before coding |
| ADR-0005 | Versões das divisões por época | Core | Before the system (MVP) |
| ADR-0006 | Gravação e formato do save | Foundation | Before the system (Alpha) |
| ADR-0007 | Diálogo em C# | Feature | Before the system (VS) |
