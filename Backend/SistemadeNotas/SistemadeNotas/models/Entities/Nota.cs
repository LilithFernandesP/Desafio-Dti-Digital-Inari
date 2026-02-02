using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemadeNotas.models.Entities
{
    [Table("notas")]
    public class Nota
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("valor")]
        [Range(1, 10)]
        public double Valor { get; set; }

        // FK
        [Column("aluno_id")]
        public int AlunoId { get; set; }

        // Serve como "posição da nota" (1 a 5)
        [Column("indice")]
        public int Indice { get; set; }

        public Aluno Aluno { get; set; } = null!;
    }
}
