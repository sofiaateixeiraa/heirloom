using System.Collections.Generic;
using Godot;

namespace Heirloom;

/// <summary>único nó que lê os ficheiros de dados e guarda os que estão certos</summary>
public partial class DadosDeJogo : Node
{
    // só o código aponta para o ficheiro, e a exportação tem de incluir a pasta
    internal const string CaminhoDaTabela = "res://assets/data/tabela_de_consequencias.tres";

    /// <summary>mudanças ativas da tabela aceite</summary>
    public IReadOnlyList<int> MudancasAtivas { get; private set; } = new List<int>();

    /// <summary>linhas da tabela aceite</summary>
    public IReadOnlyList<LinhaDeConsequencia> Linhas { get; private set; } = new List<LinhaDeConsequencia>();

    /// <summary>lê e confirma os ficheiros de dados, só é chamado uma vez, no arranque</summary>
    /// <returns><c>false</c> se um ficheiro essencial foi recusado</returns>
    public virtual bool Carregar() => CarregarDe(CaminhoDaTabela);

    // recebe o caminho por causa dos testes, no jogo só o Carregar o usa
    internal bool CarregarDe(string caminhoDaTabela)
    {
        string ficheiro = caminhoDaTabela.GetFile();

        // a forma genérica do Load lança uma exceção quando o tipo é outro
        var tabela = ResourceLoader.Load(caminhoDaTabela) as TabelaDeConsequencias;

        return Usar(tabela == null
            ? RecusarPorNaoLer(ficheiro)
            : ValidadorDeDados.Validar(tabela, ficheiro));
    }

    /// <summary>
    /// guarda os dados aceites e escreve os erros e os avisos na consola, só os
    /// testes o chamam diretamente
    /// </summary>
    /// <param name="tabela">resultado da validação da tabela</param>
    /// <returns><c>false</c> se a tabela foi recusada</returns>
    public bool Usar(ResultadoDaValidacao tabela)
    {
        MudancasAtivas = tabela.MudancasAtivas;
        Linhas = tabela.Linhas;

        foreach (string erro in tabela.Erros)
        {
            GD.PushError(erro);
        }

        foreach (string erro in tabela.ErrosSemRecusa)
        {
            GD.PushError(erro);
        }

        foreach (string aviso in tabela.Avisos)
        {
            GD.PushWarning(aviso);
        }

        return tabela.Aceite;
    }

    // o validador não aceita null, por isso a recusa é criada aqui
    private static ResultadoDaValidacao RecusarPorNaoLer(string ficheiro) =>
        new(
            new List<int>(),
            new List<LinhaDeConsequencia>(),
            new List<string> { $"Ficheiro {ficheiro}: não foi possível ler uma tabela de consequências" },
            new List<string>(),
            new List<string>());
}
