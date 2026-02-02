using SistemadeNotas.models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemadeNotas.models.DTO
{
    public class NotaDto
    {
        [Range(1, 10, ErrorMessage = "A nota deve estar entre 1 e 10")]
        public double Valor { get; set; }
    }
}
