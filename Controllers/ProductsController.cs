using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    // Dependency Injection: the framework passes in the service
    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // GET api/products
    [HttpGet]
    public ActionResult<List<ProductDto>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    // GET api/products/2
    [HttpGet("{id}")]
    public ActionResult<ProductDto> GetById(int id)
    {
        var product = _service.GetById(id);
        if (product == null) return NotFound();

        return Ok(product);
    }

    // POST api/products
    [HttpPost]
    public ActionResult<ProductDto> Create(CreateProductDto dto)
    {
        var created = _service.Create(dto);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/products/2
    [HttpPut("{id}")]
    public IActionResult Update(int id, UpdateProductDto dto)
    {
        var updated = _service.Update(id, dto);
        if (!updated) return NotFound();

        return NoContent();
    }

    // DELETE api/products/2
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _service.Delete(id);
        if (!deleted) return NotFound();

        return NoContent();
    }
}