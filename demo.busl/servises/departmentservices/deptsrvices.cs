using demo.busl.DtoS.departmentdtos;
using demo.busl.factory.deptfactory;
using demo.ml.models.departmentmodels;
using demo.ml.reposatory.departmenrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.busl.servises.departmentservices
{
    public class deptsrvices:idepartmentservice
    {
        private readonly idepartmentrepo r;
        public deptsrvices(idepartmentrepo _r)
        {
            r= _r;
        }
        public IEnumerable<gettalldtos> getallservice()
        {
            var res = r.getall();
           
            if (res != null)
            {
                var returnres = res.Select(d=>new gettalldtos
                {
                    id=d.id,
                    name=d.name,
                    code=d.code,
                    description=d.description
                });
                return returnres;
            }
            else
            {
                return null;
            }
        }
        public departdetailsbyid getdetails(int id)
        {
            var res = r.getabyid(id);
            var returndata = res.todepbyid();
            return returndata;
            
        }
        public int adddept( createddept d)
        {
            var added = d.addeddept();
            var res = r.add(added);
            return res;
        }
        public int updatedept(updateddepartment d)
        {
            var res = d.updated();
            return r.update(res);
        }
        public int deletedept(int id)
        {
            return r.delete(id);
        }


    }
}
