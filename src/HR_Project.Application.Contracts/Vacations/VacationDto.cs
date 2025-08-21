using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace HR_Project.Vacations
{
    public class VacationDto:EntityDto<Guid>
    {
        public string Name { get; set; }

        public string? Description { get; set; }

        public VacationType Type { get; set; }



    }
}
