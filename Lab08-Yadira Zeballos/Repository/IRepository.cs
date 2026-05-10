namespace Lab08_Yadira_Zeballos.Repository.Implements;

public interface IRepository<T> where T : class
{
    IQueryable<T> GetAll();
    Task<T> GetById(int id);
    Task Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}