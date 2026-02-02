using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemadeNotas.models.Entities
{
    // Aluno simples
    [Table("alunos")]
    public class Aluno
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Matricula { get; set; }
        [Column("nome")]
        public string Nome { get; set; } = null!;
        // Em porcentagem
        [Column("frequencia")]
        public int Frequencia { get; set; }
        public List<Nota> Notas { get; set; } = new();


    }
}
