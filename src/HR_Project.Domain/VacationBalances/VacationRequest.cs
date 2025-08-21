using HR_Project.Employees;
using HR_Project.Vacations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace HR_Project.VacationBalances
{
    public class VacationRequest : FullAuditedAggregateRoot<Guid>
    {



        public string? Description { get; set; }

        public DateTime Start { get; set; }

        public DateTime End { get; set; }

        public int Duration => (End - Start).Days + 1;

        public VacationStatus Status { get; set; } = VacationStatus.Pending;

        //public DateTime CreateDate { get; set; }
        //public DateTime UpdateDate { get; set; }

        public Guid employeeId { get; set; }
        public virtual Employee Employee { get; set; }


       

    }
}
