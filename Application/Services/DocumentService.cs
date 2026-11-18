using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _repository;

    public DocumentService(IDocumentRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Document>> GetAllAsync() => _repository.GetAllAsync();
    public Task<Document?> GetAsync(int id) => _repository.GetByIdAsync(id);
    public Task CreateAsync(Document document) => _repository.CreateAsync(document);
    public Task UpdateAsync(Document document) => _repository.UpdateAsync(document);
    public Task DeleteAsync(Document document) => _repository.DeleteAsync(document);
}
