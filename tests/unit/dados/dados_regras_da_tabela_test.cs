using GdUnit4;
using Godot.Collections;
using static GdUnit4.Assertions;

namespace Heirloom.Tests.Unit.Dados;

/// <summary>
/// Testes da story 004: as restantes regras da tabela de consequências
/// (TR-mundo-002). Cada caso parte de uma tabela válida e muda uma só coisa.
/// </summary>
[TestSuite]
public class DadosRegrasDaTabelaTest
{
    private const string Ficheiro = "tabela_de_teste.tres";

    [TestCase(0)]
    [TestCase(5)]
    [RequireGodotRuntime]
    public void Validar_LinhaComMudancaForaDosLimites_RecusaComUmErro(int mudanca)
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabelaValidaCom(
            new LinhaDeConsequencia("carta", mudanca, Epoca.Presente, "quarto"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, $"elemento linha 2, campo Mudanca, valor {mudanca}: ");
    }

    [TestCase(0)]
    [TestCase(5)]
    [RequireGodotRuntime]
    public void Validar_MudancaAtivaForaDosLimites_RecusaComUmErro(int mudanca)
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabelaValidaCom();
        tabela.MudancasAtivas.Add(mudanca);

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, $"elemento tabela, campo MudancasAtivas, valor {mudanca}: ");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_MudancasNosLimites_Aceita()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabela(
            new Array<int> { 1, 4 },
            new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "sala"),
            new LinhaDeConsequencia("jarra", 1, Epoca.Ano1994, "sala"),
            new LinhaDeConsequencia("carta", 4, Epoca.Presente, "quarto"),
            new LinhaDeConsequencia("carta", 4, Epoca.Ano1962, "quarto"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertBool(resultado.Aceite).IsTrue();
        AssertInt(resultado.Erros.Count).IsEqual(0);
        AssertInt(resultado.ErrosSemRecusa.Count).IsEqual(0);
    }

    [TestCase(-1)]
    [TestCase(3)]
    [RequireGodotRuntime]
    public void Validar_EpocaQueNaoExiste_RecusaComUmErro(int epoca)
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabelaValidaCom(
            new LinhaDeConsequencia("carta", 1, (Epoca)epoca, "quarto"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, $"elemento linha 2, campo Epoca, valor {epoca}: ");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_NomeVazio_RecusaComUmErro()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabelaValidaCom(
            new LinhaDeConsequencia("", 1, Epoca.Presente, "quarto"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, "elemento linha 2, campo Objeto, valor (vazio): ");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_NomeNulo_RecusaComUmErro()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabelaValidaCom(
            new LinhaDeConsequencia(null, 1, Epoca.Presente, "quarto"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, "elemento linha 2, campo Objeto, valor (vazio): ");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_DuasLinhasDoMesmoObjetoNaMesmaEpoca_RecusaComUmErro()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabelaValidaCom(
            new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "quarto"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, "elemento jarra, campo Epoca, valor Presente: ");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_LinhaNula_RecusaComUmErroSemExcecao()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabelaValidaCom(new LinhaDeConsequencia[] { null });

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, "elemento linha 2, campo Linhas, valor (nulo): ");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_ListaDeLinhasVazia_RecusaComUmErroSemExcecao()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabela(new Array<int> { 1 });

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, "elemento tabela, campo Linhas, valor (vazio): ");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_ListaDeMudancasAtivasVazia_RecusaComUmErroSemExcecao()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabelaValidaCom();
        tabela.MudancasAtivas.Clear();

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, "elemento tabela, campo MudancasAtivas, valor (vazio): ");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_MudancaAtivaSemLinhaNoPassado_RecusaComUmErro()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabela(
            new Array<int> { 1 },
            new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "sala"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, "elemento mudança 1, campo Linhas, valor 0 no passado: ");
    }

    [TestCase(Epoca.Ano1994)]
    [TestCase(Epoca.Ano1962)]
    [RequireGodotRuntime]
    public void Validar_MudancaAtivaComDuasLinhasNoPassado_RecusaComUmErro(Epoca segundaEpoca)
    {
        // Preparar: a tabela válida já tem a jarra em 1994
        TabelaDeConsequencias tabela = CriarTabelaValidaCom(
            new LinhaDeConsequencia("carta", 1, segundaEpoca, "quarto"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, "elemento mudança 1, campo Linhas, valor 2 no passado: ");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_LinhaErradaEMudancaSemPassado_RegistaOsDoisErros()
    {
        // Preparar: a época que não existe não conta como passado
        TabelaDeConsequencias tabela = CriarTabela(
            new Array<int> { 1 },
            new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "sala"),
            new LinhaDeConsequencia("jarra", 1, (Epoca)3, "sala"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertBool(resultado.Aceite).IsFalse();
        AssertInt(resultado.Erros.Count).IsEqual(2);
        AssertString(resultado.Erros[0]).Contains("elemento linha 1, campo Epoca, valor 3: ");
        AssertString(resultado.Erros[1]).Contains("elemento mudança 1, campo Linhas, valor 0 no passado: ");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_MudancaAtivaSemLinhasNoPresente_AceitaERegistaUmErro()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabela(
            new Array<int> { 1 },
            new LinhaDeConsequencia("jarra", 1, Epoca.Ano1994, "sala"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertBool(resultado.Aceite).IsTrue();
        AssertInt(resultado.Erros.Count).IsEqual(0);
        AssertInt(resultado.Linhas.Count).IsEqual(1);
        AssertInt(resultado.ErrosSemRecusa.Count).IsEqual(1);
        AssertString(resultado.ErrosSemRecusa[0]).IsEqual(
            "Ficheiro tabela_de_teste.tres, elemento mudança 1, campo Linhas, valor 0 no presente: "
            + "a mudança ativa não tem linhas no presente");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_MudancaInativaSemPassado_Aceita()
    {
        // Preparar: a mudança 2 tem linhas mas não está ativa
        TabelaDeConsequencias tabela = CriarTabelaValidaCom(
            new LinhaDeConsequencia("carta", 2, Epoca.Presente, "quarto"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertBool(resultado.Aceite).IsTrue();
        AssertInt(resultado.ErrosSemRecusa.Count).IsEqual(0);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_MudancaInativaSemPresente_AceitaSemErros()
    {
        // Preparar: a mudança 2 só tem passado mas não está ativa
        TabelaDeConsequencias tabela = CriarTabelaValidaCom(
            new LinhaDeConsequencia("carta", 2, Epoca.Ano1962, "quarto"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertBool(resultado.Aceite).IsTrue();
        AssertInt(resultado.ErrosSemRecusa.Count).IsEqual(0);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_MudancaAtivaSemNenhumaLinha_RecusaERegistaOsDoisTiposDeErro()
    {
        // Preparar: a mudança 2 está ativa mas não tem linhas
        TabelaDeConsequencias tabela = CriarTabelaValidaCom();
        tabela.MudancasAtivas.Add(2);

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, "elemento mudança 2, campo Linhas, valor 0 no passado: ");
        AssertInt(resultado.Linhas.Count).IsEqual(0);
        AssertInt(resultado.ErrosSemRecusa.Count).IsEqual(1);
        AssertString(resultado.ErrosSemRecusa[0])
            .Contains("elemento mudança 2, campo Linhas, valor 0 no presente: ");
    }

    [TestCase(0)]
    [TestCase(5)]
    [RequireGodotRuntime]
    public void Validar_ObjetoRepetidoComMudancaForaDosLimites_RecusaComUmErro(int mudanca)
    {
        // Preparar: a jarra já depende da mudança 1 na tabela válida
        TabelaDeConsequencias tabela = CriarTabelaValidaCom(
            new LinhaDeConsequencia("jarra", mudanca, Epoca.Ano1962, "sala"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertUnicoErro(resultado, $"elemento linha 2, campo Mudanca, valor {mudanca}: ");
    }

    private static TabelaDeConsequencias CriarTabelaValidaCom(params LinhaDeConsequencia[] outrasLinhas)
    {
        TabelaDeConsequencias tabela = CriarTabela(
            new Array<int> { 1 },
            new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "sala"),
            new LinhaDeConsequencia("jarra", 1, Epoca.Ano1994, "sala"));

        foreach (LinhaDeConsequencia linha in outrasLinhas)
        {
            tabela.Linhas.Add(linha);
        }

        return tabela;
    }

    private static TabelaDeConsequencias CriarTabela(
        Array<int> mudancasAtivas,
        params LinhaDeConsequencia[] linhas)
    {
        return new TabelaDeConsequencias(mudancasAtivas, new Array<LinhaDeConsequencia>(linhas));
    }

    private static void AssertUnicoErro(ResultadoDaValidacao resultado, string parte)
    {
        AssertBool(resultado.Aceite).IsFalse();
        AssertInt(resultado.Erros.Count).IsEqual(1);
        AssertString(resultado.Erros[0]).Contains(parte);
    }
}
