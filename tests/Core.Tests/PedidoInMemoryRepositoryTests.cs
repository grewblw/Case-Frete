using Xunit;
using Core;
using System;
using System.Linq;

public class PedidoInMemoryRepositoryTests
{
    private readonly IPedidoRepository _repository = new PedidoInMemoryRepository();

    [Fact]
    public void Adicionar_NovoPedido_DeveAtribuirIdEAdicionarALista()
    {
        var repository = new PedidoInMemoryRepository();
        var pedido = new Pedido { Peso = 5, Distancia = 50, Modalidade = ModalidadeFrete.Normal };

        
        _repository.Adicionar(pedido);

        
        Assert.NotEqual(Guid.Empty, pedido.Id);
        Assert.Single(_repository.ObterTodos()); 
    }

    [Fact]
    public void ObterPorId_PedidoExistente_DeveRetornarPedidoCorreto()
    {
        var repository = new PedidoInMemoryRepository();
        var pedidoOriginal = new Pedido { Peso = 10, Distancia = 100, Modalidade = ModalidadeFrete.Expressa };
        _repository.Adicionar(pedidoOriginal);

       
        var pedidoEncontrado = _repository.ObterPorId(pedidoOriginal.Id);

       
        Assert.NotNull(pedidoEncontrado);
        Assert.Equal(pedidoOriginal.Distancia, pedidoEncontrado.Distancia);
    }

    [Fact]
    public void Remover_PedidoExistente_DeveRemoverDaLista()
    {
        var repository = new PedidoInMemoryRepository();
        var pedido = new Pedido { Peso = 1, Distancia = 1, Modalidade = ModalidadeFrete.Normal };
        _repository.Adicionar(pedido);
        Assert.Single(_repository.ObterTodos());

        
        _repository.Remover(pedido.Id);

      
        Assert.Empty(_repository.ObterTodos());
        Assert.Null(_repository.ObterPorId(pedido.Id));
    }
}