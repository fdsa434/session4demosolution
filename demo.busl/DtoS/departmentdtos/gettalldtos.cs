using demo.busl.servises.departmentservices;
using demo.ml.models.departmentmodels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.busl.DtoS.departmentdtos
{
    public class gettalldtos
    {
       
        public int id { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public string? description { get; set; }
    }
}
