using AutoMapper;
using HR_Project.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Project.Mapping
{
    public class EmployeeProfile :Profile
    {
        public EmployeeProfile() 
        {
            CreateMap<Employee, EmployeeDto>();
            CreateMap<CreateUpdateEmployeeDto, Employee>();
            CreateMap<EmployeeDto, CreateUpdateEmployeeDto>();
            
        
        
        
        }

    }
}
