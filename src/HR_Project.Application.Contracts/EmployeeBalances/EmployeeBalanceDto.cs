using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace HR_Project.EmployeeBalances
{
    public class EmployeeBalanceDto:EntityDto<Guid>
    {
        public Guid EmployeeId { get; set; }

        public string EmployeeName { get; set; }
        public string BalanceType { get; set; }
        public int TotalDays { get; set; } = 10;
        public int UsedDays { get; set; }
        public int RemainingDays { get; set; }
    }
}
