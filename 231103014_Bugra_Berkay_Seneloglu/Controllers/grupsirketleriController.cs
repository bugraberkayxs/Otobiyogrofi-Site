using _231103014_Bugra_Berkay_Seneloglu.DAL;
using Microsoft.AspNetCore.Mvc;

namespace _231103014_Bugra_Berkay_Seneloglu.Controllers
{
	public class grupsirketleriController : Controller
	{
		private readonly SiteContext _context;
		public grupsirketleriController(SiteContext context)
		{

			_context = context;
		}
		public IActionResult Index()
		{
			var grupsirketveri = _context.Grupsirketleris.ToList();

			// ViewData'ya ekliyoruz
			ViewData["siteContext"] = grupsirketveri;
			return View();
		}
	}
}
