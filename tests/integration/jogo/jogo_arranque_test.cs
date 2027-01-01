using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using GdUnit4;
using Godot;
using static GdUnit4.Assertions;

namespace Heirloom.Tests.Integration.Jogo;

/// <summary>testes da ordem do arranque e da partida nova</summary>
[TestSuite]
public class JogoArranqueTest
{
    private const string CaminhoDaCena = "res://src/Jogo/Jogo.tscn";
    private const string CaminhoDoProjeto = "res://project.godot";
    private const string PastaDoCodigo = "res://src";

    [TestCase]
    [RequireGodotRuntime]
    public void Arranque_DadosAceites_CarregaIniciaUmaVezEPedeAPartidaNoFim()
    {
        // preparar
        var registo = new List<string>();
        (Node jogo, DadosEspiao dados, EstadoEspiao estado) = CriarJogoComEspioes(registo, recusar: false);
        estado.PartidaNova += () => registo.Add("primeiro ouvinte");
        estado.PartidaNova += () => registo.Add("segundo ouvinte");

        // executar
        PorNaArvore(jogo);

        // verificar: os nós ficam prontos antes do arranque e os avisos chegam pela ordem das ligações
        AssertString(PassosDepoisDosReady(registo)).IsEqual(
            "Carregar, Iniciar, NovaPartida, primeiro ouvinte, segundo ouvinte");
        AssertObject(estado.DadosRecebidos).IsSame(dados);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Arranque_OuvinteAntesDeACenaEntrarNaArvore_RecebeUmSoPartidaNova()
    {
        // preparar
        Node jogo = CriarJogo();
        var dados = jogo.GetNode<DadosDeJogo>("DadosDeJogo");
        int avisos = 0;
        int linhasNoAviso = 0;
        jogo.GetNode<EstadoDoMundo>("EstadoDoMundo").PartidaNova += () =>
        {
            avisos++;
            linhasNoAviso = dados.Linhas.Count;
        };

        // executar
        PorNaArvore(jogo);

        // verificar
        AssertInt(avisos).IsEqual(1);
        AssertInt(linhasNoAviso).IsGreater(0);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Arranque_DadosRecusados_NaoChamaIniciarNemNovaPartida()
    {
        // preparar
        var registo = new List<string>();
        (Node jogo, _, _) = CriarJogoComEspioes(registo, recusar: true);

        // executar
        PorNaArvore(jogo);

        // verificar
        AssertString(PassosDepoisDosReady(registo)).IsEqual("Carregar");
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Arranque_DadosRecusados_NaoEmitePartidaNova()
    {
        // preparar
        (Node jogo, _, EstadoEspiao estado) = CriarJogoComEspioes(new List<string>(), recusar: true);
        int avisos = 0;
        estado.PartidaNova += () => avisos++;

        // executar
        PorNaArvore(jogo);

        // verificar
        AssertInt(avisos).IsEqual(0);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void Projeto_CodigoEDefinicoes_SemAutoloadsInstanceNemMudancasDeCena()
    {
        // preparar
        string projeto = File.ReadAllText(ProjectSettings.GlobalizePath(CaminhoDoProjeto));
        var proibido = new Regex(@"\bstatic\b[^;({=]*\bInstance\b|ChangeSceneTo(File|Packed|Node)|ReloadCurrentScene");

        // executar
        IEnumerable<string> comProibido = Directory
            .EnumerateFiles(ProjectSettings.GlobalizePath(PastaDoCodigo), "*.cs", SearchOption.AllDirectories)
            .Where(ficheiro => proibido.IsMatch(File.ReadAllText(ficheiro)))
            .Select(Path.GetFileName);

        // verificar
        AssertBool(projeto.Contains("[autoload]")).IsFalse();
        AssertString(string.Join(", ", comProibido)).IsEmpty();
    }

    private static Node CriarJogo() => AutoFree(GD.Load<PackedScene>(CaminhoDaCena).Instantiate());

    // troca os sistemas por espiões antes de a cena entrar na árvore, na mesma posição
    private static (Node Jogo, DadosEspiao Dados, EstadoEspiao Estado) CriarJogoComEspioes(
        List<string> registo, bool recusar)
    {
        Node jogo = CriarJogo();
        var dados = new DadosEspiao { Registo = registo, Recusar = recusar };
        var estado = new EstadoEspiao { Registo = registo };
        Substituir(jogo, "DadosDeJogo", dados);
        Substituir(jogo, "EstadoDoMundo", estado);

        return (jogo, dados, estado);
    }

    // os dois nós têm de ficar prontos primeiro, mas a ordem entre eles não importa
    private static string PassosDepoisDosReady(List<string> registo)
    {
        AssertArray(registo.Take(2).ToArray()).ContainsExactlyInAnyOrder("Dados._Ready", "Estado._Ready");

        return string.Join(", ", registo.Skip(2));
    }

    private static void Substituir(Node jogo, string nome, Node espiao)
    {
        Node original = jogo.GetNode(nome);
        int posicao = original.GetIndex();
        jogo.RemoveChild(original);
        original.Free();

        espiao.Name = nome;
        jogo.AddChild(espiao);
        jogo.MoveChild(espiao, posicao);
    }

    private static void PorNaArvore(Node jogo) => ((SceneTree)Engine.GetMainLoop()).Root.AddChild(jogo);
}
