using Microsoft.EntityFrameworkCore;
using SistemadeNotas.Data;
using SistemadeNotas.models.DTO;
using SistemadeNotas.models.Entities;

namespace SistemadeNotas.Services
{
    // 🔹 Centraliza TODA a lógica de negócio relacionada a Aluno
    public class AlunoService : IAlunoService
    {
        private readonly ApplicationDbContext _context;

        public AlunoService(ApplicationDbContext context)
        {
            _context = context;
        }
       
        public async Task<List<AlunoResponseDto>> GetAlunosAsync()
        {
            List<Aluno> alunos = await _context.Alunos
                .Include(a => a.Notas)
                .ToListAsync();

            return alunos.Select(MapToResponse).ToList();
        }
         public async Task<List<AlunoResponseDto>> GetAlunosAsync(string? pesquisa = null, int? matricula = null)
        {
            var query = _context.Alunos.Include(a => a.Notas).AsQueryable();

            if (matricula.HasValue)
            {
                query = query.Where(a => a.Matricula == matricula.Value);
            }
            else if (!string.IsNullOrEmpty(pesquisa))
            {
                string termo = pesquisa.ToLower();

                query = query.Where(a => a.Nome.ToLower().Contains(termo));
            }

            var alunos = await query.ToListAsync();

            return alunos.Select(a => MapToResponse(a)).ToList();
        }

        public async Task<AlunoResponseDto?> GetAlunoAsync(int id)
        {
            Aluno? aluno = await _context.Alunos
                .Include(a => a.Notas)
                .FirstOrDefaultAsync(a => a.Matricula == id);

            return aluno == null ? null : MapToResponse(aluno);
        }

        public async Task<AlunoResponseDto> CreateAlunoAsync(AlunoDto alunoDto)
        {
            Aluno aluno = new Aluno
            {
                Nome = alunoDto.Nome,
                Frequencia = alunoDto.Frequencia,
                Notas = alunoDto.Notas.Select((nota, index) => new Nota
                {
                    Valor = nota.Valor,
                    Indice = index + 1
                }).ToList()
            };

            _context.Alunos.Add(aluno);
            await _context.SaveChangesAsync();

            return MapToResponse(aluno);
        }

        public async Task<List<AlunoResponseDto>> CreateAlunosAsync(List<AlunoDto> alunosDto)
        {
            List<Aluno> alunos = alunosDto.Select(dto => new Aluno
            {
                Nome = dto.Nome,
                Frequencia = dto.Frequencia,
                Notas = dto.Notas.Select((nota, index) => new Nota
                {
                    Valor = nota.Valor,
                    Indice = index + 1
                }).ToList()
            }).ToList();

            _context.Alunos.AddRange(alunos);
            await _context.SaveChangesAsync();

            return alunos.Select(MapToResponse).ToList();
        }

        public async Task<Dictionary<int, double>> GetMediaDaTurmaPorDisciplinaAsync()
        {
            return await _context.Notas
                .GroupBy(n => n.Indice)
                .Select(g => new
                {
                    Disciplina = g.Key,
                    Media = g.Average(n => n.Valor)
                })
                .ToDictionaryAsync(x => x.Disciplina, x => x.Media);
        }

        public async Task<List<AlunoResponseDto>> GetAlunosAcimaDaMediaDaTurmaAsync()
        {
            var mediaTurma = await _context.Notas.AverageAsync(n => n.Valor);

            var alunos = await _context.Alunos
                .Include(a => a.Notas)
                .Where(a => a.Notas.Any() && a.Notas.Average(n => n.Valor) > mediaTurma)
                .ToListAsync();

            return alunos.Select(MapToResponse).ToList();
        }

        public async Task<List<AlunoResponseDto>> GetAlunosComFrequenciaBaixaAsync()
        {
            var alunos = await _context.Alunos
                .Include(a => a.Notas)
                .Where(a => a.Frequencia < 75)
                .ToListAsync();

            return alunos.Select(MapToResponse).ToList();
        }

        // 🔹 Centraliza TODA a lógica de response
        private static AlunoResponseDto MapToResponse(Aluno aluno)
        {
            return new AlunoResponseDto
            {
                Matricula = aluno.Matricula,
                Nome = aluno.Nome,
                Frequencia = aluno.Frequencia,
                Notas = aluno.Notas.Select(n => n.Valor).ToList(),
                Media = aluno.Notas.Any()
                    ? aluno.Notas.Average(n => n.Valor)
                    : 0
            };
        }

        public async Task<RelatorioResponseDto> GetRelatorioAsync()
        {
            List<Aluno> alunos = await _context.Alunos
                .Include(a => a.Notas)
                .ToListAsync();

            List<AlunoResponseDto> alunosResponse = alunos.Select(MapToResponse).ToList();

            var mediaPorDisciplina = alunos
                .SelectMany(a => a.Notas)
                .GroupBy(n => n.Indice)
                .ToDictionary(
                    g => g.Key,
                    g => g.Average(n => n.Valor)
                );

            return new RelatorioResponseDto
            {
                Alunos = alunosResponse,
                MediaDaTurmaPorDisciplina = mediaPorDisciplina
            };
        }
    }
}
