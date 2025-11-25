using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _231103014_Bugra_Berkay_Seneloglu.DAL;

namespace _231103014_Bugra_Berkay_Seneloglu.Controllers
{
    public class GrupsirketlerisController : Controller
    {
        private readonly SiteContext _context;

        public GrupsirketlerisController(SiteContext context)
        {
            _context = context;
        }

        // GET: Grupsirketleris
        public async Task<IActionResult> Index()
        {
            return View(await _context.Grupsirketleris.ToListAsync());
        }

        // GET: Grupsirketleris/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grupsirketleri = await _context.Grupsirketleris
                .FirstOrDefaultAsync(m => m.Id == id);
            if (grupsirketleri == null)
            {
                return NotFound();
            }

            return View(grupsirketleri);
        }

        // GET: Grupsirketleris/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Grupsirketleris/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Grupsirketlerianabaslik,Grupsirketleribaslik,Grupsirketleriacıklama")] Grupsirketleri grupsirketleri)
        {
            if (ModelState.IsValid)
            {
                _context.Add(grupsirketleri);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(grupsirketleri);
        }

        // GET: Grupsirketleris/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grupsirketleri = await _context.Grupsirketleris.FindAsync(id);
            if (grupsirketleri == null)
            {
                return NotFound();
            }
            return View(grupsirketleri);
        }

        // POST: Grupsirketleris/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Grupsirketlerianabaslik,Grupsirketleribaslik,Grupsirketleriacıklama")] Grupsirketleri grupsirketleri)
        {
            if (id != grupsirketleri.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(grupsirketleri);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GrupsirketleriExists(grupsirketleri.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(grupsirketleri);
        }

        // GET: Grupsirketleris/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grupsirketleri = await _context.Grupsirketleris
                .FirstOrDefaultAsync(m => m.Id == id);
            if (grupsirketleri == null)
            {
                return NotFound();
            }

            return View(grupsirketleri);
        }

        // POST: Grupsirketleris/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grupsirketleri = await _context.Grupsirketleris.FindAsync(id);
            if (grupsirketleri != null)
            {
                _context.Grupsirketleris.Remove(grupsirketleri);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GrupsirketleriExists(int id)
        {
            return _context.Grupsirketleris.Any(e => e.Id == id);
        }
    }
}
