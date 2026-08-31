using System.ComponentModel.DataAnnotations;

namespace SistemaEstoque.DTOs
{
    public class ProdutoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string CodigoBarras { get; set; } = string.Empty;
        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public int QuantidadeEstoque { get; set; }
        public int EstoqueMinimo { get; set; }
        public int FornecedorId { get; set; }
        public string? FornecedorNome { get; set; }
        public bool EstoqueBaixo { get; set; }
    }

    // BUG CORRIGIDO: nenhum destes campos tinha atributos de validação, então
    // o "if (!ModelState.IsValid)" dos controllers nunca rejeitava nada -
    // era possível cadastrar produto com nome vazio, preço negativo etc.
    public class CreateProdutoDTO
    {
        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descricao { get; set; }

        [Required(ErrorMessage = "O código de barras é obrigatório.")]
        [StringLength(50)]
        public string CodigoBarras { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "O preço de custo não pode ser negativo.")]
        public decimal PrecoCusto { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O preço de venda não pode ser negativo.")]
        public decimal PrecoVenda { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "A quantidade em estoque não pode ser negativa.")]
        public int QuantidadeEstoque { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "O estoque mínimo não pode ser negativo.")]
        public int EstoqueMinimo { get; set; }

        [Required(ErrorMessage = "O fornecedor é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Informe um fornecedor válido.")]
        public int FornecedorId { get; set; }
    }

    public class UpdateProdutoDTO
    {
        [StringLength(100)]
        public string? Nome { get; set; }

        [StringLength(500)]
        public string? Descricao { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O preço de custo não pode ser negativo.")]
        public decimal? PrecoCusto { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O preço de venda não pode ser negativo.")]
        public decimal? PrecoVenda { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "O estoque mínimo não pode ser negativo.")]
        public int? EstoqueMinimo { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Informe um fornecedor válido.")]
        public int? FornecedorId { get; set; }
    }
}
