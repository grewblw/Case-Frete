namespace Core
{
    public class ServicoDeCalculoFrete
    {
        private readonly ICalculadoraFrete _calculadora;

        public ServicoDeCalculoFrete(ICalculadoraFrete calculadora)
        {
            _calculadora = calculadora;
        }

        public double ExecutarCalculo(double peso, double distancia)
        {
            return _calculadora.Calcular(peso, distancia);
        }
    }
}   