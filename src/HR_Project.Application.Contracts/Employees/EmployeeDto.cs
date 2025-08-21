using HR_Project.EmployeeVacation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace HR_Project.Employees
{
    public class EmployeeDto :EntityDto<Guid>
    {
        public string firstName { get; set; }
        public string secondName { get; set; }
        public string Job_Title { get; set; }
        public string Department { get; set; }


        //public DateTime VacationBalancesCreateDate { get; set; }
        //public DateTime VacationBalancesUpdateDate { get; set; }








    }
}
