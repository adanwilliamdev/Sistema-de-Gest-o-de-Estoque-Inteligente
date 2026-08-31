using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaEstoque.Models
{
    [Table("Produtos")]
    public class Produto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descricao { get; set; }

        [Required]
        [StringLength(50)]
        public string CodigoBarras { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal PrecoCusto { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal PrecoVenda { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int QuantidadeEstoque { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int EstoqueMinimo { get; set; }

        [Required]
        public int FornecedorId { get; set; }

        [ForeignKey("FornecedorId")]
        public virtual Fornecedor? Fornecedor { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public DateTime? DataAtualizacao { get; set; }
        public bool Ativo { get; set; } = true;

        public virtual ICollection<Movimentacao> Movimentacoes { get; set; } = new List<Movimentacao>();
    }
}
