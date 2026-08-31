using Microsoft.AspNetCore.Mvc;
using SistemaEstoque.Services;

namespace SistemaEstoque.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RelatorioController : ControllerBase
    {
        private readonly RelatorioService _relatorioService;
        private readonly ILogger<RelatorioController> _logger;

        public RelatorioController(RelatorioService relatorioService, ILogger<RelatorioController> logger)
        {
            _relatorioService = relatorioService;
            _logger = logger;
        }

        [HttpGet("estoque")]
        public async Task<IActionResult> GetRelatorioEstoque()
        {
            try
            {
                var relatorio = await _relatorioService.GetRelatorioEstoqueAsync();
                return Ok(relatorio);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao gerar relatório de estoque");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpGet("movimentacao")]
        public async Task<IActionResult> GetRelatorioMovimentacao([FromQuery] DateTime inicio, [FromQuery] DateTime fim)
        {
            try
            {
                if (inicio > fim)
                    return BadRequest("Data de início deve ser anterior à data de fim");

                var relatorio = await _relatorioService.GetRelatorioMovimentacaoAsync(inicio, fim);
                return Ok(relatorio);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao gerar relatório de movimentação");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }
    }
}
