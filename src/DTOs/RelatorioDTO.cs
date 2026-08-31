namespace SistemaEstoque.DTOs
{
    public class RelatorioEstoqueDTO
    {
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;
        public int QuantidadeAtual { get; set; }
        public int EstoqueMinimo { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal ValorTotalEstoque { get; set; }
    }

    public class RelatorioMovimentacaoDTO
    {
        public int TotalEntradas { get; set; }
        public int TotalSaidas { get; set; }
        public decimal ValorTotalEntradas { get; set; }
        public decimal ValorTotalSaidas { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public List<MovimentacaoDTO> Movimentacoes { get; set; } = new List<MovimentacaoDTO>();
    }

    public class ResumoEstoqueDTO
    {
        public int TotalProdutos { get; set; }
        public int TotalItensEmEstoque { get; set; }
        public decimal ValorTotalEstoque { get; set; }
        public int ProdutosComEstoqueBaixo { get; set; }
        public int ProdutosEmFalta { get; set; }
        public List<ProdutoDTO> ProdutosEstoqueBaixo { get; set; } = new List<ProdutoDTO>();
    }
}
