using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using GdUnit4;
using Godot;
using static GdUnit4.Assertions;

namespace Heirloom.Tests.Integration.Dados;

/// <summary>testes da leitura dos dados com a tabela real, que nunca é alterada</summary>
[TestSuite]
public class DadosTabelaRealTest
{
    private const string CaminhoQueNaoExiste = "res://tests/integration/dados/tabela_que_nao_existe.tres";
    private const string CaminhoDeOutraClasse = "res://src/Jogo/Jogo.tscn";
    private const string CaminhoComOutraClasseNasLinhas = "res://tests/integration/dados/tabela_com_outra_classe.tres";
    private const string CaminhoDoCatalogo = "res://database/dados_iniciais.sql";
    private const string PastaDoCodigo = "res://src";

    [TestCase]
    [RequireGodotRuntime]
    public void Carregar_TabelaDoMvp_DevolveTrueSemErrosNemAvisos()
    {
        // preparar
        DadosDeJogo dados = AutoFree(new DadosDeJogo());
        var tabela = ResourceLoader.Load(DadosDeJogo.CaminhoDaTabela) as TabelaDeConsequencias;

        // executar
        bool aceite = dados.Carregar();
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, DadosDeJogo.CaminhoDaTabela.GetFile());

        // verificar
        AssertBool(aceite).IsTrue();
        AssertInt(resultado.Erros.Count).IsEqual(0);
        AssertInt(resultado.ErrosSemRecusa.Count).IsEqual(0);
        AssertInt(resultado.Avisos.Count).IsEqual(0);

        // as linhas do MVP
        AssertString(string.Join(", ", dados.MudancasAtivas)).IsEqual("1");
        AssertString(string.Join(", ", dados.Linhas.Select(Descrever).OrderBy(linha => linha, StringComparer.Ordinal)))
            .IsEqual(
                "fotografia_da_teresa_e_do_rui 1 Presente sala, "
                + "jarra 1 Ano1962 sala, "
                + "jarra 1 Presente sala");
    }

    [TestCase(CaminhoQueNaoExiste)]
    [TestCase(CaminhoDeOutraClasse)]
    [TestCase(CaminhoComOutraClasseNasLinhas)]
    [RequireGodotRuntime]
    public void CarregarDe_FicheiroEmFaltaOuDeOutraClasse_DevolveFalseSemExcecao(string caminho)
    {
        // preparar
        DadosDeJogo dados = AutoFree(new DadosDeJogo());

        // executar: uma exceção faria o teste falhar
        bool aceite = dados.CarregarDe(caminho);

        // verificar
        AssertBool(aceite).IsFalse();
        AssertInt(dados.MudancasAtivas.Count).IsEqual(0);
        AssertInt(dados.Linhas.Count).IsEqual(0);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void TabelaComOutraClasse_LidaPeloGodot_FicaComAsLinhasVazias()
    {
        // executar
        var tabela = ResourceLoader.Load(CaminhoComOutraClasseNasLinhas) as TabelaDeConsequencias;

        // verificar: o ficheiro abre e só as linhas ficam vazias
        AssertObject(tabela).IsNotNull();
        AssertInt(tabela.MudancasAtivas.Count).IsEqual(1);
        AssertInt(tabela.Linhas.Count).IsEqual(0);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Carregar_MudancasDaTabela_ExistemNoCatalogoComAsOpcoesDoEnum()
    {
        // preparar
        string catalogo = File.ReadAllText(ProjectSettings.GlobalizePath(CaminhoDoCatalogo));
        List<(int IdEscolha, int Segundo)> escolhas = LerLinhasDoInsert(catalogo, "Escolha");
        List<(int IdEscolha, int Segundo)> opcoes = LerLinhasDoInsert(catalogo, "Opcao");
        DadosDeJogo dados = AutoFree(new DadosDeJogo());

        // executar
        dados.Carregar();
        var mudancas = new SortedSet<int>(dados.MudancasAtivas.Concat(dados.Linhas.Select(linha => linha.Mudanca)));

        // verificar
        AssertInt(mudancas.Count).IsGreater(0);
        foreach (int mudanca in mudancas)
        {
            AssertBool(escolhas.Any(escolha => escolha.IdEscolha == mudanca))
                .OverrideFailureMessage($"A mudança {mudanca} não é um IdEscolha do catálogo")
                .IsTrue();
            AssertString(string.Join(", ", opcoes.Where(o => o.IdEscolha == mudanca).Select(o => o.Segundo).Order()))
                .IsEqual($"{(int)ValorMudanca.Mudou}, {(int)ValorMudanca.Manteve}");
        }
    }

    [TestCase]
    [RequireGodotRuntime]
    public void CodigoECenas_ComCaminhoDosDados_SaoSoODadosDeJogo()
    {
        // preparar
        string pasta = ProjectSettings.GlobalizePath(PastaDoCodigo);

        // executar
        IEnumerable<string> comCaminho = Directory
            .EnumerateFiles(pasta, "*", SearchOption.AllDirectories)
            .Where(ficheiro => Path.GetExtension(ficheiro) is ".cs" or ".tscn")
            .Where(ficheiro => File.ReadAllText(ficheiro).Contains("assets/data"))
            .Select(Path.GetFileName);

        // verificar
        AssertString(string.Join(", ", comCaminho)).IsEqual("DadosDeJogo.cs");
    }

    private static string Descrever(LinhaDeConsequencia linha) =>
        $"{linha.Objeto} {linha.Mudanca} {linha.Epoca} {linha.Divisao}";

    // os dois primeiros números de cada linha de um INSERT do catálogo
    private static List<(int Primeiro, int Segundo)> LerLinhasDoInsert(string sql, string tabela)
    {
        Match insert = Regex.Match(sql, $@"INSERT INTO {tabela} \([^)]*\) VALUES(?<linhas>.*?);", RegexOptions.Singleline);

        return Regex.Matches(insert.Groups["linhas"].Value, @"^\s*\((\d+),\s*(\d+),", RegexOptions.Multiline)
            .Select(linha => (int.Parse(linha.Groups[1].Value), int.Parse(linha.Groups[2].Value)))
            .ToList();
    }
}
