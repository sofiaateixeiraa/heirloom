using Godot;

namespace Heirloom;

/// <summary>raiz da cena principal, os sistemas são nós filhos dela</summary>
public partial class Jogo : Node
{
    /// <summary>lê os dados, inicia os sistemas e só no fim pede a partida nova</summary>
    public override void _Ready()
    {
        var dados = GetNode<DadosDeJogo>("DadosDeJogo");
        var estado = GetNode<EstadoDoMundo>("EstadoDoMundo");

        // com os dados recusados a partida não começa
        if (!dados.Carregar())
        {
            return;
        }

        // os sistemas seguintes entram aqui, pela ordem do ADR-0002
        estado.Iniciar(dados);

        // fica sempre no fim, para todos já estarem à escuta
        estado.NovaPartida();
    }
}
