using demo.ml.context;
using demo.ml.models.departmentmodels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.ml.reposatory.departmenrepo
{
    public class departmentrepo : idepartmentrepo
    {
        private readonly companycontext _c;
        public departmentrepo(companycontext c)
        {
            _c = c;
        }
        public int add(Department dept)
        {
          _c.departments.Add(dept);
            return _c.SaveChanges();
        }

        public int delete(int id)
        {
            var res = _c.departments.Find(id);
            _c.departments.Remove(res);
            return _c.SaveChanges();

        }

        public Department getabyid(int id)
        {
            var res= _c.departments.Find(id);
            return res;

        }

        public IEnumerable<Department> getall()
        {
          
                return _c.departments.ToList();
            
           

        }

        public int update(Department dept)
        {

            var res = _c.departments.Update(dept);
            return _c.SaveChanges();


        }
    }
}
