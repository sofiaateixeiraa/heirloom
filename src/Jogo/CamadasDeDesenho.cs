namespace Heirloom;

/// <summary>números das camadas de desenho do ADR-0004, o maior fica por cima</summary>
public static partial class CamadasDeDesenho
{
    /// <summary>casa com a divisão e a Inês, não usa <c>CanvasLayer</c></summary>
    public const int Casa = 0;

    /// <summary>flash e, por cima dele, o ícone da época e o ano</summary>
    public const int Feedback = 1;

    /// <summary>folhas da introdução</summary>
    public const int Introducao = 2;

    /// <summary>etiqueta da frase</summary>
    public const int Etiqueta = 3;

    /// <summary>inventário</summary>
    public const int Inventario = 4;

    /// <summary>menu de pausa</summary>
    public const int Pausa = 5;

    /// <summary>janela de confirmação</summary>
    public const int Confirmacao = 6;

    /// <summary>cobertura na cor do papel da viagem no tempo</summary>
    public const int CoberturaDaViagem = 7;

    /// <summary>mensagem de erro dos dados, por cima de tudo</summary>
    public const int MensagemDeErro = 8;
}
