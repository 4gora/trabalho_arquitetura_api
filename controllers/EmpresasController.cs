using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using trabalho_api.Data;
using trabalho_api.Models;

namespace trabalho_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // Controller responsável pelas operações da empresa
    public class EmpresasController : ControllerBase
    {
        private readonly AppDbContext _context;
        // Contexto do banco de dados

        public EmpresasController(AppDbContext context)
        {
            _context = context;
        }
        // Construtor do controller que recebe o contexto do banco de dados

        // GET: api/empresas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empresa>>> GetEmpresas()
        {
            // Busca todas as empresas
            var empresas = await _context.Empresas.ToListAsync();

            // Para cada empresa, busca os funcionarios manualmente
            foreach (var empresa in empresas)
            {
                empresa.Funcionarios = await _context.Funcionarios
                    .Where(f => f.EmpresaId == empresa.Id)
                    .ToListAsync();
            }

            return empresas;
        }

        // GET: api/empresas/Id
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Empresa>> GetEmpresa(int id)
        {
            // Busca a empresa pelo id
            var empresa = await _context.Empresas.FindAsync(id);

            if (empresa == null)
                return NotFound(new { message = "Empresa não encontrada." });

            // Busca os funcionarios da empresa manualmente
            empresa.Funcionarios = await _context.Funcionarios
                .Where(f => f.EmpresaId == empresa.Id)
                .ToListAsync();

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
        // Cadastra uma nova empresa

        // PUT: api/empresas/Id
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
                // Verifica se a empresa existe
                var exists = await _context.Empresas.FindAsync(id);
                if (exists == null)
                    return NotFound(new { message = "Empresa não encontrada para atualização." });

                throw;
            }

            return NoContent();
        }
        // Atualiza os dados de uma empresa existente

        // DELETE: api/empresas/Id
        // Remove uma empresa do banco de dados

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
