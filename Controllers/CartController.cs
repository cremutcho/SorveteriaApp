using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SorveteriaApp.Data;
using SorveteriaApp.Models;

namespace SorveteriaApp.Controllers
{
    public class CartController : Controller
    {
        private readonly SorveteriaDbContext _context;

        public CartController(SorveteriaDbContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            var session = HttpContext.Session.GetString("Cart");
            if (session != null)
                return JsonConvert.DeserializeObject<List<CartItem>>(session);
            return new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
        }

        [HttpPost]
        public IActionResult AddToCart(int produtoId, int quantidade)
        {
            var produto = _context.Produtos.Find(produtoId);
            if (produto == null) return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProdutoId == produtoId);
            if (item != null)
                item.Quantidade += quantidade;
            else
                cart.Add(new CartItem
                {
                    ProdutoId = produto.Id,
                    Nome = produto.Nome,
                    Preco = produto.Preco,
                    Quantidade = quantidade
                });

            SaveCart(cart);
            return RedirectToAction("Checkout");
        }

        public IActionResult Checkout()
        {
            var cart = GetCart();
            ViewBag.Total = cart.Sum(c => c.SubTotal);
            return View(cart);
        }

        [HttpPost]
        public IActionResult ConfirmCheckout()
        {
            var clienteId = HttpContext.Session.GetInt32("ClienteId");
            if (clienteId == null) return RedirectToAction("Login", "Account");

            var cliente = _context.Clientes.Find(clienteId);
            if (cliente == null) return NotFound();

            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index", "Home");

            var pedido = new Pedido
            {
                ClienteId = cliente.Id,
                Data = DateTime.Now,
                Total = cart.Sum(c => c.SubTotal),
                Itens = cart.Select(c => new PedidoItem
                {
                    ProdutoId = c.ProdutoId,
                    Quantidade = c.Quantidade,
                    SubTotal = c.SubTotal
                }).ToList()
            };

            _context.Pedidos.Add(pedido);
            _context.SaveChanges();

            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Index", "Home");
        }
    }
}