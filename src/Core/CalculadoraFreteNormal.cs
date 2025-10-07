namespace Core
{
	public class CalculadoraFreteNormal : ICalculadoraFrete
	{
		private const double TaxaFixa = 5.0;
		private const double ValorPorKg = 0.5;
		private const double ValorPorKm = 0.1;

		public double Calcular(double peso, double distancia)
		{
			return TaxaFixa + (peso * ValorPorKg) + (distancia * ValorPorKm);
		}
	}
}

