using Lab08_Yadira_Zeballos.Models;
using Lab08_Yadira_Zeballos.Repositories.Interfaces;
using Lab08_Yadira_Zeballos.Repository;

namespace Lab08_Yadira_Zeballos.Services.Implements;

public class ClientService : IClientService
{
    private readonly IClientRepository _repo;

    public ClientService(IClientRepository repo)
    {
        _repo = repo;
    }

    // EJERCICIO 1
    public List<Client> GetClientsByName(string name)
    {
        return _repo.GetClientsByName(name);
    }

    // EJERCICIO 9
    public object GetClientWithMostOrders()
    {
        return _repo.GetClientWithMostOrders();
    }

    // EJERCICIO 12
    public object GetClientsByProduct(int productId)
    {
        return _repo.GetClientsByProduct(productId);
    }
}