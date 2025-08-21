using AutoMapper;
using HR_Project.Vacations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Project.Mapping
{
    public class VacationMapping:Profile
    {

        public VacationMapping()
        {
            CreateMap<Vacation, VacationDto>();
            CreateMap<CreateUpdateVacationDto, Vacation>();

        }
    }
}
