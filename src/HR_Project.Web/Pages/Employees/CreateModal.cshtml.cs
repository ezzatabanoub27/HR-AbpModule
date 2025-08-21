using HR_Project.Employees;
using HR_Project.EmployeeVavcation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace HR_Project.Web.Pages.Employees
{
    public class CreateModalModel : HR_ProjectPageModel
    {
        [BindProperty]
        public CreateUpdateEmployeeDto Employee { get; set; }

        private readonly IEmployeeService _empService;
        public CreateModalModel(EmployeeService employeeService)
        {
            _empService = employeeService;
        }

        public void OnGet()
        {

            Employee = new CreateUpdateEmployeeDto();

        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _empService.CreateEmployeeAsync(Employee);
            return NoContent();






        }

    }
}
