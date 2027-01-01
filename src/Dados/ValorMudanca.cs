namespace Heirloom;

/// <summary>valor de uma mudança, com os mesmos números das opções na base de dados</summary>
public enum ValorMudanca
{
    /// <summary>ainda sem decisão, não existe na base de dados</summary>
    PorDecidir = 0,

    /// <summary>a Inês mudou o passado, opção 1</summary>
    Mudou = 1,

    /// <summary>a Inês manteve o passado, opção 2</summary>
    Manteve = 2,
}
