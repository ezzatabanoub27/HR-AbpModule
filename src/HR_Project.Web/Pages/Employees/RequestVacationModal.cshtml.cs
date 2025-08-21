using HR_Project.EmployeeVacation;
using HR_Project.EmployeeVavcation;
using HR_Project.VacationBalances;
using HR_Project.Vacations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

using System.Threading.Tasks;
using System.Web.Mvc;
using Volo.Abp.Domain.Repositories;

namespace HR_Project.Web.Pages.Employees
{
    public class RequestVacationModalModel : HR_ProjectPageModel
    {
        [BindProperty]
        public CreateUpdateEmployeeVacationDto Request { get; set; }

        private readonly IEmployeeVacationService _vacationRequest;

        public RequestVacationModalModel(IEmployeeVacationService vacationRequest)
        {
            _vacationRequest = vacationRequest;
        }


        public void OnGet(Guid employeeId)
        {
            Request = new CreateUpdateEmployeeVacationDto
            {
                EmployeeId = employeeId
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            await _vacationRequest.RequestVacationAsync(Request);
            return NoContent();
        }



      
    }
}
