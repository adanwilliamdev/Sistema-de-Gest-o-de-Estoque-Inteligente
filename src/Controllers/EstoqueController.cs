using Microsoft.AspNetCore.Mvc;
using SistemaEstoque.DTOs;
using SistemaEstoque.Services;

namespace SistemaEstoque.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstoqueController : ControllerBase
    {
        private readonly EstoqueService _estoqueService;
        private readonly ILogger<EstoqueController> _logger;

        public EstoqueController(EstoqueService estoqueService, ILogger<EstoqueController> logger)
        {
            _estoqueService = estoqueService;
            _logger = logger;
        }

        [HttpPost("movimentacao")]
        public async Task<IActionResult> RegistrarMovimentacao([FromBody] CreateMovimentacaoDTO createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var movimentacao = await _estoqueService.RegistrarMovimentacaoAsync(createDto);
                return Ok(movimentacao);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao registrar movimentação");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpGet("movimentacoes/produto/{produtoId}")]
        public async Task<IActionResult> GetMovimentacoesByProduto(int produtoId)
        {
            try
            {
                var movimentacoes = await _estoqueService.GetMovimentacoesByProdutoAsync(produtoId);
                return Ok(movimentacoes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao buscar movimentações do produto {produtoId}");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpGet("movimentacoes/periodo")]
        public async Task<IActionResult> GetMovimentacoesByPeriodo([FromQuery] DateTime inicio, [FromQuery] DateTime fim)
        {
            try
            {
                if (inicio > fim)
                    return BadRequest("Data de início deve ser anterior à data de fim");

                var movimentacoes = await _estoqueService.GetMovimentacoesByPeriodoAsync(inicio, fim);
                return Ok(movimentacoes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar movimentações por período");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpGet("resumo")]
        public async Task<IActionResult> GetResumoEstoque()
        {
            try
            {
                var resumo = await _estoqueService.GetResumoEstoqueAsync();
                return Ok(resumo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar resumo do estoque");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }
    }
}
