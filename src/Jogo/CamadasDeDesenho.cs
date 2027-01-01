namespace Heirloom;

/// <summary>
/// Números das camadas de desenho, pela tabela "Ordem de desenho" do ADR-0004.
/// Um número maior desenha-se por cima. São os únicos números de camada do jogo:
/// cada <c>CanvasLayer</c> é criado pelo sistema que é dono dele. São só
/// constantes, que podem ser lidas de qualquer thread.
/// </summary>
/// <example>
/// <code>
/// var camada = new CanvasLayer { Layer = CamadasDeDesenho.Inventario };
/// </code>
/// </example>
public static partial class CamadasDeDesenho
{
    /// <summary>Casa, com a divisão e a Inês ordenadas por Y. Não usa <c>CanvasLayer</c>.</summary>
    public const int Casa = 0;

    /// <summary>Flash e, por cima dele, o ícone da época e o ano.</summary>
    public const int Feedback = 1;

    /// <summary>Folhas da introdução.</summary>
    public const int Introducao = 2;

    /// <summary>Etiqueta da frase.</summary>
    public const int Etiqueta = 3;

    /// <summary>Inventário.</summary>
    public const int Inventario = 4;

    /// <summary>Menu de pausa.</summary>
    public const int Pausa = 5;

    /// <summary>Janela de confirmação.</summary>
    public const int Confirmacao = 6;

    /// <summary>Cobertura na cor do papel da viagem no tempo.</summary>
    public const int CoberturaDaViagem = 7;

    /// <summary>Mensagem de erro dos dados, por cima de tudo.</summary>
    public const int MensagemDeErro = 8;
}
