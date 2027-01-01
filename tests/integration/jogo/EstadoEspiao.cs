using System.Collections.Generic;

namespace Heirloom.Tests.Integration.Jogo;

/// <summary>estado do mundo que regista as chamadas do arranque</summary>
public partial class EstadoEspiao : EstadoDoMundo
{
    internal List<string> Registo { get; set; }

    internal DadosDeJogo DadosRecebidos { get; private set; }

    /// <summary>regista o momento em que o nó fica pronto</summary>
    public override void _Ready()
    {
        Registo.Add("Estado._Ready");
        base._Ready();
    }

    /// <summary>regista a chamada e guarda os dados recebidos</summary>
    /// <param name="dados">dados passados pelo Jogo</param>
    public override void Iniciar(DadosDeJogo dados)
    {
        Registo.Add("Iniciar");
        DadosRecebidos = dados;
        base.Iniciar(dados);
    }

    /// <summary>regista a chamada antes de o aviso sair</summary>
    public override void NovaPartida()
    {
        Registo.Add("NovaPartida");
        base.NovaPartida();
    }
}
