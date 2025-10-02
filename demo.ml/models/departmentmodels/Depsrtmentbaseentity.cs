using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.ml.models.departmentmodels
{
    public class Depsrtmentbaseentity
    {
        public int id;
        public DateTime createdon { get; set; } = DateTime.Now;
        public DateTime modifiedon { get; set; } = DateTime.Now;
        public int createdby { get; set; }
        public bool isdeleted { get; set; }
         public int lastmodifedby { get; set; }


    }
}
