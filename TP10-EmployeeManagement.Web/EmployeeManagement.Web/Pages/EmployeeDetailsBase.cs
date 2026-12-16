using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class EmployeeDetailsBase : ComponentBase
    {
        public Employee? Employee { get; set; }

        [Inject]
        public IEmployeeService EmployeeService
        { get; set; } = default!;

        [Parameter]
        public int Id { get; set; } = 1;

        public bool Loading { get; set; } = true;

        public string? Error { get; set; }

        protected override async Task OnParametersSetAsync()
        {
            Loading = true;
            Error = null;
            Employee = null;

            try
            {
                Employee = await EmployeeService.GetEmployee(Id);
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
            finally
            {
                Loading = false;
            }
        }
    }
}