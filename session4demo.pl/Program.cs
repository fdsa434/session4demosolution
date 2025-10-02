using demo.busl.servises.departmentservices;
using demo.ml.context;
using demo.ml.reposatory.departmenrepo;
using Microsoft.EntityFrameworkCore;

namespace session4demo.pl
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<companycontext>(p =>
            p.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<idepartmentrepo, departmentrepo>();
            builder.Services.AddScoped<idepartmentservice, deptsrvices>();


            var app = builder.Build();

           

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
