using Xunit;
using Core;

public class CalculadoraFreteAgendadoTests
{
    [Fact]
    public void Calcular_ParaDistanciaCurta_NaoDeveAplicarDesconto()
    {
        var calculadora = new CalculadoraFreteAgendado();
        double peso = 10;
        double distancia = 100;

        double valorEsperado = 20.0;

        double valorCalculado = calculadora.Calcular(peso, distancia);

        Assert.Equal(valorEsperado, valorCalculado);
    }


    [Fact]
    public void Calcular_ParaDistanciaLonga_DeveAplicarDescontoDe10Porcento()
    {
        var calculadora = new CalculadoraFreteAgendado();
        double peso = 20;
        double distancia = 300;

        double valorEsperado = 40.5;

        double valorCalculado = calculadora.Calcular(peso, distancia);

        Assert.Equal(valorEsperado, valorCalculado);
    }
}