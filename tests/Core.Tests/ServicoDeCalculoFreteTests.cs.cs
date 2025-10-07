using Xunit;
using Core;

public class ServicoDeCalculoFreteTests
{
    [Fact]
    public void ExecutarCalculo_ComCalculadoraNormal_DeveUsarARegraNormal()
    {
        ICalculadoraFrete calculadoraNormal = new CalculadoraFreteNormal();

        var servico = new ServicoDeCalculoFrete(calculadoraNormal);
        double peso = 10;
        double distancia = 100;

        double valorEsperado = 20.0;

        double resultado = servico.ExecutarCalculo(peso, distancia);

        Assert.Equal(valorEsperado, resultado);
    }

    [Fact]
    public void ExecutarCalculo_ComCalculadoraExpresso_DeveUsarARegraExpresso()
    {
        ICalculadoraFrete calculadoraExpresso = new CalculadoraFreteExpresso();
        var servico = new ServicoDeCalculoFrete(calculadoraExpresso);

        double peso = 10;
        double distancia = 100;

        double valorEsperado = 43.0;

        double resultado = servico.ExecutarCalculo(peso, distancia);

        Assert.Equal(valorEsperado, resultado);
    }

    [Fact]
    public void ExecutarCalculo_ComCalculadoraAgendadoSemDesconto_DeveUsarARegraCorreta()
    {
        ICalculadoraFrete calculadoraAgendado = new CalculadoraFreteAgendado();
        var servico = new ServicoDeCalculoFrete(calculadoraAgendado);

        double peso = 10;
        double distancia = 100; 

        double valorEsperado = 20.0;

        double resultado = servico.ExecutarCalculo(peso, distancia);

        Assert.Equal(valorEsperado, resultado);
    }

    [Fact]
    public void ExecutarCalculo_ComCalculadoraAgendadoComDesconto_DeveUsarARegraCorreta()
    {
        ICalculadoraFrete calculadoraAgendado = new CalculadoraFreteAgendado();
        var servico = new ServicoDeCalculoFrete(calculadoraAgendado);

        double peso = 20;
        double distancia = 300; 

        double valorEsperado = 40.5;

        double resultado = servico.ExecutarCalculo(peso, distancia);

        Assert.Equal(valorEsperado, resultado);
    }
}