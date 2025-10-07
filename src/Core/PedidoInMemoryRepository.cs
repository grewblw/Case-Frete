using System;
using System.Collections.Generic;
using System.Linq;

namespace Core
{
    public class PedidoInMemoryRepository : IPedidoRepository
    {
        private readonly List<Pedido> _pedidos = new List<Pedido>();

        public void Adicionar(Pedido pedido)
        {
            if (pedido.Id == Guid.Empty)
            {
                pedido.Id = Guid.NewGuid();
            }
            _pedidos.Add(pedido);
        }

        public Pedido ObterPorId(Guid id)
        {
            return _pedidos.FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Pedido> ObterTodos()
        {
            return _pedidos.ToList();
        }

        public void Remover(Guid id)
        {
            var pedido = ObterPorId(id);
            if (pedido != null)
            {
                _pedidos.Remove(pedido);
            }
        }

        public void Atualizar(Pedido pedido)
        {
            var existente = _pedidos.FirstOrDefault(p => p.Id == pedido.Id);
            if (existente != null)
            {
                var index = _pedidos.IndexOf(existente);
                _pedidos[index] = pedido;
            }
        }
    }
}