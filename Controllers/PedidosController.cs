using Microsoft.AspNetCore.Mvc;
using SorveteriaApp.Data;

namespace SorveteriaApp.Controllers
{
    public class PedidosController : Controller
    {
        private readonly SorveteriaDbContext _context;

        public PedidosController(SorveteriaDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var pedidos = _context.Pedidos.ToList();
            return View(pedidos);
        }
    }
}