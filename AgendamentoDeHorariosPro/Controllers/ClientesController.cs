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

        // GET: api/clientes/listAllActives
        [HttpGet("listAllActives")]
        public IActionResult ListarClientesAtivos()
        {
            var clientes = _context.Clientes
                .Where(c => c.Ativo == true)
                .ToList();
            return Ok(clientes);
        }

        // GET: api/clientes/listAll
        [HttpGet("listAll")]
        public IActionResult ListarClientes()
        {
            var clientes = _context.Clientes.ToList();
            return Ok(clientes);
        }

        // GET api/clientes/findById/{id}
        [HttpGet("findById/{id}")]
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

        // DELETE api/clientes/delete/{id}
        [HttpDelete("delete/{id}")]
        public IActionResult Deletar(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente == null) return NotFound();

            _context.Clientes.Remove(cliente);
            _context.SaveChanges();
            return NoContent();
        }

        // PUT api/clientes/inactivate/{id}
        [HttpPut("inactivate/{id}")]
        public IActionResult Inativar(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente == null) return NotFound();

            cliente.Ativo = false;
            _context.Clientes.Update(cliente);
            _context.SaveChanges();
            return Ok(cliente);
            
        }

        // PATCH api/clientes/update/{id}
        [HttpPatch("update/{id}")]
        public IActionResult Atualizar(int id, [FromBody] Cliente clienteAtualizado) 
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente == null) return NotFound();

            if (clienteAtualizado.Nome is not null) cliente.Nome = clienteAtualizado.Nome;
            if (clienteAtualizado.Cpf is not null) cliente.Cpf = clienteAtualizado.Cpf;
            if (clienteAtualizado.Telefone is not null) cliente.Telefone = clienteAtualizado.Telefone;
            if (clienteAtualizado.Email is not null) cliente.Email = clienteAtualizado.Email;

            _context.SaveChanges();
            return Ok(cliente);
        }

    }
}
