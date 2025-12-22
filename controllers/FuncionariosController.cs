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
            // busca todos os funcionarios
            var funcionarios = await _context.Funcionarios.ToListAsync();

            // Para cada funcionario, busca a empresa manualmente
            foreach (var funcionario in funcionarios)
            {
                funcionario.Empresa = await _context.Empresas.FindAsync(funcionario.EmpresaId);
            }

            return funcionarios;
        }

        // GET: api/funcionarios/Id
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Funcionario>> GetFuncionario(int id)
        {
            // Busca o funcionario pelo id
            var funcionario = await _context.Funcionarios.FindAsync(id);

            if (funcionario == null)
                return NotFound(new { message = "Funcionário não encontrado." });

            // Busca a empresa do funcionário
            funcionario.Empresa = await _context.Empresas.FindAsync(funcionario.EmpresaId);

            return funcionario;
        }

        // POST: api/funcionarios
        [HttpPost]
        public async Task<ActionResult<Funcionario>> PostFuncionario(Funcionario funcionario)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verifica se a empresa existe
            var empresa = await _context.Empresas.FindAsync(funcionario.EmpresaId);
            if (empresa == null)
                return BadRequest(new { message = "EmpresaId inválido: empresa não encontrada." });

            _context.Funcionarios.Add(funcionario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFuncionario), new { id = funcionario.Id }, funcionario);
        }

        // PUT: api/funcionarios/Id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutFuncionario(int id, Funcionario funcionario)
        {
            if (id != funcionario.Id)
                return BadRequest(new { message = "ID da URL difere do corpo da requisição." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verifica se a empresa existe
            var empresa = await _context.Empresas.FindAsync(funcionario.EmpresaId);
            if (empresa == null)
                return BadRequest(new { message = "EmpresaId inválido: empresa não encontrada." });

            _context.Entry(funcionario).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Verifica se o funcionario existe
                var existe = await _context.Funcionarios.FindAsync(id);
                if (existe == null)
                    return NotFound(new { message = "Funcionário não encontrado para atualização." });

                throw;
            }

            return NoContent();
        }

        // DELETE: api/funcionarios/Id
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
