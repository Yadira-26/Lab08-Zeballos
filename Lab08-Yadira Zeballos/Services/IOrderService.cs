using Lab08_Yadira_Zeballos.Models;

namespace Lab08_Yadira_Zeballos.Services;

public interface IOrderService
{
    object GetOrderDetails(int orderId);
    int GetTotalProducts(int orderId);
    List<Order> GetOrdersAfterDate(DateTime date);
    object GetOrdersWithDetails();
    object GetProductsByClient(int clientId);
}