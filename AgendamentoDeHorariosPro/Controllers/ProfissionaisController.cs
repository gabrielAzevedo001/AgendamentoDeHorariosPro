using AgendamentoDeHorariosPro.Data;
using AgendamentoDeHorariosPro.Models;
using Microsoft.AspNetCore.Mvc;

namespace AgendamentoDeHorariosPro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfissionaisController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProfissionaisController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/profissionais/listAllActives
        [HttpGet("listAllActives")]
        public IActionResult ListarProfissionaisAtivos()
        {
            var profissionais = _context.Clientes
                .Where(p => p.Ativo == true)
                .ToList();
            return Ok(profissionais);
        }

        // GET: api/profissionais/listAll
        [HttpGet("listAll")]
        public IActionResult ListarProfissionais()
        {
            var profissionais = _context.Clientes.ToList();
            return Ok(profissionais);
        }

        // GET api/profissionais/findById/{id}
        [HttpGet("findById/{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var profissionais = _context.Clientes.Find(id);
            if (profissionais == null) return NotFound();
            return Ok(profissionais);
        }

        // POST api/profissionais
        [HttpPost]
        public IActionResult Cadastrar([FromBody] Profissional profissionais)
        {
            profissionais.DataCriacao = DateTime.UtcNow;
            _context.Profissionais.Add(profissionais);
            _context.SaveChanges();
            return CreatedAtAction(nameof(BuscarPorId), new { id = profissionais.Id }, profissionais);
        }

        // DELETE api/profissionais/delete/{id}
        [HttpDelete("delete/{id}")]
        public IActionResult Deletar(int id)
        {
            var profissionais = _context.Profissionais.Find(id);
            if (profissionais == null) return NotFound();

            _context.Profissionais.Remove(profissionais);
            _context.SaveChanges();
            return NoContent();
        }

        // PUT api/profissionais/inactivate/{id}
        [HttpPut("inactivate/{id}")]
        public IActionResult Inativar(int id)
        {
            var profissionais = _context.Profissionais.Find(id);
            if (profissionais == null) return NotFound();

            profissionais.Ativo = false;
            _context.Profissionais.Update(profissionais);
            _context.SaveChanges();
            return Ok(profissionais);

        }

        // PATCH api/profissionais/update/{id}
        [HttpPatch("update/{id}")]
        public IActionResult Atualizar(int id, [FromBody] Profissional profissionalAtualizado)
        {
            var profissional = _context.Clientes.Find(id);
            if (profissional == null) return NotFound();

            if (profissionalAtualizado.Nome is not null) profissional.Nome = profissionalAtualizado.Nome;
            if (profissionalAtualizado.Cpf is not null) profissional.Cpf = profissionalAtualizado.Cpf;
            if (profissionalAtualizado.Telefone is not null) profissional.Telefone = profissionalAtualizado.Telefone;
            if (profissionalAtualizado.Email is not null) profissional.Email = profissionalAtualizado.Email;

            _context.SaveChanges();
            return Ok(profissional);

        }
    }
}
