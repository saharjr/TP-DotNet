using EmployeeManagement.Models;
using System.Net.Http.Json;

namespace EmployeeManagement.Web.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly HttpClient httpClient;

        public EmployeeService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            return await httpClient
                .GetFromJsonAsync<Employee[]>("api/employees")
                ?? Array.Empty<Employee>();
        }

        public async Task<Employee?> GetEmployee(int id)
        {
            return await httpClient
                .GetFromJsonAsync<Employee>($"api/employees/{id}");
        }

        public async Task UpdateEmployee(Employee employee)
        {
            var response = await httpClient.PutAsJsonAsync(
                $"api/employees/{employee.EmployeeId}",
                employee);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content
                    .ReadAsStringAsync();

                throw new Exception(error);
            }
        }
    }
}