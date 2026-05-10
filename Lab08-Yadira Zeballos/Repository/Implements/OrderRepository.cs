using Lab08_Yadira_Zeballos.Models;

namespace Lab08_Yadira_Zeballos.Repositories.Interfaces;

public class OrderRepository : IOrderRepository
{
    private readonly LinqExampleContext _context;

    public OrderRepository(LinqExampleContext context)
    {
        _context = context;
    }

    // EJERCICIO 3
    public object GetOrderDetails(int orderId)
    {
        return _context.Orderdetails
            .Where(x => x.Orderid == orderId)
            .Select(x => new
            {
                ProductName = x.Product.Name,
                x.Quantity
            })
            .ToList();
    }

    // EJERCICIO 4
    public int GetTotalProducts(int orderId)
    {
        return _context.Orderdetails
            .Where(x => x.Orderid == orderId)
            .Select(x => x.Quantity)
            .Sum();
    }

    // EJERCICIO 6
    public List<Order> GetOrdersAfterDate(DateTime date)
    {
        return _context.Orders
            .Where(x => x.Orderdate > date)
            .ToList();
    }

    // EJERCICIO 10
    public object GetOrdersWithDetails()
    {
        return _context.Orderdetails
            .Select(x => new
            {
                x.Orderid,
                Product = x.Product.Name,
                x.Quantity
            })
            .ToList();
    }

    // EJERCICIO 11
    public object GetProductsByClient(int clientId)
    {
        return _context.Orders
            .Where(x => x.Clientid == clientId)
            .SelectMany(x => x.Orderdetails)
            .Select(x => x.Product.Name)
            .ToList();
    }
}