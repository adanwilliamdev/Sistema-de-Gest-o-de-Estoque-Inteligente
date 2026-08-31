using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaEstoque.Models
{
    [Table("Movimentacoes")]
    public class Movimentacao
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProdutoId { get; set; }

        [ForeignKey("ProdutoId")]
        public virtual Produto? Produto { get; set; }

        [Required]
        public TipoMovimentacao Tipo { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantidade { get; set; }

        [Required]
        public decimal ValorUnitario { get; set; }

        public decimal ValorTotal => Quantidade * ValorUnitario;

        [StringLength(500)]
        public string? Observacao { get; set; }

        public DateTime DataMovimentacao { get; set; } = DateTime.Now;

        [Required]
        public int UsuarioId { get; set; }

        [StringLength(100)]
        public string? UsuarioNome { get; set; }
    }

    public enum TipoMovimentacao
    {
        Entrada = 1,
        Saida = 2
    }
}
