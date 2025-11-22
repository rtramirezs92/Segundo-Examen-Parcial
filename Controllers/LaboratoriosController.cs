using Microsoft.AspNetCore.Mvc;
using LaboratoriosCampusTech.Data;
using LaboratoriosCampusTech.Models;

namespace LaboratoriosCampusTech.Controllers
{
    public class LaboratoriosController : Controller
    {
        //get
        public IActionResult Index()
        {
            var laboratorios = LaboratoriosRepo.ObtenerTodos();
            return View(laboratorios);
        }
        public IActionResult Create()
        {
            return View(new Laboratorio());
        }
        //post
        [HttpPost]
        public IActionResult Create(Laboratorio model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            LaboratoriosRepo.Agregar(model);

            TempData["Mensaje"] = $"Laboratorio '{model.NombreLaboratorio}' reservado correctamente";

            return RedirectToAction(nameof(Index));
        }


    }
}
