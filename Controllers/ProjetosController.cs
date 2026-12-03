using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Data;
using Portfolio.Api.Models;

namespace Portfolio.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetosController : ControllerBase
    {
        public readonly AppDbContext _context;
        public ProjetosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Projeto>>> GetProjetos()
        {
            return await _context.Projeto.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> AddProjeto(Projeto projeto)
        {
            _context.Projeto.Add(projeto);
            await _context.SaveChangesAsync();
            return Ok("Projeto adicionado com sucesso");
        }
        [HttpPut]
        public async Task<IActionResult> AlterarProjeto(int id, Projeto projeto)
        {
            var projetoAtual = await _context.Projeto.FindAsync(id);
            if (projetoAtual == null)
            {
                return NotFound();
            }
            projetoAtual.Titulo = projeto.Titulo;
            projetoAtual.Descricao = projeto.Descricao;
            await _context.SaveChangesAsync();

            return Ok("projeto alterado com sucesso");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteProjeto(int id)
        {
            var projeto = await _context.Projeto.FindAsync(id);
            if (projeto == null)
            {
                return NotFound();
            }
            _context.Projeto.Remove(projeto);
            await _context.SaveChangesAsync();
            return Ok("Projeto deletado com sucesso");
        }
    }
}
