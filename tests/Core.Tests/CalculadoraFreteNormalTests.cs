using Xunit;
using Core; 

public class CalculadoraFreteNormalTests
{
	[Fact] 
	public void Calcular_ComPeso10kgEDistancia100km_DeveRetornarValorCorreto()
	{
		var calculadora = new CalculadoraFreteNormal();
		double peso = 10; 
		double distancia = 100; 
		double valorEsperado = 5.0 + (10 * 0.5) + (100 * 0.1); 

		double valorCalculado = calculadora.Calcular(peso, distancia);

		Assert.Equal(valorEsperado, valorCalculado);
	}
}