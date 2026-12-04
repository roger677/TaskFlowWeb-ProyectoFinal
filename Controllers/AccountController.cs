using Microsoft.AspNetCore.Mvc;
using TaskFlowWeb.Data;
using TaskFlowWeb.Models;

namespace TaskFlowWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            
            if (!_context.Usuarios.Any())
            {
                _context.Usuarios.Add(new Usuario
                {
                    Correo = "roger@itla.edu.do",
                    Password = "123456",
                    Nombre = "Roger Welosky"
                });
                _context.SaveChanges();
            }

            if (HttpContext.Session.GetString("UsuarioNombre") != null)
            {
                return RedirectToAction("Index", "Tareas");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(string correo, string password)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Por favor, completa el correo y la contraseña.";
                return View();
            }

            var user = _context.Usuarios.FirstOrDefault(u => u.Correo == correo && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("UsuarioNombre", user.Nombre);
                HttpContext.Session.SetString("UsuarioCorreo", user.Correo);
                return RedirectToAction("Index", "Tareas");
            }

            ViewBag.Error = "Correo o contraseña incorrectos.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
