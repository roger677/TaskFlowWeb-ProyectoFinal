using Microsoft.AspNetCore.Mvc;
using TaskFlowWeb.Data;
using TaskFlowWeb.Models;

namespace TaskFlowWeb.Controllers
{
    public class TareasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TareasController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool EstaAutenticado() => HttpContext.Session.GetString("UsuarioNombre") != null;

        public IActionResult Index(string filtro = "Todas")
        {
            if (!EstaAutenticado()) return RedirectToAction("Login", "Account");

            var todas = _context.Tareas.ToList();

            ViewBag.Total = todas.Count;
            ViewBag.Pendientes = todas.Count(t => t.Estado == "Pendiente");
            ViewBag.EnProgreso = todas.Count(t => t.Estado == "En Progreso");
            ViewBag.Completadas = todas.Count(t => t.Estado == "Completada");
            ViewBag.FiltroActual = filtro;
            ViewBag.Usuario = HttpContext.Session.GetString("UsuarioNombre");

            var filtradas = filtro == "Todas"
                ? todas.OrderByDescending(t => t.FechaCreacion).ToList()
                : todas.Where(t => t.Estado == filtro).OrderByDescending(t => t.FechaCreacion).ToList();

            return View(filtradas);
        }

        [HttpPost]
        public IActionResult Crear(Tarea tarea)
        {
            if (!EstaAutenticado()) return RedirectToAction("Login", "Account");

            if (!string.IsNullOrWhiteSpace(tarea.Titulo))
            {
                tarea.Estado = "Pendiente";
                tarea.FechaCreacion = DateTime.Now;
                _context.Tareas.Add(tarea);
                _context.SaveChanges();
                TempData["Mensaje"] = "Tarea creada correctamente.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Editar(Tarea tarea)
        {
            if (!EstaAutenticado()) return RedirectToAction("Login", "Account");

            var existente = _context.Tareas.Find(tarea.Id);
            if (existente != null && !string.IsNullOrWhiteSpace(tarea.Titulo))
            {
                existente.Titulo = tarea.Titulo;
                existente.Descripcion = tarea.Descripcion;
                existente.Prioridad = tarea.Prioridad;
                existente.Estado = tarea.Estado;
                existente.FechaLimite = tarea.FechaLimite;
                _context.SaveChanges();
                TempData["Mensaje"] = "Tarea actualizada correctamente.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CambiarEstado(int id, string nuevoEstado)
        {
            if (!EstaAutenticado()) return RedirectToAction("Login", "Account");

            var tarea = _context.Tareas.Find(id);
            if (tarea != null)
            {
                tarea.Estado = nuevoEstado;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            if (!EstaAutenticado()) return RedirectToAction("Login", "Account");

            var tarea = _context.Tareas.Find(id);
            if (tarea != null)
            {
                _context.Tareas.Remove(tarea);
                _context.SaveChanges();
                TempData["Mensaje"] = "Tarea eliminada.";
            }
            return RedirectToAction("Index");
        }
    }
}
