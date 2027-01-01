using System;
using System.Collections.Generic;

namespace Heirloom;

/// <summary>
/// Confirma em código as regras dos dados de jogo, porque o Godot lê um
/// <c>.tres</c> errado sem avisar. Não lê ficheiros, não escreve na consola,
/// não altera os recursos recebidos e nunca para no primeiro problema. Não
/// guarda estado, mas lê recursos do Godot e por isso só deve ser chamado na
/// thread principal.
/// </summary>
/// <example>
/// <code>
/// ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, "tabela_de_consequencias.tres");
/// </code>
/// </example>
public static class ValidadorDeDados
{
    /// <summary>
    /// Valida a tabela de consequências. É recusada se tiver campos por
    /// preencher, linhas <c>null</c> ou um objeto que dependa de duas mudanças.
    /// </summary>
    /// <param name="tabela">Tabela já lida. Não pode ser <c>null</c>.</param>
    /// <param name="ficheiro">Nome do ficheiro de onde veio, para os erros.</param>
    /// <example>
    /// <code>
    /// var tabela = new TabelaDeConsequencias();
    /// ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, "tabela_de_consequencias.tres");
    /// // resultado.Aceite é false, porque as duas listas estão vazias
    /// </code>
    /// </example>
    public static ResultadoDaValidacao Validar(TabelaDeConsequencias tabela, string ficheiro)
    {
        var erros = new List<string>();

        ValidarListas(tabela, ficheiro, erros);

        for (int indice = 0; indice < tabela.Linhas.Count; indice++)
        {
            ValidarLinha(tabela.Linhas[indice], $"linha {indice}", ficheiro, erros);
        }

        ValidarUmaMudancaPorObjeto(tabela, ficheiro, erros);

        bool aceite = erros.Count == 0;
        return new ResultadoDaValidacao(
            aceite ? new List<int>(tabela.MudancasAtivas) : new List<int>(),
            aceite ? new List<LinhaDeConsequencia>(tabela.Linhas) : new List<LinhaDeConsequencia>(),
            erros,
            new List<string>());
    }

    private static void ValidarListas(TabelaDeConsequencias tabela, string ficheiro, List<string> erros)
    {
        if (tabela.MudancasAtivas.Count == 0)
        {
            erros.Add(Erro(ficheiro, "tabela", nameof(tabela.MudancasAtivas), "(vazio)", "a lista não pode estar vazia"));
        }

        if (tabela.Linhas.Count == 0)
        {
            erros.Add(Erro(ficheiro, "tabela", nameof(tabela.Linhas), "(vazio)", "a lista não pode estar vazia"));
        }
    }

    private static void ValidarLinha(LinhaDeConsequencia linha, string elemento, string ficheiro, List<string> erros)
    {
        if (linha == null)
        {
            erros.Add(Erro(ficheiro, elemento, nameof(TabelaDeConsequencias.Linhas), "(nulo)", "a linha não existe"));
            return;
        }

        if (string.IsNullOrEmpty(linha.Objeto))
        {
            erros.Add(Erro(ficheiro, elemento, nameof(linha.Objeto), "(vazio)", "o nome está por preencher"));
        }

        if (linha.Mudanca == LinhaDeConsequencia.MudancaPorPreencher)
        {
            erros.Add(Erro(ficheiro, elemento, nameof(linha.Mudanca), $"{linha.Mudanca}", "a mudança está por preencher"));
        }

        if (!Enum.IsDefined(linha.Epoca))
        {
            erros.Add(Erro(ficheiro, elemento, nameof(linha.Epoca), $"{linha.Epoca}", "a época não existe"));
        }

        if (string.IsNullOrEmpty(linha.Divisao))
        {
            erros.Add(Erro(ficheiro, elemento, nameof(linha.Divisao), "(vazio)", "o nome está por preencher"));
        }
    }

    private static void ValidarUmaMudancaPorObjeto(
        TabelaDeConsequencias tabela,
        string ficheiro,
        List<string> erros)
    {
        var mudancasPorObjeto = new Dictionary<string, SortedSet<int>>();

        foreach (LinhaDeConsequencia linha in tabela.Linhas)
        {
            string objeto = linha?.Objeto;

            // Uma linha sem objeto ou sem mudança não conta para a regra de uma só mudança
            if (string.IsNullOrEmpty(objeto) || linha.Mudanca == LinhaDeConsequencia.MudancaPorPreencher)
            {
                continue;
            }

            if (!mudancasPorObjeto.TryGetValue(objeto, out SortedSet<int> mudancas))
            {
                mudancas = new SortedSet<int>();
                mudancasPorObjeto.Add(objeto, mudancas);
            }

            mudancas.Add(linha.Mudanca);
        }

        foreach ((string objeto, SortedSet<int> mudancas) in mudancasPorObjeto)
        {
            if (mudancas.Count > 1)
            {
                erros.Add(Erro(
                    ficheiro,
                    objeto,
                    nameof(LinhaDeConsequencia.Mudanca),
                    string.Join(" e ", mudancas),
                    "um objeto só pode depender de uma mudança"));
            }
        }
    }

    private static string Erro(string ficheiro, string elemento, string campo, string valor, string problema) =>
        $"Ficheiro {ficheiro}, elemento {elemento}, campo {campo}, valor {valor}: {problema}";
}
