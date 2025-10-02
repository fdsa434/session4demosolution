using demo.ml.models.departmentmodels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.busl.DtoS.departmentdtos
{
   public class departdetailsbyid
    {
        public departdetailsbyid(Department d)
        {
            id = d.id;
            name = d.name;
            code = d.code;
            description = d.description;
            createdby = d.createdby;
            createdon = DateOnly.FromDateTime(d.createdon);
            modifiedon= DateOnly.FromDateTime(d.modifiedon);
            lastmodifedby = d.lastmodifedby;
        }
        public int id { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public string? description { get; set; }
        
        public DateOnly createdon { get; set; }
        public DateOnly modifiedon { get; set; }
        public int createdby { get; set; }
        public bool isdeleted { get; set; }
        public int lastmodifedby { get; set; }
    }
}
