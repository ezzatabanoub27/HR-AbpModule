using HR_Project.Vacations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace HR_Project.Employees
{
    public class CreateUpdateEmployeeDto :EntityDto
    {
        [Required]
        [MaxLength(EmployeeConsts.MaxFistNameLength ,ErrorMessage ="Name Can't be more Than 64 char")]
        [MinLength(EmployeeConsts.MinFirstNameLength,ErrorMessage ="Name Can't be Less Than 3 char")]
        public string firstName { get; set; }
        [Required]
        [MaxLength(EmployeeConsts.MaxSecondNameLength, ErrorMessage = "Name Can't be more Than 64 char")]
        [MinLength(EmployeeConsts.MinSecondNameLength, ErrorMessage = "Name Can't be Less Than 3 char")]
        public string secondName { get; set; }
        [Required]
        [MaxLength(20)]
        public string Job_Title { get; set; }
        [Required]
        [MaxLength(20)]
        public string Department { get; set; }






        //public DateTime VacationBalancesCreateDate { get; set; }
        //public DateTime VacationBalancesUpdateDate { get; set; }

    }
}
