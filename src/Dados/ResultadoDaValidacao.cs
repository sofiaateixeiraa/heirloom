using System.Collections.Generic;

namespace Heirloom;

/// <summary>resultado da validação de uma tabela</summary>
public sealed class ResultadoDaValidacao
{
    /// <summary>indica se a tabela foi aceite</summary>
    public bool Aceite => Erros.Count == 0;

    /// <summary>cópia das mudanças ativas, vazia se a tabela for recusada</summary>
    public IReadOnlyList<int> MudancasAtivas { get; }

    /// <summary>cópia da lista de linhas, vazia se a tabela for recusada</summary>
    public IReadOnlyList<LinhaDeConsequencia> Linhas { get; }

    /// <summary>
    /// erros que recusam a tabela, cada um diz o ficheiro, o elemento, o campo
    /// e o valor
    /// </summary>
    public IReadOnlyList<string> Erros { get; }

    /// <summary>erros que ficam registados mas não recusam a tabela</summary>
    public IReadOnlyList<string> ErrosSemRecusa { get; }

    /// <summary>avisos que não recusam a tabela, ainda nenhuma regra os cria</summary>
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
