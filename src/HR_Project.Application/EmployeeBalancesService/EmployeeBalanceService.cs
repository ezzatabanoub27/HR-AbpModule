using HR_Project.EmployeeBalances;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace HR_Project.EmployeeBalancesService
{
    public class EmployeeBalanceService : ApplicationService, IEmployeeBalanceService
    {
        private readonly IRepository<EmployeeBalance,Guid> _employeeBalanceRepo;

        public EmployeeBalanceService(IRepository<EmployeeBalance,Guid> employeeBalanceRepo)
        {
            _employeeBalanceRepo = employeeBalanceRepo;
        }

        public override bool Equals(object? obj)
        {
            return obj is EmployeeBalanceService service &&
                   EqualityComparer<IRepository<EmployeeBalance>>.Default.Equals(_employeeBalanceRepo, service._employeeBalanceRepo);
        }

        public async Task<List<EmployeeBalanceDto>> GetAllEmployeeBalancesAsync()
        {
            var queryable = await _employeeBalanceRepo.WithDetailsAsync(eb => eb.Employee, eb => eb.Balance);
            var balances = await queryable.ToListAsync();

            return balances.Select(eb => new EmployeeBalanceDto
            {
                EmployeeId = eb.EmployeeId,
                EmployeeName = eb.Employee?.firstName +" "+ eb.Employee?.secondName,
                BalanceType = eb.Balance?.Type,
                RemainingDays = eb.RemainingDays
                
            }).ToList();
        }




        public async Task<PagedResultDto<EmployeeBalanceDto>> GetListAsync(Guid employeeId)
        {
            var balances = await _employeeBalanceRepo
        .GetListAsync(eb => eb.EmployeeId == employeeId, includeDetails: true);

            var dtoList = balances.Select(eb => new EmployeeBalanceDto
            {
                BalanceType = eb.Balance?.Type,
                RemainingDays = eb.RemainingDays
            }).ToList();

            return new PagedResultDto<EmployeeBalanceDto>(
                dtoList.Count,
                dtoList
            );
        }
    }
}

