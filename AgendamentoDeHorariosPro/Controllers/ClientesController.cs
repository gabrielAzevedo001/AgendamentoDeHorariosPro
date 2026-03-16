using AgendamentoDeHorariosPro.Data;
using AgendamentoDeHorariosPro.Models;
using Microsoft.AspNetCore.Mvc;

namespace AgendamentoDeHorariosPro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/clientes
        [HttpGet]
        public IActionResult ListarClientes()
        {
            var clientes = _context.Clientes
                .Where(c => c.Ativo == true)
                .ToList();
            return Ok(clientes);
        }

        // GET api/clientes/{id}
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente == null) return NotFound();
            return Ok(cliente);
        }

        // POST api/clientes
        [HttpPost]
        public IActionResult Cadastrar([FromBody] Cliente cliente)
        {
            cliente.DataCriacao = DateTime.UtcNow;
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
            return CreatedAtAction(nameof(BuscarPorId), new { id = cliente.Id }, cliente);
        }

        // DELETE api/clientes/{id}
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente == null) return NotFound();

            _context.Clientes.Remove(cliente);
            _context.SaveChanges();
            return NoContent();
        }

        // PUT api/clientes/{id}
        [HttpPut("{id}")]
        public IActionResult Inativar(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente == null) return NotFound();

            cliente.Ativo = false;
            _context.Clientes.Update(cliente);
            _context.SaveChanges();
            return Ok(cliente);
            
        }

    }
}
