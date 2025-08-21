using HR_Project.EmployeeVacation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace HR_Project.Vacations
{
    public class Vacation:FullAuditedAggregateRoot<Guid>
    {

        public string? Description { get; set; }

        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        public int Duration => (End - Start).Days + 1;
        public VacationStatus Status { get; set; } = VacationStatus.Pending;





        public VacationType Type { get; set; }


        public virtual ICollection<VacationTypes> Employees { get; set; }=new HashSet<VacationTypes>();






        

    }
}
