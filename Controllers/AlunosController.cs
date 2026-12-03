using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Data;
using Portfolio.Api.Models;

namespace Portfolio.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunosController : ControllerBase
    {
        public readonly AppDbContext _context;
        public AlunosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Aluno>>> GetAlunos()
        {
            return await _context.Aluno.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> AddAluno(Aluno aluno)
        {
            _context.Aluno.Add(aluno);
            await _context.SaveChangesAsync();
            return Ok("Aluno cadastrado com sucesso");
        }
        [HttpPut]
        public async Task<IActionResult> AlterarAluno(int id, Aluno aluno)
        {
            var alunoAtual = await _context.Aluno.FindAsync(id);
            if (alunoAtual == null)
            {
                return NotFound();
            }
            alunoAtual.Nome = aluno.Nome;
            alunoAtual.AreasDExperiencia = aluno.AreasDExperiencia;
            alunoAtual.TecnologiasConhecidas = aluno.TecnologiasConhecidas;
            alunoAtual.Habilidades = aluno.Habilidades;
            await _context.SaveChangesAsync();

            return Ok("aluno alterado com sucesso");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAluno(int id)
        {
            var aluno = await _context.Aluno.FindAsync(id);
            if (aluno == null)
            {
                return NotFound();
            }
            _context.Aluno.Remove(aluno);
            await _context.SaveChangesAsync();
            return Ok("Aluno deletado com sucesso");
        }
    }
}