using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SorveteriaApp.Data;
using SorveteriaApp.Models;

namespace SorveteriaApp.Controllers;

public class HomeController : Controller
{
    private readonly SorveteriaDbContext _context;

    public HomeController(SorveteriaDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        // Busca todos os produtos no banco
        var produtos = _context.Produtos.ToList();

        // Passa a lista para a View
        return View(produtos);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
