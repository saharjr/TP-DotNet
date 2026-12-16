using EmployeeManagement.Models;
using EmployeeWebAPI.Models;
using EmployeeWebAPI.Models.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentsController(
            IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }

        // GET : api/departments
        [HttpGet]
        public async Task<ActionResult> GetDepartments()
        {
            try
            {
                return Ok(
                    await departmentRepository.GetDepartments());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Error retrieving departments from database");
            }
        }

        // GET : api/departments/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Department>> GetDepartment(int id)
        {
            try
            {
                var result =
                    await departmentRepository.GetDepartment(id);

                if (result == null)
                {
                    return NotFound();
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Error retrieving department from database");
            }
        }
    }
}