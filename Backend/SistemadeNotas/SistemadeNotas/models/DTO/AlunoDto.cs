using SistemadeNotas.models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemadeNotas.models.DTO
{
    public class AlunoDto
    {
            public string Nome { get; set; } = null!;
            public int Frequencia { get; set; } 
            public List<NotaDto> Notas { get; set; } = new();
    }
}
