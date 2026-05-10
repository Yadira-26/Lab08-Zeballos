using Lab08_Yadira_Zeballos.Models;

namespace Lab08_Yadira_Zeballos.Repository;

public interface IClientRepository
{
    List<Client> GetClientsByName(string name);
    object GetClientWithMostOrders();
    object GetClientsByProduct(int productId);
}