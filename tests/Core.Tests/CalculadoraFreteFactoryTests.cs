using Xunit;
using Core;
using System.ComponentModel;

public class CalculadoraFreteFactoryTests
{
    [Fact]
    public void Criar_QuandoModalidadeNormal_DeveRetornarInstanciaDeCalculadoraFreteNormal()
    {
        var calculadora = CalculadoraFreteFactory.Criar(ModalidadeFrete.Normal);

        Assert.IsType<CalculadoraFreteNormal>(calculadora);
    }

    [Fact]
    public void Criar_QuandoModalidadeExpressa_DeveRetornarInstanciaDeCalculadoraFreteExpressa()
    {
        var calculadora = CalculadoraFreteFactory.Criar(ModalidadeFrete.Expressa);

        Assert.IsType<CalculadoraFreteExpresso>(calculadora);
    }

    [Fact]
    public void Criar_QuandoModalidadeAgendada_DeveRetornarInstanciaDeCalculadoraFreteAgendada()
    {
        var calculadora = CalculadoraFreteFactory.Criar(ModalidadeFrete.Agendada);

        Assert.IsType<CalculadoraFreteAgendado>(calculadora);
    }

    [Fact]
    public void Criar_QuandoModalidadeInvalida_DeveLancarInvalidEnumArgumentException()
    {
        var modalidadeInvalida = (ModalidadeFrete)99;

        Assert.Throws<InvalidEnumArgumentException>(() => CalculadoraFreteFactory.Criar(modalidadeInvalida));
    }
}