using Lab08_Yadira_Zeballos.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab08_Yadira_Zeballos.Repositories.Interfaces;

public interface IOrderRepository
{
    // EJERCICIO 3
    object GetOrderDetails(int orderId);

    // EJERCICIO 4
    int GetTotalProducts(int orderId);

    // EJERCICIO 6
    List<Order> GetOrdersAfterDate(DateTime date);

    // EJERCICIO 10
    object GetOrdersWithDetails();

    // EJERCICIO 11
    object GetProductsByClient(int clientId);
}