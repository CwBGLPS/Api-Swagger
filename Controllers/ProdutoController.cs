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
    public class ProdutoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/produto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
        {
            return await _context.Produtos.ToListAsync();
        }

        // GET: api/produto/1
        [HttpGet("{codigo}")]
        public async Task<ActionResult<Produto>> GetById(int codigo)
        {
            var produto = await _context.Produtos.FindAsync(codigo);
            if (produto == null) return NotFound();
            return Ok(produto);
        }

        // POST: api/produto
        [HttpPost]
        public async Task<ActionResult<Produto>> PostProduto(Produto produto)
        {
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { codigo = produto.Codigo }, produto);
        }

        // PUT: api/produto/1
        [HttpPut("{codigo}")]
        public async Task<IActionResult> PutProduto(int codigo, Produto produto)
        {
            if (codigo != produto.Codigo) return BadRequest();
            _context.Entry(produto).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/produto/1
        [HttpDelete("{codigo}")]
        public async Task<IActionResult> DeleteProduto(int codigo)
        {
            var produto = await _context.Produtos.FindAsync(codigo);
            if (produto == null) return NotFound();
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}