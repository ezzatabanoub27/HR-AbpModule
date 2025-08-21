using AutoMapper.Internal.Mappers;
using HR_Project.Employees;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HR_Project.Web.Pages.Employees
{
    public class UpdateModalModel : HR_ProjectPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet =true)]
        public Guid id { get; set; }

        [BindProperty]
        public CreateUpdateEmployeeDto Updated { get; set; }


        private readonly IEmployeeService _employeeService;
        public UpdateModalModel(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }


        public async Task OnGet()
        {
             var updateEmployee = await _employeeService.GetEmployee(id);
            Updated = ObjectMapper.Map<EmployeeDto, CreateUpdateEmployeeDto>(updateEmployee);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _employeeService.UpdateEmployeeAsync(id,Updated);
            return NoContent();
        }
    }
}
