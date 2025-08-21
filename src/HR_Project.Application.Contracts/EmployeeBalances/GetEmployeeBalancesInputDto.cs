using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace HR_Project.EmployeeBalances
{
    public class GetEmployeeBalancesInputDto:PagedAndSortedResultRequestDto
    {

        public Guid? EmployeeId { get; set; } 
        public string? BalanceType { get; set; }
    }
}
