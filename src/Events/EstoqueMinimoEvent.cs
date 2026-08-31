namespace SistemaEstoque.Events
{
    public class EstoqueMinimoEvent
    {
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;
        public int QuantidadeAtual { get; set; }
        public int EstoqueMinimo { get; set; }
        public DateTime DataEvento { get; set; }
        public string TipoEvento => "ESTOQUE_MINIMO";
    }
}
