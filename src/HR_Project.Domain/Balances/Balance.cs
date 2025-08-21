using HR_Project.EmployeeBalances;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace HR_Project.Balances
{
    public class Balance:Entity<Guid>
    {

        public string Type { get; set; }
        public int TotalDays { get; set; } = 10;

        public ICollection<EmployeeBalance> Balances { get; set; } = new HashSet<EmployeeBalance>();



    }
}
