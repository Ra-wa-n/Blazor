namespace Blazor_Lab3.Services
{
    public interface IService<T> where T : class
    {
        Task<List<T>> GetAll();
        Task< T >Get(int id);
        Task Put(int id , T entity);
    }
}
