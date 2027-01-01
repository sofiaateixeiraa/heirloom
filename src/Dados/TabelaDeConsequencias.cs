using Godot;
using Godot.Collections;

namespace Heirloom;

/// <summary>
/// Tabela de consequências lida de um ficheiro de dados: as mudanças ativas e
/// as linhas. O jogo não a usa diretamente: usa a cópia aceite pelo
/// <see cref="ValidadorDeDados"/>, porque as listas do Godot deixam acrescentar
/// elementos. Como qualquer <c>Resource</c>, só deve ser usada na thread
/// principal.
/// </summary>
/// <example>
/// <code>
/// var tabela = new TabelaDeConsequencias(
///     new Array&lt;int&gt; { 1 },
///     new Array&lt;LinhaDeConsequencia&gt; { new("jarra", 1, Epoca.Presente, "sala") });
/// </code>
/// </example>
[GlobalClass]
public partial class TabelaDeConsequencias : Resource
{
    /// <summary>Números das mudanças ativas.</summary>
    /// <example>
    /// <code>
    /// bool jarraAtiva = tabela.MudancasAtivas.Contains(1);
    /// </code>
    /// </example>
    [Export]
    public Array<int> MudancasAtivas { get; private set; } = new();

    /// <summary>Linhas da tabela. Um ficheiro mal preenchido pode ter elementos <c>null</c>.</summary>
    /// <example>
    /// <code>
    /// int total = tabela.Linhas.Count;
    /// </code>
    /// </example>
    [Export]
    public Array<LinhaDeConsequencia> Linhas { get; private set; } = new();

    /// <summary>Construtor vazio, usado pelo Godot ao ler o ficheiro.</summary>
    /// <example>
    /// <code>
    /// var porPreencher = new TabelaDeConsequencias();
    /// </code>
    /// </example>
    public TabelaDeConsequencias()
    {
    }

    /// <summary>Cria uma tabela com todos os campos, para os testes.</summary>
    /// <example>
    /// <code>
    /// var tabela = new TabelaDeConsequencias(
    ///     new Array&lt;int&gt; { 1 },
    ///     new Array&lt;LinhaDeConsequencia&gt;());
    /// </code>
    /// </example>
    public TabelaDeConsequencias(Array<int> mudancasAtivas, Array<LinhaDeConsequencia> linhas)
    {
        MudancasAtivas = mudancasAtivas;
        Linhas = linhas;
    }
}
