using Microsoft.AspNetCore.Mvc;
using SorveteriaApp.Data;

namespace SorveteriaApp.Controllers
{
    public class ProdutosController : Controller
    {
        private readonly SorveteriaDbContext _context;

        public ProdutosController(SorveteriaDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var produtos = _context.Produtos.ToList();
            return View(produtos);
        }
    }
}
