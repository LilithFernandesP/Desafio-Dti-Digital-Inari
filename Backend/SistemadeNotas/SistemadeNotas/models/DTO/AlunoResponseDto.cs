using SistemadeNotas.models.Entities;

namespace SistemadeNotas.models.DTO
{
    // Aqui será definido o que será retornado ao buscar um aluno ou uma lista de alunos. evitarei guardar a média no banco pois é um dado que pode mudar caso as notas mudem. então vai ser calculado na hora de retornar o dado.
    public class AlunoResponseDto
    {
        public int Matricula { get; set; }
        public string Nome { get; set; } = null!;
        public int Frequencia { get; set; }
        public double Media { get; set; }
        public List<double> Notas { get; set; } = new();

    }
}
