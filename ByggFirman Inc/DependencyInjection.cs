using Application.Interfaces;
using Application.IRepository;
using Application.Services;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ByggFirman_Inc;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IEmployeeService, EmployeeService>();

        services.AddScoped<IShiftRepository, ShiftRepository>();
        services.AddScoped<IShiftService, ShiftService>();

        services.AddScoped<ILazyWorkerRepository, LazyWorkerRepository>();
        services.AddScoped<ILazyWorkerService, LazyWorkerService>();

        services.AddScoped<IInfoRepository, InfoRepository>();
        services.AddScoped<IInfoService, InfoService>();

        services.AddScoped<IImgRepository, ImgRepository>();
        services.AddScoped<IImgService, ImgService>();

        services.AddScoped<IFor_RentRepository, For_RentRepository>();
        services.AddScoped<IFor_RentService, For_RentService>();

        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddScoped<IServiceService, ServiceService>();

        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IDocumentService, DocumentService>();

        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IDepartmentService, DepartmentService>();

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerService, CustomerService>();

        services.AddScoped<ICustomerDocumentsRepository, CustomerDocumentsRepository>();
        services.AddScoped<ICustomerDocumentsService, CustomerDocumentsService>();

        services.AddScoped<ICustomerComplaintsRepository, CustomerComplaintsRepository>();
        services.AddScoped<ICustomerComplaintsService, CustomerComplaintsService>();
        
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<ICompanyService, CompanyService>();

        return services;
    }
}
