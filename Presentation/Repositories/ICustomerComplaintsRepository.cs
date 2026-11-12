namespace Infrastructure.Repositories
{
    public interface ICustomerComplaintsRepository
    {
        Task CreateAsync(CustomerComplaint customerComplaint);
    }
}