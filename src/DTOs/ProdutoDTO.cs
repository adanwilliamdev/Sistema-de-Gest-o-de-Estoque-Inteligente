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

    public class CreateProdutoDTO
    {
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string CodigoBarras { get; set; } = string.Empty;
        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public int QuantidadeEstoque { get; set; }
        public int EstoqueMinimo { get; set; }
        public int FornecedorId { get; set; }
    }

    public class UpdateProdutoDTO
    {
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public decimal? PrecoCusto { get; set; }
        public decimal? PrecoVenda { get; set; }
        public int? EstoqueMinimo { get; set; }
        public int? FornecedorId { get; set; }
    }
}
