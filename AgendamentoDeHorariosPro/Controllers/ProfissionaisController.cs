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

        // GET: api/profissionais
        [HttpGet]
        public IActionResult ListarProfissionais()
        {
            var profissionais = _context.Clientes
                .Where(p => p.Ativo == true)
                .ToList();
            return Ok(profissionais);
        }

        // GET api/profissionais/{id}
        [HttpGet("{id}")]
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

        // DELETE api/profissionais/{id}
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var profissionais = _context.Profissionais.Find(id);
            if (profissionais == null) return NotFound();

            _context.Profissionais.Remove(profissionais);
            _context.SaveChanges();
            return NoContent();
        }

        // PUT api/profissionais/{id}
        [HttpPut("{id}")]
        public IActionResult Inativar(int id)
        {
            var profissionais = _context.Profissionais.Find(id);
            if (profissionais == null) return NotFound();

            profissionais.Ativo = false;
            _context.Profissionais.Update(profissionais);
            _context.SaveChanges();
            return Ok(profissionais);

        }

    }
}
