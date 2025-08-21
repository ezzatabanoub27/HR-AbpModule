using HR_Project.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace HR_Project
{
    public class SeedingEmployeeData : IDataSeedContributor,ITransientDependency
    {

        private readonly IRepository<Employee,Guid> _empRepository;


        public SeedingEmployeeData(IRepository<Employee,Guid> empRepository)
        {
            _empRepository = empRepository;
        }
        public async Task SeedAsync(DataSeedContext context)
        {

            if(await _empRepository.GetCountAsync() <= 0)
            {
                await _empRepository.InsertAsync(
                    new Employee
                    {
                        firstName = "Ahmed",
                        secondName = "Sameh",
                        Department = "IT",
                        Job_Title = "Software Engineer",

                    },
                    autoSave :true
                );
                await _empRepository.InsertAsync(
                    new Employee
                    {
                        firstName = "Tamer",
                        secondName = "Mohamed",
                        Department = "IT",
                        Job_Title = "Software Engineer",

                    },
                    autoSave: true
                );
                await _empRepository.InsertAsync(
                   new Employee
                   {
                       firstName = "Osama",
                       secondName = "Sayed",
                       Department = "IT",
                       Job_Title = "Software Engineer",

                   },
                   autoSave: true
               );


            }
        }
    }
}
