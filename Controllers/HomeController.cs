using Microsoft.AspNetCore.Mvc;
using WebApplication6.Models.ViewModels;
using WebApplication7.DAL;
using WebApplication7.Models;

namespace WebApplication7.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<Product> products = _db.Products
                .ToList();
            List<Slider> sliders = _db.Sliders
                .ToList();


            HomeVM vm = new HomeVM()
            {
                Products = products,
                Sliders = sliders
            };
         
           
            return View(vm);
        }
        public IActionResult Details(int? id)
        {
            if (id is null)
            {
                return View();
            }
            Product product = _db.Products.FirstOrDefault(x => x.Id == id);
            return View(product);
        }
    }
}
