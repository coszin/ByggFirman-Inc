using Domain.Entities;

namespace Infrastructure.Repositories
{
    public interface IImgRepository
    {
        Task CreateAsync(Img img);
        Task<Img> UpdateAsync(Img img);
        Task<bool> DeleteAsync(int id);
        Task<Img> GetImgByIdAsync(int id);
        Task<IEnumerable<Img>> GetAllImgAsync();
        
    }
}