using System.ComponentModel; 

namespace Core
{
	public static class CalculadoraFreteFactory
	{
		public static ICalculadoraFrete Criar(ModalidadeFrete modalidade)
		{
			switch (modalidade)
			{
				case ModalidadeFrete.Normal:
					return new CalculadoraFreteNormal();

				case ModalidadeFrete.Expressa:
					return new CalculadoraFreteExpresso();

				case ModalidadeFrete.Agendada:
					return new CalculadoraFreteAgendado();

				default:
					throw new InvalidEnumArgumentException(nameof(modalidade), (int)modalidade, typeof(ModalidadeFrete));
			}
		}
	}
}