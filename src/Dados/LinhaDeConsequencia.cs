using Godot;

namespace Heirloom;

/// <summary>
/// uma linha da tabela de consequências, diz que objeto muda, em que época e em
/// que divisão
/// </summary>
[GlobalClass]
public partial class LinhaDeConsequencia : Resource
{
    /// <summary>valor inválido de propósito, para o validador o apanhar</summary>
    public const int MudancaPorPreencher = -1;

    /// <summary>nome do objeto que muda, <c>null</c> enquanto não for preenchido</summary>
    [Export]
    public StringName Objeto { get; private set; }

    /// <summary>número da mudança de que o objeto depende</summary>
    [Export]
    public int Mudanca { get; private set; } = MudancaPorPreencher;

    /// <summary>época em que o objeto muda</summary>
    [Export]
    public Epoca Epoca { get; private set; } = (Epoca)(-1);

    /// <summary>nome da divisão do objeto, <c>null</c> enquanto não for preenchido</summary>
    [Export]
    public StringName Divisao { get; private set; }

    /// <summary>construtor vazio, o Godot precisa dele para ler o ficheiro</summary>
    public LinhaDeConsequencia()
    {
    }

    /// <summary>cria uma linha com todos os campos, para os testes</summary>
    public LinhaDeConsequencia(StringName objeto, int mudanca, Epoca epoca, StringName divisao)
    {
        Objeto = objeto;
        Mudanca = mudanca;
        Epoca = epoca;
        Divisao = divisao;
    }
}
