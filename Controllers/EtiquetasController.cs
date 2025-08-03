using Gestor_de_Tareas.Data;
using Gestor_de_Tareas.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gestor_de_Tareas.Controllers
{
    public class EtiquetasController : Controller
    {
        private readonly AppDbContext _context;

        public EtiquetasController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var etiquetas = _context.Etiquetas.ToList();
            return View(etiquetas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Etiqueta etiqueta)
        {
            if (ModelState.IsValid)
            {
                _context.Etiquetas.Add(etiqueta);
                _context.SaveChanges();
                return RedirectToAction("Index", "Tareas");
            }

            return View(etiqueta); //muestra los errores
        }
    }
}
