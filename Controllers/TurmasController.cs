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
    public class TurmasController : ControllerBase
    {
        public readonly AppDbContext _context;
        public TurmasController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Turma>>> GetTurmas()
        {
            return await _context.Turma.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> AddTurma(Turma turma)
        {
            _context.Turma.Add(turma);
            await _context.SaveChangesAsync();
            return Ok("Turma adicionada com sucesso");
        }
        [HttpPut]
        public async Task<IActionResult>    AlterarTurma(int id, Turma turma)
        {
            var turmaAtual = await _context.Turma.FindAsync(id);
            if (turmaAtual == null)
            {
                return NotFound();
            }
            turmaAtual.NomeTurma = turma.NomeTurma;
            turmaAtual.Professor = turma.Professor;
            await _context.SaveChangesAsync();

            return Ok("turma alterarda com sucesso");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteTurma(int id)
        {
            var turma = await _context.Turma.FindAsync(id);
            if (turma == null)
            {
                return NotFound();
            }
            _context.Turma.Remove(turma);
            await _context.SaveChangesAsync();
            return Ok("Turma deletada com sucesso");
        }
    }
}

