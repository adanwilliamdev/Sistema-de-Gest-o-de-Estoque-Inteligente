namespace SistemaEstoque.DTOs
{
    public class FornecedorDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Endereco { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Cnpj { get; set; }
        public int TotalProdutos { get; set; }
    }

    public class CreateFornecedorDTO
    {
        public string Nome { get; set; } = string.Empty;
        public string? Endereco { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Cnpj { get; set; }
    }

    public class UpdateFornecedorDTO
    {
        public string? Nome { get; set; }
        public string? Endereco { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Cnpj { get; set; }
    }
}
