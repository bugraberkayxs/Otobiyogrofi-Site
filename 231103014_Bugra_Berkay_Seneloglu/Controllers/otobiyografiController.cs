using _231103014_Bugra_Berkay_Seneloglu.DAL;
using Microsoft.AspNetCore.Mvc;

namespace _231103014_Bugra_Berkay_Seneloglu.Controllers
{
	public class otobiyografiController : Controller
	{
		private readonly SiteContext _context;
		public otobiyografiController( SiteContext context)
		{
			
			_context = context;
		}
		public IActionResult Index()
		{
			var otobiyografiveri = _context.Otobiyografis.ToList();

			// ViewData'ya ekliyoruz
			ViewData["siteContext"] = otobiyografiveri;
			return View();
		}
	}
}
