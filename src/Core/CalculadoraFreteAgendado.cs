namespace Core
{
    public class CalculadoraFreteAgendado : ICalculadoraFrete
    {
        public double Calcular(double peso, double distancia)
        {
            double taxaFixa = 5.0;
            double valorPorKg = 0.5;
            double valorPorKm = 0.1;

            double valorBase = taxaFixa + (peso * valorPorKg) + (distancia * valorPorKm);

            if (distancia > 200)
            {
                return valorBase * 0.90;
            }

            return valorBase;
        }
    }
}