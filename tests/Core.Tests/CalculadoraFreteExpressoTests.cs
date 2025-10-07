using Xunit;
using Core;

public class CalculadoraFreteExpressoTests
{
    [Fact]
    public void Calcular_ComPeso10kgEDistancia100km_DeveRetornarValorCorreto()
    {
        var calculadora = new CalculadoraFreteExpresso();
        double peso = 10; 
        double distancia = 100; 

        double valorEsperado = 43.0;

        double valorCalculado = calculadora.Calcular(peso, distancia);

        Assert.Equal(valorEsperado, valorCalculado);
    }
}