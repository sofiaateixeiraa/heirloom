using System.Collections.Generic;

namespace Heirloom.Tests.Integration.Jogo;

/// <summary>dados que registam as chamadas e podem simular a recusa sem tocar no ficheiro real</summary>
public partial class DadosEspiao : DadosDeJogo
{
    internal List<string> Registo { get; set; }

    internal bool Recusar { get; set; }

    /// <summary>regista o momento em que o nó fica pronto</summary>
    public override void _Ready()
    {
        Registo.Add("Dados._Ready");
        base._Ready();
    }

    /// <summary>regista a chamada e lê os dados, a não ser que deva recusar</summary>
    /// <returns><c>false</c> se os dados foram recusados</returns>
    public override bool Carregar()
    {
        Registo.Add("Carregar");
        return !Recusar && base.Carregar();
    }
}
