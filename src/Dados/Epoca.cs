namespace Heirloom;

/// <summary>
/// Época em que a Inês pode estar, pelo enum do <c>architecture.md</c>. O Godot
/// aceita qualquer número num ficheiro de dados, por isso um valor lido de um
/// <c>.tres</c> tem de ser confirmado com <c>Enum.IsDefined</c>.
/// </summary>
/// <example>
/// <code>
/// bool valida = Enum.IsDefined(Epoca.Ano1994);
/// </code>
/// </example>
public enum Epoca
{
    /// <summary>O presente.</summary>
    Presente = 0,

    /// <summary>O ano de 1994.</summary>
    Ano1994 = 1,

    /// <summary>O ano de 1962.</summary>
    Ano1962 = 2,
}
