using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToyStoreAPI.Models
{
    [Table("TDS_TB_BRINQUEDOS")]
    public class Brinquedo
    {
        [Key]
        [Column("ID_BRINQUEDO")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdBrinquedo { get; set; }

        [Required(ErrorMessage = "O nome do brinquedo é obrigatório.")]
        [MaxLength(100)]
        [Column("NOME_BRINQUEDO")]
        public string NomeBrinquedo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O tipo do brinquedo é obrigatório.")]
        [MaxLength(50)]
        [Column("TIPO_BRINQUEDO")]
        public string TipoBrinquedo { get; set; } = string.Empty;

        [Required(ErrorMessage = "A classificação é obrigatória.")]
        [MaxLength(20)]
        [Column("CLASSIFICACAO")]
        public string Classificacao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O tamanho é obrigatório.")]
        [MaxLength(20)]
        [Column("TAMANHO")]
        public string Tamanho { get; set; } = string.Empty;

        [Required(ErrorMessage = "O preço é obrigatório.")]
        [Column("PRECO")]
        [Range(0.01, 99999.99, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }
    }
}
