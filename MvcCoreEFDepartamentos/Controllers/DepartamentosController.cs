using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MvcCoreEFDepartamentos.Models;
using MvcCoreEFDepartamentos.Repositories;
using System.Threading.Tasks;

namespace MvcCoreEFDepartamentos.Controllers
{
    public class DepartamentosController : Controller
    {
        private RepositoryDepartamentos repo;

        public DepartamentosController(RepositoryDepartamentos repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Departamento> departamentos = 
                await this.repo.GetDepartamentosAsync();
            return View(departamentos);
        }

        public IActionResult Create() 
        { 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Departamento dept)
        {
            await this.repo.CreateDepartamentoAsync
                (dept.IDDepartamento, dept.Nombre, dept.Localidad);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await this.repo.DeleteDepartamentoAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            Departamento d = await this.repo.FindDepartamentoAsync(id);
            return View(d);
        }

        [HttpPost]
        public async Task<IActionResult> Update(Departamento d)
        {
            await this.repo.UpdateDepartamentoAsync
                (d.IDDepartamento, d.Nombre, d.Localidad);
            return RedirectToAction("Index");
        }
    }
}
