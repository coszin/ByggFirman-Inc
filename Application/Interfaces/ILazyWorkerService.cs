using Domain.Entities;

namespace Application.Interfaces
{
    public interface ILazyWorkerService
    {
        Task CreateAsync(LazyWorker lazyWorker);
        Task<LazyWorker> UpdateAsync(LazyWorker lazyWorker);
        Task<bool> DeleteAsync(int id);
        Task<LazyWorker> GetlazyWorkerByEmployeeAsync(Employee employee);
        Task<IEnumerable<LazyWorker>> GetAllLazyWorkersAsync();
    }
}