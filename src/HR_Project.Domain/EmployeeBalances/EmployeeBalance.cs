using HR_Project.Balances;
using HR_Project.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace HR_Project.EmployeeBalances
{
    public class EmployeeBalance:Entity<Guid>
    {

        public Guid EmployeeId { get; set; }

        public Guid BalanceId { get; set; }
        public virtual Employee Employee { get; set; }

        public virtual Balance Balance { get; set; }
        public int RemainingDays { get; set; }

    }
}
