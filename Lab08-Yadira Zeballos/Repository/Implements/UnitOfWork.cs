using Lab08_Yadira_Zeballos.Models;
using Lab08_Yadira_Zeballos.Repositories.Implements;
using Lab08_Yadira_Zeballos.Repository.Implements;

namespace Lab08_Yadira_Zeballos.Repositories.Interfaces;

public class UnitOfWork : IUnitOfWork
{
        private readonly LinqExampleContext _context;
    
        public UnitOfWork(LinqExampleContext context)
        {
            _context = context;
        }
    
        public IRepository<T> Repository<T>() where T : class
        {
            return new Repository<T>(_context);
        }
    
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public IRepository<Client> Clients { get; }
        public Task Save()
        {
            throw new NotImplementedException();
        }
}