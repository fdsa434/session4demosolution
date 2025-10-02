using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.busl.DtoS.departmentdtos
{
    public class createddept
    {
        [Required(ErrorMessage ="name is req")]
        public string name { get; set; }
        [Required(ErrorMessage = "code is req")]

        public string code { get; set; }
        public string? description { get; set; }
    }
}
