using demo.busl.DtoS.departmentdtos;
using demo.ml.models.departmentmodels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.busl.factory.deptfactory
{
    public static class departfactory
    {
        public static departdetailsbyid todepbyid(this Department d)
        {
            return new departdetailsbyid(d);
        }
        public static Department addeddept(this createddept d)
        {
            return new Department()
            {
                name = d.name,
                code = d.code,
                description = d.description,
                lastmodifedby=1,
                createdon=DateTime.Now,
                createdby=1,
                modifiedon=DateTime.Now
                

            };
        }


        public static Department updated(this updateddepartment d)
        {
            return new Department()
            {
                id = d.id,
                name = d.name,
                code = d.code,
                description = d.description,
                lastmodifedby =1,
                createdon=DateTime.Now
                

            };
        }


    }
}
