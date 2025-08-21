using HR_Project.EmployeeBalances;
using HR_Project.EmployeeVacation;
using HR_Project.VacationBalances;
using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;

namespace HR_Project.Employees
{
    public class Employee :FullAuditedAggregateRoot<Guid>
    {
        

        public string firstName { get; set; }
        public string secondName { get; set; }
        public string Job_Title { get; set; }
        public string Department { get; set; }

        public virtual ICollection<VacationTypes> Vacations { get; set; } = new HashSet<VacationTypes>();
        public virtual ICollection<VacationRequest> Requests { get; set; } = new HashSet<VacationRequest>();
        public virtual ICollection<EmployeeBalance> Employees { get; set; } = new HashSet<EmployeeBalance>();

    }
}
