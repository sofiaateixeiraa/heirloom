using GdUnit4;
using Godot.Collections;
using static GdUnit4.Assertions;

namespace Heirloom.Tests.Unit.Dados;

/// <summary>
/// Testes da story 003: as classes da tabela de consequências e a regra de que
/// cada objeto depende de uma só mudança (TR-mundo-002).
/// </summary>
[TestSuite]
public class DadosObjetoComDuasMudancasTest
{
    private const string Ficheiro = "tabela_de_teste.tres";

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_ObjetoComDuasMudancas_RecusaEDizONome()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabela(
            new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "sala"),
            new LinhaDeConsequencia("jarra", 2, Epoca.Ano1994, "sala"),
            new LinhaDeConsequencia("livro", 1, Epoca.Ano1994, "sala"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertBool(resultado.Aceite).IsFalse();
        AssertInt(resultado.Linhas.Count).IsEqual(0);
        AssertInt(resultado.MudancasAtivas.Count).IsEqual(0);
        AssertInt(resultado.Erros.Count).IsEqual(1);
        AssertString(resultado.Erros[0]).IsEqual(
            "Ficheiro tabela_de_teste.tres, elemento jarra, campo Mudanca, valor 1 e 2: "
            + "um objeto só pode depender de uma mudança");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_VariasLinhasDaMesmaMudanca_AceitaECopiaOsDados()
    {
        // Preparar
        var jarraNoPresente = new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "sala");
        var jarraEm1994 = new LinhaDeConsequencia("jarra", 1, Epoca.Ano1994, "sala");
        var carta = new LinhaDeConsequencia("carta", 2, Epoca.Ano1962, "quarto");
        TabelaDeConsequencias tabela = CriarTabela(jarraNoPresente, jarraEm1994, carta);

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);
        tabela.Linhas.Clear();
        tabela.MudancasAtivas.Clear();

        // Verificar
        AssertBool(resultado.Aceite).IsTrue();
        AssertInt(resultado.Erros.Count).IsEqual(0);
        AssertInt(resultado.Avisos.Count).IsEqual(0);
        AssertInt(resultado.Linhas.Count).IsEqual(3);
        AssertObject(resultado.Linhas[0]).IsSame(jarraNoPresente);
        AssertObject(resultado.Linhas[1]).IsSame(jarraEm1994);
        AssertObject(resultado.Linhas[2]).IsSame(carta);
        AssertInt(resultado.MudancasAtivas.Count).IsEqual(1);
        AssertInt(resultado.MudancasAtivas[0]).IsEqual(1);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_TabelaSemValores_AssinalaAsDuasListas()
    {
        // Preparar
        var tabela = new TabelaDeConsequencias();

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertBool(resultado.Aceite).IsFalse();
        AssertInt(resultado.Erros.Count).IsEqual(2);
        AssertString(resultado.Erros[0]).Contains("elemento tabela, campo MudancasAtivas, valor (vazio)");
        AssertString(resultado.Erros[1]).Contains("elemento tabela, campo Linhas, valor (vazio)");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_LinhaSemValores_AssinalaOsQuatroCampos()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabela(
            new LinhaDeConsequencia(),
            new LinhaDeConsequencia("livro", 1, Epoca.Ano1994, "sala"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertBool(resultado.Aceite).IsFalse();
        AssertInt(resultado.Erros.Count).IsEqual(4);
        AssertString(resultado.Erros[0]).Contains("elemento linha 0, campo Objeto, valor (vazio)");
        AssertString(resultado.Erros[1]).Contains("elemento linha 0, campo Mudanca, valor -1");
        AssertString(resultado.Erros[2]).Contains("elemento linha 0, campo Epoca, valor -1");
        AssertString(resultado.Erros[3]).Contains("elemento linha 0, campo Divisao, valor (vazio)");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_LinhaNulaENomesVazios_AssinalaSemExcecao()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabela(
            null,
            new LinhaDeConsequencia("", 1, Epoca.Presente, ""),
            new LinhaDeConsequencia("livro", 1, Epoca.Ano1994, "sala"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertInt(resultado.Erros.Count).IsEqual(3);
        AssertString(resultado.Erros[0]).Contains("elemento linha 0, campo Linhas, valor (nulo)");
        AssertString(resultado.Erros[1]).Contains("elemento linha 1, campo Objeto, valor (vazio)");
        AssertString(resultado.Erros[2]).Contains("elemento linha 1, campo Divisao, valor (vazio)");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_DoisProblemasDiferentes_RegistaOsDoisErros()
    {
        // Preparar
        TabelaDeConsequencias tabela = CriarTabela(
            new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "sala"),
            new LinhaDeConsequencia("jarra", 2, Epoca.Ano1994, "sala"),
            new LinhaDeConsequencia("carta", 2, Epoca.Presente, null),
            new LinhaDeConsequencia("livro", 1, Epoca.Ano1994, "sala"));

        // Executar
        ResultadoDaValidacao resultado = ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertInt(resultado.Erros.Count).IsEqual(2);
        AssertString(resultado.Erros[0])
            .Contains("Ficheiro tabela_de_teste.tres, elemento linha 2, campo Divisao, valor (vazio)");
        AssertString(resultado.Erros[1])
            .Contains("Ficheiro tabela_de_teste.tres, elemento jarra, campo Mudanca, valor 1 e 2");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Validar_TabelaComProblemas_NaoAlteraOsRecursos()
    {
        // Preparar
        var jarra = new LinhaDeConsequencia("jarra", 1, Epoca.Presente, "sala");
        var porPreencher = new LinhaDeConsequencia();
        TabelaDeConsequencias tabela = CriarTabela(jarra, null, porPreencher);

        // Executar
        ValidadorDeDados.Validar(tabela, Ficheiro);

        // Verificar
        AssertInt(tabela.MudancasAtivas.Count).IsEqual(1);
        AssertInt(tabela.MudancasAtivas[0]).IsEqual(1);
        AssertInt(tabela.Linhas.Count).IsEqual(3);
        AssertObject(tabela.Linhas[0]).IsSame(jarra);
        AssertObject(tabela.Linhas[1]).IsNull();
        AssertObject(tabela.Linhas[2]).IsSame(porPreencher);

        AssertString(jarra.Objeto.ToString()).IsEqual("jarra");
        AssertInt(jarra.Mudanca).IsEqual(1);
        AssertBool(jarra.Epoca == Epoca.Presente).IsTrue();
        AssertString(jarra.Divisao.ToString()).IsEqual("sala");

        AssertBool(porPreencher.Objeto == null).IsTrue();
        AssertInt(porPreencher.Mudanca).IsEqual(-1);
        AssertInt((int)porPreencher.Epoca).IsEqual(-1);
        AssertBool(porPreencher.Divisao == null).IsTrue();
    }

    private static TabelaDeConsequencias CriarTabela(params LinhaDeConsequencia[] linhas)
    {
        return new TabelaDeConsequencias(
            new Array<int> { 1 },
            new Array<LinhaDeConsequencia>(linhas));
    }
}
