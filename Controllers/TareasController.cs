using Gestor_de_Tareas.Data;
using Gestor_de_Tareas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Gestor_de_Tareas.Controllers
{
    public class TareasController : Controller
    {
        private readonly AppDbContext _context;

        public TareasController(AppDbContext context) 
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var tareas = _context.Tareas
                .Include(t => t.Etiqueta) //sirve para cargar las etiquetas en el index
                .ToList();
            return View(tareas);
        }

        public IActionResult Create()
        {
            // SelectList para el dropdown con ViewBag (valor: Id, texto: Nombre)
            ViewBag.EtiquetaId = new SelectList(_context.Etiquetas, "Id", "Nombre");
            return View();
        }

        [HttpPost]
        public IActionResult Create (Tarea tarea)
        {
            if (ModelState.IsValid)
            {
                _context.Tareas.Add(tarea);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tarea); //muestra los errores
        }

        public IActionResult Edit(int id)
        {
            var tarea = _context.Tareas.Find(id);
            ViewBag.EtiquetaId = new SelectList(_context.Etiquetas, "Id", "Nombre");
            return View(tarea);
        }

        [HttpPost]
        public IActionResult Edit(Tarea tarea)
        {
            if (ModelState.IsValid)
            {
                _context.Tareas.Update(tarea);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tarea);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var tarea = _context.Tareas.Find(id);
            _context.Tareas.Remove(tarea);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
