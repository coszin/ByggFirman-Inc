using Domain.Entities;

namespace Infrastructure.Repositories
{
    public interface ILazyWorkerRepository
    {
        Task CreateAsync(LazyWorker lazyWorker);
        Task<LazyWorker> UpdateAsync(LazyWorker lazyWorker);
        Task<bool> DeleteAsync(int id);
        Task<LazyWorker> GetlazyWorkerByEmployeeAsync(Employee employee);
        Task<IEnumerable<LazyWorker>> GetAllLazyWorkersAsync();
    }
}