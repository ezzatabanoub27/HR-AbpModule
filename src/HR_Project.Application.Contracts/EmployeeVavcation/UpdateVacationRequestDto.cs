using HR_Project.Vacations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Project.EmployeeVavcation
{
    public class UpdateVacationRequestDto
    {
        public Guid VacationId { get; set; }
        public VacationType Type { get; set; }
        public string? Description { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
