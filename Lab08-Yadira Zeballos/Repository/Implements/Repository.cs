using Lab08_Yadira_Zeballos.Models;
using Lab08_Yadira_Zeballos.Repository.Implements;
using Microsoft.EntityFrameworkCore;

namespace Lab08_Yadira_Zeballos.Repositories.Interfaces;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly LinqExampleContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(LinqExampleContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public IQueryable<T> GetAll()
    {
        return _dbSet;
    }

    public async Task<T> GetById(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task Add(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }
}