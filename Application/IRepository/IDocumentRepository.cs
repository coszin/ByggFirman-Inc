using Domain.Entities;

namespace Application.IRepository;

public interface IDocumentRepository
{
    Task CreateAsync(Document document);
    Task DeleteAsync(Document document);
    Task<List<Document>> GetAllAsync();
    Task<Document?> GetByIdAsync(int id);
    Task SaveChangesAsync();
    Task UpdateAsync(Document document);
}