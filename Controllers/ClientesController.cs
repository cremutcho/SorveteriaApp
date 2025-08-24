using Microsoft.AspNetCore.Mvc;
using SorveteriaApp.Data;

namespace SorveteriaApp.Controllers
{
    public class ClientesController : Controller
    {
        private readonly SorveteriaDbContext _context;

        public ClientesController(SorveteriaDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var clientes = _context.Clientes.ToList();
            return View(clientes);
        }
    }
}