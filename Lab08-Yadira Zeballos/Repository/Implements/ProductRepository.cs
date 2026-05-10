using Lab08_Yadira_Zeballos.Models;
using Lab08_Yadira_Zeballos.Repository;

namespace Lab08_Yadira_Zeballos.Repositories.Implements;

public class ProductRepository : IProductRepository
{
    private readonly LinqExampleContext _context;

    public ProductRepository(LinqExampleContext context)
    {
        _context = context;
    }

    // EJERCICIO 2
    public List<Product> GetProductsByPrice(decimal price)
    {
        return _context.Products
            .Where(x => x.Price > price)
            .ToList();
    }

    // EJERCICIO 5
    public Product GetMostExpensive()
    {
        return _context.Products
            .OrderByDescending(x => x.Price)
            .FirstOrDefault();
    }
    // EJERCICIO 7
    public decimal Average()
    {
        return _context.Products
            .Average(x => x.Price);
    }

    // EJERCICIO 8
    public List<Product> GetWithoutDescription()
    {
        return _context.Products
            .Where(x => string.IsNullOrEmpty(x.Description))
            .ToList();
    }
}