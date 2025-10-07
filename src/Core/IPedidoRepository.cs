using System;
using System.Collections.Generic;

namespace Core
{
    public interface IPedidoRepository
    {
        void Adicionar(Pedido pedido);

        Pedido ObterPorId(Guid id);

        IEnumerable<Pedido> ObterTodos();

        void Remover(Guid id);

        void Atualizar(Pedido pedido);
    }
}