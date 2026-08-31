using Microsoft.AspNetCore.Mvc;
using SistemaEstoque.DTOs;
using SistemaEstoque.Services;

namespace SistemaEstoque.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FornecedorController : ControllerBase
    {
        private readonly FornecedorService _fornecedorService;
        private readonly ILogger<FornecedorController> _logger;

        public FornecedorController(FornecedorService fornecedorService, ILogger<FornecedorController> logger)
        {
            _fornecedorService = fornecedorService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var fornecedores = await _fornecedorService.GetAllAsync();
                return Ok(fornecedores);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar fornecedores");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var fornecedor = await _fornecedorService.GetByIdAsync(id);
                if (fornecedor == null)
                    return NotFound($"Fornecedor com ID {id} não encontrado");

                return Ok(fornecedor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao buscar fornecedor {id}");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFornecedorDTO createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var fornecedor = await _fornecedorService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = fornecedor.Id }, fornecedor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar fornecedor");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateFornecedorDTO updateDto)
        {
            try
            {
                var fornecedor = await _fornecedorService.UpdateAsync(id, updateDto);
                if (fornecedor == null)
                    return NotFound($"Fornecedor com ID {id} não encontrado");

                return Ok(fornecedor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao atualizar fornecedor {id}");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _fornecedorService.DeleteAsync(id);
                if (!result)
                    return NotFound($"Fornecedor com ID {id} não encontrado");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao excluir fornecedor {id}");
                return StatusCode(500, "Erro interno ao processar a requisição");
            }
        }
    }
}
