using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_uni.Data;
using project_uni.Models;
using System.Diagnostics;

namespace project_uni.Controllers
{
    public class HomeController : Controller
    {
        project_uniDB DB;

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, project_uniDB _DB)
        {
            _logger = logger;
            DB =_DB;
        }

        public IActionResult Index()
        {
            List<Product> products = DB.Products.Include(x => x.productImages).ToList();

            return View(products);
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
}
