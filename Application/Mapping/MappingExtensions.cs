using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mapping;

public static class MappingExtensions
{
    public static ServiceDto ToDto(this Service service)
    {
        return new ServiceDto
        {
            Id = service.Id,
            Name = service.Name,
            HourlyRate = service.HourlyRate,
            Description = service.Description
        };
    }

    public static For_RentDto ToDto(this For_Rent forRent)
    {
        return new For_RentDto
        {
            Id = forRent.Id,
            Name = forRent.Name,
            HourlyRate = forRent.HourlyRate,
            Amount = forRent.Amount,
            Description = forRent.Description
        };
    }

    public static CompanyDto ToDto(this Company company)
    {
        return new CompanyDto
        {
            Id = company.Id,
            Name = company.Name
        };
    }

    public static CustomerDto ToDto(this Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            CompanyId = customer.CompanyID,
            CompanyName = customer.company.Name,
            Adress = customer.Adress,
            DocumentCount = customer.customerDocuments.Count
        };
    }

    public static DepartmentDto ToDto(this Department department)
    {
        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            WorkTask = department.WorkTask,
            EmployeeCount = department.employees.Count
        };
    }

    public static EmployeeDto ToDto(this Employee employee)
    {
        return new EmployeeDto
        {
            Id = employee.Id,
            Description = employee.Description,
            RecruitmentDay = employee.RecrutmentDay,
            DepartmentId = employee.DepartmentId,
            DepartmentName = employee.department.Name
        };
    }

    public static ShiftDto ToDto(this Shift shift)
    {
        return new ShiftDto
        {
            Id = shift.Id,
            EmployeeId = shift.EmployeeId,
            PlannedStart = shift.PlannedStart,
            PlannedEnd = shift.PlannedEnd,
            ActualStart = shift.ActualStart,
            ActualEnd = shift.ActualEnd
        };
    }

    public static AbsenceDto ToDto(this LazyWorker absence)
    {
        return new AbsenceDto
        {
            Id = absence.Id,
            EmployeeId = absence.EmployeeId,
            StartDate = absence.StartDate,
            EndDate = absence.EndDate,
            Reason = absence.Reason.ToString()
        };
    }

    public static DocumentDto ToDto(this Document document)
    {
        return new DocumentDto
        {
            Id = document.Id,
            DocumentType = document.DOCUMENT_TYPE.ToString(),
            Date = document.Date,
            ServiceId = document.ServiceId,
            ServiceName = document.service.Name,
            ForRentId = document.For_RentId,
            ForRentName = document.for_Rent.Name,
            EmployeeId = document.EmployeeId,
            Hours = document.Hours,
            HourlyRate = document.HourlyRate,
            StartDate = document.StartDate,
            EndDate = document.EndDate
        };
    }

    public static CustomerComplaintDto ToDto(this CustomerComplaints complaint)
    {
        return new CustomerComplaintDto
        {
            Id = complaint.Id,
            CustomerId = complaint.CustomerId,
            Subject = complaint.Subject,
            Description = complaint.Description,
            IsReviewed = complaint.IsReviewed,
            CreatedAt = complaint.CreatedAt,
            Resolved = complaint.Resolved
        };
    }
}
