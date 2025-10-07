using System;
using System.ComponentModel.DataAnnotations;

namespace Core
{
    public class Pedido
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O ClientId é obrigatório.")]
        public Guid ClientId { get; set; }

        [Required(ErrorMessage = "O Peso é obrigatório.")]
        [Range(0.1, 9999.99, ErrorMessage = "O Peso deve ser maior que zero.")]
        public double Peso { get; set; }

        [Required(ErrorMessage = "A Distância é obrigatória.")]
        [Range(1, 99999.99, ErrorMessage = "A Distância deve ser maior que zero.")]
        public double Distancia { get; set; }

        [Required(ErrorMessage = "A Modalidade de Frete é obrigatória.")]
        public ModalidadeFrete Modalidade { get; set; }

        public double ValorFrete { get; set; }
    }
}