using System;
using System.Collections.Generic;

namespace Heirloom;

/// <summary>confirma os dados de jogo, porque o Godot lê um ficheiro errado sem avisar</summary>
public static class ValidadorDeDados
{
    // limites do número de uma mudança, do design/gdd/estado-do-mundo.md
    private const int PrimeiraMudanca = 1;
    private const int UltimaMudanca = 4;

    /// <summary>
    /// confirma todas as regras da tabela e junta os erros, sem parar no
    /// primeiro
    /// </summary>
    /// <param name="tabela">tabela já lida, não pode ser <c>null</c></param>
    /// <param name="ficheiro">nome do ficheiro, para aparecer nos erros</param>
    public static ResultadoDaValidacao Validar(TabelaDeConsequencias tabela, string ficheiro)
    {
        var erros = new List<string>();
        var errosSemRecusa = new List<string>();

        ValidarListas(tabela, ficheiro, erros);

        for (int indice = 0; indice < tabela.Linhas.Count; indice++)
        {
            ValidarLinha(tabela.Linhas[indice], $"linha {indice}", ficheiro, erros);
        }

        ValidarUmaMudancaPorObjeto(tabela, ficheiro, erros);
        ValidarUmaLinhaPorObjetoEEpoca(tabela, ficheiro, erros);
        ValidarMudancasAtivas(tabela, ficheiro, erros, errosSemRecusa);

        bool aceite = erros.Count == 0;
        return new ResultadoDaValidacao(
            aceite ? new List<int>(tabela.MudancasAtivas) : new List<int>(),
            aceite ? new List<LinhaDeConsequencia>(tabela.Linhas) : new List<LinhaDeConsequencia>(),
            erros,
            errosSemRecusa,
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

        foreach (int mudanca in tabela.MudancasAtivas)
        {
            if (!MudancaDentroDosLimites(mudanca))
            {
                erros.Add(Erro(
                    ficheiro,
                    "tabela",
                    nameof(tabela.MudancasAtivas),
                    $"{mudanca}",
                    $"a mudança tem de ser de {PrimeiraMudanca} a {UltimaMudanca}"));
            }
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
        else if (!MudancaDentroDosLimites(linha.Mudanca))
        {
            erros.Add(Erro(
                ficheiro,
                elemento,
                nameof(linha.Mudanca),
                $"{linha.Mudanca}",
                $"a mudança tem de ser de {PrimeiraMudanca} a {UltimaMudanca}"));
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

            // sem objeto ou com uma mudança fora dos limites, a linha já tem o seu erro
            if (string.IsNullOrEmpty(objeto) || !MudancaDentroDosLimites(linha.Mudanca))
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

    private static void ValidarUmaLinhaPorObjetoEEpoca(
        TabelaDeConsequencias tabela,
        string ficheiro,
        List<string> erros)
    {
        var linhasPorObjetoEEpoca = new Dictionary<(string Objeto, Epoca Epoca), int>();

        foreach (LinhaDeConsequencia linha in tabela.Linhas)
        {
            string objeto = linha?.Objeto;

            // sem objeto ou com uma época que não existe, a linha já tem o seu erro
            if (string.IsNullOrEmpty(objeto) || !Enum.IsDefined(linha.Epoca))
            {
                continue;
            }

            linhasPorObjetoEEpoca.TryGetValue((objeto, linha.Epoca), out int total);
            linhasPorObjetoEEpoca[(objeto, linha.Epoca)] = total + 1;
        }

        foreach (((string objeto, Epoca epoca), int total) in linhasPorObjetoEEpoca)
        {
            if (total > 1)
            {
                erros.Add(Erro(
                    ficheiro,
                    objeto,
                    nameof(LinhaDeConsequencia.Epoca),
                    $"{epoca}",
                    "um objeto só pode ter uma linha em cada época"));
            }
        }
    }

    private static void ValidarMudancasAtivas(
        TabelaDeConsequencias tabela,
        string ficheiro,
        List<string> erros,
        List<string> errosSemRecusa)
    {
        // sem linhas, a lista vazia já tem o seu erro
        if (tabela.Linhas.Count == 0)
        {
            return;
        }

        foreach (int mudanca in new SortedSet<int>(tabela.MudancasAtivas))
        {
            // fora dos limites, a mudança já tem o seu erro
            if (MudancaDentroDosLimites(mudanca))
            {
                ValidarLinhasDaMudanca(tabela, mudanca, ficheiro, erros, errosSemRecusa);
            }
        }
    }

    private static void ValidarLinhasDaMudanca(
        TabelaDeConsequencias tabela,
        int mudanca,
        string ficheiro,
        List<string> erros,
        List<string> errosSemRecusa)
    {
        (int noPassado, int noPresente) = ContarLinhasDaMudanca(tabela, mudanca);
        string elemento = $"mudança {mudanca}";

        if (noPassado != 1)
        {
            erros.Add(Erro(
                ficheiro,
                elemento,
                nameof(tabela.Linhas),
                $"{noPassado} no passado",
                "uma mudança ativa tem de ter exatamente uma linha no passado"));
        }

        if (noPresente == 0)
        {
            errosSemRecusa.Add(Erro(
                ficheiro,
                elemento,
                nameof(tabela.Linhas),
                "0 no presente",
                "a mudança ativa não tem linhas no presente"));
        }
    }

    private static (int NoPassado, int NoPresente) ContarLinhasDaMudanca(TabelaDeConsequencias tabela, int mudanca)
    {
        int noPassado = 0;
        int noPresente = 0;

        foreach (LinhaDeConsequencia linha in tabela.Linhas)
        {
            if (linha == null || linha.Mudanca != mudanca)
            {
                continue;
            }

            if (linha.Epoca == Epoca.Presente)
            {
                noPresente++;
            }
            else if (linha.Epoca is Epoca.Ano1994 or Epoca.Ano1962)
            {
                noPassado++;
            }
        }

        return (noPassado, noPresente);
    }

    private static bool MudancaDentroDosLimites(int mudanca) =>
        mudanca >= PrimeiraMudanca && mudanca <= UltimaMudanca;

    private static string Erro(string ficheiro, string elemento, string campo, string valor, string problema) =>
        $"Ficheiro {ficheiro}, elemento {elemento}, campo {campo}, valor {valor}: {problema}";
}
