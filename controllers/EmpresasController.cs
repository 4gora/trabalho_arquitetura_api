using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using trabalho_api.Data;
using trabalho_api.Models;

namespace trabalho_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmpresasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/empresas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empresa>>> GetEmpresas()
        {
            return await _context.Empresas
                .Include(e => e.Funcionarios)
                .ToListAsync();
        }

        // GET: api/empresas/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Empresa>> GetEmpresa(int id)
        {
            var empresa = await _context.Empresas
                .Include(e => e.Funcionarios)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (empresa == null)
                return NotFound(new { message = "Empresa não encontrada." });

            return empresa;
        }

        // POST: api/empresas
        [HttpPost]
        public async Task<ActionResult<Empresa>> PostEmpresa(Empresa empresa)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Empresas.Add(empresa);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmpresa), new { id = empresa.Id }, empresa);
        }

        // PUT: api/empresas/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutEmpresa(int id, Empresa empresa)
        {
            if (id != empresa.Id)
                return BadRequest(new { message = "ID da URL difere do corpo da requisição." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Entry(empresa).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.Empresas.AnyAsync(e => e.Id == id);
                if (!exists)
                    return NotFound(new { message = "Empresa não encontrada para atualização." });

                throw;
            }

            return NoContent();
        }

        // DELETE: api/empresas/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmpresa(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);

            if (empresa == null)
                return NotFound(new { message = "Empresa não encontrada para exclusão." });

            _context.Empresas.Remove(empresa);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
