using System;
using System.Collections.Generic;
using Godot;

namespace Heirloom;

/// <summary>estado da partida, com as regras do design/gdd/estado-do-mundo.md</summary>
public partial class EstadoDoMundo : Node
{
    /// <summary>aviso de que a época mudou</summary>
    /// <param name="epoca">época nova</param>
    [Signal]
    public delegate void EpocaMudouEventHandler(Epoca epoca);

    /// <summary>aviso de reinício, quem o recebe volta a ler tudo</summary>
    [Signal]
    public delegate void PartidaNovaEventHandler();

    // uma mudança que não está aqui está por decidir
    private readonly Dictionary<int, ValorMudanca> _valores = new();
    private readonly HashSet<int> _visitas = new();
    private readonly HashSet<int> _exames = new();
    private readonly HashSet<Marco> _marcos = new();

    private DadosDeJogo _dados;

    /// <summary>época em que a Inês está</summary>
    public Epoca Epoca { get; private set; } = Epoca.Presente;

    /// <summary>recebe os dados de jogo já carregados, só é chamado uma vez, no arranque</summary>
    /// <param name="dados">dados aceites pelo validador</param>
    public virtual void Iniciar(DadosDeJogo dados)
    {
        _dados = dados;
    }

    /// <summary>valor de uma mudança</summary>
    /// <param name="mudanca">número da mudança</param>
    public ValorMudanca ValorDe(int mudanca) => _valores.GetValueOrDefault(mudanca, ValorMudanca.PorDecidir);

    /// <summary>indica se a Inês já entrou na divisão do passado da mudança</summary>
    /// <param name="mudanca">número da mudança</param>
    public bool TemVisita(int mudanca) => _visitas.Contains(mudanca);

    /// <summary>indica se a Inês já examinou o objeto que se muda</summary>
    /// <param name="mudanca">número da mudança</param>
    public bool TemExame(int mudanca) => _exames.Contains(mudanca);

    /// <summary>indica se o marco já foi atingido</summary>
    /// <param name="marco">marco a consultar</param>
    public bool TemMarco(Marco marco) => _marcos.Contains(marco);

    /// <summary>guarda a época nova e avisa, só a viagem no tempo o chama</summary>
    /// <param name="epoca">época pedida</param>
    /// <returns><c>false</c> se a época não existe ou é a atual</returns>
    public bool DefinirEpoca(Epoca epoca)
    {
        if (!Enum.IsDefined(epoca) || epoca == Epoca)
        {
            return false;
        }

        Epoca = epoca;
        EmitSignal(SignalName.EpocaMudou, (int)epoca);
        return true;
    }

    /// <summary>repõe o estado inicial e dá um só aviso de reinício</summary>
    public virtual void NovaPartida()
    {
        // os valores são repostos sem os avisos de cada um
        Epoca = Epoca.Presente;
        _valores.Clear();
        _visitas.Clear();
        _exames.Clear();
        _marcos.Clear();

        EmitSignal(SignalName.PartidaNova);
    }
}
