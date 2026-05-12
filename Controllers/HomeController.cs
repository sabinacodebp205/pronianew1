using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaNew.DAL.Contexts;
using ProniaNew.Models;

namespace ProniaNew.Controllers
{
    public class HomeController : Controller
    {

        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db = db;

        }
        public async Task<IActionResult> Index()
        {
            List<Product> products= await _db.Products.ToListAsync();
            return View(products);
        }
        public async Task<IActionResult> Details(int? id)
        {
           Product singleproduct = await _db.Products.FirstOrDefaultAsync(p=>p.Id==id);
            return View(singleproduct);
        }
    }
}
