using GdUnit4;
using Godot;
using static GdUnit4.Assertions;

namespace Heirloom.Tests.Unit.Exemplo;

/// <summary>
/// Teste de exemplo. Confirma que os testes correm dentro do Godot e com o
/// projeto do jogo.
/// </summary>
[TestSuite]
public class ExemploProjetoTest
{
    [TestCase]
    [RequireGodotRuntime]
    public void LerNomeDoProjeto_DevolveHeirloom()
    {
        // Preparar
        const string definicao = "application/config/name";

        // Executar
        string nome = ProjectSettings.GetSetting(definicao).AsString();

        // Verificar
        AssertString(nome).IsEqual("Heirloom");
    }
}
