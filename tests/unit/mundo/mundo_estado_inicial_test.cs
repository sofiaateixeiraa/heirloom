using System;
using GdUnit4;
using static GdUnit4.Assertions;

namespace Heirloom.Tests.Unit.Mundo;

/// <summary>testes do estado inicial, da época e da partida nova</summary>
[TestSuite]
public class MundoEstadoInicialTest
{
    [TestCase]
    [RequireGodotRuntime]
    public void NovaPartida_LerOEstado_DevolveOEstadoInicial()
    {
        // preparar
        EstadoDoMundo estado = AutoFree(new EstadoDoMundo());
        estado.Iniciar(AutoFree(new DadosDeJogo()));

        // executar
        estado.NovaPartida();

        // verificar
        AssertThat(estado.Epoca).IsEqual(Epoca.Presente);

        for (int mudanca = 1; mudanca <= 4; mudanca++)
        {
            AssertThat(estado.ValorDe(mudanca)).IsEqual(ValorMudanca.PorDecidir);
            AssertBool(estado.TemVisita(mudanca)).IsFalse();
            AssertBool(estado.TemExame(mudanca)).IsFalse();
        }

        foreach (Marco marco in Enum.GetValues<Marco>())
        {
            AssertBool(estado.TemMarco(marco)).IsFalse();
        }
    }

    [TestCase]
    [RequireGodotRuntime]
    public void DefinirEpoca_1962NoPresente_GuardaEEmiteUmAviso()
    {
        // preparar
        EstadoDoMundo estado = AutoFree(new EstadoDoMundo());
        int avisos = 0;
        Epoca avisada = Epoca.Presente;
        Epoca lidaNoAviso = Epoca.Presente;
        estado.EpocaMudou += epoca =>
        {
            avisos++;
            avisada = epoca;
            lidaNoAviso = estado.Epoca;
        };

        // executar
        bool aceite = estado.DefinirEpoca(Epoca.Ano1962);

        // verificar
        AssertBool(aceite).IsTrue();
        AssertThat(estado.Epoca).IsEqual(Epoca.Ano1962);
        AssertInt(avisos).IsEqual(1);
        AssertThat(avisada).IsEqual(Epoca.Ano1962);
        AssertThat(lidaNoAviso).IsEqual(Epoca.Ano1962);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void DefinirEpoca_1994EDepoisPresente_AceitaAsDuas()
    {
        // preparar
        EstadoDoMundo estado = AutoFree(new EstadoDoMundo());

        // executar
        bool aceite1994 = estado.DefinirEpoca(Epoca.Ano1994);
        Epoca depoisDe1994 = estado.Epoca;
        bool aceitePresente = estado.DefinirEpoca(Epoca.Presente);

        // verificar
        AssertBool(aceite1994).IsTrue();
        AssertThat(depoisDe1994).IsEqual(Epoca.Ano1994);
        AssertBool(aceitePresente).IsTrue();
        AssertThat(estado.Epoca).IsEqual(Epoca.Presente);
    }

    [TestCase(-1)]
    [TestCase(3)]
    [RequireGodotRuntime]
    public void DefinirEpoca_ValorQueNaoExiste_RecusaSemAviso(int valor)
    {
        // preparar
        EstadoDoMundo estado = AutoFree(new EstadoDoMundo());
        int avisos = 0;
        estado.EpocaMudou += _ => avisos++;

        // executar
        bool aceite = estado.DefinirEpoca((Epoca)valor);

        // verificar
        AssertBool(aceite).IsFalse();
        AssertThat(estado.Epoca).IsEqual(Epoca.Presente);
        AssertInt(avisos).IsEqual(0);
    }

    [TestCase(Epoca.Presente)]
    [TestCase(Epoca.Ano1962)]
    [RequireGodotRuntime]
    public void DefinirEpoca_EpocaAtual_RecusaSemAviso(Epoca atual)
    {
        // preparar
        EstadoDoMundo estado = AutoFree(new EstadoDoMundo());
        estado.DefinirEpoca(atual);
        int avisos = 0;
        estado.EpocaMudou += _ => avisos++;

        // executar
        bool aceite = estado.DefinirEpoca(atual);

        // verificar
        AssertBool(aceite).IsFalse();
        AssertThat(estado.Epoca).IsEqual(atual);
        AssertInt(avisos).IsEqual(0);
    }

    [TestCase]
    [RequireGodotRuntime]
    public void NovaPartida_EpocaEm1962_VoltaAoPresenteEEmiteSoPartidaNova()
    {
        // preparar
        EstadoDoMundo estado = AutoFree(new EstadoDoMundo());
        estado.DefinirEpoca(Epoca.Ano1962);
        int partidasNovas = 0;
        int epocasMudadas = 0;
        Epoca lidaNoAviso = Epoca.Ano1962;
        estado.PartidaNova += () =>
        {
            partidasNovas++;
            lidaNoAviso = estado.Epoca;
        };
        estado.EpocaMudou += _ => epocasMudadas++;

        // executar
        estado.NovaPartida();

        // verificar
        AssertThat(estado.Epoca).IsEqual(Epoca.Presente);
        AssertInt(partidasNovas).IsEqual(1);
        AssertThat(lidaNoAviso).IsEqual(Epoca.Presente);
        AssertInt(epocasMudadas).IsEqual(0);
    }
}
