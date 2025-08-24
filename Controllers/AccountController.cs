using Microsoft.AspNetCore.Mvc;
using SorveteriaApp.Data;
using SorveteriaApp.Models;

namespace SorveteriaApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly SorveteriaDbContext _context;

        public AccountController(SorveteriaDbContext context)
        {
            _context = context;
        }

        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Clientes.Add(cliente);
                _context.SaveChanges();

                // Loga automaticamente após cadastro
                HttpContext.Session.SetInt32("ClienteId", cliente.Id);
                HttpContext.Session.SetString("ClienteNome", cliente.Nome);

                return RedirectToAction("Index", "Home");
            }
            return View(cliente);
        }

        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string cpf)
        {
            var cliente = _context.Clientes.FirstOrDefault(c => c.CPF == cpf);
            if (cliente != null)
            {
                HttpContext.Session.SetInt32("ClienteId", cliente.Id);
                HttpContext.Session.SetString("ClienteNome", cliente.Nome);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Erro = "CPF não encontrado.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
