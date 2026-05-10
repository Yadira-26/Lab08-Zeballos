using Lab08_Yadira_Zeballos.Models;

namespace Lab08_Yadira_Zeballos.Services;

public interface IClientService
{
    List<Client> GetClientsByName(string name);
    object GetClientWithMostOrders();
    object GetClientsByProduct(int productId);
}