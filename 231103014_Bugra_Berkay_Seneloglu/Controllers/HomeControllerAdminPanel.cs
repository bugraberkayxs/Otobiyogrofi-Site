using Microsoft.AspNetCore.Mvc;

namespace _231103014_Bugra_Berkay_Seneloglu.Controllers
{
	public class HomeControllerAdminPanel : Controller
	{
	
			public ActionResult Index() { return View(); }
			public ActionResult Anasayfas() { ViewBag.Title = "Ana Sayfa"; return View(); }
			public ActionResult Ozgecmis1() { ViewBag.Title = "Özgeçmiş"; return View(); }
			public ActionResult Ozgecmiskitaps() { ViewBag.Title = "Özgeçmiş Kitap"; return View(); }
			public ActionResult Otobiyografis() { ViewBag.Title = "Otobiyografi"; return View(); }
			public ActionResult Grupsirketleris() { ViewBag.Title = "Grup Şirketleri"; return View(); }
		
			
		
	}
}
