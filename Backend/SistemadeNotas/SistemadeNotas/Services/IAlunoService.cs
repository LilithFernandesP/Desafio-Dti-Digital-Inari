using SistemadeNotas.models.DTO;

namespace SistemadeNotas.Services
{
    public interface IAlunoService
    {
        Task<List<AlunoResponseDto>> GetAlunosAsync(string? pesquisa = null, int? matricula = null);
        Task<AlunoResponseDto?> GetAlunoAsync(int id);
        Task<AlunoResponseDto> CreateAlunoAsync(AlunoDto alunoDto);
        Task<List<AlunoResponseDto>> CreateAlunosAsync(List<AlunoDto> alunosDto);

        Task<List<AlunoResponseDto>> GetAlunosAcimaDaMediaDaTurmaAsync();
        Task<List<AlunoResponseDto>> GetAlunosComFrequenciaBaixaAsync();
        Task<Dictionary<int, double>> GetMediaDaTurmaPorDisciplinaAsync();
        Task<RelatorioResponseDto> GetRelatorioAsync();
    }
}
