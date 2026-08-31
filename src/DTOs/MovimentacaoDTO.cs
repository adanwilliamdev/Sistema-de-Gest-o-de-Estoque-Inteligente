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

    public class CreateMovimentacaoDTO
    {
        public int ProdutoId { get; set; }
        public TipoMovimentacao Tipo { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public string? Observacao { get; set; }
        public string? UsuarioNome { get; set; }
    }
}
