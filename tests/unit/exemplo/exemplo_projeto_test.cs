using GdUnit4;
using Godot;
using static GdUnit4.Assertions;

namespace Heirloom.Tests.Unit.Exemplo;

/// <summary>teste de exemplo, confirma que os testes correm dentro do Godot</summary>
[TestSuite]
public class ExemploProjetoTest
{
    [TestCase]
    [RequireGodotRuntime]
    public void LerNomeDoProjeto_DevolveHeirloom()
    {
        // preparar
        const string definicao = "application/config/name";

        // executar
        string nome = ProjectSettings.GetSetting(definicao).AsString();

        // verificar
        AssertString(nome).IsEqual("Heirloom");
    }
}
