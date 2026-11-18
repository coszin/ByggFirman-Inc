using Application.CreateDTO;
using Application.DTOs;
using Domain.Entities;

namespace Application.Services;

public interface IFor_RentService
{
    Task CreateAsync(CreateFor_RentDto dto);
    Task<For_RentDto> UpdateAsync(For_RentDto dto);
    Task<bool> DeleteAsync(int id);
    Task<For_RentDto> GetFor_RentByIdAsync(int id);
    Task<IEnumerable<For_RentDto>> GetAllFor_RentAsync();
}