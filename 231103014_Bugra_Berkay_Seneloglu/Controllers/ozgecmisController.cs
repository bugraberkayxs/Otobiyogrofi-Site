using _231103014_Bugra_Berkay_Seneloglu.DAL;
using _231103014_Bugra_Berkay_Seneloglu.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _231103014_Bugra_Berkay_Seneloglu.Controllers
{
	public class ozgecmisController : Controller
	{
		private readonly SiteContext _context;
		public ozgecmisController(SiteContext context)
		{

			_context = context;
		}
		public IActionResult Index()
		{
			var ozgecmisveri = _context.Ozgecmis.ToList();
			var ozgecmiskitapveri = _context.Ozgecmiskitaps.ToList();

			var viewModel = new OzgecmisViewModel
			{
				OzgecmisVeri = ozgecmisveri,
				OzgecmisKitapVeri = ozgecmiskitapveri
			};

			return View(viewModel);
		}

	}
}
