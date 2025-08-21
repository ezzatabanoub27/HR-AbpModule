using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace HR_Project.Vacations
{
    public class CreateUpdateVacationDto : EntityDto
    {
        [Required]
        [MaxLength(64)]
        public string Name { get; set; }

        public string? Description { get; set; }
        [Required]
        public VacationType Type { get; set; }

        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        [Range(1, 365)]
        public int Duration { get; set; }
        

    }
}
