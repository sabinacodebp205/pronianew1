using Microsoft.AspNetCore.Mvc;

namespace ProniaNew.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProuductController : Controller
    {
       
        public IActionResult Index()
        {
            return View();
        }
    }
}
