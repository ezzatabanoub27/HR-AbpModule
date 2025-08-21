using AutoMapper;
using HR_Project.EmployeeVacation;
using HR_Project.EmployeeVavcation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Project.Mapping
{
    public class EmployeeVacationProfile :Profile
    {

        public EmployeeVacationProfile()
        {
            CreateMap<VacationTypes, EmployeeVacationDto>();
            CreateMap<CreateUpdateEmployeeVacationDto, VacationTypes>();
        }
    }
}
