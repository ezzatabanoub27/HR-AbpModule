using HR_Project.Vacations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace HR_Project.EmployeeVavcation
{
    public class EmployeeVacationDto:EntityDto
    {
        public Guid EmployeeId { get; set; }
        public Guid VacationId { get; set; }

        public string EmployeefirstName { get; set; }

        public string EmployeesecondName { get; set; }
        public string EmployeeDepartment { get; set; }

        public string EmployeeJob_Title { get; set; }



        public DateTime VacationStart { get; set; }
        public DateTime VacationEnd { get; set; }
        public int VacationDuration { get; set; }
        public VacationStatus VacationStatus { get; set; }
        public VacationType VacationType { get; set; }

        //public override object[] GetKeys()
        //{
        //    return new object[] { EmployeeId, VacationId };
        //}




    }
}
