using Microsoft.AspNetCore.Mvc;
using Core;
using System.Net;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    public class PedidosController : ControllerBase
    {
        private readonly GestorDePedidos _gestor;

        // Injeção de Dependência do GestorDePedidos (que por sua vez depende do Repositório)
        public PedidosController(GestorDePedidos gestor)
        {
            _gestor = gestor;
        }

        /// <summary>
        /// Cria um novo pedido e calcula o valor do frete com base na modalidade e peso/distância.
        /// </summary>
        /// <param name="pedido">Os dados do pedido a ser criado.</param>
        /// <returns>O pedido recém-criado, incluindo o ID e o ValorFrete calculado.</returns>
        /// <response code="201">Retorna o novo item criado.</response>
        /// <response code="400">Caso tenha erro nos dados enviados.</response>
        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public IActionResult Post(Pedido pedido)
        {
            try
            {
                var novoPedido = _gestor.CriarPedido(pedido);
                return CreatedAtAction(nameof(GetById), new { id = novoPedido.Id }, novoPedido);
            }
            catch (System.ComponentModel.InvalidEnumArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Valida todos os fretes criados até o momento.
        /// </summary>
        /// <param name="pedido">Todos os pedidos devem retornar</param>
        /// <response code="201">Retorna todos os pedidos criados</response>
        /// <response code="400">Houve problema com a requisição</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Pedido>), (int)HttpStatusCode.OK)]
        public IActionResult GetAll()
        {
            return Ok(_gestor.ObterTodosPedidos());
        }

        /// <summary>
        /// Valida um pedido de frete criados até o momento com base no ID do mesmo.
        /// </summary>
        /// <param name="pedido">ID do pedido a ser retornado.</param>
        /// <response code="201">Retorna o pedido desejado</response>
        /// <response code="400">Houve problema com a requisição</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(Pedido), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public IActionResult GetById(Guid id)
        {
            var pedido = _gestor.ObterPedido(id);
            if (pedido == null)
            {
                return NotFound();
            }
            return Ok(pedido);
        }

        /// <summary>
        /// Atualiza o valor do frete com base no peso/distância.
        /// </summary>
        /// <param name="pedido">Id do frete que deve ser atualizado.</param>
        /// <returns>O pedido recém-criado, incluindo o ID e o ValorFrete calculado.</returns>
        /// <response code="201">Atualiza o valor do frete</response>
        /// <response code="400">Se a modalidade ou os valores de entrada forem inválidos.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public IActionResult Put(Guid id, Pedido pedido)
        {
            if (id != pedido.Id) return BadRequest("O ID do corpo deve coincidir com o ID da URL.");

            if (_gestor.ObterPedido(id) == null)
            {
                return NotFound();
            }

            var pedidoAtualizado = _gestor.AtualizarPedido(pedido);
            return Ok(pedidoAtualizado);
        }

        /// <summary>
        /// Deleta um pedido de frete criado com base no Id do mesmo
        /// </summary>
        /// <param name="pedido">Os dados do pedido a ser deletado.</param>
        /// <returns>O pedido recém-excluido, incluindo o ID e o ValorFrete calculado.</returns>
        /// <response code="201">Deleta o frete desejado</response>
        /// <response code="400">Houve problema com a requisição</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        public IActionResult Delete(Guid id)
        {
            _gestor.RemoverPedido(id);
            return NoContent();
        }
    }
}