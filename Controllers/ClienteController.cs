using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using LojaApi.Data;
using LojaApi.Models;

namespace LojaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClienteController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/cliente
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            return await _context.Clientes.ToListAsync();
        }

        // GET: api/cliente/1
        [HttpGet("{codigo}")]
        public async Task<ActionResult<Cliente>> GetCliente(int codigo)
        {
            var cliente = await _context.Clientes.FindAsync(codigo);
            if (cliente == null) return NotFound();
            return cliente;
        }

        // POST: api/cliente
        [HttpPost]
        public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCliente), new { codigo = cliente.Codigo }, cliente);
        }

        // PUT: api/cliente/1
        [HttpPut("{codigo}")]
        public async Task<IActionResult> PutCliente(int codigo, Cliente cliente)
        {
            if (codigo != cliente.Codigo) return BadRequest();
            _context.Entry(cliente).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/cliente/1
        [HttpDelete("{codigo}")]
        public async Task<IActionResult> DeleteCliente(int codigo)
        {
            var cliente = await _context.Clientes.FindAsync(codigo);
            if (cliente == null) return NotFound();
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}