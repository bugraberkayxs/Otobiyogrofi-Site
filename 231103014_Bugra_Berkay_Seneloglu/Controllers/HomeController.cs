using _231103014_Bugra_Berkay_Seneloglu.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using _231103014_Bugra_Berkay_Seneloglu.DAL;
using Microsoft.EntityFrameworkCore;

namespace _231103014_Bugra_Berkay_Seneloglu.Controllers
{
    public class HomeController : Controller
    {

		private readonly SiteContext _context;
		private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, SiteContext context)
        {
            _logger = logger;
			_context = context;
		}

		public IActionResult Index()
        {
			var anasayfaVerileri = _context.Anasayfas.ToList();

			// ViewData'ya ekliyoruz
			ViewData["siteContext"] = anasayfaVerileri;

			return View();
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
