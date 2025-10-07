namespace Core
{
    public class CalculadoraFreteExpresso : ICalculadoraFrete
    {
        public double Calcular(double peso, double distancia)
        {
            return 10.0 + (peso * 0.8) + (distancia * 0.25);
        }
    }
}