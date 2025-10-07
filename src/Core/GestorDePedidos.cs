using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace Core
{
    public class GestorDePedidos
    {
        private readonly IPedidoRepository _repository;
        private readonly ILogger<GestorDePedidos> _logger;

        public GestorDePedidos(IPedidoRepository repository, ILogger<GestorDePedidos> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public Pedido CriarPedido(Pedido pedido)
        {
            try
            {
                ICalculadoraFrete calculadora = CalculadoraFreteFactory.Criar(pedido.Modalidade);
                var servico = new ServicoDeCalculoFrete(calculadora);

                pedido.ValorFrete = servico.ExecutarCalculo(pedido.Peso, pedido.Distancia);

                _repository.Adicionar(pedido);

                _logger.LogInformation(
                    "Pedido {PedidoId} criado com sucesso. Cliente: {ClientId}, Modalidade: {Modalidade}, Valor Frete: R$ {ValorFrete:F2}",
                    pedido.Id, pedido.ClientId, pedido.Modalidade, pedido.ValorFrete);

                return pedido;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex, "Falha ao criar o pedido. Peso: {Peso}, Distância: {Distancia}. Erro: {Mensagem}",
                    pedido.Peso, pedido.Distancia, ex.Message);

                throw;
            }
        }

        public Pedido ObterPedido(Guid id)
        {
            var pedido = _repository.ObterPorId(id);

            if (pedido != null)
            {
                _logger.LogInformation("Pedido {PedidoId} obtido com sucesso.", id);
            }
            else
            {
                _logger.LogWarning("Tentativa de obter pedido com ID {PedidoId} que não foi encontrado.", id);
            }

            return pedido;
        }

        public IEnumerable<Pedido> ObterTodosPedidos()
        {
            var pedidos = _repository.ObterTodos();

            _logger.LogInformation("Listagem de {Count} pedidos realizada.", pedidos.Count());

            return pedidos;
        }

        public Pedido AtualizarPedido(Pedido pedido)
        {
            var existente = _repository.ObterPorId(pedido.Id);
            if (existente == null)
                throw new InvalidOperationException($"Pedido {pedido.Id} não encontrado.");

            if (pedido.Peso != existente.Peso ||
                pedido.Distancia != existente.Distancia ||
                pedido.Modalidade != existente.Modalidade)
            {
                ICalculadoraFrete calculadora = CalculadoraFreteFactory.Criar(pedido.Modalidade);
                var servico = new ServicoDeCalculoFrete(calculadora);
                pedido.ValorFrete = servico.ExecutarCalculo(pedido.Peso, pedido.Distancia);
            }
            else
            {
                pedido.ValorFrete = existente.ValorFrete;
            }

            _repository.Atualizar(pedido);
            _logger.LogInformation("Pedido {PedidoId} atualizado com sucesso.", pedido.Id);
            return pedido;
        }

        public void RemoverPedido(Guid id)
        {
            _repository.Remover(id);

            _logger.LogInformation("Pedido {PedidoId} removido com sucesso.", id);
        }
    }
}