using Lab08_Yadira_Zeballos.Models;
using Lab08_Yadira_Zeballos.Repository.Implements;

namespace Lab08_Yadira_Zeballos.Repositories.Implements;

public interface IUnitOfWork
{
    IRepository<Client> Clients { get; }
    Task Save();
}