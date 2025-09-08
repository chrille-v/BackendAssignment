namespace BackendAssignment.Services
{
    public interface IService<T> where T : class
    {
        public Task<T> PostAsync(T model);
        public Task<List<T>> GetAllAsync();
        public Task<IQueryable> GetByNameAsync(string name);
        public Task<T> PutAsync(int id, T model);
        public Task<bool> DeleteAsync(int id);
    }
}
