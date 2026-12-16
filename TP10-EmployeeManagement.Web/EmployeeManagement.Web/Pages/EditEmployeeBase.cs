using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class EditEmployeeBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService
        { get; set; } = default!;

        [Inject]
        public IDepartmentService DepartmentService
        { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager
        { get; set; } = default!;

        [Parameter]
        public int Id { get; set; }

        public Employee? Employee { get; set; }

        public List<Department> Departments { get; set; }
            = new List<Department>();

        public int DepartmentId { get; set; }

        public bool Loading { get; set; } = true;

        public bool Saving { get; set; }

        public string? Error { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                Employee =
                    await EmployeeService.GetEmployee(Id);

                Departments =
                    (await DepartmentService.GetDepartments())
                    .ToList();

                DepartmentId =
                    Employee?.Department?.DepartmentId ?? 0;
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

        protected async Task HandleValidSubmit()
        {
            if (Employee == null || Saving)
            {
                return;
            }

            Error = null;

            if (string.IsNullOrWhiteSpace(Employee.FirstName)
                || string.IsNullOrWhiteSpace(Employee.LastName)
                || string.IsNullOrWhiteSpace(Employee.Email))
            {
                Error = "Veuillez remplir tous les champs.";
                return;
            }

            var department = Departments.FirstOrDefault(
                d => d.DepartmentId == DepartmentId);

            if (department == null)
            {
                Error = "Veuillez sélectionner un département.";
                return;
            }

            Saving = true;

            try
            {
                Employee.Department = department;

                await EmployeeService.UpdateEmployee(Employee);

                NavigationManager.NavigateTo("/EmployeeList");
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
            finally
            {
                Saving = false;
            }
        }
    }
}