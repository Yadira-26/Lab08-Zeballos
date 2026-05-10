using Lab08_Yadira_Zeballos.Models;
using Lab08_Yadira_Zeballos.Repository;
using Lab08_Yadira_Zeballos.Repository.Implements;

namespace Lab08_Yadira_Zeballos.Repositories.Interfaces;
public class ClientRepository : IClientRepository
{
    private readonly LinqExampleContext _context;

    public ClientRepository(LinqExampleContext context)
    {
        _context = context;
    }

    // EJERCICIO 1
    public List<Client> GetClientsByName(string name)
    {
        return _context.Clients
            .Where(x => x.Name.StartsWith(name))
            .ToList();
    }

    // EJERCICIO 9
    public object GetClientWithMostOrders()
    {
        return _context.Orders
            .GroupBy(x => x.Clientid)
            .Select(g => new
            {
                Clientid = g.Key,
                Total = g.Count()
            })
            .OrderByDescending(x => x.Total)
            .FirstOrDefault();
    }

    // EJERCICIO 12
    public object GetClientsByProduct(int productId)
    {
        return _context.Orderdetails
            .Where(x => x.Productid == productId)
            .Select(x => x.Order.Client.Name)
            .Distinct()
            .ToList();
    }
}