using demo.ml.models.departmentmodels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.ml.context
{
   public class companycontext:DbContext
    {
        public companycontext(DbContextOptions<companycontext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder b)
        {
            b.ApplyConfigurationsFromAssembly(typeof(companycontext).Assembly);

        }
        public DbSet<Department> departments { get; set; }
    }
}
