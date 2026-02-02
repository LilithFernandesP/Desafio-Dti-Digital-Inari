using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemadeNotas.Data;
using SistemadeNotas.models.DTO;
using SistemadeNotas.models.Entities;
using SistemadeNotas.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Controlador criado com scaffold, como recomenda a documentação da Microsoft, mas adaptado para usar DTOs e incluir a média das notas dos alunos.
namespace SistemadeNotas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunosController : ControllerBase
    {
        private readonly IAlunoService _service;

        public AlunosController(IAlunoService service)
        {
            _service = service;
        }

        // GET: api/Alunos?nome=joao
        [HttpGet]
        public async Task<ActionResult<List<AlunoResponseDto>>> GetAlunos([FromQuery] string? pesquisa, [FromQuery] int? matricula)
        {
            List<AlunoResponseDto> alunos = await _service.GetAlunosAsync(pesquisa, matricula);
            return Ok(alunos);
        }


        // GET: api/Alunos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AlunoResponseDto>> GetAluno(int id)
        {
            AlunoResponseDto? aluno = await _service.GetAlunoAsync(id);
            return aluno == null ? NotFound() : Ok(aluno);
        }


        // POST: api/Alunos
        [HttpPost]
        public async Task<ActionResult<AlunoResponseDto>> PostAluno(AlunoDto dto)
        {
            AlunoResponseDto aluno = await _service.CreateAlunoAsync(dto);
            return CreatedAtAction(nameof(GetAluno), new { id = aluno.Matricula }, aluno);
        }

        // POST: api/Alunos/lista
        [HttpPost("lista")]
        public async Task<ActionResult<List<AlunoResponseDto>>> PostAlunos(List<AlunoDto> dto)
        => Ok(await _service.CreateAlunosAsync(dto));

        // Get: api/Alunos/media-turma
        [HttpGet("media-turma")]
        public async Task<ActionResult> GetMediaTurma()
       => Ok(await _service.GetMediaDaTurmaPorDisciplinaAsync());

        // Get: api/Alunos/acima-media
        [HttpGet("acima-media")]
        public async Task<ActionResult> GetAcimaMedia()
        => Ok(await _service.GetAlunosAcimaDaMediaDaTurmaAsync());

        // Get: api/Alunos/frequencia-baixa
        [HttpGet("frequencia-baixa")]
        public async Task<ActionResult> GetFrequenciaBaixa()
      => Ok(await _service.GetAlunosComFrequenciaBaixaAsync());

        // Get: api/Alunos/relatorio-geral
        [HttpGet("relatorio-geral")]
        public async Task<ActionResult<RelatorioResponseDto>> GetRelatorioGeral()
        {
            return Ok(await _service.GetRelatorioAsync());
        }
        /*
        // DELETE: api/Alunos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAluno(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null)
            {
                return NotFound();
            }

            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AlunoExists(int id)
        {
            return _context.Alunos.Any(e => e.Matricula == id);
        }
        */
    }
}
