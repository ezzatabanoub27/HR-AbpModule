using HR_Project.Vacations;

//using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using System.Web.Mvc;
using Microsoft.AspNetCore.Mvc;

//using System.Web.Mvc;
using Volo.Abp.Application.Dtos;

namespace HR_Project.EmployeeVavcation
{
    public class CreateUpdateEmployeeVacationDto:EntityDto
    {
        [Required]
        [HiddenInput(DisplayValue =false)]
        public Guid EmployeeId { get; set; }
        [Required]

        public VacationType Type { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime Start { get; set; }
        [Required]
        [DataType(DataType.Date)]

        public DateTime End { get; set; }


       
        //public VacationStatus Status { get; set; } = VacationStatus.Pending;

       


    }
}
