using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace API_Controller.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductController(StoreContext storeContext) : ControllerBase
{
    private readonly StoreContext _storeContex = storeContext;

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        return (IActionResult)await _storeContex.Products.ToListAsync();
    }
    [HttpGet("{id}")]

    public async Task<IActionResult> GetProductById(int id)
    {

        Product product = await _storeContex.Products.Where(x => x.Id == id).FirstAsync();
        if (product == null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    [HttpPost]

    public async Task<IActionResult> CreateProduct(Product product)
    {
        _storeContex.Products.Add(product);

        await _storeContex.SaveChangesAsync();

        return Ok(product);
    }

    [HttpPut("{id}")]

    public async Task<IActionResult> UpdateProduct(int id, Product product)
    {
        if (product.Id != id || !ProductExists(id))
        {
            return BadRequest("Cannot update this product");
        }
        _storeContex.Entry(id).State = EntityState.Modified;
        await _storeContex.SaveChangesAsync();
        return Ok(product);

    }

    [HttpDelete("{id}")]

    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _storeContex.Products.FindAsync(id);
        if (product == null) return NotFound();

        _storeContex.Products.Remove(product);
        await _storeContex.SaveChangesAsync();
        return NoContent();
    }
    private bool ProductExists(int id)
    {
        return _storeContex.Products.Any(x => x.Id == id);
    }
}
