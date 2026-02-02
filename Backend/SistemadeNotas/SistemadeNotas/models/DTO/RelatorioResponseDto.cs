namespace SistemadeNotas.models.DTO
{
    public class RelatorioResponseDto
    {
        public List<AlunoResponseDto> Alunos { get; set; } = new();
        public Dictionary<int, double> MediaDaTurmaPorDisciplina { get; set; } = new();
    }
}
