using demo.busl.DtoS.departmentdtos;
using demo.busl.servises.departmentservices;
using Microsoft.AspNetCore.Mvc;
using session4demo.pl.viewmodels.departmentview;
using System.Runtime.Intrinsics.Arm;

namespace session4demo.pl.Controllers
{
    public class dpartmentController : Controller
    {
        private readonly idepartmentservice _d;
        private readonly ILogger<dpartmentController> logger;
        private readonly IWebHostEnvironment webHost;

        public dpartmentController(idepartmentservice d,ILogger<dpartmentController> log,IWebHostEnvironment webHost)
        {
            _d = d;
            logger = log;
            this.webHost = webHost;
        }
        public IActionResult Index()
        {
            var res = _d.getallservice();
            return View(res);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(createddept d)
        {
           
                if (ModelState.IsValid)
                {
                try
                {
                    var res = _d.adddept(d);
                    if (res > 0)
                    {
                        return RedirectToAction("index");

                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "cant create depaertment");
                        return View(d);

                    }
                }

                catch (Exception ex)
                {
                    if (webHost.IsDevelopment())
                    {
                        logger.LogError(ex.Message);
                        return View(d);
                    }
                    else
                    {
                        throw;
                    }
                }
            
                }
           
            else
            {
                return View(d);
            }

        }
        public IActionResult Details([FromRoute]int? id)
        {
            if (id is null) return BadRequest();
            var res = _d.getdetails(id.Value);
            if (res is null) return NotFound();

            return View(res);

        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id is null) return BadRequest();
            var dep = _d.getdetails(id.Value);
            if (dep is null) return NotFound();
            var res = new updatedepartmentvm()
            {
                id = dep.id,
                name = dep.name,
                code = dep.code,
                description = dep.description
            };
            return View(res);

        }
        [HttpPost]
        public IActionResult Edit([FromRoute] int?id,updatedepartmentvm dep)
        {
            if (!ModelState.IsValid) return View(dep);
            var depart = new updateddepartment()
            {
                id = dep.id,
                name = dep.name,
                code = dep.code,
                description = dep.description
            };
            if (ModelState.IsValid)
            {
                try
                {
                    var res2 = _d.updatedept(depart);
                    if (res2 > 0)
                    {
                        return RedirectToAction("index");

                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "cant create depaertment");
                        return View(dep);

                    }
                }

                catch (Exception ex)
                {
                    if (webHost.IsDevelopment())
                    {
                        logger.LogError(ex.Message);
                        return View(dep);
                    }
                    else
                    {
                        throw;
                    }
                }

            }

            else
            {
                return View(dep);
            }
          
        }
        [HttpGet]

        public IActionResult Delete(int? id)
        {
            if (id is null) return BadRequest();
            var dep = _d.getdetails(id.Value);
            if (dep is null) return NotFound();
           
            return View(dep);

        }
        [HttpPost]
        public IActionResult Delete( int id)
        {
            var res = _d.deletedept(id);
            if (res>0)
            {
                return RedirectToAction("index");
            }
            else
            {
                return View();
            }

        }
    }
}
