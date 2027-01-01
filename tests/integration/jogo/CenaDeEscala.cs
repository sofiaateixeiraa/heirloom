using System;
using Godot;

namespace Heirloom.Tests.Integration.Jogo;

/// <summary>cena para confirmar à mão a escala, a faixa de 8 px e a ordenação por Y</summary>
public partial class CenaDeEscala : Node
{
    private const int LadoDaImagem = 64;

    // tempo para a janela mudar de tamanho e ser desenhada antes da captura
    private const double EsperaEmSegundos = 1.0;

    /// <summary>cria a imagem de teste e, se for pedida, faz a captura</summary>
    public override async void _Ready()
    {
        GetNode<Sprite2D>("Jogo/Casa/DivisaoAberta/DivisaoDeTeste/ImagemDeTeste").Texture = CriarXadrez();

        string[] argumentos = OS.GetCmdlineUserArgs();
        int indice = Array.IndexOf(argumentos, "--captura");
        if (indice < 0)
        {
            return;
        }

        if (indice + 1 >= argumentos.Length)
        {
            GD.PushError("Falta o caminho do PNG depois de --captura.");
            GetTree().Quit(1);
            return;
        }

        if (Array.IndexOf(argumentos, "--ecra-inteiro") >= 0)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
        }

        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.AlwaysOnTop, true);
        DisplayServer.WindowMoveToForeground();

        await ToSignal(GetTree().CreateTimer(EsperaEmSegundos), SceneTreeTimer.SignalName.Timeout);
        GetTree().Quit(Gravar(argumentos[indice + 1]) ? 0 : 1);
    }

    private static ImageTexture CriarXadrez()
    {
        Image imagem = Image.CreateEmpty(LadoDaImagem, LadoDaImagem, false, Image.Format.Rgb8);
        for (int y = 0; y < LadoDaImagem; y++)
        {
            for (int x = 0; x < LadoDaImagem; x++)
            {
                imagem.SetPixel(x, y, (x + y) % 2 == 0 ? Colors.Black : Colors.White);
            }
        }

        return ImageTexture.CreateFromImage(imagem);
    }

    private static bool Gravar(string caminho)
    {
        var janela = new Rect2I(DisplayServer.WindowGetPosition(), DisplayServer.WindowGetSize());
        Image captura = DisplayServer.ScreenGetImageRect(janela);
        if (captura is null)
        {
            GD.PushError($"Não foi possível capturar a zona {janela} do ecrã.");
            return false;
        }

        Error erro = captura.SavePng(caminho);
        if (erro != Error.Ok)
        {
            GD.PushError($"Não foi possível gravar {caminho}: {erro}.");
            return false;
        }

        GD.Print($"Captura de {captura.GetWidth()}x{captura.GetHeight()} gravada em {caminho}.");
        return true;
    }
}
