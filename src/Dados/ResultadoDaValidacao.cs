using System.Collections.Generic;

namespace Heirloom;

/// <summary>
/// O que o <see cref="ValidadorDeDados"/> devolve: os dados aceites, os erros
/// que os recusam, os que não os recusam e os avisos. Não muda depois de
/// criado, mas as linhas são recursos do Godot e só devem ser usadas na
/// thread principal.
/// </summary>
/// <example>
/// <code>
/// ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, "tabela_de_consequencias.tres");
/// if (!resultado.Aceite)
/// {
///     foreach (string erro in resultado.Erros)
///     {
///         GD.PushError(erro);
///     }
/// }
/// </code>
/// </example>
public sealed class ResultadoDaValidacao
{
    /// <summary>Indica se a tabela foi aceite.</summary>
    /// <example>
    /// <code>
    /// bool podeComecar = resultado.Aceite;
    /// </code>
    /// </example>
    public bool Aceite => Erros.Count == 0;

    /// <summary>Cópia das mudanças ativas. Fica vazia se a tabela for recusada.</summary>
    /// <example>
    /// <code>
    /// int primeira = resultado.MudancasAtivas[0];
    /// </code>
    /// </example>
    public IReadOnlyList<int> MudancasAtivas { get; }

    /// <summary>Cópia da lista de linhas. Fica vazia se a tabela for recusada.</summary>
    /// <example>
    /// <code>
    /// LinhaDeConsequencia linha = resultado.Linhas[0];
    /// </code>
    /// </example>
    public IReadOnlyList<LinhaDeConsequencia> Linhas { get; }

    /// <summary>Erros que recusam os dados, cada um com ficheiro, elemento, campo e valor.</summary>
    /// <example>
    /// <code>
    /// int total = resultado.Erros.Count;
    /// </code>
    /// </example>
    public IReadOnlyList<string> Erros { get; }

    /// <summary>
    /// Erros que ficam registados mas não recusam os dados, no mesmo formato de
    /// <see cref="Erros"/>. O carregamento regista-os e continua.
    /// </summary>
    /// <example>
    /// <code>
    /// foreach (string erro in resultado.ErrosSemRecusa)
    /// {
    ///     GD.PushError(erro);
    /// }
    /// </code>
    /// </example>
    public IReadOnlyList<string> ErrosSemRecusa { get; }

    /// <summary>Problemas que não recusam os dados. Nenhuma regra atual os produz.</summary>
    /// <example>
    /// <code>
    /// foreach (string aviso in resultado.Avisos)
    /// {
    ///     GD.PushWarning(aviso);
    /// }
    /// </code>
    /// </example>
    public IReadOnlyList<string> Avisos { get; }

    internal ResultadoDaValidacao(
        IReadOnlyList<int> mudancasAtivas,
        IReadOnlyList<LinhaDeConsequencia> linhas,
        IReadOnlyList<string> erros,
        IReadOnlyList<string> errosSemRecusa,
        IReadOnlyList<string> avisos)
    {
        MudancasAtivas = mudancasAtivas;
        Linhas = linhas;
        Erros = erros;
        ErrosSemRecusa = errosSemRecusa;
        Avisos = avisos;
    }
}
