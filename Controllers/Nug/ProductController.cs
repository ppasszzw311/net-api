using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NET_API.Data;
using NET_API.Dtos.Nug;
using NET_API.Models.Nug;

namespace NET_API.Controllers
{
    [ApiController]
    [Route("nug/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: nug/Product
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProducts()
        {
            var products = await _context.NugProducts
                .Include(p => p.Store)
                .ToListAsync();
            var productDtos = new List<ProductResponseDto>();
            foreach (var product in products)
            {
                productDtos.Add(new ProductResponseDto(product));
            }
            return productDtos;
        }

        // GET: nug/Product/5
        [HttpGet("{id}")]
        public async Task<ActionResult<NugProduct>> GetProduct(int id)
        {           
            var product = await _context.NugProducts
                .Include(p => p.Store)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            return Ok(new ProductResponseDto(product));
        }

    // GET: nug/Product/store/{storeId}
    [HttpGet("store/{storeId}")]
    public async Task<ActionResult<IEnumerable<NugProduct>>> GetProductsByStore(string storeId)
    {
      return await _context.NugProducts
          .Include(p => p.Store)
          .Where(p => p.StoreId == storeId)
          .ToListAsync();
    }

    // POST: nug/Product
    [HttpPost]
    public async Task<ActionResult<NugProduct>> CreateProduct([FromBody] NugProduct product)
    {
      if (!ModelState.IsValid)
      {
        return BadRequest(ModelState);
      }

      _context.NugProducts.Add(product);
      await _context.SaveChangesAsync();

      return CreatedAtAction(
          nameof(GetProduct),
          new { id = product.Id },
          product
      );
    }

    // PUT: nug/Product/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] NugProduct product)
    {
      if (id != product.Id) return BadRequest();

      if (!ModelState.IsValid)
      {
        return BadRequest(ModelState);
      }

      try
      {
        _context.Entry(product).State = EntityState.Modified;
        // 防止更新 CreatedAt
        await _context.SaveChangesAsync();
      }
      catch (DbUpdateConcurrencyException)
      {
        if (!ProductExists(id))
        {
          return NotFound();
        }
        throw;
      }

      return NoContent();
    }

    // DELETE: nug/Product/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
      var product = await _context.NugProducts.FindAsync(id);
      if (product == null)
      {
        return NotFound();
      }

      _context.NugProducts.Remove(product);
      await _context.SaveChangesAsync();

      return NoContent();
    }

    private bool ProductExists(int id)
    {
      return _context.NugProducts.Any(e => e.Id == id);
    }
  }
}
