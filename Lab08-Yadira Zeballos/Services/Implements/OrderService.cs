using Lab08_Yadira_Zeballos.Models;
using Lab08_Yadira_Zeballos.Repositories.Interfaces;

namespace Lab08_Yadira_Zeballos.Services.Implements;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repo;

    public OrderService(IOrderRepository repo)
    {
        _repo = repo;
    }

    // EJERCICIO 3
    public object GetOrderDetails(int orderId)
    {
        return _repo.GetOrderDetails(orderId);
    }

    // EJERCICIO 4
    public int GetTotalProducts(int orderId)
    {
        return _repo.GetTotalProducts(orderId);
    }

    // EJERCICIO 6
    public List<Order> GetOrdersAfterDate(DateTime date)
    {
        return _repo.GetOrdersAfterDate(date);
    }

    // EJERCICIO 10
    public object GetOrdersWithDetails()
    {
        return _repo.GetOrdersWithDetails();
    }

    // EJERCICIO 11
    public object GetProductsByClient(int clientId)
    {
        return _repo.GetProductsByClient(clientId);
    }
}