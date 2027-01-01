using Godot;
using Godot.Collections;

namespace Heirloom;

/// <summary>
/// tabela de consequências lida de um ficheiro, o jogo usa a cópia aceite pelo
/// validador
/// </summary>
[GlobalClass]
public partial class TabelaDeConsequencias : Resource
{
    /// <summary>números das mudanças ativas</summary>
    [Export]
    public Array<int> MudancasAtivas { get; private set; } = new();

    /// <summary>linhas da tabela, um ficheiro mal preenchido pode ter linhas <c>null</c></summary>
    [Export]
    public Array<LinhaDeConsequencia> Linhas { get; private set; } = new();

    /// <summary>construtor vazio, o Godot precisa dele para ler o ficheiro</summary>
    public TabelaDeConsequencias()
    {
    }

    /// <summary>cria uma tabela com todos os campos, para os testes</summary>
    public TabelaDeConsequencias(Array<int> mudancasAtivas, Array<LinhaDeConsequencia> linhas)
    {
        MudancasAtivas = mudancasAtivas;
        Linhas = linhas;
    }
}
