using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GdUnit4;
using Godot;
using static GdUnit4.Assertions;

namespace Heirloom.Tests.Integration.Jogo;

/// <summary>testes do mapa das teclas do projeto</summary>
[TestSuite]
public class JogoMapaDasTeclasTest
{
    private const string CaminhoDoProjeto = "res://project.godot";

    // é o valor que o Godot usa para todos os dispositivos
    private const int TodosOsDispositivos = -1;

    // um número qualquer, diferente do que o teclado usa
    private const int OutroDispositivo = 3;

    [TestCase]
    [RequireGodotRuntime]
    public void MapaDasTeclas_AcoesDeAndar_TemWasdESetaPelaPosicaoFisica()
    {
        // preparar
        var esperadas = new Dictionary<string, string>
        {
            [Acoes.AndarCima] = Juntar(Fisica(Key.W), Fisica(Key.Up)),
            [Acoes.AndarBaixo] = Juntar(Fisica(Key.S), Fisica(Key.Down)),
            [Acoes.AndarEsquerda] = Juntar(Fisica(Key.A), Fisica(Key.Left)),
            [Acoes.AndarDireita] = Juntar(Fisica(Key.D), Fisica(Key.Right)),
        };

        // executar e verificar
        VerificarTeclas(esperadas);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void MapaDasTeclas_ITabEnterEEsc_IdentificamSePelaTecla()
    {
        // preparar
        var esperadas = new Dictionary<string, string>
        {
            [Acoes.Inventario] = Juntar(Tecla(Key.I), Tecla(Key.Tab)),
            [Acoes.Pausa] = Juntar(Tecla(Key.Escape)),
            [Acoes.FolhaConfirmar] = Juntar(Tecla(Key.Enter)),
            [Acoes.FolhaCancelar] = Juntar(Tecla(Key.Escape)),
        };

        // executar e verificar
        VerificarTeclas(esperadas);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void MapaDasTeclas_SetasNasFolhas_TemAcoesProprias()
    {
        // preparar: o WASD não faz nada numa folha
        var esperadas = new Dictionary<string, string>
        {
            [Acoes.FolhaCima] = Juntar(Fisica(Key.Up)),
            [Acoes.FolhaBaixo] = Juntar(Fisica(Key.Down)),
            [Acoes.FolhaEsquerda] = Juntar(Fisica(Key.Left)),
            [Acoes.FolhaDireita] = Juntar(Fisica(Key.Right)),
        };

        // executar e verificar
        VerificarTeclas(esperadas);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void MapaDasTeclas_NomesEmAcoes_SaoAsAcoesDoJogoENenhumaEUi()
    {
        // preparar
        string[] nomes = NomesEmAcoes();
        string projeto = File.ReadAllText(ProjectSettings.GlobalizePath(CaminhoDoProjeto));

        // executar: as ui_* que o Godot traz ficam de fora
        string[] doJogo = InputMap.GetActions()
            .Select(acao => acao.ToString())
            .Where(acao => !acao.StartsWith("ui_"))
            .ToArray();

        // verificar: o projeto também não pode mudar uma ui_*
        AssertInt(nomes.Length).IsEqual(12);
        AssertArray(doJogo).ContainsExactlyInAnyOrder(nomes);
        AssertBool(projeto.Contains("\nui_")).IsFalse();
    }

    [TestCase]
    [RequireGodotRuntime]
    public void MapaDasTeclas_TeclaDeQualquerDispositivo_AAcaoAceita()
    {
        foreach (string acao in NomesEmAcoes())
        {
            // preparar
            InputEventKey[] eventos = InputMap.ActionGetEvents(acao).OfType<InputEventKey>().ToArray();
            AssertInt(eventos.Length).IsGreater(0);

            foreach (InputEventKey doMapa in eventos)
            {
                foreach (int dispositivo in new[] { (int)InputEvent.DeviceIdKeyboard, OutroDispositivo })
                {
                    var premida = new InputEventKey
                    {
                        Device = dispositivo,
                        Keycode = doMapa.Keycode,
                        PhysicalKeycode = doMapa.PhysicalKeycode,
                        Pressed = true,
                    };

                    // executar
                    bool aceite = InputMap.EventIsAction(premida, acao);

                    // verificar
                    AssertInt(doMapa.Device).IsEqual(TodosOsDispositivos);
                    AssertBool(aceite).IsTrue();
                }
            }
        }
    }

    private static string[] NomesEmAcoes() => typeof(Acoes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(campo => campo.IsLiteral)
        .Select(campo => (string)campo.GetRawConstantValue())
        .ToArray();

    // compara as teclas todas de cada ação, sem contar a ordem
    private static void VerificarTeclas(Dictionary<string, string> esperadas)
    {
        foreach ((string acao, string teclas) in esperadas)
        {
            AssertBool(InputMap.HasAction(acao)).IsTrue();

            string noMapa = Juntar(InputMap.ActionGetEvents(acao).Select(Descrever).ToArray());

            AssertString($"{acao}: {noMapa}").IsEqual($"{acao}: {teclas}");
        }
    }

    private static string Descrever(InputEvent evento) => evento switch
    {
        InputEventKey { Keycode: Key.None } tecla => Fisica(tecla.PhysicalKeycode),
        InputEventKey { PhysicalKeycode: Key.None } tecla => Tecla(tecla.Keycode),
        _ => evento.AsText(),
    };

    private static string Fisica(Key tecla) => $"posição {tecla}";

    private static string Tecla(Key tecla) => $"tecla {tecla}";

    private static string Juntar(params string[] teclas) => string.Join(", ", teclas.Order());
}
