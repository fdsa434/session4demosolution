using demo.ml.models.departmentmodels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.ml.reposatory.departmenrepo
{
    public interface idepartmentrepo
    {
        public IEnumerable<Department> getall();
        public Department getabyid(int id);
        public int update(Department dept);
        public int add(Department dept);
        public int delete(int id);




    }
}
