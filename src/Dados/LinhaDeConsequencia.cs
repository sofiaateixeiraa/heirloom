using Godot;

namespace Heirloom;

/// <summary>
/// Uma linha da tabela de consequências: que objeto muda, de que mudança
/// depende, em que época e em que divisão. Os valores por omissão são inválidos
/// de propósito, para o <see cref="ValidadorDeDados"/> assinalar o que ficou por
/// preencher. Como qualquer <c>Resource</c>, só deve ser usada na thread
/// principal.
/// </summary>
/// <example>
/// <code>
/// var linha = new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "sala");
/// </code>
/// </example>
[GlobalClass]
public partial class LinhaDeConsequencia : Resource
{
    /// <summary>Valor de <see cref="Mudanca"/> enquanto não for preenchida.</summary>
    /// <example>
    /// <code>
    /// bool porPreencher = linha.Mudanca == LinhaDeConsequencia.MudancaPorPreencher;
    /// </code>
    /// </example>
    public const int MudancaPorPreencher = -1;

    /// <summary>Nome do objeto que muda. É <c>null</c> enquanto não for preenchido.</summary>
    /// <example>
    /// <code>
    /// StringName objeto = linha.Objeto;
    /// </code>
    /// </example>
    [Export]
    public StringName Objeto { get; private set; }

    /// <summary>Número da mudança de que o objeto depende.</summary>
    /// <example>
    /// <code>
    /// int mudanca = linha.Mudanca;
    /// </code>
    /// </example>
    [Export]
    public int Mudanca { get; private set; } = MudancaPorPreencher;

    /// <summary>Época em que o objeto muda.</summary>
    /// <example>
    /// <code>
    /// Epoca epoca = linha.Epoca;
    /// </code>
    /// </example>
    [Export]
    public Epoca Epoca { get; private set; } = (Epoca)(-1);

    /// <summary>Nome da divisão onde está o objeto. É <c>null</c> enquanto não for preenchido.</summary>
    /// <example>
    /// <code>
    /// StringName divisao = linha.Divisao;
    /// </code>
    /// </example>
    [Export]
    public StringName Divisao { get; private set; }

    /// <summary>Construtor vazio, usado pelo Godot ao ler o ficheiro.</summary>
    /// <example>
    /// <code>
    /// var porPreencher = new LinhaDeConsequencia();
    /// </code>
    /// </example>
    public LinhaDeConsequencia()
    {
    }

    /// <summary>Cria uma linha com todos os campos, para os testes.</summary>
    /// <example>
    /// <code>
    /// var linha = new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "sala");
    /// </code>
    /// </example>
    public LinhaDeConsequencia(StringName objeto, int mudanca, Epoca epoca, StringName divisao)
    {
        Objeto = objeto;
        Mudanca = mudanca;
        Epoca = epoca;
        Divisao = divisao;
    }
}
