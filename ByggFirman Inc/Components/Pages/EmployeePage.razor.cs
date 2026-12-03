using Application.Services;
using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Identity.Client.NativeInterop;
using System.ComponentModel.DataAnnotations;

namespace ByggFirman_Inc.Components.Pages
{
    public partial class EmployeePage
    {
        private ApplicationUser? currentUser;
        private Employee? employee;
        private readonly List<Shift> shifts = [];
        private readonly List<CustomerRow> customerRows = [];
        private readonly List<Service> availableServices = [];
        private readonly List<For_Rent> availableProducts = [];
        private bool isScheduleVisible = false;
        private bool isOfferFormVisible = false;
        private string selectedOfferType = "Service";
        private int selectedOfferItemId;
        private int selectedOfferCustomerId;
        private DateTime offerStartDate = DateTime.Today;
        private DateTime offerEndDate = DateTime.Today;
        private string offerFormMessage = string.Empty;
        private bool offerSubmitSucceeded;
        private bool isCustomerListVisible = false;
        private const int CustomerPageSize = 5;
        private int customerCurrentPage = 1;
        private DateTime currentMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
        private int CustomerPageCount => Math.Max(1, (int)Math.Ceiling(customerRows.Count / (double)CustomerPageSize));

        private sealed record CustomerRow(int Id, string Name, string UserName, string Email, string CompanyName, string Address);
        private readonly string[] dayNames = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

        protected override async Task OnInitializedAsync()
        {
            var authenticationState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var principal = authenticationState.User;

            if (principal.Identity?.IsAuthenticated == true)
            {
                await using var scope = ScopeFactory.CreateAsyncScope();
                var userManager = scope.ServiceProvider
                    .GetRequiredService<UserManager<ApplicationUser>>();

                currentUser = await userManager.GetUserAsync(principal);

                if (currentUser is not null)
                {
                    employee = await EmployeeService.GetEmployeeByAspNetUserIdAsync(currentUser.Id);

                    if (employee is not null)
                    {
                        var employeeShifts = await ShiftService.GetShiftsByEmployeeIdAsync(employee.Id);
                        shifts.Clear();
                        shifts.AddRange(employeeShifts);
                    }

                    var customers = await CustomerService.GetAllAsync();
                    var companies = await CompanyService.GetAllAsync();
                    var companyNames = companies.ToDictionary(company => company.Id, company => company.Name);

                    customerRows.Clear();
                    foreach (var customer in customers)
                    {
                        var customerUser = await userManager.FindByIdAsync(customer.AspNetUser_Id);
                        companyNames.TryGetValue(customer.CompanyID, out var companyName);
                        customerRows.Add(new CustomerRow(
                            customer.Id,
                            customerUser?.FullName ?? string.Empty,
                            customerUser?.UserName ?? customer.AspNetUser_Id,
                            customerUser?.Email ?? string.Empty,
                            companyName ?? string.Empty,
                            customer.Adress));
                    }

                    customerRows.Sort((left, right) => string.Compare(left.Name, right.Name, StringComparison.OrdinalIgnoreCase));

                    availableServices.Clear();
                    availableServices.AddRange(await ServiceService.GetAllServicesAsync());

                    availableProducts.Clear();
                    availableProducts.AddRange(await ForRentService.GetAllFor_RentAsync());
                }
            }
        }

        private IEnumerable<DateTime> GetCalendarDays()
        {
            var firstDay = currentMonth;
            var mondayOffset = ((int)firstDay.DayOfWeek + 6) % 7;
            var gridStart = firstDay.AddDays(-mondayOffset);

            for (var i = 0; i < 42; i++)
            {
                yield return gridStart.AddDays(i);
            }
        }

        private IEnumerable<Shift> GetShiftsForDay(DateTime day)
        {
            return shifts.Where(shift =>
                shift.PlannedStart.Date == day.Date);
        }

        private Shift? GetTodaysShift()
        {
            return shifts.FirstOrDefault(shift =>
                shift.PlannedStart.Date == DateTime.Today);
        }

        private static bool HasClockedIn(Shift shift)
        {
            return shift.ActualStart != default;
        }

        private static bool HasClockedOut(Shift shift)
        {
            return shift.ActualEnd != default;
        }


        //CHEKING IF SUER IS CLOCKED IN OR OUT AND SAVECHANGES

        private async Task ClockInAsync()
        {
            if (employee is null)
            {
                return;
            }

            var todaysShift = GetTodaysShift();
            if (todaysShift is null)
            {
                var now = DateTime.Now;
                todaysShift = new Shift
                {
                    EmployeeId = employee.Id,
                    PlannedStart = now,
                    PlannedEnd = now,
                    ActualStart = now
                };

                await ShiftService.CreateAsync(todaysShift);
                shifts.Add(todaysShift);
            }
            else if (!HasClockedIn(todaysShift))
            {
                todaysShift.ActualStart = DateTime.Now;
                await ShiftService.UpdateAsync(todaysShift);
            }
        }

        private async Task ClockOutAsync()
        {
            var todaysShift = GetTodaysShift();
            if (todaysShift is null || !HasClockedIn(todaysShift) || HasClockedOut(todaysShift))
            {
                return;
            }

            todaysShift.ActualEnd = DateTime.Now;
            await ShiftService.UpdateAsync(todaysShift);
        }


        //MOVING ABOUT INSIDE THE CALENDER  

        private IEnumerable<DateTime> GetWorkingDaysInMonth()
        {
            return shifts
                .Where(shift => shift.PlannedStart.Year == currentMonth.Year &&
                                shift.PlannedStart.Month == currentMonth.Month)
                .Select(shift => shift.PlannedStart.Date)
                .Distinct()
                .OrderBy(date => date);
        }

        private void PreviousMonth()
        {
            currentMonth = currentMonth.AddMonths(-1);
        }

        private void NextMonth()
        {
            currentMonth = currentMonth.AddMonths(1);
        }

        private void GoToToday()
        {
            currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        }


        //TOGGLE THE VIEWS

        private void ToggleSchedule()
        {
            isScheduleVisible = !isScheduleVisible;
        }

        private void ToggleCustomers()
        {
            isCustomerListVisible = !isCustomerListVisible;
            customerCurrentPage = 1;
        }

        private void ToggleOfferForm()
        {
            isOfferFormVisible = !isOfferFormVisible;

            if (!isOfferFormVisible)
            {
                ResetOfferForm();
                offerFormMessage = string.Empty;
                offerSubmitSucceeded = false;
            }
        }

        //private void OnOfferTypeChanged(ChangeEventArgs args)
        //{
        //    selectedOfferType = args.Value?.ToString() ?? "Service";
        //    selectedOfferItemId = 0;
        //    offerFormMessage = string.Empty;
        //}

        private sealed class OfferInputModel
        {
            [Range(1, int.MaxValue, ErrorMessage = "Select a customer.")]
            public int CustomerId { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "Select a service or product.")]
            public int ItemId { get; set; }

            [Required]
            public string OfferType { get; set; } = "Service";

            [Required]
            public DateTime? StartDate { get; set; } = DateTime.Today;

            [Required]
            public DateTime? EndDate { get; set; } = DateTime.Today;
        }

        private OfferInputModel Input { get; } = new();


        //FORMS VALIDATION

        private async Task SubmitOfferAsync()
        {
            offerSubmitSucceeded = false;

            if (employee is null)
            {
                offerFormMessage = "An employee is required to submit an offer.";
                return;
            }
            
            var customerId = Input.CustomerId;
            var itemId = Input.ItemId;
            var offerType = Input.OfferType;
            var startDate = Input.StartDate!.Value;
            var endDate = Input.EndDate!.Value;

            if (endDate < startDate)
            {
                offerFormMessage = "End date cannot be before start date.";
                return;
            }

            decimal hourlyRate;
            var serviceId = 0;
            var productId = 0;

            if (offerType == "Service")
            {
                var selectedService = availableServices
                    .FirstOrDefault(item => item.Id == itemId);

                if (selectedService is null)
                {
                    offerFormMessage = "The selected service is invalid.";
                    return;
                }

                serviceId = selectedService.Id;
                hourlyRate = selectedService.HourlyRate;
            }
            else
            {
                var selectedProduct = availableProducts
                    .FirstOrDefault(item => item.Id == itemId);

                if (selectedProduct is null)
                {
                    offerFormMessage = "The selected product is invalid.";
                    return;
                }

                productId = selectedProduct.Id;
                hourlyRate = selectedProduct.HourlyRate;
            }

            var duration = endDate.AddDays(1).Date - startDate.Date;
            var hours = (decimal)(duration.TotalHours > 0
                ? duration.TotalHours
                : 24);
            if (serviceId == 0) 
            {
                var document = new Document
                {
                    DOCUMENT_TYPE = DOCUMENT_TYPE.Offer,
                    Date = DateTime.Now,
                    For_RentId = productId,
                    EmployeeId = employee.Id,
                    Hours = hours,
                    HourlyRate = hourlyRate,
                    StartDate = startDate,
                    EndDate = endDate
                };
                await DocumentService.CreateAsync(document);
            }
            else{
                var document = new Document
                {
                    DOCUMENT_TYPE = DOCUMENT_TYPE.Offer,
                    Date = DateTime.Now,
                    ServiceId = serviceId,
                    EmployeeId = employee.Id,
                    Hours = hours,
                    HourlyRate = hourlyRate,
                    StartDate = startDate,
                    EndDate = endDate
                };
                await DocumentService.CreateAsync(document);
            }


            var savedDocument = (await DocumentService.GetAllAsync())
                .Where(item => item.EmployeeId == employee.Id &&
                               item.StartDate == startDate &&
                               item.EndDate == endDate &&
                               item.DOCUMENT_TYPE == DOCUMENT_TYPE.Offer)
                .OrderByDescending(item => item.Id)
                .FirstOrDefault();

            if (savedDocument is not null)
            {
                await CustomerDocumentsService.CreateAsync(new CustomerDocuments
                {
                    CustomerId = customerId,
                    DocumentId = savedDocument.Id
                });
            }

            offerSubmitSucceeded = true;
            offerFormMessage = "Offer submitted and saved successfully.";

            ResetOfferForm();
            isOfferFormVisible = false;
        }

        private void ResetOfferForm()
        {
            Input.CustomerId = 0;
            Input.ItemId = 0;
            Input.OfferType = "Service";
            Input.StartDate = DateTime.Today;
            Input.EndDate = DateTime.Today;
        }


        //PAGINATION

        private IEnumerable<CustomerRow> GetCurrentCustomerPage()
        {
            return customerRows
                .Skip((customerCurrentPage - 1) * CustomerPageSize)
                .Take(CustomerPageSize);
        }

        private void PreviousCustomerPage()
        {
            if (customerCurrentPage > 1)
            {
                customerCurrentPage--;
            }
        }

        private void NextCustomerPage()
        {
            if (customerCurrentPage < CustomerPageCount)
            {
                customerCurrentPage++;
            }
        }

        private void GoToCustomerPage(int pageNumber)
        {
            customerCurrentPage = Math.Clamp(pageNumber, 1, CustomerPageCount);
        }
    }
}
