using demo.busl.DtoS.departmentdtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.busl.servises.departmentservices
{
   public interface idepartmentservice
    {
        public IEnumerable<gettalldtos> getallservice();
        public departdetailsbyid getdetails(int id);
        public int adddept(createddept d);
        public int updatedept(updateddepartment d);
        public int deletedept(int id);
    }
}
