public class ProductService : IProductService
{
    // In-memory "database" with some starting data
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Pen",      Price = 10,  Stock = 100 },
        new Product { Id = 2, Name = "Notebook", Price = 50,  Stock = 40 },
        new Product { Id = 3, Name = "Backpack", Price = 799, Stock = 15 }
    };

    private int _nextId = 4;

    public List<ProductDto> GetAll() =>
        _products.Select(ToDto).ToList();

    public ProductDto? GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return product == null ? null : ToDto(product);
    }

    public ProductDto Create(CreateProductDto dto)
    {
        var product = new Product
        {
            Id = _nextId++,
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock
        };
        _products.Add(product);
        return ToDto(product);
    }

    public bool Update(int id, UpdateProductDto dto)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null) return false;

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        return true;
    }

    public bool Delete(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null) return false;

        _products.Remove(product);
        return true;
    }

    // Converts the internal entity to the public DTO
    private static ProductDto ToDto(Product p) =>
        new(p.Id, p.Name, p.Price, p.Stock);
}