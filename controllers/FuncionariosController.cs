using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using trabalho_api.Data;
using trabalho_api.Models;

namespace trabalho_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FuncionariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FuncionariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/funcionarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Funcionario>>> GetFuncionarios()
        {
            return await _context.Funcionarios
                .Include(f => f.Empresa)
                .ToListAsync();
        }

        // GET: api/funcionarios/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Funcionario>> GetFuncionario(int id)
        {
            var funcionario = await _context.Funcionarios
                .Include(f => f.Empresa)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (funcionario == null)
                return NotFound(new { message = "Funcionário não encontrado." });

            return funcionario;
        }

        // POST: api/funcionarios
        [HttpPost]
        public async Task<ActionResult<Funcionario>> PostFuncionario(Funcionario funcionario)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var empresaExiste = await _context.Empresas
                .AnyAsync(e => e.Id == funcionario.EmpresaId);

            if (!empresaExiste)
                return BadRequest(new { message = "EmpresaId inválido: empresa não encontrada." });

            _context.Funcionarios.Add(funcionario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFuncionario), new { id = funcionario.Id }, funcionario);
        }

        // PUT: api/funcionarios/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutFuncionario(int id, Funcionario funcionario)
        {
            if (id != funcionario.Id)
                return BadRequest(new { message = "ID da URL difere do corpo da requisição." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var empresaExiste = await _context.Empresas
                .AnyAsync(e => e.Id == funcionario.EmpresaId);

            if (!empresaExiste)
                return BadRequest(new { message = "EmpresaId inválido: empresa não encontrada." });

            _context.Entry(funcionario).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var existe = await _context.Funcionarios.AnyAsync(f => f.Id == id);
                if (!existe)
                    return NotFound(new { message = "Funcionário não encontrado para atualização." });

                throw;
            }

            return NoContent();
        }

        // DELETE: api/funcionarios/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteFuncionario(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);

            if (funcionario == null)
                return NotFound(new { message = "Funcionário não encontrado para exclusão." });

            _context.Funcionarios.Remove(funcionario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
