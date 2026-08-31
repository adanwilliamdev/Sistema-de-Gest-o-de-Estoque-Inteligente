using Microsoft.AspNetCore.Mvc;
using SistemaEstoque.DTOs;
using SistemaEstoque.Services;

namespace SistemaEstoque.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly ProdutoService _produtoService;
        private readonly ILogger<ProdutoController> _logger;

        public ProdutoController(ProdutoService produtoService, ILogger<ProdutoController> logger)
        {
            _produtoService = produtoService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var produtos = await _produtoService.GetAllAsync();
                return Ok(produtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar produtos");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var produto = await _produtoService.GetByIdAsync(id);
                if (produto == null)
                    return NotFound($"Produto com ID {id} não encontrado");

                return Ok(produto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao buscar produto {id}");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpGet("estoque-baixo")]
        public async Task<IActionResult> GetEstoqueBaixo()
        {
            try
            {
                var produtos = await _produtoService.GetEstoqueBaixoAsync();
                return Ok(produtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar produtos com estoque baixo");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpGet("em-falta")]
        public async Task<IActionResult> GetEmFalta()
        {
            try
            {
                var produtos = await _produtoService.GetEmFaltaAsync();
                return Ok(produtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar produtos em falta");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProdutoDTO createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var produto = await _produtoService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar produto");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProdutoDTO updateDto)
        {
            try
            {
                var produto = await _produtoService.UpdateAsync(id, updateDto);
                if (produto == null)
                    return NotFound($"Produto com ID {id} não encontrado");

                return Ok(produto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao atualizar produto {id}");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _produtoService.DeleteAsync(id);
                if (!result)
                    return NotFound($"Produto com ID {id} não encontrado");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao excluir produto {id}");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }
    }
}
