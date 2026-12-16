using EmployeeManagement.Models;
using EmployeeWebAPI.Models;

namespace EmployeeWebAPI.Models.Repositories
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetDepartments();

        Task<Department?> GetDepartment(int departmentId);
    }
}