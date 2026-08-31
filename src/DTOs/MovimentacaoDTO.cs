using System.ComponentModel.DataAnnotations;
using SistemaEstoque.Models;

namespace SistemaEstoque.DTOs
{
    public class MovimentacaoDTO
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public string? ProdutoNome { get; set; }
        public TipoMovimentacao Tipo { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public string? Observacao { get; set; }
        public DateTime DataMovimentacao { get; set; }
        public string? UsuarioNome { get; set; }
    }

    // BUG CORRIGIDO: sem [Range(1, ...)] em Quantidade, era possível enviar
    // quantidade zero ou negativa. Uma "Entrada" com quantidade negativa
    // diminuía o estoque, e uma "Saída" negativa aumentava - burlando a
    // validação de estoque insuficiente feita no EstoqueService.
    public class CreateMovimentacaoDTO
    {
        [Required(ErrorMessage = "O produto é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Informe um produto válido.")]
        public int ProdutoId { get; set; }

        [Required(ErrorMessage = "O tipo de movimentação é obrigatório.")]
        public TipoMovimentacao Tipo { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
        public int Quantidade { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O valor unitário não pode ser negativo.")]
        public decimal ValorUnitario { get; set; }

        [StringLength(500)]
        public string? Observacao { get; set; }

        [StringLength(100)]
        public string? UsuarioNome { get; set; }
    }
}
