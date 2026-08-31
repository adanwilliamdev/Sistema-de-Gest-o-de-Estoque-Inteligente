using System.ComponentModel.DataAnnotations;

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

    // BUG CORRIGIDO: sem atributos de validação, ModelState.IsValid nunca
    // barrava nada (ex.: nome vazio, e-mail em formato inválido).
    public class CreateFornecedorDTO
    {
        [Required(ErrorMessage = "O nome do fornecedor é obrigatório.")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Endereco { get; set; }

        [StringLength(50)]
        public string? Telefone { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Cnpj { get; set; }
    }

    public class UpdateFornecedorDTO
    {
        [StringLength(100)]
        public string? Nome { get; set; }

        [StringLength(200)]
        public string? Endereco { get; set; }

        [StringLength(50)]
        public string? Telefone { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Cnpj { get; set; }
    }
}
