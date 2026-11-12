using Domain.Entities;

namespace Application.Interfaces;

public interface IDocumentService
{
    Task CreateAsync(Document document);
    Task DeleteAsync(Document document);
    Task<List<Document>> GetAllAsync();
    Task<Document?> GetAsync(int id);
    Task UpdateAsync(Document document);
}