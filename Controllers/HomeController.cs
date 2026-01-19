using CapitalShop.Data;
using CapitalShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace CapitalShop.Controllers
{
    public class HomeController : Controller
    {
        private CapitalDbContext _context { get; }
        public HomeController(CapitalDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Product> products = _context.products.ToList();
            return View(products);
        }
    }
}
