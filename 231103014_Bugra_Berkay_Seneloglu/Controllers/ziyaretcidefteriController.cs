using _231103014_Bugra_Berkay_Seneloglu.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _231103014_Bugra_Berkay_Seneloglu.Controllers
{
	public class ziyaretcidefteriController : Controller
	{
		private readonly SiteContext _context;
		private readonly ILogger<HomeController> _logger;
		public IActionResult Index()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult index(Ziyaretci ziyaretci)
		{
			
			if (ModelState.IsValid)
			{
				// Veriyi veritabanına ekleyelim
				_context.Ziyaretcis.Add(ziyaretci);
				_context.SaveChanges();
				return Ok(new { message = "Ziyaretçi başarıyla eklendi!" });
			}

			return View(ziyaretci);  // Eğer model geçerli değilse, aynı sayfada kalır
			
		}

		public ActionResult Create([FromBody] Ziyaretci  model1)
		{
			if (ModelState.IsValid)
			{

		var ziyaretci = new Ziyaretci
				{
			Id = 5,
			Ziyaretciadsoyad = model1.Ziyaretciadsoyad,
			Ziyaretcimesaj = model1.Ziyaretcimesaj,
			Ziyaretcimail = model1.Ziyaretcimail,
			Ziyaretcisehir = model1.Ziyaretcisehir,
				};

				// Veritabanına kaydetme
				using (var db = new SiteContext())
				{
					db.Ziyaretcis.Add(ziyaretci);
					db.SaveChanges();
				}

				// Başarılı geri dönüş
				return Json(new { success = true, message = "Rezervasyon başarıyla alındı." });
			}

			// Hatalı durum
			return Json(new { success = false, message = "Form bilgileri eksik ya da hatalı." });
		}
	}
}

