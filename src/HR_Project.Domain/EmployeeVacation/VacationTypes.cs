using HR_Project.Employees;
using HR_Project.Vacations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace HR_Project.EmployeeVacation
{
    public class VacationTypes :Entity
    {
        public Guid EmployeeId { get; set; }
        public Guid VacationId { get; set; }
     
        public virtual Employee Employee { get; set; }

        public virtual Vacation Vacation { get; set; }

        public override object[] GetKeys()
        {
            return new object[] { EmployeeId, VacationId };
        }

    }
}
